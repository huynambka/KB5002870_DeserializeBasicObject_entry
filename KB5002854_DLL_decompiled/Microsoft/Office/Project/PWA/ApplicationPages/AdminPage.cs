using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server;
using Microsoft.Office.Project.Server.Exceptions;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class AdminPage : PJWebPage
{
	private IList<SectionDefinition> _sectionDefinitions;

	protected PWASiteInstanceSelector instanceSelector;

	protected LinkSections settingsLinks;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.Admin;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_ADMIN");
		PageTitle = PJUtility.GetLocalizedString("ADMIN_MAIN_PAGE_TITLE");
		if (!base.PjContext.IsCentralAdmin)
		{
			((Control)(object)instanceSelector).Visible = false;
		}
		else
		{
			string value = HttpContext.Current.Request.QueryString["siteId"];
			if (string.IsNullOrEmpty(value))
			{
				string text = string.Format(CultureInfo.InvariantCulture, "{0}?{1}", new object[2]
				{
					SPAlternateUrl.ContextUri,
					base.PjContext.SiteIdParameter
				});
				SPUtility.Redirect(text, (SPRedirectFlags)16, HttpContext.Current);
			}
		}
		_sectionDefinitions = new List<SectionDefinition>();
		CalculateLinkSections();
		if (_sectionDefinitions.Count == 0)
		{
			throw new ProjectServerUnauthorizedAccessException();
		}
		settingsLinks.SetSections(_sectionDefinitions);
		PJUtility.RegisterRMBannerStatusBarScripts(((Control)(object)this).Page, base.PjContext);
		LogUserEngagement("Admin");
	}

	private Dictionary<Guid, bool> RetrievePWAPermissions(bool isCentralAdmin)
	{
		Guid[] array = new Guid[24]
		{
			PSSecurityGlobalPermission.ManageUsersAndGroups,
			PSSecurityGlobalPermission.ManageSecurity,
			PSSecurityGlobalPermission.ManageServerConfiguration,
			PSSecurityGlobalPermission.ManageEnterpriseCustomFields,
			PSSecurityGlobalPermission.ManageEnterpriseCalendars,
			PSSecurityGlobalPermission.CleanupProjectServerDatabase,
			PSSecurityGlobalPermission.LogOn,
			PSSecurityGlobalPermission.ManageViews,
			PSSecurityGlobalPermission.ManageGanttChartAndGroupingFormats,
			PSSecurityGlobalPermission.ManageQueue,
			PSSecurityGlobalPermission.ManageCubeBuildingService,
			PSSecurityGlobalPermission.ManageTimesheetAndFinancialPeriods,
			PSSecurityGlobalPermission.ManageTimeTracking,
			PSSecurityGlobalPermission.ManageActiveDirectorySettings,
			PSSecurityGlobalPermission.ManageWindowsSharePointServices,
			PSSecurityGlobalPermission.ViewResourceCenter,
			PSSecurityGlobalPermission.ManageServerEvents,
			PSSecurityGlobalPermission.ManageWorkflow,
			PSSecurityGlobalPermission.ManageMyDelegations,
			PSSecurityGlobalPermission.ManageMyResourceDelegations,
			PSSecurityGlobalPermission.ManageResourceNotifications,
			PSSecurityGlobalPermission.ManagePersonalNotifications,
			PSSecurityGlobalPermission.CanBeDelegate,
			PSSecurityGlobalPermission.ViewTimesheetCenter
		};
		PermissionBitmask globalPermissions = base.PjContext.Security.GetGlobalPermissions();
		Dictionary<Guid, bool> dictionary = new Dictionary<Guid, bool>();
		for (int i = 0; i < array.Length; i++)
		{
			dictionary.Add(array[i], globalPermissions[array[i]]);
		}
		return dictionary;
	}

	private bool CanAcceptTimesheets(TimesheetManagersDataSet ds)
	{
		return ds.TimesheetManagers.Rows.OfType<TimesheetManagersDataSet.TimesheetManagersRow>().Any((TimesheetManagersDataSet.TimesheetManagersRow row) => row.RES_UID == base.PjContext.ContextInfo.UserGuid);
	}

	private void CalculateLinkSections()
	{
		bool isCentralAdmin = base.PjContext.IsCentralAdmin;
		bool isDisplayed = false;
		bool flag = false;
		Dictionary<Guid, bool> dictionary = RetrievePWAPermissions(isCentralAdmin);
		string text = string.Empty;
		flag = base.PjContext.PSI.PWAWebService.IsEmailNotificationEnabled();
		if (isCentralAdmin)
		{
			text = "?" + base.PjContext.SiteIdParameter;
		}
		bool flag2;
		if (isCentralAdmin)
		{
			flag2 = base.PjContext.Security.PermissionMode == Security.PermissionMode.ProjectServer;
		}
		else
		{
			flag2 = base.PjContext.Security.PermissionMode == Security.PermissionMode.ProjectServer;
			isDisplayed = CanAcceptTimesheets(base.PjContext.PSI.AdminWebService.ReadTimesheetManagers());
		}
		_sectionDefinitions.Add(new SectionDefinition(settingsLinks, "idLinkSection_Personal", "HOME_PERSONALSETTINGS_PAGE_TITLE", new SectionLink[5]
		{
			new SectionLink("idPersonal_MyAlerts", "Notification/Self_Notification.aspx", "HOME_PERSONALSETTINGS_MY_ALERTS_LINK", dictionary[PSSecurityGlobalPermission.ManagePersonalNotifications] && !base.PjContext.IsDelegate && flag, false),
			new SectionLink("idPersonal_MyResourceAlerts", "Notification/Mgr_Notification.aspx", "HOME_PERSONALSETTINGS_RESOURCE_ALERTS_LINK", dictionary[PSSecurityGlobalPermission.ManageResourceNotifications] && !base.PjContext.IsDelegate && flag, false),
			new SectionLink("idPersonal_MyJobs", "MyJobs.aspx", "HOME_PERSONALSETTINGS_MY_JOBS_LINK", isDisplayed: true, false, isWebPartPage: true),
			new SectionLink("idSetupDelegates", "userdelegation/ManageDelegations.aspx?mgm=true", "HOME_PERSONALSETTINGS_SET_UP_DELEGATES_LINK", (dictionary[PSSecurityGlobalPermission.ManageMyDelegations] || dictionary[PSSecurityGlobalPermission.ManageMyResourceDelegations]) && !base.PjContext.IsDelegate && flag2, false),
			new SectionLink("idBecomeDelegate", "userdelegation/ManageDelegations.aspx?mgm=false", "HOME_PERSONALSETTINGS_BECOME_DELEGATE_LINK", (dictionary[PSSecurityGlobalPermission.CanBeDelegate] || base.PjContext.IsDelegate) && flag2, false)
		}));
		if (base.PjContext.PSI.PWAWebService.IsReportingRollupFeatureEnabled())
		{
			_sectionDefinitions.Add(new SectionDefinition(settingsLinks, "idLinkSection_EnterpriseData", "ADMIN_MAIN_ENTERPRISE_DATA_SECTION_TITLE", new SectionLink[4]
			{
				new SectionLink("idNavED_CustomFieldDefinition", "Admin/CustomizeFields.aspx", "ADMIN_MAIN_LINK_ENT_CUSTOM_FIELDS_TEXT", dictionary[PSSecurityGlobalPermission.ManageEnterpriseCustomFields], false),
				new SectionLink("idNavED_EnterpriseCalendars", "Admin/CalendarsMain.aspx", "ADMIN_MAIN_LINK_ENT_CALENDARS_TEXT", dictionary[PSSecurityGlobalPermission.ManageEnterpriseCalendars], false),
				new SectionLink("idNavED_ResourceCenter", "Resources.aspx", "ROOTFILES_RESOURCES_PAGE_TITLE", dictionary[PSSecurityGlobalPermission.ViewResourceCenter], false, isWebPartPage: true),
				new SectionLink("idNavED_ReportingTPSettings", "Admin/ReportingTPSettings.aspx", "ADMIN_REPORTING_TPSETTINGS_PAGE_TITLE", isDisplayed: true, false)
			}));
		}
		else
		{
			_sectionDefinitions.Add(new SectionDefinition(settingsLinks, "idLinkSection_EnterpriseData", "ADMIN_MAIN_ENTERPRISE_DATA_SECTION_TITLE", new SectionLink[3]
			{
				new SectionLink("idNavED_CustomFieldDefinition", "Admin/CustomizeFields.aspx", "ADMIN_MAIN_LINK_ENT_CUSTOM_FIELDS_TEXT", dictionary[PSSecurityGlobalPermission.ManageEnterpriseCustomFields], false),
				new SectionLink("idNavED_EnterpriseCalendars", "Admin/CalendarsMain.aspx", "ADMIN_MAIN_LINK_ENT_CALENDARS_TEXT", dictionary[PSSecurityGlobalPermission.ManageEnterpriseCalendars], false),
				new SectionLink("idNavED_ResourceCenter", "Resources.aspx", "ROOTFILES_RESOURCES_PAGE_TITLE", dictionary[PSSecurityGlobalPermission.ViewResourceCenter], false, isWebPartPage: true)
			}));
		}
		_sectionDefinitions.Add(new SectionDefinition(settingsLinks, "idLinkSection_DatabaseAdministration", "ADMIN_MAIN_DATABASE_ADMINISTRATION_SECTION_TITLE", new SectionLink[7]
		{
			new SectionLink("idQueue_ManageQueue", "Admin/queue.aspx" + text, "ADMIN_MAIN_LINK_MANAGE_QUEUE_TEXT", dictionary[PSSecurityGlobalPermission.ManageQueue], null),
			new SectionLink("idDBAdmin_CleanUp", "Admin/DBCleanUp.aspx" + text, "ADMIN_MAIN_LINK_CLEAN_UP_DB_TEXT", dictionary[PSSecurityGlobalPermission.CleanupProjectServerDatabase], false),
			new SectionLink("idDBAdmin_ForceCheckin", "Admin/ForceCheckin.aspx", "ADMIN_MAIN_LINK_FORCE_CHECKIN_TEXT", dictionary[PSSecurityGlobalPermission.LogOn], false),
			new SectionLink("idDBAdmin_ScheduleBackup", "Admin/BackupSched.aspx" + text, "ADMIN_MAIN_LINK_SCHEULE_BACKUP_TEXT", isDisplayed: true, true),
			new SectionLink("idDBAdmin_Backup", "Admin/Backup.aspx" + text, "ADMIN_MAIN_LINK_ADMIN_BACKUP_TEXT", isDisplayed: true, true),
			new SectionLink("idDBAdmin_Restore", "Admin/Restore.aspx" + text, "ADMIN_MAIN_LINK_ADMIN_RESTORE_TEXT", isDisplayed: true, true),
			new SectionLink("idCube_ManageASDatabaseGeneration", "CubeAdmin/CubeAnalysisAdmin.aspx" + text, "ADMIN_MAIN_LINK_MANAGE_CUBE_ANALYSIS_GENERATION_TEXT", dictionary[PSSecurityGlobalPermission.ManageCubeBuildingService], true)
		}));
		_sectionDefinitions.Add(new SectionDefinition(settingsLinks, "idLinkSection_UICustomization", "ADMIN_MAIN_UI_CUSTOMIZATION_SECTION_TITLE", new SectionLink[4]
		{
			new SectionLink("idUICustomize_Views", "Admin/ViewsMain.aspx", "ADMIN_MAIN_LINK_MANAGE_VIEWS_TEXT", dictionary[PSSecurityGlobalPermission.ManageViews], false),
			new SectionLink("idUICustomize_Grouping", "Admin/GroupSettings.aspx", "ADMIN_MAIN_LINK_GROUPING_FORMATS_TEXT", dictionary[PSSecurityGlobalPermission.ManageGanttChartAndGroupingFormats], false),
			new SectionLink("idUICustomize_GanttChart", "Admin/GanttSettings.aspx", "ADMIN_MAIN_LINK_GANTT_CHART_FORMATS_TEXT", dictionary[PSSecurityGlobalPermission.ManageGanttChartAndGroupingFormats], false),
			new SectionLink("idUICustomize_ManageNavigation", "Admin/SiteMap.aspx", "ADMIN_MAIN_LINK_MANAGE_NAVIGATION_TEXT", dictionary[PSSecurityGlobalPermission.ManageServerConfiguration], false)
		}));
		_sectionDefinitions.Add(new SectionDefinition(settingsLinks, "idLinkSection_TimeTracking", "ADMIN_MAIN_TIME_TRACKING_SECTION_TITLE", new SectionLink[9]
		{
			new SectionLink("idTimeTrack_FinancialPeriods", "Admin/FiscalPeriod.aspx", "ADMIN_MAIN_LINK_FINANCIAL_PERIODS_TEXT", dictionary[PSSecurityGlobalPermission.ManageTimesheetAndFinancialPeriods], false),
			new SectionLink("idTimeTrack_TimesheetPeriods", "Admin/TimePeriod.aspx", "ADMIN_MAIN_LINK_TIMESHEET_PERIODS_TEXT", dictionary[PSSecurityGlobalPermission.ManageTimesheetAndFinancialPeriods], false),
			new SectionLink("idTimeTrack_AdjustTimesheets", "Timesheet/TimesheetHistory.aspx", "ADMIN_MAIN_LINK_TIMESHEET_ADJUSTMENT_TEXT", isDisplayed, false),
			new SectionLink("idTimeTrack_TimesheetClassifications", "Admin/LineClass.aspx", "ADMIN_MAIN_LINK_TIMESHEET_CLASSIFICATIONS_TEXT", dictionary[PSSecurityGlobalPermission.ManageTimeTracking], false),
			new SectionLink("idTimeTrack_TimesheetSettings", "Admin/TSSettings.aspx", "ADMIN_MAIN_LINK_TIMESHEET_SETTINGS_AND_DEFAULTS_TEXT", dictionary[PSSecurityGlobalPermission.ManageTimeTracking], false),
			new SectionLink("idTimeTrack_AdministrativeTime", "Admin/AdmTime.aspx", "ADMIN_MAIN_LINK_ADMIN_TIME_TEXT", dictionary[PSSecurityGlobalPermission.ManageTimeTracking], false),
			new SectionLink("idTimeTrack_TaskSettingsAndDisplay", "Admin/Statusing.aspx", "ADMIN_MAIN_LINK_TASK_SETTINGS_AND_DISPLAY_TEXT", dictionary[PSSecurityGlobalPermission.ManageTimeTracking], false),
			new SectionLink("idTimeTrack_TimesheetSummary", "Timesheet/MyTSSummary.aspx", "TIMESHEET_SUMMARY_TITLE_LBL", dictionary[PSSecurityGlobalPermission.ViewTimesheetCenter], false),
			new SectionLink("idTimeTrack_TimesheetManagers", "Admin/TimesheetManagers.aspx", "ADMIN_MAIN_LINK_TIMESHEET_MANAGERS_TEXT", dictionary[PSSecurityGlobalPermission.ManageTimeTracking], false)
		}));
		_sectionDefinitions.Add(new SectionDefinition(settingsLinks, "idLinkSection_EnterpriseOperationalPolicies", "ADMIN_MAIN_ENTERPRISE_POLICIES_SECTION_TITLE", new SectionLink[6]
		{
			new SectionLink("idEntOp_ServerConfiguration", "Admin/ServerConfig.aspx" + text, "ADMIN_MAIN_LINK_SERVER_CONFIG_TEXT", dictionary[PSSecurityGlobalPermission.ManageServerConfiguration], null),
			new SectionLink("idEntOp_Events", "Admin/Events.aspx" + text, "ADMIN_MAIN_LINK_EVENT_HANGLER_CONFIG_TEXT", dictionary[PSSecurityGlobalPermission.ManageServerEvents], true),
			new SectionLink("idEntOp_ActiveDirectoryERPSync", "Admin/ADSyncERP.aspx" + text, "ADMIN_MAIN_LINK_AD_SYNC_TEXT", dictionary[PSSecurityGlobalPermission.ManageActiveDirectorySettings], false),
			new SectionLink("idEntOp_ManageProjectWorkspaces", "Admin/ManageWSS.aspx", "ADMIN_MAIN_LINK_MANAGE_PROJ_WORKSPACES_TEXT", dictionary[PSSecurityGlobalPermission.ManageWindowsSharePointServices], false),
			new SectionLink("idEntOp_WorkspaceProvisioningSettings", "Admin/WorkspaceProvisioningSettings.aspx" + text, "ADMIN_MAIN_LINK_MANAGE_WORKSPACE_PROVISIONING_TEXT", dictionary[PSSecurityGlobalPermission.ManageWindowsSharePointServices], true),
			new SectionLink("idEntOp_UpdateSites", "Admin/UpdateSites.aspx" + text, "ADMIN_UPDATESITES_PAGE_TITLE", dictionary[PSSecurityGlobalPermission.ManageWindowsSharePointServices], true)
		}));
		_sectionDefinitions.Add(new SectionDefinition(settingsLinks, "idLinkSection_Workflow", "ADMIN_MAIN_MANAGE_WORKFLOW_SECTION_TITLE", new SectionLink[6]
		{
			new SectionLink("idWF_ManageEnterpriseProjectTypes", "Admin/EnterpriseProjectTypes.aspx", "ADMIN_MAIN_LINK_ENTERPRISE_PROJECT_TYPES_TEXT", dictionary[PSSecurityGlobalPermission.ManageWorkflow], false),
			new SectionLink("idWF_ManagePhases", "Admin/WorkflowPhases.aspx", "ADMIN_MAIN_LINK_WORKFLOW_PHASES_TEXT", dictionary[PSSecurityGlobalPermission.ManageWorkflow], false),
			new SectionLink("idWF_ManageStages", "Admin/WorkflowStages.aspx", "ADMIN_MAIN_LINK_MANAGE_WORKFLOW_STAGES_TEXT", dictionary[PSSecurityGlobalPermission.ManageWorkflow], false),
			new SectionLink("idWF_ChangeSkipWorkflow", "Admin/ChangeSkipWorkflow.aspx", "ADMIN_MAIN_LINK_MANAGE_WORKFLOW_CHANGE_WORKFLOW_TEXT", dictionary[PSSecurityGlobalPermission.ManageWorkflow], false),
			new SectionLink("idWF_EntitiesDetail", "Project Detail Pages/Forms/AllItems.aspx", "ADMIN_ADMIN_ENTITIES_DETAIL_PAGES_CONFIG_TITLE", dictionary[PSSecurityGlobalPermission.ManageWorkflow], false, isWebPartPage: true),
			new SectionLink("idWF_ManageWFSettings", "Admin/WorkflowSettings.aspx" + text, "ADMIN_MAIN_LINK_MANAGE_WORKFLOW_SETTINGS_TEXT", dictionary[PSSecurityGlobalPermission.ManageWorkflow], true)
		}));
		_sectionDefinitions.Add(new SectionDefinition(settingsLinks, "idLinkSection_Security", "ADMIN_MAIN_SECURITY_SECTION_TITLE", new SectionLink[6]
		{
			new SectionLink("idNavSecurity_ManageUsers", "Admin/ManageUsers.aspx", "ADMIN_MAIN_LINK_MANAGE_USERS_TEXT", dictionary[PSSecurityGlobalPermission.ManageUsersAndGroups] && flag2, false),
			new SectionLink("idNavSecurity_ManageGroups", "Admin/ManageGroups.aspx", "ADMIN_MAIN_LINK_MANAGE_GROUPS_TEXT", dictionary[PSSecurityGlobalPermission.ManageUsersAndGroups] && flag2, false),
			new SectionLink("idNavSecurity_ManageCategories", "Admin/ManageCategories.aspx", "ADMIN_MAIN_LINK_MANAGE_CATEGORIES_TEXT", dictionary[PSSecurityGlobalPermission.ManageSecurity] && flag2, false),
			new SectionLink("idNavSecurity_SecurityTemplates", "Admin/ManageTemplates.aspx", "ADMIN_MAIN_LINK_SECURITY_TEMPLATES_TEXT", dictionary[PSSecurityGlobalPermission.ManageSecurity] && flag2, false),
			new SectionLink("idNavSecurity_SharePointUserSync", "Admin/UserSyncSettings.aspx", "ADMIN_MAIN_LINK_USER_SYNC_SETTINGS_TEXT", dictionary[PSSecurityGlobalPermission.ManageWindowsSharePointServices] && flag2, false),
			new SectionLink("idNavSecurity_ManageDelegations", "userdelegation/ManageDelegations.aspx?mgm=true", "SETUP_DELEGATE_PAGE_TITLE", (dictionary[PSSecurityGlobalPermission.ManageMyDelegations] || dictionary[PSSecurityGlobalPermission.ManageMyResourceDelegations]) && flag2, false)
		}));
	}
}
