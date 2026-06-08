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

namespace Microsoft.SharePoint.ApplicationRuntime;

internal class SafeControlsList
{
	private Dictionary<Guid, GuidMapToTypeEntry> _tableGuidToSafeControl;

	private Dictionary<Guid, GuidMapToTypeEntry> _tableGuidToUnsafeControl;

	private string _safeControlsHash;

	private SafeControlsDirectoryNode _safeUserControlListRootNode;

	private Dictionary<string, SafeAssemblyInfo> _safeAssemblyInfoDictionary;

	internal Dictionary<Guid, GuidMapToTypeEntry> GuidToSafeControlTable => _tableGuidToSafeControl;

	internal Dictionary<Guid, GuidMapToTypeEntry> GuidToUnsafeControlTable => _tableGuidToUnsafeControl;

	internal Dictionary<string, SafeAssemblyInfo> SafeAssemblyInfoDictionary => _safeAssemblyInfoDictionary;

	internal SafeControlsDirectoryNode SafeUserControlListRootNode => _safeUserControlListRootNode;

	internal string SafeControlsHash => _safeControlsHash;

	internal SafeControlsList(SPWebApplication app, SPUrlZone zone)
	{
		SafeControlsContainer safeControlsContainer = null;
		bool flag = SPAssemblyLoader.InNonVrootAppDomain(app, zone);
		safeControlsContainer = ((!flag) ? ((SafeControlsContainer)ConfigurationManager.GetSection("SharePoint/SafeControls")) : GetSafeControlsListFromPath(app, zone));
		if (safeControlsContainer != null)
		{
			InitSafeControlsInfoFromConfig(flag, safeControlsContainer, app, zone);
		}
	}

	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[FileIOPermission(SecurityAction.Assert, Unrestricted = true)]
	[ReflectionPermission(SecurityAction.Assert, Flags = ReflectionPermissionFlag.AllFlags)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	private void InitSafeControlsInfoFromConfig(bool inNonVRootAppDomain, SafeControlsContainer safeControlsContainer, SPWebApplication app, SPUrlZone zone)
	{
		Dictionary<Guid, GuidMapToTypeEntry> dictionary = new Dictionary<Guid, GuidMapToTypeEntry>();
		Dictionary<Guid, GuidMapToTypeEntry> dictionary2 = new Dictionary<Guid, GuidMapToTypeEntry>();
		_safeControlsHash = safeControlsContainer.SafeControlsHash;
		Dictionary<string, SafeAssemblyInfo> dictionary3;
		try
		{
			using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
			{
				dictionary3 = new Dictionary<string, SafeAssemblyInfo>();
				Dictionary<string, SafeAssemblyInfo> dictionary4 = new Dictionary<string, SafeAssemblyInfo>();
				foreach (SafeControlConfigEntry safeControlConfigEntry in safeControlsContainer.SafeControlConfigEntries)
				{
					if (!(safeControlConfigEntry is SafeControlConfigTypeEntry))
					{
						continue;
					}
					SafeControlConfigTypeEntry safeControlConfigTypeEntry = safeControlConfigEntry as SafeControlConfigTypeEntry;
					string assemblyNormalizedName = safeControlConfigTypeEntry.GetAssemblyNormalizedName();
					if (!dictionary4.TryGetValue(assemblyNormalizedName, out var value))
					{
						Assembly assembly = null;
						try
						{
							assembly = ((!inNonVRootAppDomain) ? SPAssemblyLoader.Load(safeControlConfigTypeEntry.AssemblyString) : SPAssemblyLoader.LoadForObjectModel(app, zone, safeControlConfigTypeEntry.AssemblyString));
						}
						catch (Exception)
						{
							try
							{
								ULS.SendTraceTag(1701671991u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, SPResource.GetString("FailtoLoadAssemblyCriticalEvent", safeControlConfigTypeEntry.AssemblyString));
							}
							catch
							{
							}
						}
						if (null != assembly)
						{
							if (!dictionary3.TryGetValue(assembly.FullName, out value))
							{
								value = new SafeAssemblyInfo();
								value.Assembly = assembly;
								dictionary3[value.Assembly.FullName] = value;
								dictionary4[assemblyNormalizedName] = value;
							}
							else
							{
								dictionary4[assemblyNormalizedName] = value;
							}
						}
						else if (!safeControlConfigTypeEntry.IsSafe && (!string.Equals(safeControlConfigTypeEntry.TypeName, "SPThemes", StringComparison.OrdinalIgnoreCase) || !string.Equals(safeControlConfigTypeEntry.Namespace, "Microsoft.SharePoint.ApplicationPages", StringComparison.OrdinalIgnoreCase)))
						{
							throw new WebPartPageUserException(SPResource.GetString("SafeModeFailedInitialize"));
						}
						if (value == null)
						{
							value = (dictionary3[assemblyNormalizedName] = (dictionary3[assemblyNormalizedName] = new SafeAssemblyInfo()));
						}
					}
					value.AddSafeControlConfigEntry(safeControlConfigTypeEntry);
				}
				using MD5HashProvider md5Provider = new MD5HashProvider();
				foreach (SafeAssemblyInfo value2 in dictionary3.Values)
				{
					value2.InitializeTypeIds(md5Provider, dictionary, dictionary2);
				}
			}
		}
		catch (Exception)
		{
			throw;
		}
		_tableGuidToSafeControl = dictionary;
		_tableGuidToUnsafeControl = dictionary2;
		_safeAssemblyInfoDictionary = dictionary3;
		_safeUserControlListRootNode = SafeControlsDirectoryNode.CreateRootNode();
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
				if (!DirectoryNode.IsValidPath(text, PathType.Virtual, out var isWildCardMatch))
				{
					throw new WebPartPageUserException(SPResource.GetString("SafModeBadAttributeVirtualPath", "SafeControl", "Src", safeControlConfigUserControlEntry.SrcPath));
				}
				if (safeControlConfigUserControlEntry.IncludeSubFoldersAttributeSet && !isWildCardMatch)
				{
					throw new WebPartPageUserException(SPResource.GetString("SafeModeBadAttributeVirtualPathIncludeSubFoldersCombo", "SafeControl", "IncludeSubFolders", "Src"));
				}
				if (!_safeUserControlListRootNode.AddPath(text, PathType.Virtual, safeControlConfigUserControlEntry.IncludeSubFolders, safeControlConfigUserControlEntry))
				{
					throw new WebPartPageUserException(SPResource.GetString("SafeModeBadAttributeDuplicateVirtualPath", "SafeControl", "Src", safeControlConfigUserControlEntry.SrcPath));
				}
			}
		}
	}

	private SafeControlsContainer GetSafeControlsListFromPath(SPWebApplication app, SPUrlZone zone)
	{
		SafeControlsContainer safeControlsContainer = null;
		try
		{
			SafeControlsContainer parentContainer = (SafeControlsContainer)ConfigurationManager.GetSection("SharePoint/SafeControls");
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
								safeControlsContainer = SafeControlsConfigurationHandler.CreateSafeControlLists(xmlNode3, parentContainer, includeUserControlEntries: true);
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
			throw new WebPartPageUserException(SPResource.GetString("SafeModeFailedInitialize"));
		}
		return safeControlsContainer;
	}
}
