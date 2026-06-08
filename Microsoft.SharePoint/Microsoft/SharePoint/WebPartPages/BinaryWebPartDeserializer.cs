using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02003001 RID: 12289
	internal class BinaryWebPartDeserializer : BinaryWebPartSerialization
	{
		// Token: 0x1700990E RID: 39182
		// (get) Token: 0x0601DC22 RID: 121890 RVA: 0x00A480F1 File Offset: 0x00A462F1
		protected SPAttachedProperties AttachedProperties
		{
			get
			{
				return this.m_attachedProperties;
			}
		}

		// Token: 0x0601DC23 RID: 121891 RVA: 0x00A480FC File Offset: 0x00A462FC
		internal static BinaryWebPartDeserializer CreateBinaryDeserializer(SPWebPartManager webPartManager, SPSerializationBinderBase serializationBinder, XmlNamespaceManager xmlnsManager, Guid webPartTypeID, string assemblyFullName, string typeFullName, Guid solutionId, string solutionHash, string solutionValidatorsHash, string solutionValidationErrorUrl, string solutionValidationErrorMessage, byte[] userData, byte[] sharedData, string webPartIdProperty, string[] links, bool? safeAgainstScript, Type type, SPWeb spWeb, WebPart applyToControl, BinaryWebPartDeserializerFlag binaryWebPartDeserializerFlags, Guid? storageKey = null, string propertyResources = null)
		{
			BinaryWebPartDeserializer binaryWebPartDeserializer;
			if (type.Equals(typeof(SPUserCodeWebPart)))
			{
				binaryWebPartDeserializer = new SPUserCodeWebPartDeserializer(webPartManager, serializationBinder, xmlnsManager, webPartTypeID, assemblyFullName, typeFullName, solutionId, solutionHash, solutionValidatorsHash, solutionValidationErrorUrl, solutionValidationErrorMessage, userData, sharedData, webPartIdProperty, links, safeAgainstScript, type, spWeb, applyToControl, binaryWebPartDeserializerFlags);
			}
			else if (type.Equals(typeof(ClientWebPart)))
			{
				binaryWebPartDeserializer = new ClientWebPartDeserializer(webPartManager, serializationBinder, xmlnsManager, userData, sharedData, webPartIdProperty, links, type, spWeb, applyToControl, binaryWebPartDeserializerFlags, storageKey, propertyResources);
			}
			else
			{
				binaryWebPartDeserializer = new BinaryWebPartDeserializer(webPartManager, serializationBinder, xmlnsManager, userData, sharedData, webPartIdProperty, links, type, spWeb, applyToControl, binaryWebPartDeserializerFlags, storageKey, propertyResources);
			}
			return binaryWebPartDeserializer;
		}

		// Token: 0x0601DC24 RID: 121892 RVA: 0x00A48198 File Offset: 0x00A46398
		protected BinaryWebPartDeserializer(SPWebPartManager webPartManager, SPSerializationBinderBase serializationBinder, XmlNamespaceManager xmlnsManager, byte[] userData, byte[] sharedData, string webPartIdProperty, string[] links, Type type, SPWeb spWeb, WebPart applyToControl, BinaryWebPartDeserializerFlag binaryWebPartDeserializerFlags, Guid? storageKey = null, string propertyResources = null)
			: base(webPartManager)
		{
			this.m_serializationBinder = serializationBinder;
			this.m_xmlnsManager = xmlnsManager;
			this.m_userData = userData;
			this.m_sharedData = sharedData;
			this.m_webPartIdProperty = webPartIdProperty;
			this.m_links = links;
			this.m_storageKey = ((storageKey == null) ? Guid.Empty : storageKey.Value);
			this.m_propertyResources = propertyResources;
			this.m_type = type;
			this.m_web = spWeb;
			this.m_applyToControl = applyToControl;
			this.m_binaryWebPartDeserializerFlags = binaryWebPartDeserializerFlags;
			this.m_attachedProperties = ((webPartManager != null) ? (this.m_attachedProperties = webPartManager.AttachedProperties) : null);
		}

		// Token: 0x0601DC25 RID: 121893 RVA: 0x00A4823C File Offset: 0x00A4643C
		internal virtual WebPart Deserialize()
		{
			string[] links = this.m_links;
			WebPart webPart = this.LoadInitialWebPart();
			ITrackingPersonalizable trackingPersonalizable = null;
			if (!this.m_binaryWebPartDeserializerFlags.HasFlag(BinaryWebPartDeserializerFlag.DataNeedsValidation))
			{
				trackingPersonalizable = webPart as ITrackingPersonalizable;
			}
			if (trackingPersonalizable != null)
			{
				trackingPersonalizable.BeginLoad();
			}
			try
			{
				if (this.SharedObjects != null)
				{
					this.Scope = PersonalizationScope.Shared;
					this.ApplyPropertyState(webPart);
				}
				if (!string.IsNullOrEmpty(this.m_webPartIdProperty))
				{
					webPart.ID = this.m_webPartIdProperty;
				}
				if (this.UserObjects != null)
				{
					this.Scope = PersonalizationScope.User;
					this.ApplyPropertyState(webPart);
				}
				if (this.AttachedProperties != null)
				{
					Dictionary<string, SPPersonalizablePropertyEntry> personalizableProperties = this.GetPersonalizableProperties();
					bool isMultilingual = base.WebPartManager.Web.IsMultilingual;
					XmlDocument xmlDocument = null;
					if (isMultilingual && (ulong)base.WebPartManager.Web.Language == (ulong)((long)CultureInfo.CurrentUICulture.LCID) && !string.IsNullOrEmpty(this.m_propertyResources))
					{
						xmlDocument = new XmlDocument();
						using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(this.m_propertyResources)))
						{
							xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
							xmlDocument.Load(xmlTextReader);
						}
					}
					foreach (KeyValuePair<string, SPPersonalizablePropertyEntry> keyValuePair in personalizableProperties)
					{
						try
						{
							SPPersonalizablePropertyEntry value = keyValuePair.Value;
							if (!(webPart is IListWebPart) || (!(value.Name == "TemplateName") && !(value.Name == "ShowToolbarWithRibbon") && !(value.Name == "ListViewXml") && !(value.Name == "ViewContentTypeId") && !(value.Name == "GhostedXslLink") && !(value.Name == "BaseXsltHashKey")))
							{
								object obj = value.GetValue(webPart);
								XmlNode xmlNode = obj as XmlNode;
								string text;
								if (xmlNode != null)
								{
									text = xmlNode.InnerText;
								}
								else
								{
									text = obj as string;
								}
								if ((isMultilingual && value.GetMultilingualAttribute() != null) || (!string.IsNullOrEmpty(text) && text.Contains("$Resources")))
								{
									if (value.GetMultilingualAttribute() != null)
									{
										SPAttachedProperty spattachedProperty = new SPAttachedProperty(obj, false, PersonalizationScope.Shared);
										this.AttachedProperties.Set(webPart, value.Name + "Resource", spattachedProperty);
									}
									if (isMultilingual)
									{
										string text2 = null;
										if ((ulong)base.WebPartManager.Web.Language == (ulong)((long)CultureInfo.CurrentUICulture.LCID))
										{
											if (xmlDocument != null)
											{
												XmlNode xmlNode2 = xmlDocument.SelectSingleNode(string.Concat(new object[] { "*/R[@Name='_WP{", this.m_storageKey, "}", value.Name, "']" }));
												if (xmlNode2 != null)
												{
													text2 = xmlNode2.Attributes["Value"].Value;
												}
											}
										}
										else
										{
											SPUserResource spuserResource = base.WebPartManager.Web.UserResources[string.Concat(new object[] { "_WP{", this.m_storageKey, "}", value.Name })];
											if (spuserResource != null)
											{
												text2 = spuserResource.Value;
											}
										}
										text = ((text2 != null) ? text2 : SPUtility.GetLocalizedString(text, null, (uint)CultureInfo.CurrentUICulture.LCID));
									}
									else
									{
										text = SPUtility.GetLocalizedString(text, null, base.WebPartManager.Web.Language);
									}
									if (xmlNode != null)
									{
										xmlNode.InnerText = text;
										obj = xmlNode;
									}
									else
									{
										obj = text;
									}
									value.SetValue(webPart, obj);
								}
							}
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(794889U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, "Attemping to get/set property {0} for WebPart {1} returned error {2}.", new object[]
							{
								keyValuePair.Value.Name,
								webPart.GetType().AssemblyQualifiedName,
								ex.Message
							});
						}
					}
				}
				if (links != null && PersonalizationScope.Shared == base.WebPartManager.Scope)
				{
					((SPWebPartPersonalization)base.WebPartManager.Personalization).SetWebPartDirty(webPart);
				}
				if (this.IPersonalizableProperties != null)
				{
					IPersonalizable personalizable = webPart as IPersonalizable;
					if (personalizable != null)
					{
						personalizable.Load(this.IPersonalizableProperties);
					}
				}
				this.OnPostApplyProperties(webPart);
				IDictionary unknownProperties = this.UnknownProperties;
				if (unknownProperties != null)
				{
					IVersioningPersonalizable versioningPersonalizable = webPart as IVersioningPersonalizable;
					if (versioningPersonalizable != null)
					{
						versioningPersonalizable.Load(unknownProperties);
					}
				}
			}
			finally
			{
				if (trackingPersonalizable != null)
				{
					trackingPersonalizable.EndLoad();
				}
			}
			if (this.m_exportToWspAsBlob)
			{
				this.ApplyAttachedProperty(webPart, false, PersonalizationScope.Shared, "ExportToWspAsBlob", null);
			}
			return webPart;
		}

		// Token: 0x0601DC26 RID: 121894 RVA: 0x00A48738 File Offset: 0x00A46938
		protected virtual Dictionary<string, SPPersonalizablePropertyEntry> GetPersonalizableProperties()
		{
			return SPWebPartReflectionHelper.GetPersonalizableProperties(this.m_type);
		}

		// Token: 0x0601DC27 RID: 121895 RVA: 0x00A48745 File Offset: 0x00A46945
		protected virtual Dictionary<string, PropertyInfo> GetNonPersonalizableProperties()
		{
			return SPWebPartReflectionHelper.GetNonPersonalizableProperties(this.m_type);
		}

		// Token: 0x0601DC28 RID: 121896 RVA: 0x00A48754 File Offset: 0x00A46954
		protected virtual void ApplyPersonalizedProperty(Control control, SPPersonalizablePropertyEntry propertyEntry, PersonalizationScope scope, string name, object value)
		{
			if (propertyEntry != null)
			{
				try
				{
					propertyEntry.SetValue(control, value);
					return;
				}
				catch
				{
					if (this.m_binaryWebPartDeserializerFlags.HasFlag(BinaryWebPartDeserializerFlag.IVersioningSupportForPropertySetValueErrors))
					{
						this.AddUnknownProperty(name, value);
						return;
					}
					throw;
				}
			}
			this.AddUnknownProperty(name, value);
		}

		// Token: 0x0601DC29 RID: 121897 RVA: 0x00A487B4 File Offset: 0x00A469B4
		protected virtual void ApplyAttachedProperty(Control control, bool isPersonalizable, PersonalizationScope scope, string name, object value)
		{
			if (this.m_attachedProperties != null)
			{
				SPAttachedProperty spattachedProperty = new SPAttachedProperty(value, isPersonalizable, scope);
				this.m_attachedProperties.Set(control, name, spattachedProperty);
			}
		}

		// Token: 0x0601DC2A RID: 121898 RVA: 0x00A487E2 File Offset: 0x00A469E2
		protected virtual WebPart GetInitialControlForDeserialization(Type type)
		{
			if (this.m_applyToControl == null)
			{
				this.m_applyToControl = SPWebPartReflectionHelper.GetDefaultControl(type);
			}
			return this.m_applyToControl;
		}

		// Token: 0x0601DC2B RID: 121899 RVA: 0x00A487FE File Offset: 0x00A469FE
		protected virtual void OnPostApplyProperties(WebPart webPart)
		{
		}

		// Token: 0x1700990F RID: 39183
		// (get) Token: 0x0601DC2C RID: 121900 RVA: 0x00A48800 File Offset: 0x00A46A00
		protected BinaryWebPartDeserializerFlag BinaryWebPartDeserializerFlags
		{
			get
			{
				return this.m_binaryWebPartDeserializerFlags;
			}
		}

		// Token: 0x17009910 RID: 39184
		// (get) Token: 0x0601DC2D RID: 121901 RVA: 0x00A48808 File Offset: 0x00A46A08
		protected SPSerializationBinderBase SerializationBinder
		{
			get
			{
				return this.m_serializationBinder;
			}
		}

		// Token: 0x17009911 RID: 39185
		// (get) Token: 0x0601DC2E RID: 121902 RVA: 0x00A48810 File Offset: 0x00A46A10
		private IDictionary UnknownProperties
		{
			get
			{
				return this.m_unknownProperties;
			}
		}

		// Token: 0x17009912 RID: 39186
		// (get) Token: 0x0601DC2F RID: 121903 RVA: 0x00A48818 File Offset: 0x00A46A18
		// (set) Token: 0x0601DC30 RID: 121904 RVA: 0x00A48820 File Offset: 0x00A46A20
		private PersonalizationDictionary IPersonalizableProperties
		{
			get
			{
				return this.m_iPersonalizableProperties;
			}
			set
			{
				this.m_iPersonalizableProperties = value;
			}
		}

		// Token: 0x17009913 RID: 39187
		// (get) Token: 0x0601DC31 RID: 121905 RVA: 0x00A48829 File Offset: 0x00A46A29
		// (set) Token: 0x0601DC32 RID: 121906 RVA: 0x00A48831 File Offset: 0x00A46A31
		internal bool HasNonPersonalizable
		{
			get
			{
				return this.m_HasNonPersonalizable;
			}
			set
			{
				this.m_HasNonPersonalizable = value;
			}
		}

		// Token: 0x17009914 RID: 39188
		// (get) Token: 0x0601DC33 RID: 121907 RVA: 0x00A4883A File Offset: 0x00A46A3A
		// (set) Token: 0x0601DC34 RID: 121908 RVA: 0x00A48842 File Offset: 0x00A46A42
		internal bool HasAttachedProperties
		{
			get
			{
				return this.m_HasAttachedProperties;
			}
			set
			{
				this.m_HasAttachedProperties = value;
			}
		}

		// Token: 0x0601DC35 RID: 121909 RVA: 0x00A4884B File Offset: 0x00A46A4B
		private void AddUnknownProperty(string name, object value)
		{
			if (this.m_unknownProperties == null)
			{
				this.m_unknownProperties = new HybridDictionary(2);
			}
			this.m_unknownProperties.Add(name, value);
		}

		// Token: 0x0601DC36 RID: 121910 RVA: 0x00A48870 File Offset: 0x00A46A70
		private void ApplyPropertyState(Control control)
		{
			PersonalizationScope scope = this.Scope;
			if (2 == this.SerializationMajorVersion && (3 == this.SerializationMinorVersion || 2 == this.SerializationMinorVersion))
			{
				string text = string.Empty;
				while (this.GetNextSegment())
				{
					int i;
					switch (this.GetSegmentType())
					{
					case 0:
						break;
					case 1:
					{
						Dictionary<string, PropertyInfo> nonPersonalizableProperties = this.GetNonPersonalizableProperties();
						i = this.ObjectCount();
						try
						{
							if (i > 0)
							{
								this.m_exportToWspAsBlob = true;
							}
							while (i > 0)
							{
								text = BinaryWebPartSerialization.ResolveTokenizedString(this);
								object obj = this.GetNextObject();
								PropertyInfo propertyInfo;
								if (!nonPersonalizableProperties.TryGetValue(text, out propertyInfo) || (this.m_binaryWebPartDeserializerFlags.HasFlag(BinaryWebPartDeserializerFlag.TreatPropertyNamesAsCaseSensitive) && string.CompareOrdinal(text, propertyInfo.Name) != 0))
								{
									bool flag = true;
									bool flag2 = this.m_type.FullName.Equals("Microsoft.ReportingServices.SharePoint.UI.WebParts.ReportViewerWebPart");
									flag2 &= !SPKillSwitch.IsActivated(new Guid("a7863c78-34f4-485a-891e-0f82c708060f"), "12/3/2015", "SPPPLAT_ReportViewerWebPartDeserialization");
									if (flag2)
									{
										Dictionary<string, SPPersonalizablePropertyEntry> personalizableProperties = this.GetPersonalizableProperties();
										SPPersonalizablePropertyEntry sppersonalizablePropertyEntry;
										if (personalizableProperties.TryGetValue(text, out sppersonalizablePropertyEntry))
										{
											sppersonalizablePropertyEntry.SetValue(control, obj);
											flag = false;
										}
									}
									if (flag)
									{
										this.AddUnknownProperty(text, obj);
									}
								}
								else
								{
									try
									{
										propertyInfo.SetValue(control, obj, null);
									}
									catch
									{
										if (!this.m_binaryWebPartDeserializerFlags.HasFlag(BinaryWebPartDeserializerFlag.IVersioningSupportForPropertySetValueErrors))
										{
											throw;
										}
										this.AddUnknownProperty(text, obj);
									}
								}
								i -= 2;
							}
							continue;
						}
						catch (Exception ex)
						{
							throw new WebPartPageUserException(string.Concat(new string[]
							{
								WebPartPageResource.GetString("PropertySetError"),
								control.GetType().FullName,
								":",
								text,
								" - ",
								ex.Message
							}));
						}
						break;
					}
					case 2:
						goto IL_02E2;
					case 3:
						i = this.ObjectCount();
						if (i > 0)
						{
							this.m_exportToWspAsBlob = true;
						}
						while (i > 0)
						{
							text = BinaryWebPartSerialization.ResolveTokenizedString(this);
							object obj = this.GetNextObject();
							this.ApplyAttachedProperty(control, true, scope, text, obj);
							i -= 2;
						}
						continue;
					case 4:
						if (this.Links == null || PersonalizationScope.Shared != scope)
						{
							this.SkipSegment();
							continue;
						}
						for (i = this.ObjectCount(); i > 0; i--)
						{
							int num = (int)this.GetNextObject();
							object obj2 = this.SharedObjects[num];
							obj2 = this.UpdateLinks(obj2);
							this.SharedObjects[num] = obj2;
						}
						continue;
					default:
						continue;
					}
					Dictionary<string, SPPersonalizablePropertyEntry> personalizableProperties2 = this.GetPersonalizableProperties();
					i = this.ObjectCount();
					try
					{
						while (i > 0)
						{
							text = BinaryWebPartSerialization.ResolveTokenizedString(this);
							object obj = this.GetNextObject();
							SPPersonalizablePropertyEntry sppersonalizablePropertyEntry2;
							if (!personalizableProperties2.TryGetValue(text, out sppersonalizablePropertyEntry2) || (this.m_binaryWebPartDeserializerFlags.HasFlag(BinaryWebPartDeserializerFlag.TreatPropertyNamesAsCaseSensitive) && string.CompareOrdinal(text, sppersonalizablePropertyEntry2.Name) != 0))
							{
								sppersonalizablePropertyEntry2 = null;
							}
							this.ApplyPersonalizedProperty(control, sppersonalizablePropertyEntry2, scope, text, obj);
							i -= 2;
						}
						continue;
					}
					catch (Exception ex2)
					{
						throw new WebPartPageUserException(string.Concat(new string[]
						{
							WebPartPageResource.GetString("PropertySetError"),
							control.GetType().FullName,
							":",
							text,
							" - ",
							ex2.Message
						}));
					}
					IL_02E2:
					PersonalizationDictionary personalizationDictionary = this.IPersonalizableProperties;
					i = this.ObjectCount();
					if (personalizationDictionary == null)
					{
						personalizationDictionary = new PersonalizationDictionary(i * 2);
						this.IPersonalizableProperties = personalizationDictionary;
					}
					while (i > 0)
					{
						text = (string)this.GetNextObject();
						object obj = this.GetNextObject();
						PersonalizationEntry personalizationEntry = new PersonalizationEntry(obj, scope);
						personalizationDictionary[text] = personalizationEntry;
						i -= 2;
					}
				}
			}
		}

		// Token: 0x0601DC37 RID: 121911 RVA: 0x00A48C44 File Offset: 0x00A46E44
		protected virtual WebPart LoadInitialWebPart()
		{
			WebPart webPart = null;
			bool flag = false;
			bool flag2 = false;
			if (this.m_sharedData != null)
			{
				this.m_sharedMajorVersion = (int)this.m_sharedData[0];
				this.m_sharedMinorVersion = (int)this.m_sharedData[1];
				if (1 == this.m_sharedMajorVersion && 5 == this.m_sharedMinorVersion)
				{
					flag2 = true;
				}
			}
			if (this.m_userData != null)
			{
				this.m_userMajorVersion = (int)this.m_userData[0];
				this.m_userMinorVersion = (int)this.m_userData[1];
				if (1 == this.m_userMajorVersion && 5 == this.m_userMinorVersion)
				{
					flag = true;
				}
			}
			else
			{
				flag = flag2;
			}
			if (this.m_sharedData == null)
			{
				flag2 = flag;
			}
			if (!flag2)
			{
				if (!flag)
				{
					goto IL_0109;
				}
			}
			try
			{
				webPart = WebPart.ParseCompressed(base.WebPartManager, this.m_xmlnsManager, flag ? this.m_userData : null, flag2 ? this.m_sharedData : null, this.m_links, this.m_type, this.m_web);
				if (SPWebPartManager.GetEffectiveWebPartType(this.m_type, SerializationTarget.Store) == EffectiveWebPartType.AspNet)
				{
					EffectedProperties effectedProperties;
					if (!flag2)
					{
						effectedProperties = EffectedProperties.User;
					}
					else if (!flag)
					{
						effectedProperties = EffectedProperties.Shared;
					}
					else
					{
						effectedProperties = EffectedProperties.All;
					}
					WSSProps.SetIsDirty(webPart, effectedProperties, this.m_attachedProperties);
				}
			}
			catch
			{
				if (this.m_sharedData != null || this.m_userData != null)
				{
					throw;
				}
			}
			IL_0109:
			if (!flag2 || !flag)
			{
				if (!flag && this.m_userData != null)
				{
					this.m_userObjects = BinaryWebPartSerialization.ByteArrayToObjectArray(this.SerializationBinder, this.m_userData);
					this.m_userMajorVersion = (int)this.m_userObjects[0];
					this.m_userMinorVersion = (int)this.m_userObjects[1];
				}
				if (!flag2 && this.m_sharedData != null)
				{
					this.m_sharedObjects = BinaryWebPartSerialization.ByteArrayToObjectArray(this.SerializationBinder, this.m_sharedData);
					this.m_sharedMajorVersion = (int)this.m_sharedObjects[0];
					this.m_sharedMinorVersion = (int)this.m_sharedObjects[1];
				}
				webPart = this.GetInitialControlForDeserialization(this.m_type);
				if (this.m_links != null && this.m_attachedProperties != null)
				{
					WSSProps.SetIsDirty(webPart, EffectedProperties.Shared, this.m_attachedProperties);
				}
			}
			return webPart;
		}

		// Token: 0x17009915 RID: 39189
		// (get) Token: 0x0601DC38 RID: 121912 RVA: 0x00A48E30 File Offset: 0x00A47030
		internal string[] Links
		{
			get
			{
				return this.m_links;
			}
		}

		// Token: 0x17009916 RID: 39190
		// (get) Token: 0x0601DC39 RID: 121913 RVA: 0x00A48E38 File Offset: 0x00A47038
		internal object[] UserObjects
		{
			get
			{
				return this.m_userObjects;
			}
		}

		// Token: 0x17009917 RID: 39191
		// (get) Token: 0x0601DC3A RID: 121914 RVA: 0x00A48E40 File Offset: 0x00A47040
		internal object[] SharedObjects
		{
			get
			{
				return this.m_sharedObjects;
			}
		}

		// Token: 0x17009918 RID: 39192
		// (get) Token: 0x0601DC3B RID: 121915 RVA: 0x00A48E48 File Offset: 0x00A47048
		// (set) Token: 0x0601DC3C RID: 121916 RVA: 0x00A48E50 File Offset: 0x00A47050
		internal PersonalizationScope Scope
		{
			get
			{
				return this.m_scope;
			}
			set
			{
				this.m_scope = value;
				this.m_activeObjects = ((this.m_scope == PersonalizationScope.User) ? this.m_userObjects : this.m_sharedObjects);
				this.m_index = 3;
			}
		}

		// Token: 0x17009919 RID: 39193
		// (get) Token: 0x0601DC3D RID: 121917 RVA: 0x00A48E7C File Offset: 0x00A4707C
		internal int SerializationMajorVersion
		{
			get
			{
				if (this.m_scope != PersonalizationScope.User)
				{
					return this.m_sharedMajorVersion;
				}
				return this.m_userMajorVersion;
			}
		}

		// Token: 0x1700991A RID: 39194
		// (get) Token: 0x0601DC3E RID: 121918 RVA: 0x00A48E93 File Offset: 0x00A47093
		internal int SerializationMinorVersion
		{
			get
			{
				if (this.m_scope != PersonalizationScope.User)
				{
					return this.m_sharedMinorVersion;
				}
				return this.m_userMinorVersion;
			}
		}

		// Token: 0x0601DC3F RID: 121919 RVA: 0x00A48EAC File Offset: 0x00A470AC
		internal bool GetNextSegment()
		{
			if (this.m_activeObjects != null && this.m_index >= this.m_activeObjects.Length)
			{
				return false;
			}
			this.m_segmentType = ((this.m_activeObjects[this.m_index] is BinaryWebPartSerializer.SegmentType) ? ((short)((BinaryWebPartSerializer.SegmentType)this.m_activeObjects[this.m_index++])) : ((short)this.m_activeObjects[this.m_index++]));
			while (this.m_segmentType >= 5)
			{
				this.m_index += 1 + (int)this.m_activeObjects[this.m_index];
				if (this.m_index >= this.m_activeObjects.Length)
				{
					return false;
				}
				this.m_segmentType = ((this.m_activeObjects[this.m_index] is BinaryWebPartSerializer.SegmentType) ? ((short)((BinaryWebPartSerializer.SegmentType)this.m_activeObjects[this.m_index++])) : ((short)this.m_activeObjects[this.m_index++]));
			}
			return true;
		}

		// Token: 0x0601DC40 RID: 121920 RVA: 0x00A48FC4 File Offset: 0x00A471C4
		internal void SkipSegment()
		{
			this.m_index += 1 + (int)this.m_activeObjects[this.m_index];
		}

		// Token: 0x0601DC41 RID: 121921 RVA: 0x00A48FE7 File Offset: 0x00A471E7
		internal short GetSegmentType()
		{
			return this.m_segmentType;
		}

		// Token: 0x0601DC42 RID: 121922 RVA: 0x00A48FF0 File Offset: 0x00A471F0
		internal int ObjectCount()
		{
			this.m_count = (int)this.m_activeObjects[this.m_index++];
			return this.m_count;
		}

		// Token: 0x0601DC43 RID: 121923 RVA: 0x00A49028 File Offset: 0x00A47228
		internal object GetNextObject()
		{
			return this.m_activeObjects[this.m_index++];
		}

		// Token: 0x0601DC44 RID: 121924 RVA: 0x00A49050 File Offset: 0x00A47250
		private string GetNextLink()
		{
			if (this.Links != null)
			{
				return this.Links[this.m_linkIndex++];
			}
			return null;
		}

		// Token: 0x0601DC45 RID: 121925 RVA: 0x00A49080 File Offset: 0x00A47280
		protected virtual object UpdateLinks(object value)
		{
			BinaryWebPartSerializerHelper.GetNextLinkMethod getNextLinkMethod = new BinaryWebPartSerializerHelper.GetNextLinkMethod(this.GetNextLink);
			return BinaryWebPartSerializerHelper.UpdateLinks(value, getNextLinkMethod);
		}

		// Token: 0x04018EE0 RID: 102112
		private SPSerializationBinderBase m_serializationBinder;

		// Token: 0x04018EE1 RID: 102113
		private XmlNamespaceManager m_xmlnsManager;

		// Token: 0x04018EE2 RID: 102114
		private SPWeb m_web;

		// Token: 0x04018EE3 RID: 102115
		private WebPart m_applyToControl;

		// Token: 0x04018EE4 RID: 102116
		private BinaryWebPartDeserializerFlag m_binaryWebPartDeserializerFlags;

		// Token: 0x04018EE5 RID: 102117
		private Type m_type;

		// Token: 0x04018EE6 RID: 102118
		private byte[] m_userData;

		// Token: 0x04018EE7 RID: 102119
		private byte[] m_sharedData;

		// Token: 0x04018EE8 RID: 102120
		private string[] m_links;

		// Token: 0x04018EE9 RID: 102121
		private Guid m_storageKey;

		// Token: 0x04018EEA RID: 102122
		private string m_propertyResources;

		// Token: 0x04018EEB RID: 102123
		private SPAttachedProperties m_attachedProperties;

		// Token: 0x04018EEC RID: 102124
		private IDictionary m_unknownProperties;

		// Token: 0x04018EED RID: 102125
		private PersonalizationDictionary m_iPersonalizableProperties;

		// Token: 0x04018EEE RID: 102126
		private int m_sharedMajorVersion;

		// Token: 0x04018EEF RID: 102127
		private int m_sharedMinorVersion;

		// Token: 0x04018EF0 RID: 102128
		private object[] m_sharedObjects;

		// Token: 0x04018EF1 RID: 102129
		private int m_userMajorVersion;

		// Token: 0x04018EF2 RID: 102130
		private int m_userMinorVersion;

		// Token: 0x04018EF3 RID: 102131
		private object[] m_userObjects;

		// Token: 0x04018EF4 RID: 102132
		private string m_webPartIdProperty;

		// Token: 0x04018EF5 RID: 102133
		private int m_linkIndex;

		// Token: 0x04018EF6 RID: 102134
		private PersonalizationScope m_scope;

		// Token: 0x04018EF7 RID: 102135
		private object[] m_activeObjects;

		// Token: 0x04018EF8 RID: 102136
		private int m_index;

		// Token: 0x04018EF9 RID: 102137
		private int m_count;

		// Token: 0x04018EFA RID: 102138
		private bool m_exportToWspAsBlob;

		// Token: 0x04018EFB RID: 102139
		private short m_segmentType;

		// Token: 0x04018EFC RID: 102140
		private bool m_HasNonPersonalizable;

		// Token: 0x04018EFD RID: 102141
		private bool m_HasAttachedProperties;

		// Token: 0x02003002 RID: 12290
		private enum SerializedObjectLocations : byte
		{
			// Token: 0x04018EFF RID: 102143
			MajorVersion,
			// Token: 0x04018F00 RID: 102144
			MinorVersion,
			// Token: 0x04018F01 RID: 102145
			SegmentCount,
			// Token: 0x04018F02 RID: 102146
			FirstSegmentType
		}
	}
}
