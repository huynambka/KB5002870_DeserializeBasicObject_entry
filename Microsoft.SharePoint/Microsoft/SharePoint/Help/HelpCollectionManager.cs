using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Help
{
	// Token: 0x02001ADC RID: 6876
	internal class HelpCollectionManager
	{
		// Token: 0x17005407 RID: 21511
		// (get) Token: 0x0601123A RID: 70202 RVA: 0x006A4BD0 File Offset: 0x006A2DD0
		internal static bool CreateHelpCollectionJobDuringSetup
		{
			get
			{
				int num = 1;
				int localMachineRegistryValue = SPUtilityInternal.GetLocalMachineRegistryValue<int>(SPUtilityInternal.VKEY_FPSEVer + "\\WSS", "CreateHelpCollectionJobDuringSetup", num);
				return localMachineRegistryValue == 1;
			}
		}

		// Token: 0x0601123B RID: 70203 RVA: 0x006A4C00 File Offset: 0x006A2E00
		public static SPSite GetHelpSiteCollection()
		{
			SPSite spsite = null;
			SPWebApplication local = SPAdministrationWebApplication.Local;
			try
			{
				string text = "/" + SPResource.GetString(SPGlobal.ServerCulture, "DefaultInclusionName", new object[0]) + "/Help";
				spsite = local.Sites[text];
			}
			catch (SPException)
			{
				spsite = null;
			}
			catch (UnauthorizedAccessException)
			{
				spsite = null;
			}
			catch (IOException)
			{
				spsite = null;
			}
			catch (ArgumentException)
			{
				spsite = null;
			}
			return spsite;
		}

		// Token: 0x0601123C RID: 70204 RVA: 0x006A4C94 File Offset: 0x006A2E94
		internal static SPSite CreateHelpSiteCollection(SPWebApplication application, string siteOwnerLogin)
		{
			string text = "/" + SPResource.GetString(SPGlobal.ServerCulture, "DefaultInclusionName", new object[0]) + "/Help";
			SPSite spsite = application.Sites.Add(text, SPResource.GetString("HelpProductHelpSiteCollectionTitle", new object[0]), SPResource.GetString("HelpProductHelpSiteCollectionDescription", new object[0]), (uint)SPGlobal.ServerCulture.LCID, "STS#1", siteOwnerLogin, null, null);
			try
			{
				application.Update();
			}
			catch (SPUpdatedConcurrencyException)
			{
				application.Update();
			}
			spsite.Features.Add(new Guid("071DE60D-4B02-4076-B001-B456E93146FE"), false, SPFeatureDefinitionScope.Farm);
			SPWeb rootWeb = spsite.RootWeb;
			HelpCollectionManager.SetHelpSitePermissions(rootWeb);
			return spsite;
		}

		// Token: 0x0601123D RID: 70205 RVA: 0x006A4D4C File Offset: 0x006A2F4C
		internal static void SetHelpSitePermissions(SPWeb helpWeb)
		{
			Uri centralAdminUri = HelpCollectionManager.GetCentralAdminUri();
			using (SPSite spsite = new SPSite(centralAdminUri.AbsoluteUri))
			{
				SPGroup spgroup = spsite.RootWeb.Groups[SPConstants.FarmAdministratorsGroupId];
				if (spgroup != null)
				{
					using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
					{
						foreach (object obj in spgroup.Users)
						{
							SPUser spuser = (SPUser)obj;
							helpWeb.SiteAdministrators.AddUser(spuser);
						}
					}
				}
			}
		}

		// Token: 0x0601123E RID: 70206 RVA: 0x006A4E18 File Offset: 0x006A3018
		internal static void EnsureHelpSiteCollection()
		{
			SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
			if (local == null)
			{
				return;
			}
			using (SPSite helpSiteCollection = HelpCollectionManager.GetHelpSiteCollection())
			{
				if (helpSiteCollection != null)
				{
					return;
				}
			}
			string loginName;
			using (SPSite spsite = local.Sites["/"])
			{
				if (spsite == null)
				{
					return;
				}
				loginName = spsite.Owner.LoginName;
			}
			using (SPSite spsite2 = HelpCollectionManager.CreateHelpSiteCollection(local, loginName))
			{
				if (spsite2 != null)
				{
					SPWeb rootWeb = spsite2.RootWeb;
					HelpCollectionManager.EnsureHelpLibraryCreated(rootWeb);
				}
			}
		}

		// Token: 0x0601123F RID: 70207 RVA: 0x006A4ED0 File Offset: 0x006A30D0
		public static SPList GetHelpLibrary(SPWeb helpWeb)
		{
			SPList splist = null;
			try
			{
				string localizedString = SPUtility.GetLocalizedString("$Resources:core,lists_Folder;", "core", helpWeb.Language);
				string text = localizedString + "/" + SPUtility.GetLocalizedString("$Resources:core,HelpProductHelpLibraryFolder;", "core", helpWeb.Language);
				splist = helpWeb.GetList(helpWeb.GetServerRelativeUrlFromUrl(text));
			}
			catch (ArgumentException)
			{
				splist = null;
			}
			catch (IOException)
			{
				splist = null;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1630629488U, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.Medium, "{0}", new object[] { ex.ToString() });
				throw;
			}
			return splist;
		}

		// Token: 0x06011240 RID: 70208 RVA: 0x006A4F88 File Offset: 0x006A3188
		public static SPList EnsureHelpLibraryCreated(SPWeb helpWeb)
		{
			SPList splist = HelpCollectionManager.GetHelpLibrary(helpWeb);
			if (splist == null)
			{
				string text = "$Resources:core,HelpProductHelpLibraryName;";
				string localizedString = SPUtility.GetLocalizedString("$Resources:core,lists_Folder;", "core", helpWeb.Language);
				string text2 = localizedString + "/" + SPUtility.GetLocalizedString("$Resources:core,HelpProductHelpLibraryFolder;", "core", helpWeb.Language);
				string text3 = "$Resources:core,HelpProductHelpLibraryDescription;";
				SPListTemplate splistTemplate = HelpCollectionManager.GetHelpLibraryTemplate(helpWeb);
				if (splistTemplate == null)
				{
					helpWeb.Site.Features.Add(new Guid("071DE60D-4B02-4076-B001-B456E93146FE"), false, SPFeatureDefinitionScope.Farm);
					splistTemplate = HelpCollectionManager.GetHelpLibraryTemplate(helpWeb);
				}
				splist = HelpCollectionManager.CreateHelpLibrary(splistTemplate, helpWeb, text, text2, text3);
				HelpCollectionManager.SetHelpLibraryPermissions(splist);
			}
			return splist;
		}

		// Token: 0x06011241 RID: 70209 RVA: 0x006A502C File Offset: 0x006A322C
		private static SPListTemplate GetHelpLibraryTemplate(SPWeb web)
		{
			SPListTemplate splistTemplate = null;
			SPListTemplate splistTemplate3;
			try
			{
				foreach (object obj in web.ListTemplates)
				{
					SPListTemplate splistTemplate2 = (SPListTemplate)obj;
					if (splistTemplate2.InternalName.Equals("HelpLibrary", StringComparison.OrdinalIgnoreCase))
					{
						splistTemplate = splistTemplate2;
					}
				}
				splistTemplate3 = splistTemplate;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1630629489U, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.Medium, "{0}", new object[] { ex.ToString() });
				throw;
			}
			return splistTemplate3;
		}

		// Token: 0x06011242 RID: 70210 RVA: 0x006A50DC File Offset: 0x006A32DC
		public static SPList CreateHelpLibrary(SPListTemplate helpTemplate, SPWeb site, string title, string listFolder, string description)
		{
			SPList splist = null;
			try
			{
				Guid guid = site.Lists.Add(title, description, listFolder, helpTemplate.FeatureId.ToString(), (int)helpTemplate.Type, Convert.ToString(helpTemplate.Type, CultureInfo.InvariantCulture));
				splist = site.Lists[guid];
				splist.EnableAttachments = false;
				splist.ContentTypesEnabled = true;
				splist.EnableFolderCreation = false;
				splist.EnableSchemaCaching = true;
				splist.ForceCheckout = true;
				splist.OnQuickLaunch = true;
				splist.EnableVersioning = true;
				splist.Update();
			}
			catch (Exception ex)
			{
				if (splist != null)
				{
					site.Lists.Delete(splist.ID);
				}
				ULS.SendTraceTag(1630629490U, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.Medium, "{0}", new object[] { ex.ToString() });
				throw;
			}
			return splist;
		}

		// Token: 0x06011243 RID: 70211 RVA: 0x006A51C4 File Offset: 0x006A33C4
		internal static bool SetHelpLibraryPermissions(SPList splistHelp)
		{
			bool flag = false;
			if (splistHelp == null)
			{
				return false;
			}
			SPWeb parentWeb = splistHelp.ParentWeb;
			try
			{
				SPGroup spgroup = HelpCollectionManager.GetHelpGroup(parentWeb);
				if (spgroup == null)
				{
					spgroup = HelpCollectionManager.CreateHelpGroup(parentWeb);
				}
				if (spgroup == null)
				{
					ULSEvent.eventULS6769.Send("Unable to refresh permissions for Help list and group (helpGroup is null).");
					return false;
				}
				SPRoleAssignment sproleAssignment = new SPRoleAssignment(spgroup);
				SPRoleDefinition byType = parentWeb.RoleDefinitions.GetByType(SPRoleType.Reader);
				if (byType == null)
				{
					ULSEvent.eventULS6769.Send("Unable to refresh permissions for Help list and group (readerRoleDefinition is null).");
					return false;
				}
				sproleAssignment.RoleDefinitionBindings.Add(byType);
				splistHelp.BreakRoleInheritance(true);
				splistHelp.RoleAssignments.Add(sproleAssignment);
			}
			catch (UnauthorizedAccessException ex)
			{
				flag = false;
				ULS.SendTraceTag(1630629493U, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.High, "{0}", new object[] { ex.ToString() });
			}
			catch (IOException ex2)
			{
				flag = false;
				ULS.SendTraceTag(1630629494U, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.High, "{0}", new object[] { ex2.ToString() });
			}
			catch (SPException ex3)
			{
				flag = false;
				ULS.SendTraceTag(1630629495U, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.High, "{0}", new object[] { ex3.ToString() });
			}
			return flag;
		}

		// Token: 0x06011244 RID: 70212 RVA: 0x006A5320 File Offset: 0x006A3520
		public static SPGroup GetHelpGroup(SPWeb spweb)
		{
			SPGroup spgroup = null;
			try
			{
				spgroup = spweb.SiteGroups["HelpGroup"];
			}
			catch (SPException)
			{
				spgroup = null;
			}
			catch (UnauthorizedAccessException)
			{
				spgroup = null;
			}
			catch (IOException)
			{
				spgroup = null;
			}
			catch (ArgumentException)
			{
				spgroup = null;
			}
			if (spgroup != null && spgroup.ID == 0)
			{
				spgroup = null;
			}
			return spgroup;
		}

		// Token: 0x06011245 RID: 70213 RVA: 0x006A5398 File Offset: 0x006A3598
		public static SPGroup CreateHelpGroup(SPWeb spweb)
		{
			SPGroup spgroup = HelpCollectionManager.GetHelpGroup(spweb);
			if (spgroup == null)
			{
				try
				{
					spweb.SiteGroups.Add("HelpGroup", spweb.CurrentUser, spweb.CurrentUser, SPResource.GetString("HelpGroupDescription", new object[0]));
					spgroup = spweb.SiteGroups["HelpGroup"];
					spgroup.Owner = spgroup;
					spgroup.Update();
					HelpCollectionManager.RefreshHelpGroupMembership(spweb);
				}
				catch (SqlException)
				{
				}
			}
			return spgroup;
		}

		// Token: 0x06011246 RID: 70214 RVA: 0x006A5418 File Offset: 0x006A3618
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
				SPGroup helpGroup = HelpCollectionManager.GetHelpGroup(spweb);
				if (helpGroup == null)
				{
					ULSEvent.eventULS6769.Send("Unable to refresh permissions for Help list and group (helpGroup is null).");
					return false;
				}
				for (int i = helpGroup.Users.Count - 1; i >= 0; i--)
				{
					SPUser spuser = helpGroup.Users.ItemAtIndex(i) as SPUser;
					if (spuser.LoginName != spweb.CurrentUser.LoginName)
					{
						try
						{
							helpGroup.Users.Remove(spuser.LoginName);
						}
						catch (SPException ex)
						{
							ULSEvent.eventULS6769.Send("Unable to refresh permissions for Help list and group (" + ex.ToString() + ").");
						}
					}
				}
				SPFarm farm = spweb.Site.WebApplication.Farm;
				SPWebServiceCollection spwebServiceCollection = new SPWebServiceCollection(farm);
				foreach (SPWebService spwebService in spwebServiceCollection)
				{
					foreach (SPApplicationPool spapplicationPool in spwebService.ApplicationPools)
					{
						string text2 = "Added by SPHelpCollectionManager.RefreshHelpGroupMembership() on " + DateTime.Now.ToString();
						helpGroup.AddUser(spapplicationPool.Username, null, spapplicationPool.Username, text2);
					}
				}
				flag = true;
			}
			catch (UnauthorizedAccessException ex2)
			{
				flag = false;
				ULS.SendTraceTag(1630629498U, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.High, "{0}", new object[] { ex2.ToString() });
			}
			catch (IOException ex3)
			{
				flag = false;
				ULS.SendTraceTag(1630629680U, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.High, "{0}", new object[] { ex3.ToString() });
			}
			catch (SPException ex4)
			{
				flag = false;
				ULS.SendTraceTag(1630629681U, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.High, "{0}", new object[] { ex4.ToString() });
			}
			if (!flag)
			{
				ULSEvent.eventULS6769.Send("Unable to refresh permissions for Help list and group (" + text + ").");
			}
			return flag;
		}

		// Token: 0x06011247 RID: 70215 RVA: 0x006A56CC File Offset: 0x006A38CC
		internal static Uri GetCentralAdminUri()
		{
			SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
			return local.GetResponseUri(SPUrlZone.Default);
		}

		// Token: 0x06011248 RID: 70216 RVA: 0x006A56E8 File Offset: 0x006A38E8
		internal static string GetDefaultRootPathToManifests()
		{
			return Path.Combine(new string[] { SPUtility.GetCurrentGenericSetupPath("HCCab") });
		}

		// Token: 0x06011249 RID: 70217 RVA: 0x006A5714 File Offset: 0x006A3914
		internal static List<string> GetHelpCabsInPath(string pathToHelpCabDirectory, uint locale, string[] hcCabNames)
		{
			List<string> list = new List<string>();
			List<string> list2 = new List<string>();
			List<string> list3 = new List<string>();
			if (string.IsNullOrEmpty(pathToHelpCabDirectory))
			{
				pathToHelpCabDirectory = HelpCollectionManager.GetDefaultRootPathToManifests();
			}
			list2.Add(pathToHelpCabDirectory);
			string text = Path.Combine(pathToHelpCabDirectory, locale.ToString(CultureInfo.InvariantCulture));
			if (HelpCollectionManager.isValidLocaleDir(text))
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
			foreach (string text3 in list2)
			{
				foreach (string text4 in list3)
				{
					foreach (string text5 in Directory.GetFiles(text3, text4))
					{
						list.Add(text5);
					}
				}
			}
			return list;
		}

		// Token: 0x0601124A RID: 70218 RVA: 0x006A5870 File Offset: 0x006A3A70
		public static void InstallHelpCollections(string pathToHelpCabDirectory)
		{
			HelpCollectionManager.InstallHelpCollections(pathToHelpCabDirectory, 0U, null);
		}

		// Token: 0x0601124B RID: 70219 RVA: 0x006A587A File Offset: 0x006A3A7A
		public static void InstallHelpCollections(string pathToHelpCabDirectory, uint locale)
		{
			HelpCollectionManager.InstallHelpCollections(pathToHelpCabDirectory, locale, null);
		}

		// Token: 0x0601124C RID: 70220 RVA: 0x006A5884 File Offset: 0x006A3A84
		public static void InstallHelpCollections(string pathToHelpCabDirectory, uint locale, string[] hcCabNames)
		{
			List<string> helpCabsInPath = HelpCollectionManager.GetHelpCabsInPath(pathToHelpCabDirectory, locale, hcCabNames);
			foreach (string text in helpCabsInPath)
			{
				try
				{
					HelpCollectionManager.InstallOneHelpCollection(text);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1630629683U, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.Medium, "{0}", new object[] { ex.ToString() });
				}
			}
		}

		// Token: 0x0601124D RID: 70221 RVA: 0x006A5918 File Offset: 0x006A3B18
		public static void InstallOneHelpCollection(string pathToHelpCab)
		{
			HelpCollectionManager.EnsureHelpSiteCollection();
			using (SPSite helpSiteCollection = HelpCollectionManager.GetHelpSiteCollection())
			{
				if (helpSiteCollection != null)
				{
					SPWeb rootWeb = helpSiteCollection.RootWeb;
					SPList splist = HelpCollectionManager.EnsureHelpLibraryCreated(rootWeb);
					if (splist != null)
					{
						HelpCabImporter helpCabImporter = new HelpCabImporter(splist);
						HelpCollectionManager.ValidateHelpCab(pathToHelpCab);
						string text = Path.Combine(Path.GetTempPath(), Path.GetFileNameWithoutExtension(pathToHelpCab));
						helpCabImporter.CabFile = pathToHelpCab;
						helpCabImporter.TempDir = text;
						helpCabImporter.ExtractCab();
						try
						{
							helpCabImporter.LoadData();
						}
						finally
						{
							helpCabImporter.DeleteTempDir();
						}
					}
				}
			}
		}

		// Token: 0x0601124E RID: 70222 RVA: 0x006A59B4 File Offset: 0x006A3BB4
		public static void UninstallAllHelpCollections(uint locale)
		{
			try
			{
				if (locale > 0U)
				{
					CultureInfo.GetCultureInfo((int)locale);
				}
			}
			catch (ArgumentException)
			{
				return;
			}
			using (SPSite helpSiteCollection = HelpCollectionManager.GetHelpSiteCollection())
			{
				if (helpSiteCollection != null)
				{
					bool administratorOperationMode = helpSiteCollection.AdministratorOperationMode;
					helpSiteCollection.AdministratorOperationMode = true;
					try
					{
						SPWeb rootWeb = helpSiteCollection.RootWeb;
						SPList splist = HelpCollectionManager.EnsureHelpLibraryCreated(rootWeb);
						if (splist != null)
						{
							SPContentTypeId spcontentTypeId = splist.ContentTypes.BestMatch(new SPContentTypeId("0x01200096501358E9504b1a98FE7E8AC436060F"));
							List<string> list = new List<string>();
							SPFolderCollection subFolders = splist.RootFolder.SubFolders;
							string[] array = new string[] { ";#" };
							foreach (object obj in subFolders)
							{
								SPFolder spfolder = (SPFolder)obj;
								if (spfolder.Item != null && spfolder.Item.ContentTypeId.IsChildOf(spcontentTypeId))
								{
									if (locale != 0U)
									{
										string text = spfolder.Item["HelpLocaleId"].ToString();
										List<string> list2 = new List<string>();
										list2.AddRange(text.Split(array, StringSplitOptions.RemoveEmptyEntries));
										if (list2.Contains(locale.ToString(CultureInfo.InvariantCulture)))
										{
											list.Add(spfolder.ServerRelativeUrl);
										}
									}
									else
									{
										list.Add(spfolder.ServerRelativeUrl);
									}
								}
							}
							foreach (string text2 in list)
							{
								try
								{
									SPFolder folder = splist.ParentWeb.GetFolder(text2);
									string name = folder.Name;
									folder.Delete();
									ULS.SendTraceTag(1630629684U, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.Medium, "{0}", new object[] { "Uninstall_All_HCs has deleted HelpCollection " + name });
								}
								catch (Exception ex)
								{
									ULS.SendTraceTag(1630629685U, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.Medium, "{0}", new object[] { ex.ToString() });
									throw;
								}
							}
						}
					}
					finally
					{
						helpSiteCollection.AdministratorOperationMode = administratorOperationMode;
					}
				}
			}
		}

		// Token: 0x0601124F RID: 70223 RVA: 0x006A5C68 File Offset: 0x006A3E68
		public static void UninstallOneHelpCollection(string helpCollectionName)
		{
			if (string.IsNullOrEmpty(helpCollectionName))
			{
				return;
			}
			using (SPSite helpSiteCollection = HelpCollectionManager.GetHelpSiteCollection())
			{
				if (helpSiteCollection != null)
				{
					HelpCollectionManager.UninstallOneHelpCollection(helpCollectionName, helpSiteCollection);
				}
			}
		}

		// Token: 0x06011250 RID: 70224 RVA: 0x006A5CAC File Offset: 0x006A3EAC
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
				SPList splist = HelpCollectionManager.EnsureHelpLibraryCreated(rootWeb);
				if (splist != null)
				{
					SPContentTypeId spcontentTypeId = splist.ContentTypes.BestMatch(new SPContentTypeId("0x01200096501358E9504b1a98FE7E8AC436060F"));
					SPFolderCollection subFolders = splist.RootFolder.SubFolders;
					bool flag = false;
					foreach (object obj in subFolders)
					{
						SPFolder spfolder = (SPFolder)obj;
						if (spfolder.Item != null && spfolder.Item.ContentTypeId.IsChildOf(spcontentTypeId))
						{
							string name = spfolder.Item.Name;
							if (string.Equals(name, helpCollectionName))
							{
								flag = true;
								try
								{
									spfolder.Delete();
									ULS.SendTraceTag(1630629686U, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.Medium, "{0}", new object[] { "HelpCollectionManager has deleted Help Collection " + name });
									break;
								}
								catch (Exception ex)
								{
									ULS.SendTraceTag(1630629687U, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.Medium, "{0}", new object[] { ex.ToString() });
									throw;
								}
							}
						}
					}
					if (!flag)
					{
						throw new ArgumentException(SPResource.GetString("HelpGetCollectionFailedNull", new object[] { helpCollectionName }));
					}
				}
			}
			finally
			{
				helpSite.AdministratorOperationMode = administratorOperationMode;
			}
		}

		// Token: 0x06011251 RID: 70225 RVA: 0x006A5E7C File Offset: 0x006A407C
		internal static bool isValidLocaleDir(string LocaleDirPath)
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(LocaleDirPath);
			if (!directoryInfo.Exists)
			{
				return false;
			}
			bool flag;
			try
			{
				int num = int.Parse(directoryInfo.Name, CultureInfo.InvariantCulture);
				CultureInfo.GetCultureInfo(num);
				flag = true;
			}
			catch (ArgumentException)
			{
				flag = false;
			}
			catch (FormatException)
			{
				flag = false;
			}
			catch (OverflowException)
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x06011252 RID: 70226 RVA: 0x006A5EF0 File Offset: 0x006A40F0
		internal static void ValidateHelpCab(string helpCabPath)
		{
			FileInfo fileInfo = new FileInfo(helpCabPath);
			if (!fileInfo.Exists)
			{
				throw new FileNotFoundException(SPResource.GetString("HelpCabPathInvalidException", new object[0]), "helpCabPath");
			}
			if (!fileInfo.Extension.Equals(".cab", StringComparison.OrdinalIgnoreCase))
			{
				throw new ArgumentException(SPResource.GetString("HelpCabPathInvalidException", new object[0]), "helpCabPath");
			}
		}

		// Token: 0x0400B56E RID: 46446
		private const string HelpCollectionWebTemplate = "STS#1";
	}
}
