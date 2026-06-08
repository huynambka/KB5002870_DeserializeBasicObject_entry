using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.Serialization;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SqlServer.Server;

namespace Microsoft.Office.Project.Server.DataAccessLayer.Generated;

internal abstract class AdminDalBase : DAL.SubDal
{
	protected class UserPropertiesUdtRecord
	{
		internal string propname;

		internal string propstring;

		internal byte[] propdata;

		internal string persistkey;

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<UserPropertiesUdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("propname", SqlDbType.NVarChar, 255L), new SqlMetaData("propstring", SqlDbType.NVarChar, -1L), new SqlMetaData("propdata", SqlDbType.VarBinary, -1L), new SqlMetaData("persistkey", SqlDbType.NVarChar, 255L));
			foreach (UserPropertiesUdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.propname, udtRecord.propstring, udtRecord.propdata, udtRecord.persistkey);
				yield return sqlRecord;
			}
		}
	}

	protected class SiteMapRowUdtRecord
	{
		internal Guid SM_UID;

		internal Guid SM_PARENT_UID;

		internal int SM_ORDER;

		internal string SM_CUSTOM_TITLE;

		internal string SM_CUSTOM_URL;

		internal bool SM_HIDDEN;

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<SiteMapRowUdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("SM_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("SM_PARENT_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("SM_ORDER", SqlDbType.Int), new SqlMetaData("SM_CUSTOM_TITLE", SqlDbType.NVarChar, 255L), new SqlMetaData("SM_CUSTOM_URL", SqlDbType.NVarChar, -1L), new SqlMetaData("SM_HIDDEN", SqlDbType.Bit));
			foreach (SiteMapRowUdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.SM_UID, udtRecord.SM_PARENT_UID, udtRecord.SM_ORDER, udtRecord.SM_CUSTOM_TITLE, udtRecord.SM_CUSTOM_URL, udtRecord.SM_HIDDEN);
				yield return sqlRecord;
			}
		}
	}

	protected class EventHandlers2UdtRecord
	{
		internal Guid EventHandlerUid;

		internal string Name;

		internal string AssemblyName;

		internal string ClassName;

		internal int EventId;

		internal string Description;

		internal int OrderFired;

		internal string EndpointUrl;

		internal string AppId;

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<EventHandlers2UdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("EventHandlerUid", SqlDbType.UniqueIdentifier), new SqlMetaData("Name", SqlDbType.NVarChar, 255L), new SqlMetaData("AssemblyName", SqlDbType.NVarChar, 255L), new SqlMetaData("ClassName", SqlDbType.NVarChar, 255L), new SqlMetaData("EventId", SqlDbType.Int), new SqlMetaData("Description", SqlDbType.NVarChar, 1000L), new SqlMetaData("OrderFired", SqlDbType.Int), new SqlMetaData("EndpointUrl", SqlDbType.NVarChar, 255L), new SqlMetaData("AppId", SqlDbType.NVarChar, -1L));
			foreach (EventHandlers2UdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.EventHandlerUid, udtRecord.Name, udtRecord.AssemblyName, udtRecord.ClassName, udtRecord.EventId, udtRecord.Description, udtRecord.OrderFired, udtRecord.EndpointUrl, udtRecord.AppId);
				yield return sqlRecord;
			}
		}
	}

	public class WebAdminAuditInfoUdtRecord
	{
		internal string AUDIT_WEB_ADMIN_SETTING;

		internal string AUDIT_WEB_ADMIN_SETTING_OLD_VALUE;

		internal string AUDIT_WEB_ADMIN_SETTING_NEW_VALUE;

		internal Guid AUDIT_RES_UID;

		internal string AUDIT_RES_NAME;

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<WebAdminAuditInfoUdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("AUDIT_WEB_ADMIN_SETTING", SqlDbType.NVarChar, 255L), new SqlMetaData("AUDIT_WEB_ADMIN_SETTING_OLD_VALUE", SqlDbType.NVarChar, 255L), new SqlMetaData("AUDIT_WEB_ADMIN_SETTING_NEW_VALUE", SqlDbType.NVarChar, 255L), new SqlMetaData("AUDIT_RES_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("AUDIT_RES_NAME", SqlDbType.NVarChar, 255L));
			foreach (WebAdminAuditInfoUdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.AUDIT_WEB_ADMIN_SETTING, udtRecord.AUDIT_WEB_ADMIN_SETTING_OLD_VALUE, udtRecord.AUDIT_WEB_ADMIN_SETTING_NEW_VALUE, udtRecord.AUDIT_RES_UID, udtRecord.AUDIT_RES_NAME);
				yield return sqlRecord;
			}
		}
	}

	public sealed class GetProjectCurrency_BatchResult : BatchResultForNonQuery
	{
		public string ServerCurrency => GetOutParameterValue<string>("@ServerCurrency");
	}

	[Serializable]
	private class ReadCategoryListSecurityCategoriesDataSet : SecurityCategoriesDataSet, ISerializable
	{
		public ReadCategoryListSecurityCategoriesDataSet()
		{
			DataColumnCollection columns = base.SecurityCategories.Columns;
			columns.Remove("WSEC_CAT_DESC");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(SecurityCategoriesDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadCheckedOutEGlobalProject_ObsoleteProjectDataSet : ProjectDataSet, ISerializable
	{
		public ReadCheckedOutEGlobalProject_ObsoleteProjectDataSet()
		{
			DataColumnCollection columns = base.Project.Columns;
			columns.Remove("PROJ_PROP_AUTHOR");
			columns.Remove("PROJ_IDENTIFIER");
			columns.Remove("CAL_UID");
			columns.Remove("CAL_NAME");
			columns.Remove("PROJ_PROP_CATEGORY");
			columns.Remove("PROJ_PROP_COMPANY");
			columns.Remove("PROJ_PROP_KEYWORDS");
			columns.Remove("PROJ_PROP_MANAGER");
			columns.Remove("PROJ_PROP_SUBJECT");
			columns.Remove("PROJ_PROP_TITLE");
			columns.Remove("PROJ_OPT_CALC_ACT_COSTS");
			columns.Remove("PROJ_OPT_CRITICAL_SLACK_LIMIT");
			columns.Remove("PROJ_OPT_CURRENCY_DIGITS");
			columns.Remove("PROJ_OPT_CURRENCY_POSITION");
			columns.Remove("PROJ_OPT_CURRENCY_SYMBOL");
			columns.Remove("PROJ_OPT_CURRENCY_CODE");
			columns.Remove("PROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN");
			columns.Remove("PROJ_INFO_CURRENT_DATE");
			columns.Remove("PROJ_OPT_DEF_FINISH_TIME");
			columns.Remove("PROJ_OPT_DEF_FIX_COST_ACCRUAL");
			columns.Remove("PROJ_OPT_DEF_OVT_RATE");
			columns.Remove("PROJ_OPT_DEF_STD_RATE");
			columns.Remove("PROJ_OPT_DEF_START_TIME");
			columns.Remove("PROJ_OPT_DEF_TASK_TYPE");
			columns.Remove("WPROJ_TRACKING_METHOD");
			columns.Remove("PROJ_OPT_DUR_ENTRY_FMT");
			columns.Remove("PROJ_INFO_FINISH_DATE");
			columns.Remove("PROJ_OPT_HONOR_CONSTRAINTS");
			columns.Remove("PROJ_OPT_MULT_CRITICAL_PATHS");
			columns.Remove("PROJ_INFO_SCHED_FROM");
			columns.Remove("PROJ_OPT_SPLIT_IN_PROGRESS");
			columns.Remove("PROJ_OPT_SPREAD_ACT_COSTS");
			columns.Remove("PROJ_OPT_SPREAD_PCT_COMP");
			columns.Remove("PROJ_INFO_START_DATE");
			columns.Remove("PROJ_INFO_STATUS_DATE");
			columns.Remove("PROJ_OPT_TASK_UPDATES_RES");
			columns.Remove("PROJ_OPT_WORK_ENTRY_FMT");
			columns.Remove("PROJ_OPT_NEW_TASK_EST");
			columns.Remove("PROJ_PROTECTED_ACTUALS_SYNCH");
			columns.Remove("ProjectOptionDefaultOvertimeRateFormat");
			columns.Remove("ProjectOptionDefaultStandardRateFormat");
			columns.Remove("PROJ_OPT_FY_START_MONTH");
			columns.Remove("PROJ_OPT_FY_USE_START_YR");
			columns.Remove("PROJ_OPT_MINUTES_PER_DAY");
			columns.Remove("PROJ_OPT_MINUTES_PER_WEEK");
			columns.Remove("PROJ_OPT_DAYS_PER_MONTH");
			columns.Remove("PROJ_OPT_MOVE_ACTUAL_IF_LATER");
			columns.Remove("PROJ_OPT_MOVE_ACTUAL_TO_STATUS");
			columns.Remove("PROJ_OPT_MOVE_REMAINING_IF_EARLIER");
			columns.Remove("PROJ_OPT_MOVE_REMAINING_TO_STATUS");
			columns.Remove("PROJ_OPT_SHOW_EST_DUR");
			columns.Remove("PROJ_OPT_WEEK_START_DAY");
			columns.Remove("WPROJ_ISSUE_LIST_NAME");
			columns.Remove("WPROJ_RISK_LIST_NAME");
			columns.Remove("WPROJ_STS_SUBWEB_NAME");
			columns.Remove("WSTS_SERVER_UID");
			columns.Remove("ProjectOwnerID");
			columns.Remove("PROJ_SESSION_UID");
			columns.Remove("PROJ_SESSION_DESCRIPTION");
			columns.Remove("PROJ_STALE_FLAGS");
			columns.Remove("WPROJ_DESCRIPTION");
			columns.Remove("WPROJ_LAST_PUB");
			columns.Remove("PROJ_LAST_SAVED");
			columns.Remove("PROJ_SUMMARY_TASK_UID");
			columns.Remove("CREATED_DATE");
			columns.Remove("ENTERPRISE_PROJECT_TYPE_UID");
			columns.Remove("ENTERPRISE_PROJECT_TYPE_NAME");
			columns.Remove("WORKFLOW_INSTANCE_UID");
			columns.Remove("PHASE_UID");
			columns.Remove("PHASE_NAME");
			columns.Remove("STAGE_UID");
			columns.Remove("STAGE_NAME");
			columns.Remove("SKIP_TO_STAGE_UID");
			columns.Remove("OPTIMIZER_SOLUTION_UID");
			columns.Remove("PLANNER_SOLUTION_UID");
			columns.Remove("OPTIMIZER_DECISION");
			columns.Remove("PLANNER_DECISION");
			columns.Remove("PLANNER_START_DATE");
			columns.Remove("PLANNER_END_DATE");
			columns.Remove("OPTIMIZER_FORCE_ALIAS_LT_VALUE_UID");
			columns.Remove("PLANNER_FORCE_ALIAS_LT_VALUE_UID");
			columns.Remove("PROJ_NEW_TASKS_ARE_MANUAL");
			columns.Remove("PROJ_WINPROJ_VERSION_NUMBER");
			columns.Remove("IDEA_WEB_UID");
			columns.Remove("IDEA_LIST_UID");
			columns.Remove("IDEA_ITEM_ID");
			columns.Remove("PROJ_IS_TASK_LIST");
			columns.Remove("HAS_WRITE_LOCK");
			columns.Remove("PROJ_UTILIZATION_TYPE");
			columns.Remove("PROJ_UTILIZATION_DATE");
			columns.Remove("PROJ_WORKSPACE_FULL_URL");
			columns.Remove("TASK_PCT_COMP");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ProjectDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadCheckedOutEGlobalProjectProjectDataSet : ProjectDataSet, ISerializable
	{
		public ReadCheckedOutEGlobalProjectProjectDataSet()
		{
			DataColumnCollection columns = base.Project.Columns;
			columns.Remove("PROJ_PROP_AUTHOR");
			columns.Remove("PROJ_IDENTIFIER");
			columns.Remove("CAL_UID");
			columns.Remove("CAL_NAME");
			columns.Remove("PROJ_PROP_CATEGORY");
			columns.Remove("PROJ_PROP_COMPANY");
			columns.Remove("PROJ_PROP_KEYWORDS");
			columns.Remove("PROJ_PROP_MANAGER");
			columns.Remove("PROJ_PROP_SUBJECT");
			columns.Remove("PROJ_PROP_TITLE");
			columns.Remove("PROJ_OPT_CALC_ACT_COSTS");
			columns.Remove("PROJ_OPT_CRITICAL_SLACK_LIMIT");
			columns.Remove("PROJ_OPT_CURRENCY_DIGITS");
			columns.Remove("PROJ_OPT_CURRENCY_POSITION");
			columns.Remove("PROJ_OPT_CURRENCY_SYMBOL");
			columns.Remove("PROJ_OPT_CURRENCY_CODE");
			columns.Remove("PROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN");
			columns.Remove("PROJ_INFO_CURRENT_DATE");
			columns.Remove("PROJ_OPT_DEF_FINISH_TIME");
			columns.Remove("PROJ_OPT_DEF_FIX_COST_ACCRUAL");
			columns.Remove("PROJ_OPT_DEF_OVT_RATE");
			columns.Remove("PROJ_OPT_DEF_STD_RATE");
			columns.Remove("PROJ_OPT_DEF_START_TIME");
			columns.Remove("PROJ_OPT_DEF_TASK_TYPE");
			columns.Remove("WPROJ_TRACKING_METHOD");
			columns.Remove("PROJ_OPT_DUR_ENTRY_FMT");
			columns.Remove("PROJ_INFO_FINISH_DATE");
			columns.Remove("PROJ_OPT_HONOR_CONSTRAINTS");
			columns.Remove("PROJ_OPT_MULT_CRITICAL_PATHS");
			columns.Remove("PROJ_INFO_SCHED_FROM");
			columns.Remove("PROJ_OPT_SPLIT_IN_PROGRESS");
			columns.Remove("PROJ_OPT_SPREAD_ACT_COSTS");
			columns.Remove("PROJ_OPT_SPREAD_PCT_COMP");
			columns.Remove("PROJ_INFO_START_DATE");
			columns.Remove("PROJ_INFO_STATUS_DATE");
			columns.Remove("PROJ_OPT_TASK_UPDATES_RES");
			columns.Remove("PROJ_OPT_WORK_ENTRY_FMT");
			columns.Remove("PROJ_OPT_NEW_TASK_EST");
			columns.Remove("PROJ_PROTECTED_ACTUALS_SYNCH");
			columns.Remove("ProjectOptionDefaultOvertimeRateFormat");
			columns.Remove("ProjectOptionDefaultStandardRateFormat");
			columns.Remove("PROJ_OPT_FY_START_MONTH");
			columns.Remove("PROJ_OPT_FY_USE_START_YR");
			columns.Remove("PROJ_OPT_MINUTES_PER_DAY");
			columns.Remove("PROJ_OPT_MINUTES_PER_WEEK");
			columns.Remove("PROJ_OPT_DAYS_PER_MONTH");
			columns.Remove("PROJ_OPT_MOVE_ACTUAL_IF_LATER");
			columns.Remove("PROJ_OPT_MOVE_ACTUAL_TO_STATUS");
			columns.Remove("PROJ_OPT_MOVE_REMAINING_IF_EARLIER");
			columns.Remove("PROJ_OPT_MOVE_REMAINING_TO_STATUS");
			columns.Remove("PROJ_OPT_SHOW_EST_DUR");
			columns.Remove("PROJ_OPT_WEEK_START_DAY");
			columns.Remove("WPROJ_ISSUE_LIST_NAME");
			columns.Remove("WPROJ_RISK_LIST_NAME");
			columns.Remove("WPROJ_STS_SUBWEB_NAME");
			columns.Remove("WSTS_SERVER_UID");
			columns.Remove("ProjectOwnerID");
			columns.Remove("PROJ_SESSION_UID");
			columns.Remove("PROJ_SESSION_DESCRIPTION");
			columns.Remove("PROJ_STALE_FLAGS");
			columns.Remove("WPROJ_DESCRIPTION");
			columns.Remove("WPROJ_LAST_PUB");
			columns.Remove("PROJ_LAST_SAVED");
			columns.Remove("PROJ_SUMMARY_TASK_UID");
			columns.Remove("CREATED_DATE");
			columns.Remove("ENTERPRISE_PROJECT_TYPE_UID");
			columns.Remove("ENTERPRISE_PROJECT_TYPE_NAME");
			columns.Remove("WORKFLOW_INSTANCE_UID");
			columns.Remove("PHASE_UID");
			columns.Remove("PHASE_NAME");
			columns.Remove("STAGE_UID");
			columns.Remove("STAGE_NAME");
			columns.Remove("SKIP_TO_STAGE_UID");
			columns.Remove("OPTIMIZER_SOLUTION_UID");
			columns.Remove("PLANNER_SOLUTION_UID");
			columns.Remove("OPTIMIZER_DECISION");
			columns.Remove("PLANNER_DECISION");
			columns.Remove("PLANNER_START_DATE");
			columns.Remove("PLANNER_END_DATE");
			columns.Remove("OPTIMIZER_FORCE_ALIAS_LT_VALUE_UID");
			columns.Remove("PLANNER_FORCE_ALIAS_LT_VALUE_UID");
			columns.Remove("PROJ_NEW_TASKS_ARE_MANUAL");
			columns.Remove("PROJ_WINPROJ_VERSION_NUMBER");
			columns.Remove("IDEA_WEB_UID");
			columns.Remove("IDEA_LIST_UID");
			columns.Remove("IDEA_ITEM_ID");
			columns.Remove("PROJ_IS_TASK_LIST");
			columns.Remove("HAS_WRITE_LOCK");
			columns.Remove("PROJ_UTILIZATION_TYPE");
			columns.Remove("PROJ_UTILIZATION_DATE");
			columns.Remove("PROJ_WORKSPACE_FULL_URL");
			columns.Remove("TASK_PCT_COMP");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ProjectDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadCheckedOutProjects_ObsoleteProjectDataSet : ProjectDataSet, ISerializable
	{
		public ReadCheckedOutProjects_ObsoleteProjectDataSet()
		{
			DataColumnCollection columns = base.Project.Columns;
			columns.Remove("PROJ_PROP_AUTHOR");
			columns.Remove("PROJ_IDENTIFIER");
			columns.Remove("CAL_UID");
			columns.Remove("CAL_NAME");
			columns.Remove("PROJ_PROP_CATEGORY");
			columns.Remove("PROJ_PROP_COMPANY");
			columns.Remove("PROJ_PROP_KEYWORDS");
			columns.Remove("PROJ_PROP_MANAGER");
			columns.Remove("PROJ_PROP_SUBJECT");
			columns.Remove("PROJ_PROP_TITLE");
			columns.Remove("PROJ_OPT_CALC_ACT_COSTS");
			columns.Remove("PROJ_OPT_CRITICAL_SLACK_LIMIT");
			columns.Remove("PROJ_OPT_CURRENCY_DIGITS");
			columns.Remove("PROJ_OPT_CURRENCY_POSITION");
			columns.Remove("PROJ_OPT_CURRENCY_SYMBOL");
			columns.Remove("PROJ_OPT_CURRENCY_CODE");
			columns.Remove("PROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN");
			columns.Remove("PROJ_INFO_CURRENT_DATE");
			columns.Remove("PROJ_OPT_DEF_FINISH_TIME");
			columns.Remove("PROJ_OPT_DEF_FIX_COST_ACCRUAL");
			columns.Remove("PROJ_OPT_DEF_OVT_RATE");
			columns.Remove("PROJ_OPT_DEF_STD_RATE");
			columns.Remove("PROJ_OPT_DEF_START_TIME");
			columns.Remove("PROJ_OPT_DEF_TASK_TYPE");
			columns.Remove("WPROJ_TRACKING_METHOD");
			columns.Remove("PROJ_OPT_DUR_ENTRY_FMT");
			columns.Remove("PROJ_INFO_FINISH_DATE");
			columns.Remove("PROJ_OPT_HONOR_CONSTRAINTS");
			columns.Remove("PROJ_OPT_MULT_CRITICAL_PATHS");
			columns.Remove("PROJ_INFO_SCHED_FROM");
			columns.Remove("PROJ_OPT_SPLIT_IN_PROGRESS");
			columns.Remove("PROJ_OPT_SPREAD_ACT_COSTS");
			columns.Remove("PROJ_OPT_SPREAD_PCT_COMP");
			columns.Remove("PROJ_INFO_START_DATE");
			columns.Remove("PROJ_INFO_STATUS_DATE");
			columns.Remove("PROJ_OPT_TASK_UPDATES_RES");
			columns.Remove("PROJ_OPT_WORK_ENTRY_FMT");
			columns.Remove("PROJ_OPT_NEW_TASK_EST");
			columns.Remove("PROJ_PROTECTED_ACTUALS_SYNCH");
			columns.Remove("ProjectOptionDefaultOvertimeRateFormat");
			columns.Remove("ProjectOptionDefaultStandardRateFormat");
			columns.Remove("PROJ_OPT_FY_START_MONTH");
			columns.Remove("PROJ_OPT_FY_USE_START_YR");
			columns.Remove("PROJ_OPT_MINUTES_PER_DAY");
			columns.Remove("PROJ_OPT_MINUTES_PER_WEEK");
			columns.Remove("PROJ_OPT_DAYS_PER_MONTH");
			columns.Remove("PROJ_OPT_MOVE_ACTUAL_IF_LATER");
			columns.Remove("PROJ_OPT_MOVE_ACTUAL_TO_STATUS");
			columns.Remove("PROJ_OPT_MOVE_REMAINING_IF_EARLIER");
			columns.Remove("PROJ_OPT_MOVE_REMAINING_TO_STATUS");
			columns.Remove("PROJ_OPT_SHOW_EST_DUR");
			columns.Remove("PROJ_OPT_WEEK_START_DAY");
			columns.Remove("WPROJ_ISSUE_LIST_NAME");
			columns.Remove("WPROJ_RISK_LIST_NAME");
			columns.Remove("WPROJ_STS_SUBWEB_NAME");
			columns.Remove("WSTS_SERVER_UID");
			columns.Remove("ProjectOwnerID");
			columns.Remove("PROJ_SESSION_UID");
			columns.Remove("PROJ_SESSION_DESCRIPTION");
			columns.Remove("PROJ_STALE_FLAGS");
			columns.Remove("WPROJ_DESCRIPTION");
			columns.Remove("WPROJ_LAST_PUB");
			columns.Remove("PROJ_LAST_SAVED");
			columns.Remove("PROJ_SUMMARY_TASK_UID");
			columns.Remove("CREATED_DATE");
			columns.Remove("ENTERPRISE_PROJECT_TYPE_UID");
			columns.Remove("ENTERPRISE_PROJECT_TYPE_NAME");
			columns.Remove("WORKFLOW_INSTANCE_UID");
			columns.Remove("PHASE_UID");
			columns.Remove("PHASE_NAME");
			columns.Remove("STAGE_UID");
			columns.Remove("STAGE_NAME");
			columns.Remove("SKIP_TO_STAGE_UID");
			columns.Remove("OPTIMIZER_SOLUTION_UID");
			columns.Remove("PLANNER_SOLUTION_UID");
			columns.Remove("OPTIMIZER_DECISION");
			columns.Remove("PLANNER_DECISION");
			columns.Remove("PLANNER_START_DATE");
			columns.Remove("PLANNER_END_DATE");
			columns.Remove("OPTIMIZER_FORCE_ALIAS_LT_VALUE_UID");
			columns.Remove("PLANNER_FORCE_ALIAS_LT_VALUE_UID");
			columns.Remove("PROJ_NEW_TASKS_ARE_MANUAL");
			columns.Remove("PROJ_WINPROJ_VERSION_NUMBER");
			columns.Remove("IDEA_WEB_UID");
			columns.Remove("IDEA_LIST_UID");
			columns.Remove("IDEA_ITEM_ID");
			columns.Remove("PROJ_IS_TASK_LIST");
			columns.Remove("HAS_WRITE_LOCK");
			columns.Remove("PROJ_UTILIZATION_TYPE");
			columns.Remove("PROJ_UTILIZATION_DATE");
			columns.Remove("PROJ_WORKSPACE_FULL_URL");
			columns.Remove("TASK_PCT_COMP");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ProjectDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadCheckedOutProjectsProjectDataSet : ProjectDataSet, ISerializable
	{
		public ReadCheckedOutProjectsProjectDataSet()
		{
			DataColumnCollection columns = base.Project.Columns;
			columns.Remove("PROJ_PROP_AUTHOR");
			columns.Remove("PROJ_IDENTIFIER");
			columns.Remove("CAL_UID");
			columns.Remove("CAL_NAME");
			columns.Remove("PROJ_PROP_CATEGORY");
			columns.Remove("PROJ_PROP_COMPANY");
			columns.Remove("PROJ_PROP_KEYWORDS");
			columns.Remove("PROJ_PROP_MANAGER");
			columns.Remove("PROJ_PROP_SUBJECT");
			columns.Remove("PROJ_PROP_TITLE");
			columns.Remove("PROJ_OPT_CALC_ACT_COSTS");
			columns.Remove("PROJ_OPT_CRITICAL_SLACK_LIMIT");
			columns.Remove("PROJ_OPT_CURRENCY_DIGITS");
			columns.Remove("PROJ_OPT_CURRENCY_POSITION");
			columns.Remove("PROJ_OPT_CURRENCY_SYMBOL");
			columns.Remove("PROJ_OPT_CURRENCY_CODE");
			columns.Remove("PROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN");
			columns.Remove("PROJ_INFO_CURRENT_DATE");
			columns.Remove("PROJ_OPT_DEF_FINISH_TIME");
			columns.Remove("PROJ_OPT_DEF_FIX_COST_ACCRUAL");
			columns.Remove("PROJ_OPT_DEF_OVT_RATE");
			columns.Remove("PROJ_OPT_DEF_STD_RATE");
			columns.Remove("PROJ_OPT_DEF_START_TIME");
			columns.Remove("PROJ_OPT_DEF_TASK_TYPE");
			columns.Remove("WPROJ_TRACKING_METHOD");
			columns.Remove("PROJ_OPT_DUR_ENTRY_FMT");
			columns.Remove("PROJ_INFO_FINISH_DATE");
			columns.Remove("PROJ_OPT_HONOR_CONSTRAINTS");
			columns.Remove("PROJ_OPT_MULT_CRITICAL_PATHS");
			columns.Remove("PROJ_INFO_SCHED_FROM");
			columns.Remove("PROJ_OPT_SPLIT_IN_PROGRESS");
			columns.Remove("PROJ_OPT_SPREAD_ACT_COSTS");
			columns.Remove("PROJ_OPT_SPREAD_PCT_COMP");
			columns.Remove("PROJ_INFO_START_DATE");
			columns.Remove("PROJ_INFO_STATUS_DATE");
			columns.Remove("PROJ_OPT_TASK_UPDATES_RES");
			columns.Remove("PROJ_OPT_WORK_ENTRY_FMT");
			columns.Remove("PROJ_OPT_NEW_TASK_EST");
			columns.Remove("PROJ_PROTECTED_ACTUALS_SYNCH");
			columns.Remove("ProjectOptionDefaultOvertimeRateFormat");
			columns.Remove("ProjectOptionDefaultStandardRateFormat");
			columns.Remove("PROJ_OPT_FY_START_MONTH");
			columns.Remove("PROJ_OPT_FY_USE_START_YR");
			columns.Remove("PROJ_OPT_MINUTES_PER_DAY");
			columns.Remove("PROJ_OPT_MINUTES_PER_WEEK");
			columns.Remove("PROJ_OPT_DAYS_PER_MONTH");
			columns.Remove("PROJ_OPT_MOVE_ACTUAL_IF_LATER");
			columns.Remove("PROJ_OPT_MOVE_ACTUAL_TO_STATUS");
			columns.Remove("PROJ_OPT_MOVE_REMAINING_IF_EARLIER");
			columns.Remove("PROJ_OPT_MOVE_REMAINING_TO_STATUS");
			columns.Remove("PROJ_OPT_SHOW_EST_DUR");
			columns.Remove("PROJ_OPT_WEEK_START_DAY");
			columns.Remove("WPROJ_ISSUE_LIST_NAME");
			columns.Remove("WPROJ_RISK_LIST_NAME");
			columns.Remove("WPROJ_STS_SUBWEB_NAME");
			columns.Remove("WSTS_SERVER_UID");
			columns.Remove("ProjectOwnerID");
			columns.Remove("PROJ_SESSION_UID");
			columns.Remove("PROJ_SESSION_DESCRIPTION");
			columns.Remove("PROJ_STALE_FLAGS");
			columns.Remove("WPROJ_DESCRIPTION");
			columns.Remove("WPROJ_LAST_PUB");
			columns.Remove("PROJ_LAST_SAVED");
			columns.Remove("PROJ_SUMMARY_TASK_UID");
			columns.Remove("CREATED_DATE");
			columns.Remove("ENTERPRISE_PROJECT_TYPE_UID");
			columns.Remove("ENTERPRISE_PROJECT_TYPE_NAME");
			columns.Remove("WORKFLOW_INSTANCE_UID");
			columns.Remove("PHASE_UID");
			columns.Remove("PHASE_NAME");
			columns.Remove("STAGE_UID");
			columns.Remove("STAGE_NAME");
			columns.Remove("SKIP_TO_STAGE_UID");
			columns.Remove("OPTIMIZER_SOLUTION_UID");
			columns.Remove("PLANNER_SOLUTION_UID");
			columns.Remove("OPTIMIZER_DECISION");
			columns.Remove("PLANNER_DECISION");
			columns.Remove("PLANNER_START_DATE");
			columns.Remove("PLANNER_END_DATE");
			columns.Remove("OPTIMIZER_FORCE_ALIAS_LT_VALUE_UID");
			columns.Remove("PLANNER_FORCE_ALIAS_LT_VALUE_UID");
			columns.Remove("PROJ_NEW_TASKS_ARE_MANUAL");
			columns.Remove("PROJ_WINPROJ_VERSION_NUMBER");
			columns.Remove("IDEA_WEB_UID");
			columns.Remove("IDEA_LIST_UID");
			columns.Remove("IDEA_ITEM_ID");
			columns.Remove("PROJ_IS_TASK_LIST");
			columns.Remove("HAS_WRITE_LOCK");
			columns.Remove("PROJ_UTILIZATION_TYPE");
			columns.Remove("PROJ_UTILIZATION_DATE");
			columns.Remove("PROJ_WORKSPACE_FULL_URL");
			columns.Remove("TASK_PCT_COMP");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ProjectDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadCheckedOutProjectsForManager_ObsoleteProjectDataSet : ProjectDataSet, ISerializable
	{
		public ReadCheckedOutProjectsForManager_ObsoleteProjectDataSet()
		{
			DataColumnCollection columns = base.Project.Columns;
			columns.Remove("PROJ_PROP_AUTHOR");
			columns.Remove("PROJ_IDENTIFIER");
			columns.Remove("CAL_UID");
			columns.Remove("CAL_NAME");
			columns.Remove("PROJ_PROP_CATEGORY");
			columns.Remove("PROJ_PROP_COMPANY");
			columns.Remove("PROJ_PROP_KEYWORDS");
			columns.Remove("PROJ_PROP_MANAGER");
			columns.Remove("PROJ_PROP_SUBJECT");
			columns.Remove("PROJ_PROP_TITLE");
			columns.Remove("PROJ_OPT_CALC_ACT_COSTS");
			columns.Remove("PROJ_OPT_CRITICAL_SLACK_LIMIT");
			columns.Remove("PROJ_OPT_CURRENCY_DIGITS");
			columns.Remove("PROJ_OPT_CURRENCY_POSITION");
			columns.Remove("PROJ_OPT_CURRENCY_SYMBOL");
			columns.Remove("PROJ_OPT_CURRENCY_CODE");
			columns.Remove("PROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN");
			columns.Remove("PROJ_INFO_CURRENT_DATE");
			columns.Remove("PROJ_OPT_DEF_FINISH_TIME");
			columns.Remove("PROJ_OPT_DEF_FIX_COST_ACCRUAL");
			columns.Remove("PROJ_OPT_DEF_OVT_RATE");
			columns.Remove("PROJ_OPT_DEF_STD_RATE");
			columns.Remove("PROJ_OPT_DEF_START_TIME");
			columns.Remove("PROJ_OPT_DEF_TASK_TYPE");
			columns.Remove("WPROJ_TRACKING_METHOD");
			columns.Remove("PROJ_OPT_DUR_ENTRY_FMT");
			columns.Remove("PROJ_INFO_FINISH_DATE");
			columns.Remove("PROJ_OPT_HONOR_CONSTRAINTS");
			columns.Remove("PROJ_OPT_MULT_CRITICAL_PATHS");
			columns.Remove("PROJ_INFO_SCHED_FROM");
			columns.Remove("PROJ_OPT_SPLIT_IN_PROGRESS");
			columns.Remove("PROJ_OPT_SPREAD_ACT_COSTS");
			columns.Remove("PROJ_OPT_SPREAD_PCT_COMP");
			columns.Remove("PROJ_INFO_START_DATE");
			columns.Remove("PROJ_INFO_STATUS_DATE");
			columns.Remove("PROJ_OPT_TASK_UPDATES_RES");
			columns.Remove("PROJ_OPT_WORK_ENTRY_FMT");
			columns.Remove("PROJ_OPT_NEW_TASK_EST");
			columns.Remove("PROJ_PROTECTED_ACTUALS_SYNCH");
			columns.Remove("ProjectOptionDefaultOvertimeRateFormat");
			columns.Remove("ProjectOptionDefaultStandardRateFormat");
			columns.Remove("PROJ_OPT_FY_START_MONTH");
			columns.Remove("PROJ_OPT_FY_USE_START_YR");
			columns.Remove("PROJ_OPT_MINUTES_PER_DAY");
			columns.Remove("PROJ_OPT_MINUTES_PER_WEEK");
			columns.Remove("PROJ_OPT_DAYS_PER_MONTH");
			columns.Remove("PROJ_OPT_MOVE_ACTUAL_IF_LATER");
			columns.Remove("PROJ_OPT_MOVE_ACTUAL_TO_STATUS");
			columns.Remove("PROJ_OPT_MOVE_REMAINING_IF_EARLIER");
			columns.Remove("PROJ_OPT_MOVE_REMAINING_TO_STATUS");
			columns.Remove("PROJ_OPT_SHOW_EST_DUR");
			columns.Remove("PROJ_OPT_WEEK_START_DAY");
			columns.Remove("WPROJ_ISSUE_LIST_NAME");
			columns.Remove("WPROJ_RISK_LIST_NAME");
			columns.Remove("WPROJ_STS_SUBWEB_NAME");
			columns.Remove("WSTS_SERVER_UID");
			columns.Remove("ProjectOwnerID");
			columns.Remove("PROJ_SESSION_UID");
			columns.Remove("PROJ_SESSION_DESCRIPTION");
			columns.Remove("PROJ_STALE_FLAGS");
			columns.Remove("WPROJ_DESCRIPTION");
			columns.Remove("WPROJ_LAST_PUB");
			columns.Remove("PROJ_LAST_SAVED");
			columns.Remove("PROJ_SUMMARY_TASK_UID");
			columns.Remove("CREATED_DATE");
			columns.Remove("ENTERPRISE_PROJECT_TYPE_UID");
			columns.Remove("ENTERPRISE_PROJECT_TYPE_NAME");
			columns.Remove("WORKFLOW_INSTANCE_UID");
			columns.Remove("PHASE_UID");
			columns.Remove("PHASE_NAME");
			columns.Remove("STAGE_UID");
			columns.Remove("STAGE_NAME");
			columns.Remove("SKIP_TO_STAGE_UID");
			columns.Remove("OPTIMIZER_SOLUTION_UID");
			columns.Remove("PLANNER_SOLUTION_UID");
			columns.Remove("OPTIMIZER_DECISION");
			columns.Remove("PLANNER_DECISION");
			columns.Remove("PLANNER_START_DATE");
			columns.Remove("PLANNER_END_DATE");
			columns.Remove("OPTIMIZER_FORCE_ALIAS_LT_VALUE_UID");
			columns.Remove("PLANNER_FORCE_ALIAS_LT_VALUE_UID");
			columns.Remove("PROJ_NEW_TASKS_ARE_MANUAL");
			columns.Remove("PROJ_WINPROJ_VERSION_NUMBER");
			columns.Remove("IDEA_WEB_UID");
			columns.Remove("IDEA_LIST_UID");
			columns.Remove("IDEA_ITEM_ID");
			columns.Remove("PROJ_IS_TASK_LIST");
			columns.Remove("HAS_WRITE_LOCK");
			columns.Remove("PROJ_UTILIZATION_TYPE");
			columns.Remove("PROJ_UTILIZATION_DATE");
			columns.Remove("PROJ_WORKSPACE_FULL_URL");
			columns.Remove("TASK_PCT_COMP");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ProjectDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadCheckedOutProjectsForManagerProjectDataSet : ProjectDataSet, ISerializable
	{
		public ReadCheckedOutProjectsForManagerProjectDataSet()
		{
			DataColumnCollection columns = base.Project.Columns;
			columns.Remove("PROJ_PROP_AUTHOR");
			columns.Remove("PROJ_IDENTIFIER");
			columns.Remove("CAL_UID");
			columns.Remove("CAL_NAME");
			columns.Remove("PROJ_PROP_CATEGORY");
			columns.Remove("PROJ_PROP_COMPANY");
			columns.Remove("PROJ_PROP_KEYWORDS");
			columns.Remove("PROJ_PROP_MANAGER");
			columns.Remove("PROJ_PROP_SUBJECT");
			columns.Remove("PROJ_PROP_TITLE");
			columns.Remove("PROJ_OPT_CALC_ACT_COSTS");
			columns.Remove("PROJ_OPT_CRITICAL_SLACK_LIMIT");
			columns.Remove("PROJ_OPT_CURRENCY_DIGITS");
			columns.Remove("PROJ_OPT_CURRENCY_POSITION");
			columns.Remove("PROJ_OPT_CURRENCY_SYMBOL");
			columns.Remove("PROJ_OPT_CURRENCY_CODE");
			columns.Remove("PROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN");
			columns.Remove("PROJ_INFO_CURRENT_DATE");
			columns.Remove("PROJ_OPT_DEF_FINISH_TIME");
			columns.Remove("PROJ_OPT_DEF_FIX_COST_ACCRUAL");
			columns.Remove("PROJ_OPT_DEF_OVT_RATE");
			columns.Remove("PROJ_OPT_DEF_STD_RATE");
			columns.Remove("PROJ_OPT_DEF_START_TIME");
			columns.Remove("PROJ_OPT_DEF_TASK_TYPE");
			columns.Remove("WPROJ_TRACKING_METHOD");
			columns.Remove("PROJ_OPT_DUR_ENTRY_FMT");
			columns.Remove("PROJ_INFO_FINISH_DATE");
			columns.Remove("PROJ_OPT_HONOR_CONSTRAINTS");
			columns.Remove("PROJ_OPT_MULT_CRITICAL_PATHS");
			columns.Remove("PROJ_INFO_SCHED_FROM");
			columns.Remove("PROJ_OPT_SPLIT_IN_PROGRESS");
			columns.Remove("PROJ_OPT_SPREAD_ACT_COSTS");
			columns.Remove("PROJ_OPT_SPREAD_PCT_COMP");
			columns.Remove("PROJ_INFO_START_DATE");
			columns.Remove("PROJ_INFO_STATUS_DATE");
			columns.Remove("PROJ_OPT_TASK_UPDATES_RES");
			columns.Remove("PROJ_OPT_WORK_ENTRY_FMT");
			columns.Remove("PROJ_OPT_NEW_TASK_EST");
			columns.Remove("PROJ_PROTECTED_ACTUALS_SYNCH");
			columns.Remove("ProjectOptionDefaultOvertimeRateFormat");
			columns.Remove("ProjectOptionDefaultStandardRateFormat");
			columns.Remove("PROJ_OPT_FY_START_MONTH");
			columns.Remove("PROJ_OPT_FY_USE_START_YR");
			columns.Remove("PROJ_OPT_MINUTES_PER_DAY");
			columns.Remove("PROJ_OPT_MINUTES_PER_WEEK");
			columns.Remove("PROJ_OPT_DAYS_PER_MONTH");
			columns.Remove("PROJ_OPT_MOVE_ACTUAL_IF_LATER");
			columns.Remove("PROJ_OPT_MOVE_ACTUAL_TO_STATUS");
			columns.Remove("PROJ_OPT_MOVE_REMAINING_IF_EARLIER");
			columns.Remove("PROJ_OPT_MOVE_REMAINING_TO_STATUS");
			columns.Remove("PROJ_OPT_SHOW_EST_DUR");
			columns.Remove("PROJ_OPT_WEEK_START_DAY");
			columns.Remove("WPROJ_ISSUE_LIST_NAME");
			columns.Remove("WPROJ_RISK_LIST_NAME");
			columns.Remove("WPROJ_STS_SUBWEB_NAME");
			columns.Remove("WSTS_SERVER_UID");
			columns.Remove("ProjectOwnerID");
			columns.Remove("PROJ_SESSION_UID");
			columns.Remove("PROJ_SESSION_DESCRIPTION");
			columns.Remove("PROJ_STALE_FLAGS");
			columns.Remove("WPROJ_DESCRIPTION");
			columns.Remove("WPROJ_LAST_PUB");
			columns.Remove("PROJ_LAST_SAVED");
			columns.Remove("PROJ_SUMMARY_TASK_UID");
			columns.Remove("CREATED_DATE");
			columns.Remove("ENTERPRISE_PROJECT_TYPE_UID");
			columns.Remove("ENTERPRISE_PROJECT_TYPE_NAME");
			columns.Remove("WORKFLOW_INSTANCE_UID");
			columns.Remove("PHASE_UID");
			columns.Remove("PHASE_NAME");
			columns.Remove("STAGE_UID");
			columns.Remove("STAGE_NAME");
			columns.Remove("SKIP_TO_STAGE_UID");
			columns.Remove("OPTIMIZER_SOLUTION_UID");
			columns.Remove("PLANNER_SOLUTION_UID");
			columns.Remove("OPTIMIZER_DECISION");
			columns.Remove("PLANNER_DECISION");
			columns.Remove("PLANNER_START_DATE");
			columns.Remove("PLANNER_END_DATE");
			columns.Remove("OPTIMIZER_FORCE_ALIAS_LT_VALUE_UID");
			columns.Remove("PLANNER_FORCE_ALIAS_LT_VALUE_UID");
			columns.Remove("PROJ_NEW_TASKS_ARE_MANUAL");
			columns.Remove("PROJ_WINPROJ_VERSION_NUMBER");
			columns.Remove("IDEA_WEB_UID");
			columns.Remove("IDEA_LIST_UID");
			columns.Remove("IDEA_ITEM_ID");
			columns.Remove("PROJ_IS_TASK_LIST");
			columns.Remove("HAS_WRITE_LOCK");
			columns.Remove("PROJ_UTILIZATION_TYPE");
			columns.Remove("PROJ_UTILIZATION_DATE");
			columns.Remove("PROJ_WORKSPACE_FULL_URL");
			columns.Remove("TASK_PCT_COMP");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ProjectDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadEventReceiversEventHandlersDataSet : EventHandlersDataSet, ISerializable
	{
		public ReadEventReceiversEventHandlersDataSet()
		{
			DataColumnCollection columns = base.EventHandlers.Columns;
			columns.Remove("Order");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(EventHandlersDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadGroupCategoryPermissionsSecurityGroupsDataSet : SecurityGroupsDataSet, ISerializable
	{
		public ReadGroupCategoryPermissionsSecurityGroupsDataSet()
		{
			DataColumnCollection columns = base.CategoryPermissions.Columns;
			columns.Remove("WSEC_CAT_UID");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(SecurityGroupsDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadGroupListSecurityGroupsDataSet : SecurityGroupsDataSet, ISerializable
	{
		public ReadGroupListSecurityGroupsDataSet()
		{
			DataColumnCollection columns = base.SecurityGroups.Columns;
			columns.Remove("WSEC_GRP_DESC");
			columns.Remove("WSEC_GRP_AD_GROUP");
			columns.Remove("WSEC_GRP_AD_GUID");
			columns.Remove("WSEC_GRP_AD_LOG");
			columns.Remove("WSEC_GRP_AD_LASTSYNC");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(SecurityGroupsDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadProjectsForManagerProjectDataSet : ProjectDataSet, ISerializable
	{
		public ReadProjectsForManagerProjectDataSet()
		{
			DataColumnCollection columns = base.Project.Columns;
			columns.Remove("PROJ_NAME");
			columns.Remove("PROJ_TYPE");
			columns.Remove("PROJ_PROP_AUTHOR");
			columns.Remove("PROJ_IDENTIFIER");
			columns.Remove("CAL_UID");
			columns.Remove("CAL_NAME");
			columns.Remove("PROJ_PROP_CATEGORY");
			columns.Remove("PROJ_PROP_COMPANY");
			columns.Remove("PROJ_PROP_KEYWORDS");
			columns.Remove("PROJ_PROP_MANAGER");
			columns.Remove("PROJ_PROP_SUBJECT");
			columns.Remove("PROJ_PROP_TITLE");
			columns.Remove("PROJ_OPT_CALC_ACT_COSTS");
			columns.Remove("PROJ_OPT_CRITICAL_SLACK_LIMIT");
			columns.Remove("PROJ_OPT_CURRENCY_DIGITS");
			columns.Remove("PROJ_OPT_CURRENCY_POSITION");
			columns.Remove("PROJ_OPT_CURRENCY_SYMBOL");
			columns.Remove("PROJ_OPT_CURRENCY_CODE");
			columns.Remove("PROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN");
			columns.Remove("PROJ_INFO_CURRENT_DATE");
			columns.Remove("PROJ_OPT_DEF_FINISH_TIME");
			columns.Remove("PROJ_OPT_DEF_FIX_COST_ACCRUAL");
			columns.Remove("PROJ_OPT_DEF_OVT_RATE");
			columns.Remove("PROJ_OPT_DEF_STD_RATE");
			columns.Remove("PROJ_OPT_DEF_START_TIME");
			columns.Remove("PROJ_OPT_DEF_TASK_TYPE");
			columns.Remove("WPROJ_TRACKING_METHOD");
			columns.Remove("PROJ_OPT_DUR_ENTRY_FMT");
			columns.Remove("PROJ_INFO_FINISH_DATE");
			columns.Remove("PROJ_OPT_HONOR_CONSTRAINTS");
			columns.Remove("PROJ_OPT_MULT_CRITICAL_PATHS");
			columns.Remove("PROJ_INFO_SCHED_FROM");
			columns.Remove("PROJ_OPT_SPLIT_IN_PROGRESS");
			columns.Remove("PROJ_OPT_SPREAD_ACT_COSTS");
			columns.Remove("PROJ_OPT_SPREAD_PCT_COMP");
			columns.Remove("PROJ_INFO_START_DATE");
			columns.Remove("PROJ_INFO_STATUS_DATE");
			columns.Remove("PROJ_OPT_TASK_UPDATES_RES");
			columns.Remove("PROJ_OPT_WORK_ENTRY_FMT");
			columns.Remove("PROJ_OPT_NEW_TASK_EST");
			columns.Remove("PROJ_PROTECTED_ACTUALS_SYNCH");
			columns.Remove("ProjectOptionDefaultOvertimeRateFormat");
			columns.Remove("ProjectOptionDefaultStandardRateFormat");
			columns.Remove("PROJ_OPT_FY_START_MONTH");
			columns.Remove("PROJ_OPT_FY_USE_START_YR");
			columns.Remove("PROJ_OPT_MINUTES_PER_DAY");
			columns.Remove("PROJ_OPT_MINUTES_PER_WEEK");
			columns.Remove("PROJ_OPT_DAYS_PER_MONTH");
			columns.Remove("PROJ_OPT_MOVE_ACTUAL_IF_LATER");
			columns.Remove("PROJ_OPT_MOVE_ACTUAL_TO_STATUS");
			columns.Remove("PROJ_OPT_MOVE_REMAINING_IF_EARLIER");
			columns.Remove("PROJ_OPT_MOVE_REMAINING_TO_STATUS");
			columns.Remove("PROJ_OPT_SHOW_EST_DUR");
			columns.Remove("PROJ_OPT_WEEK_START_DAY");
			columns.Remove("WPROJ_ISSUE_LIST_NAME");
			columns.Remove("WPROJ_RISK_LIST_NAME");
			columns.Remove("WPROJ_STS_SUBWEB_NAME");
			columns.Remove("WSTS_SERVER_UID");
			columns.Remove("ProjectOwnerID");
			columns.Remove("PROJ_CHECKOUTBY");
			columns.Remove("PROJ_CHECKOUTDATE");
			columns.Remove("PROJ_SESSION_UID");
			columns.Remove("PROJ_SESSION_DESCRIPTION");
			columns.Remove("PROJ_STALE_FLAGS");
			columns.Remove("WPROJ_DESCRIPTION");
			columns.Remove("WPROJ_LAST_PUB");
			columns.Remove("PROJ_LAST_SAVED");
			columns.Remove("PROJ_SUMMARY_TASK_UID");
			columns.Remove("CREATED_DATE");
			columns.Remove("ENTERPRISE_PROJECT_TYPE_UID");
			columns.Remove("ENTERPRISE_PROJECT_TYPE_NAME");
			columns.Remove("WORKFLOW_INSTANCE_UID");
			columns.Remove("PHASE_UID");
			columns.Remove("PHASE_NAME");
			columns.Remove("STAGE_UID");
			columns.Remove("STAGE_NAME");
			columns.Remove("SKIP_TO_STAGE_UID");
			columns.Remove("OPTIMIZER_SOLUTION_UID");
			columns.Remove("PLANNER_SOLUTION_UID");
			columns.Remove("OPTIMIZER_DECISION");
			columns.Remove("PLANNER_DECISION");
			columns.Remove("PLANNER_START_DATE");
			columns.Remove("PLANNER_END_DATE");
			columns.Remove("OPTIMIZER_FORCE_ALIAS_LT_VALUE_UID");
			columns.Remove("PLANNER_FORCE_ALIAS_LT_VALUE_UID");
			columns.Remove("PROJ_NEW_TASKS_ARE_MANUAL");
			columns.Remove("PROJ_WINPROJ_VERSION_NUMBER");
			columns.Remove("IDEA_WEB_UID");
			columns.Remove("IDEA_LIST_UID");
			columns.Remove("IDEA_ITEM_ID");
			columns.Remove("PROJ_IS_TASK_LIST");
			columns.Remove("HAS_WRITE_LOCK");
			columns.Remove("PROJ_UTILIZATION_TYPE");
			columns.Remove("PROJ_UTILIZATION_DATE");
			columns.Remove("PROJ_WORKSPACE_FULL_URL");
			columns.Remove("TASK_PCT_COMP");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ProjectDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadTemplateListSecurityTemplatesDataSet : SecurityTemplatesDataSet, ISerializable
	{
		public ReadTemplateListSecurityTemplatesDataSet()
		{
			DataColumnCollection columns = base.SecurityTemplates.Columns;
			columns.Remove("WSEC_TMPL_DESC");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(SecurityTemplatesDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadSiteMapSiteMapDataSet : SiteMapDataSet, ISerializable
	{
		public ReadSiteMapSiteMapDataSet()
		{
			DataColumnCollection columns = base.SiteMap.Columns;
			columns.Remove("SM_TITLE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(SiteMapDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadBrokenProjectSitesProjectUpdatesDataSet : ProjectUpdatesDataSet, ISerializable
	{
		public ReadBrokenProjectSitesProjectUpdatesDataSet()
		{
			DataColumnCollection columns = base.Project.Columns;
			columns.Remove("UPDATE_SEQUENCE_NUMBER");
			columns.Remove("UPDATE_COLUMN_NAMES");
			columns.Remove("PROJ_NAME");
			columns.Remove("PROJ_TYPE");
			columns.Remove("PROJ_PROP_AUTHOR");
			columns.Remove("CAL_UID");
			columns.Remove("CAL_NAME");
			columns.Remove("PROJ_PROP_CATEGORY");
			columns.Remove("PROJ_PROP_COMPANY");
			columns.Remove("PROJ_PROP_KEYWORDS");
			columns.Remove("PROJ_PROP_MANAGER");
			columns.Remove("PROJ_PROP_SUBJECT");
			columns.Remove("PROJ_PROP_TITLE");
			columns.Remove("PROJ_OPT_CALC_ACT_COSTS");
			columns.Remove("PROJ_OPT_CRITICAL_SLACK_LIMIT");
			columns.Remove("PROJ_OPT_CURRENCY_DIGITS");
			columns.Remove("PROJ_OPT_CURRENCY_POSITION");
			columns.Remove("PROJ_OPT_CURRENCY_SYMBOL");
			columns.Remove("PROJ_OPT_CURRENCY_CODE");
			columns.Remove("PROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN");
			columns.Remove("PROJ_NEW_TASKS_ARE_MANUAL");
			columns.Remove("PROJ_INFO_CURRENT_DATE");
			columns.Remove("PROJ_OPT_DEF_FINISH_TIME");
			columns.Remove("PROJ_OPT_DEF_FIX_COST_ACCRUAL");
			columns.Remove("PROJ_OPT_DEF_OVT_RATE");
			columns.Remove("PROJ_OPT_DEF_STD_RATE");
			columns.Remove("PROJ_OPT_DEF_START_TIME");
			columns.Remove("PROJ_OPT_DEF_TASK_TYPE");
			columns.Remove("WPROJ_TRACKING_METHOD");
			columns.Remove("PROJ_OPT_DUR_ENTRY_FMT");
			columns.Remove("PROJ_INFO_FINISH_DATE");
			columns.Remove("PROJ_OPT_HONOR_CONSTRAINTS");
			columns.Remove("PROJ_OPT_MULT_CRITICAL_PATHS");
			columns.Remove("PROJ_INFO_SCHED_FROM");
			columns.Remove("PROJ_OPT_SPLIT_IN_PROGRESS");
			columns.Remove("PROJ_OPT_SPREAD_ACT_COSTS");
			columns.Remove("PROJ_OPT_SPREAD_PCT_COMP");
			columns.Remove("PROJ_INFO_START_DATE");
			columns.Remove("PROJ_INFO_STATUS_DATE");
			columns.Remove("PROJ_OPT_TASK_UPDATES_RES");
			columns.Remove("PROJ_OPT_WORK_ENTRY_FMT");
			columns.Remove("PROJ_OPT_NEW_TASK_EST");
			columns.Remove("PROJ_PROTECTED_ACTUALS_SYNCH");
			columns.Remove("ProjectOptionDefaultOvertimeRateFormat");
			columns.Remove("ProjectOptionDefaultStandardRateFormat");
			columns.Remove("PROJ_OPT_FY_START_MONTH");
			columns.Remove("PROJ_OPT_FY_USE_START_YR");
			columns.Remove("PROJ_OPT_MINUTES_PER_DAY");
			columns.Remove("PROJ_OPT_MINUTES_PER_WEEK");
			columns.Remove("PROJ_OPT_DAYS_PER_MONTH");
			columns.Remove("PROJ_OPT_MOVE_ACTUAL_IF_LATER");
			columns.Remove("PROJ_OPT_MOVE_ACTUAL_TO_STATUS");
			columns.Remove("PROJ_OPT_MOVE_REMAINING_IF_EARLIER");
			columns.Remove("PROJ_OPT_MOVE_REMAINING_TO_STATUS");
			columns.Remove("PROJ_OPT_SHOW_EST_DUR");
			columns.Remove("PROJ_OPT_WEEK_START_DAY");
			columns.Remove("WPROJ_ISSUE_LIST_NAME");
			columns.Remove("WPROJ_RISK_LIST_NAME");
			columns.Remove("ProjectOwnerID");
			columns.Remove("PROJ_CHECKOUTBY");
			columns.Remove("PROJ_CHECKOUTDATE");
			columns.Remove("PROJ_SESSION_UID");
			columns.Remove("PROJ_SESSION_DESCRIPTION");
			columns.Remove("PROJ_STALE_FLAGS");
			columns.Remove("WPROJ_DESCRIPTION");
			columns.Remove("WPROJ_LAST_PUB");
			columns.Remove("PROJ_LAST_SAVED");
			columns.Remove("CREATED_DATE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ProjectUpdatesDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadProjectSiteBaseUrlsWssServersDataSet : WssServersDataSet, ISerializable
	{
		public ReadProjectSiteBaseUrlsWssServersDataSet()
		{
			DataColumnCollection columns = base.WssServers.Columns;
			columns.Remove("WSTS_SERVER_NAME");
			columns.Remove("WSTS_SERVER_WEB_PORT");
			columns.Remove("WSTS_SERVER_ADMIN_PORT");
			columns.Remove("WSTS_WEB_PORT_IS_SSL");
			columns.Remove("WSTS_ADMIN_PORT_IS_SSL");
			columns.Remove("WSTS_MANAGED_PATH");
			columns.Remove("WSTS_EXTRANET_SERVER_NAME");
			columns.Remove("WSTS_ADMIN_SERVER_NAME");
			columns.Remove("WSTS_NETBIOS_SERVER_NAME");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(WssServersDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class GetAllWebAdminSettingsIfChangedWebAdminDataSet : WebAdminDataSet, ISerializable
	{
		public GetAllWebAdminSettingsIfChangedWebAdminDataSet()
		{
			DataColumnCollection columns = base.WebAdmin.Columns;
			columns.Remove("WADMIN_NTFY_FROM_EMAIL");
			columns.Remove("WADMIN_NTFY_EMAIL_TRAILER");
			columns.Remove("WADMIN_ORG_EMAIL_ADDRESS");
			columns.Remove("WADMIN_EMAIL_CHARSET");
			columns.Remove("WADMIN_SMTP_SERVER_NAME");
			columns.Remove("WADMIN_SMTP_SERVER_PORT");
			columns.Remove("WADMIN_STAT_PROT_ACT");
			columns.Remove("WADMIN_REMINDER_TIMER_JOB_UID");
			columns.Remove("WADMIN_SERVER_FLAGS");
			columns.Remove("WADMIN_GROUPINGGANTT_CACHE_VERSION");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(WebAdminDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class GetGanttSchemeSettingsForGuidGanttSettingsDataSet : GanttSettingsDataSet, ISerializable
	{
		public GetGanttSchemeSettingsForGuidGanttSettingsDataSet()
		{
			DataColumnCollection columns = base.GanttSettings.Columns;
			columns.Remove("WGANTT_SCHEME_UID");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(GanttSettingsDataSet));
			base.GetObjectData(info, context);
		}
	}

	internal AdminDalBase(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
	}

	public void AddWebAdminSettingsAuditEntry(IEnumerable<WebAdminAuditInfoUdtRecord> webAdminAuditData)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@web_admin_audit_data", WebAdminAuditInfoUdtRecord.ToSqlDataRecords(webAdminAuditData), "WebAdminAuditInfo");
		ExecuteStoredProcedureNoResult("MSP_ADMIN_AddWebAdminSettingsAuditEntry", sqlParameter);
	}

	public void AddWebAdminSettingsAuditEntry(ISqlBatchRequest batch, IEnumerable<WebAdminAuditInfoUdtRecord> webAdminAuditData, Action callback = null)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@web_admin_audit_data", WebAdminAuditInfoUdtRecord.ToSqlDataRecords(webAdminAuditData), "WebAdminAuditInfo");
		using SqlCommand command = CreateStoredProcedureCommand("MSP_ADMIN_AddWebAdminSettingsAuditEntry", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public int CreateCategory(Guid catUid, string catName, string catDesc)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@cat_uid", catUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@cat_name", catName, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@cat_desc", catDesc, SqlDbType.NVarChar, 1000, ParameterDirection.Input);
		return ExecuteStoredProcedureNoResult("MSP_ADMIN_CreateCategory", sqlParameter, sqlParameter2, sqlParameter3);
	}

	public void CreateCategoryGroupRelations(string grpList, Guid catUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@grp_list", grpList, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@cat_uid", catUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_ADMIN_CreateCategoryGroupRelations", sqlParameter, sqlParameter2);
	}

	public void CreateCategoryUserRelations(string resList, Guid catUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@res_list", resList, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@cat_uid", catUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_ADMIN_CreateCategoryUserRelations", sqlParameter, sqlParameter2);
	}

	public int CreateGroup(Guid grpUid, string grpName, string grpDesc, string adGrpName, Guid? adGrpGuid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@grp_uid", grpUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@grp_name", grpName, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@grp_desc", grpDesc, SqlDbType.NVarChar, 1000, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@ad_grp_name", adGrpName, SqlDbType.NVarChar, 512, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@ad_grp_guid", adGrpGuid.HasValue ? ((object)adGrpGuid.Value) : DBNull.Value, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		return ExecuteStoredProcedureNoResult("MSP_ADMIN_CreateGroup", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5);
	}

	public void CreateGroupCategoryRelations(string catList, Guid grpUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@cat_list", catList, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@grp_uid", grpUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_ADMIN_CreateGroupCategoryRelations", sqlParameter, sqlParameter2);
	}

	public void CreateGroupMembers(string userList, Guid grpUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@user_list", userList, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@grp_uid", grpUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_ADMIN_CreateGroupMembers", sqlParameter, sqlParameter2);
	}

	public int CreateProjectCategory(Guid catUid, Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@CatUid", catUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@ProjUid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		return ExecuteStoredProcedureNoResult("MSP_ADMIN_CreateProjectCategory", sqlParameter, sqlParameter2);
	}

	public void CreateUserCategoryRelations(string catList, Guid resUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@cat_list", catList, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_ADMIN_CreateUserCategoryRelations", sqlParameter, sqlParameter2);
	}

	public void CreateUserGroupMemberships(string userList, Guid resUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@user_list", userList, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_ADMIN_CreateUserGroupMemberships", sqlParameter, sqlParameter2);
	}

	public void DeleteCategories(string catList)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@cat_list", catList, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_ADMIN_DeleteCategories", sqlParameter);
	}

	public void DeleteCategoriesFac(string catList)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@cat_list", catList, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_ADMIN_DeleteCategoriesFac", sqlParameter);
	}

	public void DeleteCategoryFac(Guid catUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@cat_uid", catUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_ADMIN_DeleteCategoryFac", sqlParameter);
	}

	public DataSet DeleteCategoryGroupRelations(string groupList, Guid catUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@group_list", groupList, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@cat_uid", catUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_ADMIN_DeleteCategoryGroupRelationsReturnDeletedPermissions", sqlParameter, sqlParameter2);
		return dataSet;
	}

	public void DeleteCategoryObjectsAll(Guid catUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@cat_uid", catUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_ADMIN_DeleteCategoryObjectsAll", sqlParameter);
	}

	public void DeleteCategoryPermissionsAll(Guid catUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@cat_uid", catUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_ADMIN_DeleteCategoryPermissionsAll", sqlParameter);
	}

	public void DeleteCategoryRelationsAll(Guid catUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@cat_uid", catUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_ADMIN_DeleteCategoryRelationsAll", sqlParameter);
	}

	public void DeleteCategoryRulesAll(Guid catUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@cat_uid", catUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_ADMIN_DeleteCategoryRulesAll", sqlParameter);
	}

	public DataSet DeleteCategoryUserRelations(string resList, Guid catUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@res_list", resList, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@cat_uid", catUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_ADMIN_DeleteCategoryUserRelationsReturnDeletedPermissions", sqlParameter, sqlParameter2);
		return dataSet;
	}

	public void DeleteGroupCategoryPermissions(Guid grpUid, Guid catUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@grp_uid", grpUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@cat_uid", catUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_ADMIN_DeleteGroupCategoryPermissions", sqlParameter, sqlParameter2);
	}

	public void DeleteGroupCategoryPermissionsAll(Guid grpUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@grp_uid", grpUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_ADMIN_DeleteGroupCategoryPermissionsAll", sqlParameter);
	}

	public void DeleteGroupCategoryRelationsAll(Guid grpUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@grp_uid", grpUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_ADMIN_DeleteGroupCategoryRelationsAll", sqlParameter);
	}

	public void DeleteGroupGlobalPermissionsAll(Guid grpUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@grp_uid", grpUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_ADMIN_DeleteGroupGlobalPermissionsAll", sqlParameter);
	}

	public void DeleteGroupMembers(string userList, Guid grpUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@user_list", userList, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@grp_uid", grpUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_ADMIN_DeleteGroupMembers", sqlParameter, sqlParameter2);
	}

	public void DeleteGroupMembersAll(Guid grpUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@grp_uid", grpUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_ADMIN_DeleteGroupMembersAll", sqlParameter);
	}

	public void DeleteGroups(ISet<Guid> groupUids)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@groupUids", DAL.SubDal.IEnumerableToSqlDataRecords(groupUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		ExecuteStoredProcedureNoResult("MSP_ADMIN_DeleteGroups", sqlParameter);
	}

	public void DeleteProjectCategory(Guid catUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@CatUid", catUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_ADMIN_DeleteProjectCategory", sqlParameter);
	}

	public void DeleteTemplatePermissionsAll(Guid tmplUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@tmpl_uid", tmplUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_ADMIN_DeleteTemplatePermissionsAll", sqlParameter);
	}

	public void DeleteTemplates(string tmplList)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@tmpl_list", tmplList, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_ADMIN_DeleteTemplates", sqlParameter);
	}

	public bool GetDatabaseReadOnlyState()
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@readOnlyState", SqlDbType.Bit, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_ADMIN_GetDatabaseReadOnlyState", sqlParameter);
		return (bool)sqlParameter.Value;
	}

	public IProjectServerDataReader GetLastBackupTime()
	{
		return ExecuteStoredProcedureDataReader("MSP_ADMIN_GetLastBackupTime");
	}

	public string GetProjectCurrency(Guid projectUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@ServerCurrency", SqlDbType.NVarChar, 4, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_ADMIN_GetProjectCurrency", sqlParameter, sqlParameter2);
		return sqlParameter2.Value as string;
	}

	public GetProjectCurrency_BatchResult GetProjectCurrency(ISqlBatchRequest batch, Guid projectUid, Action<GetProjectCurrency_BatchResult> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@ServerCurrency", SqlDbType.NVarChar, 4, ParameterDirection.Output);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_ADMIN_GetProjectCurrency", sqlParameter, sqlParameter2);
		return batch.RequestExecuteNonQuery(command, callback);
	}

	public DataSet GetProjectDataForResPlanMigration(bool includeAll)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@includeAll", includeAll, SqlDbType.Bit, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_ADMIN_GetProjectDataForResPlanMigration2", sqlParameter);
		return dataSet;
	}

	public DataSet GetProjectServerSettings(ISet<string> claims, Guid resUid, Guid projectUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@claims", DAL.SubDal.IEnumerableToSqlDataRecords(claims, new SqlMetaData("Item", SqlDbType.NVarChar, -1L)), "UniqueStringArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@project_uid", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_ADMIN_GetProjectServerSettings", sqlParameter, sqlParameter2, sqlParameter3);
		dataSet.Tables[0].TableName = "Settings";
		dataSet.Tables[1].TableName = "Groups";
		return dataSet;
	}

	public DataSet ReadArchiveSettings()
	{
		DataSet dataSet = new DataSet();
		FillTypedDataSet(dataSet, new string[0], "MSP_ADMIN_ReadArchiveSettings");
		return dataSet;
	}

	public SecurityCategoriesDataSet ReadCategory(Guid catUid)
	{
		SecurityCategoriesDataSet securityCategoriesDataSet = new SecurityCategoriesDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@cat_uid", catUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		securityCategoriesDataSet.EnforceConstraints = false;
		FillTypedDataSet(securityCategoriesDataSet, new string[7] { "SecurityCategories", "UserRelations", "GroupRelations", "UserPermissions", "GroupPermissions", "SecurityCategoryObjects", "SecurityCategoryRules" }, "MSP_ADMIN_ReadCategory", sqlParameter);
		return securityCategoriesDataSet;
	}

	public SecurityCategoriesFacDataSet ReadCategoryFac(Guid catUid)
	{
		SecurityCategoriesFacDataSet securityCategoriesFacDataSet = new SecurityCategoriesFacDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@cat_uid", catUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		securityCategoriesFacDataSet.EnforceConstraints = false;
		FillTypedDataSet(securityCategoriesFacDataSet, new string[3] { "GroupedFieldAccess", "LocalCustomFieldAccess", "EnterpriseCustomFieldAccess" }, "MSP_ADMIN_ReadCategoryFac", sqlParameter);
		return securityCategoriesFacDataSet;
	}

	public DataSet ReadCategoryGroupedFieldAccess(Guid catUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@cat_uid", catUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_ADMIN_ReadCategoryGroupedFieldAccess", sqlParameter);
		dataSet.Tables[0].PrimaryKey = new DataColumn[2]
		{
			dataSet.Tables[0].Columns["WSEC_CAT_UID"],
			dataSet.Tables[0].Columns["WFIELD_GROUP"]
		};
		dataSet.Tables[0].TableName = "GroupedFieldAccess";
		return dataSet;
	}

	public DataSet ReadCategoryGroupRelations(string groupList, Guid catUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@group_list", groupList, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@cat_uid", catUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_ADMIN_ReadCategoryGroupRelations", sqlParameter, sqlParameter2);
		return dataSet;
	}

	public SecurityCategoriesDataSet ReadCategoryList()
	{
		SecurityCategoriesDataSet securityCategoriesDataSet = new ReadCategoryListSecurityCategoriesDataSet();
		securityCategoriesDataSet.EnforceConstraints = false;
		FillTypedDataSet(securityCategoriesDataSet, new string[1] { "SecurityCategories" }, "MSP_ADMIN_ReadCategoryList");
		return securityCategoriesDataSet;
	}

	public SecurityCategoriesDataSet ReadCategorySummariesAll()
	{
		SecurityCategoriesDataSet securityCategoriesDataSet = new SecurityCategoriesDataSet();
		securityCategoriesDataSet.EnforceConstraints = false;
		FillTypedDataSet(securityCategoriesDataSet, new string[1] { "SecurityCategories" }, "MSP_ADMIN_ReadCategorySummariesAll");
		return securityCategoriesDataSet;
	}

	public DataSet ReadCategoryUserRelations(string resList, Guid catUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@res_list", resList, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@cat_uid", catUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_ADMIN_ReadCategoryUserRelations", sqlParameter, sqlParameter2);
		return dataSet;
	}

	public AdminCheckedOutCalendarsDataSet ReadCheckedOutCalendars()
	{
		AdminCheckedOutCalendarsDataSet adminCheckedOutCalendarsDataSet = new AdminCheckedOutCalendarsDataSet();
		adminCheckedOutCalendarsDataSet.EnforceConstraints = false;
		FillTypedDataSet(adminCheckedOutCalendarsDataSet, new string[1] { "CheckedOutCalendars" }, "MSP_ADMIN_ReadCheckedOutCalendars");
		return adminCheckedOutCalendarsDataSet;
	}

	public AdminCheckedOutCustomFieldsDataSet ReadCheckedOutCustomFields()
	{
		AdminCheckedOutCustomFieldsDataSet adminCheckedOutCustomFieldsDataSet = new AdminCheckedOutCustomFieldsDataSet();
		adminCheckedOutCustomFieldsDataSet.EnforceConstraints = false;
		FillTypedDataSet(adminCheckedOutCustomFieldsDataSet, new string[1] { "CheckedOutCustomFields" }, "MSP_ADMIN_ReadCheckedOutCustomFields");
		return adminCheckedOutCustomFieldsDataSet;
	}

	[DAL.BuildVersionClassReference(typeof(ReadFromProjectWithNoLockDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public ProjectDataSet ReadCheckedOutEGlobalProject_Obsolete()
	{
		ProjectDataSet projectDataSet = new ReadCheckedOutEGlobalProject_ObsoleteProjectDataSet();
		projectDataSet.EnforceConstraints = false;
		FillTypedDataSet(projectDataSet, new string[1] { "Project" }, "MSP_ADMIN_ReadCheckedOutEGlobalProject");
		return projectDataSet;
	}

	public ProjectDataSet ReadCheckedOutEGlobalProject()
	{
		ProjectDataSet projectDataSet = new ReadCheckedOutEGlobalProjectProjectDataSet();
		projectDataSet.EnforceConstraints = false;
		FillTypedDataSet(projectDataSet, new string[1] { "Project" }, "MSP_ADMIN_ReadCheckedOutEGlobalProject_NoLock");
		return projectDataSet;
	}

	public AdminCheckedOutLookupTablesDataSet ReadCheckedOutLookupTables()
	{
		AdminCheckedOutLookupTablesDataSet adminCheckedOutLookupTablesDataSet = new AdminCheckedOutLookupTablesDataSet();
		adminCheckedOutLookupTablesDataSet.EnforceConstraints = false;
		FillTypedDataSet(adminCheckedOutLookupTablesDataSet, new string[1] { "CheckedOutLookupTables" }, "MSP_ADMIN_ReadCheckedOutLookupTables");
		return adminCheckedOutLookupTablesDataSet;
	}

	[DAL.BuildVersionClassReference(typeof(ReadFromProjectWithNoLockDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public ProjectDataSet ReadCheckedOutProjects_Obsolete()
	{
		ProjectDataSet projectDataSet = new ReadCheckedOutProjects_ObsoleteProjectDataSet();
		projectDataSet.EnforceConstraints = false;
		FillTypedDataSet(projectDataSet, new string[1] { "Project" }, "MSP_ADMIN_ReadCheckedOutProjects");
		return projectDataSet;
	}

	public ProjectDataSet ReadCheckedOutProjects()
	{
		ProjectDataSet projectDataSet = new ReadCheckedOutProjectsProjectDataSet();
		projectDataSet.EnforceConstraints = false;
		FillTypedDataSet(projectDataSet, new string[1] { "Project" }, "MSP_ADMIN_ReadCheckedOutProjects_NOLOCK");
		return projectDataSet;
	}

	[DAL.BuildVersionClassReference(typeof(ReadFromProjectWithNoLockDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public ProjectDataSet ReadCheckedOutProjectsForManager_Obsolete(Guid resuid)
	{
		ProjectDataSet projectDataSet = new ReadCheckedOutProjectsForManager_ObsoleteProjectDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resuid", resuid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		projectDataSet.EnforceConstraints = false;
		FillTypedDataSet(projectDataSet, new string[1] { "Project" }, "MSP_ADMIN_ReadCheckedOutProjectsForManager", sqlParameter);
		return projectDataSet;
	}

	public ProjectDataSet ReadCheckedOutProjectsForManager(Guid resuid)
	{
		ProjectDataSet projectDataSet = new ReadCheckedOutProjectsForManagerProjectDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resuid", resuid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		projectDataSet.EnforceConstraints = false;
		FillTypedDataSet(projectDataSet, new string[1] { "Project" }, "MSP_ADMIN_ReadCheckedOutProjectsForManager_NOLOCK", sqlParameter);
		return projectDataSet;
	}

	public AdminCheckedOutResourcePlansDataSet ReadCheckedOutResourcePlans()
	{
		AdminCheckedOutResourcePlansDataSet adminCheckedOutResourcePlansDataSet = new AdminCheckedOutResourcePlansDataSet();
		adminCheckedOutResourcePlansDataSet.EnforceConstraints = false;
		FillTypedDataSet(adminCheckedOutResourcePlansDataSet, new string[1] { "CheckedOutResourcePlans" }, "MSP_ADMIN_ReadCheckedOutResourcePlans");
		return adminCheckedOutResourcePlansDataSet;
	}

	public AdminCheckedOutResourcesDataSet ReadCheckedOutResources()
	{
		AdminCheckedOutResourcesDataSet adminCheckedOutResourcesDataSet = new AdminCheckedOutResourcesDataSet();
		adminCheckedOutResourcesDataSet.EnforceConstraints = false;
		FillTypedDataSet(adminCheckedOutResourcesDataSet, new string[1] { "CheckedOutResources" }, "MSP_ADMIN_ReadCheckedOutResources");
		return adminCheckedOutResourcesDataSet;
	}

	public DepartmentsDataSet ReadDepartments(int lcid)
	{
		DepartmentsDataSet departmentsDataSet = new DepartmentsDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@LCID", lcid, SqlDbType.Int, ParameterDirection.Input);
		departmentsDataSet.EnforceConstraints = false;
		FillTypedDataSet(departmentsDataSet, new string[1] { "Departments" }, "MSP_ADMIN_ReadDepartments", sqlParameter);
		return departmentsDataSet;
	}

	public BatchResultForQuery<DepartmentsDataSet> ReadDepartments(ISqlBatchRequest batch, int lcid, Action<BatchResultForQuery<DepartmentsDataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@LCID", lcid, SqlDbType.Int, ParameterDirection.Input);
		string[] tableNames = new string[1] { "Departments" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_ADMIN_ReadDepartments", sqlParameter);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<DepartmentsDataSet>, DepartmentsDataSet>(command, tableNames, callback);
	}

	public DepartmentsDataSet ReadDepartmentsByEntity(Guid entityUid, Guid entityTypeUid, int lcid)
	{
		DepartmentsDataSet departmentsDataSet = new DepartmentsDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@EntityUid", entityUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@EntityTypeUid", entityTypeUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@LCID", lcid, SqlDbType.Int, ParameterDirection.Input);
		departmentsDataSet.EnforceConstraints = false;
		FillTypedDataSet(departmentsDataSet, new string[1] { "Departments" }, "MSP_ADMIN_ReadDepartmentsByEntity", sqlParameter, sqlParameter2, sqlParameter3);
		return departmentsDataSet;
	}

	public BatchResultForQuery<DepartmentsDataSet> ReadDepartmentsByEntity(ISqlBatchRequest batch, Guid entityUid, Guid entityTypeUid, int lcid, Action<BatchResultForQuery<DepartmentsDataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@EntityUid", entityUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@EntityTypeUid", entityTypeUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@LCID", lcid, SqlDbType.Int, ParameterDirection.Input);
		string[] tableNames = new string[1] { "Departments" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_ADMIN_ReadDepartmentsByEntity", sqlParameter, sqlParameter2, sqlParameter3);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<DepartmentsDataSet>, DepartmentsDataSet>(command, tableNames, callback);
	}

	public EventHandlersDataSet ReadEventReceivers()
	{
		EventHandlersDataSet eventHandlersDataSet = new ReadEventReceiversEventHandlersDataSet();
		eventHandlersDataSet.EnforceConstraints = false;
		FillTypedDataSet(eventHandlersDataSet, new string[1] { "EventHandlers" }, "MSP_ADMIN_ReadEventReceivers");
		return eventHandlersDataSet;
	}

	public SecurityGroupsDataSet ReadGroup(Guid grpUid)
	{
		SecurityGroupsDataSet securityGroupsDataSet = new SecurityGroupsDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@grp_uid", grpUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		securityGroupsDataSet.EnforceConstraints = false;
		FillTypedDataSet(securityGroupsDataSet, new string[5] { "SecurityGroups", "GroupMembers", "SecurityPrincipleCategoryRelations", "CategoryPermissions", "GlobalPermissions" }, "MSP_ADMIN_ReadGroup", sqlParameter);
		return securityGroupsDataSet;
	}

	public SecurityGroupsDataSet ReadGroupCategoryPermissions(Guid grpUid, Guid catUid)
	{
		SecurityGroupsDataSet securityGroupsDataSet = new ReadGroupCategoryPermissionsSecurityGroupsDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@grp_uid", grpUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@cat_uid", catUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		securityGroupsDataSet.EnforceConstraints = false;
		FillTypedDataSet(securityGroupsDataSet, new string[1] { "CategoryPermissions" }, "MSP_ADMIN_ReadGroupCategoryPermissions", sqlParameter, sqlParameter2);
		return securityGroupsDataSet;
	}

	public SecurityGroupsDataSet ReadGroupCategoryPermissionsAll(Guid grpUid)
	{
		SecurityGroupsDataSet securityGroupsDataSet = new SecurityGroupsDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@grp_uid", grpUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		securityGroupsDataSet.EnforceConstraints = false;
		FillTypedDataSet(securityGroupsDataSet, new string[1] { "CategoryPermissions" }, "MSP_ADMIN_ReadGroupCategoryPermissionsAll", sqlParameter);
		return securityGroupsDataSet;
	}

	public SecurityGroupsDataSet ReadGroupCategoryRelationsAll(Guid grpUid)
	{
		SecurityGroupsDataSet securityGroupsDataSet = new SecurityGroupsDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@grp_uid", grpUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		securityGroupsDataSet.EnforceConstraints = false;
		FillTypedDataSet(securityGroupsDataSet, new string[1] { "SecurityPrincipleCategoryRelations" }, "MSP_ADMIN_ReadGroupCategoryRelationsAll", sqlParameter);
		return securityGroupsDataSet;
	}

	public SecurityGroupsDataSet ReadGroupGlobalPermissionsAll(Guid grpUid)
	{
		SecurityGroupsDataSet securityGroupsDataSet = new SecurityGroupsDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@grp_uid", grpUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		securityGroupsDataSet.EnforceConstraints = false;
		FillTypedDataSet(securityGroupsDataSet, new string[1] { "GlobalPermissions" }, "MSP_ADMIN_ReadGroupGlobalPermissionsAll", sqlParameter);
		return securityGroupsDataSet;
	}

	public SecurityGroupsDataSet ReadGroupList()
	{
		SecurityGroupsDataSet securityGroupsDataSet = new ReadGroupListSecurityGroupsDataSet();
		securityGroupsDataSet.EnforceConstraints = false;
		FillTypedDataSet(securityGroupsDataSet, new string[1] { "SecurityGroups" }, "MSP_ADMIN_ReadGroupList");
		return securityGroupsDataSet;
	}

	public SecurityGroupsDataSet ReadGroupMembers(Guid grpUid)
	{
		SecurityGroupsDataSet securityGroupsDataSet = new SecurityGroupsDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@grp_uid", grpUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		securityGroupsDataSet.EnforceConstraints = false;
		FillTypedDataSet(securityGroupsDataSet, new string[1] { "GroupMembers" }, "MSP_ADMIN_ReadGroupMembers", sqlParameter);
		return securityGroupsDataSet;
	}

	public DataSet ReadGroupMembersForGroups(ISet<Guid> groupUids)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@groupUids", DAL.SubDal.IEnumerableToSqlDataRecords(groupUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		FillTypedDataSet(dataSet, new string[0], "MSP_ADMIN_ReadGroupMembersForGroups", sqlParameter);
		return dataSet;
	}

	public SecurityGroupsDataSet ReadGroupSummariesAll()
	{
		SecurityGroupsDataSet securityGroupsDataSet = new SecurityGroupsDataSet();
		securityGroupsDataSet.EnforceConstraints = false;
		FillTypedDataSet(securityGroupsDataSet, new string[1] { "SecurityGroups" }, "MSP_ADMIN_ReadGroupSummariesAll");
		return securityGroupsDataSet;
	}

	public SecurityGroupsDataSet ReadGroupSummary(Guid grpUid)
	{
		SecurityGroupsDataSet securityGroupsDataSet = new SecurityGroupsDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@grp_uid", grpUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		securityGroupsDataSet.EnforceConstraints = false;
		FillTypedDataSet(securityGroupsDataSet, new string[1] { "SecurityGroups" }, "MSP_ADMIN_ReadGroupSummary", sqlParameter);
		return securityGroupsDataSet;
	}

	public SecurityProjectCategoriesDataSet ReadProjectCategoryByCatUid(Guid catUid)
	{
		SecurityProjectCategoriesDataSet securityProjectCategoriesDataSet = new SecurityProjectCategoriesDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@CatUid", catUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		securityProjectCategoriesDataSet.EnforceConstraints = false;
		FillTypedDataSet(securityProjectCategoriesDataSet, new string[5] { "ProjectCategories", "UserRelations", "GroupRelations", "UserPermissions", "GroupPermissions" }, "MSP_ADMIN_ReadProjectCategoryByCatUid", sqlParameter);
		return securityProjectCategoriesDataSet;
	}

	public SecurityProjectCategoriesDataSet ReadProjectCategoryByProjUid(Guid projUid)
	{
		SecurityProjectCategoriesDataSet securityProjectCategoriesDataSet = new SecurityProjectCategoriesDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjUid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		securityProjectCategoriesDataSet.EnforceConstraints = false;
		FillTypedDataSet(securityProjectCategoriesDataSet, new string[5] { "ProjectCategories", "UserRelations", "GroupRelations", "UserPermissions", "GroupPermissions" }, "MSP_ADMIN_ReadProjectCategoryByProjUid", sqlParameter);
		return securityProjectCategoriesDataSet;
	}

	public SecurityProjectCategoriesDataSet ReadProjectCategoryList()
	{
		SecurityProjectCategoriesDataSet securityProjectCategoriesDataSet = new SecurityProjectCategoriesDataSet();
		securityProjectCategoriesDataSet.EnforceConstraints = false;
		FillTypedDataSet(securityProjectCategoriesDataSet, new string[1] { "ProjectCategories" }, "MSP_ADMIN_ReadProjectCategoryList");
		return securityProjectCategoriesDataSet;
	}

	public SecurityProjectCategoriesDataSet ReadProjectCategorySummaryByCatList(string catList)
	{
		SecurityProjectCategoriesDataSet securityProjectCategoriesDataSet = new SecurityProjectCategoriesDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@CatList", catList, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		securityProjectCategoriesDataSet.EnforceConstraints = false;
		FillTypedDataSet(securityProjectCategoriesDataSet, new string[1] { "ProjectCategories" }, "MSP_ADMIN_ReadProjectCategorySummaryByCatList", sqlParameter);
		return securityProjectCategoriesDataSet;
	}

	public SecurityProjectCategoriesDataSet ReadProjectCategorySummaryByProjList(string projList)
	{
		SecurityProjectCategoriesDataSet securityProjectCategoriesDataSet = new SecurityProjectCategoriesDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjList", projList, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		securityProjectCategoriesDataSet.EnforceConstraints = false;
		FillTypedDataSet(securityProjectCategoriesDataSet, new string[1] { "ProjectCategories" }, "MSP_ADMIN_ReadProjectCategorySummaryByProjList", sqlParameter);
		return securityProjectCategoriesDataSet;
	}

	public ProjectDataSet ReadProjectsForManager(Guid resuid)
	{
		ProjectDataSet projectDataSet = new ReadProjectsForManagerProjectDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resuid", resuid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		projectDataSet.EnforceConstraints = false;
		FillTypedDataSet(projectDataSet, new string[1] { "Project" }, "MSP_ADMIN_ReadProjectsForManager", sqlParameter);
		return projectDataSet;
	}

	public ArchivedProjectsDataSet ReadProjectVersions()
	{
		ArchivedProjectsDataSet archivedProjectsDataSet = new ArchivedProjectsDataSet();
		archivedProjectsDataSet.EnforceConstraints = false;
		FillTypedDataSet(archivedProjectsDataSet, new string[1] { "Projects" }, "MSP_ADMIN_ReadProjectVersions");
		return archivedProjectsDataSet;
	}

	public DataSet ReadRemindersCount(Guid resUid, DateTime today, bool getTaskReminder, bool getTimesheetResourceLateReminder, bool getTimesheetLateReminder, bool getAdminTasksUpdatesToApproveReminder, bool getAdminTimesheetsPendingApprovalReminder, bool getAdminTimeOffRequestsToApproveReminder, bool getStatusReportReminder, bool getIssueReminder, bool getRiskReminder, bool getProjectTimesheetLinesPendingApprovalReminder)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resUid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@today", today, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@getTaskReminder", getTaskReminder, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@getTimesheetResourceLateReminder", getTimesheetResourceLateReminder, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@getTimesheetLateReminder", getTimesheetLateReminder, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@getAdminTasksUpdatesToApproveReminder", getAdminTasksUpdatesToApproveReminder, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter7 = DAL.SubDal.CreateStoredProcedureParameter("@getAdminTimesheetsPendingApprovalReminder", getAdminTimesheetsPendingApprovalReminder, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter8 = DAL.SubDal.CreateStoredProcedureParameter("@getAdminTimeOffRequestsToApproveReminder", getAdminTimeOffRequestsToApproveReminder, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter9 = DAL.SubDal.CreateStoredProcedureParameter("@getStatusReportReminder", getStatusReportReminder, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter10 = DAL.SubDal.CreateStoredProcedureParameter("@getIssueReminder", getIssueReminder, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter11 = DAL.SubDal.CreateStoredProcedureParameter("@getRiskReminder", getRiskReminder, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter12 = DAL.SubDal.CreateStoredProcedureParameter("@getProjectTimesheetLinesPendingApprovalReminder", getProjectTimesheetLinesPendingApprovalReminder, SqlDbType.Bit, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_ADMIN_ReadRemindersCount", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6, sqlParameter7, sqlParameter8, sqlParameter9, sqlParameter10, sqlParameter11, sqlParameter12);
		return dataSet;
	}

	public DataSet ReadResourcesFiltered(string filter)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@filter", filter, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_ADMIN_ReadResourcesFiltered", sqlParameter);
		return dataSet;
	}

	public DataSet ReadServerVersion()
	{
		DataSet dataSet = new DataSet();
		FillTypedDataSet(dataSet, new string[0], "MSP_ADMIN_ReadServerVersion");
		return dataSet;
	}

	public BatchResultForQuery<DataSet> ReadServerVersion(ISqlBatchRequest batch, Action<BatchResultForQuery<DataSet>> callback = null)
	{
		using SqlCommand command = CreateStoredProcedureCommand("MSP_ADMIN_ReadServerVersion");
		return batch.RequestExecuteDataSet(command, null, null, callback);
	}

	public SecurityTemplatesDataSet ReadTemplate(Guid tmplUid)
	{
		SecurityTemplatesDataSet securityTemplatesDataSet = new SecurityTemplatesDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@tmpl_uid", tmplUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		securityTemplatesDataSet.EnforceConstraints = false;
		FillTypedDataSet(securityTemplatesDataSet, new string[3] { "SecurityTemplates", "CategoryPermissions", "GlobalPermissions" }, "MSP_ADMIN_ReadTemplate", sqlParameter);
		return securityTemplatesDataSet;
	}

	public SecurityTemplatesDataSet ReadTemplateCategoryPermissions(Guid tmplUid)
	{
		SecurityTemplatesDataSet securityTemplatesDataSet = new SecurityTemplatesDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@tmpl_uid", tmplUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		securityTemplatesDataSet.EnforceConstraints = false;
		FillTypedDataSet(securityTemplatesDataSet, new string[1] { "CategoryPermissions" }, "MSP_ADMIN_ReadTemplateCategoryPermissions", sqlParameter);
		return securityTemplatesDataSet;
	}

	public SecurityTemplatesDataSet ReadTemplateGlobalPermissions(Guid tmplUid)
	{
		SecurityTemplatesDataSet securityTemplatesDataSet = new SecurityTemplatesDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@tmpl_uid", tmplUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		securityTemplatesDataSet.EnforceConstraints = false;
		FillTypedDataSet(securityTemplatesDataSet, new string[1] { "GlobalPermissions" }, "MSP_ADMIN_ReadTemplateGlobalPermissions", sqlParameter);
		return securityTemplatesDataSet;
	}

	public SecurityTemplatesDataSet ReadTemplateList()
	{
		SecurityTemplatesDataSet securityTemplatesDataSet = new ReadTemplateListSecurityTemplatesDataSet();
		securityTemplatesDataSet.EnforceConstraints = false;
		FillTypedDataSet(securityTemplatesDataSet, new string[1] { "SecurityTemplates" }, "MSP_ADMIN_ReadTemplateList");
		return securityTemplatesDataSet;
	}

	public SecurityTemplatesDataSet ReadTemplateSummariesAll()
	{
		SecurityTemplatesDataSet securityTemplatesDataSet = new SecurityTemplatesDataSet();
		securityTemplatesDataSet.EnforceConstraints = false;
		FillTypedDataSet(securityTemplatesDataSet, new string[1] { "SecurityTemplates" }, "MSP_ADMIN_ReadTemplateSummariesAll");
		return securityTemplatesDataSet;
	}

	public DataSet ReadUsersAndGroupsFiltered(string filter, bool excludeGroups)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@filter", filter, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@excludeGroups", excludeGroups, SqlDbType.Bit, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_ADMIN_ReadUsersAndGroupsFiltered", sqlParameter, sqlParameter2);
		return dataSet;
	}

	public ManageVersionsDataSet ReadVersions(string verUids)
	{
		ManageVersionsDataSet manageVersionsDataSet = new ManageVersionsDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ver_uids", verUids, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		manageVersionsDataSet.EnforceConstraints = false;
		FillTypedDataSet(manageVersionsDataSet, new string[1] { "MSP_VERSIONS" }, "MSP_ADMIN_ReadVersions", sqlParameter);
		return manageVersionsDataSet;
	}

	public ManageVersionsDataSet ReadVersionsAll()
	{
		ManageVersionsDataSet manageVersionsDataSet = new ManageVersionsDataSet();
		manageVersionsDataSet.EnforceConstraints = false;
		FillTypedDataSet(manageVersionsDataSet, new string[1] { "MSP_VERSIONS" }, "MSP_ADMIN_ReadVersionsAll");
		return manageVersionsDataSet;
	}

	public DataSet RemoveAllResourceSecurityData(ISet<Guid> resUids)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@res_uids", DAL.SubDal.IEnumerableToSqlDataRecords(resUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		FillTypedDataSet(dataSet, new string[0], "MSP_ADMIN_REMOVE_ALL_RESOURCE_SECURITY_DATA", sqlParameter);
		return dataSet;
	}

	public void SetDefaultVersion(Guid verUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ver_uid", verUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_ADMIN_SetDefaultVersion", sqlParameter);
	}

	protected void SetEventReceivers(IEnumerable<EventHandlers2UdtRecord> eventHandlers)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@EventHandlers", EventHandlers2UdtRecord.ToSqlDataRecords(eventHandlers), "EventHandlers2");
		ExecuteStoredProcedureNoResult("MSP_ADMIN_SetEventReceivers2", sqlParameter);
	}

	public int SetServerCurrency(string serverCurrency, string currencySymbol, short currencyDigits, short currencyPlacement)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ServerCurrency", serverCurrency, SqlDbType.NVarChar, 4, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@CurrencySymbol", currencySymbol, SqlDbType.NVarChar, 20, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@CurrencyDigits", currencyDigits, SqlDbType.SmallInt, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@CurrencyPlacement", currencyPlacement, SqlDbType.SmallInt, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@resultcode", SqlDbType.Int, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_ADMIN_SetServerCurrency2", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5);
		return (int)sqlParameter5.Value;
	}

	public void UpdateArchiveSettings(int archiveRetention, Guid projectsTimer, Guid resourcesTimer, Guid customFieldsTimer, Guid enterpriseGlobalTimer, Guid systemSettingsTimer, Guid categoryGroupTimer, Guid viewDefinitionsTimer)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@archiveRetention", archiveRetention, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@projectsTimer", projectsTimer, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@resourcesTimer", resourcesTimer, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@customFieldsTimer", customFieldsTimer, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@enterpriseGlobalTimer", enterpriseGlobalTimer, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@systemSettingsTimer", systemSettingsTimer, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter7 = DAL.SubDal.CreateStoredProcedureParameter("@categoryGroupTimer", categoryGroupTimer, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter8 = DAL.SubDal.CreateStoredProcedureParameter("@viewDefinitionsTimer", viewDefinitionsTimer, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_ADMIN_UpdateArchiveSettings", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6, sqlParameter7, sqlParameter8);
	}

	public DataSet ExportAdminAuditData(Guid resourceUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ResourceUID", resourceUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_ExportAdminAuditData", sqlParameter);
		dataSet.Tables[0].TableName = "AdminAuditData";
		return dataSet;
	}

	public DataSet ExportRulesData(Guid resourceUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ResourceUID", resourceUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_ExportRulesData", sqlParameter);
		dataSet.Tables[0].TableName = "RulesData";
		dataSet.Tables[1].TableName = "RuleDetailsData";
		return dataSet;
	}

	public DataSet ExportUserProperties(Guid resUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resUid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_ExportUserProperties", sqlParameter);
		dataSet.Tables[0].TableName = "WebControlSettings";
		dataSet.Tables[1].TableName = "WebControlResourcePlanEngagementSettings";
		dataSet.Tables[2].TableName = "ViewSettings";
		dataSet.Tables[3].TableName = "LastPDPViewed";
		dataSet.Tables[4].TableName = "UserSettings";
		dataSet.Tables[5].TableName = "OptimizerPlannerPlannerReqPages";
		dataSet.Tables[6].TableName = "PlannerDefPlannerResPlannerAvailPages";
		dataSet.Tables[7].TableName = "PortfolioAnalysisGridSettings";
		dataSet.Tables[8].TableName = "OtherWebSettings";
		return dataSet;
	}

	public DataSet ReadInstalledLanguages()
	{
		DataSet dataSet = new DataSet();
		FillTypedDataSet(dataSet, new string[0], "MSP_ReadInstalledLanguages");
		return dataSet;
	}

	public ReportingFiscalPeriodDataset GetFiscalPeriodChanges()
	{
		ReportingFiscalPeriodDataset reportingFiscalPeriodDataset = new ReportingFiscalPeriodDataset();
		reportingFiscalPeriodDataset.EnforceConstraints = false;
		FillTypedDataSet(reportingFiscalPeriodDataset, new string[1] { "FiscalPeriods" }, "MSP_REPORTING_GET_FISCAL_PERIOD_CHANGES");
		return reportingFiscalPeriodDataset;
	}

	public ReportingWSSListMetadataDataSet GetSPLists()
	{
		ReportingWSSListMetadataDataSet reportingWSSListMetadataDataSet = new ReportingWSSListMetadataDataSet();
		reportingWSSListMetadataDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingWSSListMetadataDataSet, new string[1] { "WSSListMetadata" }, "MSP_REPORTING_WSS_GetSPLists");
		return reportingWSSListMetadataDataSet;
	}

	public ReportingWSSFieldMetadataDataSet GetWSSTransferMetadata(int wssListType)
	{
		ReportingWSSFieldMetadataDataSet reportingWSSFieldMetadataDataSet = new ReportingWSSFieldMetadataDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@WSSListType", wssListType, SqlDbType.Int, ParameterDirection.Input);
		reportingWSSFieldMetadataDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingWSSFieldMetadataDataSet, new string[1] { "WSSFieldMetadata" }, "MSP_REPORTING_WSS_GetTransferMetadata", sqlParameter);
		return reportingWSSFieldMetadataDataSet;
	}

	public SiteMapDataSet ReadSiteMap()
	{
		SiteMapDataSet siteMapDataSet = new ReadSiteMapSiteMapDataSet();
		siteMapDataSet.EnforceConstraints = false;
		FillTypedDataSet(siteMapDataSet, new string[2] { "SiteMap", "SiteMapConfig" }, "MSP_SITEMAP_ReadSiteMap2");
		return siteMapDataSet;
	}

	protected void SetSiteMap(IEnumerable<SiteMapRowUdtRecord> newSiteMap)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@newSiteMap", SiteMapRowUdtRecord.ToSqlDataRecords(newSiteMap), "SiteMapRow");
		ExecuteStoredProcedureNoResult("MSP_SITEMAP_SetSiteMap", sqlParameter);
	}

	public void UpdateMenuItem(Guid smUid, int type, string smUrl, string customUrl, string customTitle, bool hidden)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@smUID", smUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@type", type, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@smUrl", smUrl, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@customUrl", customUrl, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@customTitle", customTitle, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@hidden", hidden, SqlDbType.Bit, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_SITEMAP_UpdateMenuItem", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6);
	}

	public ProjectUpdatesDataSet ReadBrokenProjectSites(Guid brokenServerUid, string brokenBaseUrl)
	{
		ProjectUpdatesDataSet projectUpdatesDataSet = new ReadBrokenProjectSitesProjectUpdatesDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@broken_server_uid", brokenServerUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@broken_base_url", brokenBaseUrl, SqlDbType.NVarChar, 260, ParameterDirection.Input);
		projectUpdatesDataSet.EnforceConstraints = false;
		FillTypedDataSet(projectUpdatesDataSet, new string[1] { "Project" }, "MSP_WEB_PWS_ReadBrokenProjectSites", sqlParameter, sqlParameter2);
		return projectUpdatesDataSet;
	}

	public WssServersDataSet ReadProjectSiteBaseUrls()
	{
		WssServersDataSet wssServersDataSet = new ReadProjectSiteBaseUrlsWssServersDataSet();
		wssServersDataSet.EnforceConstraints = false;
		FillTypedDataSet(wssServersDataSet, new string[1] { "WssServers" }, "MSP_WEB_PWS_ReadProjectSiteBaseUrls");
		return wssServersDataSet;
	}

	public DataSet ReadSubwebNames(string serverUids)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@server_uids", serverUids, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_PWS_ReadSubwebNames", sqlParameter);
		return dataSet;
	}

	public void StoreProjectSiteBaseUrl(Guid wstsServerUid, string wssServerUrl)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@WSTS_SERVER_UID", wstsServerUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@WSS_SERVER_URL", wssServerUrl, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WEB_PWS_StoreProjectSiteBaseUrl", sqlParameter, sqlParameter2);
	}

	public void DeleteFiscalPeriodObjectsByYear(int fiscalYear)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@fiscalYear", fiscalYear, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_DeleteFiscalPeriodObjectsByYear", sqlParameter);
	}

	public void DeleteUserPropertiesBasedOnPersistenceKey(string persistkey)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@persistkey", persistkey, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_DeleteUserPropertiesBasedOnPersistenceKey", sqlParameter);
	}

	public DataSet GetAllAssignedResourcesForWSSSync(Guid projUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@proj_uid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_GetAllAssignedResourcesForWSSSync", sqlParameter);
		return dataSet;
	}

	public FiscalYearDataSet GetAllFiscalYears()
	{
		FiscalYearDataSet fiscalYearDataSet = new FiscalYearDataSet();
		fiscalYearDataSet.EnforceConstraints = false;
		FillTypedDataSet(fiscalYearDataSet, new string[1] { "FiscalYears" }, "MSP_WEB_SP_QRY_GetAllFiscalYears");
		return fiscalYearDataSet;
	}

	public GanttSchemesDataSet GetAllGanttSchemes()
	{
		GanttSchemesDataSet ganttSchemesDataSet = new GanttSchemesDataSet();
		ganttSchemesDataSet.EnforceConstraints = false;
		FillTypedDataSet(ganttSchemesDataSet, new string[1] { "GanttSchemes" }, "MSP_WEB_SP_QRY_GetAllGanttSchemes");
		return ganttSchemesDataSet;
	}

	public GroupSchemesDataSet GetAllGroupSchemes()
	{
		GroupSchemesDataSet groupSchemesDataSet = new GroupSchemesDataSet();
		groupSchemesDataSet.EnforceConstraints = false;
		FillTypedDataSet(groupSchemesDataSet, new string[1] { "GroupSchemes" }, "MSP_WEB_SP_QRY_GetAllGroupSchemes");
		return groupSchemesDataSet;
	}

	public DataSet GetAllProjectsWSSInfo()
	{
		DataSet dataSet = new DataSet();
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_GetAllProjectsWSSInfo");
		return dataSet;
	}

	public DataSet GetAllProjectsWSSInfoExtended()
	{
		DataSet dataSet = new DataSet();
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_GetAllProjectsWSSInfoExtended");
		return dataSet;
	}

	public DataSet GetAllResourceNamesForProjUIDForWSSSync(Guid projUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@proj_uid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_GetAllResourceNamesForProjUIDForWSSSync", sqlParameter);
		return dataSet;
	}

	public WebAdminDataSet GetAllWebAdminSettingsIfChanged(Guid? cachedVersion)
	{
		WebAdminDataSet webAdminDataSet = new GetAllWebAdminSettingsIfChangedWebAdminDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@cachedVersion", cachedVersion.HasValue ? ((object)cachedVersion.Value) : DBNull.Value, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		webAdminDataSet.EnforceConstraints = false;
		FillTypedDataSet(webAdminDataSet, new string[1] { "WebAdmin" }, "MSP_WEB_SP_QRY_GetAllWebAdminSettingsIfChanged", sqlParameter);
		return webAdminDataSet;
	}

	public BatchResultForQuery<WebAdminDataSet> GetAllWebAdminSettingsIfChanged(ISqlBatchRequest batch, Guid? cachedVersion, Action<BatchResultForQuery<WebAdminDataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@cachedVersion", cachedVersion.HasValue ? ((object)cachedVersion.Value) : DBNull.Value, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		string[] tableNames = new string[1] { "WebAdmin" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_WEB_SP_QRY_GetAllWebAdminSettingsIfChanged", sqlParameter);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<WebAdminDataSet>, WebAdminDataSet>(command, tableNames, callback);
	}

	public DataSet GetDBCleanableProjects()
	{
		DataSet dataSet = new DataSet();
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_GetDBCleanableProjects");
		dataSet.Tables[0].PrimaryKey = new DataColumn[1] { dataSet.Tables[0].Columns["PROJ_UID"] };
		dataSet.Tables[0].TableName = "Project";
		return dataSet;
	}

	public FiscalPeriodDataSet GetFiscalMonthsByYear(int fiscalYear)
	{
		FiscalPeriodDataSet fiscalPeriodDataSet = new FiscalPeriodDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@fiscalYear", fiscalYear, SqlDbType.Int, ParameterDirection.Input);
		fiscalPeriodDataSet.EnforceConstraints = false;
		FillTypedDataSet(fiscalPeriodDataSet, new string[1] { "FiscalPeriods" }, "MSP_WEB_SP_QRY_GetFiscalMonthsByYear", sqlParameter);
		return fiscalPeriodDataSet;
	}

	public GanttSettingsDataSet GetGanttSchemeSettings(DateTime p0, DateTime p1, int p2)
	{
		GanttSettingsDataSet ganttSettingsDataSet = new GanttSettingsDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@p0", p0, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@p1", p1, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@p2", p2, SqlDbType.Int, ParameterDirection.Input);
		ganttSettingsDataSet.EnforceConstraints = false;
		FillTypedDataSet(ganttSettingsDataSet, new string[1] { "GanttSettings" }, "MSP_WEB_SP_QRY_GetGanttSchemeSettings", sqlParameter, sqlParameter2, sqlParameter3);
		return ganttSettingsDataSet;
	}

	public GanttSettingsDataSet GetGanttSchemeSettingsForGuid(Guid p0)
	{
		GanttSettingsDataSet ganttSettingsDataSet = new GetGanttSchemeSettingsForGuidGanttSettingsDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@p0", p0, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ganttSettingsDataSet.EnforceConstraints = false;
		FillTypedDataSet(ganttSettingsDataSet, new string[1] { "GanttSettings" }, "MSP_WEB_SP_QRY_GetGanttSchemeSettingsForGuid", sqlParameter);
		return ganttSettingsDataSet;
	}

	public GroupSettingsDataSet GetGroupSchemeSettings(int p0)
	{
		GroupSettingsDataSet groupSettingsDataSet = new GroupSettingsDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@p0", p0, SqlDbType.Int, ParameterDirection.Input);
		groupSettingsDataSet.EnforceConstraints = false;
		FillTypedDataSet(groupSettingsDataSet, new string[1] { "GroupSettings" }, "MSP_WEB_SP_QRY_GetGroupSchemeSettings", sqlParameter);
		return groupSettingsDataSet;
	}

	public DataSet GetManagerNameForProjUIDForWSSSync(Guid projUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@proj_uid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_GetManagerNameForProjUIDForWSSSync", sqlParameter);
		return dataSet;
	}

	public DataSet GetOnePeriod(Guid periodUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@periodUID", periodUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_GetOnePeriod", sqlParameter);
		dataSet.Tables[0].PrimaryKey = new DataColumn[1] { dataSet.Tables[0].Columns["WPRD_UID"] };
		dataSet.Tables[0].TableName = "MSP_WEB_TIME_PERIODS";
		return dataSet;
	}

	public BatchResultForQuery<DataSet> GetOnePeriod(ISqlBatchRequest batch, Guid periodUid, Action<BatchResultForQuery<DataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@periodUID", periodUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		string[] tableNames = new string[1] { "MSP_WEB_TIME_PERIODS" };
		string[][] primaryKeys = new string[1][] { new string[1] { "WPRD_UID" } };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_WEB_SP_QRY_GetOnePeriod", sqlParameter);
		return batch.RequestExecuteDataSet(command, tableNames, primaryKeys, callback);
	}

	public DataSet GetOrphanProjects()
	{
		DataSet dataSet = new DataSet();
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_GetOrphanProjects");
		dataSet.Tables[0].PrimaryKey = new DataColumn[1] { dataSet.Tables[0].Columns["PROJ_UID"] };
		dataSet.Tables[0].TableName = "Project";
		return dataSet;
	}

	public UserPropertiesDataSet GetUserProperties(Guid resid, string propkey)
	{
		UserPropertiesDataSet userPropertiesDataSet = new UserPropertiesDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resid", resid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@propkey", propkey, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		userPropertiesDataSet.EnforceConstraints = false;
		FillTypedDataSet(userPropertiesDataSet, new string[1] { "UserProperties" }, "MSP_WEB_SP_QRY_GetUserProperties", sqlParameter, sqlParameter2);
		return userPropertiesDataSet;
	}

	public UserPropertiesDataSet GetUserProperty(Guid resid, string propname)
	{
		UserPropertiesDataSet userPropertiesDataSet = new UserPropertiesDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resid", resid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@propname", propname, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		userPropertiesDataSet.EnforceConstraints = false;
		FillTypedDataSet(userPropertiesDataSet, new string[1] { "UserProperties" }, "MSP_WEB_SP_QRY_GetUserProperty", sqlParameter, sqlParameter2);
		return userPropertiesDataSet;
	}

	public DataSet GetWSSInfoForProjUID(Guid projUid)
	{
		SqlInMemoryDataCache.SqlCacheKey cacheKey = _sqlDataCache.CreateCacheKeyForSqlStoredProcedure("MSP_WEB_SP_QRY_GetWSSInfoForProjUID", projUid);
		if (_sqlDataCache.TryGetCachedData(cacheKey, out var cachedData))
		{
			return cachedData;
		}
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@proj_uid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_GetWSSInfoForProjUID", sqlParameter);
		return _sqlDataCache.CacheData(cacheKey, dataSet);
	}

	public DataSet GetWSSInfoForProjUIDs(ISet<Guid> projUids)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@proj_uids", DAL.SubDal.IEnumerableToSqlDataRecords(projUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_GetWSSInfoForProjUIDs", sqlParameter);
		return dataSet;
	}

	public void PurgeAuditLog()
	{
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_PurgeAuditLog");
	}

	public TimesheetLineClassDataSet ReadLineClasses(int type, int state, int preload)
	{
		TimesheetLineClassDataSet timesheetLineClassDataSet = new TimesheetLineClassDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@type", type, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@state", state, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@preload", preload, SqlDbType.Int, ParameterDirection.Input);
		timesheetLineClassDataSet.EnforceConstraints = false;
		FillTypedDataSet(timesheetLineClassDataSet, new string[2] { "LineClasses", "Departments" }, "MSP_WEB_SP_QRY_ReadLineClasses", sqlParameter, sqlParameter2, sqlParameter3);
		return timesheetLineClassDataSet;
	}

	public BatchResultForQuery<TimesheetLineClassDataSet> ReadLineClasses(ISqlBatchRequest batch, int type, int state, int preload, Action<BatchResultForQuery<TimesheetLineClassDataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@type", type, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@state", state, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@preload", preload, SqlDbType.Int, ParameterDirection.Input);
		string[] tableNames = new string[2] { "LineClasses", "Departments" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_WEB_SP_QRY_ReadLineClasses", sqlParameter, sqlParameter2, sqlParameter3);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<TimesheetLineClassDataSet>, TimesheetLineClassDataSet>(command, tableNames, callback);
	}

	public TimePeriodDataSet ReadPeriods(int p0)
	{
		TimePeriodDataSet timePeriodDataSet = new TimePeriodDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@p0", p0, SqlDbType.Int, ParameterDirection.Input);
		timePeriodDataSet.EnforceConstraints = false;
		FillTypedDataSet(timePeriodDataSet, new string[1] { "TimePeriods" }, "MSP_WEB_SP_QRY_ReadPeriodsByState", sqlParameter);
		return timePeriodDataSet;
	}

	public UnsubmittedTimesheetDataSet ReadPeriodsWithUnsubmittedTimesheet(string periodList)
	{
		UnsubmittedTimesheetDataSet unsubmittedTimesheetDataSet = new UnsubmittedTimesheetDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@periodList", periodList, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		unsubmittedTimesheetDataSet.EnforceConstraints = false;
		FillTypedDataSet(unsubmittedTimesheetDataSet, new string[1] { "TimePeriods" }, "MSP_WEB_SP_QRY_ReadPeriodsWithUnsubmittedTimesheet", sqlParameter);
		return unsubmittedTimesheetDataSet;
	}

	public void RenameGroupScheme(Guid p0, string p1)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@p0", p0, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@p1", p1, SqlDbType.NVarChar, 50, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_RenameGroupScheme", sqlParameter, sqlParameter2);
	}

	public void RenameGanttScheme(Guid p0, string p1)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@p0", p0, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@p1", p1, SqlDbType.NVarChar, 50, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_RenameScheme", sqlParameter, sqlParameter2);
	}

	protected void SetUserProperties(Guid resid, IEnumerable<UserPropertiesUdtRecord> properties)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resid", resid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@properties", UserPropertiesUdtRecord.ToSqlDataRecords(properties), "UserProperties");
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_SetUserProperties", sqlParameter, sqlParameter2);
	}

	public void SetUserProperty(Guid resid, string propname, string propstring, byte[] propdata)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resid", resid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@propname", propname, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@propstring", propstring, SqlDbType.VarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@propdata", propdata, SqlDbType.VarBinary, -1, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_SetUserProperty", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
	}

	public void UpdateDBCreateDeleteSPWeb(Guid stsServerUid, string spwebName, Guid projUid, Guid wprojIssueListName, Guid wprojRiskListName, int wssPwaAdminRoleId, int wssPwaProjectManagerRoleId, int wssPwaTeamMemberRoleId, int wssPwaReaderRoleId, bool wssRemoved)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@sts_server_uid", stsServerUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@spweb_name", spwebName, SqlDbType.NVarChar, 260, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@proj_uid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@WPROJ_ISSUE_LIST_NAME", wprojIssueListName, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@WPROJ_RISK_LIST_NAME", wprojRiskListName, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@WSS_PWA_ADMIN_ROLE_ID", wssPwaAdminRoleId, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter7 = DAL.SubDal.CreateStoredProcedureParameter("@WSS_PWA_PROJECT_MANAGER_ROLE_ID", wssPwaProjectManagerRoleId, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter8 = DAL.SubDal.CreateStoredProcedureParameter("@WSS_PWA_TEAM_MEMBER_ROLE_ID", wssPwaTeamMemberRoleId, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter9 = DAL.SubDal.CreateStoredProcedureParameter("@WSS_PWA_READER_ROLE_ID", wssPwaReaderRoleId, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter10 = DAL.SubDal.CreateStoredProcedureParameter("@WSS_REMOVED", wssRemoved, SqlDbType.Bit, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_UpdateDBCreateDeleteSPWeb", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6, sqlParameter7, sqlParameter8, sqlParameter9, sqlParameter10);
	}

	public void UpdateProjectWssRoleIds(Guid projUid, int wssPwaAdminRoleId, int wssPwaProjectManagerRoleId, int wssPwaTeamMemberRoleId, int wssPwaReaderRoleId)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@proj_uid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@WSS_PWA_ADMIN_ROLE_ID", wssPwaAdminRoleId, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@WSS_PWA_PROJECT_MANAGER_ROLE_ID", wssPwaProjectManagerRoleId, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@WSS_PWA_TEAM_MEMBER_ROLE_ID", wssPwaTeamMemberRoleId, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@WSS_PWA_READER_ROLE_ID", wssPwaReaderRoleId, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_UpdateProjectWssRoleIds", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5);
	}
}
