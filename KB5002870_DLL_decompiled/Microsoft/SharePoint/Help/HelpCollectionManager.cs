using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Help;

internal class HelpCollectionManager
{
	private const string HelpCollectionWebTemplate = "STS#1";

	internal static bool CreateHelpCollectionJobDuringSetup
	{
		get
		{
			int defaultValue = 1;
			int localMachineRegistryValue = SPUtilityInternal.GetLocalMachineRegistryValue(SPUtilityInternal.VKEY_FPSEVer + "\\WSS", "CreateHelpCollectionJobDuringSetup", defaultValue);
			return localMachineRegistryValue == 1;
		}
	}

	public static SPSite GetHelpSiteCollection()
	{
		SPSite sPSite = null;
		SPWebApplication local = SPAdministrationWebApplication.Local;
		try
		{
			string strSiteName = "/" + SPResource.GetString(SPGlobal.ServerCulture, "DefaultInclusionName") + "/Help";
			return local.Sites[strSiteName];
		}
		catch (SPException)
		{
			return null;
		}
		catch (UnauthorizedAccessException)
		{
			return null;
		}
		catch (IOException)
		{
			return null;
		}
		catch (ArgumentException)
		{
			return null;
		}
	}

	internal static SPSite CreateHelpSiteCollection(SPWebApplication application, string siteOwnerLogin)
	{
		string siteUrl = "/" + SPResource.GetString(SPGlobal.ServerCulture, "DefaultInclusionName") + "/Help";
		SPSite sPSite = application.Sites.Add(siteUrl, SPResource.GetString("HelpProductHelpSiteCollectionTitle"), SPResource.GetString("HelpProductHelpSiteCollectionDescription"), (uint)SPGlobal.ServerCulture.LCID, "STS#1", siteOwnerLogin, null, null);
		try
		{
			application.Update();
		}
		catch (SPUpdatedConcurrencyException)
		{
			application.Update();
		}
		sPSite.Features.Add(new Guid("071DE60D-4B02-4076-B001-B456E93146FE"), force: false, SPFeatureDefinitionScope.Farm);
		SPWeb rootWeb = sPSite.RootWeb;
		SetHelpSitePermissions(rootWeb);
		return sPSite;
	}

	internal static void SetHelpSitePermissions(SPWeb helpWeb)
	{
		Uri centralAdminUri = GetCentralAdminUri();
		using SPSite sPSite = new SPSite(centralAdminUri.AbsoluteUri);
		SPGroup sPGroup = sPSite.RootWeb.Groups[SPConstants.FarmAdministratorsGroupId];
		if (sPGroup == null)
		{
			return;
		}
		using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
		{
			foreach (SPUser user in sPGroup.Users)
			{
				helpWeb.SiteAdministrators.AddUser(user);
			}
		}
	}

	internal static void EnsureHelpSiteCollection()
	{
		SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
		if (local == null)
		{
			return;
		}
		using (SPSite sPSite = GetHelpSiteCollection())
		{
			if (sPSite != null)
			{
				return;
			}
		}
		string loginName;
		using (SPSite sPSite2 = local.Sites["/"])
		{
			if (sPSite2 == null)
			{
				return;
			}
			loginName = sPSite2.Owner.LoginName;
		}
		using SPSite sPSite3 = CreateHelpSiteCollection(local, loginName);
		if (sPSite3 != null)
		{
			SPWeb rootWeb = sPSite3.RootWeb;
			EnsureHelpLibraryCreated(rootWeb);
		}
	}

	public static SPList GetHelpLibrary(SPWeb helpWeb)
	{
		SPList sPList = null;
		try
		{
			string localizedString = SPUtility.GetLocalizedString("$Resources:core,lists_Folder;", "core", helpWeb.Language);
			string fullOrRelativeUrl = localizedString + "/" + SPUtility.GetLocalizedString("$Resources:core,HelpProductHelpLibraryFolder;", "core", helpWeb.Language);
			return helpWeb.GetList(helpWeb.GetServerRelativeUrlFromUrl(fullOrRelativeUrl));
		}
		catch (ArgumentException)
		{
			return null;
		}
		catch (IOException)
		{
			return null;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(1630629488u, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.Medium, "{0}", ex3.ToString());
			throw;
		}
	}

