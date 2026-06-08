using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FB3 RID: 4019
	internal class SafeAssemblyInfo
	{
		// Token: 0x0600A357 RID: 41815 RVA: 0x0041F775 File Offset: 0x0041D975
		internal SafeAssemblyInfo()
		{
			this._typeInfoDictionary = new Dictionary<string, SafeTypeData>();
			this._wildCardNamespacesDictionary = new Dictionary<string, SafeTypeData>();
		}

		// Token: 0x170031BC RID: 12732
		// (get) Token: 0x0600A358 RID: 41816 RVA: 0x0041F793 File Offset: 0x0041D993
		internal Dictionary<string, SafeTypeData> TypeInfoDictionary
		{
			get
			{
				return this._typeInfoDictionary;
			}
		}

		// Token: 0x170031BD RID: 12733
		// (get) Token: 0x0600A359 RID: 41817 RVA: 0x0041F79B File Offset: 0x0041D99B
		internal Dictionary<string, SafeTypeData> WildCardNamespacesDictionary
		{
			get
			{
				return this._wildCardNamespacesDictionary;
			}
		}

		// Token: 0x170031BE RID: 12734
		// (get) Token: 0x0600A35A RID: 41818 RVA: 0x0041F7A3 File Offset: 0x0041D9A3
		// (set) Token: 0x0600A35B RID: 41819 RVA: 0x0041F7AB File Offset: 0x0041D9AB
		internal Assembly Assembly
		{
			get
			{
				return this._assembly;
			}
			set
			{
				this._assembly = value;
			}
		}

		// Token: 0x170031BF RID: 12735
		// (get) Token: 0x0600A35C RID: 41820 RVA: 0x0041F7B4 File Offset: 0x0041D9B4
		internal bool AssemblyHasSafeControl
		{
			get
			{
				return this._assemblyHasSafeControl;
			}
		}

		// Token: 0x0600A35D RID: 41821 RVA: 0x0041F7BC File Offset: 0x0041D9BC
		internal void AddSafeControlConfigEntry(SafeControlConfigTypeEntry safeConfigTypeEntry)
		{
			Dictionary<string, SafeTypeData> dictionary;
			string text;
			if ("*" == safeConfigTypeEntry.TypeName)
			{
				dictionary = this.WildCardNamespacesDictionary;
				text = safeConfigTypeEntry.Namespace;
				if (safeConfigTypeEntry.IsSafe)
				{
					this._hasSafeWildcardNamepace = true;
				}
			}
			else
			{
				dictionary = this.TypeInfoDictionary;
				text = safeConfigTypeEntry.Namespace + "." + safeConfigTypeEntry.TypeName;
			}
			SafeTypeData safeTypeData;
			if (dictionary.TryGetValue(text, out safeTypeData))
			{
				safeTypeData.SafeControlConfigTypeEntries.Add(safeConfigTypeEntry);
				if (!safeConfigTypeEntry.IsSafe)
				{
					safeTypeData.IsSafe = false;
					safeTypeData.UnsafeErrorMessage = safeConfigTypeEntry.UnsafeErrorMessage;
				}
				if (!safeConfigTypeEntry.SafeForAppWeb)
				{
					safeTypeData.SafeForAppWeb = false;
				}
				if (!safeConfigTypeEntry.AllowRemoteDesigner)
				{
					safeTypeData.AllowRemoteDesigner = false;
				}
				if (!safeConfigTypeEntry.SafeAgainstScript)
				{
					safeTypeData.SafeAgainstScript = false;
				}
				if (!safeConfigTypeEntry.AllowPropertiesTraversal)
				{
					safeTypeData.AllowPropertiesTraversal = false;
					return;
				}
			}
			else
			{
				safeTypeData = new SafeTypeData();
				safeTypeData.SafeControlConfigTypeEntries = new List<SafeControlConfigTypeEntry>(2);
				safeTypeData.SafeControlConfigTypeEntries.Add(safeConfigTypeEntry);
				safeTypeData.IsSafe = safeConfigTypeEntry.IsSafe;
				safeTypeData.SafeForAppWeb = safeConfigTypeEntry.SafeForAppWeb;
				safeTypeData.AllowRemoteDesigner = safeConfigTypeEntry.AllowRemoteDesigner;
				safeTypeData.SafeAgainstScript = safeConfigTypeEntry.SafeAgainstScript;
				safeTypeData.AllowPropertiesTraversal = safeConfigTypeEntry.AllowPropertiesTraversal;
				safeTypeData.UnsafeErrorMessage = safeConfigTypeEntry.UnsafeErrorMessage;
				dictionary[text] = safeTypeData;
			}
		}

		// Token: 0x0600A35E RID: 41822 RVA: 0x0041F8F8 File Offset: 0x0041DAF8
		internal void InitializeTypeIds(MD5HashProvider md5Provider, Dictionary<Guid, GuidMapToTypeEntry> guidToSafeControl, Dictionary<Guid, GuidMapToTypeEntry> guidToUnSafeControl)
		{
			SafeAssemblyInfo.InitializeTypeIdsCallback initializeTypeIdsCallback = new SafeAssemblyInfo.InitializeTypeIdsCallback(this, md5Provider, guidToSafeControl, guidToUnSafeControl);
			this.EnumAssemblyTypes(initializeTypeIdsCallback, true);
		}

		// Token: 0x0600A35F RID: 41823 RVA: 0x0041F918 File Offset: 0x0041DB18
		internal void InitializeCustomControlList(DataTable dt)
		{
			SafeAssemblyInfo.InitializeCustomControlListCallback initializeCustomControlListCallback = new SafeAssemblyInfo.InitializeCustomControlListCallback(this, dt);
			this.EnumAssemblyTypes(initializeCustomControlListCallback, false);
		}

		// Token: 0x0600A360 RID: 41824 RVA: 0x0041F938 File Offset: 0x0041DB38
		private void EnumAssemblyTypes(SafeAssemblyInfo.EnumSafeTypeCallback addSafeTypeCallback, bool logExceptions)
		{
			if (null != this.Assembly)
			{
				Dictionary<Type, string> dictionary = null;
				foreach (string text in this.TypeInfoDictionary.Keys)
				{
					SafeTypeData safeTypeData = this.TypeInfoDictionary[text];
					try
					{
						Type type = this.Assembly.GetType(text, true, false);
						if (dictionary == null)
						{
							dictionary = new Dictionary<Type, string>();
						}
						dictionary[type] = null;
						if (addSafeTypeCallback.IsTypeSafe(type, safeTypeData))
						{
							addSafeTypeCallback.AddSafeType(type, safeTypeData);
						}
						else
						{
							addSafeTypeCallback.AddUnSafeType(type, safeTypeData);
						}
					}
					catch (Exception ex)
					{
						try
						{
							if (logExceptions)
							{
								ULS.SendTraceTag(1701671988U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, string.Concat(new string[]
								{
									"Error initializing Safe control - Assembly:",
									this.Assembly.FullName,
									" TypeName: ",
									text,
									" Error: ",
									ex.Message
								}));
							}
						}
						catch
						{
						}
						if (safeTypeData != null && !safeTypeData.IsSafe)
						{
							throw new WebPartPageUserException(SPResource.GetString("SafeModeFailedInitialize", new object[0]));
						}
					}
				}
				if (this._hasSafeWildcardNamepace)
				{
					Type[] array = null;
					try
					{
						array = this.Assembly.GetTypes();
					}
					catch (ReflectionTypeLoadException ex2)
					{
						array = ex2.Types;
						if (logExceptions)
						{
							foreach (Exception ex3 in ex2.LoaderExceptions)
							{
								ULS.SendTraceTag(1701671989U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, string.Concat(new object[] { "SafeControl load exception:", this.Assembly, " Exception: ", ex3.Message }));
							}
						}
					}
					if (array != null)
					{
						foreach (Type type2 in array)
						{
							SafeTypeData safeTypeData2 = null;
							try
							{
								if (null != type2 && type2.Namespace != null && this.WildCardNamespacesDictionary.TryGetValue(type2.Namespace, out safeTypeData2) && (dictionary == null || !dictionary.ContainsKey(type2)))
								{
									if (addSafeTypeCallback.IsTypeSafe(type2, safeTypeData2))
									{
										addSafeTypeCallback.AddSafeType(type2, safeTypeData2);
									}
									else
									{
										addSafeTypeCallback.AddUnSafeType(type2, safeTypeData2);
									}
								}
							}
							catch (FileNotFoundException)
							{
							}
							catch (Exception ex4)
							{
								try
								{
									if (logExceptions)
									{
										ULS.SendTraceTag(1701671990U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, string.Concat(new string[]
										{
											"Error initializing Safe control - Assembly:",
											this.Assembly.FullName,
											" TypeName: ",
											type2.FullName,
											" Error: ",
											ex4.Message
										}));
									}
								}
								catch
								{
								}
								if (safeTypeData2 != null && !safeTypeData2.IsSafe)
								{
									throw new WebPartPageUserException(SPResource.GetString("SafeModeFailedInitialize", new object[0]));
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0600A361 RID: 41825 RVA: 0x0041FC78 File Offset: 0x0041DE78
		internal SafeTypeData FindTypeEntryInfo(Type type)
		{
			return this.FindTypeEntryInfo(type.FullName, type.Namespace);
		}

		// Token: 0x0600A362 RID: 41826 RVA: 0x0041FC9C File Offset: 0x0041DE9C
		internal SafeTypeData FindTypeEntryInfo(string typeFullName, string typeNamespace)
		{
			SafeTypeData safeTypeData = null;
			if (!this.TypeInfoDictionary.TryGetValue(typeFullName, out safeTypeData))
			{
				this.WildCardNamespacesDictionary.TryGetValue(typeNamespace, out safeTypeData);
			}
			return safeTypeData;
		}

		// Token: 0x0600A363 RID: 41827 RVA: 0x0041FCCC File Offset: 0x0041DECC
		internal void AddSafeControlTypeId(MD5HashProvider md5Provider, Dictionary<Guid, GuidMapToTypeEntry> guidTable, SafeTypeData safeTypeData, Type type)
		{
			if (type.IsPublic && !type.IsAbstract && typeof(global::System.Web.UI.WebControls.WebParts.WebPart).IsAssignableFrom(type) && type.GetConstructor(Type.EmptyTypes) != null)
			{
				if (type.Equals(typeof(SPUserCodeWebPart)))
				{
					return;
				}
				Guid guid = SafeControls.GetTypeId(md5Provider, type, type.Assembly.FullName);
				GuidMapToTypeEntry guidMapToTypeEntry;
				if (guidTable.TryGetValue(guid, out guidMapToTypeEntry) && !type.Equals(guidMapToTypeEntry.Type))
				{
					throw new WebPartPageUserException(SPResource.GetString("BadGuid", new object[]
					{
						type.FullName,
						type.Assembly.FullName,
						guidMapToTypeEntry.Type.FullName,
						guidMapToTypeEntry.Type.Assembly.FullName
					}));
				}
				GuidMapToTypeEntry guidMapToTypeEntry2 = new GuidMapToTypeEntry(type, safeTypeData.SafeForAppWeb);
				guidTable[guid] = guidMapToTypeEntry2;
				List<string> list = new List<string>();
				foreach (SafeControlConfigTypeEntry safeControlConfigTypeEntry in safeTypeData.SafeControlConfigTypeEntries)
				{
					string assemblyNormalizedName = safeControlConfigTypeEntry.GetAssemblyNormalizedName();
					if (!list.Contains(assemblyNormalizedName))
					{
						list.Add(assemblyNormalizedName);
						if (string.Compare(assemblyNormalizedName, type.Assembly.FullName, StringComparison.Ordinal) != 0)
						{
							guid = SafeControls.GetTypeId(md5Provider, type, assemblyNormalizedName);
							if (guidTable.TryGetValue(guid, out guidMapToTypeEntry))
							{
								throw new WebPartPageUserException(SPResource.GetString("BadGuid", new object[]
								{
									type.FullName,
									type.Assembly.FullName,
									guidMapToTypeEntry.Type.FullName,
									guidMapToTypeEntry.Type.Assembly.FullName
								}));
							}
							guidTable[guid] = guidMapToTypeEntry2;
						}
					}
				}
			}
		}

		// Token: 0x04005DC3 RID: 24003
		private Dictionary<string, SafeTypeData> _typeInfoDictionary;

		// Token: 0x04005DC4 RID: 24004
		private Dictionary<string, SafeTypeData> _wildCardNamespacesDictionary;

		// Token: 0x04005DC5 RID: 24005
		private Assembly _assembly;

		// Token: 0x04005DC6 RID: 24006
		private bool _assemblyHasSafeControl;

		// Token: 0x04005DC7 RID: 24007
		private bool _hasSafeWildcardNamepace;

		// Token: 0x02000FB4 RID: 4020
		private abstract class EnumSafeTypeCallback
		{
			// Token: 0x0600A364 RID: 41828
			internal abstract bool IsTypeSafe(Type type, SafeTypeData safeTypeData);

			// Token: 0x0600A365 RID: 41829
			internal abstract void AddSafeType(Type type, SafeTypeData safeTypeData);

			// Token: 0x0600A366 RID: 41830
			internal abstract void AddUnSafeType(Type type, SafeTypeData safeTypeData);
		}

		// Token: 0x02000FB5 RID: 4021
		private class InitializeTypeIdsCallback : SafeAssemblyInfo.EnumSafeTypeCallback
		{
			// Token: 0x0600A368 RID: 41832 RVA: 0x0041FED0 File Offset: 0x0041E0D0
			internal InitializeTypeIdsCallback(SafeAssemblyInfo safeAssemblyInfo, MD5HashProvider md5Provider, Dictionary<Guid, GuidMapToTypeEntry> guidToSafeControl, Dictionary<Guid, GuidMapToTypeEntry> guidToUnsafeControl)
			{
				this._md5Provider = md5Provider;
				this._safeAssemblyInfo = safeAssemblyInfo;
				this._guidToSafeControl = guidToSafeControl;
				this._guidToUnsafeControl = guidToUnsafeControl;
			}

			// Token: 0x0600A369 RID: 41833 RVA: 0x0041FEF5 File Offset: 0x0041E0F5
			internal override bool IsTypeSafe(Type type, SafeTypeData safeTypeData)
			{
				return safeTypeData.IsSafe;
			}

			// Token: 0x0600A36A RID: 41834 RVA: 0x0041FF00 File Offset: 0x0041E100
			internal override void AddSafeType(Type type, SafeTypeData safeTypeData)
			{
				if (safeTypeData.IsSafe)
				{
					if (!this._safeAssemblyInfo._assemblyHasSafeControl && typeof(Control).IsAssignableFrom(type))
					{
						this._safeAssemblyInfo._assemblyHasSafeControl = true;
					}
					this._safeAssemblyInfo.AddSafeControlTypeId(this._md5Provider, this._guidToSafeControl, safeTypeData, type);
				}
			}

			// Token: 0x0600A36B RID: 41835 RVA: 0x0041FF59 File Offset: 0x0041E159
			internal override void AddUnSafeType(Type type, SafeTypeData safeTypeData)
			{
				if (safeTypeData.UnsafeErrorMessage != null)
				{
					this._safeAssemblyInfo.AddSafeControlTypeId(this._md5Provider, this._guidToUnsafeControl, safeTypeData, type);
				}
			}

			// Token: 0x04005DC8 RID: 24008
			private Dictionary<Guid, GuidMapToTypeEntry> _guidToSafeControl;

			// Token: 0x04005DC9 RID: 24009
			private Dictionary<Guid, GuidMapToTypeEntry> _guidToUnsafeControl;

			// Token: 0x04005DCA RID: 24010
			private SafeAssemblyInfo _safeAssemblyInfo;

			// Token: 0x04005DCB RID: 24011
			private MD5HashProvider _md5Provider;
		}

		// Token: 0x02000FB6 RID: 4022
		private class InitializeCustomControlListCallback : SafeAssemblyInfo.EnumSafeTypeCallback
		{
			// Token: 0x0600A36C RID: 41836 RVA: 0x0041FF7C File Offset: 0x0041E17C
			internal InitializeCustomControlListCallback(SafeAssemblyInfo safeAssemblyInfo, DataTable dt)
			{
				this._safeAssemblyInfo = safeAssemblyInfo;
				this._dt = dt;
			}

			// Token: 0x0600A36D RID: 41837 RVA: 0x0041FF92 File Offset: 0x0041E192
			internal override bool IsTypeSafe(Type type, SafeTypeData safeTypeData)
			{
				return safeTypeData.IsSafe && safeTypeData.AllowRemoteDesigner;
			}

			// Token: 0x0600A36E RID: 41838 RVA: 0x0041FFA4 File Offset: 0x0041E1A4
			internal override void AddSafeType(Type type, SafeTypeData safeTypeData)
			{
				if (!type.IsSubclassOf(typeof(Microsoft.SharePoint.WebPartPages.WebPart)) && type.IsSubclassOf(typeof(Control)))
				{
					string @namespace = type.Namespace;
					if (@namespace.Substring(0, 7) != "System.")
					{
						object[] customAttributes = type.GetCustomAttributes(typeof(ToolboxDataAttribute), false);
						if (customAttributes.Length != 0)
						{
							DataRow dataRow = this._dt.NewRow();
							dataRow["FullName"] = type.FullName;
							dataRow["Name"] = type.Name;
							dataRow["AssemblyName"] = type.Assembly.FullName;
							dataRow["Namespace"] = type.Namespace;
							dataRow["TagPrefix"] = string.Empty;
							ToolboxDataAttribute[] array = (ToolboxDataAttribute[])customAttributes;
							dataRow["Template"] = array[0].Data;
							TagPrefixAttribute[] array2 = (TagPrefixAttribute[])type.Assembly.GetCustomAttributes(typeof(TagPrefixAttribute), false);
							if (array2 != null && array2.Length != 0)
							{
								for (int i = 0; i < array2.Length; i++)
								{
									if (string.Compare(array2[i].NamespaceName, type.Namespace, true, CultureInfo.InvariantCulture) == 0)
									{
										dataRow["TagPrefix"] = array2[i].TagPrefix;
										break;
									}
								}
							}
							this._dt.Rows.Add(dataRow);
						}
					}
				}
			}

			// Token: 0x0600A36F RID: 41839 RVA: 0x00420111 File Offset: 0x0041E311
			internal override void AddUnSafeType(Type type, SafeTypeData safeTypeData)
			{
			}

			// Token: 0x04005DCC RID: 24012
			private DataTable _dt;

			// Token: 0x04005DCD RID: 24013
			private SafeAssemblyInfo _safeAssemblyInfo;
		}
	}
}
