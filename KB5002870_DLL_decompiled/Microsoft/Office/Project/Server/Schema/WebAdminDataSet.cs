using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Runtime.Serialization;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.Schema;

[DesignerCategory("code")]
[HelpKeyword("vs.data.DataSet")]
[Serializable]
[ToolboxItem(true)]
[XmlRoot("WebAdminDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class WebAdminDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void WebAdminRowChangeEventHandler(object sender, WebAdminRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class WebAdminDataTable : DataTable, IEnumerable
	{
		private DataColumn columnWADMIN_UIDFAKE;

		private DataColumn columnWADMIN_AUTHENTICATION_TYPE;

		private DataColumn columnWADMIN_NEW_ACCOUNT_PRIVILEGE;

		private DataColumn columnWADMIN_IS_DELEGATION_ALLOWED;

		private DataColumn columnWADMIN_AUTH_REQUIRED_FOR_PUBLISH;

		private DataColumn columnWADMIN_WEEK_STARTS_ON;

		private DataColumn columnWADMIN_MIN_PASSWORD_LENGTH;

		private DataColumn columnWADMIN_NTFY_FROM_EMAIL;

		private DataColumn columnWADMIN_NTFY_EMAIL_TRAILER;

		private DataColumn columnWADMIN_ORG_EMAIL_ADDRESS;

		private DataColumn columnWADMIN_EMAIL_CHARSET;

		private DataColumn columnWADMIN_DEFAULT_LANGUAGE;

		private DataColumn columnWADMIN_DEFAULT_TRACKING_METHOD;

		private DataColumn columnWADMIN_CAN_PUBLISH_CONSOLIDATED_PROJECTS;

		private DataColumn columnWADMIN_IS_TRACKING_METHOD_LOCKED;

		private DataColumn columnWADMIN_TRANS_HISTORY_DAYS;

		private DataColumn columnWADMIN_TIMESHEET_SPAN;

		private DataColumn columnWADMIN_WEEKLY_TIMESHEET_NUM_WEEKS;

		private DataColumn columnWADMIN_MONTHLY_REPORTS_PER_MONTH;

		private DataColumn columnWADMIN_MONTHLY_1PRD_1ST_START;

		private DataColumn columnWADMIN_MONTHLY_2PRDS_1ST_START;

		private DataColumn columnWADMIN_MONTHLY_2PRDS_1ST_END;

		private DataColumn columnWADMIN_MONTHLY_3PRDS_1ST_START;

		private DataColumn columnWADMIN_MONTHLY_3PRDS_1ST_END;

		private DataColumn columnWADMIN_MONTHLY_3PRDS_2ND_END;

		private DataColumn columnWADMIN_MAX_HOUR_PER_DAY;

		private DataColumn columnWADMIN_LOOKAHEAD;

		private DataColumn columnWADMIN_TIMEPERIOD_GRANULARITY;

		private DataColumn columnWADMIN_LICENSES;

		private DataColumn columnWADMIN_AUTO_CREATE_SUBWEBS;

		private DataColumn columnWADMIN_AUTO_ADD_USER_TO_SUBWEB;

		private DataColumn columnWADMIN_CURRENT_STS_SERVER_UID;

		private DataColumn columnWADMIN_DEFAULT_SITE_COLLECTION;

		private DataColumn columnWADMIN_ENABLE_ENTERPRISE;

		private DataColumn columnWADMIN_DISPLAY_MASTER_IN_ENTERPRISE;

		private DataColumn columnWADMIN_ALLOW_LOCAL_BASE_CALS_IN_ENTERPRISE;

		private DataColumn columnWADMIN_SERVER_CURRENCY;

		private DataColumn columnWADMIN_ENFORCE_CURRENCY;

		private DataColumn columnWADMIN_LAST_STS_ADMIN_SYNCH_TIME;

		private DataColumn columnWADMIN_SMTP_SERVER_NAME;

		private DataColumn columnWADMIN_SMTP_SERVER_PORT;

		private DataColumn columnWADMIN_INTRANET_SERVER_URL;

		private DataColumn columnWADMIN_EXTRANET_SERVER_URL;

		private DataColumn columnWADMIN_ONLY_PRO_PUBLISH;

		private DataColumn columnWADMIN_PROTECT_ACTUALS;

		private DataColumn columnWADMIN_STS_TEMPLATE_LCID;

		private DataColumn columnWADMIN_STS_TEMPLATE_ID;

		private DataColumn columnWADMIN_STS_PRIMARY_OWNER_EMAIL;

		private DataColumn columnWADMIN_BUILD_TEAM_BY_RBS;

		private DataColumn columnWADMIN_IS_HOSTED_ORG;

		private DataColumn columnWADMIN_USE_BASELINE_SUMMARY_DATA;

		private DataColumn columnWADMIN_PROJECT_BUILD;

		private DataColumn columnWADMIN_TS_MODE_ENUM;

		private DataColumn columnWADMIN_TS_IS_UNVERS_TASK_ALLOWED;

		private DataColumn columnWADMIN_TS_PROJECT_MANAGER_COORDINATION;

		private DataColumn columnWADMIN_TS_PROJECT_MANAGER_APPROVAL;

		private DataColumn columnWADMIN_TS_MAXIMUM_LINE_ITEMS;

		private DataColumn columnWADMIN_TS_IS_AUDIT_ENABLED;

		private DataColumn columnWADMIN_TS_IS_FUTURE_REP_ALLOWED;

		private DataColumn columnWADMIN_TS_FIXED_APPROVAL_ROUTING;

		private DataColumn columnWADMIN_TS_TIED_MODE;

		private DataColumn columnWADMIN_TS_MIN_HR_PER_TS;

		private DataColumn columnWADMIN_TS_MAX_HR_PER_TS;

		private DataColumn columnWADMIN_TS_MAX_HR_PER_DAY;

		private DataColumn columnWADMIN_TS_HOURS_PER_DAY;

		private DataColumn columnWADMIN_TS_HOURS_PER_WEEK;

		private DataColumn columnWADMIN_TS_DEF_DISPLAY_ENUM;

		private DataColumn columnWADMIN_TS_OUTLOOK_DISPLAY_ENUM;

		private DataColumn columnWADMIN_TS_CREATE_MODE_ENUM;

		private DataColumn columnWADMIN_TS_REPORT_UNIT_ENUM;

		private DataColumn columnWADMIN_WEEK_START_ON_ENUM;

		private DataColumn columnWADMIN_STAT_MAX_HR_PER_DAY;

		private DataColumn columnWADMIN_STAT_MAX_HR_PER_TASK;

		private DataColumn columnWADMIN_STAT_LOOK_AHEAD;

		private DataColumn columnWADMIN_STAT_LOOK_AHEAD_PERIODS;

		private DataColumn columnWADMIN_STAT_REP_SCHED_ENUM;

		private DataColumn columnWADMIN_STAT_SPAN_MODE_ENUM;

		private DataColumn columnWADMIN_TS_DEF_ENTRY_MODE_ENUM;

		private DataColumn columnWADMIN_STAT_PROT_ACT;

		private DataColumn columnWADMIN_STAT_PERIOD_TYPE;

		private DataColumn columnWADMIN_STAT_ENABLE_DOWNLOAD;

		private DataColumn columnWADMIN_STAT_NUM_WK_SPANNED;

		private DataColumn columnWADMIN_STAT_NUM_UPDATES_PER_MONTH;

		private DataColumn columnWADMIN_STAT_1PRD_1ST_START;

		private DataColumn columnWADMIN_STAT_2PRD_1ST_START;

		private DataColumn columnWADMIN_STAT_2PRD_1ST_END;

		private DataColumn columnWADMIN_STAT_3PRD_1ST_START;

		private DataColumn columnWADMIN_STAT_3PRD_1ST_END;

		private DataColumn columnWADMIN_STAT_3PRD_2ND_END;

		private DataColumn columnWADMIN_LIST_SEPARATOR;

		private DataColumn columnWADMIN_ACTIVE_CACHE_DIR;

		private DataColumn columnWADMIN_ACTIVE_CACHE_MAX_SIZE_MB;

		private DataColumn columnWADMIN_RES_SCHEDULED_TIME;

		private DataColumn columnWADMIN_RESPLAN_FTE;

		private DataColumn columnWADMIN_RESOURCE_CAPACITY_MONTHS_BEHIND;

		private DataColumn columnWADMIN_RESOURCE_CAPACITY_MONTHS_AHEAD;

		private DataColumn columnWADMIN_RESOURCE_CAPACITY_JOB_UID;

		private DataColumn columnWADMIN_REMINDER_TIMER_JOB_UID;

		private DataColumn columnWADMIN_USE_PROJECT_STATE;

		private DataColumn columnWADMIN_SHOW_WSS_NAV_LINKS;

		private DataColumn columnWADMIN_ALWAYS_EXPAND_NAV_LINKS;

		private DataColumn columnWADMIN_WORKFLOW_PROXY_ACCT;

		private DataColumn columnWADMIN_WORKFLOW_PROXY_UID;

		private DataColumn columnWADMIN_WORKFLOW_PROXY_WINDOWS;

		private DataColumn columnWADMIN_WORKFLOW_PROXY_MOD_BY;

		private DataColumn columnWADMIN_WORKFLOW_PROXY_MOD_DATE;

		private DataColumn columnCREATED_DATE;

		private DataColumn columnMOD_DATE;

		private DataColumn columnCREATED_REV_COUNTER;

		private DataColumn columnMOD_REV_COUNTER;

		private DataColumn columnWADMIN_SERVER_FLAGS;

		private DataColumn columnWADMIN_MIN_WINPROJ_BUILD_NUMBERS;

		private DataColumn columnWADMIN_EXCHANGE_INTEGRATION_ENABLED;

		private DataColumn columnWADMIN_EXCHANGE_URL_REFRESH_JOB_UID;

		private DataColumn columnWADMIN_EXCHANGE_SUBSCRIPTION_REFRESH_JOB_UID;

		private DataColumn columnWADMIN_EXCHANGE_CALENDAR_OOF_SYNC_JOB_UID;

		private DataColumn columnWADMIN_PUBLISH_MANUAL_TASKS;

		private DataColumn columnWADMIN_SERVER_DEFAULT_TASK_MODE;

		private DataColumn columnWADMIN_LOCK_PRO_DEFAULT_TASK_MODE;

		private DataColumn columnWADMIN_TS_ALLOW_PROJECT_LEVEL;

		private DataColumn columnWADMIN_EXCHANGE_OOF_INTEGRATION_ENABLED;

		private DataColumn columnWADMIN_OFF_PEAK_SYNC_THRESHOLD;

		private DataColumn columnWADMIN_DISABLED_SYNC_THRESHOLD;

		private DataColumn columnWADMIN_PSMODE_OFF_PEAK_SYNC_JOB_UID;

		private DataColumn columnWADMIN_STAT_IMPORT_LINE_CLASSES;

		private DataColumn columnWADMIN_DATABASE_CACHE_ENABLED;

		private DataColumn columnWADMIN_WSS_PWA_ADMIN_ROLE_ID;

		private DataColumn columnWADMIN_WSS_PWA_PROJECT_MANAGER_ROLE_ID;

		private DataColumn columnWADMIN_WSS_PWA_TEAM_MEMBER_ROLE_ID;

		private DataColumn columnWADMIN_WSS_PWA_READER_ROLE_ID;

		private DataColumn columnWADMIN_STAT_ALLOW_FREEFORM_PERIODS;

		private DataColumn columnWADMIN_STAT_TIMESHEET_TIED;

		private DataColumn columnWADMIN_PROJECT_READ_LOCK_TIMEOUT_MILLIS;

		private DataColumn columnWADMIN_PROJECT_WRITE_LOCK_TIMEOUT_MILLIS;

		private DataColumn columnWADMIN_MAX_SQL_BATCH_SIZE;

		private DataColumn columnWADMIN_CORE_SQL_TIMEOUT;

		private DataColumn columnWADMIN_MAX_SSP_BATCH_SIZE;

		private DataColumn columnWADMIN_USER_SYNC_SETTING;

		private DataColumn columnWADMIN_AD_SYNC_REPLACE_CHAR;

		private DataColumn columnWADMIN_SQL_BATCHING_ENABLED;

		private DataColumn columnWADMIN_SQL_BATCHING_BUFFER_SIZE;

		private DataColumn columnWADMIN_WSS_RESTRICT_WORKSPACE_CREATION;

		private DataColumn columnWADMIN_FULL_SYNC_THRESHOLD;

		private DataColumn columnTIMESHEET_CURRENT_VIEWSET_UID;

		private DataColumn columnWADMIN_PERMISSION_MODE;

		private DataColumn columnWADMIN_SPPERMMODE_LAST_SYNC;

		private DataColumn columnWADMIN_SITEMAP_CACHE_VERSION;

		private DataColumn columnWADMIN_GROUPINGGANTT_CACHE_VERSION;

		private DataColumn columnWADMIN_IS_PSPERMMODE_OFFPEAK_SYNC_ENABLED;

		private DataColumn columnWADMIN_SETTINGS_VERSION;

		private DataColumn columnWADMIN_IS_UPDATING;

		private DataColumn columnWADMIN_PROVISIONING_RESULT;

		private DataColumn columnWADMIN_LOGICAL_READONLY;

		private DataColumn columnWADMIN_OVER_QUOTA;

		private DataColumn columnWADMIN_IS_DELETED;

		private DataColumn columnWADMIN_SYNC_TASKS_TO_TASKLIST;

		private DataColumn columnWADMIN_USE_ENGAGEMENTS;

		private DataColumn columnWADMIN_IS_NOTIFICATION_ENABLED;

		private DataColumn columnWADMIN_TEAMTASK_MULTIASSIGN;

		private DataColumn columnWADMIN_AUTOPUBLISH;

		private DataColumn columnWADMIN_REPORTING_TP_SYNCMODE;

		private DataColumn columnWADMIN_IS_LICENSE_SUSPENDED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_UIDFAKEColumn => columnWADMIN_UIDFAKE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_AUTHENTICATION_TYPEColumn => columnWADMIN_AUTHENTICATION_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_NEW_ACCOUNT_PRIVILEGEColumn => columnWADMIN_NEW_ACCOUNT_PRIVILEGE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_IS_DELEGATION_ALLOWEDColumn => columnWADMIN_IS_DELEGATION_ALLOWED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_AUTH_REQUIRED_FOR_PUBLISHColumn => columnWADMIN_AUTH_REQUIRED_FOR_PUBLISH;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_WEEK_STARTS_ONColumn => columnWADMIN_WEEK_STARTS_ON;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_MIN_PASSWORD_LENGTHColumn => columnWADMIN_MIN_PASSWORD_LENGTH;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_NTFY_FROM_EMAILColumn => columnWADMIN_NTFY_FROM_EMAIL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_NTFY_EMAIL_TRAILERColumn => columnWADMIN_NTFY_EMAIL_TRAILER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_ORG_EMAIL_ADDRESSColumn => columnWADMIN_ORG_EMAIL_ADDRESS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_EMAIL_CHARSETColumn => columnWADMIN_EMAIL_CHARSET;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_DEFAULT_LANGUAGEColumn => columnWADMIN_DEFAULT_LANGUAGE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_DEFAULT_TRACKING_METHODColumn => columnWADMIN_DEFAULT_TRACKING_METHOD;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_CAN_PUBLISH_CONSOLIDATED_PROJECTSColumn => columnWADMIN_CAN_PUBLISH_CONSOLIDATED_PROJECTS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_IS_TRACKING_METHOD_LOCKEDColumn => columnWADMIN_IS_TRACKING_METHOD_LOCKED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_TRANS_HISTORY_DAYSColumn => columnWADMIN_TRANS_HISTORY_DAYS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_TIMESHEET_SPANColumn => columnWADMIN_TIMESHEET_SPAN;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_WEEKLY_TIMESHEET_NUM_WEEKSColumn => columnWADMIN_WEEKLY_TIMESHEET_NUM_WEEKS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_MONTHLY_REPORTS_PER_MONTHColumn => columnWADMIN_MONTHLY_REPORTS_PER_MONTH;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_MONTHLY_1PRD_1ST_STARTColumn => columnWADMIN_MONTHLY_1PRD_1ST_START;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_MONTHLY_2PRDS_1ST_STARTColumn => columnWADMIN_MONTHLY_2PRDS_1ST_START;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_MONTHLY_2PRDS_1ST_ENDColumn => columnWADMIN_MONTHLY_2PRDS_1ST_END;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_MONTHLY_3PRDS_1ST_STARTColumn => columnWADMIN_MONTHLY_3PRDS_1ST_START;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_MONTHLY_3PRDS_1ST_ENDColumn => columnWADMIN_MONTHLY_3PRDS_1ST_END;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_MONTHLY_3PRDS_2ND_ENDColumn => columnWADMIN_MONTHLY_3PRDS_2ND_END;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_MAX_HOUR_PER_DAYColumn => columnWADMIN_MAX_HOUR_PER_DAY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_LOOKAHEADColumn => columnWADMIN_LOOKAHEAD;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_TIMEPERIOD_GRANULARITYColumn => columnWADMIN_TIMEPERIOD_GRANULARITY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_LICENSESColumn => columnWADMIN_LICENSES;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_AUTO_CREATE_SUBWEBSColumn => columnWADMIN_AUTO_CREATE_SUBWEBS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_AUTO_ADD_USER_TO_SUBWEBColumn => columnWADMIN_AUTO_ADD_USER_TO_SUBWEB;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_CURRENT_STS_SERVER_UIDColumn => columnWADMIN_CURRENT_STS_SERVER_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_DEFAULT_SITE_COLLECTIONColumn => columnWADMIN_DEFAULT_SITE_COLLECTION;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_ENABLE_ENTERPRISEColumn => columnWADMIN_ENABLE_ENTERPRISE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_DISPLAY_MASTER_IN_ENTERPRISEColumn => columnWADMIN_DISPLAY_MASTER_IN_ENTERPRISE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_ALLOW_LOCAL_BASE_CALS_IN_ENTERPRISEColumn => columnWADMIN_ALLOW_LOCAL_BASE_CALS_IN_ENTERPRISE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_SERVER_CURRENCYColumn => columnWADMIN_SERVER_CURRENCY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_ENFORCE_CURRENCYColumn => columnWADMIN_ENFORCE_CURRENCY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_LAST_STS_ADMIN_SYNCH_TIMEColumn => columnWADMIN_LAST_STS_ADMIN_SYNCH_TIME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_SMTP_SERVER_NAMEColumn => columnWADMIN_SMTP_SERVER_NAME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_SMTP_SERVER_PORTColumn => columnWADMIN_SMTP_SERVER_PORT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_INTRANET_SERVER_URLColumn => columnWADMIN_INTRANET_SERVER_URL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_EXTRANET_SERVER_URLColumn => columnWADMIN_EXTRANET_SERVER_URL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_ONLY_PRO_PUBLISHColumn => columnWADMIN_ONLY_PRO_PUBLISH;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_PROTECT_ACTUALSColumn => columnWADMIN_PROTECT_ACTUALS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_STS_TEMPLATE_LCIDColumn => columnWADMIN_STS_TEMPLATE_LCID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_STS_TEMPLATE_IDColumn => columnWADMIN_STS_TEMPLATE_ID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_STS_PRIMARY_OWNER_EMAILColumn => columnWADMIN_STS_PRIMARY_OWNER_EMAIL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_BUILD_TEAM_BY_RBSColumn => columnWADMIN_BUILD_TEAM_BY_RBS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_IS_HOSTED_ORGColumn => columnWADMIN_IS_HOSTED_ORG;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_USE_BASELINE_SUMMARY_DATAColumn => columnWADMIN_USE_BASELINE_SUMMARY_DATA;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_PROJECT_BUILDColumn => columnWADMIN_PROJECT_BUILD;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_TS_MODE_ENUMColumn => columnWADMIN_TS_MODE_ENUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_TS_IS_UNVERS_TASK_ALLOWEDColumn => columnWADMIN_TS_IS_UNVERS_TASK_ALLOWED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_TS_PROJECT_MANAGER_COORDINATIONColumn => columnWADMIN_TS_PROJECT_MANAGER_COORDINATION;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_TS_PROJECT_MANAGER_APPROVALColumn => columnWADMIN_TS_PROJECT_MANAGER_APPROVAL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_TS_MAXIMUM_LINE_ITEMSColumn => columnWADMIN_TS_MAXIMUM_LINE_ITEMS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_TS_IS_AUDIT_ENABLEDColumn => columnWADMIN_TS_IS_AUDIT_ENABLED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_TS_IS_FUTURE_REP_ALLOWEDColumn => columnWADMIN_TS_IS_FUTURE_REP_ALLOWED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_TS_FIXED_APPROVAL_ROUTINGColumn => columnWADMIN_TS_FIXED_APPROVAL_ROUTING;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_TS_TIED_MODEColumn => columnWADMIN_TS_TIED_MODE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_TS_MIN_HR_PER_TSColumn => columnWADMIN_TS_MIN_HR_PER_TS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_TS_MAX_HR_PER_TSColumn => columnWADMIN_TS_MAX_HR_PER_TS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_TS_MAX_HR_PER_DAYColumn => columnWADMIN_TS_MAX_HR_PER_DAY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_TS_HOURS_PER_DAYColumn => columnWADMIN_TS_HOURS_PER_DAY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_TS_HOURS_PER_WEEKColumn => columnWADMIN_TS_HOURS_PER_WEEK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_TS_DEF_DISPLAY_ENUMColumn => columnWADMIN_TS_DEF_DISPLAY_ENUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_TS_OUTLOOK_DISPLAY_ENUMColumn => columnWADMIN_TS_OUTLOOK_DISPLAY_ENUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_TS_CREATE_MODE_ENUMColumn => columnWADMIN_TS_CREATE_MODE_ENUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_TS_REPORT_UNIT_ENUMColumn => columnWADMIN_TS_REPORT_UNIT_ENUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_WEEK_START_ON_ENUMColumn => columnWADMIN_WEEK_START_ON_ENUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_STAT_MAX_HR_PER_DAYColumn => columnWADMIN_STAT_MAX_HR_PER_DAY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_STAT_MAX_HR_PER_TASKColumn => columnWADMIN_STAT_MAX_HR_PER_TASK;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_STAT_LOOK_AHEADColumn => columnWADMIN_STAT_LOOK_AHEAD;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_STAT_LOOK_AHEAD_PERIODSColumn => columnWADMIN_STAT_LOOK_AHEAD_PERIODS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_STAT_REP_SCHED_ENUMColumn => columnWADMIN_STAT_REP_SCHED_ENUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_STAT_SPAN_MODE_ENUMColumn => columnWADMIN_STAT_SPAN_MODE_ENUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_TS_DEF_ENTRY_MODE_ENUMColumn => columnWADMIN_TS_DEF_ENTRY_MODE_ENUM;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_STAT_PROT_ACTColumn => columnWADMIN_STAT_PROT_ACT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_STAT_PERIOD_TYPEColumn => columnWADMIN_STAT_PERIOD_TYPE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_STAT_ENABLE_DOWNLOADColumn => columnWADMIN_STAT_ENABLE_DOWNLOAD;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_STAT_NUM_WK_SPANNEDColumn => columnWADMIN_STAT_NUM_WK_SPANNED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_STAT_NUM_UPDATES_PER_MONTHColumn => columnWADMIN_STAT_NUM_UPDATES_PER_MONTH;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_STAT_1PRD_1ST_STARTColumn => columnWADMIN_STAT_1PRD_1ST_START;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_STAT_2PRD_1ST_STARTColumn => columnWADMIN_STAT_2PRD_1ST_START;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_STAT_2PRD_1ST_ENDColumn => columnWADMIN_STAT_2PRD_1ST_END;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_STAT_3PRD_1ST_STARTColumn => columnWADMIN_STAT_3PRD_1ST_START;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_STAT_3PRD_1ST_ENDColumn => columnWADMIN_STAT_3PRD_1ST_END;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_STAT_3PRD_2ND_ENDColumn => columnWADMIN_STAT_3PRD_2ND_END;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_LIST_SEPARATORColumn => columnWADMIN_LIST_SEPARATOR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_ACTIVE_CACHE_DIRColumn => columnWADMIN_ACTIVE_CACHE_DIR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_ACTIVE_CACHE_MAX_SIZE_MBColumn => columnWADMIN_ACTIVE_CACHE_MAX_SIZE_MB;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_RES_SCHEDULED_TIMEColumn => columnWADMIN_RES_SCHEDULED_TIME;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_RESPLAN_FTEColumn => columnWADMIN_RESPLAN_FTE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_RESOURCE_CAPACITY_MONTHS_BEHINDColumn => columnWADMIN_RESOURCE_CAPACITY_MONTHS_BEHIND;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_RESOURCE_CAPACITY_MONTHS_AHEADColumn => columnWADMIN_RESOURCE_CAPACITY_MONTHS_AHEAD;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_RESOURCE_CAPACITY_JOB_UIDColumn => columnWADMIN_RESOURCE_CAPACITY_JOB_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_REMINDER_TIMER_JOB_UIDColumn => columnWADMIN_REMINDER_TIMER_JOB_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_USE_PROJECT_STATEColumn => columnWADMIN_USE_PROJECT_STATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_SHOW_WSS_NAV_LINKSColumn => columnWADMIN_SHOW_WSS_NAV_LINKS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_ALWAYS_EXPAND_NAV_LINKSColumn => columnWADMIN_ALWAYS_EXPAND_NAV_LINKS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_WORKFLOW_PROXY_ACCTColumn => columnWADMIN_WORKFLOW_PROXY_ACCT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_WORKFLOW_PROXY_UIDColumn => columnWADMIN_WORKFLOW_PROXY_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_WORKFLOW_PROXY_WINDOWSColumn => columnWADMIN_WORKFLOW_PROXY_WINDOWS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_WORKFLOW_PROXY_MOD_BYColumn => columnWADMIN_WORKFLOW_PROXY_MOD_BY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_WORKFLOW_PROXY_MOD_DATEColumn => columnWADMIN_WORKFLOW_PROXY_MOD_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CREATED_DATEColumn => columnCREATED_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MOD_DATEColumn => columnMOD_DATE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CREATED_REV_COUNTERColumn => columnCREATED_REV_COUNTER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MOD_REV_COUNTERColumn => columnMOD_REV_COUNTER;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_SERVER_FLAGSColumn => columnWADMIN_SERVER_FLAGS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_MIN_WINPROJ_BUILD_NUMBERSColumn => columnWADMIN_MIN_WINPROJ_BUILD_NUMBERS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_EXCHANGE_INTEGRATION_ENABLEDColumn => columnWADMIN_EXCHANGE_INTEGRATION_ENABLED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_EXCHANGE_URL_REFRESH_JOB_UIDColumn => columnWADMIN_EXCHANGE_URL_REFRESH_JOB_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_EXCHANGE_SUBSCRIPTION_REFRESH_JOB_UIDColumn => columnWADMIN_EXCHANGE_SUBSCRIPTION_REFRESH_JOB_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_EXCHANGE_CALENDAR_OOF_SYNC_JOB_UIDColumn => columnWADMIN_EXCHANGE_CALENDAR_OOF_SYNC_JOB_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_PUBLISH_MANUAL_TASKSColumn => columnWADMIN_PUBLISH_MANUAL_TASKS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_SERVER_DEFAULT_TASK_MODEColumn => columnWADMIN_SERVER_DEFAULT_TASK_MODE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_LOCK_PRO_DEFAULT_TASK_MODEColumn => columnWADMIN_LOCK_PRO_DEFAULT_TASK_MODE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_TS_ALLOW_PROJECT_LEVELColumn => columnWADMIN_TS_ALLOW_PROJECT_LEVEL;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_EXCHANGE_OOF_INTEGRATION_ENABLEDColumn => columnWADMIN_EXCHANGE_OOF_INTEGRATION_ENABLED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_OFF_PEAK_SYNC_THRESHOLDColumn => columnWADMIN_OFF_PEAK_SYNC_THRESHOLD;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_DISABLED_SYNC_THRESHOLDColumn => columnWADMIN_DISABLED_SYNC_THRESHOLD;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_PSMODE_OFF_PEAK_SYNC_JOB_UIDColumn => columnWADMIN_PSMODE_OFF_PEAK_SYNC_JOB_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_STAT_IMPORT_LINE_CLASSESColumn => columnWADMIN_STAT_IMPORT_LINE_CLASSES;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_DATABASE_CACHE_ENABLEDColumn => columnWADMIN_DATABASE_CACHE_ENABLED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_WSS_PWA_ADMIN_ROLE_IDColumn => columnWADMIN_WSS_PWA_ADMIN_ROLE_ID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_WSS_PWA_PROJECT_MANAGER_ROLE_IDColumn => columnWADMIN_WSS_PWA_PROJECT_MANAGER_ROLE_ID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_WSS_PWA_TEAM_MEMBER_ROLE_IDColumn => columnWADMIN_WSS_PWA_TEAM_MEMBER_ROLE_ID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_WSS_PWA_READER_ROLE_IDColumn => columnWADMIN_WSS_PWA_READER_ROLE_ID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_STAT_ALLOW_FREEFORM_PERIODSColumn => columnWADMIN_STAT_ALLOW_FREEFORM_PERIODS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_STAT_TIMESHEET_TIEDColumn => columnWADMIN_STAT_TIMESHEET_TIED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_PROJECT_READ_LOCK_TIMEOUT_MILLISColumn => columnWADMIN_PROJECT_READ_LOCK_TIMEOUT_MILLIS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_PROJECT_WRITE_LOCK_TIMEOUT_MILLISColumn => columnWADMIN_PROJECT_WRITE_LOCK_TIMEOUT_MILLIS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_MAX_SQL_BATCH_SIZEColumn => columnWADMIN_MAX_SQL_BATCH_SIZE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_CORE_SQL_TIMEOUTColumn => columnWADMIN_CORE_SQL_TIMEOUT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_MAX_SSP_BATCH_SIZEColumn => columnWADMIN_MAX_SSP_BATCH_SIZE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_USER_SYNC_SETTINGColumn => columnWADMIN_USER_SYNC_SETTING;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_AD_SYNC_REPLACE_CHARColumn => columnWADMIN_AD_SYNC_REPLACE_CHAR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_SQL_BATCHING_ENABLEDColumn => columnWADMIN_SQL_BATCHING_ENABLED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_SQL_BATCHING_BUFFER_SIZEColumn => columnWADMIN_SQL_BATCHING_BUFFER_SIZE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_WSS_RESTRICT_WORKSPACE_CREATIONColumn => columnWADMIN_WSS_RESTRICT_WORKSPACE_CREATION;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_FULL_SYNC_THRESHOLDColumn => columnWADMIN_FULL_SYNC_THRESHOLD;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TIMESHEET_CURRENT_VIEWSET_UIDColumn => columnTIMESHEET_CURRENT_VIEWSET_UID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_PERMISSION_MODEColumn => columnWADMIN_PERMISSION_MODE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_SPPERMMODE_LAST_SYNCColumn => columnWADMIN_SPPERMMODE_LAST_SYNC;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_SITEMAP_CACHE_VERSIONColumn => columnWADMIN_SITEMAP_CACHE_VERSION;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_GROUPINGGANTT_CACHE_VERSIONColumn => columnWADMIN_GROUPINGGANTT_CACHE_VERSION;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_IS_PSPERMMODE_OFFPEAK_SYNC_ENABLEDColumn => columnWADMIN_IS_PSPERMMODE_OFFPEAK_SYNC_ENABLED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_SETTINGS_VERSIONColumn => columnWADMIN_SETTINGS_VERSION;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_IS_UPDATINGColumn => columnWADMIN_IS_UPDATING;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_PROVISIONING_RESULTColumn => columnWADMIN_PROVISIONING_RESULT;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_LOGICAL_READONLYColumn => columnWADMIN_LOGICAL_READONLY;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_OVER_QUOTAColumn => columnWADMIN_OVER_QUOTA;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_IS_DELETEDColumn => columnWADMIN_IS_DELETED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_SYNC_TASKS_TO_TASKLISTColumn => columnWADMIN_SYNC_TASKS_TO_TASKLIST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_USE_ENGAGEMENTSColumn => columnWADMIN_USE_ENGAGEMENTS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_IS_NOTIFICATION_ENABLEDColumn => columnWADMIN_IS_NOTIFICATION_ENABLED;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_TEAMTASK_MULTIASSIGNColumn => columnWADMIN_TEAMTASK_MULTIASSIGN;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_AUTOPUBLISHColumn => columnWADMIN_AUTOPUBLISH;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_REPORTING_TP_SYNCMODEColumn => columnWADMIN_REPORTING_TP_SYNCMODE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn WADMIN_IS_LICENSE_SUSPENDEDColumn => columnWADMIN_IS_LICENSE_SUSPENDED;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WebAdminRow this[int index] => (WebAdminRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WebAdminRowChangeEventHandler WebAdminRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WebAdminRowChangeEventHandler WebAdminRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WebAdminRowChangeEventHandler WebAdminRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event WebAdminRowChangeEventHandler WebAdminRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WebAdminDataTable()
		{
			base.TableName = "WebAdmin";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal WebAdminDataTable(DataTable table)
		{
			base.TableName = table.TableName;
			if (table.CaseSensitive != table.DataSet.CaseSensitive)
			{
				base.CaseSensitive = table.CaseSensitive;
			}
			if (table.Locale.ToString() != table.DataSet.Locale.ToString())
			{
				base.Locale = table.Locale;
			}
			if (table.Namespace != table.DataSet.Namespace)
			{
				base.Namespace = table.Namespace;
			}
			base.Prefix = table.Prefix;
			base.MinimumCapacity = table.MinimumCapacity;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected WebAdminDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddWebAdminRow(WebAdminRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WebAdminRow AddWebAdminRow(Guid WADMIN_UIDFAKE, int WADMIN_AUTHENTICATION_TYPE, int WADMIN_NEW_ACCOUNT_PRIVILEGE, byte WADMIN_IS_DELEGATION_ALLOWED, byte WADMIN_AUTH_REQUIRED_FOR_PUBLISH, int WADMIN_WEEK_STARTS_ON, int WADMIN_MIN_PASSWORD_LENGTH, string WADMIN_NTFY_FROM_EMAIL, string WADMIN_NTFY_EMAIL_TRAILER, string WADMIN_ORG_EMAIL_ADDRESS, string WADMIN_EMAIL_CHARSET, int WADMIN_DEFAULT_LANGUAGE, int WADMIN_DEFAULT_TRACKING_METHOD, byte WADMIN_CAN_PUBLISH_CONSOLIDATED_PROJECTS, bool WADMIN_IS_TRACKING_METHOD_LOCKED, int WADMIN_TRANS_HISTORY_DAYS, byte WADMIN_TIMESHEET_SPAN, byte WADMIN_WEEKLY_TIMESHEET_NUM_WEEKS, byte WADMIN_MONTHLY_REPORTS_PER_MONTH, byte WADMIN_MONTHLY_1PRD_1ST_START, byte WADMIN_MONTHLY_2PRDS_1ST_START, byte WADMIN_MONTHLY_2PRDS_1ST_END, byte WADMIN_MONTHLY_3PRDS_1ST_START, byte WADMIN_MONTHLY_3PRDS_1ST_END, byte WADMIN_MONTHLY_3PRDS_2ND_END, decimal WADMIN_MAX_HOUR_PER_DAY, int WADMIN_LOOKAHEAD, byte WADMIN_TIMEPERIOD_GRANULARITY, int WADMIN_LICENSES, byte WADMIN_AUTO_CREATE_SUBWEBS, byte WADMIN_AUTO_ADD_USER_TO_SUBWEB, Guid WADMIN_CURRENT_STS_SERVER_UID, string WADMIN_DEFAULT_SITE_COLLECTION, byte WADMIN_ENABLE_ENTERPRISE, byte WADMIN_DISPLAY_MASTER_IN_ENTERPRISE, byte WADMIN_ALLOW_LOCAL_BASE_CALS_IN_ENTERPRISE, string WADMIN_SERVER_CURRENCY, byte WADMIN_ENFORCE_CURRENCY, DateTime WADMIN_LAST_STS_ADMIN_SYNCH_TIME, string WADMIN_SMTP_SERVER_NAME, int WADMIN_SMTP_SERVER_PORT, string WADMIN_INTRANET_SERVER_URL, string WADMIN_EXTRANET_SERVER_URL, byte WADMIN_ONLY_PRO_PUBLISH, byte WADMIN_PROTECT_ACTUALS, int WADMIN_STS_TEMPLATE_LCID, string WADMIN_STS_TEMPLATE_ID, string WADMIN_STS_PRIMARY_OWNER_EMAIL, byte WADMIN_BUILD_TEAM_BY_RBS, byte WADMIN_IS_HOSTED_ORG, byte WADMIN_USE_BASELINE_SUMMARY_DATA, string WADMIN_PROJECT_BUILD, byte WADMIN_TS_MODE_ENUM, bool WADMIN_TS_IS_UNVERS_TASK_ALLOWED, bool WADMIN_TS_PROJECT_MANAGER_COORDINATION, bool WADMIN_TS_PROJECT_MANAGER_APPROVAL, int WADMIN_TS_MAXIMUM_LINE_ITEMS, bool WADMIN_TS_IS_AUDIT_ENABLED, bool WADMIN_TS_IS_FUTURE_REP_ALLOWED, bool WADMIN_TS_FIXED_APPROVAL_ROUTING, bool WADMIN_TS_TIED_MODE, decimal WADMIN_TS_MIN_HR_PER_TS, decimal WADMIN_TS_MAX_HR_PER_TS, decimal WADMIN_TS_MAX_HR_PER_DAY, decimal WADMIN_TS_HOURS_PER_DAY, decimal WADMIN_TS_HOURS_PER_WEEK, byte WADMIN_TS_DEF_DISPLAY_ENUM, byte WADMIN_TS_OUTLOOK_DISPLAY_ENUM, byte WADMIN_TS_CREATE_MODE_ENUM, byte WADMIN_TS_REPORT_UNIT_ENUM, byte WADMIN_WEEK_START_ON_ENUM, decimal WADMIN_STAT_MAX_HR_PER_DAY, decimal WADMIN_STAT_MAX_HR_PER_TASK, int WADMIN_STAT_LOOK_AHEAD, int WADMIN_STAT_LOOK_AHEAD_PERIODS, byte WADMIN_STAT_REP_SCHED_ENUM, byte WADMIN_STAT_SPAN_MODE_ENUM, byte WADMIN_TS_DEF_ENTRY_MODE_ENUM, bool WADMIN_STAT_PROT_ACT, byte WADMIN_STAT_PERIOD_TYPE, bool WADMIN_STAT_ENABLE_DOWNLOAD, int WADMIN_STAT_NUM_WK_SPANNED, int WADMIN_STAT_NUM_UPDATES_PER_MONTH, int WADMIN_STAT_1PRD_1ST_START, int WADMIN_STAT_2PRD_1ST_START, int WADMIN_STAT_2PRD_1ST_END, int WADMIN_STAT_3PRD_1ST_START, int WADMIN_STAT_3PRD_1ST_END, int WADMIN_STAT_3PRD_2ND_END, string WADMIN_LIST_SEPARATOR, string WADMIN_ACTIVE_CACHE_DIR, int WADMIN_ACTIVE_CACHE_MAX_SIZE_MB, long WADMIN_RES_SCHEDULED_TIME, decimal WADMIN_RESPLAN_FTE, int WADMIN_RESOURCE_CAPACITY_MONTHS_BEHIND, int WADMIN_RESOURCE_CAPACITY_MONTHS_AHEAD, Guid WADMIN_RESOURCE_CAPACITY_JOB_UID, Guid WADMIN_REMINDER_TIMER_JOB_UID, bool WADMIN_USE_PROJECT_STATE, bool WADMIN_SHOW_WSS_NAV_LINKS, bool WADMIN_ALWAYS_EXPAND_NAV_LINKS, string WADMIN_WORKFLOW_PROXY_ACCT, Guid WADMIN_WORKFLOW_PROXY_UID, bool WADMIN_WORKFLOW_PROXY_WINDOWS, string WADMIN_WORKFLOW_PROXY_MOD_BY, DateTime WADMIN_WORKFLOW_PROXY_MOD_DATE, DateTime CREATED_DATE, DateTime MOD_DATE, int CREATED_REV_COUNTER, int MOD_REV_COUNTER, int WADMIN_SERVER_FLAGS, string WADMIN_MIN_WINPROJ_BUILD_NUMBERS, bool WADMIN_EXCHANGE_INTEGRATION_ENABLED, Guid WADMIN_EXCHANGE_URL_REFRESH_JOB_UID, Guid WADMIN_EXCHANGE_SUBSCRIPTION_REFRESH_JOB_UID, Guid WADMIN_EXCHANGE_CALENDAR_OOF_SYNC_JOB_UID, bool WADMIN_PUBLISH_MANUAL_TASKS, bool WADMIN_SERVER_DEFAULT_TASK_MODE, bool WADMIN_LOCK_PRO_DEFAULT_TASK_MODE, bool WADMIN_TS_ALLOW_PROJECT_LEVEL, bool WADMIN_EXCHANGE_OOF_INTEGRATION_ENABLED, int WADMIN_OFF_PEAK_SYNC_THRESHOLD, int WADMIN_DISABLED_SYNC_THRESHOLD, Guid WADMIN_PSMODE_OFF_PEAK_SYNC_JOB_UID, bool WADMIN_STAT_IMPORT_LINE_CLASSES, bool WADMIN_DATABASE_CACHE_ENABLED, int WADMIN_WSS_PWA_ADMIN_ROLE_ID, int WADMIN_WSS_PWA_PROJECT_MANAGER_ROLE_ID, int WADMIN_WSS_PWA_TEAM_MEMBER_ROLE_ID, int WADMIN_WSS_PWA_READER_ROLE_ID, bool WADMIN_STAT_ALLOW_FREEFORM_PERIODS, bool WADMIN_STAT_TIMESHEET_TIED, int WADMIN_PROJECT_READ_LOCK_TIMEOUT_MILLIS, int WADMIN_PROJECT_WRITE_LOCK_TIMEOUT_MILLIS, int WADMIN_MAX_SQL_BATCH_SIZE, int WADMIN_CORE_SQL_TIMEOUT, int WADMIN_MAX_SSP_BATCH_SIZE, short WADMIN_USER_SYNC_SETTING, string WADMIN_AD_SYNC_REPLACE_CHAR, int WADMIN_SQL_BATCHING_ENABLED, long WADMIN_SQL_BATCHING_BUFFER_SIZE, bool WADMIN_WSS_RESTRICT_WORKSPACE_CREATION, int WADMIN_FULL_SYNC_THRESHOLD, Guid TIMESHEET_CURRENT_VIEWSET_UID, int WADMIN_PERMISSION_MODE, string WADMIN_SPPERMMODE_LAST_SYNC, Guid WADMIN_SITEMAP_CACHE_VERSION, Guid WADMIN_GROUPINGGANTT_CACHE_VERSION, bool WADMIN_IS_PSPERMMODE_OFFPEAK_SYNC_ENABLED, Guid WADMIN_SETTINGS_VERSION, bool WADMIN_IS_UPDATING, int WADMIN_PROVISIONING_RESULT, bool WADMIN_LOGICAL_READONLY, bool WADMIN_OVER_QUOTA, bool WADMIN_IS_DELETED, byte WADMIN_SYNC_TASKS_TO_TASKLIST, bool WADMIN_USE_ENGAGEMENTS, bool WADMIN_IS_NOTIFICATION_ENABLED, bool WADMIN_TEAMTASK_MULTIASSIGN, bool WADMIN_AUTOPUBLISH, int WADMIN_REPORTING_TP_SYNCMODE, bool WADMIN_IS_LICENSE_SUSPENDED)
		{
			WebAdminRow webAdminRow = (WebAdminRow)NewRow();
			object[] itemArray = new object[162]
			{
				WADMIN_UIDFAKE, WADMIN_AUTHENTICATION_TYPE, WADMIN_NEW_ACCOUNT_PRIVILEGE, WADMIN_IS_DELEGATION_ALLOWED, WADMIN_AUTH_REQUIRED_FOR_PUBLISH, WADMIN_WEEK_STARTS_ON, WADMIN_MIN_PASSWORD_LENGTH, WADMIN_NTFY_FROM_EMAIL, WADMIN_NTFY_EMAIL_TRAILER, WADMIN_ORG_EMAIL_ADDRESS,
				WADMIN_EMAIL_CHARSET, WADMIN_DEFAULT_LANGUAGE, WADMIN_DEFAULT_TRACKING_METHOD, WADMIN_CAN_PUBLISH_CONSOLIDATED_PROJECTS, WADMIN_IS_TRACKING_METHOD_LOCKED, WADMIN_TRANS_HISTORY_DAYS, WADMIN_TIMESHEET_SPAN, WADMIN_WEEKLY_TIMESHEET_NUM_WEEKS, WADMIN_MONTHLY_REPORTS_PER_MONTH, WADMIN_MONTHLY_1PRD_1ST_START,
				WADMIN_MONTHLY_2PRDS_1ST_START, WADMIN_MONTHLY_2PRDS_1ST_END, WADMIN_MONTHLY_3PRDS_1ST_START, WADMIN_MONTHLY_3PRDS_1ST_END, WADMIN_MONTHLY_3PRDS_2ND_END, WADMIN_MAX_HOUR_PER_DAY, WADMIN_LOOKAHEAD, WADMIN_TIMEPERIOD_GRANULARITY, WADMIN_LICENSES, WADMIN_AUTO_CREATE_SUBWEBS,
				WADMIN_AUTO_ADD_USER_TO_SUBWEB, WADMIN_CURRENT_STS_SERVER_UID, WADMIN_DEFAULT_SITE_COLLECTION, WADMIN_ENABLE_ENTERPRISE, WADMIN_DISPLAY_MASTER_IN_ENTERPRISE, WADMIN_ALLOW_LOCAL_BASE_CALS_IN_ENTERPRISE, WADMIN_SERVER_CURRENCY, WADMIN_ENFORCE_CURRENCY, WADMIN_LAST_STS_ADMIN_SYNCH_TIME, WADMIN_SMTP_SERVER_NAME,
				WADMIN_SMTP_SERVER_PORT, WADMIN_INTRANET_SERVER_URL, WADMIN_EXTRANET_SERVER_URL, WADMIN_ONLY_PRO_PUBLISH, WADMIN_PROTECT_ACTUALS, WADMIN_STS_TEMPLATE_LCID, WADMIN_STS_TEMPLATE_ID, WADMIN_STS_PRIMARY_OWNER_EMAIL, WADMIN_BUILD_TEAM_BY_RBS, WADMIN_IS_HOSTED_ORG,
				WADMIN_USE_BASELINE_SUMMARY_DATA, WADMIN_PROJECT_BUILD, WADMIN_TS_MODE_ENUM, WADMIN_TS_IS_UNVERS_TASK_ALLOWED, WADMIN_TS_PROJECT_MANAGER_COORDINATION, WADMIN_TS_PROJECT_MANAGER_APPROVAL, WADMIN_TS_MAXIMUM_LINE_ITEMS, WADMIN_TS_IS_AUDIT_ENABLED, WADMIN_TS_IS_FUTURE_REP_ALLOWED, WADMIN_TS_FIXED_APPROVAL_ROUTING,
				WADMIN_TS_TIED_MODE, WADMIN_TS_MIN_HR_PER_TS, WADMIN_TS_MAX_HR_PER_TS, WADMIN_TS_MAX_HR_PER_DAY, WADMIN_TS_HOURS_PER_DAY, WADMIN_TS_HOURS_PER_WEEK, WADMIN_TS_DEF_DISPLAY_ENUM, WADMIN_TS_OUTLOOK_DISPLAY_ENUM, WADMIN_TS_CREATE_MODE_ENUM, WADMIN_TS_REPORT_UNIT_ENUM,
				WADMIN_WEEK_START_ON_ENUM, WADMIN_STAT_MAX_HR_PER_DAY, WADMIN_STAT_MAX_HR_PER_TASK, WADMIN_STAT_LOOK_AHEAD, WADMIN_STAT_LOOK_AHEAD_PERIODS, WADMIN_STAT_REP_SCHED_ENUM, WADMIN_STAT_SPAN_MODE_ENUM, WADMIN_TS_DEF_ENTRY_MODE_ENUM, WADMIN_STAT_PROT_ACT, WADMIN_STAT_PERIOD_TYPE,
				WADMIN_STAT_ENABLE_DOWNLOAD, WADMIN_STAT_NUM_WK_SPANNED, WADMIN_STAT_NUM_UPDATES_PER_MONTH, WADMIN_STAT_1PRD_1ST_START, WADMIN_STAT_2PRD_1ST_START, WADMIN_STAT_2PRD_1ST_END, WADMIN_STAT_3PRD_1ST_START, WADMIN_STAT_3PRD_1ST_END, WADMIN_STAT_3PRD_2ND_END, WADMIN_LIST_SEPARATOR,
				WADMIN_ACTIVE_CACHE_DIR, WADMIN_ACTIVE_CACHE_MAX_SIZE_MB, WADMIN_RES_SCHEDULED_TIME, WADMIN_RESPLAN_FTE, WADMIN_RESOURCE_CAPACITY_MONTHS_BEHIND, WADMIN_RESOURCE_CAPACITY_MONTHS_AHEAD, WADMIN_RESOURCE_CAPACITY_JOB_UID, WADMIN_REMINDER_TIMER_JOB_UID, WADMIN_USE_PROJECT_STATE, WADMIN_SHOW_WSS_NAV_LINKS,
				WADMIN_ALWAYS_EXPAND_NAV_LINKS, WADMIN_WORKFLOW_PROXY_ACCT, WADMIN_WORKFLOW_PROXY_UID, WADMIN_WORKFLOW_PROXY_WINDOWS, WADMIN_WORKFLOW_PROXY_MOD_BY, WADMIN_WORKFLOW_PROXY_MOD_DATE, CREATED_DATE, MOD_DATE, CREATED_REV_COUNTER, MOD_REV_COUNTER,
				WADMIN_SERVER_FLAGS, WADMIN_MIN_WINPROJ_BUILD_NUMBERS, WADMIN_EXCHANGE_INTEGRATION_ENABLED, WADMIN_EXCHANGE_URL_REFRESH_JOB_UID, WADMIN_EXCHANGE_SUBSCRIPTION_REFRESH_JOB_UID, WADMIN_EXCHANGE_CALENDAR_OOF_SYNC_JOB_UID, WADMIN_PUBLISH_MANUAL_TASKS, WADMIN_SERVER_DEFAULT_TASK_MODE, WADMIN_LOCK_PRO_DEFAULT_TASK_MODE, WADMIN_TS_ALLOW_PROJECT_LEVEL,
				WADMIN_EXCHANGE_OOF_INTEGRATION_ENABLED, WADMIN_OFF_PEAK_SYNC_THRESHOLD, WADMIN_DISABLED_SYNC_THRESHOLD, WADMIN_PSMODE_OFF_PEAK_SYNC_JOB_UID, WADMIN_STAT_IMPORT_LINE_CLASSES, WADMIN_DATABASE_CACHE_ENABLED, WADMIN_WSS_PWA_ADMIN_ROLE_ID, WADMIN_WSS_PWA_PROJECT_MANAGER_ROLE_ID, WADMIN_WSS_PWA_TEAM_MEMBER_ROLE_ID, WADMIN_WSS_PWA_READER_ROLE_ID,
				WADMIN_STAT_ALLOW_FREEFORM_PERIODS, WADMIN_STAT_TIMESHEET_TIED, WADMIN_PROJECT_READ_LOCK_TIMEOUT_MILLIS, WADMIN_PROJECT_WRITE_LOCK_TIMEOUT_MILLIS, WADMIN_MAX_SQL_BATCH_SIZE, WADMIN_CORE_SQL_TIMEOUT, WADMIN_MAX_SSP_BATCH_SIZE, WADMIN_USER_SYNC_SETTING, WADMIN_AD_SYNC_REPLACE_CHAR, WADMIN_SQL_BATCHING_ENABLED,
				WADMIN_SQL_BATCHING_BUFFER_SIZE, WADMIN_WSS_RESTRICT_WORKSPACE_CREATION, WADMIN_FULL_SYNC_THRESHOLD, TIMESHEET_CURRENT_VIEWSET_UID, WADMIN_PERMISSION_MODE, WADMIN_SPPERMMODE_LAST_SYNC, WADMIN_SITEMAP_CACHE_VERSION, WADMIN_GROUPINGGANTT_CACHE_VERSION, WADMIN_IS_PSPERMMODE_OFFPEAK_SYNC_ENABLED, WADMIN_SETTINGS_VERSION,
				WADMIN_IS_UPDATING, WADMIN_PROVISIONING_RESULT, WADMIN_LOGICAL_READONLY, WADMIN_OVER_QUOTA, WADMIN_IS_DELETED, WADMIN_SYNC_TASKS_TO_TASKLIST, WADMIN_USE_ENGAGEMENTS, WADMIN_IS_NOTIFICATION_ENABLED, WADMIN_TEAMTASK_MULTIASSIGN, WADMIN_AUTOPUBLISH,
				WADMIN_REPORTING_TP_SYNCMODE, WADMIN_IS_LICENSE_SUSPENDED
			};
			webAdminRow.ItemArray = itemArray;
			base.Rows.Add(webAdminRow);
			return webAdminRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WebAdminRow FindByWADMIN_UIDFAKE(Guid WADMIN_UIDFAKE)
		{
			return (WebAdminRow)base.Rows.Find(new object[1] { WADMIN_UIDFAKE });
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public virtual IEnumerator GetEnumerator()
		{
			return base.Rows.GetEnumerator();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public override DataTable Clone()
		{
			WebAdminDataTable webAdminDataTable = (WebAdminDataTable)base.Clone();
			webAdminDataTable.InitVars();
			return webAdminDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new WebAdminDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnWADMIN_UIDFAKE = base.Columns["WADMIN_UIDFAKE"];
			columnWADMIN_AUTHENTICATION_TYPE = base.Columns["WADMIN_AUTHENTICATION_TYPE"];
			columnWADMIN_NEW_ACCOUNT_PRIVILEGE = base.Columns["WADMIN_NEW_ACCOUNT_PRIVILEGE"];
			columnWADMIN_IS_DELEGATION_ALLOWED = base.Columns["WADMIN_IS_DELEGATION_ALLOWED"];
			columnWADMIN_AUTH_REQUIRED_FOR_PUBLISH = base.Columns["WADMIN_AUTH_REQUIRED_FOR_PUBLISH"];
			columnWADMIN_WEEK_STARTS_ON = base.Columns["WADMIN_WEEK_STARTS_ON"];
			columnWADMIN_MIN_PASSWORD_LENGTH = base.Columns["WADMIN_MIN_PASSWORD_LENGTH"];
			columnWADMIN_NTFY_FROM_EMAIL = base.Columns["WADMIN_NTFY_FROM_EMAIL"];
			columnWADMIN_NTFY_EMAIL_TRAILER = base.Columns["WADMIN_NTFY_EMAIL_TRAILER"];
			columnWADMIN_ORG_EMAIL_ADDRESS = base.Columns["WADMIN_ORG_EMAIL_ADDRESS"];
			columnWADMIN_EMAIL_CHARSET = base.Columns["WADMIN_EMAIL_CHARSET"];
			columnWADMIN_DEFAULT_LANGUAGE = base.Columns["WADMIN_DEFAULT_LANGUAGE"];
			columnWADMIN_DEFAULT_TRACKING_METHOD = base.Columns["WADMIN_DEFAULT_TRACKING_METHOD"];
			columnWADMIN_CAN_PUBLISH_CONSOLIDATED_PROJECTS = base.Columns["WADMIN_CAN_PUBLISH_CONSOLIDATED_PROJECTS"];
			columnWADMIN_IS_TRACKING_METHOD_LOCKED = base.Columns["WADMIN_IS_TRACKING_METHOD_LOCKED"];
			columnWADMIN_TRANS_HISTORY_DAYS = base.Columns["WADMIN_TRANS_HISTORY_DAYS"];
			columnWADMIN_TIMESHEET_SPAN = base.Columns["WADMIN_TIMESHEET_SPAN"];
			columnWADMIN_WEEKLY_TIMESHEET_NUM_WEEKS = base.Columns["WADMIN_WEEKLY_TIMESHEET_NUM_WEEKS"];
			columnWADMIN_MONTHLY_REPORTS_PER_MONTH = base.Columns["WADMIN_MONTHLY_REPORTS_PER_MONTH"];
			columnWADMIN_MONTHLY_1PRD_1ST_START = base.Columns["WADMIN_MONTHLY_1PRD_1ST_START"];
			columnWADMIN_MONTHLY_2PRDS_1ST_START = base.Columns["WADMIN_MONTHLY_2PRDS_1ST_START"];
			columnWADMIN_MONTHLY_2PRDS_1ST_END = base.Columns["WADMIN_MONTHLY_2PRDS_1ST_END"];
			columnWADMIN_MONTHLY_3PRDS_1ST_START = base.Columns["WADMIN_MONTHLY_3PRDS_1ST_START"];
			columnWADMIN_MONTHLY_3PRDS_1ST_END = base.Columns["WADMIN_MONTHLY_3PRDS_1ST_END"];
			columnWADMIN_MONTHLY_3PRDS_2ND_END = base.Columns["WADMIN_MONTHLY_3PRDS_2ND_END"];
			columnWADMIN_MAX_HOUR_PER_DAY = base.Columns["WADMIN_MAX_HOUR_PER_DAY"];
			columnWADMIN_LOOKAHEAD = base.Columns["WADMIN_LOOKAHEAD"];
			columnWADMIN_TIMEPERIOD_GRANULARITY = base.Columns["WADMIN_TIMEPERIOD_GRANULARITY"];
			columnWADMIN_LICENSES = base.Columns["WADMIN_LICENSES"];
			columnWADMIN_AUTO_CREATE_SUBWEBS = base.Columns["WADMIN_AUTO_CREATE_SUBWEBS"];
			columnWADMIN_AUTO_ADD_USER_TO_SUBWEB = base.Columns["WADMIN_AUTO_ADD_USER_TO_SUBWEB"];
			columnWADMIN_CURRENT_STS_SERVER_UID = base.Columns["WADMIN_CURRENT_STS_SERVER_UID"];
			columnWADMIN_DEFAULT_SITE_COLLECTION = base.Columns["WADMIN_DEFAULT_SITE_COLLECTION"];
			columnWADMIN_ENABLE_ENTERPRISE = base.Columns["WADMIN_ENABLE_ENTERPRISE"];
			columnWADMIN_DISPLAY_MASTER_IN_ENTERPRISE = base.Columns["WADMIN_DISPLAY_MASTER_IN_ENTERPRISE"];
			columnWADMIN_ALLOW_LOCAL_BASE_CALS_IN_ENTERPRISE = base.Columns["WADMIN_ALLOW_LOCAL_BASE_CALS_IN_ENTERPRISE"];
			columnWADMIN_SERVER_CURRENCY = base.Columns["WADMIN_SERVER_CURRENCY"];
			columnWADMIN_ENFORCE_CURRENCY = base.Columns["WADMIN_ENFORCE_CURRENCY"];
			columnWADMIN_LAST_STS_ADMIN_SYNCH_TIME = base.Columns["WADMIN_LAST_STS_ADMIN_SYNCH_TIME"];
			columnWADMIN_SMTP_SERVER_NAME = base.Columns["WADMIN_SMTP_SERVER_NAME"];
			columnWADMIN_SMTP_SERVER_PORT = base.Columns["WADMIN_SMTP_SERVER_PORT"];
			columnWADMIN_INTRANET_SERVER_URL = base.Columns["WADMIN_INTRANET_SERVER_URL"];
			columnWADMIN_EXTRANET_SERVER_URL = base.Columns["WADMIN_EXTRANET_SERVER_URL"];
			columnWADMIN_ONLY_PRO_PUBLISH = base.Columns["WADMIN_ONLY_PRO_PUBLISH"];
			columnWADMIN_PROTECT_ACTUALS = base.Columns["WADMIN_PROTECT_ACTUALS"];
			columnWADMIN_STS_TEMPLATE_LCID = base.Columns["WADMIN_STS_TEMPLATE_LCID"];
			columnWADMIN_STS_TEMPLATE_ID = base.Columns["WADMIN_STS_TEMPLATE_ID"];
			columnWADMIN_STS_PRIMARY_OWNER_EMAIL = base.Columns["WADMIN_STS_PRIMARY_OWNER_EMAIL"];
			columnWADMIN_BUILD_TEAM_BY_RBS = base.Columns["WADMIN_BUILD_TEAM_BY_RBS"];
			columnWADMIN_IS_HOSTED_ORG = base.Columns["WADMIN_IS_HOSTED_ORG"];
			columnWADMIN_USE_BASELINE_SUMMARY_DATA = base.Columns["WADMIN_USE_BASELINE_SUMMARY_DATA"];
			columnWADMIN_PROJECT_BUILD = base.Columns["WADMIN_PROJECT_BUILD"];
			columnWADMIN_TS_MODE_ENUM = base.Columns["WADMIN_TS_MODE_ENUM"];
			columnWADMIN_TS_IS_UNVERS_TASK_ALLOWED = base.Columns["WADMIN_TS_IS_UNVERS_TASK_ALLOWED"];
			columnWADMIN_TS_PROJECT_MANAGER_COORDINATION = base.Columns["WADMIN_TS_PROJECT_MANAGER_COORDINATION"];
			columnWADMIN_TS_PROJECT_MANAGER_APPROVAL = base.Columns["WADMIN_TS_PROJECT_MANAGER_APPROVAL"];
			columnWADMIN_TS_MAXIMUM_LINE_ITEMS = base.Columns["WADMIN_TS_MAXIMUM_LINE_ITEMS"];
			columnWADMIN_TS_IS_AUDIT_ENABLED = base.Columns["WADMIN_TS_IS_AUDIT_ENABLED"];
			columnWADMIN_TS_IS_FUTURE_REP_ALLOWED = base.Columns["WADMIN_TS_IS_FUTURE_REP_ALLOWED"];
			columnWADMIN_TS_FIXED_APPROVAL_ROUTING = base.Columns["WADMIN_TS_FIXED_APPROVAL_ROUTING"];
			columnWADMIN_TS_TIED_MODE = base.Columns["WADMIN_TS_TIED_MODE"];
			columnWADMIN_TS_MIN_HR_PER_TS = base.Columns["WADMIN_TS_MIN_HR_PER_TS"];
			columnWADMIN_TS_MAX_HR_PER_TS = base.Columns["WADMIN_TS_MAX_HR_PER_TS"];
			columnWADMIN_TS_MAX_HR_PER_DAY = base.Columns["WADMIN_TS_MAX_HR_PER_DAY"];
			columnWADMIN_TS_HOURS_PER_DAY = base.Columns["WADMIN_TS_HOURS_PER_DAY"];
			columnWADMIN_TS_HOURS_PER_WEEK = base.Columns["WADMIN_TS_HOURS_PER_WEEK"];
			columnWADMIN_TS_DEF_DISPLAY_ENUM = base.Columns["WADMIN_TS_DEF_DISPLAY_ENUM"];
			columnWADMIN_TS_OUTLOOK_DISPLAY_ENUM = base.Columns["WADMIN_TS_OUTLOOK_DISPLAY_ENUM"];
			columnWADMIN_TS_CREATE_MODE_ENUM = base.Columns["WADMIN_TS_CREATE_MODE_ENUM"];
			columnWADMIN_TS_REPORT_UNIT_ENUM = base.Columns["WADMIN_TS_REPORT_UNIT_ENUM"];
			columnWADMIN_WEEK_START_ON_ENUM = base.Columns["WADMIN_WEEK_START_ON_ENUM"];
			columnWADMIN_STAT_MAX_HR_PER_DAY = base.Columns["WADMIN_STAT_MAX_HR_PER_DAY"];
			columnWADMIN_STAT_MAX_HR_PER_TASK = base.Columns["WADMIN_STAT_MAX_HR_PER_TASK"];
			columnWADMIN_STAT_LOOK_AHEAD = base.Columns["WADMIN_STAT_LOOK_AHEAD"];
			columnWADMIN_STAT_LOOK_AHEAD_PERIODS = base.Columns["WADMIN_STAT_LOOK_AHEAD_PERIODS"];
			columnWADMIN_STAT_REP_SCHED_ENUM = base.Columns["WADMIN_STAT_REP_SCHED_ENUM"];
			columnWADMIN_STAT_SPAN_MODE_ENUM = base.Columns["WADMIN_STAT_SPAN_MODE_ENUM"];
			columnWADMIN_TS_DEF_ENTRY_MODE_ENUM = base.Columns["WADMIN_TS_DEF_ENTRY_MODE_ENUM"];
			columnWADMIN_STAT_PROT_ACT = base.Columns["WADMIN_STAT_PROT_ACT"];
			columnWADMIN_STAT_PERIOD_TYPE = base.Columns["WADMIN_STAT_PERIOD_TYPE"];
			columnWADMIN_STAT_ENABLE_DOWNLOAD = base.Columns["WADMIN_STAT_ENABLE_DOWNLOAD"];
			columnWADMIN_STAT_NUM_WK_SPANNED = base.Columns["WADMIN_STAT_NUM_WK_SPANNED"];
			columnWADMIN_STAT_NUM_UPDATES_PER_MONTH = base.Columns["WADMIN_STAT_NUM_UPDATES_PER_MONTH"];
			columnWADMIN_STAT_1PRD_1ST_START = base.Columns["WADMIN_STAT_1PRD_1ST_START"];
			columnWADMIN_STAT_2PRD_1ST_START = base.Columns["WADMIN_STAT_2PRD_1ST_START"];
			columnWADMIN_STAT_2PRD_1ST_END = base.Columns["WADMIN_STAT_2PRD_1ST_END"];
			columnWADMIN_STAT_3PRD_1ST_START = base.Columns["WADMIN_STAT_3PRD_1ST_START"];
			columnWADMIN_STAT_3PRD_1ST_END = base.Columns["WADMIN_STAT_3PRD_1ST_END"];
			columnWADMIN_STAT_3PRD_2ND_END = base.Columns["WADMIN_STAT_3PRD_2ND_END"];
			columnWADMIN_LIST_SEPARATOR = base.Columns["WADMIN_LIST_SEPARATOR"];
			columnWADMIN_ACTIVE_CACHE_DIR = base.Columns["WADMIN_ACTIVE_CACHE_DIR"];
			columnWADMIN_ACTIVE_CACHE_MAX_SIZE_MB = base.Columns["WADMIN_ACTIVE_CACHE_MAX_SIZE_MB"];
			columnWADMIN_RES_SCHEDULED_TIME = base.Columns["WADMIN_RES_SCHEDULED_TIME"];
			columnWADMIN_RESPLAN_FTE = base.Columns["WADMIN_RESPLAN_FTE"];
			columnWADMIN_RESOURCE_CAPACITY_MONTHS_BEHIND = base.Columns["WADMIN_RESOURCE_CAPACITY_MONTHS_BEHIND"];
			columnWADMIN_RESOURCE_CAPACITY_MONTHS_AHEAD = base.Columns["WADMIN_RESOURCE_CAPACITY_MONTHS_AHEAD"];
			columnWADMIN_RESOURCE_CAPACITY_JOB_UID = base.Columns["WADMIN_RESOURCE_CAPACITY_JOB_UID"];
			columnWADMIN_REMINDER_TIMER_JOB_UID = base.Columns["WADMIN_REMINDER_TIMER_JOB_UID"];
			columnWADMIN_USE_PROJECT_STATE = base.Columns["WADMIN_USE_PROJECT_STATE"];
			columnWADMIN_SHOW_WSS_NAV_LINKS = base.Columns["WADMIN_SHOW_WSS_NAV_LINKS"];
			columnWADMIN_ALWAYS_EXPAND_NAV_LINKS = base.Columns["WADMIN_ALWAYS_EXPAND_NAV_LINKS"];
			columnWADMIN_WORKFLOW_PROXY_ACCT = base.Columns["WADMIN_WORKFLOW_PROXY_ACCT"];
			columnWADMIN_WORKFLOW_PROXY_UID = base.Columns["WADMIN_WORKFLOW_PROXY_UID"];
			columnWADMIN_WORKFLOW_PROXY_WINDOWS = base.Columns["WADMIN_WORKFLOW_PROXY_WINDOWS"];
			columnWADMIN_WORKFLOW_PROXY_MOD_BY = base.Columns["WADMIN_WORKFLOW_PROXY_MOD_BY"];
			columnWADMIN_WORKFLOW_PROXY_MOD_DATE = base.Columns["WADMIN_WORKFLOW_PROXY_MOD_DATE"];
			columnCREATED_DATE = base.Columns["CREATED_DATE"];
			columnMOD_DATE = base.Columns["MOD_DATE"];
			columnCREATED_REV_COUNTER = base.Columns["CREATED_REV_COUNTER"];
			columnMOD_REV_COUNTER = base.Columns["MOD_REV_COUNTER"];
			columnWADMIN_SERVER_FLAGS = base.Columns["WADMIN_SERVER_FLAGS"];
			columnWADMIN_MIN_WINPROJ_BUILD_NUMBERS = base.Columns["WADMIN_MIN_WINPROJ_BUILD_NUMBERS"];
			columnWADMIN_EXCHANGE_INTEGRATION_ENABLED = base.Columns["WADMIN_EXCHANGE_INTEGRATION_ENABLED"];
			columnWADMIN_EXCHANGE_URL_REFRESH_JOB_UID = base.Columns["WADMIN_EXCHANGE_URL_REFRESH_JOB_UID"];
			columnWADMIN_EXCHANGE_SUBSCRIPTION_REFRESH_JOB_UID = base.Columns["WADMIN_EXCHANGE_SUBSCRIPTION_REFRESH_JOB_UID"];
			columnWADMIN_EXCHANGE_CALENDAR_OOF_SYNC_JOB_UID = base.Columns["WADMIN_EXCHANGE_CALENDAR_OOF_SYNC_JOB_UID"];
			columnWADMIN_PUBLISH_MANUAL_TASKS = base.Columns["WADMIN_PUBLISH_MANUAL_TASKS"];
			columnWADMIN_SERVER_DEFAULT_TASK_MODE = base.Columns["WADMIN_SERVER_DEFAULT_TASK_MODE"];
			columnWADMIN_LOCK_PRO_DEFAULT_TASK_MODE = base.Columns["WADMIN_LOCK_PRO_DEFAULT_TASK_MODE"];
			columnWADMIN_TS_ALLOW_PROJECT_LEVEL = base.Columns["WADMIN_TS_ALLOW_PROJECT_LEVEL"];
			columnWADMIN_EXCHANGE_OOF_INTEGRATION_ENABLED = base.Columns["WADMIN_EXCHANGE_OOF_INTEGRATION_ENABLED"];
			columnWADMIN_OFF_PEAK_SYNC_THRESHOLD = base.Columns["WADMIN_OFF_PEAK_SYNC_THRESHOLD"];
			columnWADMIN_DISABLED_SYNC_THRESHOLD = base.Columns["WADMIN_DISABLED_SYNC_THRESHOLD"];
			columnWADMIN_PSMODE_OFF_PEAK_SYNC_JOB_UID = base.Columns["WADMIN_PSMODE_OFF_PEAK_SYNC_JOB_UID"];
			columnWADMIN_STAT_IMPORT_LINE_CLASSES = base.Columns["WADMIN_STAT_IMPORT_LINE_CLASSES"];
			columnWADMIN_DATABASE_CACHE_ENABLED = base.Columns["WADMIN_DATABASE_CACHE_ENABLED"];
			columnWADMIN_WSS_PWA_ADMIN_ROLE_ID = base.Columns["WADMIN_WSS_PWA_ADMIN_ROLE_ID"];
			columnWADMIN_WSS_PWA_PROJECT_MANAGER_ROLE_ID = base.Columns["WADMIN_WSS_PWA_PROJECT_MANAGER_ROLE_ID"];
			columnWADMIN_WSS_PWA_TEAM_MEMBER_ROLE_ID = base.Columns["WADMIN_WSS_PWA_TEAM_MEMBER_ROLE_ID"];
			columnWADMIN_WSS_PWA_READER_ROLE_ID = base.Columns["WADMIN_WSS_PWA_READER_ROLE_ID"];
			columnWADMIN_STAT_ALLOW_FREEFORM_PERIODS = base.Columns["WADMIN_STAT_ALLOW_FREEFORM_PERIODS"];
			columnWADMIN_STAT_TIMESHEET_TIED = base.Columns["WADMIN_STAT_TIMESHEET_TIED"];
			columnWADMIN_PROJECT_READ_LOCK_TIMEOUT_MILLIS = base.Columns["WADMIN_PROJECT_READ_LOCK_TIMEOUT_MILLIS"];
			columnWADMIN_PROJECT_WRITE_LOCK_TIMEOUT_MILLIS = base.Columns["WADMIN_PROJECT_WRITE_LOCK_TIMEOUT_MILLIS"];
			columnWADMIN_MAX_SQL_BATCH_SIZE = base.Columns["WADMIN_MAX_SQL_BATCH_SIZE"];
			columnWADMIN_CORE_SQL_TIMEOUT = base.Columns["WADMIN_CORE_SQL_TIMEOUT"];
			columnWADMIN_MAX_SSP_BATCH_SIZE = base.Columns["WADMIN_MAX_SSP_BATCH_SIZE"];
			columnWADMIN_USER_SYNC_SETTING = base.Columns["WADMIN_USER_SYNC_SETTING"];
			columnWADMIN_AD_SYNC_REPLACE_CHAR = base.Columns["WADMIN_AD_SYNC_REPLACE_CHAR"];
			columnWADMIN_SQL_BATCHING_ENABLED = base.Columns["WADMIN_SQL_BATCHING_ENABLED"];
			columnWADMIN_SQL_BATCHING_BUFFER_SIZE = base.Columns["WADMIN_SQL_BATCHING_BUFFER_SIZE"];
			columnWADMIN_WSS_RESTRICT_WORKSPACE_CREATION = base.Columns["WADMIN_WSS_RESTRICT_WORKSPACE_CREATION"];
			columnWADMIN_FULL_SYNC_THRESHOLD = base.Columns["WADMIN_FULL_SYNC_THRESHOLD"];
			columnTIMESHEET_CURRENT_VIEWSET_UID = base.Columns["TIMESHEET_CURRENT_VIEWSET_UID"];
			columnWADMIN_PERMISSION_MODE = base.Columns["WADMIN_PERMISSION_MODE"];
			columnWADMIN_SPPERMMODE_LAST_SYNC = base.Columns["WADMIN_SPPERMMODE_LAST_SYNC"];
			columnWADMIN_SITEMAP_CACHE_VERSION = base.Columns["WADMIN_SITEMAP_CACHE_VERSION"];
			columnWADMIN_GROUPINGGANTT_CACHE_VERSION = base.Columns["WADMIN_GROUPINGGANTT_CACHE_VERSION"];
			columnWADMIN_IS_PSPERMMODE_OFFPEAK_SYNC_ENABLED = base.Columns["WADMIN_IS_PSPERMMODE_OFFPEAK_SYNC_ENABLED"];
			columnWADMIN_SETTINGS_VERSION = base.Columns["WADMIN_SETTINGS_VERSION"];
			columnWADMIN_IS_UPDATING = base.Columns["WADMIN_IS_UPDATING"];
			columnWADMIN_PROVISIONING_RESULT = base.Columns["WADMIN_PROVISIONING_RESULT"];
			columnWADMIN_LOGICAL_READONLY = base.Columns["WADMIN_LOGICAL_READONLY"];
			columnWADMIN_OVER_QUOTA = base.Columns["WADMIN_OVER_QUOTA"];
			columnWADMIN_IS_DELETED = base.Columns["WADMIN_IS_DELETED"];
			columnWADMIN_SYNC_TASKS_TO_TASKLIST = base.Columns["WADMIN_SYNC_TASKS_TO_TASKLIST"];
			columnWADMIN_USE_ENGAGEMENTS = base.Columns["WADMIN_USE_ENGAGEMENTS"];
			columnWADMIN_IS_NOTIFICATION_ENABLED = base.Columns["WADMIN_IS_NOTIFICATION_ENABLED"];
			columnWADMIN_TEAMTASK_MULTIASSIGN = base.Columns["WADMIN_TEAMTASK_MULTIASSIGN"];
			columnWADMIN_AUTOPUBLISH = base.Columns["WADMIN_AUTOPUBLISH"];
			columnWADMIN_REPORTING_TP_SYNCMODE = base.Columns["WADMIN_REPORTING_TP_SYNCMODE"];
			columnWADMIN_IS_LICENSE_SUSPENDED = base.Columns["WADMIN_IS_LICENSE_SUSPENDED"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnWADMIN_UIDFAKE = new DataColumn("WADMIN_UIDFAKE", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_UIDFAKE);
			columnWADMIN_AUTHENTICATION_TYPE = new DataColumn("WADMIN_AUTHENTICATION_TYPE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_AUTHENTICATION_TYPE);
			columnWADMIN_NEW_ACCOUNT_PRIVILEGE = new DataColumn("WADMIN_NEW_ACCOUNT_PRIVILEGE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_NEW_ACCOUNT_PRIVILEGE);
			columnWADMIN_IS_DELEGATION_ALLOWED = new DataColumn("WADMIN_IS_DELEGATION_ALLOWED", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_IS_DELEGATION_ALLOWED);
			columnWADMIN_AUTH_REQUIRED_FOR_PUBLISH = new DataColumn("WADMIN_AUTH_REQUIRED_FOR_PUBLISH", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_AUTH_REQUIRED_FOR_PUBLISH);
			columnWADMIN_WEEK_STARTS_ON = new DataColumn("WADMIN_WEEK_STARTS_ON", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_WEEK_STARTS_ON);
			columnWADMIN_MIN_PASSWORD_LENGTH = new DataColumn("WADMIN_MIN_PASSWORD_LENGTH", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_MIN_PASSWORD_LENGTH);
			columnWADMIN_NTFY_FROM_EMAIL = new DataColumn("WADMIN_NTFY_FROM_EMAIL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_NTFY_FROM_EMAIL);
			columnWADMIN_NTFY_EMAIL_TRAILER = new DataColumn("WADMIN_NTFY_EMAIL_TRAILER", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_NTFY_EMAIL_TRAILER);
			columnWADMIN_ORG_EMAIL_ADDRESS = new DataColumn("WADMIN_ORG_EMAIL_ADDRESS", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_ORG_EMAIL_ADDRESS);
			columnWADMIN_EMAIL_CHARSET = new DataColumn("WADMIN_EMAIL_CHARSET", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_EMAIL_CHARSET);
			columnWADMIN_DEFAULT_LANGUAGE = new DataColumn("WADMIN_DEFAULT_LANGUAGE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_DEFAULT_LANGUAGE);
			columnWADMIN_DEFAULT_TRACKING_METHOD = new DataColumn("WADMIN_DEFAULT_TRACKING_METHOD", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_DEFAULT_TRACKING_METHOD);
			columnWADMIN_CAN_PUBLISH_CONSOLIDATED_PROJECTS = new DataColumn("WADMIN_CAN_PUBLISH_CONSOLIDATED_PROJECTS", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_CAN_PUBLISH_CONSOLIDATED_PROJECTS);
			columnWADMIN_IS_TRACKING_METHOD_LOCKED = new DataColumn("WADMIN_IS_TRACKING_METHOD_LOCKED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_IS_TRACKING_METHOD_LOCKED);
			columnWADMIN_TRANS_HISTORY_DAYS = new DataColumn("WADMIN_TRANS_HISTORY_DAYS", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_TRANS_HISTORY_DAYS);
			columnWADMIN_TIMESHEET_SPAN = new DataColumn("WADMIN_TIMESHEET_SPAN", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_TIMESHEET_SPAN);
			columnWADMIN_WEEKLY_TIMESHEET_NUM_WEEKS = new DataColumn("WADMIN_WEEKLY_TIMESHEET_NUM_WEEKS", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_WEEKLY_TIMESHEET_NUM_WEEKS);
			columnWADMIN_MONTHLY_REPORTS_PER_MONTH = new DataColumn("WADMIN_MONTHLY_REPORTS_PER_MONTH", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_MONTHLY_REPORTS_PER_MONTH);
			columnWADMIN_MONTHLY_1PRD_1ST_START = new DataColumn("WADMIN_MONTHLY_1PRD_1ST_START", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_MONTHLY_1PRD_1ST_START);
			columnWADMIN_MONTHLY_2PRDS_1ST_START = new DataColumn("WADMIN_MONTHLY_2PRDS_1ST_START", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_MONTHLY_2PRDS_1ST_START);
			columnWADMIN_MONTHLY_2PRDS_1ST_END = new DataColumn("WADMIN_MONTHLY_2PRDS_1ST_END", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_MONTHLY_2PRDS_1ST_END);
			columnWADMIN_MONTHLY_3PRDS_1ST_START = new DataColumn("WADMIN_MONTHLY_3PRDS_1ST_START", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_MONTHLY_3PRDS_1ST_START);
			columnWADMIN_MONTHLY_3PRDS_1ST_END = new DataColumn("WADMIN_MONTHLY_3PRDS_1ST_END", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_MONTHLY_3PRDS_1ST_END);
			columnWADMIN_MONTHLY_3PRDS_2ND_END = new DataColumn("WADMIN_MONTHLY_3PRDS_2ND_END", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_MONTHLY_3PRDS_2ND_END);
			columnWADMIN_MAX_HOUR_PER_DAY = new DataColumn("WADMIN_MAX_HOUR_PER_DAY", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_MAX_HOUR_PER_DAY);
			columnWADMIN_LOOKAHEAD = new DataColumn("WADMIN_LOOKAHEAD", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_LOOKAHEAD);
			columnWADMIN_TIMEPERIOD_GRANULARITY = new DataColumn("WADMIN_TIMEPERIOD_GRANULARITY", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_TIMEPERIOD_GRANULARITY);
			columnWADMIN_LICENSES = new DataColumn("WADMIN_LICENSES", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_LICENSES);
			columnWADMIN_AUTO_CREATE_SUBWEBS = new DataColumn("WADMIN_AUTO_CREATE_SUBWEBS", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_AUTO_CREATE_SUBWEBS);
			columnWADMIN_AUTO_ADD_USER_TO_SUBWEB = new DataColumn("WADMIN_AUTO_ADD_USER_TO_SUBWEB", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_AUTO_ADD_USER_TO_SUBWEB);
			columnWADMIN_CURRENT_STS_SERVER_UID = new DataColumn("WADMIN_CURRENT_STS_SERVER_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_CURRENT_STS_SERVER_UID);
			columnWADMIN_DEFAULT_SITE_COLLECTION = new DataColumn("WADMIN_DEFAULT_SITE_COLLECTION", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_DEFAULT_SITE_COLLECTION);
			columnWADMIN_ENABLE_ENTERPRISE = new DataColumn("WADMIN_ENABLE_ENTERPRISE", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_ENABLE_ENTERPRISE);
			columnWADMIN_DISPLAY_MASTER_IN_ENTERPRISE = new DataColumn("WADMIN_DISPLAY_MASTER_IN_ENTERPRISE", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_DISPLAY_MASTER_IN_ENTERPRISE);
			columnWADMIN_ALLOW_LOCAL_BASE_CALS_IN_ENTERPRISE = new DataColumn("WADMIN_ALLOW_LOCAL_BASE_CALS_IN_ENTERPRISE", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_ALLOW_LOCAL_BASE_CALS_IN_ENTERPRISE);
			columnWADMIN_SERVER_CURRENCY = new DataColumn("WADMIN_SERVER_CURRENCY", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_SERVER_CURRENCY);
			columnWADMIN_ENFORCE_CURRENCY = new DataColumn("WADMIN_ENFORCE_CURRENCY", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_ENFORCE_CURRENCY);
			columnWADMIN_LAST_STS_ADMIN_SYNCH_TIME = new DataColumn("WADMIN_LAST_STS_ADMIN_SYNCH_TIME", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_LAST_STS_ADMIN_SYNCH_TIME);
			columnWADMIN_SMTP_SERVER_NAME = new DataColumn("WADMIN_SMTP_SERVER_NAME", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_SMTP_SERVER_NAME);
			columnWADMIN_SMTP_SERVER_PORT = new DataColumn("WADMIN_SMTP_SERVER_PORT", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_SMTP_SERVER_PORT);
			columnWADMIN_INTRANET_SERVER_URL = new DataColumn("WADMIN_INTRANET_SERVER_URL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_INTRANET_SERVER_URL);
			columnWADMIN_EXTRANET_SERVER_URL = new DataColumn("WADMIN_EXTRANET_SERVER_URL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_EXTRANET_SERVER_URL);
			columnWADMIN_ONLY_PRO_PUBLISH = new DataColumn("WADMIN_ONLY_PRO_PUBLISH", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_ONLY_PRO_PUBLISH);
			columnWADMIN_PROTECT_ACTUALS = new DataColumn("WADMIN_PROTECT_ACTUALS", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_PROTECT_ACTUALS);
			columnWADMIN_STS_TEMPLATE_LCID = new DataColumn("WADMIN_STS_TEMPLATE_LCID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_STS_TEMPLATE_LCID);
			columnWADMIN_STS_TEMPLATE_ID = new DataColumn("WADMIN_STS_TEMPLATE_ID", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_STS_TEMPLATE_ID);
			columnWADMIN_STS_PRIMARY_OWNER_EMAIL = new DataColumn("WADMIN_STS_PRIMARY_OWNER_EMAIL", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_STS_PRIMARY_OWNER_EMAIL);
			columnWADMIN_BUILD_TEAM_BY_RBS = new DataColumn("WADMIN_BUILD_TEAM_BY_RBS", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_BUILD_TEAM_BY_RBS);
			columnWADMIN_IS_HOSTED_ORG = new DataColumn("WADMIN_IS_HOSTED_ORG", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_IS_HOSTED_ORG);
			columnWADMIN_USE_BASELINE_SUMMARY_DATA = new DataColumn("WADMIN_USE_BASELINE_SUMMARY_DATA", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_USE_BASELINE_SUMMARY_DATA);
			columnWADMIN_PROJECT_BUILD = new DataColumn("WADMIN_PROJECT_BUILD", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_PROJECT_BUILD);
			columnWADMIN_TS_MODE_ENUM = new DataColumn("WADMIN_TS_MODE_ENUM", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_TS_MODE_ENUM);
			columnWADMIN_TS_IS_UNVERS_TASK_ALLOWED = new DataColumn("WADMIN_TS_IS_UNVERS_TASK_ALLOWED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_TS_IS_UNVERS_TASK_ALLOWED);
			columnWADMIN_TS_PROJECT_MANAGER_COORDINATION = new DataColumn("WADMIN_TS_PROJECT_MANAGER_COORDINATION", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_TS_PROJECT_MANAGER_COORDINATION);
			columnWADMIN_TS_PROJECT_MANAGER_APPROVAL = new DataColumn("WADMIN_TS_PROJECT_MANAGER_APPROVAL", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_TS_PROJECT_MANAGER_APPROVAL);
			columnWADMIN_TS_MAXIMUM_LINE_ITEMS = new DataColumn("WADMIN_TS_MAXIMUM_LINE_ITEMS", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_TS_MAXIMUM_LINE_ITEMS);
			columnWADMIN_TS_IS_AUDIT_ENABLED = new DataColumn("WADMIN_TS_IS_AUDIT_ENABLED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_TS_IS_AUDIT_ENABLED);
			columnWADMIN_TS_IS_FUTURE_REP_ALLOWED = new DataColumn("WADMIN_TS_IS_FUTURE_REP_ALLOWED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_TS_IS_FUTURE_REP_ALLOWED);
			columnWADMIN_TS_FIXED_APPROVAL_ROUTING = new DataColumn("WADMIN_TS_FIXED_APPROVAL_ROUTING", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_TS_FIXED_APPROVAL_ROUTING);
			columnWADMIN_TS_TIED_MODE = new DataColumn("WADMIN_TS_TIED_MODE", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_TS_TIED_MODE);
			columnWADMIN_TS_MIN_HR_PER_TS = new DataColumn("WADMIN_TS_MIN_HR_PER_TS", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_TS_MIN_HR_PER_TS);
			columnWADMIN_TS_MAX_HR_PER_TS = new DataColumn("WADMIN_TS_MAX_HR_PER_TS", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_TS_MAX_HR_PER_TS);
			columnWADMIN_TS_MAX_HR_PER_DAY = new DataColumn("WADMIN_TS_MAX_HR_PER_DAY", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_TS_MAX_HR_PER_DAY);
			columnWADMIN_TS_HOURS_PER_DAY = new DataColumn("WADMIN_TS_HOURS_PER_DAY", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_TS_HOURS_PER_DAY);
			columnWADMIN_TS_HOURS_PER_WEEK = new DataColumn("WADMIN_TS_HOURS_PER_WEEK", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_TS_HOURS_PER_WEEK);
			columnWADMIN_TS_DEF_DISPLAY_ENUM = new DataColumn("WADMIN_TS_DEF_DISPLAY_ENUM", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_TS_DEF_DISPLAY_ENUM);
			columnWADMIN_TS_OUTLOOK_DISPLAY_ENUM = new DataColumn("WADMIN_TS_OUTLOOK_DISPLAY_ENUM", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_TS_OUTLOOK_DISPLAY_ENUM);
			columnWADMIN_TS_CREATE_MODE_ENUM = new DataColumn("WADMIN_TS_CREATE_MODE_ENUM", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_TS_CREATE_MODE_ENUM);
			columnWADMIN_TS_REPORT_UNIT_ENUM = new DataColumn("WADMIN_TS_REPORT_UNIT_ENUM", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_TS_REPORT_UNIT_ENUM);
			columnWADMIN_WEEK_START_ON_ENUM = new DataColumn("WADMIN_WEEK_START_ON_ENUM", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_WEEK_START_ON_ENUM);
			columnWADMIN_STAT_MAX_HR_PER_DAY = new DataColumn("WADMIN_STAT_MAX_HR_PER_DAY", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_STAT_MAX_HR_PER_DAY);
			columnWADMIN_STAT_MAX_HR_PER_TASK = new DataColumn("WADMIN_STAT_MAX_HR_PER_TASK", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_STAT_MAX_HR_PER_TASK);
			columnWADMIN_STAT_LOOK_AHEAD = new DataColumn("WADMIN_STAT_LOOK_AHEAD", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_STAT_LOOK_AHEAD);
			columnWADMIN_STAT_LOOK_AHEAD_PERIODS = new DataColumn("WADMIN_STAT_LOOK_AHEAD_PERIODS", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_STAT_LOOK_AHEAD_PERIODS);
			columnWADMIN_STAT_REP_SCHED_ENUM = new DataColumn("WADMIN_STAT_REP_SCHED_ENUM", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_STAT_REP_SCHED_ENUM);
			columnWADMIN_STAT_SPAN_MODE_ENUM = new DataColumn("WADMIN_STAT_SPAN_MODE_ENUM", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_STAT_SPAN_MODE_ENUM);
			columnWADMIN_TS_DEF_ENTRY_MODE_ENUM = new DataColumn("WADMIN_TS_DEF_ENTRY_MODE_ENUM", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_TS_DEF_ENTRY_MODE_ENUM);
			columnWADMIN_STAT_PROT_ACT = new DataColumn("WADMIN_STAT_PROT_ACT", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_STAT_PROT_ACT);
			columnWADMIN_STAT_PERIOD_TYPE = new DataColumn("WADMIN_STAT_PERIOD_TYPE", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_STAT_PERIOD_TYPE);
			columnWADMIN_STAT_ENABLE_DOWNLOAD = new DataColumn("WADMIN_STAT_ENABLE_DOWNLOAD", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_STAT_ENABLE_DOWNLOAD);
			columnWADMIN_STAT_NUM_WK_SPANNED = new DataColumn("WADMIN_STAT_NUM_WK_SPANNED", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_STAT_NUM_WK_SPANNED);
			columnWADMIN_STAT_NUM_UPDATES_PER_MONTH = new DataColumn("WADMIN_STAT_NUM_UPDATES_PER_MONTH", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_STAT_NUM_UPDATES_PER_MONTH);
			columnWADMIN_STAT_1PRD_1ST_START = new DataColumn("WADMIN_STAT_1PRD_1ST_START", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_STAT_1PRD_1ST_START);
			columnWADMIN_STAT_2PRD_1ST_START = new DataColumn("WADMIN_STAT_2PRD_1ST_START", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_STAT_2PRD_1ST_START);
			columnWADMIN_STAT_2PRD_1ST_END = new DataColumn("WADMIN_STAT_2PRD_1ST_END", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_STAT_2PRD_1ST_END);
			columnWADMIN_STAT_3PRD_1ST_START = new DataColumn("WADMIN_STAT_3PRD_1ST_START", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_STAT_3PRD_1ST_START);
			columnWADMIN_STAT_3PRD_1ST_END = new DataColumn("WADMIN_STAT_3PRD_1ST_END", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_STAT_3PRD_1ST_END);
			columnWADMIN_STAT_3PRD_2ND_END = new DataColumn("WADMIN_STAT_3PRD_2ND_END", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_STAT_3PRD_2ND_END);
			columnWADMIN_LIST_SEPARATOR = new DataColumn("WADMIN_LIST_SEPARATOR", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_LIST_SEPARATOR);
			columnWADMIN_ACTIVE_CACHE_DIR = new DataColumn("WADMIN_ACTIVE_CACHE_DIR", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_ACTIVE_CACHE_DIR);
			columnWADMIN_ACTIVE_CACHE_MAX_SIZE_MB = new DataColumn("WADMIN_ACTIVE_CACHE_MAX_SIZE_MB", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_ACTIVE_CACHE_MAX_SIZE_MB);
			columnWADMIN_RES_SCHEDULED_TIME = new DataColumn("WADMIN_RES_SCHEDULED_TIME", typeof(long), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_RES_SCHEDULED_TIME);
			columnWADMIN_RESPLAN_FTE = new DataColumn("WADMIN_RESPLAN_FTE", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_RESPLAN_FTE);
			columnWADMIN_RESOURCE_CAPACITY_MONTHS_BEHIND = new DataColumn("WADMIN_RESOURCE_CAPACITY_MONTHS_BEHIND", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_RESOURCE_CAPACITY_MONTHS_BEHIND);
			columnWADMIN_RESOURCE_CAPACITY_MONTHS_AHEAD = new DataColumn("WADMIN_RESOURCE_CAPACITY_MONTHS_AHEAD", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_RESOURCE_CAPACITY_MONTHS_AHEAD);
			columnWADMIN_RESOURCE_CAPACITY_JOB_UID = new DataColumn("WADMIN_RESOURCE_CAPACITY_JOB_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_RESOURCE_CAPACITY_JOB_UID);
			columnWADMIN_REMINDER_TIMER_JOB_UID = new DataColumn("WADMIN_REMINDER_TIMER_JOB_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_REMINDER_TIMER_JOB_UID);
			columnWADMIN_USE_PROJECT_STATE = new DataColumn("WADMIN_USE_PROJECT_STATE", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_USE_PROJECT_STATE);
			columnWADMIN_SHOW_WSS_NAV_LINKS = new DataColumn("WADMIN_SHOW_WSS_NAV_LINKS", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_SHOW_WSS_NAV_LINKS);
			columnWADMIN_ALWAYS_EXPAND_NAV_LINKS = new DataColumn("WADMIN_ALWAYS_EXPAND_NAV_LINKS", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_ALWAYS_EXPAND_NAV_LINKS);
			columnWADMIN_WORKFLOW_PROXY_ACCT = new DataColumn("WADMIN_WORKFLOW_PROXY_ACCT", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_WORKFLOW_PROXY_ACCT);
			columnWADMIN_WORKFLOW_PROXY_UID = new DataColumn("WADMIN_WORKFLOW_PROXY_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_WORKFLOW_PROXY_UID);
			columnWADMIN_WORKFLOW_PROXY_WINDOWS = new DataColumn("WADMIN_WORKFLOW_PROXY_WINDOWS", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_WORKFLOW_PROXY_WINDOWS);
			columnWADMIN_WORKFLOW_PROXY_MOD_BY = new DataColumn("WADMIN_WORKFLOW_PROXY_MOD_BY", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_WORKFLOW_PROXY_MOD_BY);
			columnWADMIN_WORKFLOW_PROXY_MOD_DATE = new DataColumn("WADMIN_WORKFLOW_PROXY_MOD_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_WORKFLOW_PROXY_MOD_DATE);
			columnCREATED_DATE = new DataColumn("CREATED_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnCREATED_DATE);
			columnMOD_DATE = new DataColumn("MOD_DATE", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnMOD_DATE);
			columnCREATED_REV_COUNTER = new DataColumn("CREATED_REV_COUNTER", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnCREATED_REV_COUNTER);
			columnMOD_REV_COUNTER = new DataColumn("MOD_REV_COUNTER", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnMOD_REV_COUNTER);
			columnWADMIN_SERVER_FLAGS = new DataColumn("WADMIN_SERVER_FLAGS", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_SERVER_FLAGS);
			columnWADMIN_MIN_WINPROJ_BUILD_NUMBERS = new DataColumn("WADMIN_MIN_WINPROJ_BUILD_NUMBERS", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_MIN_WINPROJ_BUILD_NUMBERS);
			columnWADMIN_EXCHANGE_INTEGRATION_ENABLED = new DataColumn("WADMIN_EXCHANGE_INTEGRATION_ENABLED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_EXCHANGE_INTEGRATION_ENABLED);
			columnWADMIN_EXCHANGE_URL_REFRESH_JOB_UID = new DataColumn("WADMIN_EXCHANGE_URL_REFRESH_JOB_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_EXCHANGE_URL_REFRESH_JOB_UID);
			columnWADMIN_EXCHANGE_SUBSCRIPTION_REFRESH_JOB_UID = new DataColumn("WADMIN_EXCHANGE_SUBSCRIPTION_REFRESH_JOB_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_EXCHANGE_SUBSCRIPTION_REFRESH_JOB_UID);
			columnWADMIN_EXCHANGE_CALENDAR_OOF_SYNC_JOB_UID = new DataColumn("WADMIN_EXCHANGE_CALENDAR_OOF_SYNC_JOB_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_EXCHANGE_CALENDAR_OOF_SYNC_JOB_UID);
			columnWADMIN_PUBLISH_MANUAL_TASKS = new DataColumn("WADMIN_PUBLISH_MANUAL_TASKS", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_PUBLISH_MANUAL_TASKS);
			columnWADMIN_SERVER_DEFAULT_TASK_MODE = new DataColumn("WADMIN_SERVER_DEFAULT_TASK_MODE", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_SERVER_DEFAULT_TASK_MODE);
			columnWADMIN_LOCK_PRO_DEFAULT_TASK_MODE = new DataColumn("WADMIN_LOCK_PRO_DEFAULT_TASK_MODE", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_LOCK_PRO_DEFAULT_TASK_MODE);
			columnWADMIN_TS_ALLOW_PROJECT_LEVEL = new DataColumn("WADMIN_TS_ALLOW_PROJECT_LEVEL", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_TS_ALLOW_PROJECT_LEVEL);
			columnWADMIN_EXCHANGE_OOF_INTEGRATION_ENABLED = new DataColumn("WADMIN_EXCHANGE_OOF_INTEGRATION_ENABLED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_EXCHANGE_OOF_INTEGRATION_ENABLED);
			columnWADMIN_OFF_PEAK_SYNC_THRESHOLD = new DataColumn("WADMIN_OFF_PEAK_SYNC_THRESHOLD", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_OFF_PEAK_SYNC_THRESHOLD);
			columnWADMIN_DISABLED_SYNC_THRESHOLD = new DataColumn("WADMIN_DISABLED_SYNC_THRESHOLD", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_DISABLED_SYNC_THRESHOLD);
			columnWADMIN_PSMODE_OFF_PEAK_SYNC_JOB_UID = new DataColumn("WADMIN_PSMODE_OFF_PEAK_SYNC_JOB_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_PSMODE_OFF_PEAK_SYNC_JOB_UID);
			columnWADMIN_STAT_IMPORT_LINE_CLASSES = new DataColumn("WADMIN_STAT_IMPORT_LINE_CLASSES", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_STAT_IMPORT_LINE_CLASSES);
			columnWADMIN_DATABASE_CACHE_ENABLED = new DataColumn("WADMIN_DATABASE_CACHE_ENABLED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_DATABASE_CACHE_ENABLED);
			columnWADMIN_WSS_PWA_ADMIN_ROLE_ID = new DataColumn("WADMIN_WSS_PWA_ADMIN_ROLE_ID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_WSS_PWA_ADMIN_ROLE_ID);
			columnWADMIN_WSS_PWA_PROJECT_MANAGER_ROLE_ID = new DataColumn("WADMIN_WSS_PWA_PROJECT_MANAGER_ROLE_ID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_WSS_PWA_PROJECT_MANAGER_ROLE_ID);
			columnWADMIN_WSS_PWA_TEAM_MEMBER_ROLE_ID = new DataColumn("WADMIN_WSS_PWA_TEAM_MEMBER_ROLE_ID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_WSS_PWA_TEAM_MEMBER_ROLE_ID);
			columnWADMIN_WSS_PWA_READER_ROLE_ID = new DataColumn("WADMIN_WSS_PWA_READER_ROLE_ID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_WSS_PWA_READER_ROLE_ID);
			columnWADMIN_STAT_ALLOW_FREEFORM_PERIODS = new DataColumn("WADMIN_STAT_ALLOW_FREEFORM_PERIODS", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_STAT_ALLOW_FREEFORM_PERIODS);
			columnWADMIN_STAT_TIMESHEET_TIED = new DataColumn("WADMIN_STAT_TIMESHEET_TIED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_STAT_TIMESHEET_TIED);
			columnWADMIN_PROJECT_READ_LOCK_TIMEOUT_MILLIS = new DataColumn("WADMIN_PROJECT_READ_LOCK_TIMEOUT_MILLIS", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_PROJECT_READ_LOCK_TIMEOUT_MILLIS);
			columnWADMIN_PROJECT_WRITE_LOCK_TIMEOUT_MILLIS = new DataColumn("WADMIN_PROJECT_WRITE_LOCK_TIMEOUT_MILLIS", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_PROJECT_WRITE_LOCK_TIMEOUT_MILLIS);
			columnWADMIN_MAX_SQL_BATCH_SIZE = new DataColumn("WADMIN_MAX_SQL_BATCH_SIZE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_MAX_SQL_BATCH_SIZE);
			columnWADMIN_CORE_SQL_TIMEOUT = new DataColumn("WADMIN_CORE_SQL_TIMEOUT", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_CORE_SQL_TIMEOUT);
			columnWADMIN_MAX_SSP_BATCH_SIZE = new DataColumn("WADMIN_MAX_SSP_BATCH_SIZE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_MAX_SSP_BATCH_SIZE);
			columnWADMIN_USER_SYNC_SETTING = new DataColumn("WADMIN_USER_SYNC_SETTING", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_USER_SYNC_SETTING);
			columnWADMIN_AD_SYNC_REPLACE_CHAR = new DataColumn("WADMIN_AD_SYNC_REPLACE_CHAR", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_AD_SYNC_REPLACE_CHAR);
			columnWADMIN_SQL_BATCHING_ENABLED = new DataColumn("WADMIN_SQL_BATCHING_ENABLED", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_SQL_BATCHING_ENABLED);
			columnWADMIN_SQL_BATCHING_BUFFER_SIZE = new DataColumn("WADMIN_SQL_BATCHING_BUFFER_SIZE", typeof(long), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_SQL_BATCHING_BUFFER_SIZE);
			columnWADMIN_WSS_RESTRICT_WORKSPACE_CREATION = new DataColumn("WADMIN_WSS_RESTRICT_WORKSPACE_CREATION", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_WSS_RESTRICT_WORKSPACE_CREATION);
			columnWADMIN_FULL_SYNC_THRESHOLD = new DataColumn("WADMIN_FULL_SYNC_THRESHOLD", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_FULL_SYNC_THRESHOLD);
			columnTIMESHEET_CURRENT_VIEWSET_UID = new DataColumn("TIMESHEET_CURRENT_VIEWSET_UID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTIMESHEET_CURRENT_VIEWSET_UID);
			columnWADMIN_PERMISSION_MODE = new DataColumn("WADMIN_PERMISSION_MODE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_PERMISSION_MODE);
			columnWADMIN_SPPERMMODE_LAST_SYNC = new DataColumn("WADMIN_SPPERMMODE_LAST_SYNC", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_SPPERMMODE_LAST_SYNC);
			columnWADMIN_SITEMAP_CACHE_VERSION = new DataColumn("WADMIN_SITEMAP_CACHE_VERSION", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_SITEMAP_CACHE_VERSION);
			columnWADMIN_GROUPINGGANTT_CACHE_VERSION = new DataColumn("WADMIN_GROUPINGGANTT_CACHE_VERSION", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_GROUPINGGANTT_CACHE_VERSION);
			columnWADMIN_IS_PSPERMMODE_OFFPEAK_SYNC_ENABLED = new DataColumn("WADMIN_IS_PSPERMMODE_OFFPEAK_SYNC_ENABLED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_IS_PSPERMMODE_OFFPEAK_SYNC_ENABLED);
			columnWADMIN_SETTINGS_VERSION = new DataColumn("WADMIN_SETTINGS_VERSION", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_SETTINGS_VERSION);
			columnWADMIN_IS_UPDATING = new DataColumn("WADMIN_IS_UPDATING", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_IS_UPDATING);
			columnWADMIN_PROVISIONING_RESULT = new DataColumn("WADMIN_PROVISIONING_RESULT", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_PROVISIONING_RESULT);
			columnWADMIN_LOGICAL_READONLY = new DataColumn("WADMIN_LOGICAL_READONLY", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_LOGICAL_READONLY);
			columnWADMIN_OVER_QUOTA = new DataColumn("WADMIN_OVER_QUOTA", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_OVER_QUOTA);
			columnWADMIN_IS_DELETED = new DataColumn("WADMIN_IS_DELETED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_IS_DELETED);
			columnWADMIN_SYNC_TASKS_TO_TASKLIST = new DataColumn("WADMIN_SYNC_TASKS_TO_TASKLIST", typeof(byte), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_SYNC_TASKS_TO_TASKLIST);
			columnWADMIN_USE_ENGAGEMENTS = new DataColumn("WADMIN_USE_ENGAGEMENTS", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_USE_ENGAGEMENTS);
			columnWADMIN_IS_NOTIFICATION_ENABLED = new DataColumn("WADMIN_IS_NOTIFICATION_ENABLED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_IS_NOTIFICATION_ENABLED);
			columnWADMIN_TEAMTASK_MULTIASSIGN = new DataColumn("WADMIN_TEAMTASK_MULTIASSIGN", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_TEAMTASK_MULTIASSIGN);
			columnWADMIN_AUTOPUBLISH = new DataColumn("WADMIN_AUTOPUBLISH", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_AUTOPUBLISH);
			columnWADMIN_REPORTING_TP_SYNCMODE = new DataColumn("WADMIN_REPORTING_TP_SYNCMODE", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_REPORTING_TP_SYNCMODE);
			columnWADMIN_IS_LICENSE_SUSPENDED = new DataColumn("WADMIN_IS_LICENSE_SUSPENDED", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnWADMIN_IS_LICENSE_SUSPENDED);
			base.Constraints.Add(new UniqueConstraint("WebAdminDataSetKey1", new DataColumn[1] { columnWADMIN_UIDFAKE }, isPrimaryKey: true));
			columnWADMIN_UIDFAKE.AllowDBNull = false;
			columnWADMIN_UIDFAKE.Unique = true;
			columnWADMIN_AUTHENTICATION_TYPE.AllowDBNull = false;
			columnWADMIN_NEW_ACCOUNT_PRIVILEGE.AllowDBNull = false;
			columnWADMIN_IS_DELEGATION_ALLOWED.AllowDBNull = false;
			columnWADMIN_AUTH_REQUIRED_FOR_PUBLISH.AllowDBNull = false;
			columnWADMIN_WEEK_STARTS_ON.AllowDBNull = false;
			columnWADMIN_MIN_PASSWORD_LENGTH.AllowDBNull = false;
			columnWADMIN_DEFAULT_LANGUAGE.AllowDBNull = false;
			columnWADMIN_DEFAULT_TRACKING_METHOD.AllowDBNull = false;
			columnWADMIN_CAN_PUBLISH_CONSOLIDATED_PROJECTS.AllowDBNull = false;
			columnWADMIN_TRANS_HISTORY_DAYS.AllowDBNull = false;
			columnWADMIN_TIMESHEET_SPAN.AllowDBNull = false;
			columnWADMIN_WEEKLY_TIMESHEET_NUM_WEEKS.AllowDBNull = false;
			columnWADMIN_MONTHLY_REPORTS_PER_MONTH.AllowDBNull = false;
			columnWADMIN_MONTHLY_1PRD_1ST_START.AllowDBNull = false;
			columnWADMIN_MONTHLY_2PRDS_1ST_START.AllowDBNull = false;
			columnWADMIN_MONTHLY_2PRDS_1ST_END.AllowDBNull = false;
			columnWADMIN_MONTHLY_3PRDS_1ST_START.AllowDBNull = false;
			columnWADMIN_MONTHLY_3PRDS_1ST_END.AllowDBNull = false;
			columnWADMIN_MONTHLY_3PRDS_2ND_END.AllowDBNull = false;
			columnWADMIN_MAX_HOUR_PER_DAY.AllowDBNull = false;
			columnWADMIN_LOOKAHEAD.AllowDBNull = false;
			columnWADMIN_TIMEPERIOD_GRANULARITY.AllowDBNull = false;
			columnWADMIN_LICENSES.AllowDBNull = false;
			columnWADMIN_AUTO_CREATE_SUBWEBS.AllowDBNull = false;
			columnWADMIN_AUTO_ADD_USER_TO_SUBWEB.AllowDBNull = false;
			columnWADMIN_ENABLE_ENTERPRISE.AllowDBNull = false;
			columnWADMIN_DISPLAY_MASTER_IN_ENTERPRISE.AllowDBNull = false;
			columnWADMIN_ALLOW_LOCAL_BASE_CALS_IN_ENTERPRISE.AllowDBNull = false;
			columnWADMIN_SERVER_CURRENCY.AllowDBNull = false;
			columnWADMIN_ENFORCE_CURRENCY.AllowDBNull = false;
			columnWADMIN_INTRANET_SERVER_URL.AllowDBNull = false;
			columnWADMIN_EXTRANET_SERVER_URL.AllowDBNull = false;
			columnWADMIN_ONLY_PRO_PUBLISH.AllowDBNull = false;
			columnWADMIN_PROTECT_ACTUALS.AllowDBNull = false;
			columnWADMIN_BUILD_TEAM_BY_RBS.AllowDBNull = false;
			columnWADMIN_IS_HOSTED_ORG.AllowDBNull = false;
			columnWADMIN_TS_MODE_ENUM.AllowDBNull = false;
			columnWADMIN_TS_MIN_HR_PER_TS.AllowDBNull = false;
			columnWADMIN_TS_MAX_HR_PER_TS.AllowDBNull = false;
			columnWADMIN_TS_MAX_HR_PER_DAY.AllowDBNull = false;
			columnWADMIN_TS_HOURS_PER_DAY.AllowDBNull = false;
			columnWADMIN_TS_HOURS_PER_WEEK.AllowDBNull = false;
			columnWADMIN_TS_DEF_DISPLAY_ENUM.AllowDBNull = false;
			columnWADMIN_TS_OUTLOOK_DISPLAY_ENUM.AllowDBNull = false;
			columnWADMIN_TS_CREATE_MODE_ENUM.AllowDBNull = false;
			columnWADMIN_TS_REPORT_UNIT_ENUM.AllowDBNull = false;
			columnWADMIN_WEEK_START_ON_ENUM.AllowDBNull = false;
			columnWADMIN_STAT_LOOK_AHEAD.AllowDBNull = false;
			columnWADMIN_STAT_LOOK_AHEAD_PERIODS.AllowDBNull = false;
			columnWADMIN_TS_DEF_ENTRY_MODE_ENUM.AllowDBNull = false;
			columnWADMIN_STAT_PERIOD_TYPE.AllowDBNull = false;
			columnWADMIN_LIST_SEPARATOR.AllowDBNull = false;
			columnWADMIN_RES_SCHEDULED_TIME.AllowDBNull = false;
			columnWADMIN_RESPLAN_FTE.AllowDBNull = false;
			columnWADMIN_RESOURCE_CAPACITY_MONTHS_BEHIND.AllowDBNull = false;
			columnWADMIN_RESOURCE_CAPACITY_MONTHS_AHEAD.AllowDBNull = false;
			columnCREATED_DATE.AllowDBNull = false;
			columnMOD_DATE.AllowDBNull = false;
			columnCREATED_REV_COUNTER.AllowDBNull = false;
			columnMOD_REV_COUNTER.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WebAdminRow NewWebAdminRow()
		{
			return (WebAdminRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new WebAdminRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(WebAdminRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.WebAdminRowChanged != null)
			{
				this.WebAdminRowChanged(this, new WebAdminRowChangeEvent((WebAdminRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.WebAdminRowChanging != null)
			{
				this.WebAdminRowChanging(this, new WebAdminRowChangeEvent((WebAdminRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.WebAdminRowDeleted != null)
			{
				this.WebAdminRowDeleted(this, new WebAdminRowChangeEvent((WebAdminRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.WebAdminRowDeleting != null)
			{
				this.WebAdminRowDeleting(this, new WebAdminRowChangeEvent((WebAdminRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveWebAdminRow(WebAdminRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			WebAdminDataSet webAdminDataSet = new WebAdminDataSet();
			XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
			xmlSchemaAny.Namespace = "http://www.w3.org/2001/XMLSchema";
			xmlSchemaAny.MinOccurs = 0m;
			xmlSchemaAny.MaxOccurs = decimal.MaxValue;
			xmlSchemaAny.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny);
			XmlSchemaAny xmlSchemaAny2 = new XmlSchemaAny();
			xmlSchemaAny2.Namespace = "urn:schemas-microsoft-com:xml-diffgram-v1";
			xmlSchemaAny2.MinOccurs = 1m;
			xmlSchemaAny2.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny2);
			XmlSchemaAttribute xmlSchemaAttribute = new XmlSchemaAttribute();
			xmlSchemaAttribute.Name = "namespace";
			xmlSchemaAttribute.FixedValue = webAdminDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "WebAdminDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = webAdminDataSet.GetSchemaSerializable();
			if (xs.Contains(schemaSerializable.TargetNamespace))
			{
				MemoryStream memoryStream = new MemoryStream();
				MemoryStream memoryStream2 = new MemoryStream();
				try
				{
					XmlSchema xmlSchema = null;
					schemaSerializable.Write(memoryStream);
					IEnumerator enumerator = xs.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
					while (enumerator.MoveNext())
					{
						xmlSchema = (XmlSchema)enumerator.Current;
						memoryStream2.SetLength(0L);
						xmlSchema.Write(memoryStream2);
						if (memoryStream.Length == memoryStream2.Length)
						{
							memoryStream.Position = 0L;
							memoryStream2.Position = 0L;
							while (memoryStream.Position != memoryStream.Length && memoryStream.ReadByte() == memoryStream2.ReadByte())
							{
							}
							if (memoryStream.Position == memoryStream.Length)
							{
								return xmlSchemaComplexType;
							}
						}
					}
				}
				finally
				{
					memoryStream?.Close();
					memoryStream2?.Close();
				}
			}
			xs.Add(schemaSerializable);
			return xmlSchemaComplexType;
		}
	}

	public class WebAdminRow : DataRow
	{
		private WebAdminDataTable tableWebAdmin;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WADMIN_UIDFAKE
		{
			get
			{
				return (Guid)base[tableWebAdmin.WADMIN_UIDFAKEColumn];
			}
			set
			{
				base[tableWebAdmin.WADMIN_UIDFAKEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_AUTHENTICATION_TYPE
		{
			get
			{
				return (int)base[tableWebAdmin.WADMIN_AUTHENTICATION_TYPEColumn];
			}
			set
			{
				base[tableWebAdmin.WADMIN_AUTHENTICATION_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_NEW_ACCOUNT_PRIVILEGE
		{
			get
			{
				return (int)base[tableWebAdmin.WADMIN_NEW_ACCOUNT_PRIVILEGEColumn];
			}
			set
			{
				base[tableWebAdmin.WADMIN_NEW_ACCOUNT_PRIVILEGEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WADMIN_IS_DELEGATION_ALLOWED
		{
			get
			{
				return (byte)base[tableWebAdmin.WADMIN_IS_DELEGATION_ALLOWEDColumn];
			}
			set
			{
				base[tableWebAdmin.WADMIN_IS_DELEGATION_ALLOWEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WADMIN_AUTH_REQUIRED_FOR_PUBLISH
		{
			get
			{
				return (byte)base[tableWebAdmin.WADMIN_AUTH_REQUIRED_FOR_PUBLISHColumn];
			}
			set
			{
				base[tableWebAdmin.WADMIN_AUTH_REQUIRED_FOR_PUBLISHColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_WEEK_STARTS_ON
		{
			get
			{
				return (int)base[tableWebAdmin.WADMIN_WEEK_STARTS_ONColumn];
			}
			set
			{
				base[tableWebAdmin.WADMIN_WEEK_STARTS_ONColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_MIN_PASSWORD_LENGTH
		{
			get
			{
				return (int)base[tableWebAdmin.WADMIN_MIN_PASSWORD_LENGTHColumn];
			}
			set
			{
				base[tableWebAdmin.WADMIN_MIN_PASSWORD_LENGTHColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WADMIN_NTFY_FROM_EMAIL
		{
			get
			{
				try
				{
					return (string)base[tableWebAdmin.WADMIN_NTFY_FROM_EMAILColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_NTFY_FROM_EMAIL' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_NTFY_FROM_EMAILColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WADMIN_NTFY_EMAIL_TRAILER
		{
			get
			{
				try
				{
					return (string)base[tableWebAdmin.WADMIN_NTFY_EMAIL_TRAILERColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_NTFY_EMAIL_TRAILER' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_NTFY_EMAIL_TRAILERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WADMIN_ORG_EMAIL_ADDRESS
		{
			get
			{
				try
				{
					return (string)base[tableWebAdmin.WADMIN_ORG_EMAIL_ADDRESSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_ORG_EMAIL_ADDRESS' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_ORG_EMAIL_ADDRESSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WADMIN_EMAIL_CHARSET
		{
			get
			{
				try
				{
					return (string)base[tableWebAdmin.WADMIN_EMAIL_CHARSETColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_EMAIL_CHARSET' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_EMAIL_CHARSETColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_DEFAULT_LANGUAGE
		{
			get
			{
				return (int)base[tableWebAdmin.WADMIN_DEFAULT_LANGUAGEColumn];
			}
			set
			{
				base[tableWebAdmin.WADMIN_DEFAULT_LANGUAGEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_DEFAULT_TRACKING_METHOD
		{
			get
			{
				return (int)base[tableWebAdmin.WADMIN_DEFAULT_TRACKING_METHODColumn];
			}
			set
			{
				base[tableWebAdmin.WADMIN_DEFAULT_TRACKING_METHODColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WADMIN_CAN_PUBLISH_CONSOLIDATED_PROJECTS
		{
			get
			{
				return (byte)base[tableWebAdmin.WADMIN_CAN_PUBLISH_CONSOLIDATED_PROJECTSColumn];
			}
			set
			{
				base[tableWebAdmin.WADMIN_CAN_PUBLISH_CONSOLIDATED_PROJECTSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WADMIN_IS_TRACKING_METHOD_LOCKED
		{
			get
			{
				try
				{
					return (bool)base[tableWebAdmin.WADMIN_IS_TRACKING_METHOD_LOCKEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_IS_TRACKING_METHOD_LOCKED' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_IS_TRACKING_METHOD_LOCKEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_TRANS_HISTORY_DAYS
		{
			get
			{
				return (int)base[tableWebAdmin.WADMIN_TRANS_HISTORY_DAYSColumn];
			}
			set
			{
				base[tableWebAdmin.WADMIN_TRANS_HISTORY_DAYSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WADMIN_TIMESHEET_SPAN
		{
			get
			{
				return (byte)base[tableWebAdmin.WADMIN_TIMESHEET_SPANColumn];
			}
			set
			{
				base[tableWebAdmin.WADMIN_TIMESHEET_SPANColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WADMIN_WEEKLY_TIMESHEET_NUM_WEEKS
		{
			get
			{
				return (byte)base[tableWebAdmin.WADMIN_WEEKLY_TIMESHEET_NUM_WEEKSColumn];
			}
			set
			{
				base[tableWebAdmin.WADMIN_WEEKLY_TIMESHEET_NUM_WEEKSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WADMIN_MONTHLY_REPORTS_PER_MONTH
		{
			get
			{
				return (byte)base[tableWebAdmin.WADMIN_MONTHLY_REPORTS_PER_MONTHColumn];
			}
			set
			{
				base[tableWebAdmin.WADMIN_MONTHLY_REPORTS_PER_MONTHColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WADMIN_MONTHLY_1PRD_1ST_START
		{
			get
			{
				return (byte)base[tableWebAdmin.WADMIN_MONTHLY_1PRD_1ST_STARTColumn];
			}
			set
			{
				base[tableWebAdmin.WADMIN_MONTHLY_1PRD_1ST_STARTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WADMIN_MONTHLY_2PRDS_1ST_START
		{
			get
			{
				return (byte)base[tableWebAdmin.WADMIN_MONTHLY_2PRDS_1ST_STARTColumn];
			}
			set
			{
				base[tableWebAdmin.WADMIN_MONTHLY_2PRDS_1ST_STARTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WADMIN_MONTHLY_2PRDS_1ST_END
		{
			get
			{
				return (byte)base[tableWebAdmin.WADMIN_MONTHLY_2PRDS_1ST_ENDColumn];
			}
			set
			{
				base[tableWebAdmin.WADMIN_MONTHLY_2PRDS_1ST_ENDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WADMIN_MONTHLY_3PRDS_1ST_START
		{
			get
			{
				return (byte)base[tableWebAdmin.WADMIN_MONTHLY_3PRDS_1ST_STARTColumn];
			}
			set
			{
				base[tableWebAdmin.WADMIN_MONTHLY_3PRDS_1ST_STARTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WADMIN_MONTHLY_3PRDS_1ST_END
		{
			get
			{
				return (byte)base[tableWebAdmin.WADMIN_MONTHLY_3PRDS_1ST_ENDColumn];
			}
			set
			{
				base[tableWebAdmin.WADMIN_MONTHLY_3PRDS_1ST_ENDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WADMIN_MONTHLY_3PRDS_2ND_END
		{
			get
			{
				return (byte)base[tableWebAdmin.WADMIN_MONTHLY_3PRDS_2ND_ENDColumn];
			}
			set
			{
				base[tableWebAdmin.WADMIN_MONTHLY_3PRDS_2ND_ENDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal WADMIN_MAX_HOUR_PER_DAY
		{
			get
			{
				return (decimal)base[tableWebAdmin.WADMIN_MAX_HOUR_PER_DAYColumn];
			}
			set
			{
				base[tableWebAdmin.WADMIN_MAX_HOUR_PER_DAYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_LOOKAHEAD
		{
			get
			{
				return (int)base[tableWebAdmin.WADMIN_LOOKAHEADColumn];
			}
			set
			{
				base[tableWebAdmin.WADMIN_LOOKAHEADColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WADMIN_TIMEPERIOD_GRANULARITY
		{
			get
			{
				return (byte)base[tableWebAdmin.WADMIN_TIMEPERIOD_GRANULARITYColumn];
			}
			set
			{
				base[tableWebAdmin.WADMIN_TIMEPERIOD_GRANULARITYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_LICENSES
		{
			get
			{
				return (int)base[tableWebAdmin.WADMIN_LICENSESColumn];
			}
			set
			{
				base[tableWebAdmin.WADMIN_LICENSESColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WADMIN_AUTO_CREATE_SUBWEBS
		{
			get
			{
				return (byte)base[tableWebAdmin.WADMIN_AUTO_CREATE_SUBWEBSColumn];
			}
			set
			{
				base[tableWebAdmin.WADMIN_AUTO_CREATE_SUBWEBSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WADMIN_AUTO_ADD_USER_TO_SUBWEB
		{
			get
			{
				return (byte)base[tableWebAdmin.WADMIN_AUTO_ADD_USER_TO_SUBWEBColumn];
			}
			set
			{
				base[tableWebAdmin.WADMIN_AUTO_ADD_USER_TO_SUBWEBColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WADMIN_CURRENT_STS_SERVER_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableWebAdmin.WADMIN_CURRENT_STS_SERVER_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_CURRENT_STS_SERVER_UID' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_CURRENT_STS_SERVER_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WADMIN_DEFAULT_SITE_COLLECTION
		{
			get
			{
				try
				{
					return (string)base[tableWebAdmin.WADMIN_DEFAULT_SITE_COLLECTIONColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_DEFAULT_SITE_COLLECTION' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_DEFAULT_SITE_COLLECTIONColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WADMIN_ENABLE_ENTERPRISE
		{
			get
			{
				return (byte)base[tableWebAdmin.WADMIN_ENABLE_ENTERPRISEColumn];
			}
			set
			{
				base[tableWebAdmin.WADMIN_ENABLE_ENTERPRISEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WADMIN_DISPLAY_MASTER_IN_ENTERPRISE
		{
			get
			{
				return (byte)base[tableWebAdmin.WADMIN_DISPLAY_MASTER_IN_ENTERPRISEColumn];
			}
			set
			{
				base[tableWebAdmin.WADMIN_DISPLAY_MASTER_IN_ENTERPRISEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WADMIN_ALLOW_LOCAL_BASE_CALS_IN_ENTERPRISE
		{
			get
			{
				return (byte)base[tableWebAdmin.WADMIN_ALLOW_LOCAL_BASE_CALS_IN_ENTERPRISEColumn];
			}
			set
			{
				base[tableWebAdmin.WADMIN_ALLOW_LOCAL_BASE_CALS_IN_ENTERPRISEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WADMIN_SERVER_CURRENCY
		{
			get
			{
				return (string)base[tableWebAdmin.WADMIN_SERVER_CURRENCYColumn];
			}
			set
			{
				base[tableWebAdmin.WADMIN_SERVER_CURRENCYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WADMIN_ENFORCE_CURRENCY
		{
			get
			{
				return (byte)base[tableWebAdmin.WADMIN_ENFORCE_CURRENCYColumn];
			}
			set
			{
				base[tableWebAdmin.WADMIN_ENFORCE_CURRENCYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime WADMIN_LAST_STS_ADMIN_SYNCH_TIME
		{
			get
			{
				try
				{
					return (DateTime)base[tableWebAdmin.WADMIN_LAST_STS_ADMIN_SYNCH_TIMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_LAST_STS_ADMIN_SYNCH_TIME' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_LAST_STS_ADMIN_SYNCH_TIMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WADMIN_SMTP_SERVER_NAME
		{
			get
			{
				try
				{
					return (string)base[tableWebAdmin.WADMIN_SMTP_SERVER_NAMEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_SMTP_SERVER_NAME' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_SMTP_SERVER_NAMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_SMTP_SERVER_PORT
		{
			get
			{
				try
				{
					return (int)base[tableWebAdmin.WADMIN_SMTP_SERVER_PORTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_SMTP_SERVER_PORT' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_SMTP_SERVER_PORTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WADMIN_INTRANET_SERVER_URL
		{
			get
			{
				return (string)base[tableWebAdmin.WADMIN_INTRANET_SERVER_URLColumn];
			}
			set
			{
				base[tableWebAdmin.WADMIN_INTRANET_SERVER_URLColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WADMIN_EXTRANET_SERVER_URL
		{
			get
			{
				return (string)base[tableWebAdmin.WADMIN_EXTRANET_SERVER_URLColumn];
			}
			set
			{
				base[tableWebAdmin.WADMIN_EXTRANET_SERVER_URLColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WADMIN_ONLY_PRO_PUBLISH
		{
			get
			{
				return (byte)base[tableWebAdmin.WADMIN_ONLY_PRO_PUBLISHColumn];
			}
			set
			{
				base[tableWebAdmin.WADMIN_ONLY_PRO_PUBLISHColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WADMIN_PROTECT_ACTUALS
		{
			get
			{
				return (byte)base[tableWebAdmin.WADMIN_PROTECT_ACTUALSColumn];
			}
			set
			{
				base[tableWebAdmin.WADMIN_PROTECT_ACTUALSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_STS_TEMPLATE_LCID
		{
			get
			{
				try
				{
					return (int)base[tableWebAdmin.WADMIN_STS_TEMPLATE_LCIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_STS_TEMPLATE_LCID' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_STS_TEMPLATE_LCIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WADMIN_STS_TEMPLATE_ID
		{
			get
			{
				try
				{
					return (string)base[tableWebAdmin.WADMIN_STS_TEMPLATE_IDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_STS_TEMPLATE_ID' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_STS_TEMPLATE_IDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WADMIN_STS_PRIMARY_OWNER_EMAIL
		{
			get
			{
				try
				{
					return (string)base[tableWebAdmin.WADMIN_STS_PRIMARY_OWNER_EMAILColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_STS_PRIMARY_OWNER_EMAIL' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_STS_PRIMARY_OWNER_EMAILColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WADMIN_BUILD_TEAM_BY_RBS
		{
			get
			{
				return (byte)base[tableWebAdmin.WADMIN_BUILD_TEAM_BY_RBSColumn];
			}
			set
			{
				base[tableWebAdmin.WADMIN_BUILD_TEAM_BY_RBSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WADMIN_IS_HOSTED_ORG
		{
			get
			{
				return (byte)base[tableWebAdmin.WADMIN_IS_HOSTED_ORGColumn];
			}
			set
			{
				base[tableWebAdmin.WADMIN_IS_HOSTED_ORGColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WADMIN_USE_BASELINE_SUMMARY_DATA
		{
			get
			{
				try
				{
					return (byte)base[tableWebAdmin.WADMIN_USE_BASELINE_SUMMARY_DATAColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_USE_BASELINE_SUMMARY_DATA' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_USE_BASELINE_SUMMARY_DATAColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WADMIN_PROJECT_BUILD
		{
			get
			{
				try
				{
					return (string)base[tableWebAdmin.WADMIN_PROJECT_BUILDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_PROJECT_BUILD' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_PROJECT_BUILDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WADMIN_TS_MODE_ENUM
		{
			get
			{
				return (byte)base[tableWebAdmin.WADMIN_TS_MODE_ENUMColumn];
			}
			set
			{
				base[tableWebAdmin.WADMIN_TS_MODE_ENUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WADMIN_TS_IS_UNVERS_TASK_ALLOWED
		{
			get
			{
				try
				{
					return (bool)base[tableWebAdmin.WADMIN_TS_IS_UNVERS_TASK_ALLOWEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_TS_IS_UNVERS_TASK_ALLOWED' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_TS_IS_UNVERS_TASK_ALLOWEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WADMIN_TS_PROJECT_MANAGER_COORDINATION
		{
			get
			{
				try
				{
					return (bool)base[tableWebAdmin.WADMIN_TS_PROJECT_MANAGER_COORDINATIONColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_TS_PROJECT_MANAGER_COORDINATION' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_TS_PROJECT_MANAGER_COORDINATIONColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WADMIN_TS_PROJECT_MANAGER_APPROVAL
		{
			get
			{
				try
				{
					return (bool)base[tableWebAdmin.WADMIN_TS_PROJECT_MANAGER_APPROVALColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_TS_PROJECT_MANAGER_APPROVAL' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_TS_PROJECT_MANAGER_APPROVALColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_TS_MAXIMUM_LINE_ITEMS
		{
			get
			{
				try
				{
					return (int)base[tableWebAdmin.WADMIN_TS_MAXIMUM_LINE_ITEMSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_TS_MAXIMUM_LINE_ITEMS' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_TS_MAXIMUM_LINE_ITEMSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WADMIN_TS_IS_AUDIT_ENABLED
		{
			get
			{
				try
				{
					return (bool)base[tableWebAdmin.WADMIN_TS_IS_AUDIT_ENABLEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_TS_IS_AUDIT_ENABLED' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_TS_IS_AUDIT_ENABLEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WADMIN_TS_IS_FUTURE_REP_ALLOWED
		{
			get
			{
				try
				{
					return (bool)base[tableWebAdmin.WADMIN_TS_IS_FUTURE_REP_ALLOWEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_TS_IS_FUTURE_REP_ALLOWED' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_TS_IS_FUTURE_REP_ALLOWEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WADMIN_TS_FIXED_APPROVAL_ROUTING
		{
			get
			{
				try
				{
					return (bool)base[tableWebAdmin.WADMIN_TS_FIXED_APPROVAL_ROUTINGColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_TS_FIXED_APPROVAL_ROUTING' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_TS_FIXED_APPROVAL_ROUTINGColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WADMIN_TS_TIED_MODE
		{
			get
			{
				try
				{
					return (bool)base[tableWebAdmin.WADMIN_TS_TIED_MODEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_TS_TIED_MODE' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_TS_TIED_MODEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal WADMIN_TS_MIN_HR_PER_TS
		{
			get
			{
				return (decimal)base[tableWebAdmin.WADMIN_TS_MIN_HR_PER_TSColumn];
			}
			set
			{
				base[tableWebAdmin.WADMIN_TS_MIN_HR_PER_TSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal WADMIN_TS_MAX_HR_PER_TS
		{
			get
			{
				return (decimal)base[tableWebAdmin.WADMIN_TS_MAX_HR_PER_TSColumn];
			}
			set
			{
				base[tableWebAdmin.WADMIN_TS_MAX_HR_PER_TSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal WADMIN_TS_MAX_HR_PER_DAY
		{
			get
			{
				return (decimal)base[tableWebAdmin.WADMIN_TS_MAX_HR_PER_DAYColumn];
			}
			set
			{
				base[tableWebAdmin.WADMIN_TS_MAX_HR_PER_DAYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal WADMIN_TS_HOURS_PER_DAY
		{
			get
			{
				return (decimal)base[tableWebAdmin.WADMIN_TS_HOURS_PER_DAYColumn];
			}
			set
			{
				base[tableWebAdmin.WADMIN_TS_HOURS_PER_DAYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal WADMIN_TS_HOURS_PER_WEEK
		{
			get
			{
				return (decimal)base[tableWebAdmin.WADMIN_TS_HOURS_PER_WEEKColumn];
			}
			set
			{
				base[tableWebAdmin.WADMIN_TS_HOURS_PER_WEEKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WADMIN_TS_DEF_DISPLAY_ENUM
		{
			get
			{
				return (byte)base[tableWebAdmin.WADMIN_TS_DEF_DISPLAY_ENUMColumn];
			}
			set
			{
				base[tableWebAdmin.WADMIN_TS_DEF_DISPLAY_ENUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WADMIN_TS_OUTLOOK_DISPLAY_ENUM
		{
			get
			{
				return (byte)base[tableWebAdmin.WADMIN_TS_OUTLOOK_DISPLAY_ENUMColumn];
			}
			set
			{
				base[tableWebAdmin.WADMIN_TS_OUTLOOK_DISPLAY_ENUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WADMIN_TS_CREATE_MODE_ENUM
		{
			get
			{
				return (byte)base[tableWebAdmin.WADMIN_TS_CREATE_MODE_ENUMColumn];
			}
			set
			{
				base[tableWebAdmin.WADMIN_TS_CREATE_MODE_ENUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WADMIN_TS_REPORT_UNIT_ENUM
		{
			get
			{
				return (byte)base[tableWebAdmin.WADMIN_TS_REPORT_UNIT_ENUMColumn];
			}
			set
			{
				base[tableWebAdmin.WADMIN_TS_REPORT_UNIT_ENUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WADMIN_WEEK_START_ON_ENUM
		{
			get
			{
				return (byte)base[tableWebAdmin.WADMIN_WEEK_START_ON_ENUMColumn];
			}
			set
			{
				base[tableWebAdmin.WADMIN_WEEK_START_ON_ENUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal WADMIN_STAT_MAX_HR_PER_DAY
		{
			get
			{
				try
				{
					return (decimal)base[tableWebAdmin.WADMIN_STAT_MAX_HR_PER_DAYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_STAT_MAX_HR_PER_DAY' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_STAT_MAX_HR_PER_DAYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal WADMIN_STAT_MAX_HR_PER_TASK
		{
			get
			{
				try
				{
					return (decimal)base[tableWebAdmin.WADMIN_STAT_MAX_HR_PER_TASKColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_STAT_MAX_HR_PER_TASK' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_STAT_MAX_HR_PER_TASKColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_STAT_LOOK_AHEAD
		{
			get
			{
				return (int)base[tableWebAdmin.WADMIN_STAT_LOOK_AHEADColumn];
			}
			set
			{
				base[tableWebAdmin.WADMIN_STAT_LOOK_AHEADColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_STAT_LOOK_AHEAD_PERIODS
		{
			get
			{
				return (int)base[tableWebAdmin.WADMIN_STAT_LOOK_AHEAD_PERIODSColumn];
			}
			set
			{
				base[tableWebAdmin.WADMIN_STAT_LOOK_AHEAD_PERIODSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WADMIN_STAT_REP_SCHED_ENUM
		{
			get
			{
				try
				{
					return (byte)base[tableWebAdmin.WADMIN_STAT_REP_SCHED_ENUMColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_STAT_REP_SCHED_ENUM' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_STAT_REP_SCHED_ENUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WADMIN_STAT_SPAN_MODE_ENUM
		{
			get
			{
				try
				{
					return (byte)base[tableWebAdmin.WADMIN_STAT_SPAN_MODE_ENUMColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_STAT_SPAN_MODE_ENUM' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_STAT_SPAN_MODE_ENUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WADMIN_TS_DEF_ENTRY_MODE_ENUM
		{
			get
			{
				return (byte)base[tableWebAdmin.WADMIN_TS_DEF_ENTRY_MODE_ENUMColumn];
			}
			set
			{
				base[tableWebAdmin.WADMIN_TS_DEF_ENTRY_MODE_ENUMColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WADMIN_STAT_PROT_ACT
		{
			get
			{
				try
				{
					return (bool)base[tableWebAdmin.WADMIN_STAT_PROT_ACTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_STAT_PROT_ACT' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_STAT_PROT_ACTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WADMIN_STAT_PERIOD_TYPE
		{
			get
			{
				return (byte)base[tableWebAdmin.WADMIN_STAT_PERIOD_TYPEColumn];
			}
			set
			{
				base[tableWebAdmin.WADMIN_STAT_PERIOD_TYPEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WADMIN_STAT_ENABLE_DOWNLOAD
		{
			get
			{
				try
				{
					return (bool)base[tableWebAdmin.WADMIN_STAT_ENABLE_DOWNLOADColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_STAT_ENABLE_DOWNLOAD' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_STAT_ENABLE_DOWNLOADColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_STAT_NUM_WK_SPANNED
		{
			get
			{
				try
				{
					return (int)base[tableWebAdmin.WADMIN_STAT_NUM_WK_SPANNEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_STAT_NUM_WK_SPANNED' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_STAT_NUM_WK_SPANNEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_STAT_NUM_UPDATES_PER_MONTH
		{
			get
			{
				try
				{
					return (int)base[tableWebAdmin.WADMIN_STAT_NUM_UPDATES_PER_MONTHColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_STAT_NUM_UPDATES_PER_MONTH' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_STAT_NUM_UPDATES_PER_MONTHColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_STAT_1PRD_1ST_START
		{
			get
			{
				try
				{
					return (int)base[tableWebAdmin.WADMIN_STAT_1PRD_1ST_STARTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_STAT_1PRD_1ST_START' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_STAT_1PRD_1ST_STARTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_STAT_2PRD_1ST_START
		{
			get
			{
				try
				{
					return (int)base[tableWebAdmin.WADMIN_STAT_2PRD_1ST_STARTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_STAT_2PRD_1ST_START' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_STAT_2PRD_1ST_STARTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_STAT_2PRD_1ST_END
		{
			get
			{
				try
				{
					return (int)base[tableWebAdmin.WADMIN_STAT_2PRD_1ST_ENDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_STAT_2PRD_1ST_END' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_STAT_2PRD_1ST_ENDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_STAT_3PRD_1ST_START
		{
			get
			{
				try
				{
					return (int)base[tableWebAdmin.WADMIN_STAT_3PRD_1ST_STARTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_STAT_3PRD_1ST_START' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_STAT_3PRD_1ST_STARTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_STAT_3PRD_1ST_END
		{
			get
			{
				try
				{
					return (int)base[tableWebAdmin.WADMIN_STAT_3PRD_1ST_ENDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_STAT_3PRD_1ST_END' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_STAT_3PRD_1ST_ENDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_STAT_3PRD_2ND_END
		{
			get
			{
				try
				{
					return (int)base[tableWebAdmin.WADMIN_STAT_3PRD_2ND_ENDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_STAT_3PRD_2ND_END' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_STAT_3PRD_2ND_ENDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WADMIN_LIST_SEPARATOR
		{
			get
			{
				return (string)base[tableWebAdmin.WADMIN_LIST_SEPARATORColumn];
			}
			set
			{
				base[tableWebAdmin.WADMIN_LIST_SEPARATORColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WADMIN_ACTIVE_CACHE_DIR
		{
			get
			{
				try
				{
					return (string)base[tableWebAdmin.WADMIN_ACTIVE_CACHE_DIRColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_ACTIVE_CACHE_DIR' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_ACTIVE_CACHE_DIRColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_ACTIVE_CACHE_MAX_SIZE_MB
		{
			get
			{
				try
				{
					return (int)base[tableWebAdmin.WADMIN_ACTIVE_CACHE_MAX_SIZE_MBColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_ACTIVE_CACHE_MAX_SIZE_MB' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_ACTIVE_CACHE_MAX_SIZE_MBColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public long WADMIN_RES_SCHEDULED_TIME
		{
			get
			{
				return (long)base[tableWebAdmin.WADMIN_RES_SCHEDULED_TIMEColumn];
			}
			set
			{
				base[tableWebAdmin.WADMIN_RES_SCHEDULED_TIMEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal WADMIN_RESPLAN_FTE
		{
			get
			{
				return (decimal)base[tableWebAdmin.WADMIN_RESPLAN_FTEColumn];
			}
			set
			{
				base[tableWebAdmin.WADMIN_RESPLAN_FTEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_RESOURCE_CAPACITY_MONTHS_BEHIND
		{
			get
			{
				return (int)base[tableWebAdmin.WADMIN_RESOURCE_CAPACITY_MONTHS_BEHINDColumn];
			}
			set
			{
				base[tableWebAdmin.WADMIN_RESOURCE_CAPACITY_MONTHS_BEHINDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_RESOURCE_CAPACITY_MONTHS_AHEAD
		{
			get
			{
				return (int)base[tableWebAdmin.WADMIN_RESOURCE_CAPACITY_MONTHS_AHEADColumn];
			}
			set
			{
				base[tableWebAdmin.WADMIN_RESOURCE_CAPACITY_MONTHS_AHEADColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WADMIN_RESOURCE_CAPACITY_JOB_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableWebAdmin.WADMIN_RESOURCE_CAPACITY_JOB_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_RESOURCE_CAPACITY_JOB_UID' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_RESOURCE_CAPACITY_JOB_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WADMIN_REMINDER_TIMER_JOB_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableWebAdmin.WADMIN_REMINDER_TIMER_JOB_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_REMINDER_TIMER_JOB_UID' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_REMINDER_TIMER_JOB_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WADMIN_USE_PROJECT_STATE
		{
			get
			{
				try
				{
					return (bool)base[tableWebAdmin.WADMIN_USE_PROJECT_STATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_USE_PROJECT_STATE' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_USE_PROJECT_STATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WADMIN_SHOW_WSS_NAV_LINKS
		{
			get
			{
				try
				{
					return (bool)base[tableWebAdmin.WADMIN_SHOW_WSS_NAV_LINKSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_SHOW_WSS_NAV_LINKS' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_SHOW_WSS_NAV_LINKSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WADMIN_ALWAYS_EXPAND_NAV_LINKS
		{
			get
			{
				try
				{
					return (bool)base[tableWebAdmin.WADMIN_ALWAYS_EXPAND_NAV_LINKSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_ALWAYS_EXPAND_NAV_LINKS' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_ALWAYS_EXPAND_NAV_LINKSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WADMIN_WORKFLOW_PROXY_ACCT
		{
			get
			{
				try
				{
					return (string)base[tableWebAdmin.WADMIN_WORKFLOW_PROXY_ACCTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_WORKFLOW_PROXY_ACCT' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_WORKFLOW_PROXY_ACCTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WADMIN_WORKFLOW_PROXY_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableWebAdmin.WADMIN_WORKFLOW_PROXY_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_WORKFLOW_PROXY_UID' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_WORKFLOW_PROXY_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WADMIN_WORKFLOW_PROXY_WINDOWS
		{
			get
			{
				try
				{
					return (bool)base[tableWebAdmin.WADMIN_WORKFLOW_PROXY_WINDOWSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_WORKFLOW_PROXY_WINDOWS' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_WORKFLOW_PROXY_WINDOWSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WADMIN_WORKFLOW_PROXY_MOD_BY
		{
			get
			{
				try
				{
					return (string)base[tableWebAdmin.WADMIN_WORKFLOW_PROXY_MOD_BYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_WORKFLOW_PROXY_MOD_BY' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_WORKFLOW_PROXY_MOD_BYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime WADMIN_WORKFLOW_PROXY_MOD_DATE
		{
			get
			{
				try
				{
					return (DateTime)base[tableWebAdmin.WADMIN_WORKFLOW_PROXY_MOD_DATEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_WORKFLOW_PROXY_MOD_DATE' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_WORKFLOW_PROXY_MOD_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime CREATED_DATE
		{
			get
			{
				return (DateTime)base[tableWebAdmin.CREATED_DATEColumn];
			}
			set
			{
				base[tableWebAdmin.CREATED_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime MOD_DATE
		{
			get
			{
				return (DateTime)base[tableWebAdmin.MOD_DATEColumn];
			}
			set
			{
				base[tableWebAdmin.MOD_DATEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int CREATED_REV_COUNTER
		{
			get
			{
				return (int)base[tableWebAdmin.CREATED_REV_COUNTERColumn];
			}
			set
			{
				base[tableWebAdmin.CREATED_REV_COUNTERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int MOD_REV_COUNTER
		{
			get
			{
				return (int)base[tableWebAdmin.MOD_REV_COUNTERColumn];
			}
			set
			{
				base[tableWebAdmin.MOD_REV_COUNTERColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_SERVER_FLAGS
		{
			get
			{
				try
				{
					return (int)base[tableWebAdmin.WADMIN_SERVER_FLAGSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_SERVER_FLAGS' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_SERVER_FLAGSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WADMIN_MIN_WINPROJ_BUILD_NUMBERS
		{
			get
			{
				try
				{
					return (string)base[tableWebAdmin.WADMIN_MIN_WINPROJ_BUILD_NUMBERSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_MIN_WINPROJ_BUILD_NUMBERS' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_MIN_WINPROJ_BUILD_NUMBERSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WADMIN_EXCHANGE_INTEGRATION_ENABLED
		{
			get
			{
				try
				{
					return (bool)base[tableWebAdmin.WADMIN_EXCHANGE_INTEGRATION_ENABLEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_EXCHANGE_INTEGRATION_ENABLED' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_EXCHANGE_INTEGRATION_ENABLEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WADMIN_EXCHANGE_URL_REFRESH_JOB_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableWebAdmin.WADMIN_EXCHANGE_URL_REFRESH_JOB_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_EXCHANGE_URL_REFRESH_JOB_UID' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_EXCHANGE_URL_REFRESH_JOB_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WADMIN_EXCHANGE_SUBSCRIPTION_REFRESH_JOB_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableWebAdmin.WADMIN_EXCHANGE_SUBSCRIPTION_REFRESH_JOB_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_EXCHANGE_SUBSCRIPTION_REFRESH_JOB_UID' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_EXCHANGE_SUBSCRIPTION_REFRESH_JOB_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WADMIN_EXCHANGE_CALENDAR_OOF_SYNC_JOB_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableWebAdmin.WADMIN_EXCHANGE_CALENDAR_OOF_SYNC_JOB_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_EXCHANGE_CALENDAR_OOF_SYNC_JOB_UID' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_EXCHANGE_CALENDAR_OOF_SYNC_JOB_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WADMIN_PUBLISH_MANUAL_TASKS
		{
			get
			{
				try
				{
					return (bool)base[tableWebAdmin.WADMIN_PUBLISH_MANUAL_TASKSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_PUBLISH_MANUAL_TASKS' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_PUBLISH_MANUAL_TASKSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WADMIN_SERVER_DEFAULT_TASK_MODE
		{
			get
			{
				try
				{
					return (bool)base[tableWebAdmin.WADMIN_SERVER_DEFAULT_TASK_MODEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_SERVER_DEFAULT_TASK_MODE' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_SERVER_DEFAULT_TASK_MODEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WADMIN_LOCK_PRO_DEFAULT_TASK_MODE
		{
			get
			{
				try
				{
					return (bool)base[tableWebAdmin.WADMIN_LOCK_PRO_DEFAULT_TASK_MODEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_LOCK_PRO_DEFAULT_TASK_MODE' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_LOCK_PRO_DEFAULT_TASK_MODEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WADMIN_TS_ALLOW_PROJECT_LEVEL
		{
			get
			{
				try
				{
					return (bool)base[tableWebAdmin.WADMIN_TS_ALLOW_PROJECT_LEVELColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_TS_ALLOW_PROJECT_LEVEL' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_TS_ALLOW_PROJECT_LEVELColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WADMIN_EXCHANGE_OOF_INTEGRATION_ENABLED
		{
			get
			{
				try
				{
					return (bool)base[tableWebAdmin.WADMIN_EXCHANGE_OOF_INTEGRATION_ENABLEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_EXCHANGE_OOF_INTEGRATION_ENABLED' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_EXCHANGE_OOF_INTEGRATION_ENABLEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_OFF_PEAK_SYNC_THRESHOLD
		{
			get
			{
				try
				{
					return (int)base[tableWebAdmin.WADMIN_OFF_PEAK_SYNC_THRESHOLDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_OFF_PEAK_SYNC_THRESHOLD' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_OFF_PEAK_SYNC_THRESHOLDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_DISABLED_SYNC_THRESHOLD
		{
			get
			{
				try
				{
					return (int)base[tableWebAdmin.WADMIN_DISABLED_SYNC_THRESHOLDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_DISABLED_SYNC_THRESHOLD' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_DISABLED_SYNC_THRESHOLDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WADMIN_PSMODE_OFF_PEAK_SYNC_JOB_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableWebAdmin.WADMIN_PSMODE_OFF_PEAK_SYNC_JOB_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_PSMODE_OFF_PEAK_SYNC_JOB_UID' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_PSMODE_OFF_PEAK_SYNC_JOB_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WADMIN_STAT_IMPORT_LINE_CLASSES
		{
			get
			{
				try
				{
					return (bool)base[tableWebAdmin.WADMIN_STAT_IMPORT_LINE_CLASSESColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_STAT_IMPORT_LINE_CLASSES' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_STAT_IMPORT_LINE_CLASSESColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WADMIN_DATABASE_CACHE_ENABLED
		{
			get
			{
				try
				{
					return (bool)base[tableWebAdmin.WADMIN_DATABASE_CACHE_ENABLEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_DATABASE_CACHE_ENABLED' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_DATABASE_CACHE_ENABLEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_WSS_PWA_ADMIN_ROLE_ID
		{
			get
			{
				try
				{
					return (int)base[tableWebAdmin.WADMIN_WSS_PWA_ADMIN_ROLE_IDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_WSS_PWA_ADMIN_ROLE_ID' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_WSS_PWA_ADMIN_ROLE_IDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_WSS_PWA_PROJECT_MANAGER_ROLE_ID
		{
			get
			{
				try
				{
					return (int)base[tableWebAdmin.WADMIN_WSS_PWA_PROJECT_MANAGER_ROLE_IDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_WSS_PWA_PROJECT_MANAGER_ROLE_ID' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_WSS_PWA_PROJECT_MANAGER_ROLE_IDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_WSS_PWA_TEAM_MEMBER_ROLE_ID
		{
			get
			{
				try
				{
					return (int)base[tableWebAdmin.WADMIN_WSS_PWA_TEAM_MEMBER_ROLE_IDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_WSS_PWA_TEAM_MEMBER_ROLE_ID' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_WSS_PWA_TEAM_MEMBER_ROLE_IDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_WSS_PWA_READER_ROLE_ID
		{
			get
			{
				try
				{
					return (int)base[tableWebAdmin.WADMIN_WSS_PWA_READER_ROLE_IDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_WSS_PWA_READER_ROLE_ID' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_WSS_PWA_READER_ROLE_IDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WADMIN_STAT_ALLOW_FREEFORM_PERIODS
		{
			get
			{
				try
				{
					return (bool)base[tableWebAdmin.WADMIN_STAT_ALLOW_FREEFORM_PERIODSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_STAT_ALLOW_FREEFORM_PERIODS' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_STAT_ALLOW_FREEFORM_PERIODSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WADMIN_STAT_TIMESHEET_TIED
		{
			get
			{
				try
				{
					return (bool)base[tableWebAdmin.WADMIN_STAT_TIMESHEET_TIEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_STAT_TIMESHEET_TIED' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_STAT_TIMESHEET_TIEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_PROJECT_READ_LOCK_TIMEOUT_MILLIS
		{
			get
			{
				try
				{
					return (int)base[tableWebAdmin.WADMIN_PROJECT_READ_LOCK_TIMEOUT_MILLISColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_PROJECT_READ_LOCK_TIMEOUT_MILLIS' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_PROJECT_READ_LOCK_TIMEOUT_MILLISColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_PROJECT_WRITE_LOCK_TIMEOUT_MILLIS
		{
			get
			{
				try
				{
					return (int)base[tableWebAdmin.WADMIN_PROJECT_WRITE_LOCK_TIMEOUT_MILLISColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_PROJECT_WRITE_LOCK_TIMEOUT_MILLIS' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_PROJECT_WRITE_LOCK_TIMEOUT_MILLISColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_MAX_SQL_BATCH_SIZE
		{
			get
			{
				try
				{
					return (int)base[tableWebAdmin.WADMIN_MAX_SQL_BATCH_SIZEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_MAX_SQL_BATCH_SIZE' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_MAX_SQL_BATCH_SIZEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_CORE_SQL_TIMEOUT
		{
			get
			{
				try
				{
					return (int)base[tableWebAdmin.WADMIN_CORE_SQL_TIMEOUTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_CORE_SQL_TIMEOUT' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_CORE_SQL_TIMEOUTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_MAX_SSP_BATCH_SIZE
		{
			get
			{
				try
				{
					return (int)base[tableWebAdmin.WADMIN_MAX_SSP_BATCH_SIZEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_MAX_SSP_BATCH_SIZE' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_MAX_SSP_BATCH_SIZEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short WADMIN_USER_SYNC_SETTING
		{
			get
			{
				try
				{
					return (short)base[tableWebAdmin.WADMIN_USER_SYNC_SETTINGColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_USER_SYNC_SETTING' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_USER_SYNC_SETTINGColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WADMIN_AD_SYNC_REPLACE_CHAR
		{
			get
			{
				try
				{
					return (string)base[tableWebAdmin.WADMIN_AD_SYNC_REPLACE_CHARColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_AD_SYNC_REPLACE_CHAR' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_AD_SYNC_REPLACE_CHARColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_SQL_BATCHING_ENABLED
		{
			get
			{
				try
				{
					return (int)base[tableWebAdmin.WADMIN_SQL_BATCHING_ENABLEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_SQL_BATCHING_ENABLED' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_SQL_BATCHING_ENABLEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public long WADMIN_SQL_BATCHING_BUFFER_SIZE
		{
			get
			{
				try
				{
					return (long)base[tableWebAdmin.WADMIN_SQL_BATCHING_BUFFER_SIZEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_SQL_BATCHING_BUFFER_SIZE' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_SQL_BATCHING_BUFFER_SIZEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WADMIN_WSS_RESTRICT_WORKSPACE_CREATION
		{
			get
			{
				try
				{
					return (bool)base[tableWebAdmin.WADMIN_WSS_RESTRICT_WORKSPACE_CREATIONColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_WSS_RESTRICT_WORKSPACE_CREATION' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_WSS_RESTRICT_WORKSPACE_CREATIONColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_FULL_SYNC_THRESHOLD
		{
			get
			{
				try
				{
					return (int)base[tableWebAdmin.WADMIN_FULL_SYNC_THRESHOLDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_FULL_SYNC_THRESHOLD' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_FULL_SYNC_THRESHOLDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TIMESHEET_CURRENT_VIEWSET_UID
		{
			get
			{
				try
				{
					return (Guid)base[tableWebAdmin.TIMESHEET_CURRENT_VIEWSET_UIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TIMESHEET_CURRENT_VIEWSET_UID' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.TIMESHEET_CURRENT_VIEWSET_UIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_PERMISSION_MODE
		{
			get
			{
				try
				{
					return (int)base[tableWebAdmin.WADMIN_PERMISSION_MODEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_PERMISSION_MODE' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_PERMISSION_MODEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string WADMIN_SPPERMMODE_LAST_SYNC
		{
			get
			{
				try
				{
					return (string)base[tableWebAdmin.WADMIN_SPPERMMODE_LAST_SYNCColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_SPPERMMODE_LAST_SYNC' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_SPPERMMODE_LAST_SYNCColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WADMIN_SITEMAP_CACHE_VERSION
		{
			get
			{
				try
				{
					return (Guid)base[tableWebAdmin.WADMIN_SITEMAP_CACHE_VERSIONColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_SITEMAP_CACHE_VERSION' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_SITEMAP_CACHE_VERSIONColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WADMIN_GROUPINGGANTT_CACHE_VERSION
		{
			get
			{
				try
				{
					return (Guid)base[tableWebAdmin.WADMIN_GROUPINGGANTT_CACHE_VERSIONColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_GROUPINGGANTT_CACHE_VERSION' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_GROUPINGGANTT_CACHE_VERSIONColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WADMIN_IS_PSPERMMODE_OFFPEAK_SYNC_ENABLED
		{
			get
			{
				try
				{
					return (bool)base[tableWebAdmin.WADMIN_IS_PSPERMMODE_OFFPEAK_SYNC_ENABLEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_IS_PSPERMMODE_OFFPEAK_SYNC_ENABLED' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_IS_PSPERMMODE_OFFPEAK_SYNC_ENABLEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid WADMIN_SETTINGS_VERSION
		{
			get
			{
				try
				{
					return (Guid)base[tableWebAdmin.WADMIN_SETTINGS_VERSIONColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_SETTINGS_VERSION' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_SETTINGS_VERSIONColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WADMIN_IS_UPDATING
		{
			get
			{
				try
				{
					return (bool)base[tableWebAdmin.WADMIN_IS_UPDATINGColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_IS_UPDATING' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_IS_UPDATINGColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_PROVISIONING_RESULT
		{
			get
			{
				try
				{
					return (int)base[tableWebAdmin.WADMIN_PROVISIONING_RESULTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_PROVISIONING_RESULT' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_PROVISIONING_RESULTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WADMIN_LOGICAL_READONLY
		{
			get
			{
				try
				{
					return (bool)base[tableWebAdmin.WADMIN_LOGICAL_READONLYColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_LOGICAL_READONLY' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_LOGICAL_READONLYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WADMIN_OVER_QUOTA
		{
			get
			{
				try
				{
					return (bool)base[tableWebAdmin.WADMIN_OVER_QUOTAColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_OVER_QUOTA' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_OVER_QUOTAColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WADMIN_IS_DELETED
		{
			get
			{
				try
				{
					return (bool)base[tableWebAdmin.WADMIN_IS_DELETEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_IS_DELETED' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_IS_DELETEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public byte WADMIN_SYNC_TASKS_TO_TASKLIST
		{
			get
			{
				try
				{
					return (byte)base[tableWebAdmin.WADMIN_SYNC_TASKS_TO_TASKLISTColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_SYNC_TASKS_TO_TASKLIST' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_SYNC_TASKS_TO_TASKLISTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WADMIN_USE_ENGAGEMENTS
		{
			get
			{
				try
				{
					return (bool)base[tableWebAdmin.WADMIN_USE_ENGAGEMENTSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_USE_ENGAGEMENTS' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_USE_ENGAGEMENTSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WADMIN_IS_NOTIFICATION_ENABLED
		{
			get
			{
				try
				{
					return (bool)base[tableWebAdmin.WADMIN_IS_NOTIFICATION_ENABLEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_IS_NOTIFICATION_ENABLED' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_IS_NOTIFICATION_ENABLEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WADMIN_TEAMTASK_MULTIASSIGN
		{
			get
			{
				try
				{
					return (bool)base[tableWebAdmin.WADMIN_TEAMTASK_MULTIASSIGNColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_TEAMTASK_MULTIASSIGN' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_TEAMTASK_MULTIASSIGNColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WADMIN_AUTOPUBLISH
		{
			get
			{
				try
				{
					return (bool)base[tableWebAdmin.WADMIN_AUTOPUBLISHColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_AUTOPUBLISH' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_AUTOPUBLISHColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int WADMIN_REPORTING_TP_SYNCMODE
		{
			get
			{
				try
				{
					return (int)base[tableWebAdmin.WADMIN_REPORTING_TP_SYNCMODEColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_REPORTING_TP_SYNCMODE' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_REPORTING_TP_SYNCMODEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool WADMIN_IS_LICENSE_SUSPENDED
		{
			get
			{
				try
				{
					return (bool)base[tableWebAdmin.WADMIN_IS_LICENSE_SUSPENDEDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'WADMIN_IS_LICENSE_SUSPENDED' in table 'WebAdmin' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableWebAdmin.WADMIN_IS_LICENSE_SUSPENDEDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal WebAdminRow(DataRowBuilder rb)
			: base(rb)
		{
			tableWebAdmin = (WebAdminDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_NTFY_FROM_EMAILNull()
		{
			return IsNull(tableWebAdmin.WADMIN_NTFY_FROM_EMAILColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_NTFY_FROM_EMAILNull()
		{
			base[tableWebAdmin.WADMIN_NTFY_FROM_EMAILColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_NTFY_EMAIL_TRAILERNull()
		{
			return IsNull(tableWebAdmin.WADMIN_NTFY_EMAIL_TRAILERColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_NTFY_EMAIL_TRAILERNull()
		{
			base[tableWebAdmin.WADMIN_NTFY_EMAIL_TRAILERColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_ORG_EMAIL_ADDRESSNull()
		{
			return IsNull(tableWebAdmin.WADMIN_ORG_EMAIL_ADDRESSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_ORG_EMAIL_ADDRESSNull()
		{
			base[tableWebAdmin.WADMIN_ORG_EMAIL_ADDRESSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_EMAIL_CHARSETNull()
		{
			return IsNull(tableWebAdmin.WADMIN_EMAIL_CHARSETColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_EMAIL_CHARSETNull()
		{
			base[tableWebAdmin.WADMIN_EMAIL_CHARSETColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_IS_TRACKING_METHOD_LOCKEDNull()
		{
			return IsNull(tableWebAdmin.WADMIN_IS_TRACKING_METHOD_LOCKEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_IS_TRACKING_METHOD_LOCKEDNull()
		{
			base[tableWebAdmin.WADMIN_IS_TRACKING_METHOD_LOCKEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_CURRENT_STS_SERVER_UIDNull()
		{
			return IsNull(tableWebAdmin.WADMIN_CURRENT_STS_SERVER_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_CURRENT_STS_SERVER_UIDNull()
		{
			base[tableWebAdmin.WADMIN_CURRENT_STS_SERVER_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_DEFAULT_SITE_COLLECTIONNull()
		{
			return IsNull(tableWebAdmin.WADMIN_DEFAULT_SITE_COLLECTIONColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_DEFAULT_SITE_COLLECTIONNull()
		{
			base[tableWebAdmin.WADMIN_DEFAULT_SITE_COLLECTIONColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_LAST_STS_ADMIN_SYNCH_TIMENull()
		{
			return IsNull(tableWebAdmin.WADMIN_LAST_STS_ADMIN_SYNCH_TIMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_LAST_STS_ADMIN_SYNCH_TIMENull()
		{
			base[tableWebAdmin.WADMIN_LAST_STS_ADMIN_SYNCH_TIMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_SMTP_SERVER_NAMENull()
		{
			return IsNull(tableWebAdmin.WADMIN_SMTP_SERVER_NAMEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_SMTP_SERVER_NAMENull()
		{
			base[tableWebAdmin.WADMIN_SMTP_SERVER_NAMEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_SMTP_SERVER_PORTNull()
		{
			return IsNull(tableWebAdmin.WADMIN_SMTP_SERVER_PORTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_SMTP_SERVER_PORTNull()
		{
			base[tableWebAdmin.WADMIN_SMTP_SERVER_PORTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_STS_TEMPLATE_LCIDNull()
		{
			return IsNull(tableWebAdmin.WADMIN_STS_TEMPLATE_LCIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_STS_TEMPLATE_LCIDNull()
		{
			base[tableWebAdmin.WADMIN_STS_TEMPLATE_LCIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_STS_TEMPLATE_IDNull()
		{
			return IsNull(tableWebAdmin.WADMIN_STS_TEMPLATE_IDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_STS_TEMPLATE_IDNull()
		{
			base[tableWebAdmin.WADMIN_STS_TEMPLATE_IDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_STS_PRIMARY_OWNER_EMAILNull()
		{
			return IsNull(tableWebAdmin.WADMIN_STS_PRIMARY_OWNER_EMAILColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_STS_PRIMARY_OWNER_EMAILNull()
		{
			base[tableWebAdmin.WADMIN_STS_PRIMARY_OWNER_EMAILColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_USE_BASELINE_SUMMARY_DATANull()
		{
			return IsNull(tableWebAdmin.WADMIN_USE_BASELINE_SUMMARY_DATAColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_USE_BASELINE_SUMMARY_DATANull()
		{
			base[tableWebAdmin.WADMIN_USE_BASELINE_SUMMARY_DATAColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_PROJECT_BUILDNull()
		{
			return IsNull(tableWebAdmin.WADMIN_PROJECT_BUILDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_PROJECT_BUILDNull()
		{
			base[tableWebAdmin.WADMIN_PROJECT_BUILDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_TS_IS_UNVERS_TASK_ALLOWEDNull()
		{
			return IsNull(tableWebAdmin.WADMIN_TS_IS_UNVERS_TASK_ALLOWEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_TS_IS_UNVERS_TASK_ALLOWEDNull()
		{
			base[tableWebAdmin.WADMIN_TS_IS_UNVERS_TASK_ALLOWEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_TS_PROJECT_MANAGER_COORDINATIONNull()
		{
			return IsNull(tableWebAdmin.WADMIN_TS_PROJECT_MANAGER_COORDINATIONColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_TS_PROJECT_MANAGER_COORDINATIONNull()
		{
			base[tableWebAdmin.WADMIN_TS_PROJECT_MANAGER_COORDINATIONColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_TS_PROJECT_MANAGER_APPROVALNull()
		{
			return IsNull(tableWebAdmin.WADMIN_TS_PROJECT_MANAGER_APPROVALColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_TS_PROJECT_MANAGER_APPROVALNull()
		{
			base[tableWebAdmin.WADMIN_TS_PROJECT_MANAGER_APPROVALColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_TS_MAXIMUM_LINE_ITEMSNull()
		{
			return IsNull(tableWebAdmin.WADMIN_TS_MAXIMUM_LINE_ITEMSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_TS_MAXIMUM_LINE_ITEMSNull()
		{
			base[tableWebAdmin.WADMIN_TS_MAXIMUM_LINE_ITEMSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_TS_IS_AUDIT_ENABLEDNull()
		{
			return IsNull(tableWebAdmin.WADMIN_TS_IS_AUDIT_ENABLEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_TS_IS_AUDIT_ENABLEDNull()
		{
			base[tableWebAdmin.WADMIN_TS_IS_AUDIT_ENABLEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_TS_IS_FUTURE_REP_ALLOWEDNull()
		{
			return IsNull(tableWebAdmin.WADMIN_TS_IS_FUTURE_REP_ALLOWEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_TS_IS_FUTURE_REP_ALLOWEDNull()
		{
			base[tableWebAdmin.WADMIN_TS_IS_FUTURE_REP_ALLOWEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_TS_FIXED_APPROVAL_ROUTINGNull()
		{
			return IsNull(tableWebAdmin.WADMIN_TS_FIXED_APPROVAL_ROUTINGColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_TS_FIXED_APPROVAL_ROUTINGNull()
		{
			base[tableWebAdmin.WADMIN_TS_FIXED_APPROVAL_ROUTINGColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_TS_TIED_MODENull()
		{
			return IsNull(tableWebAdmin.WADMIN_TS_TIED_MODEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_TS_TIED_MODENull()
		{
			base[tableWebAdmin.WADMIN_TS_TIED_MODEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_STAT_MAX_HR_PER_DAYNull()
		{
			return IsNull(tableWebAdmin.WADMIN_STAT_MAX_HR_PER_DAYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_STAT_MAX_HR_PER_DAYNull()
		{
			base[tableWebAdmin.WADMIN_STAT_MAX_HR_PER_DAYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_STAT_MAX_HR_PER_TASKNull()
		{
			return IsNull(tableWebAdmin.WADMIN_STAT_MAX_HR_PER_TASKColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_STAT_MAX_HR_PER_TASKNull()
		{
			base[tableWebAdmin.WADMIN_STAT_MAX_HR_PER_TASKColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_STAT_REP_SCHED_ENUMNull()
		{
			return IsNull(tableWebAdmin.WADMIN_STAT_REP_SCHED_ENUMColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_STAT_REP_SCHED_ENUMNull()
		{
			base[tableWebAdmin.WADMIN_STAT_REP_SCHED_ENUMColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_STAT_SPAN_MODE_ENUMNull()
		{
			return IsNull(tableWebAdmin.WADMIN_STAT_SPAN_MODE_ENUMColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_STAT_SPAN_MODE_ENUMNull()
		{
			base[tableWebAdmin.WADMIN_STAT_SPAN_MODE_ENUMColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_STAT_PROT_ACTNull()
		{
			return IsNull(tableWebAdmin.WADMIN_STAT_PROT_ACTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_STAT_PROT_ACTNull()
		{
			base[tableWebAdmin.WADMIN_STAT_PROT_ACTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_STAT_ENABLE_DOWNLOADNull()
		{
			return IsNull(tableWebAdmin.WADMIN_STAT_ENABLE_DOWNLOADColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_STAT_ENABLE_DOWNLOADNull()
		{
			base[tableWebAdmin.WADMIN_STAT_ENABLE_DOWNLOADColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_STAT_NUM_WK_SPANNEDNull()
		{
			return IsNull(tableWebAdmin.WADMIN_STAT_NUM_WK_SPANNEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_STAT_NUM_WK_SPANNEDNull()
		{
			base[tableWebAdmin.WADMIN_STAT_NUM_WK_SPANNEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_STAT_NUM_UPDATES_PER_MONTHNull()
		{
			return IsNull(tableWebAdmin.WADMIN_STAT_NUM_UPDATES_PER_MONTHColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_STAT_NUM_UPDATES_PER_MONTHNull()
		{
			base[tableWebAdmin.WADMIN_STAT_NUM_UPDATES_PER_MONTHColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_STAT_1PRD_1ST_STARTNull()
		{
			return IsNull(tableWebAdmin.WADMIN_STAT_1PRD_1ST_STARTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_STAT_1PRD_1ST_STARTNull()
		{
			base[tableWebAdmin.WADMIN_STAT_1PRD_1ST_STARTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_STAT_2PRD_1ST_STARTNull()
		{
			return IsNull(tableWebAdmin.WADMIN_STAT_2PRD_1ST_STARTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_STAT_2PRD_1ST_STARTNull()
		{
			base[tableWebAdmin.WADMIN_STAT_2PRD_1ST_STARTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_STAT_2PRD_1ST_ENDNull()
		{
			return IsNull(tableWebAdmin.WADMIN_STAT_2PRD_1ST_ENDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_STAT_2PRD_1ST_ENDNull()
		{
			base[tableWebAdmin.WADMIN_STAT_2PRD_1ST_ENDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_STAT_3PRD_1ST_STARTNull()
		{
			return IsNull(tableWebAdmin.WADMIN_STAT_3PRD_1ST_STARTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_STAT_3PRD_1ST_STARTNull()
		{
			base[tableWebAdmin.WADMIN_STAT_3PRD_1ST_STARTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_STAT_3PRD_1ST_ENDNull()
		{
			return IsNull(tableWebAdmin.WADMIN_STAT_3PRD_1ST_ENDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_STAT_3PRD_1ST_ENDNull()
		{
			base[tableWebAdmin.WADMIN_STAT_3PRD_1ST_ENDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_STAT_3PRD_2ND_ENDNull()
		{
			return IsNull(tableWebAdmin.WADMIN_STAT_3PRD_2ND_ENDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_STAT_3PRD_2ND_ENDNull()
		{
			base[tableWebAdmin.WADMIN_STAT_3PRD_2ND_ENDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_ACTIVE_CACHE_DIRNull()
		{
			return IsNull(tableWebAdmin.WADMIN_ACTIVE_CACHE_DIRColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_ACTIVE_CACHE_DIRNull()
		{
			base[tableWebAdmin.WADMIN_ACTIVE_CACHE_DIRColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_ACTIVE_CACHE_MAX_SIZE_MBNull()
		{
			return IsNull(tableWebAdmin.WADMIN_ACTIVE_CACHE_MAX_SIZE_MBColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_ACTIVE_CACHE_MAX_SIZE_MBNull()
		{
			base[tableWebAdmin.WADMIN_ACTIVE_CACHE_MAX_SIZE_MBColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_RESOURCE_CAPACITY_JOB_UIDNull()
		{
			return IsNull(tableWebAdmin.WADMIN_RESOURCE_CAPACITY_JOB_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_RESOURCE_CAPACITY_JOB_UIDNull()
		{
			base[tableWebAdmin.WADMIN_RESOURCE_CAPACITY_JOB_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_REMINDER_TIMER_JOB_UIDNull()
		{
			return IsNull(tableWebAdmin.WADMIN_REMINDER_TIMER_JOB_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_REMINDER_TIMER_JOB_UIDNull()
		{
			base[tableWebAdmin.WADMIN_REMINDER_TIMER_JOB_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_USE_PROJECT_STATENull()
		{
			return IsNull(tableWebAdmin.WADMIN_USE_PROJECT_STATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_USE_PROJECT_STATENull()
		{
			base[tableWebAdmin.WADMIN_USE_PROJECT_STATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_SHOW_WSS_NAV_LINKSNull()
		{
			return IsNull(tableWebAdmin.WADMIN_SHOW_WSS_NAV_LINKSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_SHOW_WSS_NAV_LINKSNull()
		{
			base[tableWebAdmin.WADMIN_SHOW_WSS_NAV_LINKSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_ALWAYS_EXPAND_NAV_LINKSNull()
		{
			return IsNull(tableWebAdmin.WADMIN_ALWAYS_EXPAND_NAV_LINKSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_ALWAYS_EXPAND_NAV_LINKSNull()
		{
			base[tableWebAdmin.WADMIN_ALWAYS_EXPAND_NAV_LINKSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_WORKFLOW_PROXY_ACCTNull()
		{
			return IsNull(tableWebAdmin.WADMIN_WORKFLOW_PROXY_ACCTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_WORKFLOW_PROXY_ACCTNull()
		{
			base[tableWebAdmin.WADMIN_WORKFLOW_PROXY_ACCTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_WORKFLOW_PROXY_UIDNull()
		{
			return IsNull(tableWebAdmin.WADMIN_WORKFLOW_PROXY_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_WORKFLOW_PROXY_UIDNull()
		{
			base[tableWebAdmin.WADMIN_WORKFLOW_PROXY_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_WORKFLOW_PROXY_WINDOWSNull()
		{
			return IsNull(tableWebAdmin.WADMIN_WORKFLOW_PROXY_WINDOWSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_WORKFLOW_PROXY_WINDOWSNull()
		{
			base[tableWebAdmin.WADMIN_WORKFLOW_PROXY_WINDOWSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_WORKFLOW_PROXY_MOD_BYNull()
		{
			return IsNull(tableWebAdmin.WADMIN_WORKFLOW_PROXY_MOD_BYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_WORKFLOW_PROXY_MOD_BYNull()
		{
			base[tableWebAdmin.WADMIN_WORKFLOW_PROXY_MOD_BYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_WORKFLOW_PROXY_MOD_DATENull()
		{
			return IsNull(tableWebAdmin.WADMIN_WORKFLOW_PROXY_MOD_DATEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_WORKFLOW_PROXY_MOD_DATENull()
		{
			base[tableWebAdmin.WADMIN_WORKFLOW_PROXY_MOD_DATEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_SERVER_FLAGSNull()
		{
			return IsNull(tableWebAdmin.WADMIN_SERVER_FLAGSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_SERVER_FLAGSNull()
		{
			base[tableWebAdmin.WADMIN_SERVER_FLAGSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_MIN_WINPROJ_BUILD_NUMBERSNull()
		{
			return IsNull(tableWebAdmin.WADMIN_MIN_WINPROJ_BUILD_NUMBERSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_MIN_WINPROJ_BUILD_NUMBERSNull()
		{
			base[tableWebAdmin.WADMIN_MIN_WINPROJ_BUILD_NUMBERSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_EXCHANGE_INTEGRATION_ENABLEDNull()
		{
			return IsNull(tableWebAdmin.WADMIN_EXCHANGE_INTEGRATION_ENABLEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_EXCHANGE_INTEGRATION_ENABLEDNull()
		{
			base[tableWebAdmin.WADMIN_EXCHANGE_INTEGRATION_ENABLEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_EXCHANGE_URL_REFRESH_JOB_UIDNull()
		{
			return IsNull(tableWebAdmin.WADMIN_EXCHANGE_URL_REFRESH_JOB_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_EXCHANGE_URL_REFRESH_JOB_UIDNull()
		{
			base[tableWebAdmin.WADMIN_EXCHANGE_URL_REFRESH_JOB_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_EXCHANGE_SUBSCRIPTION_REFRESH_JOB_UIDNull()
		{
			return IsNull(tableWebAdmin.WADMIN_EXCHANGE_SUBSCRIPTION_REFRESH_JOB_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_EXCHANGE_SUBSCRIPTION_REFRESH_JOB_UIDNull()
		{
			base[tableWebAdmin.WADMIN_EXCHANGE_SUBSCRIPTION_REFRESH_JOB_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_EXCHANGE_CALENDAR_OOF_SYNC_JOB_UIDNull()
		{
			return IsNull(tableWebAdmin.WADMIN_EXCHANGE_CALENDAR_OOF_SYNC_JOB_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_EXCHANGE_CALENDAR_OOF_SYNC_JOB_UIDNull()
		{
			base[tableWebAdmin.WADMIN_EXCHANGE_CALENDAR_OOF_SYNC_JOB_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_PUBLISH_MANUAL_TASKSNull()
		{
			return IsNull(tableWebAdmin.WADMIN_PUBLISH_MANUAL_TASKSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_PUBLISH_MANUAL_TASKSNull()
		{
			base[tableWebAdmin.WADMIN_PUBLISH_MANUAL_TASKSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_SERVER_DEFAULT_TASK_MODENull()
		{
			return IsNull(tableWebAdmin.WADMIN_SERVER_DEFAULT_TASK_MODEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_SERVER_DEFAULT_TASK_MODENull()
		{
			base[tableWebAdmin.WADMIN_SERVER_DEFAULT_TASK_MODEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_LOCK_PRO_DEFAULT_TASK_MODENull()
		{
			return IsNull(tableWebAdmin.WADMIN_LOCK_PRO_DEFAULT_TASK_MODEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_LOCK_PRO_DEFAULT_TASK_MODENull()
		{
			base[tableWebAdmin.WADMIN_LOCK_PRO_DEFAULT_TASK_MODEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_TS_ALLOW_PROJECT_LEVELNull()
		{
			return IsNull(tableWebAdmin.WADMIN_TS_ALLOW_PROJECT_LEVELColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_TS_ALLOW_PROJECT_LEVELNull()
		{
			base[tableWebAdmin.WADMIN_TS_ALLOW_PROJECT_LEVELColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_EXCHANGE_OOF_INTEGRATION_ENABLEDNull()
		{
			return IsNull(tableWebAdmin.WADMIN_EXCHANGE_OOF_INTEGRATION_ENABLEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_EXCHANGE_OOF_INTEGRATION_ENABLEDNull()
		{
			base[tableWebAdmin.WADMIN_EXCHANGE_OOF_INTEGRATION_ENABLEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_OFF_PEAK_SYNC_THRESHOLDNull()
		{
			return IsNull(tableWebAdmin.WADMIN_OFF_PEAK_SYNC_THRESHOLDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_OFF_PEAK_SYNC_THRESHOLDNull()
		{
			base[tableWebAdmin.WADMIN_OFF_PEAK_SYNC_THRESHOLDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_DISABLED_SYNC_THRESHOLDNull()
		{
			return IsNull(tableWebAdmin.WADMIN_DISABLED_SYNC_THRESHOLDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_DISABLED_SYNC_THRESHOLDNull()
		{
			base[tableWebAdmin.WADMIN_DISABLED_SYNC_THRESHOLDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_PSMODE_OFF_PEAK_SYNC_JOB_UIDNull()
		{
			return IsNull(tableWebAdmin.WADMIN_PSMODE_OFF_PEAK_SYNC_JOB_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_PSMODE_OFF_PEAK_SYNC_JOB_UIDNull()
		{
			base[tableWebAdmin.WADMIN_PSMODE_OFF_PEAK_SYNC_JOB_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_STAT_IMPORT_LINE_CLASSESNull()
		{
			return IsNull(tableWebAdmin.WADMIN_STAT_IMPORT_LINE_CLASSESColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_STAT_IMPORT_LINE_CLASSESNull()
		{
			base[tableWebAdmin.WADMIN_STAT_IMPORT_LINE_CLASSESColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_DATABASE_CACHE_ENABLEDNull()
		{
			return IsNull(tableWebAdmin.WADMIN_DATABASE_CACHE_ENABLEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_DATABASE_CACHE_ENABLEDNull()
		{
			base[tableWebAdmin.WADMIN_DATABASE_CACHE_ENABLEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_WSS_PWA_ADMIN_ROLE_IDNull()
		{
			return IsNull(tableWebAdmin.WADMIN_WSS_PWA_ADMIN_ROLE_IDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_WSS_PWA_ADMIN_ROLE_IDNull()
		{
			base[tableWebAdmin.WADMIN_WSS_PWA_ADMIN_ROLE_IDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_WSS_PWA_PROJECT_MANAGER_ROLE_IDNull()
		{
			return IsNull(tableWebAdmin.WADMIN_WSS_PWA_PROJECT_MANAGER_ROLE_IDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_WSS_PWA_PROJECT_MANAGER_ROLE_IDNull()
		{
			base[tableWebAdmin.WADMIN_WSS_PWA_PROJECT_MANAGER_ROLE_IDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_WSS_PWA_TEAM_MEMBER_ROLE_IDNull()
		{
			return IsNull(tableWebAdmin.WADMIN_WSS_PWA_TEAM_MEMBER_ROLE_IDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_WSS_PWA_TEAM_MEMBER_ROLE_IDNull()
		{
			base[tableWebAdmin.WADMIN_WSS_PWA_TEAM_MEMBER_ROLE_IDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_WSS_PWA_READER_ROLE_IDNull()
		{
			return IsNull(tableWebAdmin.WADMIN_WSS_PWA_READER_ROLE_IDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_WSS_PWA_READER_ROLE_IDNull()
		{
			base[tableWebAdmin.WADMIN_WSS_PWA_READER_ROLE_IDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_STAT_ALLOW_FREEFORM_PERIODSNull()
		{
			return IsNull(tableWebAdmin.WADMIN_STAT_ALLOW_FREEFORM_PERIODSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_STAT_ALLOW_FREEFORM_PERIODSNull()
		{
			base[tableWebAdmin.WADMIN_STAT_ALLOW_FREEFORM_PERIODSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_STAT_TIMESHEET_TIEDNull()
		{
			return IsNull(tableWebAdmin.WADMIN_STAT_TIMESHEET_TIEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_STAT_TIMESHEET_TIEDNull()
		{
			base[tableWebAdmin.WADMIN_STAT_TIMESHEET_TIEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_PROJECT_READ_LOCK_TIMEOUT_MILLISNull()
		{
			return IsNull(tableWebAdmin.WADMIN_PROJECT_READ_LOCK_TIMEOUT_MILLISColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_PROJECT_READ_LOCK_TIMEOUT_MILLISNull()
		{
			base[tableWebAdmin.WADMIN_PROJECT_READ_LOCK_TIMEOUT_MILLISColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_PROJECT_WRITE_LOCK_TIMEOUT_MILLISNull()
		{
			return IsNull(tableWebAdmin.WADMIN_PROJECT_WRITE_LOCK_TIMEOUT_MILLISColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_PROJECT_WRITE_LOCK_TIMEOUT_MILLISNull()
		{
			base[tableWebAdmin.WADMIN_PROJECT_WRITE_LOCK_TIMEOUT_MILLISColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_MAX_SQL_BATCH_SIZENull()
		{
			return IsNull(tableWebAdmin.WADMIN_MAX_SQL_BATCH_SIZEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_MAX_SQL_BATCH_SIZENull()
		{
			base[tableWebAdmin.WADMIN_MAX_SQL_BATCH_SIZEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_CORE_SQL_TIMEOUTNull()
		{
			return IsNull(tableWebAdmin.WADMIN_CORE_SQL_TIMEOUTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_CORE_SQL_TIMEOUTNull()
		{
			base[tableWebAdmin.WADMIN_CORE_SQL_TIMEOUTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_MAX_SSP_BATCH_SIZENull()
		{
			return IsNull(tableWebAdmin.WADMIN_MAX_SSP_BATCH_SIZEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_MAX_SSP_BATCH_SIZENull()
		{
			base[tableWebAdmin.WADMIN_MAX_SSP_BATCH_SIZEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_USER_SYNC_SETTINGNull()
		{
			return IsNull(tableWebAdmin.WADMIN_USER_SYNC_SETTINGColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_USER_SYNC_SETTINGNull()
		{
			base[tableWebAdmin.WADMIN_USER_SYNC_SETTINGColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_AD_SYNC_REPLACE_CHARNull()
		{
			return IsNull(tableWebAdmin.WADMIN_AD_SYNC_REPLACE_CHARColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_AD_SYNC_REPLACE_CHARNull()
		{
			base[tableWebAdmin.WADMIN_AD_SYNC_REPLACE_CHARColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_SQL_BATCHING_ENABLEDNull()
		{
			return IsNull(tableWebAdmin.WADMIN_SQL_BATCHING_ENABLEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_SQL_BATCHING_ENABLEDNull()
		{
			base[tableWebAdmin.WADMIN_SQL_BATCHING_ENABLEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_SQL_BATCHING_BUFFER_SIZENull()
		{
			return IsNull(tableWebAdmin.WADMIN_SQL_BATCHING_BUFFER_SIZEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_SQL_BATCHING_BUFFER_SIZENull()
		{
			base[tableWebAdmin.WADMIN_SQL_BATCHING_BUFFER_SIZEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_WSS_RESTRICT_WORKSPACE_CREATIONNull()
		{
			return IsNull(tableWebAdmin.WADMIN_WSS_RESTRICT_WORKSPACE_CREATIONColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_WSS_RESTRICT_WORKSPACE_CREATIONNull()
		{
			base[tableWebAdmin.WADMIN_WSS_RESTRICT_WORKSPACE_CREATIONColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_FULL_SYNC_THRESHOLDNull()
		{
			return IsNull(tableWebAdmin.WADMIN_FULL_SYNC_THRESHOLDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_FULL_SYNC_THRESHOLDNull()
		{
			base[tableWebAdmin.WADMIN_FULL_SYNC_THRESHOLDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTIMESHEET_CURRENT_VIEWSET_UIDNull()
		{
			return IsNull(tableWebAdmin.TIMESHEET_CURRENT_VIEWSET_UIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTIMESHEET_CURRENT_VIEWSET_UIDNull()
		{
			base[tableWebAdmin.TIMESHEET_CURRENT_VIEWSET_UIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_PERMISSION_MODENull()
		{
			return IsNull(tableWebAdmin.WADMIN_PERMISSION_MODEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_PERMISSION_MODENull()
		{
			base[tableWebAdmin.WADMIN_PERMISSION_MODEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_SPPERMMODE_LAST_SYNCNull()
		{
			return IsNull(tableWebAdmin.WADMIN_SPPERMMODE_LAST_SYNCColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_SPPERMMODE_LAST_SYNCNull()
		{
			base[tableWebAdmin.WADMIN_SPPERMMODE_LAST_SYNCColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_SITEMAP_CACHE_VERSIONNull()
		{
			return IsNull(tableWebAdmin.WADMIN_SITEMAP_CACHE_VERSIONColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_SITEMAP_CACHE_VERSIONNull()
		{
			base[tableWebAdmin.WADMIN_SITEMAP_CACHE_VERSIONColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_GROUPINGGANTT_CACHE_VERSIONNull()
		{
			return IsNull(tableWebAdmin.WADMIN_GROUPINGGANTT_CACHE_VERSIONColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_GROUPINGGANTT_CACHE_VERSIONNull()
		{
			base[tableWebAdmin.WADMIN_GROUPINGGANTT_CACHE_VERSIONColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_IS_PSPERMMODE_OFFPEAK_SYNC_ENABLEDNull()
		{
			return IsNull(tableWebAdmin.WADMIN_IS_PSPERMMODE_OFFPEAK_SYNC_ENABLEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_IS_PSPERMMODE_OFFPEAK_SYNC_ENABLEDNull()
		{
			base[tableWebAdmin.WADMIN_IS_PSPERMMODE_OFFPEAK_SYNC_ENABLEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_SETTINGS_VERSIONNull()
		{
			return IsNull(tableWebAdmin.WADMIN_SETTINGS_VERSIONColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_SETTINGS_VERSIONNull()
		{
			base[tableWebAdmin.WADMIN_SETTINGS_VERSIONColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_IS_UPDATINGNull()
		{
			return IsNull(tableWebAdmin.WADMIN_IS_UPDATINGColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_IS_UPDATINGNull()
		{
			base[tableWebAdmin.WADMIN_IS_UPDATINGColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_PROVISIONING_RESULTNull()
		{
			return IsNull(tableWebAdmin.WADMIN_PROVISIONING_RESULTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_PROVISIONING_RESULTNull()
		{
			base[tableWebAdmin.WADMIN_PROVISIONING_RESULTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_LOGICAL_READONLYNull()
		{
			return IsNull(tableWebAdmin.WADMIN_LOGICAL_READONLYColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_LOGICAL_READONLYNull()
		{
			base[tableWebAdmin.WADMIN_LOGICAL_READONLYColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_OVER_QUOTANull()
		{
			return IsNull(tableWebAdmin.WADMIN_OVER_QUOTAColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_OVER_QUOTANull()
		{
			base[tableWebAdmin.WADMIN_OVER_QUOTAColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_IS_DELETEDNull()
		{
			return IsNull(tableWebAdmin.WADMIN_IS_DELETEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_IS_DELETEDNull()
		{
			base[tableWebAdmin.WADMIN_IS_DELETEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_SYNC_TASKS_TO_TASKLISTNull()
		{
			return IsNull(tableWebAdmin.WADMIN_SYNC_TASKS_TO_TASKLISTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_SYNC_TASKS_TO_TASKLISTNull()
		{
			base[tableWebAdmin.WADMIN_SYNC_TASKS_TO_TASKLISTColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_USE_ENGAGEMENTSNull()
		{
			return IsNull(tableWebAdmin.WADMIN_USE_ENGAGEMENTSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_USE_ENGAGEMENTSNull()
		{
			base[tableWebAdmin.WADMIN_USE_ENGAGEMENTSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_IS_NOTIFICATION_ENABLEDNull()
		{
			return IsNull(tableWebAdmin.WADMIN_IS_NOTIFICATION_ENABLEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_IS_NOTIFICATION_ENABLEDNull()
		{
			base[tableWebAdmin.WADMIN_IS_NOTIFICATION_ENABLEDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_TEAMTASK_MULTIASSIGNNull()
		{
			return IsNull(tableWebAdmin.WADMIN_TEAMTASK_MULTIASSIGNColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_TEAMTASK_MULTIASSIGNNull()
		{
			base[tableWebAdmin.WADMIN_TEAMTASK_MULTIASSIGNColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_AUTOPUBLISHNull()
		{
			return IsNull(tableWebAdmin.WADMIN_AUTOPUBLISHColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_AUTOPUBLISHNull()
		{
			base[tableWebAdmin.WADMIN_AUTOPUBLISHColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_REPORTING_TP_SYNCMODENull()
		{
			return IsNull(tableWebAdmin.WADMIN_REPORTING_TP_SYNCMODEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_REPORTING_TP_SYNCMODENull()
		{
			base[tableWebAdmin.WADMIN_REPORTING_TP_SYNCMODEColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsWADMIN_IS_LICENSE_SUSPENDEDNull()
		{
			return IsNull(tableWebAdmin.WADMIN_IS_LICENSE_SUSPENDEDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetWADMIN_IS_LICENSE_SUSPENDEDNull()
		{
			base[tableWebAdmin.WADMIN_IS_LICENSE_SUSPENDEDColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class WebAdminRowChangeEvent : EventArgs
	{
		private WebAdminRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WebAdminRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public WebAdminRowChangeEvent(WebAdminRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private WebAdminDataTable tableWebAdmin;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public WebAdminDataTable WebAdmin => tableWebAdmin;

	[Browsable(true)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public override SchemaSerializationMode SchemaSerializationMode
	{
		get
		{
			return _schemaSerializationMode;
		}
		set
		{
			_schemaSerializationMode = value;
		}
	}

	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public new DataTableCollection Tables => base.Tables;

	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public new DataRelationCollection Relations => base.Relations;

	public new void EndInit()
	{
		base.EndInit();
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(WebAdmin, "WADMIN_REMINDER_TIMER_JOB_UID", "WADMIN_SERVER_CURRENCY", "WADMIN_DEFAULT_TRACKING_METHOD", "WADMIN_USE_PROJECT_STATE", "WADMIN_STAT_IMPORT_LINE_CLASSES", "MOD_REV_COUNTER", "WADMIN_STAT_MAX_HR_PER_TASK", "WADMIN_WSS_PWA_READER_ROLE_ID", "WADMIN_STAT_3PRD_1ST_END", "WADMIN_CURRENT_STS_SERVER_UID", "WADMIN_TS_MAXIMUM_LINE_ITEMS", "WADMIN_TS_MAX_HR_PER_DAY", "WADMIN_LOCK_PRO_DEFAULT_TASK_MODE", "WADMIN_PROJECT_BUILD", "WADMIN_WSS_PWA_PROJECT_MANAGER_ROLE_ID", "WADMIN_SHOW_WSS_NAV_LINKS", "WADMIN_INTRANET_SERVER_URL", "WADMIN_DEFAULT_LANGUAGE", "WADMIN_TS_IS_AUDIT_ENABLED", "WADMIN_AUTH_REQUIRED_FOR_PUBLISH", "WADMIN_EMAIL_CHARSET", "WADMIN_PROVISIONING_RESULT", "WADMIN_SQL_BATCHING_BUFFER_SIZE", "WADMIN_SMTP_SERVER_PORT", "WADMIN_ALWAYS_EXPAND_NAV_LINKS", "WADMIN_MONTHLY_3PRDS_2ND_END", "WADMIN_STAT_2PRD_1ST_START", "WADMIN_IS_TRACKING_METHOD_LOCKED", "WADMIN_GROUPINGGANTT_CACHE_VERSION", "WADMIN_IS_HOSTED_ORG", "WADMIN_TS_IS_FUTURE_REP_ALLOWED", "WADMIN_TS_CREATE_MODE_ENUM", "WADMIN_USE_BASELINE_SUMMARY_DATA", "WADMIN_PROJECT_READ_LOCK_TIMEOUT_MILLIS", "WADMIN_MONTHLY_2PRDS_1ST_START", "WADMIN_PROTECT_ACTUALS", "WADMIN_WEEK_START_ON_ENUM", "WADMIN_RES_SCHEDULED_TIME", "WADMIN_MAX_SSP_BATCH_SIZE", "WADMIN_STAT_LOOK_AHEAD_PERIODS", "WADMIN_ACTIVE_CACHE_DIR", "WADMIN_WSS_RESTRICT_WORKSPACE_CREATION", "WADMIN_DEFAULT_SITE_COLLECTION", "WADMIN_ENFORCE_CURRENCY", "WADMIN_NTFY_EMAIL_TRAILER", "WADMIN_TS_MAX_HR_PER_TS", "WADMIN_ONLY_PRO_PUBLISH", "WADMIN_DATABASE_CACHE_ENABLED", "WADMIN_MAX_HOUR_PER_DAY", "WADMIN_TIMEPERIOD_GRANULARITY", "MOD_DATE", "WADMIN_WSS_PWA_ADMIN_ROLE_ID", "WADMIN_TS_PROJECT_MANAGER_COORDINATION", "WADMIN_WORKFLOW_PROXY_ACCT", "WADMIN_TS_REPORT_UNIT_ENUM", "WADMIN_EXCHANGE_INTEGRATION_ENABLED", "WADMIN_IS_NOTIFICATION_ENABLED", "WADMIN_MONTHLY_3PRDS_1ST_START", "WADMIN_STAT_2PRD_1ST_END", "WADMIN_IS_DELETED", "WADMIN_LICENSES", "WADMIN_TS_FIXED_APPROVAL_ROUTING", "WADMIN_STAT_SPAN_MODE_ENUM", "WADMIN_PSMODE_OFF_PEAK_SYNC_JOB_UID", "WADMIN_MIN_WINPROJ_BUILD_NUMBERS", "WADMIN_SERVER_FLAGS", "WADMIN_USE_ENGAGEMENTS", "WADMIN_SETTINGS_VERSION", "WADMIN_AUTHENTICATION_TYPE", "WADMIN_NEW_ACCOUNT_PRIVILEGE", "WADMIN_STAT_1PRD_1ST_START", "WADMIN_CAN_PUBLISH_CONSOLIDATED_PROJECTS", "WADMIN_LAST_STS_ADMIN_SYNCH_TIME", "WADMIN_STAT_REP_SCHED_ENUM", "WADMIN_ORG_EMAIL_ADDRESS", "TIMESHEET_CURRENT_VIEWSET_UID", "CREATED_DATE", "WADMIN_RESOURCE_CAPACITY_MONTHS_BEHIND", "WADMIN_EXCHANGE_SUBSCRIPTION_REFRESH_JOB_UID", "WADMIN_MIN_PASSWORD_LENGTH", "WADMIN_WEEK_STARTS_ON", "WADMIN_REPORTING_TP_SYNCMODE", "WADMIN_SQL_BATCHING_ENABLED", "WADMIN_STS_PRIMARY_OWNER_EMAIL", "WADMIN_MONTHLY_3PRDS_1ST_END", "WADMIN_IS_PSPERMMODE_OFFPEAK_SYNC_ENABLED", "WADMIN_EXCHANGE_OOF_INTEGRATION_ENABLED", "WADMIN_MONTHLY_REPORTS_PER_MONTH", "WADMIN_AD_SYNC_REPLACE_CHAR", "WADMIN_AUTO_ADD_USER_TO_SUBWEB", "WADMIN_SITEMAP_CACHE_VERSION", "WADMIN_SPPERMMODE_LAST_SYNC", "WADMIN_STAT_LOOK_AHEAD", "WADMIN_RESOURCE_CAPACITY_JOB_UID", "WADMIN_EXCHANGE_CALENDAR_OOF_SYNC_JOB_UID", "WADMIN_SMTP_SERVER_NAME", "WADMIN_WORKFLOW_PROXY_MOD_DATE", "WADMIN_AUTO_CREATE_SUBWEBS", "WADMIN_RESPLAN_FTE", "WADMIN_OVER_QUOTA", "WADMIN_STAT_TIMESHEET_TIED", "WADMIN_TS_PROJECT_MANAGER_APPROVAL", "WADMIN_WORKFLOW_PROXY_UID", "WADMIN_STAT_NUM_UPDATES_PER_MONTH", "WADMIN_CORE_SQL_TIMEOUT", "WADMIN_ENABLE_ENTERPRISE", "WADMIN_TS_MODE_ENUM", "WADMIN_STS_TEMPLATE_LCID", "WADMIN_TS_HOURS_PER_WEEK", "WADMIN_STAT_NUM_WK_SPANNED", "WADMIN_EXTRANET_SERVER_URL", "WADMIN_MONTHLY_1PRD_1ST_START", "WADMIN_STAT_ENABLE_DOWNLOAD", "WADMIN_STAT_ALLOW_FREEFORM_PERIODS", "WADMIN_STAT_PERIOD_TYPE", "WADMIN_IS_UPDATING", "WADMIN_ACTIVE_CACHE_MAX_SIZE_MB", "WADMIN_DISABLED_SYNC_THRESHOLD", "WADMIN_FULL_SYNC_THRESHOLD", "WADMIN_MAX_SQL_BATCH_SIZE", "WADMIN_NTFY_FROM_EMAIL", "WADMIN_EXCHANGE_URL_REFRESH_JOB_UID", "WADMIN_OFF_PEAK_SYNC_THRESHOLD", "WADMIN_BUILD_TEAM_BY_RBS", "WADMIN_DISPLAY_MASTER_IN_ENTERPRISE", "WADMIN_WORKFLOW_PROXY_WINDOWS", "WADMIN_TS_DEF_DISPLAY_ENUM", "WADMIN_WEEKLY_TIMESHEET_NUM_WEEKS", "WADMIN_TS_DEF_ENTRY_MODE_ENUM", "WADMIN_SERVER_DEFAULT_TASK_MODE", "WADMIN_USER_SYNC_SETTING", "WADMIN_AUTOPUBLISH", "WADMIN_TIMESHEET_SPAN", "WADMIN_TS_ALLOW_PROJECT_LEVEL", "WADMIN_MONTHLY_2PRDS_1ST_END", "WADMIN_TEAMTASK_MULTIASSIGN", "WADMIN_PUBLISH_MANUAL_TASKS", "WADMIN_RESOURCE_CAPACITY_MONTHS_AHEAD", "WADMIN_WORKFLOW_PROXY_MOD_BY", "WADMIN_WSS_PWA_TEAM_MEMBER_ROLE_ID", "WADMIN_TRANS_HISTORY_DAYS", "WADMIN_SYNC_TASKS_TO_TASKLIST", "WADMIN_TS_IS_UNVERS_TASK_ALLOWED", "WADMIN_IS_DELEGATION_ALLOWED", "WADMIN_LOOKAHEAD", "WADMIN_PROJECT_WRITE_LOCK_TIMEOUT_MILLIS", "WADMIN_TS_TIED_MODE", "WADMIN_UIDFAKE", "WADMIN_TS_OUTLOOK_DISPLAY_ENUM", "WADMIN_IS_LICENSE_SUSPENDED", "WADMIN_PERMISSION_MODE", "WADMIN_TS_HOURS_PER_DAY", "WADMIN_STS_TEMPLATE_ID", "WADMIN_STAT_MAX_HR_PER_DAY", "WADMIN_LIST_SEPARATOR", "CREATED_REV_COUNTER", "WADMIN_LOGICAL_READONLY", "WADMIN_STAT_3PRD_1ST_START", "WADMIN_TS_MIN_HR_PER_TS", "WADMIN_ALLOW_LOCAL_BASE_CALS_IN_ENTERPRISE", "WADMIN_STAT_PROT_ACT", "WADMIN_STAT_3PRD_2ND_END");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public WebAdminDataSet()
	{
		BeginInit();
		InitClass();
		CollectionChangeEventHandler value = SchemaChanged;
		base.Tables.CollectionChanged += value;
		base.Relations.CollectionChanged += value;
		EndInit();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	protected WebAdminDataSet(SerializationInfo info, StreamingContext context)
		: base(info, context, ConstructSchema: false)
	{
		if (IsBinarySerialized(info, context))
		{
			InitVars(initTable: false);
			CollectionChangeEventHandler value = SchemaChanged;
			Tables.CollectionChanged += value;
			Relations.CollectionChanged += value;
			return;
		}
		string s = (string)info.GetValue("XmlSchema", typeof(string));
		if (DetermineSchemaSerializationMode(info, context) == SchemaSerializationMode.IncludeSchema)
		{
			DataSet dataSet = new DataSet();
			dataSet.ReadXmlSchema(new XmlTextReader(new StringReader(s)));
			if (dataSet.Tables["WebAdmin"] != null)
			{
				base.Tables.Add(new WebAdminDataTable(dataSet.Tables["WebAdmin"]));
			}
			base.DataSetName = dataSet.DataSetName;
			base.Prefix = dataSet.Prefix;
			base.Namespace = dataSet.Namespace;
			base.Locale = dataSet.Locale;
			base.CaseSensitive = dataSet.CaseSensitive;
			base.EnforceConstraints = dataSet.EnforceConstraints;
			Merge(dataSet, preserveChanges: false, MissingSchemaAction.Add);
			InitVars();
		}
		else
		{
			ReadXmlSchema(new XmlTextReader(new StringReader(s)));
		}
		GetSerializationData(info, context);
		CollectionChangeEventHandler value2 = SchemaChanged;
		base.Tables.CollectionChanged += value2;
		Relations.CollectionChanged += value2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	protected override void InitializeDerivedDataSet()
	{
		BeginInit();
		InitClass();
		EndInit();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public override DataSet Clone()
	{
		WebAdminDataSet webAdminDataSet = (WebAdminDataSet)base.Clone();
		webAdminDataSet.InitVars();
		webAdminDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return webAdminDataSet;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	protected override bool ShouldSerializeTables()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	protected override bool ShouldSerializeRelations()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	protected override void ReadXmlSerializable(XmlReader reader)
	{
		if (DetermineSchemaSerializationMode(reader) == SchemaSerializationMode.IncludeSchema)
		{
			Reset();
			DataSet dataSet = new DataSet();
			dataSet.ReadXml(reader);
			if (dataSet.Tables["WebAdmin"] != null)
			{
				base.Tables.Add(new WebAdminDataTable(dataSet.Tables["WebAdmin"]));
			}
			base.DataSetName = dataSet.DataSetName;
			base.Prefix = dataSet.Prefix;
			base.Namespace = dataSet.Namespace;
			base.Locale = dataSet.Locale;
			base.CaseSensitive = dataSet.CaseSensitive;
			base.EnforceConstraints = dataSet.EnforceConstraints;
			Merge(dataSet, preserveChanges: false, MissingSchemaAction.Add);
			InitVars();
		}
		else
		{
			ReadXml(reader);
			InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	protected override XmlSchema GetSchemaSerializable()
	{
		MemoryStream memoryStream = new MemoryStream();
		WriteXmlSchema(new XmlTextWriter(memoryStream, null));
		memoryStream.Position = 0L;
		return XmlSchema.Read(new XmlTextReader(memoryStream), null);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	internal void InitVars()
	{
		InitVars(initTable: true);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	internal void InitVars(bool initTable)
	{
		tableWebAdmin = (WebAdminDataTable)base.Tables["WebAdmin"];
		if (initTable && tableWebAdmin != null)
		{
			tableWebAdmin.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "WebAdminDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/WebAdminDataSet/";
		base.EnforceConstraints = false;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableWebAdmin = new WebAdminDataTable();
		base.Tables.Add(tableWebAdmin);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeWebAdmin()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void SchemaChanged(object sender, CollectionChangeEventArgs e)
	{
		if (e.Action == CollectionChangeAction.Remove)
		{
			InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public static XmlSchemaComplexType GetTypedDataSetSchema(XmlSchemaSet xs)
	{
		WebAdminDataSet webAdminDataSet = new WebAdminDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = webAdminDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = webAdminDataSet.GetSchemaSerializable();
		if (xs.Contains(schemaSerializable.TargetNamespace))
		{
			MemoryStream memoryStream = new MemoryStream();
			MemoryStream memoryStream2 = new MemoryStream();
			try
			{
				XmlSchema xmlSchema = null;
				schemaSerializable.Write(memoryStream);
				IEnumerator enumerator = xs.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
				while (enumerator.MoveNext())
				{
					xmlSchema = (XmlSchema)enumerator.Current;
					memoryStream2.SetLength(0L);
					xmlSchema.Write(memoryStream2);
					if (memoryStream.Length == memoryStream2.Length)
					{
						memoryStream.Position = 0L;
						memoryStream2.Position = 0L;
						while (memoryStream.Position != memoryStream.Length && memoryStream.ReadByte() == memoryStream2.ReadByte())
						{
						}
						if (memoryStream.Position == memoryStream.Length)
						{
							return xmlSchemaComplexType;
						}
					}
				}
			}
			finally
			{
				memoryStream?.Close();
				memoryStream2?.Close();
			}
		}
		xs.Add(schemaSerializable);
		return xmlSchemaComplexType;
	}
}
