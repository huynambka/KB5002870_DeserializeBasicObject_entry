using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.Serialization;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SqlServer.Server;

namespace Microsoft.Office.Project.Server.DataAccessLayer.Generated;

internal abstract class OptimizerDalBase : DAL.SubDal
{
	[Serializable]
	private class ReadAnalysisAndSolutionListAnalysisDataSet : AnalysisDataSet, ISerializable
	{
		public ReadAnalysisAndSolutionListAnalysisDataSet()
		{
			DataColumnCollection columns = base.Analysis.Columns;
			columns.Remove("FILTER_RESOURCES_BY_DEP");
			columns.Remove("FILTER_RESOURCES_BY_RBS");
			columns.Remove("FILTER_RESOURCES_RBS_VAL");
			columns.Remove("FILTER_RESOURCES_RBS_NAME");
			columns.Remove("USE_ALT_PROJ_DATES_FOR_RES_PLAN");
			columns.Remove("ALT_PROJ_START_DATE_CF_UID");
			columns.Remove("ALT_PROJ_END_DATE_CF_UID");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(AnalysisDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadEfficientFrontierOptimizerSolutionDataSet : OptimizerSolutionDataSet, ISerializable
	{
		public ReadEfficientFrontierOptimizerSolutionDataSet()
		{
			DataColumnCollection columns = base.Solution.Columns;
			columns.Remove("OPT_USE_DEPENDENCIES");
			columns.Remove("CREATED_DATE");
			columns.Remove("MOD_DATE");
			columns.Remove("LAST_UPDATED_BY_RES_UID");
			columns.Remove("LAST_UPDATED_BY_RES_NAME");
			columns.Remove("CREATED_BY_RES_UID");
			columns.Remove("CREATED_BY_RES_NAME");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(OptimizerSolutionDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadEngagementProjectsProjectDataSet : ProjectDataSet, ISerializable
	{
		public ReadEngagementProjectsProjectDataSet()
		{
			DataColumnCollection columns = base.Project.Columns;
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
			columns.Remove("PROJ_OPT_HONOR_CONSTRAINTS");
			columns.Remove("PROJ_OPT_MULT_CRITICAL_PATHS");
			columns.Remove("PROJ_INFO_SCHED_FROM");
			columns.Remove("PROJ_OPT_SPLIT_IN_PROGRESS");
			columns.Remove("PROJ_OPT_SPREAD_ACT_COSTS");
			columns.Remove("PROJ_OPT_SPREAD_PCT_COMP");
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
	private class ReadProjectsProjectDataSet : ProjectDataSet, ISerializable
	{
		public ReadProjectsProjectDataSet()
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
			columns.Remove("PROJ_OPT_HONOR_CONSTRAINTS");
			columns.Remove("PROJ_OPT_MULT_CRITICAL_PATHS");
			columns.Remove("PROJ_INFO_SCHED_FROM");
			columns.Remove("PROJ_OPT_SPLIT_IN_PROGRESS");
			columns.Remove("PROJ_OPT_SPREAD_ACT_COSTS");
			columns.Remove("PROJ_OPT_SPREAD_PCT_COMP");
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
			DataColumnCollection columns2 = base.ProjectCustomFields.Columns;
			columns2.Remove("FLAG_VALUE");
			columns2.Remove("TEXT_VALUE");
			columns2.Remove("CODE_VALUE");
			columns2.Remove("DUR_FMT");
			columns2.Remove("INDICATOR_VALUE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ProjectDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadSolutionListOptimizerSolutionDataSet : OptimizerSolutionDataSet, ISerializable
	{
		public ReadSolutionListOptimizerSolutionDataSet()
		{
			DataColumnCollection columns = base.Solution.Columns;
			columns.Remove("TOTAL_HARD_CONSTRAINT_VALUE");
			columns.Remove("TOTAL_PRIORITY_VALUE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(OptimizerSolutionDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadSolutionsOptimizerSolutionDataSet : OptimizerSolutionDataSet, ISerializable
	{
		public ReadSolutionsOptimizerSolutionDataSet()
		{
			DataColumnCollection columns = base.Solution.Columns;
			columns.Remove("TOTAL_HARD_CONSTRAINT_VALUE");
			columns.Remove("TOTAL_PRIORITY_VALUE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(OptimizerSolutionDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadPlannerResourcesResourceDataSet : ResourceDataSet, ISerializable
	{
		public ReadPlannerResourcesResourceDataSet()
		{
			DataColumnCollection columns = base.Resources.Columns;
			columns.Remove("RES_ID");
			columns.Remove("RES_HAS_NOTES");
			columns.Remove("RES_CAN_LEVEL");
			columns.Remove("RES_ACCRUE_AT");
			columns.Remove("RES_BOOKING_TYPE");
			columns.Remove("RES_NAME");
			columns.Remove("RES_INITIALS");
			columns.Remove("RES_PHONETICS");
			columns.Remove("RES_MATERIAL_LABEL");
			columns.Remove("RES_RTF_NOTES");
			columns.Remove("WRES_ACCOUNT");
			columns.Remove("RES_IS_WINDOWS_USER");
			columns.Remove("WRES_EMAIL");
			columns.Remove("WRES_EMAIL_LANGUAGE");
			columns.Remove("RES_CHECKOUTBY");
			columns.Remove("RES_CHECKOUTDATE");
			columns.Remove("RES_HYPERLINK_FRIENDLY_NAME");
			columns.Remove("RES_HYPERLINK_ADDRESS");
			columns.Remove("RES_HYPERLINK_SUB_ADDRESS");
			columns.Remove("RES_CODE");
			columns.Remove("RES_GROUP");
			columns.Remove("RES_EXTERNAL_ID");
			columns.Remove("RES_TIMESHEET_MGR_UID");
			columns.Remove("RES_DEF_ASSN_OWNER");
			columns.Remove("RES_HIRE_DATE");
			columns.Remove("RES_TERMINATION_DATE");
			columns.Remove("RES_IS_TEAM");
			columns.Remove("RES_EXCHANGE_SYNC");
			columns.Remove("RES_EXCHANGE_EWS_URL");
			columns.Remove("RES_CAL_OOF_EXCHANGE_SYNC");
			columns.Remove("RES_COST_CENTER");
			columns.Remove("RES_NOTES");
			columns.Remove("BaseCalendarUniqueId");
			columns.Remove("RES_REQUIRES_ENGAGEMENTS");
			columns.Remove("CREATED_DATE");
			columns.Remove("MOD_DATE");
			DataColumnCollection columns2 = base.ResourceCustomFields.Columns;
			columns2.Remove("MD_PROP_UID");
			columns2.Remove("FLAG_VALUE");
			columns2.Remove("MD_PROP_ID");
			columns2.Remove("MD_PROP_NAME");
			columns2.Remove("TEXT_VALUE");
			columns2.Remove("FIELD_TYPE_ENUM");
			columns2.Remove("DATE_VALUE");
			columns2.Remove("DUR_VALUE");
			columns2.Remove("NUM_VALUE");
			columns2.Remove("DUR_FMT");
			columns2.Remove("INDICATOR_VALUE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ResourceDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadPlannerSolutionPlannerSolutionDataSet : PlannerSolutionDataSet, ISerializable
	{
		public ReadPlannerSolutionPlannerSolutionDataSet()
		{
			DataColumnCollection columns = base.Solutions.Columns;
			columns.Remove("TOTAL_PRIORITY_VALUE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(PlannerSolutionDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadPlannerSolutionListPlannerSolutionDataSet : PlannerSolutionDataSet, ISerializable
	{
		public ReadPlannerSolutionListPlannerSolutionDataSet()
		{
			DataColumnCollection columns = base.Solutions.Columns;
			columns.Remove("TOTAL_PRIORITY_VALUE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(PlannerSolutionDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadPlannerSolutionsPlannerSolutionDataSet : PlannerSolutionDataSet, ISerializable
	{
		public ReadPlannerSolutionsPlannerSolutionDataSet()
		{
			DataColumnCollection columns = base.Solutions.Columns;
			columns.Remove("TOTAL_PRIORITY_VALUE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(PlannerSolutionDataSet));
			base.GetObjectData(info, context);
		}
	}

	internal OptimizerDalBase(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
	}

	public DataSet ExportAnalyses(Guid resUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resUid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_ExportUserAnalyses", sqlParameter);
		dataSet.Tables[0].TableName = "Analyses";
		dataSet.Tables[1].TableName = "ProjectData";
		dataSet.Tables[2].TableName = "CostConstraintProject";
		dataSet.Tables[3].TableName = "CostConstraintScenario";
		dataSet.Tables[4].TableName = "ResourceConstraintProject";
		dataSet.Tables[5].TableName = "ResourceConstraintScenario";
		return dataSet;
	}

	[DAL.BuildVersionClassReference(typeof(RemoveGlobalConstraintsFromTempTablesDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public ReportingResourceCapacityPlanningDataSet GetOptimizerWorkWithUtil_Obsolete(ISet<Guid> resUids, int timeUnit, DateTime startTime, DateTime endTime, bool includeProposedBookings, int firstDayOfWeek)
	{
		ReportingResourceCapacityPlanningDataSet reportingResourceCapacityPlanningDataSet = new ReportingResourceCapacityPlanningDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@resUids", DAL.SubDal.IEnumerableToSqlDataRecords(resUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@timeUnit", timeUnit, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@startTime", startTime, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@endTime", endTime, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@includeProposedBookings", includeProposedBookings, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@firstDayOfWeek", firstDayOfWeek, SqlDbType.Int, ParameterDirection.Input);
		reportingResourceCapacityPlanningDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingResourceCapacityPlanningDataSet, new string[1] { "ResourceAssignmentData" }, "MSP_GetOptimizerWorkWithUtil", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6);
		return reportingResourceCapacityPlanningDataSet;
	}

	public ReportingResourceCapacityPlanningDataSet GetOptimizerWorkWithUtil2(ISet<Guid> resUids, int timeUnit, DateTime startTime, DateTime endTime, bool includeProposedBookings, int firstDayOfWeek)
	{
		ReportingResourceCapacityPlanningDataSet reportingResourceCapacityPlanningDataSet = new ReportingResourceCapacityPlanningDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@resUids", DAL.SubDal.IEnumerableToSqlDataRecords(resUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@timeUnit", timeUnit, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@startTime", startTime, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@endTime", endTime, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@includeProposedBookings", includeProposedBookings, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@firstDayOfWeek", firstDayOfWeek, SqlDbType.Int, ParameterDirection.Input);
		reportingResourceCapacityPlanningDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingResourceCapacityPlanningDataSet, new string[1] { "ResourceAssignmentData" }, "MSP_GetOptimizerWorkWithUtil2", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6);
		return reportingResourceCapacityPlanningDataSet;
	}

	public void OptimizerCommitSolution(Guid solutionUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@solutionUid", solutionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_OPTIMIZER_CommitSolution", sqlParameter);
	}

	public void DeleteAnalysis(string analysesList)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ANALYSES_LIST", analysesList, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_OPTIMIZER_DeleteAnalyses", sqlParameter);
	}

	public void DeleteDependencies(string dependenciesList)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@DEPENDENCIES_LIST", dependenciesList, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_OPTIMIZER_DeleteDependencies", sqlParameter);
	}

	public void DeleteOptimizerAnalysisMetrics(Guid analysisUid, string metricUidsList, int metricType, int metricUsage)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ANALYSIS_UID", analysisUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@METRIC_UIDS_LIST", metricUidsList, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@METRIC_TYPE", metricType, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@METRIC_USAGE", metricUsage, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_OPTIMIZER_DeleteOptimizerAnalysisMetrics", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
	}

	public void DeleteSolution(Guid solutionUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@SOLUTION_UID", solutionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_OPTIMIZER_DeleteSolution", sqlParameter);
	}

	public void DeleteTemporarySolutions(Guid analysisUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@analysis_uid", analysisUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_OPTIMIZER_DeleteTemporarySolutions", sqlParameter);
	}

	public AnalysisDataSet ReadAnalysis(Guid analysisUid)
	{
		AnalysisDataSet analysisDataSet = new AnalysisDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@analysisUID", analysisUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		analysisDataSet.EnforceConstraints = false;
		FillTypedDataSet(analysisDataSet, new string[9] { "Analysis", "AnalysisProjects", "AnalysisPriorityData", "AnalysisProjectImpact", "AnalysisOptimizerSolutions", "AnalysisPlannerSolutions", "AnalysisRoleRates", "AnalysisProjectRequirementsByRole", "AnalysisRemainingCapacityByRole" }, "MSP_OPTIMIZER_ReadAnalysis", sqlParameter);
		return analysisDataSet;
	}

	public AnalysisDataSet ReadAnalysisAndSolutionList()
	{
		AnalysisDataSet analysisDataSet = new ReadAnalysisAndSolutionListAnalysisDataSet();
		analysisDataSet.EnforceConstraints = false;
		FillTypedDataSet(analysisDataSet, new string[3] { "Analysis", "AnalysisOptimizerSolutions", "AnalysisPlannerSolutions" }, "MSP_OPTIMIZER_ReadAnalysisAndSolutionList");
		return analysisDataSet;
	}

	public OptimizerDependencyDataSet ReadDependenciesList()
	{
		OptimizerDependencyDataSet optimizerDependencyDataSet = new OptimizerDependencyDataSet();
		optimizerDependencyDataSet.EnforceConstraints = false;
		FillTypedDataSet(optimizerDependencyDataSet, new string[2] { "OptimizerDependencies", "OptimizerDependencyDetails" }, "MSP_OPTIMIZER_ReadDependenciesList");
		return optimizerDependencyDataSet;
	}

	public OptimizerDependencyDataSet ReadDependency(Guid dependencyUid)
	{
		OptimizerDependencyDataSet optimizerDependencyDataSet = new OptimizerDependencyDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@DEPENDENCY_UID", dependencyUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		optimizerDependencyDataSet.EnforceConstraints = false;
		FillTypedDataSet(optimizerDependencyDataSet, new string[2] { "OptimizerDependencies", "OptimizerDependencyDetails" }, "MSP_OPTIMIZER_ReadDependency", sqlParameter);
		return optimizerDependencyDataSet;
	}

	public OptimizerSolutionDataSet ReadEfficientFrontier(Guid analysisUid, Guid selectedSolutionUid)
	{
		OptimizerSolutionDataSet optimizerSolutionDataSet = new ReadEfficientFrontierOptimizerSolutionDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@analysisUid", analysisUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@selectedSolutionUid", selectedSolutionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		optimizerSolutionDataSet.EnforceConstraints = false;
		FillTypedDataSet(optimizerSolutionDataSet, new string[2] { "Solution", "SolutionEfficientFrontier" }, "MSP_OPTIMIZER_ReadEfficientFrontier", sqlParameter, sqlParameter2);
		return optimizerSolutionDataSet;
	}

	public ProjectDataSet ReadEngagementProjects(ISet<Guid> projUids, bool includeProposedBookings)
	{
		ProjectDataSet projectDataSet = new ReadEngagementProjectsProjectDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@projUids", DAL.SubDal.IEnumerableToSqlDataRecords(projUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@includeProposedBookings", includeProposedBookings, SqlDbType.Bit, ParameterDirection.Input);
		projectDataSet.EnforceConstraints = false;
		FillTypedDataSet(projectDataSet, new string[1] { "Project" }, "MSP_OPTIMIZER_ReadEngagementProjects", sqlParameter, sqlParameter2);
		return projectDataSet;
	}

	public ProjectDataSet ReadProjects(string projectUids, string cfUids, int lcid)
	{
		ProjectDataSet projectDataSet = new ReadProjectsProjectDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projectUIDs", projectUids, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@cfUIDs", cfUids, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@LCID", lcid, SqlDbType.Int, ParameterDirection.Input);
		projectDataSet.EnforceConstraints = false;
		FillTypedDataSet(projectDataSet, new string[2] { "Project", "ProjectCustomFields" }, "MSP_OPTIMIZER_ReadProjects", sqlParameter, sqlParameter2, sqlParameter3);
		return projectDataSet;
	}

	public OptimizerSolutionDataSet ReadSolutionList(Guid analysisUid)
	{
		OptimizerSolutionDataSet optimizerSolutionDataSet = new ReadSolutionListOptimizerSolutionDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@analysisUid", analysisUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		optimizerSolutionDataSet.EnforceConstraints = false;
		FillTypedDataSet(optimizerSolutionDataSet, new string[1] { "Solution" }, "MSP_OPTIMIZER_ReadSolutionList", sqlParameter);
		return optimizerSolutionDataSet;
	}

	public OptimizerSolutionDataSet ReadSolutions(Guid analysisUid, string solutionUids, bool withTemp, int lcid)
	{
		OptimizerSolutionDataSet optimizerSolutionDataSet = new ReadSolutionsOptimizerSolutionDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@analysisUid", analysisUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@solutionUids", solutionUids, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@withTemp", withTemp, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@LCID", lcid, SqlDbType.Int, ParameterDirection.Input);
		optimizerSolutionDataSet.EnforceConstraints = false;
		FillTypedDataSet(optimizerSolutionDataSet, new string[6] { "Solution", "SolutionConstraints", "SolutionConstraintValues", "SolutionProjects", "SolutionStrategicAlignment", "SolutionEfficientFrontier" }, "MSP_OPTIMIZER_ReadSolutions", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
		return optimizerSolutionDataSet;
	}

	public void UpdateOptimizerAnalysisMetrics(Guid analysisUid, string metricUidsList, int metricType, int metricUsage)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ANALYSIS_UID", analysisUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@METRIC_UIDS_LIST", metricUidsList, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@METRIC_TYPE", metricType, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@METRIC_USAGE", metricUsage, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_OPTIMIZER_UpdateAnalysisMetrics", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
	}

	public void UpdateOptimizerSolutionProperties(Guid solutionUid, string solutionName, bool isTemporary)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@SOLUTION_UID", solutionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@SOLUTION_NAME", solutionName, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@IS_TEMPORARY", isTemporary, SqlDbType.Bit, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_OPTIMIZER_UpdateOptimizerSolutionProperties", sqlParameter, sqlParameter2, sqlParameter3);
	}

	public void PlannerCommitSolution(Guid solutionUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@solutionUid", solutionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PLANNER_CommitSolution", sqlParameter);
	}

	public void DeletePlannerSolution(Guid solutionUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@SOLUTION_UID", solutionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PLANNER_DeleteSolution", sqlParameter);
	}

	public ResourceDataSet ReadPlannerResources(Guid roleUid, string projUids, Guid depVal, Guid rbsVal)
	{
		ResourceDataSet resourceDataSet = new ReadPlannerResourcesResourceDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@roleUid", roleUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@projUIDs", projUids, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@depVal", depVal, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@rbsVal", rbsVal, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		resourceDataSet.EnforceConstraints = false;
		FillTypedDataSet(resourceDataSet, new string[2] { "Resources", "ResourceCustomFields" }, "MSP_PLANNER_ReadPlannerResources", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
		return resourceDataSet;
	}

	public DataSet ReadResourceAvailAndReq(Guid analysisUid, Guid solutionUid, string projectUids, string roleUids, DateTime fromDate, DateTime toDate, int lcid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@analysisUid", analysisUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@solutionUid", solutionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@projectUids", projectUids, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@roleUids", roleUids, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@fromDate", fromDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@toDate", toDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter7 = DAL.SubDal.CreateStoredProcedureParameter("@lcid", lcid, SqlDbType.Int, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_PLANNER_ReadResourceAvailAndReq", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6, sqlParameter7);
		return dataSet;
	}

	public DataSet ReadResourceHired(Guid analysisUid, Guid solutionUid, string projectUids, string roleUids, DateTime fromDate, DateTime toDate, int lcid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@analysisUid", analysisUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@solutionUid", solutionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@projectUids", projectUids, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@roleUids", roleUids, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@fromDate", fromDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@toDate", toDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter7 = DAL.SubDal.CreateStoredProcedureParameter("@lcid", lcid, SqlDbType.Int, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_PLANNER_ReadResourceHired", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6, sqlParameter7);
		return dataSet;
	}

	public ResourcePlanDataSet ReadResourcePlans(string projectUids)
	{
		ResourcePlanDataSet resourcePlanDataSet = new ResourcePlanDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projectUids", projectUids, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		resourcePlanDataSet.EnforceConstraints = false;
		FillTypedDataSet(resourcePlanDataSet, new string[1] { "Utilization" }, "MSP_PLANNER_ReadResourcePlans", sqlParameter);
		return resourcePlanDataSet;
	}

	public DataSet ReadResourceSurplusAndDeficit(Guid analysisUid, Guid solutionUid, string projectUids, string roleUids, DateTime fromDate, DateTime toDate, int lcid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@analysisUid", analysisUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@solutionUid", solutionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@projectUids", projectUids, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@roleUids", roleUids, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@fromDate", fromDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@toDate", toDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter7 = DAL.SubDal.CreateStoredProcedureParameter("@lcid", lcid, SqlDbType.Int, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_PLANNER_ReadResourceSurplusAndDeficit", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6, sqlParameter7);
		return dataSet;
	}

	public PlannerSolutionDataSet ReadPlannerSolution(Guid solutionUid, int lcid)
	{
		PlannerSolutionDataSet plannerSolutionDataSet = new ReadPlannerSolutionPlannerSolutionDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@solutionUid", solutionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lcid", lcid, SqlDbType.Int, ParameterDirection.Input);
		plannerSolutionDataSet.EnforceConstraints = false;
		FillTypedDataSet(plannerSolutionDataSet, new string[5] { "Solutions", "SolutionProjects", "SolutionResHired", "SolutionProjectRequirementsByRole", "SolutionEfficientFrontier" }, "MSP_PLANNER_ReadSolution", sqlParameter, sqlParameter2);
		return plannerSolutionDataSet;
	}

	public PlannerSolutionDataSet ReadPlannerSolutionList(Guid optimizerSolutionUid)
	{
		PlannerSolutionDataSet plannerSolutionDataSet = new ReadPlannerSolutionListPlannerSolutionDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@optimizerSolutionUid", optimizerSolutionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		plannerSolutionDataSet.EnforceConstraints = false;
		FillTypedDataSet(plannerSolutionDataSet, new string[1] { "Solutions" }, "MSP_PLANNER_ReadSolutionList", sqlParameter);
		return plannerSolutionDataSet;
	}

	public PlannerSolutionDataSet ReadPlannerSolutions(Guid optimizerSolutionUid, string solutionUids, bool withTemp, int lcid)
	{
		PlannerSolutionDataSet plannerSolutionDataSet = new ReadPlannerSolutionsPlannerSolutionDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@optimizerSolutionUid", optimizerSolutionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@solutionUids", solutionUids, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@withTemp", withTemp, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@lcid", lcid, SqlDbType.Int, ParameterDirection.Input);
		plannerSolutionDataSet.EnforceConstraints = false;
		FillTypedDataSet(plannerSolutionDataSet, new string[5] { "Solutions", "SolutionProjects", "SolutionResHired", "SolutionProjectRequirementsByRole", "SolutionEfficientFrontier" }, "MSP_PLANNER_ReadSolutions", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
		return plannerSolutionDataSet;
	}

	public int UpdatePlannerSolutionProperties(Guid solutionUid, string solutionName, bool isTemporary)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@solutionUid", solutionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@solutionName", solutionName, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@isTemporary", isTemporary, SqlDbType.Bit, ParameterDirection.Input);
		return ExecuteStoredProcedureNoResult("MSP_PLANNER_UpdateSolutionProperties", sqlParameter, sqlParameter2, sqlParameter3);
	}
}
