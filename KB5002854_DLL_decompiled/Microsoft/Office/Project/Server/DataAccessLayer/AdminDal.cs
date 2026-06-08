using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.DataAccessLayer.Generated;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class AdminDal : AdminDalBase
{
	private const string ProjectServerSystemAccount = "ProjectServerSystemAccount";

	private static readonly TableInfo _lineClassTableInfo = new TableInfo("LineClasses", "MSP_TIMESHEET_CLASSES", new string[10] { "TS_LINE_CLASS_UID", "TS_LINE_CLASS_IS_EDITABLE", "TS_LINE_CLASS_NAME", "TS_LINE_CLASS_DESC", "TS_LINE_CLASS_IS_DISABLED", "TS_LINE_CLASS_TYPE", "TS_LINE_CLASS_NEED_APPROVAL", "TS_LINE_CLASS_ORGANIZATION", "TS_LINE_CLASS_ALWAYS_DISPLAY", "TS_LINE_CLASS_MULTILINE" }, new string[1] { "TS_LINE_CLASS_UID" }, hasShadowTable: false, hasTimestamps: true);

	private static readonly TableInfo _lineClassDepartmentTableInfo = new TableInfo("Departments", "MSP_TIMESHEET_CLASSES_DEPARTMENTS", new string[2] { "TS_LINE_CLASS_UID", "TS_LINE_CLASS_DEPARTMENT_UID" }, new string[2] { "TS_LINE_CLASS_UID", "TS_LINE_CLASS_DEPARTMENT_UID" }, hasShadowTable: false, hasTimestamps: false);

	private static readonly TableInfo _timePeriodTableInfo = new TableInfo("MSP_WEB_TIME_PERIODS", new string[5] { "WPRD_UID", "WPRD_NAME", "WPRD_STATE_ENUM", "WPRD_START_DATE", "WPRD_FINISH_DATE" }, new string[1] { "WPRD_UID" }, hasShadowTable: false, hasTimestamps: true);

	private static readonly TableInfo _fiscalPeriodTableInfo = new TableInfo("MSP_WEB_FISCAL_PERIODS", new string[7] { "WFISCAL_PERIOD_UID", "WFISCAL_PERIOD_NAME", "WFISCAL_YEAR", "WFISCAL_QUARTER", "WFISCAL_MONTH", "WFISCAL_PERIOD_START_DATE", "WFISCAL_PERIOD_FINISH_DATE" }, new string[1] { "WFISCAL_PERIOD_UID" }, hasShadowTable: false, hasTimestamps: true);

	internal static readonly TableInfo _SecurityGroupsTableInfo = new TableInfo("MSP_WEB_SECURITY_GROUPS", new ColumnInfo[6]
	{
		new ColumnInfo("WSEC_GRP_NAME", ValidationType.AdminSecurityNameValid),
		new ColumnInfo("WSEC_GRP_DESC", ValidationType.SkipTextColumn),
		new ColumnInfo("WSEC_GRP_AD_GROUP", ValidationType.SkipTextColumn),
		new ColumnInfo("WSEC_GRP_AD_GUID", ValidationType.SkipGuidValid),
		new ColumnInfo("WSEC_GRP_AD_LASTSYNC", ValidationType.SkipInternal),
		new ColumnInfo("WSEC_GRP_AD_LOG", ValidationType.SkipInternal)
	}, new string[1] { "WSEC_GRP_UID" }, PSSecurityGlobalPermission.ManageUsersAndGroups, PSSecurityGlobalPermission.ManageUsersAndGroups, PSSecurityGlobalPermission.ManageUsersAndGroups, hasShadowTable: false, hasTimestamps: true);

	internal static readonly TableInfo _SecurityCategoryPermissionsTableInfo = new TableInfo("MSP_WEB_SECURITY_SP_CAT_PERMISSIONS", new ColumnInfo[3]
	{
		new ColumnInfo("WSEC_ALLOW", ValidationType.GeneralBoolValid),
		new ColumnInfo("WSEC_DENY", ValidationType.GeneralBoolValid),
		new ColumnInfo("WSEC_ACCESS", ValidationType.GeneralBoolValid)
	}, new string[2] { "WSEC_REL_UID", "WSEC_FEA_ACT_UID" }, PSSecurityGlobalPermission.ManageSecurity, PSSecurityGlobalPermission.ManageSecurity, PSSecurityGlobalPermission.ManageSecurity, hasShadowTable: false, hasTimestamps: true);

	internal static readonly TableInfo _SecurityProjectCategoryPermissionsTableInfo = new TableInfo("MSP_WEB_SECURITY_SP_CAT_PERMISSIONS", new ColumnInfo[3]
	{
		new ColumnInfo("WSEC_ALLOW", ValidationType.GeneralBoolValid),
		new ColumnInfo("WSEC_DENY", ValidationType.GeneralBoolValid),
		new ColumnInfo("WSEC_ACCESS", ValidationType.GeneralBoolValid)
	}, new string[2] { "WSEC_REL_UID", "WSEC_FEA_ACT_UID" }, hasShadowTable: false, hasTimestamps: true);

	private static TableInfo _GroupMembersTableInfo = new TableInfo("GroupMembers", new string[1] { "RES_UID" }, new string[1] { "RES_UID" }, hasShadowTable: false, hasTimestamps: true);

	private static TableInfo _SecurityPrincipleCategoryRelationsTableInfo = new TableInfo("SecurityPrincipleCategoryRelations", "MSP_WEB_SECURITY_SP_CAT_RELATIONS", new string[2] { "WSEC_REL_UID", "WSEC_CAT_UID" }, new string[1] { "WSEC_REL_UID" }, hasShadowTable: false, hasTimestamps: true);

	private static TableInfo _SecurityCategoryObjectsTableInfo = new TableInfo("MSP_WEB_SECURITY_CATEGORY_OBJECTS", new string[0], new string[3] { "WSEC_CAT_UID", "WSEC_OBJ_TYPE_UID", "WSEC_OBJ_UID" }, hasShadowTable: false, hasTimestamps: true);

	private static TableInfo _SecurityCategoryRulesTableInfo = new TableInfo("MSP_WEB_SECURITY_CATEGORY_RULES", new string[0], new string[3] { "WSEC_CAT_UID", "WSEC_OBJ_TYPE_UID", "WSEC_OBJ_RULE_TYPE" }, hasShadowTable: false, hasTimestamps: true);

	internal static readonly TableInfo _SecurityCategoriesTableInfo = new TableInfo("MSP_WEB_SECURITY_CATEGORIES", new ColumnInfo[2]
	{
		new ColumnInfo("WSEC_CAT_NAME", ValidationType.AdminSecurityNameValid),
		new ColumnInfo("WSEC_CAT_DESC", ValidationType.SkipTextColumn)
	}, new string[1] { "WSEC_CAT_UID" }, PSSecurityGlobalPermission.ManageSecurity, PSSecurityGlobalPermission.ManageSecurity, PSSecurityGlobalPermission.ManageSecurity, hasShadowTable: false, hasTimestamps: true);

	internal static readonly TableInfo _MSP_VERSIONSTableInfo = new TableInfo("MSP_VERSIONS", new ColumnInfo[4]
	{
		new ColumnInfo("VERS_VERSION", ValidationType.AdminVersionNameValid),
		new ColumnInfo("VERS_DEFAULT", ValidationType.GeneralIgnoreColumn),
		new ColumnInfo("VERS_TYPE", ValidationType.SkipInternal),
		new ColumnInfo("VERS_WGANTT_STYLE_ID", ValidationType.AdminGanttBarValueRangeValid)
	}, new string[1] { "VERS_UID" }, PSSecurityGlobalPermission.ManageCheckIns, PSSecurityGlobalPermission.ManageCheckIns, PSSecurityGlobalPermission.ManageCheckIns, hasShadowTable: false, hasTimestamps: true);

	internal static readonly TableInfo _GroupedFieldAccessTableInfo = new TableInfo("GroupedFieldAccess", "MSP_WEB_SECURITY_FAC_GROUPED_FIELDS", new ColumnInfo[1]
	{
		new ColumnInfo("WFAC_FIELD_ACCESS", ValidationType.AdminFieldAccessValid)
	}, new string[2] { "WSEC_CAT_UID", "WFIELD_GROUP" }, hasShadowTable: false, hasTimestamps: true);

	internal static readonly TableInfo _LocalCustomFieldAccessTableInfo = new TableInfo("LocalCustomFieldAccess", "MSP_WEB_SECURITY_FAC_LOCAL_CUSTOM_FIELDS", new ColumnInfo[1]
	{
		new ColumnInfo("WFAC_FIELD_ACCESS", ValidationType.AdminFieldAccessValid)
	}, new string[2] { "WSEC_CAT_UID", "WFIELD_UID" }, hasShadowTable: false, hasTimestamps: true);

	internal static readonly TableInfo _EnterpriseCustomFieldAccessTableInfo = new TableInfo("EnterpriseCustomFieldAccess", "MSP_WEB_SECURITY_FAC_ENTERPRISE_CUSTOM_FIELDS", new ColumnInfo[1]
	{
		new ColumnInfo("WFAC_FIELD_ACCESS", ValidationType.AdminFieldAccessValid)
	}, new string[2] { "WSEC_CAT_UID", "MD_PROP_UID" }, hasShadowTable: false, hasTimestamps: true);

	internal static readonly TableInfo _GanttSettingTableInfo = new TableInfo("MSP_WEB_GANTT_SETTINGS", new string[10] { "WGANTT_SCHEME_UID", "WGANTT_STYLE_ID", "WGANTT_SHOW", "WGANTT_BAR_TYPE", "WGANTT_BAR_PATTERN", "WGANTT_BAR_COLOR", "WGANTT_START_SHAPE", "WGANTT_START_COLOR", "WGANTT_END_SHAPE", "WGANTT_END_COLOR" }, new string[2] { "WGANTT_SCHEME_UID", "WGANTT_STYLE_ID" }, hasShadowTable: false, hasTimestamps: true);

	internal static readonly TableInfo _GroupSettingTableInfo = new TableInfo("MSP_WEB_GROUP_SETTINGS", new string[8] { "WGROUP_SCHEME_UID", "WGROUP_STYLE_ID", "WGROUP_ROW_COLOR", "WGROUP_ROW_PATTERN", "WGROUP_TEXT_COLOR", "WGROUP_FONT_STYLE", "WGROUP_SCHEME_NAME", "WGROUP_STYLE_NAME" }, new string[2] { "WGROUP_SCHEME_UID", "WGROUP_STYLE_ID" }, hasShadowTable: false, hasTimestamps: true);

	internal static readonly TableInfo _SecurityTemplatesTableInfo = new TableInfo("SecurityTemplates", "MSP_WEB_SECURITY_TEMPLATES", new ColumnInfo[2]
	{
		new ColumnInfo("WSEC_TMPL_NAME", ValidationType.AdminSecurityNameValid),
		new ColumnInfo("WSEC_TMPL_DESC", ValidationType.SkipTextColumn)
	}, new string[1] { "WSEC_TMPL_UID" }, hasShadowTable: false, hasTimestamps: true);

	internal static readonly TableInfo _TemplateCategoryPermissionsTableInfo = new TableInfo("CategoryPermissions", "MSP_WEB_SECURITY_TEMPLATE_PERMISSIONS", new string[4] { "WSEC_TMPL_UID", "WSEC_FEA_ACT_UID", "WSEC_ALLOW", "WSEC_DENY" }, new string[2] { "WSEC_FEA_ACT_UID", "WSEC_TMPL_UID" }, hasShadowTable: false, hasTimestamps: true);

	internal static readonly TableInfo _TemplateGlobalPermissionsTableInfo = new TableInfo("GlobalPermissions", "MSP_WEB_SECURITY_TEMPLATE_PERMISSIONS", new string[4] { "WSEC_TMPL_UID", "WSEC_FEA_ACT_UID", "WSEC_ALLOW", "WSEC_DENY" }, new string[2] { "WSEC_FEA_ACT_UID", "WSEC_TMPL_UID" }, hasShadowTable: false, hasTimestamps: true);

	private readonly Guid _adSyncSettingsFakeKeyGuid = new Guid("2FBE8654-1E74-48EF-B249-DC4929AF15CC");

	private static readonly TableInfo _adSyncSettingsTableInfo = new TableInfo("MSP_WEB_ADMIN_AD", new string[12]
	{
		"WADMIN_AD_UID", "WADMIN_AD_GRP_ENABLE_UPDATE", "WADMIN_AD_GRP_REACTIVATE_INACTIVE", "WADMIN_AD_GRP_LOG_STATUS", "WADMIN_AD_GRP_LAST_UPDATE_TIME", "WADMIN_AD_GRP_TIMER_JOB_UID", "WADMIN_AD_ERESPOOL_ENABLE_UPDATE", "WADMIN_AD_ERESPOOL_GRP_GUIDS", "WADMIN_AD_ERESPOOL_REACTIVATE_INACTIVE", "WADMIN_AD_ERESPOOL_LOG_STATUS",
		"WADMIN_AD_ERESPOOL_LAST_UPDATE_TIME", "WADMIN_AD_ERESPOOL_TIMER_JOB_UID"
	}, new string[1] { "WADMIN_AD_UID" }, hasShadowTable: false, hasTimestamps: true);

	private static readonly TableInfo _adSyncGrpSettingsTableInfo = new TableInfo("MSP_WEB_ADMIN_AD", new string[4] { "WADMIN_AD_UID", "WADMIN_AD_GRP_ENABLE_UPDATE", "WADMIN_AD_GRP_REACTIVATE_INACTIVE", "WADMIN_AD_GRP_TIMER_JOB_UID" }, new string[1] { "WADMIN_AD_UID" }, hasShadowTable: false, hasTimestamps: true);

	private static readonly TableInfo _adSyncERPSettingsTableInfo = new TableInfo("MSP_WEB_ADMIN_AD", new string[5] { "WADMIN_AD_UID", "WADMIN_AD_ERESPOOL_ENABLE_UPDATE", "WADMIN_AD_ERESPOOL_GRP_GUIDS", "WADMIN_AD_ERESPOOL_REACTIVATE_INACTIVE", "WADMIN_AD_ERESPOOL_TIMER_JOB_UID" }, new string[1] { "WADMIN_AD_UID" }, hasShadowTable: false, hasTimestamps: true);

	private static readonly TableInfo _adSyncGrpStatusTableInfo = new TableInfo("MSP_WEB_ADMIN_AD", new string[3] { "WADMIN_AD_UID", "WADMIN_AD_GRP_LOG_STATUS", "WADMIN_AD_GRP_LAST_UPDATE_TIME" }, new string[1] { "WADMIN_AD_UID" }, hasShadowTable: false, hasTimestamps: true);

	private static readonly TableInfo _adSyncErpStatusTableInfo = new TableInfo("MSP_WEB_ADMIN_AD", new string[3] { "WADMIN_AD_UID", "WADMIN_AD_ERESPOOL_LOG_STATUS", "WADMIN_AD_ERESPOOL_LAST_UPDATE_TIME" }, new string[1] { "WADMIN_AD_UID" }, hasShadowTable: false, hasTimestamps: true);

	private static readonly IDictionary<string, bool> _webAdminAuditSettings = new Dictionary<string, bool>
	{
		{ "WADMIN_AUTHENTICATION_TYPE", false },
		{ "WADMIN_NEW_ACCOUNT_PRIVILEGE", false },
		{ "WADMIN_IS_DELEGATION_ALLOWED", false },
		{ "WADMIN_AUTH_REQUIRED_FOR_PUBLISH", false },
		{ "WADMIN_WEEK_STARTS_ON", false },
		{ "WADMIN_MIN_PASSWORD_LENGTH", false },
		{ "WADMIN_DEFAULT_LANGUAGE", false },
		{ "WADMIN_DEFAULT_TRACKING_METHOD", false },
		{ "WADMIN_CAN_PUBLISH_CONSOLIDATED_PROJECTS", false },
		{ "WADMIN_IS_TRACKING_METHOD_LOCKED", false },
		{ "WADMIN_TRANS_HISTORY_DAYS", false },
		{ "WADMIN_TIMESHEET_SPAN", false },
		{ "WADMIN_WEEKLY_TIMESHEET_NUM_WEEKS", false },
		{ "WADMIN_MONTHLY_REPORTS_PER_MONTH", false },
		{ "WADMIN_MONTHLY_1PRD_1ST_START", false },
		{ "WADMIN_MONTHLY_2PRDS_1ST_START", false },
		{ "WADMIN_MONTHLY_2PRDS_1ST_END", false },
		{ "WADMIN_MONTHLY_3PRDS_1ST_START", false },
		{ "WADMIN_MONTHLY_3PRDS_1ST_END", false },
		{ "WADMIN_MONTHLY_3PRDS_2ND_END", false },
		{ "WADMIN_MAX_HOUR_PER_DAY", false },
		{ "WADMIN_LOOKAHEAD", false },
		{ "WADMIN_TIMEPERIOD_GRANULARITY", false },
		{ "WADMIN_LICENSES", false },
		{ "WADMIN_AUTO_CREATE_SUBWEBS", true },
		{ "WADMIN_AUTO_ADD_USER_TO_SUBWEB", false },
		{ "WADMIN_CURRENT_STS_SERVER_UID", false },
		{ "WADMIN_DEFAULT_SITE_COLLECTION", false },
		{ "WADMIN_ENABLE_ENTERPRISE", false },
		{ "WADMIN_DISPLAY_MASTER_IN_ENTERPRISE", false },
		{ "WADMIN_ALLOW_LOCAL_BASE_CALS_IN_ENTERPRISE", false },
		{ "WADMIN_OFF_PEAK_SYNC_THRESHOLD", false },
		{ "WADMIN_DISABLED_SYNC_THRESHOLD", false },
		{ "WADMIN_PSMODE_OFF_PEAK_SYNC_JOB_UID", false },
		{ "WADMIN_SERVER_CURRENCY", true },
		{ "WADMIN_ENFORCE_CURRENCY", false },
		{ "WADMIN_LAST_STS_ADMIN_SYNCH_TIME", false },
		{ "WADMIN_INTRANET_SERVER_URL", false },
		{ "WADMIN_EXTRANET_SERVER_URL", false },
		{ "WADMIN_ONLY_PRO_PUBLISH", false },
		{ "WADMIN_PROTECT_ACTUALS", true },
		{ "WADMIN_STS_TEMPLATE_LCID", false },
		{ "WADMIN_STS_TEMPLATE_ID", false },
		{ "WADMIN_STS_PRIMARY_OWNER_EMAIL", false },
		{ "WADMIN_STAT_IMPORT_LINE_CLASSES", false },
		{ "WADMIN_DATABASE_CACHE_ENABLED", false },
		{ "WADMIN_WSS_PWA_ADMIN_ROLE_ID", false },
		{ "WADMIN_WSS_PWA_PROJECT_MANAGER_ROLE_ID", false },
		{ "WADMIN_WSS_PWA_TEAM_MEMBER_ROLE_ID", false },
		{ "WADMIN_WSS_PWA_READER_ROLE_ID", false },
		{ "WADMIN_BUILD_TEAM_BY_RBS", false },
		{ "WADMIN_IS_HOSTED_ORG", false },
		{ "WADMIN_USE_BASELINE_SUMMARY_DATA", false },
		{ "WADMIN_PROJECT_BUILD", false },
		{ "WADMIN_TS_MODE_ENUM", false },
		{ "WADMIN_TS_IS_UNVERS_TASK_ALLOWED", false },
		{ "WADMIN_TS_IS_AUDIT_ENABLED", false },
		{ "WADMIN_TS_IS_FUTURE_REP_ALLOWED", false },
		{ "WADMIN_TS_FIXED_APPROVAL_ROUTING", false },
		{ "WADMIN_TS_MIN_HR_PER_TS", false },
		{ "WADMIN_TS_MAX_HR_PER_TS", false },
		{ "WADMIN_TS_MAX_HR_PER_DAY", false },
		{ "WADMIN_TS_HOURS_PER_DAY", false },
		{ "WADMIN_TS_HOURS_PER_WEEK", false },
		{ "WADMIN_TS_DEF_DISPLAY_ENUM", false },
		{ "WADMIN_TS_OUTLOOK_DISPLAY_ENUM", false },
		{ "WADMIN_TS_CREATE_MODE_ENUM", false },
		{ "WADMIN_TS_REPORT_UNIT_ENUM", false },
		{ "WADMIN_WEEK_START_ON_ENUM", false },
		{ "WADMIN_STAT_MAX_HR_PER_DAY", false },
		{ "WADMIN_STAT_MAX_HR_PER_TASK", false },
		{ "WADMIN_STAT_ALLOW_FREEFORM_PERIODS", false },
		{ "WADMIN_STAT_LOOK_AHEAD", false },
		{ "WADMIN_STAT_REP_SCHED_ENUM", false },
		{ "WADMIN_STAT_SPAN_MODE_ENUM", false },
		{ "WADMIN_STAT_TIMESHEET_TIED", false },
		{ "WADMIN_TS_DEF_ENTRY_MODE_ENUM", false },
		{ "WADMIN_STAT_PERIOD_TYPE", false },
		{ "WADMIN_STAT_ENABLE_DOWNLOAD", false },
		{ "WADMIN_STAT_NUM_WK_SPANNED", false },
		{ "WADMIN_STAT_NUM_UPDATES_PER_MONTH", false },
		{ "WADMIN_STAT_1PRD_1ST_START", false },
		{ "WADMIN_STAT_2PRD_1ST_START", false },
		{ "WADMIN_STAT_2PRD_1ST_END", false },
		{ "WADMIN_STAT_3PRD_1ST_START", false },
		{ "WADMIN_STAT_3PRD_1ST_END", false },
		{ "WADMIN_STAT_3PRD_2ND_END", false },
		{ "WADMIN_LIST_SEPARATOR", true },
		{ "WADMIN_ACTIVE_CACHE_DIR", false },
		{ "WADMIN_ACTIVE_CACHE_MAX_SIZE_MB", false },
		{ "WADMIN_RES_SCHEDULED_TIME", false },
		{ "WADMIN_RESPLAN_FTE", false },
		{ "WADMIN_RESOURCE_CAPACITY_MONTHS_BEHIND", false },
		{ "WADMIN_RESOURCE_CAPACITY_MONTHS_AHEAD", false },
		{ "WADMIN_EXCHANGE_OOF_INTEGRATION_ENABLED", false },
		{ "WADMIN_RESOURCE_CAPACITY_JOB_UID", false },
		{ "WADMIN_USE_PROJECT_STATE", false },
		{ "WADMIN_SHOW_WSS_NAV_LINKS", false },
		{ "WADMIN_ALWAYS_EXPAND_NAV_LINKS", false },
		{ "WADMIN_PROJECT_READ_LOCK_TIMEOUT_MILLIS", false },
		{ "WADMIN_PROJECT_WRITE_LOCK_TIMEOUT_MILLIS", false },
		{ "WADMIN_MAX_SQL_BATCH_SIZE", false },
		{ "CREATED_DATE", false },
		{ "MOD_DATE", false },
		{ "CREATED_REV_COUNTER", false },
		{ "MOD_REV_COUNTER", false },
		{ "WADMIN_TS_PROJECT_MANAGER_COORDINATION", false },
		{ "WADMIN_TS_PROJECT_MANAGER_APPROVAL", false },
		{ "WADMIN_TS_MAXIMUM_LINE_ITEMS", false },
		{ "WADMIN_CORE_SQL_TIMEOUT", false },
		{ "WADMIN_MAX_SSP_BATCH_SIZE", false },
		{ "WADMIN_MIN_WINPROJ_BUILD_NUMBERS", false },
		{ "WADMIN_WORKFLOW_PROXY_ACCT", false },
		{ "WADMIN_WORKFLOW_PROXY_UID", false },
		{ "WADMIN_WORKFLOW_PROXY_WINDOWS", false },
		{ "WADMIN_WORKFLOW_PROXY_MOD_BY", false },
		{ "WADMIN_WORKFLOW_PROXY_MOD_DATE", false },
		{ "WADMIN_USER_SYNC_SETTING", true },
		{ "WADMIN_TS_TIED_MODE", true },
		{ "WADMIN_EXCHANGE_INTEGRATION_ENABLED", false },
		{ "WADMIN_EXCHANGE_URL_REFRESH_JOB_UID", false },
		{ "WADMIN_EXCHANGE_SUBSCRIPTION_REFRESH_JOB_UID", false },
		{ "WADMIN_STAT_LOOK_AHEAD_PERIODS", false },
		{ "WADMIN_AD_SYNC_REPLACE_CHAR", false },
		{ "WADMIN_SQL_BATCHING_ENABLED", false },
		{ "WADMIN_SQL_BATCHING_BUFFER_SIZE", false },
		{ "WADMIN_WSS_RESTRICT_WORKSPACE_CREATION", false },
		{ "WADMIN_EXCHANGE_CALENDAR_OOF_SYNC_JOB_UID", false },
		{ "WADMIN_PUBLISH_MANUAL_TASKS", false },
		{ "WADMIN_SERVER_DEFAULT_TASK_MODE", false },
		{ "WADMIN_LOCK_PRO_DEFAULT_TASK_MODE", false },
		{ "WADMIN_TS_ALLOW_PROJECT_LEVEL", false },
		{ "WADMIN_FULL_SYNC_THRESHOLD", false },
		{ "TIMESHEET_CURRENT_VIEWSET_UID", false },
		{ "WADMIN_PERMISSION_MODE", true },
		{ "WADMIN_SPPERMMODE_LAST_SYNC", false },
		{ "WADMIN_SITEMAP_CACHE_VERSION", false },
		{ "WADMIN_IS_PSPERMMODE_OFFPEAK_SYNC_ENABLED", false },
		{ "WADMIN_IS_UPDATING", true },
		{ "WADMIN_PROVISIONING_RESULT", false },
		{ "WADMIN_LOGICAL_READONLY", true },
		{ "WADMIN_OVER_QUOTA", true },
		{ "WADMIN_IS_DELETED", true },
		{ "WADMIN_SYNC_TASKS_TO_TASKLIST", true },
		{ "WADMIN_USE_ENGAGEMENTS", false },
		{ "WADMIN_IS_NOTIFICATION_ENABLED", false },
		{ "WADMIN_TEAMTASK_MULTIASSIGN", false },
		{ "WADMIN_AUTOPUBLISH", true },
		{ "WADMIN_REPORTING_TP_SYNCMODE", true },
		{ "WADMIN_IS_LICENSE_SUSPENDED", true }
	};

	private bool _separatorCharRetrieved;

	private char _separatorCharacter;

	private bool _adSyncReplacementCharRetrieved;

	private char? _adSyncReplacementCharacter;

	public char SeparatorCharacter
	{
		get
		{
			if (!_separatorCharRetrieved)
			{
				ReadOnlyServerSettings readOnlyWebAdminSettings = GetReadOnlyWebAdminSettings();
				_separatorCharacter = readOnlyWebAdminSettings.GetValue<string>("WADMIN_LIST_SEPARATOR")[0];
				_separatorCharRetrieved = true;
			}
			return _separatorCharacter;
		}
	}

	public char? ADSyncReplacementCharacter
	{
		get
		{
			if (!_adSyncReplacementCharRetrieved)
			{
				ReadOnlyServerSettings readOnlyWebAdminSettings = GetReadOnlyWebAdminSettings();
				string value = readOnlyWebAdminSettings.GetValue<string>("WADMIN_AD_SYNC_REPLACE_CHAR");
				if (value != null)
				{
					_adSyncReplacementCharacter = value[0];
				}
				else
				{
					_adSyncReplacementCharacter = null;
				}
				_adSyncReplacementCharRetrieved = true;
			}
			return _adSyncReplacementCharacter;
		}
	}

	public void UpdateUserSyncSetting(Microsoft.Office.Project.Server.Library.Admin.UserSyncSettings syncSetting)
	{
		UpdateSelectedWebAdminSettings(new Dictionary<string, object> { 
		{
			"WADMIN_USER_SYNC_SETTING",
			(short)syncSetting
		} });
	}

	public Microsoft.Office.Project.Server.Library.Admin.UserSyncSettings ReadUserSyncSetting()
	{
		try
		{
			ReadOnlyServerSettings readOnlyWebAdminSettings = GetReadOnlyWebAdminSettings();
			return (Microsoft.Office.Project.Server.Library.Admin.UserSyncSettings)readOnlyWebAdminSettings.GetValue<short>("WADMIN_USER_SYNC_SETTING");
		}
		catch (FormatException)
		{
			return Microsoft.Office.Project.Server.Library.Admin.UserSyncSettings.Enabled;
		}
		catch (InvalidCastException)
		{
			return Microsoft.Office.Project.Server.Library.Admin.UserSyncSettings.Enabled;
		}
	}

	internal AdminDal(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
	}

	public void UpdateLineClasses(TimesheetLineClassDataSet ds)
	{
		List<TableInfo> list = new List<TableInfo>();
		if (ds.LineClasses.Count > 0)
		{
			list.Add(_lineClassTableInfo);
		}
		if (ds.Departments.Count > 0)
		{
			list.Add(_lineClassDepartmentTableInfo);
		}
		if (list.Count > 0)
		{
			UpdateDataTables(list.ToArray(), ds);
		}
	}

	public void UpdateTimePeriods(TimePeriodDataSet ds)
	{
		if (ds.TimePeriods.Count > 0)
		{
			UpdateDataTable(_timePeriodTableInfo, ds.TimePeriods);
		}
	}

	public void SetServerCurrencyInWebAdmin(string currencyCode)
	{
		UpdateSelectedWebAdminSettings(new Dictionary<string, object> { { "WADMIN_SERVER_CURRENCY", currencyCode } });
	}

	public void SetPSPermModeOffPeakSyncJobId(Guid jobId)
	{
		UpdateSelectedWebAdminSettings(new Dictionary<string, object> { { "WADMIN_PSMODE_OFF_PEAK_SYNC_JOB_UID", jobId } });
	}

	public void SetPermissionModeInDatabase(Microsoft.Office.Project.Server.Library.Security.PermissionMode mode)
	{
		UpdateSelectedWebAdminSettings(new Dictionary<string, object> { 
		{
			"WADMIN_PERMISSION_MODE",
			(int)mode
		} });
	}

	public void SetSPPermissionModeLastSyncTime(string serializedXml)
	{
		UpdateSelectedWebAdminSettings(new Dictionary<string, object> { { "WADMIN_SPPERMMODE_LAST_SYNC", serializedXml } });
	}

	public void SetCurrentTimesheetViewUid(Guid uid)
	{
		UpdateSelectedWebAdminSettings(new Dictionary<string, object> { { "TIMESHEET_CURRENT_VIEWSET_UID", uid } });
	}

	public void EnableResourceEngagements()
	{
		UpdateSelectedWebAdminSettings(new Dictionary<string, object> { { "WADMIN_USE_ENGAGEMENTS", true } });
	}

	public void SetWorkflowProxyAccount(string account, Guid resUid, bool isWindowsUser, string updatedByAccount)
	{
		UpdateSelectedWebAdminSettings(new Dictionary<string, object>
		{
			{ "WADMIN_WORKFLOW_PROXY_ACCT", account },
			{ "WADMIN_WORKFLOW_PROXY_UID", resUid },
			{ "WADMIN_WORKFLOW_PROXY_WINDOWS", isWindowsUser },
			{
				"WADMIN_WORKFLOW_PROXY_MOD_DATE",
				DateTime.UtcNow
			},
			{ "WADMIN_WORKFLOW_PROXY_MOD_BY", updatedByAccount }
		});
	}

	public void UpdateSitemapVersion()
	{
		UpdateSelectedWebAdminSettings(new Dictionary<string, object> { 
		{
			"WADMIN_SITEMAP_CACHE_VERSION",
			PSUtility.NewSequentialUid()
		} });
	}

	public void SetSiteMap(SiteMapDataSet.SiteMapDataTable siteMapDatatable)
	{
		SiteMapRowUdtRecord siteMapRecord = new SiteMapRowUdtRecord();
		SetSiteMap(siteMapDatatable.Rows.OfType<SiteMapDataSet.SiteMapRow>().Select(delegate(SiteMapDataSet.SiteMapRow row)
		{
			siteMapRecord.SM_UID = row.GetValue<Guid>("SM_UID");
			siteMapRecord.SM_PARENT_UID = row.GetValue<Guid>("SM_PARENT_UID");
			siteMapRecord.SM_ORDER = row.GetValue<int>("SM_ORDER");
			siteMapRecord.SM_HIDDEN = row.GetValue<bool>("SM_HIDDEN");
			siteMapRecord.SM_CUSTOM_TITLE = row.GetValue<string>("SM_CUSTOM_TITLE");
			siteMapRecord.SM_CUSTOM_URL = row.GetValue<string>("SM_CUSTOM_URL");
			return siteMapRecord;
		}));
		UpdateSitemapVersion();
	}

	public void SetPSPermissionModeOffPeakSyncThreshold(int threshold)
	{
		UpdateSelectedWebAdminSettings(new Dictionary<string, object> { { "WADMIN_OFF_PEAK_SYNC_THRESHOLD", threshold } });
	}

	public void SetPSPermissionModeFullSyncThreshold(int threshold)
	{
		UpdateSelectedWebAdminSettings(new Dictionary<string, object> { { "WADMIN_FULL_SYNC_THRESHOLD", threshold } });
	}

	public void SetPSPermissionModeDisabledSyncThreshold(int threshold)
	{
		UpdateSelectedWebAdminSettings(new Dictionary<string, object> { { "WADMIN_DISABLED_SYNC_THRESHOLD", threshold } });
	}

	public void SetUserProperties(Guid resUid, IEnumerable<UserPropertiesRecord> properties)
	{
		SetUserProperties(resUid, ToUserPropertiesUdtEnumerable(properties));
	}

	private IEnumerable<UserPropertiesUdtRecord> ToUserPropertiesUdtEnumerable(IEnumerable<UserPropertiesRecord> properties)
	{
		UserPropertiesUdtRecord userPropertyUdtRecord = new UserPropertiesUdtRecord();
		foreach (UserPropertiesRecord property in properties)
		{
			userPropertyUdtRecord.propname = property.PropName;
			userPropertyUdtRecord.propdata = property.PropData;
			userPropertyUdtRecord.propstring = property.PropString;
			userPropertyUdtRecord.persistkey = property.PersistKey;
			yield return userPropertyUdtRecord;
		}
	}

	public void UpdateGanttSettings(GanttSettingsDataSet ds)
	{
		if (ds.GanttSettings.Count > 0)
		{
			UpdateDataTable(_GanttSettingTableInfo, ds.GanttSettings);
		}
	}

	public void UpdateGroupSettings(GroupSettingsDataSet ds)
	{
		if (ds.GroupSettings.Count > 0)
		{
			UpdateDataTable(_GroupSettingTableInfo, ds.GroupSettings);
		}
	}

	public void UpdateFiscalPeriods(FiscalPeriodDataSet ds)
	{
		if (ds.FiscalPeriods.Count > 0)
		{
			UpdateDataTable(_fiscalPeriodTableInfo, ds.FiscalPeriods);
		}
	}

	public void UpdateStatusingSettings(StatusingSettingsDataSet ds)
	{
		if (_dal.Context.Security.AccessCheckGlobal(PSSecurityGlobalPermission.ManageCheckIns) && ds.StatusingSettings.Count > 0)
		{
			HashSet<string> hashSet = new HashSet<string>();
			hashSet.Add("WADMIN_DEFAULT_TRACKING_METHOD");
			hashSet.Add("WADMIN_IS_TRACKING_METHOD_LOCKED");
			hashSet.Add("WADMIN_PROTECT_ACTUALS");
			hashSet.Add("WADMIN_STAT_LOOK_AHEAD");
			hashSet.Add("WADMIN_STAT_PERIOD_TYPE");
			hashSet.Add("WADMIN_TS_DEF_ENTRY_MODE_ENUM");
			hashSet.Add("WADMIN_WEEK_START_ON_ENUM");
			hashSet.Add("WADMIN_STAT_ENABLE_DOWNLOAD");
			hashSet.Add("WADMIN_STAT_TIMESHEET_TIED");
			hashSet.Add("WADMIN_STAT_IMPORT_LINE_CLASSES");
			hashSet.Add("WADMIN_STAT_LOOK_AHEAD_PERIODS");
			hashSet.Add("WADMIN_STAT_ALLOW_FREEFORM_PERIODS");
			hashSet.Add("WADMIN_TEAMTASK_MULTIASSIGN");
			HashSet<string> columnsToUpdate = hashSet;
			UpdateSelectedWebAdminSettings(ds.StatusingSettings, columnsToUpdate);
		}
	}

	public DataTable ReadAdSyncSettings()
	{
		DataSet dataSet = new DataSet();
		dataSet.Locale = CultureInfo.InvariantCulture;
		FillTypedDataSet(dataSet, new string[1] { _adSyncSettingsTableInfo.LogicalTableName }, "MSP_ADMIN_ReadAdSyncSettings");
		return dataSet.Tables[_adSyncSettingsTableInfo.LogicalTableName];
	}

	public void UpdateAdSyncERPSettings(DataTable adSyncSettingsTable)
	{
		if (adSyncSettingsTable.Rows.Count == 1 && (Guid)adSyncSettingsTable.Rows[0]["WADMIN_AD_UID"] == _adSyncSettingsFakeKeyGuid)
		{
			UpdateDataTable(_adSyncERPSettingsTableInfo, adSyncSettingsTable);
		}
	}

	public void UpdateAdSyncGrpSettings(DataTable adSyncSettingsTable)
	{
		if (adSyncSettingsTable.Rows.Count == 1 && (Guid)adSyncSettingsTable.Rows[0]["WADMIN_AD_UID"] == _adSyncSettingsFakeKeyGuid)
		{
			UpdateDataTable(_adSyncGrpSettingsTableInfo, adSyncSettingsTable);
		}
	}

	public void UpdateAdSyncErpStatus(DataTable adSyncSettingsTable)
	{
		if (adSyncSettingsTable.Rows.Count == 1 && (Guid)adSyncSettingsTable.Rows[0]["WADMIN_AD_UID"] == _adSyncSettingsFakeKeyGuid)
		{
			UpdateDataTable(_adSyncErpStatusTableInfo, adSyncSettingsTable);
		}
	}

	public void UpdateAdSyncGrpStatus(DataTable adSyncSettingsTable)
	{
		if (adSyncSettingsTable.Rows.Count == 1 && (Guid)adSyncSettingsTable.Rows[0]["WADMIN_AD_UID"] == _adSyncSettingsFakeKeyGuid)
		{
			UpdateDataTable(_adSyncGrpStatusTableInfo, adSyncSettingsTable);
		}
	}

	public void SetEventReceivers(EventHandlersDataSet.EventHandlersDataTable eventHandlers)
	{
		EventHandlers2UdtRecord record = new EventHandlers2UdtRecord();
		SetEventReceivers(eventHandlers.OfType<EventHandlersDataSet.EventHandlersRow>().Select(delegate(EventHandlersDataSet.EventHandlersRow row)
		{
			record.EventHandlerUid = row.EventHandlerUid;
			record.Name = row.Name;
			record.AssemblyName = (row.IsAssemblyNameNull() ? null : row.AssemblyName);
			record.ClassName = (row.IsClassNameNull() ? null : row.ClassName);
			record.EventId = row.EventId;
			record.Description = (row.IsDescriptionNull() ? null : row.Description);
			record.OrderFired = (int)row["Order"];
			record.EndpointUrl = (row.IsEndpointUrlNull() ? null : row.EndpointUrl);
			record.AppId = (row.IsAppIdNull() ? null : row.AppId);
			return record;
		}));
	}

	public void SetADSyncReplacementCharacter(char? replacementCharacter)
	{
		string value = (((int?)replacementCharacter).HasValue ? replacementCharacter.ToString() : null);
		UpdateSelectedWebAdminSettings(new Dictionary<string, object> { { "WADMIN_AD_SYNC_REPLACE_CHAR", value } });
	}

	public bool IsSecurityGroupNameUnique(string groupName, Guid groupUID)
	{
		int num = ExecuteStoredProcedureReturnVal("MSP_ADMIN_IsSecurityGroupNameUnique", DAL.SubDal.CreateStoredProcedureParameter("@name", groupName, DbType.String, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@id", groupUID, DbType.Guid, ParameterDirection.Input));
		return num == 1;
	}

	public void SetGroups(SecurityGroupsDataSet group)
	{
		for (int i = 0; i < group.SecurityGroups.Rows.Count; i++)
		{
		}
		UpdateDataTable(_SecurityGroupsTableInfo, group.SecurityGroups);
	}

	public void CreateGroupGlobalPermissions(SecurityGroupsDataSet.GlobalPermissionsDataTable permissionTable)
	{
		Hashtable hashtable = new Hashtable();
		int ordinal = permissionTable.Columns.Add("WSEC_REL_UID", typeof(Guid)).Ordinal;
		int ordinal2 = permissionTable.Columns.Add("WSEC_ACCESS", typeof(bool)).Ordinal;
		for (int i = 0; i < permissionTable.Rows.Count; i++)
		{
			SecurityGroupsDataSet.GlobalPermissionsRow globalPermissionsRow = (SecurityGroupsDataSet.GlobalPermissionsRow)permissionTable.Rows[i];
			Guid wSEC_GRP_UID = globalPermissionsRow.WSEC_GRP_UID;
			Guid guid;
			if (hashtable.ContainsKey(wSEC_GRP_UID))
			{
				guid = (Guid)hashtable[wSEC_GRP_UID];
			}
			else
			{
				guid = GetGroupGlobalRelationUid(wSEC_GRP_UID);
				hashtable[wSEC_GRP_UID] = guid;
			}
			globalPermissionsRow[ordinal] = guid;
			globalPermissionsRow[ordinal2] = true;
			globalPermissionsRow.AcceptChanges();
			globalPermissionsRow.SetAdded();
		}
		UpdateDataTable(_SecurityCategoryPermissionsTableInfo, permissionTable);
	}

	public void CreateGroupCategoryPermissions(SecurityGroupsDataSet.CategoryPermissionsDataTable permissionTable)
	{
		Hashtable hashtable = new Hashtable();
		int ordinal = permissionTable.Columns.Add("WSEC_REL_UID", typeof(Guid)).Ordinal;
		int ordinal2 = permissionTable.Columns.Add("WSEC_ACCESS", typeof(bool)).Ordinal;
		for (int i = 0; i < permissionTable.Rows.Count; i++)
		{
			SecurityGroupsDataSet.CategoryPermissionsRow categoryPermissionsRow = (SecurityGroupsDataSet.CategoryPermissionsRow)permissionTable.Rows[i];
			Guid wSEC_CAT_UID = categoryPermissionsRow.WSEC_CAT_UID;
			Guid wSEC_GRP_UID = categoryPermissionsRow.WSEC_GRP_UID;
			Hashtable hashtable2 = null;
			if (hashtable.ContainsKey(wSEC_GRP_UID))
			{
				hashtable2 = (Hashtable)hashtable[wSEC_GRP_UID];
			}
			else
			{
				hashtable2 = new Hashtable();
				hashtable[wSEC_GRP_UID] = hashtable2;
			}
			Guid guid;
			if (hashtable2.ContainsKey(wSEC_CAT_UID))
			{
				guid = (Guid)hashtable2[wSEC_CAT_UID];
			}
			else
			{
				guid = GetGroupCategoryRelationUid(wSEC_GRP_UID, wSEC_CAT_UID);
				if (!guid.Equals(Guid.Empty))
				{
					hashtable2.Add(wSEC_CAT_UID, guid);
				}
			}
			if (!guid.Equals(Guid.Empty))
			{
				categoryPermissionsRow[ordinal] = guid;
				categoryPermissionsRow[ordinal2] = true;
				categoryPermissionsRow.AcceptChanges();
				categoryPermissionsRow.SetAdded();
			}
			else
			{
				categoryPermissionsRow.AcceptChanges();
			}
		}
		UpdateDataTable(_SecurityCategoryPermissionsTableInfo, permissionTable);
	}

	public Guid GetGroupGlobalRelationUid(Guid grp_uid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@rel_uid", null, DbType.Guid, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_ADMIN_GetGroupGlobalRelationUid", DAL.SubDal.CreateStoredProcedureParameter("@grp_uid", grp_uid, DbType.Guid, ParameterDirection.Input), sqlParameter);
		if (sqlParameter.Value != DBNull.Value)
		{
			return (Guid)sqlParameter.Value;
		}
		return Guid.Empty;
	}

	public Guid GetGroupCategoryRelationUid(Guid grp_uid, Guid cat_uid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@rel_uid", null, DbType.Guid, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_ADMIN_GetGroupCategoryRelationUid", DAL.SubDal.CreateStoredProcedureParameter("@grp_uid", grp_uid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@cat_uid", cat_uid, DbType.Guid, ParameterDirection.Input), sqlParameter);
		if (sqlParameter.Value != DBNull.Value)
		{
			return (Guid)sqlParameter.Value;
		}
		return Guid.Empty;
	}

	public void CreateGroupMembers(Guid[] members, Guid grp_uid)
	{
		if (members.Length > 0)
		{
			CreateGroupMembers(DAL.SubDal.GuidArrayToDbStringList(members), grp_uid);
		}
	}

	public void CreateGroupCategoryRelations(Guid[] relations, Guid grp_uid)
	{
		if (relations.Length > 0)
		{
			CreateGroupCategoryRelations(DAL.SubDal.GuidArrayToDbStringList(relations), grp_uid);
		}
	}

	public void DeleteGroups(Guid[] groups)
	{
		if (groups.Length > 0)
		{
			DeleteGroups(groups.ToSet());
		}
	}

	public void CreateUserCategoryRelations(Guid[] relations, Guid res_uid)
	{
		if (relations.Length > 0)
		{
			CreateUserCategoryRelations(DAL.SubDal.GuidArrayToDbStringList(relations), res_uid);
		}
	}

	public void CreateUserGroupMemberships(Guid[] groups, Guid res_uid)
	{
		if (groups.Length > 0)
		{
			CreateUserGroupMemberships(DAL.SubDal.GuidArrayToDbStringList(groups), res_uid);
		}
	}

	private void CreateUserPermissions(ResourceAuthorizationDataSet users, DataTable permissionTable, bool isCategory)
	{
		Hashtable hashtable = new Hashtable();
		Hashtable hashtable2 = new Hashtable();
		int ordinal = permissionTable.Columns.Add("WSEC_REL_UID", typeof(Guid)).Ordinal;
		int ordinal2 = permissionTable.Columns.Add("WSEC_ACCESS", typeof(bool)).Ordinal;
		for (int i = 0; i < permissionTable.Rows.Count; i++)
		{
			DataRow dataRow = permissionTable.Rows[i];
			Guid guid = Guid.Empty;
			if (isCategory)
			{
				guid = (Guid)dataRow["WSEC_CAT_UID"];
				if (hashtable.ContainsKey(guid))
				{
					hashtable2 = (Hashtable)hashtable[guid];
				}
				else
				{
					hashtable2 = new Hashtable();
					hashtable[guid] = hashtable2;
				}
			}
			Guid guid2 = (Guid)dataRow["RES_UID"];
			Guid? guid3 = null;
			if (hashtable2.ContainsKey(guid2))
			{
				guid3 = (Guid?)hashtable2[guid2];
			}
			else
			{
				ResourceAuthorizationDataSet.ResourcesRow resourcesRow = users.Resources.FindByRES_UID(guid2);
				if (resourcesRow == null || resourcesRow.RowState == DataRowState.Deleted)
				{
					hashtable2[guid2] = null;
				}
				else
				{
					guid3 = ((!isCategory) ? new Guid?(GetUserGlobalRelationUid(guid2)) : new Guid?(GetUserCategoryRelationUid(guid2, guid)));
					hashtable2[guid2] = guid3;
				}
			}
			if (!guid3.HasValue || guid3.Equals(Guid.Empty))
			{
				dataRow.AcceptChanges();
				dataRow.Delete();
				dataRow.AcceptChanges();
			}
			else
			{
				dataRow[ordinal] = guid3.Value;
				dataRow[ordinal2] = true;
				dataRow.AcceptChanges();
				dataRow.SetAdded();
			}
		}
		UpdateDataTable(_SecurityCategoryPermissionsTableInfo, permissionTable);
	}

	public void CreateUserGlobalPermissions(ResourceAuthorizationDataSet users)
	{
		ResourceAuthorizationDataSet.GlobalPermissionsDataTable globalPermissions = users.GlobalPermissions;
		CreateUserPermissions(users, globalPermissions, isCategory: false);
	}

	public void CreateUserCategoryPermissions(ResourceAuthorizationDataSet users)
	{
		ResourceAuthorizationDataSet.CategoryPermissionsDataTable categoryPermissions = users.CategoryPermissions;
		CreateUserPermissions(users, categoryPermissions, isCategory: true);
	}

	public Guid GetUserGlobalRelationUid(Guid res_uid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@rel_uid", null, DbType.Guid, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_ADMIN_GetUserGlobalRelationUid", DAL.SubDal.CreateStoredProcedureParameter("@res_uid", res_uid, DbType.Guid, ParameterDirection.Input), sqlParameter);
		if (sqlParameter.Value != DBNull.Value)
		{
			return (Guid)sqlParameter.Value;
		}
		return Guid.Empty;
	}

	public Guid GetUserCategoryRelationUid(Guid res_uid, Guid cat_uid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@rel_uid", null, DbType.Guid, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_ADMIN_GetUserCategoryRelationUid", DAL.SubDal.CreateStoredProcedureParameter("@res_uid", res_uid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@cat_uid", cat_uid, DbType.Guid, ParameterDirection.Input), sqlParameter);
		if (sqlParameter.Value != DBNull.Value)
		{
			return (Guid)sqlParameter.Value;
		}
		return Guid.Empty;
	}

	public void CreateCategoryGroupRelations(Guid[] relations, Guid cat_uid)
	{
		if (relations.Length > 0)
		{
			CreateCategoryGroupRelations(DAL.SubDal.GuidArrayToDbStringList(relations), cat_uid);
		}
	}

	public void CreateCategoryGroupRelations(List<Guid> relations, Guid cat_uid)
	{
		if (relations.Count > 0)
		{
			CreateCategoryGroupRelations(PSDBUtility.GuidListToCommaDelimitedString(relations), cat_uid);
		}
	}

	public void CreateCategoryUserRelations(Guid[] relations, Guid cat_uid)
	{
		if (relations.Length > 0)
		{
			CreateCategoryUserRelations(DAL.SubDal.GuidArrayToDbStringList(relations), cat_uid);
		}
	}

	public void CreateCategoryUserRelations(List<Guid> relations, Guid cat_uid)
	{
		if (relations.Count > 0)
		{
			CreateCategoryUserRelations(PSDBUtility.GuidListToCommaDelimitedString(relations), cat_uid);
		}
	}

	public void CreateCategoryGroupPermissions(SecurityCategoriesDataSet.GroupPermissionsDataTable permissionTable)
	{
		Hashtable hashtable = new Hashtable();
		int ordinal = permissionTable.Columns.Add("WSEC_REL_UID", typeof(Guid)).Ordinal;
		int ordinal2 = permissionTable.Columns.Add("WSEC_ACCESS", typeof(bool)).Ordinal;
		for (int i = 0; i < permissionTable.Rows.Count; i++)
		{
			SecurityCategoriesDataSet.GroupPermissionsRow groupPermissionsRow = (SecurityCategoriesDataSet.GroupPermissionsRow)permissionTable.Rows[i];
			Guid wSEC_CAT_UID = groupPermissionsRow.WSEC_CAT_UID;
			Guid wSEC_GRP_UID = groupPermissionsRow.WSEC_GRP_UID;
			Hashtable hashtable2 = null;
			if (hashtable.ContainsKey(wSEC_CAT_UID))
			{
				hashtable2 = (Hashtable)hashtable[wSEC_CAT_UID];
			}
			else
			{
				hashtable2 = new Hashtable();
				hashtable[wSEC_CAT_UID] = hashtable2;
			}
			Guid guid;
			if (hashtable2.ContainsKey(wSEC_GRP_UID))
			{
				guid = (Guid)hashtable2[wSEC_GRP_UID];
			}
			else
			{
				guid = GetGroupCategoryRelationUid(wSEC_GRP_UID, wSEC_CAT_UID);
				if (!guid.Equals(Guid.Empty))
				{
					hashtable2.Add(wSEC_GRP_UID, guid);
				}
			}
			if (!guid.Equals(Guid.Empty))
			{
				groupPermissionsRow[ordinal] = guid;
				groupPermissionsRow[ordinal2] = true;
				groupPermissionsRow.AcceptChanges();
				groupPermissionsRow.SetAdded();
			}
			else
			{
				groupPermissionsRow.AcceptChanges();
			}
		}
		UpdateDataTable(_SecurityCategoryPermissionsTableInfo, permissionTable);
	}

	public void CreateCategoryUserPermissions(SecurityCategoriesDataSet.UserPermissionsDataTable permissionTable)
	{
		Hashtable hashtable = new Hashtable();
		int ordinal = permissionTable.Columns.Add("WSEC_REL_UID", typeof(Guid)).Ordinal;
		int ordinal2 = permissionTable.Columns.Add("WSEC_ACCESS", typeof(bool)).Ordinal;
		foreach (SecurityCategoriesDataSet.UserPermissionsRow item in permissionTable)
		{
			Guid wSEC_CAT_UID = item.WSEC_CAT_UID;
			Guid rES_UID = item.RES_UID;
			Hashtable hashtable2 = null;
			if (hashtable.ContainsKey(wSEC_CAT_UID))
			{
				hashtable2 = (Hashtable)hashtable[wSEC_CAT_UID];
			}
			else
			{
				hashtable2 = new Hashtable();
				hashtable[wSEC_CAT_UID] = hashtable2;
			}
			Guid guid;
			if (hashtable2.ContainsKey(rES_UID))
			{
				guid = (Guid)hashtable2[rES_UID];
			}
			else
			{
				guid = GetUserCategoryRelationUid(rES_UID, wSEC_CAT_UID);
				hashtable2.Add(rES_UID, guid);
			}
			item[ordinal] = guid;
			item[ordinal2] = true;
			item.AcceptChanges();
			item.SetAdded();
		}
		UpdateDataTable(_SecurityCategoryPermissionsTableInfo, permissionTable);
	}

	public PSErrorID UpdateProjectCategoryUserPermissions(SecurityProjectCategoriesDataSet.UserPermissionsDataTable permissionTable)
	{
		PSErrorID pSErrorID = PrepareProjectCategoryPermissions(permissionTable, Microsoft.Office.Project.Server.Library.Security.SecurityPrincipalType.User);
		if (pSErrorID == PSErrorID.NoError)
		{
			UpdateDataTable(_SecurityProjectCategoryPermissionsTableInfo, permissionTable);
		}
		return pSErrorID;
	}

	public PSErrorID UpdateProjectCategoryGroupPermissions(SecurityProjectCategoriesDataSet.GroupPermissionsDataTable permissionTable)
	{
		PSErrorID pSErrorID = PrepareProjectCategoryPermissions(permissionTable, Microsoft.Office.Project.Server.Library.Security.SecurityPrincipalType.Group);
		if (pSErrorID == PSErrorID.NoError)
		{
			UpdateDataTable(_SecurityProjectCategoryPermissionsTableInfo, permissionTable);
		}
		return pSErrorID;
	}

	public PSErrorID PrepareProjectCategoryPermissions(DataTable permissionTable, Microsoft.Office.Project.Server.Library.Security.SecurityPrincipalType principalType)
	{
		Dictionary<Guid, Dictionary<Guid, Guid>> dictionary = new Dictionary<Guid, Dictionary<Guid, Guid>>();
		string columnName = ((principalType == Microsoft.Office.Project.Server.Library.Security.SecurityPrincipalType.User) ? "RES_UID" : "WSEC_GRP_UID");
		int ordinal = permissionTable.Columns.Add("WSEC_REL_UID", typeof(Guid)).Ordinal;
		int ordinal2 = permissionTable.Columns.Add("WSEC_ACCESS", typeof(bool)).Ordinal;
		int ordinal3 = permissionTable.Columns.Add("WSEC_ALLOW", typeof(bool)).Ordinal;
		int ordinal4 = permissionTable.Columns.Add("WSEC_DENY", typeof(bool)).Ordinal;
		foreach (DataRow row in permissionTable.Rows)
		{
			DataRowVersion version = ((row.RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Default);
			Guid key = (Guid)row["WSEC_CAT_UID", version];
			Guid key2 = (Guid)row[columnName, version];
			Dictionary<Guid, Guid> dictionary2;
			if (dictionary.ContainsKey(key))
			{
				dictionary2 = dictionary[key];
			}
			else
			{
				dictionary2 = new Dictionary<Guid, Guid>();
				dictionary.Add(key, dictionary2);
			}
			if (!dictionary2.ContainsKey(key2))
			{
				dictionary2.Add(key2, Guid.Empty);
			}
		}
		foreach (KeyValuePair<Guid, Dictionary<Guid, Guid>> item in dictionary)
		{
			Guid key = item.Key;
			Dictionary<Guid, Guid> dictionary2 = item.Value;
			List<Guid> list = new List<Guid>();
			foreach (Guid key3 in dictionary2.Keys)
			{
				list.Add(key3);
			}
			foreach (DataRow row2 in (principalType switch
			{
				Microsoft.Office.Project.Server.Library.Security.SecurityPrincipalType.User => ReadCategoryUserRelations(PSDBUtility.GuidListToCommaDelimitedString(list), key), 
				Microsoft.Office.Project.Server.Library.Security.SecurityPrincipalType.Group => ReadCategoryGroupRelations(PSDBUtility.GuidListToCommaDelimitedString(list), key), 
				_ => throw new ArgumentException($"SecurityPrincipalType '{principalType}' is not supported.", "principalType"), 
			}).Tables[0].Rows)
			{
				Guid key2 = (Guid)row2["PRINCIPAL_UID"];
				Guid value = (Guid)row2["WSEC_REL_UID"];
				dictionary2[key2] = value;
			}
		}
		permissionTable.BeginLoadData();
		foreach (DataRow row3 in permissionTable.Rows)
		{
			DataRowState rowState = row3.RowState;
			DataRowVersion version = ((rowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Default);
			Guid key = (Guid)row3["WSEC_CAT_UID", version];
			Guid key2 = (Guid)row3[columnName, version];
			Dictionary<Guid, Guid> dictionary2 = dictionary[key];
			Guid value = dictionary2[key2];
			if (value == Guid.Empty)
			{
				return PSErrorID.SecurityCategoryPermissionMustHaveMatchingRelation;
			}
			if (rowState == DataRowState.Deleted)
			{
				row3.RejectChanges();
			}
			row3[ordinal] = value;
			row3[ordinal2] = true;
			row3[ordinal3] = true;
			row3[ordinal4] = false;
			row3.AcceptChanges();
			switch (rowState)
			{
			case DataRowState.Added:
				row3.SetAdded();
				break;
			case DataRowState.Deleted:
				row3.Delete();
				break;
			default:
				throw new ArgumentException($"DataRowState '{rowState}' is not supported for security category permissions rows.", "DataRowState");
			}
		}
		permissionTable.EndLoadData();
		return PSErrorID.NoError;
	}

	public void CreateCategoryObjects(SecurityCategoriesDataSet.SecurityCategoryObjectsDataTable objects)
	{
		objects.AcceptChanges();
		foreach (DataRow row in objects.Rows)
		{
			row.SetAdded();
		}
		UpdateDataTable(_SecurityCategoryObjectsTableInfo, objects);
	}

	public void CreateCategoryRules(SecurityCategoriesDataSet.SecurityCategoryRulesDataTable rules)
	{
		rules.AcceptChanges();
		foreach (DataRow row in rules.Rows)
		{
			row.SetAdded();
		}
		UpdateDataTable(_SecurityCategoryRulesTableInfo, rules);
	}

	public void SetCategories(SecurityCategoriesDataSet group)
	{
		for (int i = 0; i < group.SecurityCategories.Rows.Count; i++)
		{
		}
		UpdateDataTable(_SecurityCategoriesTableInfo, group.SecurityCategories);
	}

	public void DeleteCategories(Guid[] categories)
	{
		if (categories.Length > 0)
		{
			DeleteCategories(DAL.SubDal.GuidArrayToDbStringList(categories));
		}
	}

	public bool IsCategoryNameUnique(string groupName, Guid groupUID)
	{
		int num = ExecuteStoredProcedureReturnVal("MSP_ADMIN_IsCategoryNameUnique", DAL.SubDal.CreateStoredProcedureParameter("@name", groupName, DbType.String, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@id", groupUID, DbType.Guid, ParameterDirection.Input));
		return num == 1;
	}

	public void UpdateEglobalCalendar(byte[] calBlob, DateTime defStartTime, DateTime defFinishTime, int minsPerDay, int minsPerWeek, int daysPerMonth)
	{
		ExecuteStoredProcedureNoResult("MSP_ADMIN_UpdateEglobalCalendar", DAL.SubDal.CreateStoredProcedureParameter("@calBlob", calBlob, DbType.Binary, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@defStartTime", defStartTime, DbType.DateTime, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@defFinishTime", defFinishTime, DbType.DateTime, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@minsPerDay", minsPerDay, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@minsPerWeek", minsPerWeek, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@daysPerMonth", daysPerMonth, DbType.Int32, ParameterDirection.Input));
	}

	public bool IsSecurityTemplateNameUnique(string templateName, Guid templateUID)
	{
		int num = ExecuteStoredProcedureReturnVal("MSP_ADMIN_IsSecurityTemplateNameUnique", DAL.SubDal.CreateStoredProcedureParameter("@name", templateName, DbType.String, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@id", templateUID, DbType.Guid, ParameterDirection.Input));
		return num == 1;
	}

	public void SetTemplates(DataSet templateDataSet)
	{
		SecurityTemplatesDataSet securityTemplatesDataSet = ReadTemplateSummariesAll();
		PrjAdminResourceManager.TrimChanges(((SecurityTemplatesDataSet)templateDataSet).SecurityTemplates, securityTemplatesDataSet.SecurityTemplates, _dal.Context, "WSEC_TMPL_NAME", "WSEC_TMPL_DESC");
		UpdateDataTables(new TableInfo[3] { _SecurityTemplatesTableInfo, _TemplateCategoryPermissionsTableInfo, _TemplateGlobalPermissionsTableInfo }, templateDataSet);
	}

	public void DeleteTemplates(Guid[] templates)
	{
		if (templates.Length > 0)
		{
			DeleteTemplates(DAL.SubDal.GuidArrayToDbStringList(templates));
		}
	}

	public void UpdateWSSSettingsDataSetToDatabase(WssSettingsDataSet ds)
	{
		if (ds.WssAdmin.Rows.Count > 0)
		{
			HashSet<string> hashSet = new HashSet<string>();
			hashSet.Add("WADMIN_AUTO_ADD_USER_TO_SUBWEB");
			hashSet.Add("WADMIN_AUTO_CREATE_SUBWEBS");
			hashSet.Add("WADMIN_CURRENT_STS_SERVER_UID");
			hashSet.Add("WADMIN_DEFAULT_SITE_COLLECTION");
			hashSet.Add("WADMIN_STS_TEMPLATE_ID");
			hashSet.Add("WADMIN_STS_TEMPLATE_LCID");
			hashSet.Add("WADMIN_USER_SYNC_SETTING");
			hashSet.Add("WADMIN_WSS_PWA_ADMIN_ROLE_ID");
			hashSet.Add("WADMIN_WSS_PWA_PROJECT_MANAGER_ROLE_ID");
			hashSet.Add("WADMIN_WSS_PWA_READER_ROLE_ID");
			hashSet.Add("WADMIN_WSS_PWA_TEAM_MEMBER_ROLE_ID");
			hashSet.Add("WADMIN_WSS_RESTRICT_WORKSPACE_CREATION");
			HashSet<string> columnsToUpdate = hashSet;
			UpdateSelectedWebAdminSettings(ds.WssAdmin, columnsToUpdate);
		}
	}

	public void GetResourceCapacityTimeRange(out int countMonthsBehind, out int countMonthsAhead)
	{
		ReadOnlyServerSettings readOnlyWebAdminSettings = _dal.Operational.Admin.GetReadOnlyWebAdminSettings();
		countMonthsBehind = readOnlyWebAdminSettings.GetValue<int>("WADMIN_RESOURCE_CAPACITY_MONTHS_BEHIND");
		countMonthsAhead = readOnlyWebAdminSettings.GetValue<int>("WADMIN_RESOURCE_CAPACITY_MONTHS_AHEAD");
	}

	public int ArchiveResources(int state, int opcode, ref int value, out string stageName)
	{
		int num = -1;
		stageName = string.Empty;
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@value", value, DbType.Int32, ParameterDirection.InputOutput);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@stageName", stageName, SqlDbType.NVarChar, 255, ParameterDirection.InputOutput);
		num = ExecuteStoredProcedureReturnVal("MSP_ARCHIVE_RESOURCES_TABLES", DAL.SubDal.CreateStoredProcedureParameter("@state", state, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@opCode", opcode, DbType.Int32, ParameterDirection.Input), sqlParameter, sqlParameter2);
		value = (int)sqlParameter.Value;
		stageName = (string)sqlParameter2.Value;
		return num;
	}

	public int RestoreResources(int state, int opcode, ref int value, out string stageName)
	{
		int num = -1;
		stageName = string.Empty;
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@value", value, DbType.Int32, ParameterDirection.InputOutput);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@stageName", stageName, SqlDbType.NVarChar, 255, ParameterDirection.InputOutput);
		num = ExecuteStoredProcedureReturnVal("MSP_RESTORE_RESOURCES_TABLES", DAL.SubDal.CreateStoredProcedureParameter("@state", state, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@opcode", opcode, DbType.Int32, ParameterDirection.Input), sqlParameter, sqlParameter2);
		value = (int)sqlParameter.Value;
		stageName = (string)sqlParameter2.Value;
		return num;
	}

	public int ArchiveCustomFields(int state, int opcode, ref int value, out string stageName)
	{
		int num = -1;
		stageName = string.Empty;
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@value", value, DbType.Int32, ParameterDirection.InputOutput);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@stageName", stageName, SqlDbType.NVarChar, 255, ParameterDirection.InputOutput);
		num = ExecuteStoredProcedureReturnVal("MSP_ARCHIVE_CUSTOM_FIELDS_TABLES", DAL.SubDal.CreateStoredProcedureParameter("@state", state, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@opCode", opcode, DbType.Int32, ParameterDirection.Input), sqlParameter, sqlParameter2);
		value = (int)sqlParameter.Value;
		stageName = (string)sqlParameter2.Value;
		return num;
	}

	public int RestoreCustomFields(int state, int opcode, ref int value, out string stageName)
	{
		int num = -1;
		stageName = string.Empty;
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@value", value, DbType.Int32, ParameterDirection.InputOutput);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@stageName", stageName, SqlDbType.NVarChar, 255, ParameterDirection.InputOutput);
		num = ((!CustomFieldSelectiveRestoreDatabaseUpgrade.IsInstalled(_dal) || KillSwitch.CustomFieldSelectiveRestoreKillSwitch_IsActivated) ? ExecuteStoredProcedureReturnVal("MSP_RESTORE_CUSTOM_FIELDS_TABLES", DAL.SubDal.CreateStoredProcedureParameter("@state", state, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@opCode", opcode, DbType.Int32, ParameterDirection.Input), sqlParameter, sqlParameter2) : ExecuteStoredProcedureReturnVal("MSP_RESTORE_CUSTOM_FIELDS_TABLES_1", DAL.SubDal.CreateStoredProcedureParameter("@state", state, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@opCode", opcode, DbType.Int32, ParameterDirection.Input), sqlParameter, sqlParameter2));
		value = (int)sqlParameter.Value;
		stageName = (string)sqlParameter2.Value;
		return num;
	}

	public int ArchiveCategories(int state, int opcode, ref int value, out string stageName)
	{
		int num = -1;
		stageName = string.Empty;
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@value", value, DbType.Int32, ParameterDirection.InputOutput);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@stageName", stageName, SqlDbType.NVarChar, 255, ParameterDirection.InputOutput);
		num = ExecuteStoredProcedureReturnVal("MSP_ARCHIVE_CATEGORIES_TABLES", DAL.SubDal.CreateStoredProcedureParameter("@state", state, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@opcode", opcode, DbType.Int32, ParameterDirection.Input), sqlParameter, sqlParameter2);
		value = (int)sqlParameter.Value;
		stageName = (string)sqlParameter2.Value;
		return num;
	}

	public int RestoreCategories(int state, int opcode, ref int value, out string stageName)
	{
		int num = -1;
		stageName = string.Empty;
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@value", value, DbType.Int32, ParameterDirection.InputOutput);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@stageName", stageName, SqlDbType.NVarChar, 255, ParameterDirection.InputOutput);
		num = ExecuteStoredProcedureReturnVal("MSP_RESTORE_CATEGORIES_TABLES", DAL.SubDal.CreateStoredProcedureParameter("@state", state, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@opcode", opcode, DbType.Int32, ParameterDirection.Input), sqlParameter, sqlParameter2);
		value = (int)sqlParameter.Value;
		stageName = (string)sqlParameter2.Value;
		return num;
	}

	public int ArchiveViews(int state, int opcode, ref int value, out string stageName)
	{
		int num = -1;
		stageName = string.Empty;
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@value", value, DbType.Int32, ParameterDirection.InputOutput);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@stageName", stageName, SqlDbType.NVarChar, 255, ParameterDirection.InputOutput);
		num = ExecuteStoredProcedureReturnVal("MSP_ARCHIVE_VIEWS_TABLES", DAL.SubDal.CreateStoredProcedureParameter("@state", state, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@opCode", opcode, DbType.Int32, ParameterDirection.Input), sqlParameter, sqlParameter2);
		value = (int)sqlParameter.Value;
		stageName = (string)sqlParameter2.Value;
		return num;
	}

	public int RestoreViews(int state, int opcode, ref int value, out string stageName)
	{
		int num = -1;
		stageName = string.Empty;
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@value", value, DbType.Int32, ParameterDirection.InputOutput);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@stageName", stageName, SqlDbType.NVarChar, 255, ParameterDirection.InputOutput);
		num = ExecuteStoredProcedureReturnVal("MSP_RESTORE_VIEWS_TABLES", DAL.SubDal.CreateStoredProcedureParameter("@state", state, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@opcode", opcode, DbType.Int32, ParameterDirection.Input), sqlParameter, sqlParameter2);
		value = (int)sqlParameter.Value;
		stageName = (string)sqlParameter2.Value;
		return num;
	}

	public int ArchiveGlobalProject()
	{
		int num = -1;
		return ExecuteStoredProcedureReturnVal("MSP_ARCHIVE_GLOBAL_PROJECT");
	}

	public int RestoreGlobalProject(int eglobalCounter, int eglobalRank)
	{
		int num = -1;
		return ExecuteStoredProcedureReturnVal("MSP_RESTORE_GLOBAL_PROJECT", DAL.SubDal.CreateStoredProcedureParameter("@EglobalCounter", eglobalCounter, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@EglobalRank", eglobalRank, DbType.Int32, ParameterDirection.Input));
	}

	public bool ValidateGlobalProjectArchive()
	{
		int num = -1;
		num = (int)ExecuteStoredProcedureScalar("MSP_VALIDATE_GLOBAL_PROJECT_ARCHIVE");
		return num > 0;
	}

	private WebAdminDataSet.WebAdminDataTable ReadWebAdminSettings()
	{
		return ServerSettings.GetSettings(_dal.Context).WebAdmin;
	}

	private ReadOnlyServerSettings GetReadOnlyWebAdminSettings()
	{
		return ServerSettings.GetReadOnlySettings(_dal.Context);
	}

	public void UpdateWebAdminSettings(WebAdminDataSet.WebAdminDataTable settings)
	{
		if (settings.Rows.Count > 0)
		{
			HashSet<string> hashSet = new HashSet<string>(_webAdminAuditSettings.Keys);
			if (!KillSwitch.SuspendProjectLicenseKillSwitch_IsActivated && ExtendMspWebAdminTableForSuspendedLicenseDatabaseUpgrade.IsInstalled(_dal))
			{
				hashSet.Add("WADMIN_IS_LICENSE_SUSPENDED");
			}
			UpdateSelectedWebAdminSettings(settings, hashSet);
		}
	}

	private void UpdateSelectedWebAdminSettings(IReadOnlyDictionary<string, object> keyValuePairs)
	{
		WebAdminDataSet webAdminDataSet = new WebAdminDataSet();
		WebAdminDataSet.WebAdminRow row = webAdminDataSet.WebAdmin.NewWebAdminRow();
		foreach (KeyValuePair<string, object> keyValuePair in keyValuePairs)
		{
			row.SetField(keyValuePair.Key, keyValuePair.Value);
		}
		webAdminDataSet.WebAdmin.AddWebAdminRow(row);
		webAdminDataSet.AcceptChanges();
		UpdateSelectedWebAdminSettings(webAdminDataSet.WebAdmin, keyValuePairs.Keys.ToSet());
	}

	private void UpdateSelectedWebAdminSettings(DataTable dt, ISet<string> columnsToUpdate)
	{
		dt.AcceptChanges();
		dt.Rows[0]["WADMIN_UIDFAKE"] = new Guid("446855FE-D085-4BA0-8006-9FCE73E9C9FB");
		if (!dt.HasColumn("WADMIN_SETTINGS_VERSION"))
		{
			dt.Columns.Add("WADMIN_SETTINGS_VERSION", typeof(Guid));
		}
		dt.Rows[0]["WADMIN_SETTINGS_VERSION"] = PSUtility.NewSequentialUid();
		columnsToUpdate.Add("WADMIN_SETTINGS_VERSION");
		WebAdminDataSet.WebAdminDataTable webAdminDataTable = new WebAdminDataSet.WebAdminDataTable();
		webAdminDataTable = ReadWebAdminSettings();
		TableInfo tableInfo = new TableInfo("MSP_WEB_ADMIN", columnsToUpdate.ToArray(), new string[1] { "WADMIN_UIDFAKE" }, hasShadowTable: false, hasTimestamps: true);
		_dal.Transact(delegate
		{
			UpdateDataTable(tableInfo, dt, DataRowState.Modified);
		});
		AuditSelectedWebAdminSettings(dt, columnsToUpdate, webAdminDataTable);
		ServerSettings.ClearCacheForSite(_dal.Context.SiteId);
	}

	private void AuditSelectedWebAdminSettings(DataTable webAdminDataTable, ISet<string> columnsToUpdate, WebAdminDataSet.WebAdminDataTable webAdminOldValues)
	{
		try
		{
			List<WebAdminAuditInfoUdtRecord> list = CreateWebAdminAuditInfoUdt(webAdminDataTable, columnsToUpdate, webAdminOldValues);
			if (list.Count > 0)
			{
				AddWebAdminSettingsAuditEntry(list);
			}
		}
		catch (Exception ex)
		{
			_dal.Context.Error.SendTraceTag(18441315u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Web admin settings audit failed for a request from site: {0} with exception : {1}", _dal.Context.Site.Url, ex);
		}
	}

	private List<WebAdminAuditInfoUdtRecord> CreateWebAdminAuditInfoUdt(DataTable webAdminNewValues, ISet<string> columnsToUpdate, WebAdminDataSet.WebAdminDataTable webAdminOldValues)
	{
		List<WebAdminAuditInfoUdtRecord> list = new List<WebAdminAuditInfoUdtRecord>();
		string aUDIT_RES_NAME = string.Empty;
		IEnumerable<KeyValuePair<string, bool>> enumerable = _webAdminAuditSettings.Where((KeyValuePair<string, bool> setting) => setting.Value) ?? Enumerable.Empty<KeyValuePair<string, bool>>();
		if (_dal.Context.ResId == Microsoft.Office.Project.Server.Library.Admin.ProjectServerSystemAccountResUid)
		{
			aUDIT_RES_NAME = "ProjectServerSystemAccount";
		}
		else
		{
			DataSet userAccountsByResUid = _dal.Context.Dal.Operational.Security.GetUserAccountsByResUid(new HashSet<Guid> { _dal.Context.ResId });
			if (userAccountsByResUid.Tables.Count > 0 && userAccountsByResUid.Tables[0].Rows.Count > 0)
			{
				string account = userAccountsByResUid.Tables[0].Rows[0].Field<string>("WRES_CLAIMS_ACCOUNT");
				aUDIT_RES_NAME = ClaimsHelper.ConvertAccountToNonClaims(account);
			}
		}
		foreach (KeyValuePair<string, bool> item in enumerable)
		{
			if (columnsToUpdate.Contains(item.Key) && webAdminNewValues.HasColumn(item.Key) && webAdminNewValues.Rows[0][item.Key] != null && !object.Equals(webAdminOldValues[0][item.Key], webAdminNewValues.Rows[0][item.Key]))
			{
				list.Add(new WebAdminAuditInfoUdtRecord
				{
					AUDIT_WEB_ADMIN_SETTING = item.Key,
					AUDIT_WEB_ADMIN_SETTING_NEW_VALUE = webAdminNewValues.Rows[0][item.Key].ToInvariantString(),
					AUDIT_WEB_ADMIN_SETTING_OLD_VALUE = ((webAdminOldValues[0][item.Key] != null) ? webAdminOldValues[0][item.Key].ToInvariantString() : string.Empty),
					AUDIT_RES_UID = _dal.Context.ResId,
					AUDIT_RES_NAME = aUDIT_RES_NAME
				});
			}
		}
		return list;
	}

	public void UpdateTimesheetConfigurationSettings(TimeSheetSettingsDataSet settings)
	{
		if (settings.TimeSheetSettings.Rows.Count > 0)
		{
			HashSet<string> hashSet = new HashSet<string>();
			hashSet.Add("WADMIN_TS_MODE_ENUM");
			hashSet.Add("WADMIN_TS_IS_UNVERS_TASK_ALLOWED");
			hashSet.Add("WADMIN_TS_PROJECT_MANAGER_COORDINATION");
			hashSet.Add("WADMIN_TS_PROJECT_MANAGER_APPROVAL");
			hashSet.Add("WADMIN_TS_MAXIMUM_LINE_ITEMS");
			hashSet.Add("WADMIN_TS_IS_AUDIT_ENABLED");
			hashSet.Add("WADMIN_TS_IS_FUTURE_REP_ALLOWED");
			hashSet.Add("WADMIN_TS_FIXED_APPROVAL_ROUTING");
			hashSet.Add("WADMIN_TS_MIN_HR_PER_TS");
			hashSet.Add("WADMIN_TS_MAX_HR_PER_TS");
			hashSet.Add("WADMIN_TS_MAX_HR_PER_DAY");
			hashSet.Add("WADMIN_TS_DEF_DISPLAY_ENUM");
			hashSet.Add("WADMIN_TS_DEF_ENTRY_MODE_ENUM");
			hashSet.Add("WADMIN_TS_OUTLOOK_DISPLAY_ENUM");
			hashSet.Add("WADMIN_TS_HOURS_PER_DAY");
			hashSet.Add("WADMIN_TS_HOURS_PER_WEEK");
			hashSet.Add("WADMIN_TS_REPORT_UNIT_ENUM");
			hashSet.Add("WADMIN_TS_CREATE_MODE_ENUM");
			hashSet.Add("WADMIN_TS_TIED_MODE");
			hashSet.Add("WADMIN_DEFAULT_TRACKING_METHOD");
			hashSet.Add("WADMIN_IS_TRACKING_METHOD_LOCKED");
			hashSet.Add("WADMIN_PROTECT_ACTUALS");
			hashSet.Add("WADMIN_TS_ALLOW_PROJECT_LEVEL");
			HashSet<string> columnsToUpdate = hashSet;
			UpdateSelectedWebAdminSettings(settings.TimeSheetSettings, columnsToUpdate);
		}
	}

	public Guid GetEntityGuidByDisplayName(string displayName)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ResUid", null, DbType.Guid, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_CommandLine_GetEntityGuidByDisplayName", DAL.SubDal.CreateStoredProcedureParameter("@DisplayName", displayName, DbType.String, ParameterDirection.Input), sqlParameter);
		if (sqlParameter.Value != DBNull.Value)
		{
			return (Guid)sqlParameter.Value;
		}
		return Guid.Empty;
	}

	public Guid GetEntityGuidByNtAccount(string ntAccount)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ResUid", null, DbType.Guid, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_CommandLine_GetEntityGuidByNtAccount", DAL.SubDal.CreateStoredProcedureParameter("@NtAccount", ntAccount, DbType.String, ParameterDirection.Input), sqlParameter);
		if (sqlParameter.Value != DBNull.Value)
		{
			return (Guid)sqlParameter.Value;
		}
		return Guid.Empty;
	}

	public void GetNtAccountByEntityGuid(Guid ResUid, out string ntAccount, out int resType)
	{
		ntAccount = string.Empty;
		resType = -1;
		DataSet dataSet = new DataSet();
		dataSet.Locale = CultureInfo.CurrentCulture;
		FillTypedDataSet(dataSet, new string[0], "MSP_CommandLine_GetNtAccountByEntityGuid", DAL.SubDal.CreateStoredProcedureParameter("@ResUid", ResUid, DbType.Guid, ParameterDirection.Input));
		if (dataSet == null)
		{
			return;
		}
		DataTable dataTable = dataSet.Tables[0];
		if (dataTable.Rows.Count > 0)
		{
			DataRow dataRow = dataTable.Rows[0];
			if (dataRow["WRES_ACCOUNT"] is string)
			{
				ntAccount = (string)dataRow["WRES_ACCOUNT"];
			}
			resType = (short)dataRow["RES_TYPE"];
		}
	}

	public Guid GetEntityGuidByEmail(string email)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ResUid", null, DbType.Guid, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_CommandLine_GetEntityGuidByEmail", DAL.SubDal.CreateStoredProcedureParameter("@Email", email, DbType.String, ParameterDirection.Input), sqlParameter);
		if (sqlParameter.Value != DBNull.Value)
		{
			return (Guid)sqlParameter.Value;
		}
		return Guid.Empty;
	}

	public Guid GetCategoryGuidByCategoryName(string categoryName)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@CategoryUid", null, DbType.Guid, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_CommandLine_GetCategoryGuidByCategoryName", DAL.SubDal.CreateStoredProcedureParameter("@CategoryName", categoryName, DbType.String, ParameterDirection.Input), sqlParameter);
		if (sqlParameter.Value != DBNull.Value)
		{
			return (Guid)sqlParameter.Value;
		}
		return Guid.Empty;
	}

	public Guid GetGroupGuidByGroupName(string groupName)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@GroupUid", null, DbType.Guid, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_CommandLine_GetGroupGuidByGroupName", DAL.SubDal.CreateStoredProcedureParameter("@GroupName", groupName, DbType.String, ParameterDirection.Input), sqlParameter);
		if (sqlParameter.Value != DBNull.Value)
		{
			return (Guid)sqlParameter.Value;
		}
		return Guid.Empty;
	}

	public Guid GetSecurityTemplateGuidBySecurityTemplateName(string securityTemplateName)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@SecurityTemplateUid", null, DbType.Guid, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_CommandLine_GetSecurityTemplateGuidBySecurityTemplateName", DAL.SubDal.CreateStoredProcedureParameter("@SecurityTemplateName", securityTemplateName, DbType.String, ParameterDirection.Input), sqlParameter);
		if (sqlParameter.Value != DBNull.Value)
		{
			return (Guid)sqlParameter.Value;
		}
		return Guid.Empty;
	}

	public Guid GetProjectGuidByProjectName(string projectName)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUid", null, DbType.Guid, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_CommandLine_GetProjectGuidByProjectName", DAL.SubDal.CreateStoredProcedureParameter("@ProjectName", projectName, DbType.String, ParameterDirection.Input), sqlParameter);
		if (sqlParameter.Value != DBNull.Value)
		{
			return (Guid)sqlParameter.Value;
		}
		return Guid.Empty;
	}

	public Guid GetViewGuidByViewName(string viewName)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ViewUid", null, DbType.Guid, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_CommandLine_GetViewGuidByViewName", DAL.SubDal.CreateStoredProcedureParameter("@ViewName", viewName, DbType.String, ParameterDirection.Input), sqlParameter);
		if (sqlParameter.Value != DBNull.Value)
		{
			return (Guid)sqlParameter.Value;
		}
		return Guid.Empty;
	}

	public bool ReadActualsProtected()
	{
		ReadOnlyServerSettings readOnlyWebAdminSettings = GetReadOnlyWebAdminSettings();
		return readOnlyWebAdminSettings.GetValue<byte>("WADMIN_PROTECT_ACTUALS") != 0;
	}

	public DataTable ReadConflictingProjects(string CheckCurrency)
	{
		DataSet dataSet = new DataSet();
		dataSet.Locale = CultureInfo.CurrentCulture;
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@CheckCurrency", CheckCurrency, DbType.StringFixedLength, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[1] { "MSP_WEB_CONFLICTS" }, "MSP_ADMIN_GetConflictingProjects", sqlParameter);
		return dataSet.Tables["MSP_WEB_CONFLICTS"];
	}

	public bool GetSingleCurrencyEnforced()
	{
		ReadOnlyServerSettings readOnlyWebAdminSettings = GetReadOnlyWebAdminSettings();
		return readOnlyWebAdminSettings.GetValue<byte>("WADMIN_ENFORCE_CURRENCY") != 0;
	}

	public void SetSingleCurrencyEnforced(bool currencyEnforced)
	{
		UpdateSelectedWebAdminSettings(new Dictionary<string, object> { { "WADMIN_ENFORCE_CURRENCY", currencyEnforced } });
	}

	public string GetServerCurrency()
	{
		ReadOnlyServerSettings readOnlyWebAdminSettings = GetReadOnlyWebAdminSettings();
		return readOnlyWebAdminSettings.GetValue<string>("WADMIN_SERVER_CURRENCY");
	}

	internal int GetMaxSqlBatchSize()
	{
		ReadOnlyServerSettings readOnlyWebAdminSettings = GetReadOnlyWebAdminSettings();
		return readOnlyWebAdminSettings.GetValue<int>("WADMIN_MAX_SQL_BATCH_SIZE");
	}

	internal int GetMaxSSPBatchSize()
	{
		ReadOnlyServerSettings readOnlyWebAdminSettings = GetReadOnlyWebAdminSettings();
		return readOnlyWebAdminSettings.GetValue<int>("WADMIN_MAX_SSP_BATCH_SIZE");
	}

	internal bool GetServerDefaultTaskMode()
	{
		ReadOnlyServerSettings readOnlyWebAdminSettings = GetReadOnlyWebAdminSettings();
		return readOnlyWebAdminSettings.GetValue<bool>("WADMIN_SERVER_DEFAULT_TASK_MODE");
	}

	public int GetDatabaseTimeout(DatabaseTimeoutType timeoutType)
	{
		if (timeoutType == DatabaseTimeoutType.Core)
		{
			ReadOnlyServerSettings readOnlyWebAdminSettings = GetReadOnlyWebAdminSettings();
			return readOnlyWebAdminSettings.GetValue<int>("WADMIN_CORE_SQL_TIMEOUT");
		}
		throw new ArgumentOutOfRangeException("timeoutType");
	}

	public void SetDatabaseTimeout(DatabaseTimeoutType timeoutType, int timeout)
	{
		if (timeoutType == DatabaseTimeoutType.Core)
		{
			UpdateSelectedWebAdminSettings(new Dictionary<string, object> { { "WADMIN_CORE_SQL_TIMEOUT", timeout } });
		}
	}

	public bool GetCacheEnabledState(CacheType cacheType)
	{
		if (cacheType == CacheType.Database)
		{
			ReadOnlyServerSettings readOnlyWebAdminSettings = GetReadOnlyWebAdminSettings();
			return readOnlyWebAdminSettings.GetValue<bool>("WADMIN_DATABASE_CACHE_ENABLED");
		}
		throw new ArgumentOutOfRangeException("cacheType");
	}

	public void SetCacheEnabledState(CacheType cacheType, bool state)
	{
		if (cacheType == CacheType.Database)
		{
			UpdateSelectedWebAdminSettings(new Dictionary<string, object> { { "WADMIN_DATABASE_CACHE_ENABLED", state } });
		}
	}

	internal string GetProjectProfessionalMinimumBuildNumbers()
	{
		ReadOnlyServerSettings readOnlyWebAdminSettings = GetReadOnlyWebAdminSettings();
		return readOnlyWebAdminSettings.GetValue<string>("WADMIN_MIN_WINPROJ_BUILD_NUMBERS");
	}

	internal void SetProjectProfessionalMinimumBuildNumbers(string versions)
	{
		if (string.IsNullOrEmpty(versions))
		{
			throw new ArgumentNullException(versions);
		}
		UpdateSelectedWebAdminSettings(new Dictionary<string, object> { { "WADMIN_MIN_WINPROJ_BUILD_NUMBERS", versions } });
	}

	internal DataSet PSPermSyncGetSyncConfigurations()
	{
		WebAdminDataSet.WebAdminDataTable webAdminDataTable = ReadWebAdminSettings();
		DataSet dataSet = new DataSet();
		dataSet.Locale = CultureInfo.InvariantCulture;
		DataSet dataSet2 = dataSet;
		DataTable dataTable = dataSet2.Tables.Add();
		dataTable.Columns.Add("WADMIN_FULL_SYNC_THRESHOLD", typeof(int));
		dataTable.Columns.Add("WADMIN_OFF_PEAK_SYNC_THRESHOLD", typeof(int));
		dataTable.Columns.Add("WADMIN_DISABLED_SYNC_THRESHOLD", typeof(int));
		dataTable.Columns.Add("WADMIN_USER_SYNC_SETTING", typeof(short));
		dataTable.Columns.Add("WADMIN_PSMODE_OFF_PEAK_SYNC_JOB_UID", typeof(Guid)).AllowDBNull = true;
		DataRow dataRow = dataTable.NewRow();
		dataRow["WADMIN_FULL_SYNC_THRESHOLD"] = webAdminDataTable[0]["WADMIN_FULL_SYNC_THRESHOLD"];
		dataRow["WADMIN_OFF_PEAK_SYNC_THRESHOLD"] = webAdminDataTable[0]["WADMIN_OFF_PEAK_SYNC_THRESHOLD"];
		dataRow["WADMIN_DISABLED_SYNC_THRESHOLD"] = webAdminDataTable[0]["WADMIN_DISABLED_SYNC_THRESHOLD"];
		dataRow["WADMIN_USER_SYNC_SETTING"] = webAdminDataTable[0]["WADMIN_USER_SYNC_SETTING"];
		dataRow["WADMIN_PSMODE_OFF_PEAK_SYNC_JOB_UID"] = webAdminDataTable[0]["WADMIN_PSMODE_OFF_PEAK_SYNC_JOB_UID"];
		dataTable.Rows.Add(dataRow);
		dataSet2.AcceptChanges();
		return dataSet2;
	}
}