	public static SPList EnsureHelpLibraryCreated(SPWeb helpWeb)
	{
		SPList sPList = GetHelpLibrary(helpWeb);
		if (sPList == null)
		{
			string title = "$Resources:core,HelpProductHelpLibraryName;";
			string localizedString = SPUtility.GetLocalizedString("$Resources:core,lists_Folder;", "core", helpWeb.Language);
			string listFolder = localizedString + "/" + SPUtility.GetLocalizedString("$Resources:core,HelpProductHelpLibraryFolder;", "core", helpWeb.Language);
			string description = "$Resources:core,HelpProductHelpLibraryDescription;";
			SPListTemplate helpLibraryTemplate = GetHelpLibraryTemplate(helpWeb);
			if (helpLibraryTemplate == null)
			{
				helpWeb.Site.Features.Add(new Guid("071DE60D-4B02-4076-B001-B456E93146FE"), force: false, SPFeatureDefinitionScope.Farm);
				helpLibraryTemplate = GetHelpLibraryTemplate(helpWeb);
			}
			sPList = CreateHelpLibrary(helpLibraryTemplate, helpWeb, title, listFolder, description);
			SetHelpLibraryPermissions(sPList);
		}
		return sPList;
	}

	private static SPListTemplate GetHelpLibraryTemplate(SPWeb web)
	{
		SPListTemplate result = null;
		try
		{
			foreach (SPListTemplate listTemplate in web.ListTemplates)
			{
				if (listTemplate.InternalName.Equals("HelpLibrary", StringComparison.OrdinalIgnoreCase))
				{
					result = listTemplate;
				}
			}
			return result;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1630629489u, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.Medium, "{0}", ex.ToString());
			throw;
		}
	}

	public static SPList CreateHelpLibrary(SPListTemplate helpTemplate, SPWeb site, string title, string listFolder, string description)
	{
		SPList sPList = null;
		try
		{
			Guid uniqueID = site.Lists.Add(title, description, listFolder, helpTemplate.FeatureId.ToString(), (int)helpTemplate.Type, Convert.ToString(helpTemplate.Type, CultureInfo.InvariantCulture));
			sPList = site.Lists[uniqueID];
			sPList.EnableAttachments = false;
			sPList.ContentTypesEnabled = true;
			sPList.EnableFolderCreation = false;
			sPList.EnableSchemaCaching = true;
			sPList.ForceCheckout = true;
			sPList.OnQuickLaunch = true;
			sPList.EnableVersioning = true;
			sPList.Update();
			return sPList;
		}
		catch (Exception ex)
		{
			if (sPList != null)
			{
				site.Lists.Delete(sPList.ID);
			}
			ULS.SendTraceTag(1630629490u, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.Medium, "{0}", ex.ToString());
			throw;
		}
	}

	internal static bool SetHelpLibraryPermissions(SPList splistHelp)
	{
		bool result = false;
		if (splistHelp == null)
		{
			return false;
		}
		SPWeb parentWeb = splistHelp.ParentWeb;
		try
		{
			SPGroup sPGroup = GetHelpGroup(parentWeb);
			if (sPGroup == null)
			{
				sPGroup = CreateHelpGroup(parentWeb);
			}
			if (sPGroup == null)
			{
				ULSEvent.eventULS6769.Send("Unable to refresh permissions for Help list and group (helpGroup is null).");
				return false;
			}
			SPRoleAssignment sPRoleAssignment = new SPRoleAssignment(sPGroup);
			SPRoleDefinition byType = parentWeb.RoleDefinitions.GetByType(SPRoleType.Reader);
			if (byType == null)
			{
				ULSEvent.eventULS6769.Send("Unable to refresh permissions for Help list and group (readerRoleDefinition is null).");
				return false;
			}
			sPRoleAssignment.RoleDefinitionBindings.Add(byType);
			splistHelp.BreakRoleInheritance(copyRoleAssignments: true);
			splistHelp.RoleAssignments.Add(sPRoleAssignment);
		}
		catch (UnauthorizedAccessException ex)
		{
			result = false;
			ULS.SendTraceTag(1630629493u, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.High, "{0}", ex.ToString());
		}
		catch (IOException ex2)
		{
			result = false;
			ULS.SendTraceTag(1630629494u, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.High, "{0}", ex2.ToString());
		}
		catch (SPException ex3)
		{
			result = false;
			ULS.SendTraceTag(1630629495u, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.High, "{0}", ex3.ToString());
		}
		return result;
	}

	public static SPGroup GetHelpGroup(SPWeb spweb)
	{
		SPGroup sPGroup = null;
		try
		{
			sPGroup = spweb.SiteGroups["HelpGroup"];
		}
		catch (SPException)
		{
			sPGroup = null;
		}
		catch (UnauthorizedAccessException)
		{
			sPGroup = null;
		}
		catch (IOException)
		{
			sPGroup = null;
		}
		catch (ArgumentException)
		{
			sPGroup = null;
		}
		if (sPGroup != null && sPGroup.ID == 0)
		{
			sPGroup = null;
		}
		return sPGroup;
	}

	public static SPGroup CreateHelpGroup(SPWeb spweb)
	{
		SPGroup sPGroup = GetHelpGroup(spweb);
		if (sPGroup == null)
		{
			try
			{
				spweb.SiteGroups.Add("HelpGroup", spweb.CurrentUser, spweb.CurrentUser, SPResource.GetString("HelpGroupDescription"));
				sPGroup = spweb.SiteGroups["HelpGroup"];
				sPGroup.Owner = sPGroup;
				sPGroup.Update();
				RefreshHelpGroupMembership(spweb);
			}
			catch (SqlException)
			{
			}
		}
		return sPGroup;
	}

	internal static bool RefreshHelpGroupMembership(SPWeb spweb)
	{
		bool flag = false;
		string text = "";
		if (spweb == null)
		{
			return false;
		}
		try
		{
			SPGroup helpGroup = GetHelpGroup(spweb);
			if (helpGroup == null)
			{
				ULSEvent.eventULS6769.Send("Unable to refresh permissions for Help list and group (helpGroup is null).");
				return false;
			}
			for (int num = helpGroup.Users.Count - 1; num >= 0; num--)
			{
				SPUser sPUser = helpGroup.Users.ItemAtIndex(num) as SPUser;
				if (sPUser.LoginName != spweb.CurrentUser.LoginName)
				{
					try
					{
						helpGroup.Users.Remove(sPUser.LoginName);
					}
					catch (SPException ex)
					{
						ULSEvent.eventULS6769.Send("Unable to refresh permissions for Help list and group (" + ex.ToString() + ").");
					}
				}
			}
			SPFarm farm = spweb.Site.WebApplication.Farm;
			SPWebServiceCollection sPWebServiceCollection = new SPWebServiceCollection(farm);
			foreach (SPWebService item in sPWebServiceCollection)
			{
				foreach (SPApplicationPool applicationPool in item.ApplicationPools)
				{
					string notes = "Added by SPHelpCollectionManager.RefreshHelpGroupMembership() on " + DateTime.Now.ToString();
					helpGroup.AddUser(applicationPool.Username, null, applicationPool.Username, notes);
				}
			}
			flag = true;
		}
		catch (UnauthorizedAccessException ex2)
		{
			flag = false;
			ULS.SendTraceTag(1630629498u, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.High, "{0}", ex2.ToString());
		}
		catch (IOException ex3)
		{
			flag = false;
			ULS.SendTraceTag(1630629680u, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.High, "{0}", ex3.ToString());
		}
		catch (SPException ex4)
		{
			flag = false;
			ULS.SendTraceTag(1630629681u, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.High, "{0}", ex4.ToString());
		}
		if (!flag)
		{
			ULSEvent.eventULS6769.Send("Unable to refresh permissions for Help list and group (" + text + ").");
		}
		return flag;
	}

	internal static Uri GetCentralAdminUri()
	{
		SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
		return local.GetResponseUri(SPUrlZone.Default);
	}

	internal static string GetDefaultRootPathToManifests()
	{
		return Path.Combine(SPUtility.GetCurrentGenericSetupPath("HCCab"));
	}

	internal static List<string> GetHelpCabsInPath(string pathToHelpCabDirectory, uint locale, string[] hcCabNames)
	{
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		List<string> list3 = new List<string>();
		if (string.IsNullOrEmpty(pathToHelpCabDirectory))
		{
			pathToHelpCabDirectory = GetDefaultRootPathToManifests();
		}
		list2.Add(pathToHelpCabDirectory);
		string text = Path.Combine(pathToHelpCabDirectory, locale.ToString(CultureInfo.InvariantCulture));
		if (isValidLocaleDir(text))
		{
			list2.Clear();
			list2.Add(text);
		}
		else
		{
			list2.AddRange(Directory.GetDirectories(pathToHelpCabDirectory));
		}
		if (hcCabNames == null)
		{
			list3.Add("*.HC.Cab");
		}
		else
		{
			foreach (string text2 in hcCabNames)
			{
				if (!string.IsNullOrEmpty(text2) && text2.EndsWith(".Cab", StringComparison.OrdinalIgnoreCase))
				{
					list3.Add(text2);
				}
			}
		}
		foreach (string item2 in list2)
		{
			foreach (string item3 in list3)
			{
				string[] files = Directory.GetFiles(item2, item3);
				foreach (string item in files)
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	public static void InstallHelpCollections(string pathToHelpCabDirectory)
	{
		InstallHelpCollections(pathToHelpCabDirectory, 0u, null);
	}

	public static void InstallHelpCollections(string pathToHelpCabDirectory, uint locale)
	{
		InstallHelpCollections(pathToHelpCabDirectory, locale, null);
	}

	public static void InstallHelpCollections(string pathToHelpCabDirectory, uint locale, string[] hcCabNames)
	{
		List<string> helpCabsInPath = GetHelpCabsInPath(pathToHelpCabDirectory, locale, hcCabNames);
		foreach (string item in helpCabsInPath)
		{
			try
			{
				InstallOneHelpCollection(item);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1630629683u, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.Medium, "{0}", ex.ToString());
			}
		}
	}

	public static void InstallOneHelpCollection(string pathToHelpCab)
	{
		EnsureHelpSiteCollection();
		using SPSite sPSite = GetHelpSiteCollection();
		if (sPSite == null)
		{
			return;
		}
		SPWeb rootWeb = sPSite.RootWeb;
		SPList sPList = EnsureHelpLibraryCreated(rootWeb);
		if (sPList != null)
		{
			HelpCabImporter helpCabImporter = new HelpCabImporter(sPList);
			ValidateHelpCab(pathToHelpCab);
			string tempDir = Path.Combine(Path.GetTempPath(), Path.GetFileNameWithoutExtension(pathToHelpCab));
			helpCabImporter.CabFile = pathToHelpCab;
			helpCabImporter.TempDir = tempDir;
			helpCabImporter.ExtractCab();
			try
			{
				helpCabImporter.LoadData();
				return;
			}
			finally
			{
				helpCabImporter.DeleteTempDir();
			}
		}
	}

	public static void UninstallAllHelpCollections(uint locale)
	{
		try
		{
			if (locale != 0)
			{
				CultureInfo.GetCultureInfo((int)locale);
			}
		}
		catch (ArgumentException)
		{
			return;
		}
		using SPSite sPSite = GetHelpSiteCollection();
		if (sPSite == null)
		{
			return;
		}
		bool administratorOperationMode = sPSite.AdministratorOperationMode;
		sPSite.AdministratorOperationMode = true;
		try
		{
			SPWeb rootWeb = sPSite.RootWeb;
			SPList sPList = EnsureHelpLibraryCreated(rootWeb);
			if (sPList == null)
			{
				return;
			}
			SPContentTypeId id = sPList.ContentTypes.BestMatch(new SPContentTypeId("0x01200096501358E9504b1a98FE7E8AC436060F"));
			List<string> list = new List<string>();
			SPFolderCollection subFolders = sPList.RootFolder.SubFolders;
			string[] separator = new string[1] { ";#" };
			foreach (SPFolder item in subFolders)
			{
				if (item.Item == null || !item.Item.ContentTypeId.IsChildOf(id))
				{
					continue;
				}
				if (locale != 0)
				{
					string text = item.Item["HelpLocaleId"].ToString();
					List<string> list2 = new List<string>();
					list2.AddRange(text.Split(separator, StringSplitOptions.RemoveEmptyEntries));
					if (list2.Contains(locale.ToString(CultureInfo.InvariantCulture)))
					{
						list.Add(item.ServerRelativeUrl);
					}
				}
				else
				{
					list.Add(item.ServerRelativeUrl);
				}
			}
			foreach (string item2 in list)
			{
				try
				{
					SPFolder folder = sPList.ParentWeb.GetFolder(item2);
					string name = folder.Name;
					folder.Delete();
					ULS.SendTraceTag(1630629684u, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.Medium, "{0}", "Uninstall_All_HCs has deleted HelpCollection " + name);
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(1630629685u, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.Medium, "{0}", ex2.ToString());
					throw;
				}
			}
		}
		finally
		{
			sPSite.AdministratorOperationMode = administratorOperationMode;
		}
	}

	public static void UninstallOneHelpCollection(string helpCollectionName)
	{
		if (string.IsNullOrEmpty(helpCollectionName))
		{
			return;
		}
		using SPSite sPSite = GetHelpSiteCollection();
		if (sPSite != null)
		{
			UninstallOneHelpCollection(helpCollectionName, sPSite);
		}
	}

	public static void UninstallOneHelpCollection(string helpCollectionName, SPSite helpSite)
	{
		if (string.IsNullOrEmpty(helpCollectionName))
		{
			return;
		}
		if (helpSite == null)
		{
			throw new ArgumentNullException("helpSite");
		}
		bool administratorOperationMode = helpSite.AdministratorOperationMode;
		helpSite.AdministratorOperationMode = true;
		try
		{
			SPWeb rootWeb = helpSite.RootWeb;
			SPList sPList = EnsureHelpLibraryCreated(rootWeb);
			if (sPList == null)
			{
				return;
			}
			SPContentTypeId id = sPList.ContentTypes.BestMatch(new SPContentTypeId("0x01200096501358E9504b1a98FE7E8AC436060F"));
			SPFolderCollection subFolders = sPList.RootFolder.SubFolders;
			bool flag = false;
			foreach (SPFolder item in subFolders)
			{
				if (item.Item == null || !item.Item.ContentTypeId.IsChildOf(id))
				{
					continue;
				}
				string name = item.Item.Name;
				if (string.Equals(name, helpCollectionName))
				{
					flag = true;
					try
					{
						item.Delete();
						ULS.SendTraceTag(1630629686u, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.Medium, "{0}", "HelpCollectionManager has deleted Help Collection " + name);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1630629687u, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.Medium, "{0}", ex.ToString());
						throw;
					}
					break;
				}
			}
			if (flag)
			{
				return;
			}
			throw new ArgumentException(SPResource.GetString("HelpGetCollectionFailedNull", helpCollectionName));
		}
		finally
		{
			helpSite.AdministratorOperationMode = administratorOperationMode;
		}
	}

	internal static bool isValidLocaleDir(string LocaleDirPath)
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(LocaleDirPath);
		if (!directoryInfo.Exists)
		{
			return false;
		}
		try
		{
			int culture = int.Parse(directoryInfo.Name, CultureInfo.InvariantCulture);
			CultureInfo.GetCultureInfo(culture);
			return true;
		}
		catch (ArgumentException)
		{
			return false;
		}
		catch (FormatException)
		{
			return false;
		}
		catch (OverflowException)
		{
			return false;
		}
	}

	internal static void ValidateHelpCab(string helpCabPath)
	{
		FileInfo fileInfo = new FileInfo(helpCabPath);
		if (!fileInfo.Exists)
		{
			throw new FileNotFoundException(SPResource.GetString("HelpCabPathInvalidException"), "helpCabPath");
		}
		if (!fileInfo.Extension.Equals(".cab", StringComparison.OrdinalIgnoreCase))
		{
			throw new ArgumentException(SPResource.GetString("HelpCabPathInvalidException"), "helpCabPath");
		}
	}
}
