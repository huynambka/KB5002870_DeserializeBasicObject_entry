using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Remoting;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.SharePoint.Administration.AccessControl;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Administration.Health;
using Microsoft.SharePoint.AdministrationOperation;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Help;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Administration;

[Guid("4C0FA7BC-0812-4ed2-80AB-89D752898BC6")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPAdministrationWebApplication : SPWebApplication, IBackupRestore
{
	public enum SPEndOfSupportSeverityLevel
	{
		Default,
		Attention,
		Warning,
		Alert
	}

	private const string ADMIN_RESOURCES_PATH = "AdminResources";

	private const string ADMIN_BIN_PATH = "AdminBin";

	internal const string ADMIN_HELP_COLLECTION = "WSSCentralAdmin";

	internal const string ADMIN_SITE_LOGO_URL = "/_layouts/15/images/siteIcon.png";

	internal const string ADMIN_SITEMAP_NAME = "admin.sitemap";

	private static readonly string[,] s_AdminContentDbTablesUsedByContentApplications = new string[10, 2]
	{
		{ "AllUserData", "select" },
		{ "AllDocs", "select" },
		{ "AppPrincipals", "select" },
		{ "Docs", "select" },
		{ "DocsToStreams", "select" },
		{ "StorageMetrics", "select" },
		{ "TVF_Docs_Url", "select" },
		{ "TVF_Webs_Id", "select" },
		{ "UserData", "select" },
		{ "versions", "select" }
	};

	private static readonly string[] s_AdminContentDbSprocsUsedByContentApplications = new string[18]
	{
		"proc_EnumResourcesAtScope", "proc_EnumResourceValuesForAllLangs", "proc_FetchDocForHttpGet", "proc_GetTpWebMetaDataAndListMetaData", "proc_GetAuditMask", "proc_GetContainingList", "proc_GetListFields", "proc_GetListMetaDataAndEventReceivers", "proc_GetDocIdUrl", "proc_GetDocsMetaInfo",
		"proc_GetWebFeatureList", "proc_ListUrls", "proc_SecAddWebMembership", "proc_SecGetSiteGroupByTitle", "proc_SecGetUserAccountDirectoryPath", "proc_SecGetUserPermissionOnGroup", "proc_SecRefreshDynamicClaims", "proc_SecRefreshToken"
	};

	internal static readonly string ADMIN_SOAP_PATH = "16\\admisapi";

	internal static readonly string ADMIN_SETTINGS_PATH = "16\\template\\admin";

	[Persisted]
	private DateTime m_UpgradeJobSuccessTime = DateTime.MinValue;

	[Persisted]
	private bool m_StatusBarEnabled = true;

	[Persisted]
	private bool m_EndOfSupportNotificationHidden;

	protected internal override string[] DatabaseRoles => new string[1] { "AdminContent" };

	public override string DefaultServerComment => SPConstants.AdminSiteName;

	public static SPAdministrationWebApplication Local => GetInstanceLocalToFarm(SPFarm.Local);

	[Obsolete("The admin task list is obsolete.", false)]
	public SPList AdministrativeTasks
	{
		get
		{
			Uri responseUri = GetResponseUri(SPUrlZone.Default);
			using SPSite sPSite = new SPSite(base.Farm, responseUri, contextSite: false);
			SPListCollection lists = sPSite.RootWeb.Lists;
			foreach (SPList item in lists)
			{
				if (item.BaseTemplate == SPListTemplateType.AdminTasks)
				{
					return item;
				}
			}
			return null;
		}
	}

	public SPHealthRulesList HealthRules
	{
		get
		{
			SPSite sPSite = base.Sites["/"];
			if (sPSite == null)
			{
				return null;
			}
			SPWeb rootWeb = sPSite.RootWeb;
			if (rootWeb == null)
			{
				sPSite.Dispose();
				return null;
			}
			SPListCollection listsOfTemplate = rootWeb.GetListsOfTemplate(SPListTemplateType.HealthRules);
			if (listsOfTemplate.Count != 1)
			{
				ULS.SendTraceTag(1647602808u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Unexpected, "More than one list is using the health rules template.  This is unsupported.  The new list should be deleted.");
			}
			if (listsOfTemplate.Count > 0)
			{
				return listsOfTemplate[0] as SPHealthRulesList;
			}
			rootWeb.Dispose();
			sPSite.Dispose();
			return null;
		}
	}

	public SPHealthReportsList HealthReports
	{
		get
		{
			SPSite sPSite = base.Sites["/"];
			if (sPSite == null)
			{
				return null;
			}
			SPWeb rootWeb = sPSite.RootWeb;
			if (rootWeb == null)
			{
				sPSite.Dispose();
				return null;
			}
			SPListCollection listsOfTemplate = rootWeb.GetListsOfTemplate(SPListTemplateType.HealthReports);
			if (listsOfTemplate.Count != 1)
			{
				ULS.SendTraceTag(1664573812u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Unexpected, "More than one list is using the health reports template.  This is unsupported.  The new list should be deleted.");
			}
			if (listsOfTemplate.Count > 0)
			{
				return listsOfTemplate[0] as SPHealthReportsList;
			}
			rootWeb.Dispose();
			sPSite.Dispose();
			return null;
		}
	}

	public override bool IsAdministrationWebApplication => true;

	public bool StatusBarEnabled
	{
		get
		{
			return m_StatusBarEnabled;
		}
		set
		{
			m_StatusBarEnabled = value;
		}
	}

	public bool EndOfSupportNotificationHidden
	{
		get
		{
			return m_EndOfSupportNotificationHidden;
		}
		set
		{
			m_EndOfSupportNotificationHidden = value;
		}
	}

	string IBackupRestore.Name
	{
		get
		{
			return SPConstants.AdminSiteName;
		}
		set
		{
		}
	}

	public SPAdministrationWebApplication()
	{
		m_BrowserCEIPEnabled = true;
	}

	public SPAdministrationWebApplication(string name, SPWebService service, SPApplicationPool applicationPool)
		: base(name, service, applicationPool)
	{
		base.InheritDataRetrievalSettings = false;
		m_BrowserCEIPEnabled = true;
	}

	internal static SPAdministrationWebApplication CreateDefaultInstance(SqlConnectionStringBuilder administrationContentDatabase, SPWebService adminService, IdentityType identityType, string farmUser, SecureString farmPassword)
	{
		SqlConnectionStringBuilder suggestedConnectionString = administrationContentDatabase;
		if (suggestedConnectionString == null)
		{
			suggestedConnectionString = new SqlConnectionStringBuilder(adminService.ConfigurationDatabase.DatabaseConnectionString);
			suggestedConnectionString.InitialCatalog = SPConstants.DefaultAdminContentDbName;
			SPDatabase.GenerateRandomName(ref suggestedConnectionString);
		}
		int num = (SPGlobal.IsSPO ? 10000 : SPGlobalAdmin.GenerateRandomPort());
		UriBuilder uriBuilder = new UriBuilder();
		uriBuilder.Port = num;
		uriBuilder.Scheme = Uri.UriSchemeHttp;
		uriBuilder.Host = Environment.MachineName;
		bool valueOrDefault = adminService.Farm.InitializationSettings.GetValueOrDefault("CentralAdminNTLM", defaultValue: false);
		SPWebApplication sPWebApplication = SPWebApplication.CreateDefaultInstance(adminService, Guid.NewGuid(), SPConstants.AdminSiteName, identityType, farmUser, farmPassword, SPConstants.AdminSiteName, secureSocketsLayer: false, string.Empty, num, iisAllowAnonymous: false, null, uriBuilder.Uri, valueOrDefault, createDatabase: true, suggestedConnectionString.DataSource, suggestedConnectionString.InitialCatalog, suggestedConnectionString.UserID, suggestedConnectionString.Password, null, autoActivateFeatures: true);
		if (!sPWebApplication.IsPrebaked)
		{
			SPSite sPSite = null;
			try
			{
				sPSite = sPWebApplication.Sites["/"];
			}
			catch
			{
				sPSite = null;
			}
			if (sPSite != null)
			{
				sPSite.RootWeb.SiteLogoUrl = "/_layouts/15/images/siteIcon.png";
				sPSite.RootWeb.SiteLogoDescription = string.Empty;
				sPSite.RootWeb.Update();
			}
			else
			{
				string ownerLogin = null;
				using (WindowsIdentity windowsIdentity = WindowsIdentity.GetCurrent())
				{
					ownerLogin = windowsIdentity.Name;
				}
				sPWebApplication.ContentDatabases[0].GetSiteCountFromDb(sPWebApplication.ConfigurationDatabase);
				using SPSite sPSite2 = sPWebApplication.Sites.Add(string.Empty, "$Resources:core,nav_CentralAdministrationHome;", null, (uint)SPGlobal.ServerCulture.LCID, 15, "CENTRALADMIN", ownerLogin, null, null, null, null, null);
				CreateAdministratorsGroup(sPSite2, farmUser);
				EnsureContentApplicationSqlRole(sPSite2.ContentDatabase);
				using (SPWeb sPWeb = sPSite2.RootWeb)
				{
					HelpContextManager.SetAdminHelpPreferences(sPWeb);
					sPWeb.SiteLogoUrl = "/_layouts/15/images/siteIcon.png";
					sPWeb.SiteLogoDescription = string.Empty;
					sPWeb.Update();
				}
				sPSite2.ActivateHelpCollection("WSSCentralAdmin");
			}
		}
		return (SPAdministrationWebApplication)sPWebApplication;
	}

	internal static void EnsureContentApplicationSqlRole(SPContentDatabase db)
	{
		ULS.SendTraceTag(959734628u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Ensuring that the sql role, {0}, exists in the administration content database, {1}.", SPConstants.ContentApplicationSqlRole, SqlSession.GetConnectionStringForLogging(db.DatabaseConnectionString));
		try
		{
			db.AddRole(SPConstants.ContentApplicationSqlRole);
		}
		catch (SqlException)
		{
			ULS.SendTraceTag(959734629u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "The sql role, {0}, could not be created in the configuration database.  This message may be expected if the role already exists.", SPConstants.ContentApplicationSqlRole);
		}
		ULS.SendTraceTag(959734630u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Granting the sql role, {0}, permission to access some tables in the admin content database.", SPConstants.ContentApplicationSqlRole);
		for (int i = 0; i < s_AdminContentDbTablesUsedByContentApplications.GetLength(0); i++)
		{
			db.GrantTableAccess(SPConstants.ContentApplicationSqlRole, s_AdminContentDbTablesUsedByContentApplications[i, 0], s_AdminContentDbTablesUsedByContentApplications[i, 1]);
		}
		GrantContentAppPoolRoleAccessToNVPTables(db);
		ULS.SendTraceTag(959734631u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Granting the sql role, {0}, permission to access some stored procedures in the admin content database.", SPConstants.ContentApplicationSqlRole);
		string[] array = s_AdminContentDbSprocsUsedByContentApplications;
		foreach (string storedProcedure in array)
		{
			db.GrantStoredProcedureAccess(SPConstants.ContentApplicationSqlRole, storedProcedure);
		}
	}

	public override void Provision()
	{
		SPWebServiceInstance localAdministration = SPWebServiceInstance.LocalAdministration;
		if (localAdministration.Status != SPObjectStatus.Provisioning && localAdministration.Status != SPObjectStatus.Online)
		{
			ULS.SendTraceTag(946614390u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "{0}", string.Format(CultureInfo.InvariantCulture, "Provisioning of the web application, {0}, has been bypassed because the service instance {1} has a status of {2}.", new object[3]
			{
				ToString(),
				localAdministration.ToString(),
				localAdministration.Status.ToString()
			}));
			return;
		}
		base.Provision();
		List<SPIisWebSite> localIisWebSites = GetLocalIisWebSites();
		foreach (SPIisWebSite item in localIisWebSites)
		{
			if (item == null)
			{
				continue;
			}
			ULS.SendTraceTag(946614391u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "{0}", string.Format(CultureInfo.InvariantCulture, "Provisioning the administration web application at iis instance {0} on the local machine.", new object[1] { item.InstanceId }));
			try
			{
				using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(SPUtilityInternal.VKEY_FPSEVer, writable: true);
				if (registryKey != null)
				{
					ULS.SendTraceTag(946614392u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "{0}", string.Format(CultureInfo.InvariantCulture, "Storing the instance id ({0}) of the admin site in the registry.", new object[1] { item.InstanceId }));
					registryKey.SetValue(SPConstants.AdminServerLocationName, item.InstanceId.ToString(CultureInfo.InvariantCulture), RegistryValueKind.String);
				}
			}
			catch
			{
				ULS.SendTraceTag(1635149168u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "The location of the administration site will not be explicitly set on this machine.  Backward compatibility code which relies on this may not function correctly.");
			}
			Uri uri = item.GetUrisFromBindings()[0];
			ULS.SendTraceTag(946614393u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "{0}", string.Format(CultureInfo.InvariantCulture, "Adding a new admin site uri, {0}, to the alternate url mappings for the admin web app.", new object[1] { uri.OriginalString }));
			base.AlternateUrls.Add(new SPAlternateUrl(uri, SPUrlZone.Default), fUpdate: true, throwIfExists: false);
			item.Dispose();
			break;
		}
	}

	public override void Unprovision()
	{
		List<SPIisWebSite> localIisWebSites = GetLocalIisWebSites();
		foreach (SPIisWebSite item in localIisWebSites)
		{
			foreach (Uri urisFromBinding in item.GetUrisFromBindings())
			{
				SPAlternateUrl sPAlternateUrl = new SPAlternateUrl(urisFromBinding, SPUrlZone.Default);
				if (base.AlternateUrls.Contains(sPAlternateUrl) && !base.AlternateUrls.GetResponseUrl(SPUrlZone.Default, withFallback: false).Equals(sPAlternateUrl))
				{
					base.AlternateUrls.Remove(sPAlternateUrl);
				}
			}
		}
		base.Unprovision();
		foreach (SPIisWebSite item2 in localIisWebSites)
		{
			item2.Unprovision();
			item2.Dispose();
		}
		CleanupAdminWebConfigs();
	}

	public static SPAdministrationWebApplication GetInstanceLocalToFarm(SPFarm farm)
	{
		if (farm != null && farm.Services != null)
		{
			SPWebService value = farm.Services.GetValue<SPWebService>(SPConstants.AdminObjectName);
			if (value != null)
			{
				return value.WebApplications.GetValue<SPAdministrationWebApplication>();
			}
		}
		return null;
	}

	public override void UpdateCredentials(string formerUsername)
	{
		ULS.SendTraceTag(946614394u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Entered SPAdministrationWebApplication.UpdateCredentials({0})", new object[1] { formerUsername }));
		if (SPUserUtility.VirtualAccountEnabled && base.ApplicationPool.CurrentIdentityType == IdentityType.ApplicationPoolIdentity)
		{
			ULS.SendTraceTag(34165981u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "SPAdministrationWebApplication is provisioned using virtual account. Skip updating timer service and wss writer service process identity.");
			return;
		}
		SPTimerService timerService = base.Farm.TimerService;
		if (timerService != null)
		{
			SPProcessIdentity processIdentity = timerService.ProcessIdentity;
			processIdentity.Username = base.ApplicationPool.Username;
			processIdentity.CurrentIdentityType = base.ApplicationPool.CurrentIdentityType;
			processIdentity.Update();
		}
		SPWriterService value = base.Farm.Services.GetValue<SPWriterService>(SPConstants.VssWriterServiceName);
		if (value != null)
		{
			SPProcessIdentity processIdentity2 = value.ProcessIdentity;
			processIdentity2.Username = base.ApplicationPool.Username;
			processIdentity2.CurrentIdentityType = base.ApplicationPool.CurrentIdentityType;
			processIdentity2.Update();
		}
		ULS.SendTraceTag(946614576u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", "Exiting SPAdministrationWebApplication.UpdateCredentials");
	}

	[Obsolete("The admin task list is obsolete.", false)]
	public bool AdministrativeTaskExists(string systemId)
	{
		if (string.IsNullOrEmpty(systemId))
		{
			throw new ArgumentNullException("systemId");
		}
		SPList administrativeTasks = AdministrativeTasks;
		if (administrativeTasks != null)
		{
			SPListItemCollection items = administrativeTasks.Items;
			foreach (SPListItem item in items)
			{
				string value = (string)item["SystemID"];
				if (!string.IsNullOrEmpty(value) && systemId.Equals(value, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
		}
		return false;
	}

	[Obsolete("The admin task list is obsolete.", false)]
	public SPListItem AddAdministrativeTask(string title, string description, int priority, string actionTitle, string actionUrl)
	{
		SPList administrativeTasks = AdministrativeTasks;
		if (administrativeTasks != null)
		{
			SPListItem sPListItem = administrativeTasks.AddItem();
			sPListItem["Title"] = title;
			sPListItem["Description"] = description;
			sPListItem["Priority"] = priority;
			sPListItem["Action"] = actionUrl + ", " + actionTitle;
			sPListItem.Update();
			return sPListItem;
		}
		return null;
	}

	[Obsolete("The admin task list is obsolete.", false)]
	public void RemoveAdministrativeTask(string systemId)
	{
		if (string.IsNullOrEmpty(systemId))
		{
			throw new ArgumentNullException("systemId");
		}
		string text = string.Empty;
		try
		{
			SPList administrativeTasks = AdministrativeTasks;
			if (administrativeTasks == null)
			{
				return;
			}
			SPListItemCollection items = administrativeTasks.GetItems("SystemID");
			int num = 0;
			foreach (SPListItem item in items)
			{
				text = (string)item["SystemID"];
				if (!string.IsNullOrEmpty(text) && SPUtility.StsCompareStrings(systemId, text))
				{
					items.Delete(num);
					break;
				}
				num++;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(959473779u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "The administration task with SystemId '{0}' could not be deleted. {1}", text, ex.Message);
		}
	}

	[Obsolete("The admin task list is obsolete.", false)]
	public void SwitchAdministrativeTasksView(string baseViewId)
	{
		string viewID = null;
		if (!string.IsNullOrEmpty(baseViewId))
		{
			SPViewCollection views = AdministrativeTasks.Views;
			foreach (SPView item in views)
			{
				if (item.BaseViewID.Equals(baseViewId, StringComparison.OrdinalIgnoreCase))
				{
					viewID = item.InternalName;
					break;
				}
			}
		}
		SPSite sPSite = null;
		SPWeb sPWeb = null;
		try
		{
			sPSite = base.Sites["/"];
			if (sPSite == null)
			{
				return;
			}
			sPWeb = sPSite.RootWeb;
			if (sPWeb == null)
			{
				return;
			}
			SPLimitedWebPartManager limitedWebPartManager = sPWeb.GetLimitedWebPartManager(sPSite.Url + "/default.aspx", PersonalizationScope.Shared);
			foreach (System.Web.UI.WebControls.WebParts.WebPart webPart in limitedWebPartManager.WebParts)
			{
				if (webPart is ListViewWebPart listViewWebPart && listViewWebPart.List.BaseTemplate == SPListTemplateType.AdminTasks)
				{
					uint flags = 0u;
					uint baseViewId2 = 0u;
					limitedWebPartManager.WebPartManager.SPWebParts.ApplyViewToListWebPart(listViewWebPart.StorageKey.ToString("B").ToUpper(CultureInfo.InvariantCulture), listViewWebPart.ListName, viewID, 1u, out flags, out baseViewId2);
					listViewWebPart.ViewGuid = listViewWebPart.StorageKey.ToString("B").ToUpper(CultureInfo.InvariantCulture);
					IListWebPart listWebPart = listViewWebPart;
					listWebPart.ViewFlags = (SPViewFlags)flags;
					listWebPart.ViewId = (int)baseViewId2;
					break;
				}
			}
		}
		finally
		{
			sPWeb?.Dispose();
			sPSite?.Dispose();
		}
	}

	[Obsolete("The admin task list is obsolete.", false)]
	public SPListItem EnsureSystemTask(string title, string description, int priority, string actionTitle, string actionUrl, string service, string systemId)
	{
		SPList administrativeTasks = AdministrativeTasks;
		if (administrativeTasks != null)
		{
			SPListItemCollection items = administrativeTasks.Items;
			foreach (SPListItem item in items)
			{
				if (SPUtilityInternal.StsCompareStrings(item["SystemID"] as string, systemId))
				{
					return item;
				}
			}
			SPListItem sPListItem2 = items.Add();
			sPListItem2["Title"] = title;
			sPListItem2["Description"] = description;
			sPListItem2["Priority"] = priority;
			sPListItem2["Action"] = actionUrl + ", " + actionTitle;
			sPListItem2["SystemID"] = systemId;
			sPListItem2["Service"] = service;
			sPListItem2["SystemTask"] = true;
			sPListItem2.Update();
			return sPListItem2;
		}
		return null;
	}

	public bool CurrentUserIsDelegatedAdministrator()
	{
		bool result = false;
		SPGroup delegatedAdmins = SPCentralAdministrationAcl.DelegatedAdmins;
		if (delegatedAdmins != null && delegatedAdmins.ContainsCurrentUser)
		{
			result = true;
		}
		return result;
	}

	public void GetEndOfSupportMessage(bool useHtml, out SPEndOfSupportSeverityLevel endOfSupportSeverityLevel, out string endOfSupportMessage)
	{
		endOfSupportSeverityLevel = SPEndOfSupportSeverityLevel.Default;
		DateTime t = SPConstants.EndOfSupportDate.AddYears(-2);
		DateTime t2 = SPConstants.EndOfSupportDate.AddMonths(-18);
		SPAdministrationWebApplication local = Local;
		string arg = null;
		using (SPSite sPSite = local.Sites["/"])
		{
			arg = SPUtility.FormatDate(sPSite.RootWeb, SPConstants.EndOfSupportDate, SPDateFormat.LongDate);
		}
		string text = string.Format(SPResource.GetString("EndOfSupportNotification_Message_Approaching"), arg);
		if (DateTime.Compare(DateTime.UtcNow.AddDays(-1.0), t) >= 0)
		{
			if (DateTime.Compare(DateTime.UtcNow.AddDays(-1.0), t2) < 0)
			{
				endOfSupportSeverityLevel = SPEndOfSupportSeverityLevel.Attention;
			}
			else if (DateTime.Compare(DateTime.UtcNow.AddDays(-1.0), SPConstants.EndOfSupportDate) < 0)
			{
				endOfSupportSeverityLevel = SPEndOfSupportSeverityLevel.Warning;
			}
			else
			{
				endOfSupportSeverityLevel = SPEndOfSupportSeverityLevel.Alert;
				text = string.Format(SPResource.GetString("EndOfSupportNotification_Message_Reached"), arg);
			}
		}
		if (useHtml)
		{
			endOfSupportMessage = string.Format("{0} <a href=\"{1}\">{2}</a>", SPHttpUtility.HtmlEncode(text), SPConstants.EndOfSupportNotificationLink, SPHttpUtility.HtmlEncode(SPResource.GetString("EndOfSupportNotification_Learn_CentralAdmin")));
			return;
		}
		string arg2 = string.Format(SPResource.GetString("EndOfSupportNotification_Learn_PowerShell"), SPConstants.EndOfSupportNotificationLink);
		endOfSupportMessage = $"{text} {arg2}";
	}

	public void GetEndOfSupportSeverityLevelData(SPEndOfSupportSeverityLevel endOfSupportSeverityLevel, out string color, out string endOfSupportSeverityLevelMessage)
	{
		switch (endOfSupportSeverityLevel)
		{
		case SPEndOfSupportSeverityLevel.Alert:
			color = "red";
			endOfSupportSeverityLevelMessage = SPResource.GetString("EndOfSupportNotification_SeverityLevelMessage_Alert");
			break;
		case SPEndOfSupportSeverityLevel.Warning:
			color = "yellow";
			endOfSupportSeverityLevelMessage = SPResource.GetString("EndOfSupportNotification_SeverityLevelMessage_Warning");
			break;
		case SPEndOfSupportSeverityLevel.Attention:
			color = "blue";
			endOfSupportSeverityLevelMessage = SPResource.GetString("EndOfSupportNotification_SeverityLevelMessage_Attention");
			break;
		default:
			color = "green";
			endOfSupportSeverityLevelMessage = SPResource.GetString("EndOfSupportNotification_SeverityLevelMessage_Default");
			break;
		}
	}

	public void GetScsEndOfSupportMessage(bool useHtml, out SPEndOfSupportSeverityLevel scsEndOfSupportSeverityLevel, out string endOfSupportMessage)
	{
		scsEndOfSupportSeverityLevel = SPEndOfSupportSeverityLevel.Warning;
		SPAdministrationWebApplication local = Local;
		string arg = null;
		using (SPSite sPSite = local.Sites["/"])
		{
			arg = SPUtility.FormatDate(sPSite.RootWeb, SPConstants.ScsEndOfSupportDate, SPDateFormat.LongDate);
		}
		string text = string.Format(SPResource.GetString("ScsEndOfSupportNotification_Message_Approaching"), arg);
		if (DateTime.Compare(DateTime.UtcNow.AddDays(-1.0), SPConstants.ScsEndOfSupportDate) >= 0)
		{
			scsEndOfSupportSeverityLevel = SPEndOfSupportSeverityLevel.Alert;
		}
		if (useHtml)
		{
			endOfSupportMessage = string.Format("{0} <a href=\"{1}\">{2}</a>", SPHttpUtility.HtmlEncode(text), SPConstants.ScsEndOfSupportNotificationLink, SPHttpUtility.HtmlEncode(SPResource.GetString("ScsEndOfSupportNotification_Learn_CentralAdmin")));
			return;
		}
		string arg2 = string.Format(SPResource.GetString("ScsEndOfSupportNotification_Learn_PowerShell"), SPConstants.ScsEndOfSupportNotificationLink);
		endOfSupportMessage = $"{text} {arg2}";
	}

	private static void GrantContentAppPoolRoleAccessToNVPTables(SPContentDatabase db)
	{
		List<string> list = new List<string>();
		using (SqlCommand command = new SqlCommand("SELECT name FROM sys.tables WHERE name LIKE 'NameValuePair%'"))
		{
			using SqlDataReader sqlDataReader = db.SqlSession.ExecuteReader(command);
			while (sqlDataReader.Read())
			{
				list.Add(sqlDataReader.GetString(0));
			}
		}
		foreach (string item in list)
		{
			db.GrantTableAccess(SPConstants.ContentApplicationSqlRole, item, "select");
		}
	}

	private static void CreateAdministratorsGroup(SPSite site, string farmUser)
	{
		SPWeb rootWeb = site.RootWeb;
		SPGroupCollection siteGroups = rootWeb.SiteGroups;
		siteGroups.Add(SPConstants.FarmAdministratorsGroupId, site.Owner, site.Owner, SPResource.GetString("SharePointAdministratorsSiteGroupDescription"));
		SPGroup sPGroup = siteGroups[SPConstants.FarmAdministratorsGroupId];
		sPGroup.Owner = sPGroup;
		string value = new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null).Translate(typeof(NTAccount)).Value;
		sPGroup.AddUser(value, null, value, null);
		if (!string.IsNullOrEmpty(farmUser))
		{
			sPGroup.AddUser(farmUser, null, farmUser, null);
		}
		sPGroup.Update();
		SPRoleAssignment sPRoleAssignment = new SPRoleAssignment(sPGroup);
		sPRoleAssignment.RoleDefinitionBindings.Add(rootWeb.RoleDefinitions.GetByType(SPRoleType.Administrator));
		rootWeb.RoleAssignments.Add(sPRoleAssignment);
		rootWeb.AllProperties["vti_associategroups"] = sPGroup.ID.ToString(NumberFormatInfo.InvariantInfo);
		rootWeb.AllProperties["vti_associateownergroup"] = sPGroup.ID.ToString(NumberFormatInfo.InvariantInfo);
		rootWeb.Update();
	}

	protected internal override void InstallFiles(DirectoryInfo virtualDirectoryPath, string validationKey, string decryptionKey)
	{
		string rootSetupPath = SPUtility.GetRootSetupPath(ADMIN_SETTINGS_PATH);
		string rootSetupPath2 = SPUtility.GetRootSetupPath(SPWebApplication.WEB_CONFIG_PATH);
		SPAspConfigurationFile.Copy(new FileInfo(rootSetupPath2 + "\\adminweb.config"), new DirectoryInfo(rootSetupPath), null, null, bMergeWebConfig: false, bBackupExistingFile: true);
		UpdateAdminWebConfigAuthorization();
		CopyAdminAppDomainDirectories(virtualDirectoryPath, SPProvisioningAssistant.OverwriteSetting.Always);
		base.InstallFiles(virtualDirectoryPath, validationKey, decryptionKey);
		if (!SPIisProvisioningAssistant.StaticDeploymentEnabled)
		{
			using (new SPMonitoredScope("Merge adminweb.config"))
			{
				FileInfo fileInfo = new FileInfo(virtualDirectoryPath.ToString() + "\\web.config");
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.Load(fileInfo.ToString());
				ULS.SendTraceTag(4318936u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SPAdministrationWebApplication.InstallFiles: Merging admin web.config for file '{0}'.", fileInfo.ToString());
				SPAspConfigurationFile.MergeWebConfig(xmlDocument, "adminwebconfig.*.xml");
				xmlDocument.Save(fileInfo.ToString());
				return;
			}
		}
		ULS.SendTraceTag(4318937u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Skipping web.config merge in IIS Blast mode.");
	}

	internal static void CopyAdminAppDomainDirectories(DirectoryInfo virtualDirectoryPath, SPProvisioningAssistant.OverwriteSetting overwrite)
	{
		string text = virtualDirectoryPath.ToString();
		string rootSetupPath = SPUtility.GetRootSetupPath(SPWebApplication.WEB_CONFIG_PATH);
		if (!SPIisProvisioningAssistant.StaticDeploymentEnabled)
		{
			string newPath = text + "\\App_GlobalResources";
			SPServer.CopyDirectory(new DirectoryInfo(rootSetupPath + "\\AdminResources"), newPath, SPAclGroupAccessLevel.WSSWPG_ReadExecute, recursive: false, overwrite);
			string text2 = text + "\\_app_bin";
			SPServer.CopyDirectory(new DirectoryInfo(rootSetupPath + "\\AdminBin"), text2, SPAclGroupAccessLevel.AppBinFolder, recursive: false, overwrite);
			string rootSetupPath2 = SPAdministrationServiceUtilities.GetRootSetupPath(ADMIN_SETTINGS_PATH);
			SPAspSiteMapFile.Copy(rootSetupPath2, string.Empty, "admin.sitemap", text2, bMergeMaps: true, bBackupExistingFile: true);
		}
	}

	internal static void UpdateAdminWebConfigAuthorization()
	{
		string[] array = new string[2] { ADMIN_SETTINGS_PATH, ADMIN_SOAP_PATH };
		string[] array2 = array;
		foreach (string strSubdir in array2)
		{
			string text = SPUtility.GetRootSetupPath(strSubdir) + "\\web.config";
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(text);
			SPAspConfigurationFile.UpdateAuthorizationInWebConfigXmlDocument(xmlDocument, text);
			if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				xmlDocument.Save(text);
				continue;
			}
			try
			{
				SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
				if (!administrationOperation.DoSaveXmlDocument(xmlDocument.InnerXml, text))
				{
					throw new InvalidOperationException(SPResource.GetString("FailedToSaveXmlDocument", text));
				}
			}
			catch (RemotingException)
			{
				throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted"));
			}
		}
	}

	private void CleanupAdminWebConfigs()
	{
		string[] array = new string[1] { ADMIN_SETTINGS_PATH };
		string[] array2 = array;
		foreach (string strSubdir in array2)
		{
			string text = SPUtility.GetRootSetupPath(strSubdir) + "\\web.config";
			try
			{
				File.Delete(text);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(946614577u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "The administration web.config file, {0}, could not be deleted. {1}", text, ex.Message);
			}
		}
	}

	public override bool OnRestore(object sender, SPRestoreInformation info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		SPAdministrationWebApplication local = Local;
		if (local == null)
		{
			base.OnRestore(sender, info);
			local = Local;
		}
		Uri responseUri = local.GetResponseUri(SPUrlZone.Default);
		string uriString = info.GetParameter("SPServer");
		string parameter = info.GetParameter("SPNewServer");
		if (!string.IsNullOrEmpty(parameter))
		{
			uriString = parameter;
		}
		Uri uri = new Uri(uriString);
		if (uri.Port != responseUri.Port)
		{
			info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("GetAdminPort", uri.Port));
			using SPGlobalAdmin sPGlobalAdmin = new SPGlobalAdmin();
			sPGlobalAdmin.SetAdminPort(uri.Port, uri.Scheme == Uri.UriSchemeHttps);
		}
		else
		{
			info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("GetAdminPort", responseUri.Port));
		}
		return true;
	}
}
