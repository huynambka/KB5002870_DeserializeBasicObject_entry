using System;
using System.Collections.Generic;
using System.Configuration;
using System.Reflection;
using System.Security;
using System.Security.Permissions;
using System.Web;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FBB RID: 4027
	internal class SafeControlsList
	{
		// Token: 0x0600A38E RID: 41870 RVA: 0x0042072C File Offset: 0x0041E92C
		internal SafeControlsList(SPWebApplication app, SPUrlZone zone)
		{
			bool flag = SPAssemblyLoader.InNonVrootAppDomain(app, zone);
			SafeControlsContainer safeControlsContainer;
			if (flag)
			{
				safeControlsContainer = this.GetSafeControlsListFromPath(app, zone);
			}
			else
			{
				safeControlsContainer = (SafeControlsContainer)ConfigurationManager.GetSection("SharePoint/SafeControls");
			}
			if (safeControlsContainer != null)
			{
				this.InitSafeControlsInfoFromConfig(flag, safeControlsContainer, app, zone);
			}
		}

		// Token: 0x0600A38F RID: 41871 RVA: 0x00420774 File Offset: 0x0041E974
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		[ReflectionPermission(SecurityAction.Assert, Flags = ReflectionPermissionFlag.AllFlags)]
		[FileIOPermission(SecurityAction.Assert, Unrestricted = true)]
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		private void InitSafeControlsInfoFromConfig(bool inNonVRootAppDomain, SafeControlsContainer safeControlsContainer, SPWebApplication app, SPUrlZone zone)
		{
			Dictionary<Guid, GuidMapToTypeEntry> dictionary = new Dictionary<Guid, GuidMapToTypeEntry>();
			Dictionary<Guid, GuidMapToTypeEntry> dictionary2 = new Dictionary<Guid, GuidMapToTypeEntry>();
			this._safeControlsHash = safeControlsContainer.SafeControlsHash;
			Dictionary<string, SafeAssemblyInfo> dictionary3;
			try
			{
				using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
				{
					dictionary3 = new Dictionary<string, SafeAssemblyInfo>();
					Dictionary<string, SafeAssemblyInfo> dictionary4 = new Dictionary<string, SafeAssemblyInfo>();
					foreach (SafeControlConfigEntry safeControlConfigEntry in safeControlsContainer.SafeControlConfigEntries)
					{
						if (safeControlConfigEntry is SafeControlConfigTypeEntry)
						{
							SafeControlConfigTypeEntry safeControlConfigTypeEntry = safeControlConfigEntry as SafeControlConfigTypeEntry;
							string assemblyNormalizedName = safeControlConfigTypeEntry.GetAssemblyNormalizedName();
							SafeAssemblyInfo safeAssemblyInfo;
							if (!dictionary4.TryGetValue(assemblyNormalizedName, out safeAssemblyInfo))
							{
								Assembly assembly = null;
								try
								{
									if (inNonVRootAppDomain)
									{
										assembly = SPAssemblyLoader.LoadForObjectModel(app, zone, safeControlConfigTypeEntry.AssemblyString);
									}
									else
									{
										assembly = SPAssemblyLoader.Load(safeControlConfigTypeEntry.AssemblyString);
									}
								}
								catch (Exception)
								{
									try
									{
										ULS.SendTraceTag(1701671991U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, SPResource.GetString("FailtoLoadAssemblyCriticalEvent", new object[] { safeControlConfigTypeEntry.AssemblyString }));
									}
									catch
									{
									}
								}
								if (null != assembly)
								{
									if (!dictionary3.TryGetValue(assembly.FullName, out safeAssemblyInfo))
									{
										safeAssemblyInfo = new SafeAssemblyInfo();
										safeAssemblyInfo.Assembly = assembly;
										dictionary3[safeAssemblyInfo.Assembly.FullName] = safeAssemblyInfo;
										dictionary4[assemblyNormalizedName] = safeAssemblyInfo;
									}
									else
									{
										dictionary4[assemblyNormalizedName] = safeAssemblyInfo;
									}
								}
								else if (!safeControlConfigTypeEntry.IsSafe && (!string.Equals(safeControlConfigTypeEntry.TypeName, "SPThemes", StringComparison.OrdinalIgnoreCase) || !string.Equals(safeControlConfigTypeEntry.Namespace, "Microsoft.SharePoint.ApplicationPages", StringComparison.OrdinalIgnoreCase)))
								{
									throw new WebPartPageUserException(SPResource.GetString("SafeModeFailedInitialize", new object[0]));
								}
								if (safeAssemblyInfo == null)
								{
									safeAssemblyInfo = new SafeAssemblyInfo();
									dictionary3[assemblyNormalizedName] = safeAssemblyInfo;
									dictionary3[assemblyNormalizedName] = safeAssemblyInfo;
								}
							}
							safeAssemblyInfo.AddSafeControlConfigEntry(safeControlConfigTypeEntry);
						}
					}
					using (MD5HashProvider md5HashProvider = new MD5HashProvider())
					{
						foreach (SafeAssemblyInfo safeAssemblyInfo2 in dictionary3.Values)
						{
							safeAssemblyInfo2.InitializeTypeIds(md5HashProvider, dictionary, dictionary2);
						}
					}
				}
			}
			catch (Exception)
			{
				throw;
			}
			this._tableGuidToSafeControl = dictionary;
			this._tableGuidToUnsafeControl = dictionary2;
			this._safeAssemblyInfoDictionary = dictionary3;
			this._safeUserControlListRootNode = SafeControlsDirectoryNode.CreateRootNode();
			foreach (SafeControlConfigEntry safeControlConfigEntry2 in safeControlsContainer.SafeControlConfigEntries)
			{
				if (safeControlConfigEntry2 is SafeControlConfigUserControlEntry)
				{
					SafeControlConfigUserControlEntry safeControlConfigUserControlEntry = safeControlConfigEntry2 as SafeControlConfigUserControlEntry;
					string text = DirectoryNode.ToAbsolute(safeControlConfigUserControlEntry.SrcPath);
					if (!string.IsNullOrEmpty(text))
					{
						text = text.Trim();
					}
					bool flag;
					if (!DirectoryNode.IsValidPath(text, PathType.Virtual, out flag))
					{
						throw new WebPartPageUserException(SPResource.GetString("SafModeBadAttributeVirtualPath", new object[] { "SafeControl", "Src", safeControlConfigUserControlEntry.SrcPath }));
					}
					if (safeControlConfigUserControlEntry.IncludeSubFoldersAttributeSet && !flag)
					{
						throw new WebPartPageUserException(SPResource.GetString("SafeModeBadAttributeVirtualPathIncludeSubFoldersCombo", new object[] { "SafeControl", "IncludeSubFolders", "Src" }));
					}
					if (!this._safeUserControlListRootNode.AddPath(text, PathType.Virtual, safeControlConfigUserControlEntry.IncludeSubFolders, safeControlConfigUserControlEntry))
					{
						throw new WebPartPageUserException(SPResource.GetString("SafeModeBadAttributeDuplicateVirtualPath", new object[] { "SafeControl", "Src", safeControlConfigUserControlEntry.SrcPath }));
					}
				}
			}
		}

		// Token: 0x170031CE RID: 12750
		// (get) Token: 0x0600A390 RID: 41872 RVA: 0x00420BC4 File Offset: 0x0041EDC4
		internal Dictionary<Guid, GuidMapToTypeEntry> GuidToSafeControlTable
		{
			get
			{
				return this._tableGuidToSafeControl;
			}
		}

		// Token: 0x170031CF RID: 12751
		// (get) Token: 0x0600A391 RID: 41873 RVA: 0x00420BCC File Offset: 0x0041EDCC
		internal Dictionary<Guid, GuidMapToTypeEntry> GuidToUnsafeControlTable
		{
			get
			{
				return this._tableGuidToUnsafeControl;
			}
		}

		// Token: 0x170031D0 RID: 12752
		// (get) Token: 0x0600A392 RID: 41874 RVA: 0x00420BD4 File Offset: 0x0041EDD4
		internal Dictionary<string, SafeAssemblyInfo> SafeAssemblyInfoDictionary
		{
			get
			{
				return this._safeAssemblyInfoDictionary;
			}
		}

		// Token: 0x170031D1 RID: 12753
		// (get) Token: 0x0600A393 RID: 41875 RVA: 0x00420BDC File Offset: 0x0041EDDC
		internal SafeControlsDirectoryNode SafeUserControlListRootNode
		{
			get
			{
				return this._safeUserControlListRootNode;
			}
		}

		// Token: 0x170031D2 RID: 12754
		// (get) Token: 0x0600A394 RID: 41876 RVA: 0x00420BE4 File Offset: 0x0041EDE4
		internal string SafeControlsHash
		{
			get
			{
				return this._safeControlsHash;
			}
		}

		// Token: 0x0600A395 RID: 41877 RVA: 0x00420BEC File Offset: 0x0041EDEC
		private SafeControlsContainer GetSafeControlsListFromPath(SPWebApplication app, SPUrlZone zone)
		{
			SafeControlsContainer safeControlsContainer = null;
			try
			{
				SafeControlsContainer safeControlsContainer2 = (SafeControlsContainer)ConfigurationManager.GetSection("SharePoint/SafeControls");
				if (app != null)
				{
					string text = SPAssemblyLoader.FindConfigPath(app, zone);
					if (text != null)
					{
						XmlDocument xmlDocument = new XmlDocument();
						try
						{
							using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
							{
								new FileIOPermission(FileIOPermissionAccess.Read, text).Assert();
								try
								{
									xmlDocument.Load(text);
								}
								finally
								{
									CodeAccessPermission.RevertAssert();
								}
							}
						}
						catch (Exception)
						{
							throw;
						}
						XmlNode xmlNode = xmlDocument.SelectSingleNode("configuration/configSections");
						if (xmlNode != null)
						{
							XmlNode xmlNode2 = xmlNode.SelectSingleNode("sectionGroup[@name=\"SharePoint\"]/section[@name=\"SafeControls\"]");
							if (xmlNode2 != null)
							{
								XmlNode xmlNode3 = xmlDocument.SelectSingleNode("configuration/SharePoint/SafeControls");
								if (xmlNode3 != null)
								{
									safeControlsContainer = SafeControlsConfigurationHandler.CreateSafeControlLists(xmlNode3, safeControlsContainer2, true);
								}
							}
						}
					}
				}
			}
			catch
			{
			}
			if (safeControlsContainer == null)
			{
				throw new WebPartPageUserException(SPResource.GetString("SafeModeFailedInitialize", new object[0]));
			}
			return safeControlsContainer;
		}

		// Token: 0x04005DEA RID: 24042
		private Dictionary<Guid, GuidMapToTypeEntry> _tableGuidToSafeControl;

		// Token: 0x04005DEB RID: 24043
		private Dictionary<Guid, GuidMapToTypeEntry> _tableGuidToUnsafeControl;

		// Token: 0x04005DEC RID: 24044
		private string _safeControlsHash;

		// Token: 0x04005DED RID: 24045
		private SafeControlsDirectoryNode _safeUserControlListRootNode;

		// Token: 0x04005DEE RID: 24046
		private Dictionary<string, SafeAssemblyInfo> _safeAssemblyInfoDictionary;
	}
}
