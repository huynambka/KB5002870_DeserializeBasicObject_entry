using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Web.Compilation;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FD1 RID: 4049
	[PermissionSet(SecurityAction.LinkDemand, Unrestricted = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPPageParserFilter : PageParserFilter
	{
		// Token: 0x0600A430 RID: 42032 RVA: 0x00423EF0 File Offset: 0x004220F0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Initialize()
		{
			if (!SPRequestModule.IsExcludedPath(base.VirtualPath, false))
			{
				this._pageParserSettings = SPVirtualFile.GetEffectivePageParserSettings(base.VirtualPath, out this._safeControls, out this._cacheKey, out this._isAppWeb);
				this._safeModeDefaults = SafeModeSettings.SafeModeDefaults;
				return;
			}
			if (SPRequestModule.IsUntrustedLayoutsPath(base.VirtualPath))
			{
				this._pageParserSettings = PageParserSettings.DefaultSettings;
				this._safeModeDefaults = SafeModeSettings.SafeModeDefaults;
				this._safeControls = SPContext.Current.Web.SafeControls;
				this._cacheKey = null;
				this._ignoreClassName = true;
				return;
			}
			this._exclusion = true;
			this._pageParserSettings = null;
			this._safeControls = null;
		}

		// Token: 0x0600A431 RID: 42033 RVA: 0x00423F96 File Offset: 0x00422196
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void ParseComplete(ControlBuilder rootBuilder)
		{
			if (this._pageContainsWebPartZones && this._IsMasterPage)
			{
				throw new WebPartPageUserException(SPResource.GetString("WebpartZoneNotAllowedOnMaster", new object[0]));
			}
		}

		// Token: 0x0600A432 RID: 42034 RVA: 0x00423FBE File Offset: 0x004221BE
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override CompilationMode GetCompilationMode(CompilationMode current)
		{
			if (this.Exclusion)
			{
				return current;
			}
			return this._pageParserSettings.CompilationMode;
		}

		// Token: 0x17003207 RID: 12807
		// (get) Token: 0x0600A433 RID: 42035 RVA: 0x00423FD5 File Offset: 0x004221D5
		public override bool AllowCode
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.Exclusion || this._pageParserSettings.AllowServerSideScript;
			}
		}

		// Token: 0x17003208 RID: 12808
		// (get) Token: 0x0600A434 RID: 42036 RVA: 0x00423FEC File Offset: 0x004221EC
		private bool Exclusion
		{
			get
			{
				if (this._exclusion && base.CalledFromParseControl)
				{
					this._pageParserSettings = PageParserSettings.DefaultSettings;
					this._safeModeDefaults = SafeModeSettings.SafeModeDefaults;
					this._safeControls = SPContext.Current.Web.SafeControls;
					this._cacheKey = null;
					this._ignoreClassName = true;
					ULS.SendTraceTag(594879056U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "Changing value of exclude");
					return false;
				}
				return this._exclusion;
			}
		}

		// Token: 0x0600A435 RID: 42037 RVA: 0x00424060 File Offset: 0x00422260
		private bool AllowObjectDataSourceObject(ControlBuilder childBuilder)
		{
			ObjectPersistData objectPersistData;
			if (SPPageParserFilter.TryGetObjectPersistedData(childBuilder, out objectPersistData) && objectPersistData != null && objectPersistData.AllPropertyEntries != null)
			{
				foreach (object obj in objectPersistData.AllPropertyEntries)
				{
					PropertyEntry propertyEntry = (PropertyEntry)obj;
					if (string.Compare(propertyEntry.Name, "TypeName", StringComparison.OrdinalIgnoreCase) == 0)
					{
						SimplePropertyEntry simplePropertyEntry = propertyEntry as SimplePropertyEntry;
						if (simplePropertyEntry == null)
						{
							ULS.SendTraceTag(593883235U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "Object data source is not a simple property: {0}", new object[] { propertyEntry.Type });
							return false;
						}
						string text = simplePropertyEntry.Value as string;
						if (!SPPageParserFilter.supportedTypes.Contains(text))
						{
							ULS.SendTraceTag(593883264U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "Object data source type name is not safe: {0}", new object[] { text });
							return false;
						}
					}
				}
				return true;
			}
			return true;
		}

		// Token: 0x0600A436 RID: 42038 RVA: 0x00424170 File Offset: 0x00422370
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override bool AllowControl(Type controlType, ControlBuilder childBuilder)
		{
			bool flag2;
			try
			{
				bool flag = false;
				string text = null;
				if (this.Exclusion)
				{
					flag = true;
				}
				else
				{
					if (this.IsTypeOrSubclass(typeof(WebPartZoneBase), controlType))
					{
						this._pageContainsWebPartZones = true;
					}
					if (this.IsTypeOrSubclass(typeof(ObjectTagBuilder), childBuilder.GetType()))
					{
						flag = false;
					}
					else if ((this.IsTypeOrSubclass(typeof(Control), controlType) || !this._safeModeDefaults.ControlCompatMode) && (!this._pageParserSettings.AllowUnsafeControls || AllowUnsafeControlsOverride.AlwaysBlockUnsafeControls))
					{
						flag = this._safeControls.IsSafeControl(this._isAppWeb, controlType, out text);
						if (flag)
						{
							foreach (Type type in controlType.GetGenericArguments())
							{
								try
								{
									flag = this.AllowControl(type, childBuilder);
									if (!flag)
									{
										break;
									}
								}
								catch
								{
									ULS.SendTraceTag(539066894U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "AllowControl failed on templateType: {0} in ControlType VirtualPath: {1}", new object[] { type, controlType });
									throw;
								}
							}
						}
						if (!flag && this.IsTypeOrSubclass(typeof(UserControl), controlType) && this._allowedUserControlVirtualPaths != null)
						{
							if (this._allowUserControlTypes == null)
							{
								this._allowUserControlTypes = new List<Type>(this._allowedUserControlVirtualPaths.Count);
								foreach (string text2 in this._allowedUserControlVirtualPaths)
								{
									Type compiledType = BuildManager.GetCompiledType(text2);
									this._allowUserControlTypes.Add(compiledType);
								}
							}
							foreach (Type type2 in this._allowUserControlTypes)
							{
								if (controlType.Equals(type2))
								{
									flag = true;
									break;
								}
							}
						}
						if (flag)
						{
							flag = this.AllowControlProperties(controlType, childBuilder);
						}
					}
					else
					{
						if (this.IsTypeOrSubclass(typeof(ObjectDataSource), controlType) && !this.AllowObjectDataSourceObject(childBuilder))
						{
							SPPageParserFilter.LogAllowControlFalse();
							return false;
						}
						string text3;
						if ((!this._pageParserSettings.AllowUnsafeControls || AllowUnsafeControlsOverride.AlwaysBlockUnsafeControls) && !this._safeControls.IsSafeControl(this._isAppWeb, controlType, out text3))
						{
							ULS.SendTraceTag(2744449U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "Allowing ControlCompatMode=true class on page. Class: {0}, VirtualPath: {1}, TagName: {2}", new object[] { controlType.AssemblyQualifiedName, base.VirtualPath, childBuilder.TagName });
						}
						flag = true;
					}
				}
				if (!flag && text != null)
				{
					throw new SafeControls.UnsafeControlException(SPResource.GetString("UnsafeControlPageParserFilterError", new object[] { controlType.FullName, text }));
				}
				if (!flag)
				{
					SPPageParserFilter.LogAllowControlFalse();
				}
				flag2 = flag;
			}
			catch
			{
				SPPageParserFilter.LogAllowControlFalse();
				throw;
			}
			return flag2;
		}

		// Token: 0x0600A437 RID: 42039 RVA: 0x00424494 File Offset: 0x00422694
		private static void LogAllowControlFalse()
		{
			ULS.SendTraceTag(592257427U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "AllowControl returned false or threw an exception");
		}

		// Token: 0x0600A438 RID: 42040 RVA: 0x004244AC File Offset: 0x004226AC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override bool AllowBaseType(Type baseType)
		{
			this._IsMasterPage = this.IsTypeOrSubclass(typeof(MasterPage), baseType);
			string text = null;
			bool flag = this.Exclusion || (this._pageParserSettings.AllowUnsafeControls && !AllowUnsafeControlsOverride.AlwaysBlockUnsafeControls) || this._safeControls.IsSafeControl(this._isAppWeb, baseType, out text);
			if (!flag && text != null)
			{
				throw new SafeControls.UnsafeControlException(SPResource.GetString("UnsafeBaseTypePageParserFilterError", new object[] { baseType.FullName, text }));
			}
			return flag;
		}

		// Token: 0x0600A439 RID: 42041 RVA: 0x00424538 File Offset: 0x00422738
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override bool AllowVirtualReference(string referenceVirtualPath, VirtualReferenceType referenceType)
		{
			bool flag;
			if (this.Exclusion)
			{
				flag = SPRequestModule.IsExcludedPath(referenceVirtualPath, false);
			}
			else
			{
				switch (referenceType)
				{
				case VirtualReferenceType.Page:
					return !SPRequestModule.IsExcludedPath(referenceVirtualPath, false);
				case VirtualReferenceType.UserControl:
					flag = (this._pageParserSettings.AllowUnsafeControls && !AllowUnsafeControlsOverride.AlwaysBlockUnsafeControls) || this._safeControls.IsSafeControl(this._isAppWeb, referenceVirtualPath);
					if (flag)
					{
						if (this._allowedUserControlVirtualPaths == null)
						{
							this._allowedUserControlVirtualPaths = new List<string>(10);
						}
						this._allowedUserControlVirtualPaths.Add(referenceVirtualPath);
						this._allowUserControlTypes = null;
						return flag;
					}
					return flag;
				case VirtualReferenceType.Master:
					return !SPRequestModule.IsExcludedPath(referenceVirtualPath, false);
				}
				flag = false;
			}
			return flag;
		}

		// Token: 0x0600A43A RID: 42042 RVA: 0x004245F0 File Offset: 0x004227F0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override bool AllowServerSideInclude(string includeVirtualPath)
		{
			if (this.Exclusion)
			{
				return SPRequestModule.IsExcludedPath(includeVirtualPath, false);
			}
			string @string = SPResource.GetString("FileNotFound", new object[0]);
			throw new FileNotFoundException(@string);
		}

		// Token: 0x0600A43B RID: 42043 RVA: 0x00424624 File Offset: 0x00422824
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void PreprocessDirective(string directiveName, IDictionary attributes)
		{
			if (this.Exclusion || directiveName == null)
			{
				return;
			}
			Dictionary<string, Dictionary<string, string>> allowedDirectives = this.GetAllowedDirectives();
			Dictionary<string, string> dictionary;
			if (allowedDirectives.TryGetValue(directiveName, out dictionary))
			{
				if (attributes != null)
				{
					string text = directiveName.ToUpperInvariant();
					if (string.Equals("PAGE", text))
					{
						attributes.Remove("enableviewstatemac");
					}
					foreach (object obj in attributes)
					{
						string text2 = (string)((DictionaryEntry)obj).Key;
						if (!dictionary.ContainsKey(text2))
						{
							bool flag = false;
							string text3 = text2.ToUpperInvariant();
							string text4;
							string text5;
							if (text3.StartsWith("META:"))
							{
								flag = true;
							}
							else if ((text4 = text) != null && text4 == "PAGE" && (text5 = text3) != null)
							{
								if (!(text5 == "ENABLESESSIONSTATE"))
								{
									if (text5 == "TRACE" || text5 == "TRACEMODE")
									{
										flag = this._safeModeDefaults.AllowPageLevelTrace;
									}
								}
								else
								{
									flag = this._pageParserSettings.AllowServerSideScript;
								}
							}
							if (!flag)
							{
								throw new WebPartPageUserException(SPResource.GetString("DirectiveAttributeNotAllowed", new object[] { text2, directiveName }));
							}
						}
					}
					string text6;
					if ((text6 = text) != null)
					{
						if (!(text6 == "PAGE") && !(text6 == "MASTER") && !(text6 == "CONTROL"))
						{
							return;
						}
						if (attributes["classname"] == null && !this._ignoreClassName)
						{
							string text7 = SPPageParserFilter.MakeValidClassName(this._cacheKey);
							if (!string.IsNullOrEmpty(text7))
							{
								attributes["classname"] = text7;
								return;
							}
						}
					}
				}
				return;
			}
			throw new WebPartPageUserException(SPResource.GetString("DirectiveNotAllowed", new object[] { directiveName }));
		}

		// Token: 0x17003209 RID: 12809
		// (get) Token: 0x0600A43C RID: 42044 RVA: 0x00424818 File Offset: 0x00422A18
		public override int NumberOfControlsAllowed
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (this.Exclusion)
				{
					return -1;
				}
				return this._safeModeDefaults.MaxControls;
			}
		}

		// Token: 0x1700320A RID: 12810
		// (get) Token: 0x0600A43D RID: 42045 RVA: 0x0042482F File Offset: 0x00422A2F
		public override int TotalNumberOfDependenciesAllowed
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (this.Exclusion)
				{
					return -1;
				}
				return this._safeModeDefaults.TotalFileDependencies;
			}
		}

		// Token: 0x1700320B RID: 12811
		// (get) Token: 0x0600A43E RID: 42046 RVA: 0x00424846 File Offset: 0x00422A46
		public override int NumberOfDirectDependenciesAllowed
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (this.Exclusion)
				{
					return -1;
				}
				return this._safeModeDefaults.DirectFileDependencies;
			}
		}

		// Token: 0x0600A43F RID: 42047 RVA: 0x00424860 File Offset: 0x00422A60
		private bool AllowControlParameterObject(ControlBuilder childBuilder)
		{
			ObjectPersistData objectPersistData;
			if (SPPageParserFilter.TryGetObjectPersistedData(childBuilder, out objectPersistData) && objectPersistData != null && objectPersistData.AllPropertyEntries != null)
			{
				foreach (object obj in objectPersistData.AllPropertyEntries)
				{
					PropertyEntry propertyEntry = (PropertyEntry)obj;
					if (string.Compare(propertyEntry.Name, "PropertyName", StringComparison.OrdinalIgnoreCase) == 0)
					{
						SimplePropertyEntry simplePropertyEntry = propertyEntry as SimplePropertyEntry;
						if (simplePropertyEntry == null)
						{
							ULS.SendTraceTag(594031247U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "ControlParameter PropertyName is not a simple property: {0}", new object[] { propertyEntry.Type });
							return false;
						}
						string text = simplePropertyEntry.Value as string;
						if (string.IsNullOrEmpty(text))
						{
							ULS.SendTraceTag(594031248U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "ControlParameter PropertyName value type is not a string: {0}", new object[] { simplePropertyEntry.Value.GetType() });
							return false;
						}
						if (text.IndexOf("InitializationSettings", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("ConnectionString", StringComparison.OrdinalIgnoreCase) >= 0)
						{
							ULS.SendTraceTag(594031250U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "Control parameter using disallowed property: {0}", new object[] { text });
							return false;
						}
						if (text.Contains("."))
						{
							ULS.SendTraceTag(594031249U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "Control parameter using . in PropertyName: {0}", new object[] { text });
							return false;
						}
					}
				}
			}
			ULS.SendTraceTag(594031246U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "Safe use of control parameter is parsed");
			return true;
		}

		// Token: 0x0600A440 RID: 42048 RVA: 0x00424A28 File Offset: 0x00422C28
		private static bool TryGetObjectPersistedData(ControlBuilder childBuilder, out ObjectPersistData objectPersistedData)
		{
			bool flag = false;
			objectPersistedData = null;
			if (childBuilder != null)
			{
				try
				{
					objectPersistedData = childBuilder.GetObjectPersistData();
					flag = true;
				}
				catch (NullReferenceException)
				{
					objectPersistedData = null;
				}
			}
			return flag;
		}

		// Token: 0x0600A441 RID: 42049 RVA: 0x00424A60 File Offset: 0x00422C60
		private bool AllowControlProperties(Type controlType, ControlBuilder childBuilder)
		{
			ObjectPersistData objectPersistData;
			if ((this.IsTypeOrSubclass(typeof(DataBoundControl), controlType) || this.IsTypeOrSubclass(typeof(Repeater), controlType)) && SPPageParserFilter.TryGetObjectPersistedData(childBuilder, out objectPersistData) && objectPersistData != null && objectPersistData.AllPropertyEntries != null)
			{
				foreach (object obj in objectPersistData.AllPropertyEntries)
				{
					PropertyEntry propertyEntry = (PropertyEntry)obj;
					string name = propertyEntry.Name;
					if (string.Compare(name, "SelectMethod", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(name, "UpdateMethod", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(name, "InsertMethod", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(name, "DeleteMethod", StringComparison.OrdinalIgnoreCase) == 0)
					{
						ULS.SendTraceTag(2495004U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "Modelbinding on control is not allowed. Control: {0}, Method: {1}", new object[] { controlType, name });
						return false;
					}
				}
			}
			if (this.IsTypeOrSubclass(typeof(ControlParameter), controlType) && !this.AllowControlParameterObject(childBuilder))
			{
				return false;
			}
			char[] array = new char[] { '-', '.' };
			ObjectPersistData objectPersistData2;
			if (SPPageParserFilter.TryGetObjectPersistedData(childBuilder, out objectPersistData2) && objectPersistData2 != null && objectPersistData2.AllPropertyEntries != null)
			{
				foreach (object obj2 in objectPersistData2.AllPropertyEntries)
				{
					PropertyEntry propertyEntry2 = (PropertyEntry)obj2;
					if (propertyEntry2.Name.IndexOfAny(array) >= 0)
					{
						if (!string.IsNullOrEmpty(propertyEntry2.Name) && this.DoesPropertyContainSegment(propertyEntry2, "AppRelativeVirtualPath"))
						{
							ULS.SendTraceTag(592261770U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "Blocking control with property traversal markup. [tagName: {0}][propName: {1}][type: {2}]", new object[]
							{
								childBuilder.TagName,
								propertyEntry2.Name,
								propertyEntry2.GetType().Name
							});
							return false;
						}
						if (!string.IsNullOrEmpty(propertyEntry2.Name) && this.DoesPropertyContainSegment(propertyEntry2, "Page"))
						{
							ULS.SendTraceTag(592261769U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "Blocking control with Page property traversal markup. [tagName: {0}][propName: {1}][type: {2}]", new object[]
							{
								childBuilder.TagName,
								propertyEntry2.Name,
								propertyEntry2.GetType().Name
							});
							return false;
						}
						bool flag;
						if (propertyEntry2 is SimplePropertyEntry)
						{
							flag = !string.IsNullOrEmpty(propertyEntry2.Name) && (SPPageParserFilter.supportedSimplePropertyNames.Contains(propertyEntry2.Name) || (SPPageParserFilter.additionalSupportedSimplePropertyNames != null && SPPageParserFilter.additionalSupportedSimplePropertyNames.Contains(propertyEntry2.Name)));
						}
						else
						{
							flag = !(propertyEntry2 is ComplexPropertyEntry) && !(propertyEntry2 is TemplatePropertyEntry) && propertyEntry2 is BoundPropertyEntry && (!string.IsNullOrEmpty(propertyEntry2.Name) && (SPPageParserFilter.supportedBoundPropertyNames.Contains(propertyEntry2.Name) || (SPPageParserFilter.additionalSupportedBoundPropertyNames != null && SPPageParserFilter.additionalSupportedBoundPropertyNames.Contains(propertyEntry2.Name))));
						}
						if (!flag)
						{
							ULS.SendTraceTag(594588176U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "Blocking control with property traversal markup. [tagName: {0}][propName: {1}][type: {2}]", new object[]
							{
								childBuilder.TagName,
								propertyEntry2.Name,
								propertyEntry2.GetType().Name
							});
							return false;
						}
						ULS.SendTraceTag(594588175U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "Allowing control with property traversal markup. [tagName: {0}][propName: {1}][type: {2}]", new object[]
						{
							childBuilder.TagName,
							propertyEntry2.Name,
							propertyEntry2.GetType().Name
						});
					}
				}
			}
			return true;
		}

		// Token: 0x0600A442 RID: 42050 RVA: 0x00424E88 File Offset: 0x00423088
		private bool DoesPropertyContainSegment(PropertyEntry prop, string segment)
		{
			string[] array = prop.Name.Split(new char[] { '-', '.' });
			return array.Any<string>((string p) => p.Equals(segment, StringComparison.InvariantCultureIgnoreCase));
		}

		// Token: 0x0600A443 RID: 42051 RVA: 0x00424ED2 File Offset: 0x004230D2
		private bool IsTypeOrSubclass(Type typeBase, Type typeOrSubclass)
		{
			return typeOrSubclass.Equals(typeBase) || typeOrSubclass.IsSubclassOf(typeBase);
		}

		// Token: 0x0600A444 RID: 42052 RVA: 0x00424EE8 File Offset: 0x004230E8
		private static string MakeValidClassName(string cacheKey)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(cacheKey))
			{
				if (char.IsDigit(cacheKey[0]))
				{
					stringBuilder.Append('_');
				}
				for (int i = 0; i < cacheKey.Length; i++)
				{
					if (char.IsLetterOrDigit(cacheKey[i]))
					{
						stringBuilder.Append(cacheKey[i]);
					}
					else
					{
						stringBuilder.Append('_');
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600A445 RID: 42053 RVA: 0x00424F58 File Offset: 0x00423158
		private Dictionary<string, Dictionary<string, string>> GetAllowedDirectives()
		{
			if (SPPageParserFilter._allowedDirectives == null)
			{
				Dictionary<string, Dictionary<string, string>> dictionary = new Dictionary<string, Dictionary<string, string>>(SPPageParserFilter._directivesAllowed.Length, StringComparer.OrdinalIgnoreCase);
				string[][] array = new string[][]
				{
					SPPageParserFilter._pageAttributesAllowed,
					SPPageParserFilter._controlAttributesAllowed,
					SPPageParserFilter._masterAttributesAllowed,
					SPPageParserFilter._masterTypeAttributesAllowed,
					SPPageParserFilter._registerAttributesAllowed,
					SPPageParserFilter._previousPageAttributesAllowed,
					SPPageParserFilter._previousPageTypeAttributesAllowed,
					SPPageParserFilter._referenceAttributesAllowed,
					SPPageParserFilter._assemblyAttributesAllowed,
					SPPageParserFilter._importAttributesAllowed,
					SPPageParserFilter._implementsAttributesAllowed
				};
				for (int i = 0; i < SPPageParserFilter._directivesAllowed.Length; i++)
				{
					dictionary.Add(SPPageParserFilter._directivesAllowed[i], this.MakeDirectiveAttributesDictionary(array[i]));
				}
				SPPageParserFilter._allowedDirectives = dictionary;
			}
			return SPPageParserFilter._allowedDirectives;
		}

		// Token: 0x0600A446 RID: 42054 RVA: 0x00425018 File Offset: 0x00423218
		private Dictionary<string, string> MakeDirectiveAttributesDictionary(string[] allowedAttributes)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>(allowedAttributes.Length, StringComparer.OrdinalIgnoreCase);
			foreach (string text in allowedAttributes)
			{
				dictionary.Add(text, null);
			}
			return dictionary;
		}

		// Token: 0x04005E4E RID: 24142
		private static readonly HashSet<string> supportedTypes = SPPageParserFilterStringLiterals.supportedTypes;

		// Token: 0x04005E4F RID: 24143
		private static readonly HashSet<string> supportedSimplePropertyNames = SPPageParserFilterStringLiterals.supportedSimplePropertyNames;

		// Token: 0x04005E50 RID: 24144
		private static readonly HashSet<string> supportedBoundPropertyNames = SPPageParserFilterStringLiterals.supportedBoundPropertyNames;

		// Token: 0x04005E51 RID: 24145
		private static ReadOnlyCollection<string> additionalSupportedSimplePropertyNames = SPFarm.Local.GetGenericAllowedListValues(SPFarm.WebPartSupportedSimplePropertyNamesListName);

		// Token: 0x04005E52 RID: 24146
		private static ReadOnlyCollection<string> additionalSupportedBoundPropertyNames = SPFarm.Local.GetGenericAllowedListValues(SPFarm.WebPartSupportedBoundPropertyNamesListName);

		// Token: 0x04005E53 RID: 24147
		private static string[] _directivesAllowed = new string[]
		{
			"page", "control", "master", "mastertype", "register", "previouspage", "previouspagetype", "reference", "assembly", "import",
			"implements"
		};

		// Token: 0x04005E54 RID: 24148
		private static string[] _pageAttributesAllowed = new string[]
		{
			"autoeventwireup", "buffer", "classname", "clienttarget", "codebehind", "codepage", "compileroptions", "contenttype", "culture", "debug",
			"description", "enabletheming", "enableviewstate", "errorpage", "explicit", "inherits", "language", "lcid", "linepragmas", "maincontentid",
			"maintainscrollpositiononpostback", "masterpagefile", "responsencoding", "smartnavigation", "strict", "stylesheettheme", "targetschema", "theme", "title", "uiculture",
			"warninglevel"
		};

		// Token: 0x04005E55 RID: 24149
		private static string[] _controlAttributesAllowed = new string[]
		{
			"autoeventwireup", "classname", "codebehind", "compileroptions", "debug", "description", "enableviewstate", "explicit", "inherits", "language",
			"linepragmas", "strict", "targetschema", "warninglevel"
		};

		// Token: 0x04005E56 RID: 24150
		private static string[] _masterAttributesAllowed = new string[]
		{
			"autoeventwireup", "classname", "compileroptions", "codebehind", "debug", "description", "enabletheming", "enableviewstate", "explicit", "inherits",
			"language", "linepragmas", "masterpagefile", "strict", "targetschema", "title", "warninglevel"
		};

		// Token: 0x04005E57 RID: 24151
		private static string[] _masterTypeAttributesAllowed = new string[] { "typename", "virtualpath" };

		// Token: 0x04005E58 RID: 24152
		private static string[] _registerAttributesAllowed = new string[] { "assembly", "namespace", "src", "tagprefix", "tagname" };

		// Token: 0x04005E59 RID: 24153
		private static string[] _previousPageAttributesAllowed = new string[] { "typename", "virtualpath" };

		// Token: 0x04005E5A RID: 24154
		private static string[] _previousPageTypeAttributesAllowed = new string[] { "typename", "virtualpath" };

		// Token: 0x04005E5B RID: 24155
		private static string[] _referenceAttributesAllowed = new string[] { "control", "page", "virtualpath" };

		// Token: 0x04005E5C RID: 24156
		private static string[] _assemblyAttributesAllowed = new string[] { "name", "src" };

		// Token: 0x04005E5D RID: 24157
		private static string[] _importAttributesAllowed = new string[] { "namespace" };

		// Token: 0x04005E5E RID: 24158
		private static string[] _implementsAttributesAllowed = new string[] { "interface" };

		// Token: 0x04005E5F RID: 24159
		private SafeControls _safeControls;

		// Token: 0x04005E60 RID: 24160
		private string _cacheKey;

		// Token: 0x04005E61 RID: 24161
		private bool _isAppWeb;

		// Token: 0x04005E62 RID: 24162
		private PageParserSettings _pageParserSettings;

		// Token: 0x04005E63 RID: 24163
		private SafeModeDefaults _safeModeDefaults;

		// Token: 0x04005E64 RID: 24164
		private bool _exclusion;

		// Token: 0x04005E65 RID: 24165
		private bool _IsMasterPage;

		// Token: 0x04005E66 RID: 24166
		private bool _pageContainsWebPartZones;

		// Token: 0x04005E67 RID: 24167
		private bool _ignoreClassName;

		// Token: 0x04005E68 RID: 24168
		private List<string> _allowedUserControlVirtualPaths;

		// Token: 0x04005E69 RID: 24169
		private List<Type> _allowUserControlTypes;

		// Token: 0x04005E6A RID: 24170
		private static Dictionary<string, Dictionary<string, string>> _allowedDirectives;
	}
}
