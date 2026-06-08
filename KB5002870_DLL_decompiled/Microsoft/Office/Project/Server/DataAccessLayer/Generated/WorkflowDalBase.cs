using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.Serialization;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SqlServer.Server;

namespace Microsoft.Office.Project.Server.DataAccessLayer.Generated;

internal abstract class WorkflowDalBase : DAL.SubDal
{
	public class PdpInfoUdtRecord
	{
		internal Guid PdpUid;

		internal string PdpUrl;

		internal string PdpDisplayName;

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<PdpInfoUdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("PdpUid", SqlDbType.UniqueIdentifier), new SqlMetaData("PdpUrl", SqlDbType.NVarChar, -1L), new SqlMetaData("PdpDisplayName", SqlDbType.NVarChar, -1L));
			foreach (PdpInfoUdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.PdpUid, udtRecord.PdpUrl, udtRecord.PdpDisplayName);
				yield return sqlRecord;
			}
		}
	}

	[Serializable]
	private class ReadActiveWorkflowInstancesWorkflowDataSet : WorkflowDataSet, ISerializable
	{
		public ReadActiveWorkflowInstancesWorkflowDataSet()
		{
			DataColumnCollection columns = base.WorkflowInstance.Columns;
			columns.Remove("WORKFLOW_OWNER");
			columns.Remove("WORKFLOW_ERROR");
			columns.Remove("WORKFLOW_ERROR_RESPONSE_CODE");
			columns.Remove("WORKFLOW_CREATED_DATE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(WorkflowDataSet));
			base.GetObjectData(info, context);
		}
	}

	public sealed class ReadCurrentWorkflowStageForProject_BatchResult : BatchResultForQuery<DataSet>
	{
		public Guid CurrentStageUid => GetOutParameterValue<Guid>("@currentStageUid");

		public string CurrentStageName => GetOutParameterValue<string>("@currentStageName");

		public Guid CurrentStatusPdp => GetOutParameterValue<Guid>("@currentStatusPdp");
	}

	[Serializable]
	private class ReadProjectListByEnterpriseProjectTypeProjectDataSet : ProjectDataSet, ISerializable
	{
		public ReadProjectListByEnterpriseProjectTypeProjectDataSet()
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
			columns.Remove("STAGE_UID");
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
	private class ReadWorkflowInstanceWorkflowDataSet : WorkflowDataSet, ISerializable
	{
		public ReadWorkflowInstanceWorkflowDataSet()
		{
			DataColumnCollection columns = base.WorkflowInstance.Columns;
			columns.Remove("WORKFLOW_OWNER");
			columns.Remove("WORKFLOW_ERROR");
			columns.Remove("WORKFLOW_ERROR_RESPONSE_CODE");
			columns.Remove("WORKFLOW_CREATED_DATE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(WorkflowDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadWorkflowInstanceForProject_ObsoleteWorkflowDataSet : WorkflowDataSet, ISerializable
	{
		public ReadWorkflowInstanceForProject_ObsoleteWorkflowDataSet()
		{
			DataColumnCollection columns = base.WorkflowInstance.Columns;
			columns.Remove("WORKFLOW_OWNER");
			columns.Remove("WORKFLOW_ERROR");
			columns.Remove("WORKFLOW_ERROR_RESPONSE_CODE");
			columns.Remove("WORKFLOW_CREATED_DATE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(WorkflowDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadWorkflowInstancesForProjectsWorkflowDataSet : WorkflowDataSet, ISerializable
	{
		public ReadWorkflowInstancesForProjectsWorkflowDataSet()
		{
			DataColumnCollection columns = base.WorkflowStatus.Columns;
			columns.Remove("STAGE_NAME");
			columns.Remove("PHASE_UID");
			columns.Remove("PHASE_NAME");
			columns.Remove("STAGE_INFO");
			columns.Remove("STAGE_ORDER");
			columns.Remove("CREATED_DATE");
			columns.Remove("MOD_DATE");
			columns.Remove("STAGE_ENTRY_DATE");
			columns.Remove("STAGE_COMPLETION_DATE");
			columns.Remove("WORKFLOW_MOD_DATE");
			columns.Remove("NEXT_STAGE1");
			columns.Remove("NEXT_STAGE2");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(WorkflowDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadWorkflowProxyUserResourceDataSet : ResourceDataSet, ISerializable
	{
		public ReadWorkflowProxyUserResourceDataSet()
		{
			DataColumnCollection columns = base.Resources.Columns;
			columns.Remove("RES_ID");
			columns.Remove("RES_HAS_NOTES");
			columns.Remove("RES_CAN_LEVEL");
			columns.Remove("RES_ACCRUE_AT");
			columns.Remove("RES_BOOKING_TYPE");
			columns.Remove("RES_INITIALS");
			columns.Remove("RES_PHONETICS");
			columns.Remove("RES_MATERIAL_LABEL");
			columns.Remove("RES_RTF_NOTES");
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
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ResourceDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadWorkflowStatus_ObsoleteWorkflowDataSet : WorkflowDataSet, ISerializable
	{
		public ReadWorkflowStatus_ObsoleteWorkflowDataSet()
		{
			DataColumnCollection columns = base.WorkflowInstance.Columns;
			columns.Remove("WORKFLOW_OWNER");
			columns.Remove("WORKFLOW_ERROR");
			columns.Remove("WORKFLOW_ERROR_RESPONSE_CODE");
			columns.Remove("WORKFLOW_CREATED_DATE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(WorkflowDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadWorkflowStatusPhasesAndStagesWorkflowDataSet : WorkflowDataSet, ISerializable
	{
		public ReadWorkflowStatusPhasesAndStagesWorkflowDataSet()
		{
			DataColumnCollection columns = base.WorkflowInstance.Columns;
			columns.Remove("WORKFLOW_OWNER");
			columns.Remove("WORKFLOW_ERROR");
			columns.Remove("WORKFLOW_ERROR_RESPONSE_CODE");
			columns.Remove("WORKFLOW_CREATED_DATE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(WorkflowDataSet));
			base.GetObjectData(info, context);
		}
	}

	internal WorkflowDalBase(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
	}

	public DataSet ExportWorkflowData(Guid resourceUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ResourceUID", resourceUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_ExportWorkflowData", sqlParameter);
		dataSet.Tables[0].PrimaryKey = new DataColumn[1] { dataSet.Tables[0].Columns["WorkflowInstanceUID"] };
		dataSet.Tables[0].TableName = "WorkflowInstances";
		dataSet.Tables[1].TableName = "WorkflowStatus";
		return dataSet;
	}

	[DAL.BuildVersionClassReference(typeof(ProjectResPubIndexAddDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public ProjectRoutingDataSet GetProjectRoutingInfo_Obsolete(Guid resUid, ISet<Guid> projUids)
	{
		ProjectRoutingDataSet projectRoutingDataSet = new ProjectRoutingDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resUid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@projUids", DAL.SubDal.IEnumerableToSqlDataRecords(projUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		projectRoutingDataSet.EnforceConstraints = false;
		FillTypedDataSet(projectRoutingDataSet, new string[4] { "ProjectInfo", "WorkflowInfo", "ProjPDPInfo", "PDPCachedUrls" }, "MSP_GET_PROJECT_ROUTING_INFO", sqlParameter, sqlParameter2);
		return projectRoutingDataSet;
	}

	[DAL.BuildVersionClassReference(typeof(ProjectResPubIndexAddDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public BatchResultForQuery<ProjectRoutingDataSet> GetProjectRoutingInfo_Obsolete(ISqlBatchRequest batch, Guid resUid, ISet<Guid> projUids, Action<BatchResultForQuery<ProjectRoutingDataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resUid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@projUids", DAL.SubDal.IEnumerableToSqlDataRecords(projUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		string[] tableNames = new string[4] { "ProjectInfo", "WorkflowInfo", "ProjPDPInfo", "PDPCachedUrls" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_GET_PROJECT_ROUTING_INFO", sqlParameter, sqlParameter2);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<ProjectRoutingDataSet>, ProjectRoutingDataSet>(command, tableNames, callback);
	}

	public ProjectRoutingDataSet GetProjectRoutingInfo2(Guid resUid, ISet<Guid> projUids)
	{
		ProjectRoutingDataSet projectRoutingDataSet = new ProjectRoutingDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resUid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@projUids", DAL.SubDal.IEnumerableToSqlDataRecords(projUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		projectRoutingDataSet.EnforceConstraints = false;
		FillTypedDataSet(projectRoutingDataSet, new string[4] { "ProjectInfo", "WorkflowInfo", "ProjPDPInfo", "PDPCachedUrls" }, "MSP_GET_PROJECT_ROUTING_INFO2", sqlParameter, sqlParameter2);
		return projectRoutingDataSet;
	}

	public BatchResultForQuery<ProjectRoutingDataSet> GetProjectRoutingInfo2(ISqlBatchRequest batch, Guid resUid, ISet<Guid> projUids, Action<BatchResultForQuery<ProjectRoutingDataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resUid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@projUids", DAL.SubDal.IEnumerableToSqlDataRecords(projUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		string[] tableNames = new string[4] { "ProjectInfo", "WorkflowInfo", "ProjPDPInfo", "PDPCachedUrls" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_GET_PROJECT_ROUTING_INFO2", sqlParameter, sqlParameter2);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<ProjectRoutingDataSet>, ProjectRoutingDataSet>(command, tableNames, callback);
	}

	public void UpdatePDPInfos(IEnumerable<PdpInfoUdtRecord> pdpInfo)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@pdpInfo", PdpInfoUdtRecord.ToSqlDataRecords(pdpInfo), "PdpInfo");
		ExecuteStoredProcedureNoResult("MSP_UPDATE_PDP_INFO2", sqlParameter);
	}

	public AllProjectDetailPageLinksDataSet AllProjectDetailPageLinks()
	{
		AllProjectDetailPageLinksDataSet allProjectDetailPageLinksDataSet = new AllProjectDetailPageLinksDataSet();
		allProjectDetailPageLinksDataSet.EnforceConstraints = false;
		FillTypedDataSet(allProjectDetailPageLinksDataSet, new string[2] { "UniquePages", "PageLinks" }, "MSP_WORKFLOW_AllProjectDetailPageLinks");
		return allProjectDetailPageLinksDataSet;
	}

	public void CleanupCustomFieldStages(string mdPropList)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@MD_PROP_LIST", mdPropList, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WORKFLOW_CleanupCustomFieldStages", sqlParameter);
	}

	public void CleanupWorkflowInstanceForProject(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WORKFLOW_CleanupWorkflowInstanceForProject", sqlParameter);
	}

	public DataSet DefaultEPTCount()
	{
		DataSet dataSet = new DataSet();
		FillTypedDataSet(dataSet, new string[0], "MSP_WORKFLOW_DefaultEPTCount");
		return dataSet;
	}

	public void DeleteWorkflowPhases(string phasesList)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PHASES_LIST", phasesList, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WORKFLOW_DeleteWorkflowPhases", sqlParameter);
	}

	public void DeleteWorkflowStages(string stagesList)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@STAGES_LIST", stagesList, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WORKFLOW_DeleteWorkflowStages", sqlParameter);
	}

	public byte GetDefaultEPTAutoCreateField()
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@autocreate", SqlDbType.TinyInt, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_WORKFLOW_GETDEFAULTEPTAUTOCREATE", sqlParameter);
		return (byte)sqlParameter.Value;
	}

	public DataSet GetProjectSiteSettings(Guid eptUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@eptUid", eptUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WORKFLOW_GETPROJECTSITESETTINGS", sqlParameter);
		return dataSet;
	}

	public WorkflowDataSet ReadActiveWorkflowInstances()
	{
		WorkflowDataSet workflowDataSet = new ReadActiveWorkflowInstancesWorkflowDataSet();
		workflowDataSet.EnforceConstraints = false;
		FillTypedDataSet(workflowDataSet, new string[1] { "WorkflowInstance" }, "MSP_WORKFLOW_ReadActiveWorkflowInstances");
		return workflowDataSet;
	}

	public DataSet ReadCurrentWorkflowStageForProject(Guid projUid, out Guid currentStageUid, out string currentStageName, out Guid currentStatusPdp)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@currentStageUid", SqlDbType.UniqueIdentifier, ParameterDirection.Output);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@currentStageName", SqlDbType.NVarChar, 255, ParameterDirection.Output);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@currentStatusPdp", SqlDbType.UniqueIdentifier, ParameterDirection.Output);
		FillTypedDataSet(dataSet, new string[0], "MSP_WORKFLOW_ReadCurrentWorkflowStageForProject", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
		currentStageUid = (Guid)sqlParameter2.Value;
		currentStageName = (string)sqlParameter3.Value;
		currentStatusPdp = (Guid)sqlParameter4.Value;
		return dataSet;
	}

	public ReadCurrentWorkflowStageForProject_BatchResult ReadCurrentWorkflowStageForProject(ISqlBatchRequest batch, Guid projUid, Action<ReadCurrentWorkflowStageForProject_BatchResult> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@currentStageUid", SqlDbType.UniqueIdentifier, ParameterDirection.Output);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@currentStageName", SqlDbType.NVarChar, 255, ParameterDirection.Output);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@currentStatusPdp", SqlDbType.UniqueIdentifier, ParameterDirection.Output);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_WORKFLOW_ReadCurrentWorkflowStageForProject", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
		return batch.RequestExecuteDataSet(command, null, null, callback);
	}

	public WorkflowDataSet ReadWorkflowEnterpriseProjectType(Guid typeUid, string layoutsFolder)
	{
		SqlInMemoryDataCache.SqlCacheKey cacheKey = _sqlDataCache.CreateCacheKeyForSqlStoredProcedure("MSP_WORKFLOW_ReadEnterpriseProjectType", typeUid, layoutsFolder);
		if (_sqlDataCache.TryGetCachedData(cacheKey, out var cachedData))
		{
			return (WorkflowDataSet)cachedData;
		}
		WorkflowDataSet workflowDataSet = new WorkflowDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@typeUid", typeUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@layoutsFolder", layoutsFolder, SqlDbType.NVarChar, 15, ParameterDirection.Input);
		workflowDataSet.EnforceConstraints = false;
		FillTypedDataSet(workflowDataSet, new string[3] { "EnterpriseProjectType", "EnterpriseProjectTypeDepartments", "EnterpriseProjectTypePDPs" }, "MSP_WORKFLOW_ReadEnterpriseProjectType", sqlParameter, sqlParameter2);
		return (WorkflowDataSet)_sqlDataCache.CacheData(cacheKey, workflowDataSet);
	}

	public WorkflowDataSet ReadWorkflowEnterpriseProjectTypes(string layoutsFolder)
	{
		WorkflowDataSet workflowDataSet = new WorkflowDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@layoutsFolder", layoutsFolder, SqlDbType.NVarChar, 15, ParameterDirection.Input);
		workflowDataSet.EnforceConstraints = false;
		FillTypedDataSet(workflowDataSet, new string[3] { "EnterpriseProjectType", "EnterpriseProjectTypeDepartments", "EnterpriseProjectTypePDPs" }, "MSP_WORKFLOW_ReadEnterpriseProjectTypes", sqlParameter);
		return workflowDataSet;
	}

	public BatchResultForQuery<WorkflowDataSet> ReadWorkflowEnterpriseProjectTypes(ISqlBatchRequest batch, string layoutsFolder, Action<BatchResultForQuery<WorkflowDataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@layoutsFolder", layoutsFolder, SqlDbType.NVarChar, 15, ParameterDirection.Input);
		string[] tableNames = new string[3] { "EnterpriseProjectType", "EnterpriseProjectTypeDepartments", "EnterpriseProjectTypePDPs" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_WORKFLOW_ReadEnterpriseProjectTypes", sqlParameter);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<WorkflowDataSet>, WorkflowDataSet>(command, tableNames, callback);
	}

	public WorkflowDataSet ReadWorkflowEnterpriseProjectTypesByProjectUIDList(ISet<Guid> projUids, string layoutsFolder)
	{
		WorkflowDataSet workflowDataSet = new WorkflowDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@proj_uids", DAL.SubDal.IEnumerableToSqlDataRecords(projUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@layoutsFolder", layoutsFolder, SqlDbType.NVarChar, 15, ParameterDirection.Input);
		workflowDataSet.EnforceConstraints = false;
		FillTypedDataSet(workflowDataSet, new string[3] { "EnterpriseProjectType", "EnterpriseProjectTypeDepartments", "EnterpriseProjectTypePDPs" }, "MSP_WORKFLOW_ReadEnterpriseProjectTypes_ByProjectUIDList", sqlParameter, sqlParameter2);
		return workflowDataSet;
	}

	public BatchResultForQuery<WorkflowDataSet> ReadWorkflowEnterpriseProjectTypesByProjectUIDList(ISqlBatchRequest batch, ISet<Guid> projUids, string layoutsFolder, Action<BatchResultForQuery<WorkflowDataSet>> callback = null)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@proj_uids", DAL.SubDal.IEnumerableToSqlDataRecords(projUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@layoutsFolder", layoutsFolder, SqlDbType.NVarChar, 15, ParameterDirection.Input);
		string[] tableNames = new string[3] { "EnterpriseProjectType", "EnterpriseProjectTypeDepartments", "EnterpriseProjectTypePDPs" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_WORKFLOW_ReadEnterpriseProjectTypes_ByProjectUIDList", sqlParameter, sqlParameter2);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<WorkflowDataSet>, WorkflowDataSet>(command, tableNames, callback);
	}

	public WorkflowDataSet ReadWorkflowEnterpriseProjectTypesByDepartment(Guid? departmentUid, string layoutsFolder)
	{
		WorkflowDataSet workflowDataSet = new WorkflowDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@departmentUid", departmentUid.HasValue ? ((object)departmentUid.Value) : DBNull.Value, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@layoutsFolder", layoutsFolder, SqlDbType.NVarChar, 15, ParameterDirection.Input);
		workflowDataSet.EnforceConstraints = false;
		FillTypedDataSet(workflowDataSet, new string[1] { "EnterpriseProjectType" }, "MSP_WORKFLOW_ReadEnterpriseProjectTypesByDepartment", sqlParameter, sqlParameter2);
		return workflowDataSet;
	}

	public ProjectDataSet ReadProjectListByEnterpriseProjectType(Guid enterpriseProjectTypeUid)
	{
		ProjectDataSet projectDataSet = new ReadProjectListByEnterpriseProjectTypeProjectDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@enterpriseProjectTypeUid", enterpriseProjectTypeUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		projectDataSet.EnforceConstraints = false;
		FillTypedDataSet(projectDataSet, new string[1] { "Project" }, "MSP_WORKFLOW_ReadProjectListByEnterpriseProjectType", sqlParameter);
		return projectDataSet;
	}

	public WorkflowDataSet ReadWorkflowInstance(Guid workflowInstanceUid)
	{
		WorkflowDataSet workflowDataSet = new ReadWorkflowInstanceWorkflowDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@workflowInstance_uid", workflowInstanceUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		workflowDataSet.EnforceConstraints = false;
		FillTypedDataSet(workflowDataSet, new string[1] { "WorkflowInstance" }, "MSP_WORKFLOW_ReadWorkflowInstance", sqlParameter);
		return workflowDataSet;
	}

	[DAL.BuildVersionClassReference(typeof(AddAdditionalWorkflowFieldsDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public WorkflowDataSet ReadWorkflowInstanceForProject_Obsolete(Guid projUid)
	{
		WorkflowDataSet workflowDataSet = new ReadWorkflowInstanceForProject_ObsoleteWorkflowDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@proj_uid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		workflowDataSet.EnforceConstraints = false;
		FillTypedDataSet(workflowDataSet, new string[1] { "WorkflowInstance" }, "MSP_WORKFLOW_ReadWorkflowInstanceForProject", sqlParameter);
		return workflowDataSet;
	}

	public WorkflowDataSet ReadWorkflowInstanceForProject(Guid projUid)
	{
		WorkflowDataSet workflowDataSet = new WorkflowDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@proj_uid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		workflowDataSet.EnforceConstraints = false;
		FillTypedDataSet(workflowDataSet, new string[1] { "WorkflowInstance" }, "MSP_WORKFLOW_ReadWorkflowInstanceForProject2", sqlParameter);
		return workflowDataSet;
	}

	public WorkflowDataSet ReadWorkflowInstancesForProjects(ISet<Guid> projUids)
	{
		WorkflowDataSet workflowDataSet = new ReadWorkflowInstancesForProjectsWorkflowDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@proj_uids", DAL.SubDal.IEnumerableToSqlDataRecords(projUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		workflowDataSet.EnforceConstraints = false;
		FillTypedDataSet(workflowDataSet, new string[2] { "WorkflowInstance", "WorkflowStatus" }, "MSP_WORKFLOW_ReadWorkflowInstancesForProjects", sqlParameter);
		return workflowDataSet;
	}

	public WorkflowDataSet ReadWorkflowPhase(Guid phaseUid)
	{
		WorkflowDataSet workflowDataSet = new WorkflowDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@phaseUid", phaseUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		workflowDataSet.EnforceConstraints = false;
		FillTypedDataSet(workflowDataSet, new string[1] { "WorkflowPhase" }, "MSP_WORKFLOW_ReadWorkflowPhase", sqlParameter);
		return workflowDataSet;
	}

	public WorkflowDataSet ReadWorkflowPhases()
	{
		WorkflowDataSet workflowDataSet = new WorkflowDataSet();
		workflowDataSet.EnforceConstraints = false;
		FillTypedDataSet(workflowDataSet, new string[1] { "WorkflowPhase" }, "MSP_WORKFLOW_ReadWorkflowPhases");
		return workflowDataSet;
	}

	public WorkflowDataSet ReadWorkflowPhasesByProjectUIDList(ISet<Guid> projUids)
	{
		WorkflowDataSet workflowDataSet = new WorkflowDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@proj_uids", DAL.SubDal.IEnumerableToSqlDataRecords(projUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		workflowDataSet.EnforceConstraints = false;
		FillTypedDataSet(workflowDataSet, new string[1] { "WorkflowPhase" }, "MSP_WORKFLOW_ReadWorkflowPhasesByProjectUIDList", sqlParameter);
		return workflowDataSet;
	}

	public ResourceDataSet ReadWorkflowProxyUser()
	{
		ResourceDataSet resourceDataSet = new ReadWorkflowProxyUserResourceDataSet();
		resourceDataSet.EnforceConstraints = false;
		FillTypedDataSet(resourceDataSet, new string[1] { "Resources" }, "MSP_WORKFLOW_ReadWorkflowProxyUser");
		return resourceDataSet;
	}

	public WorkflowDataSet ReadWorkflowStage(Guid stageUid)
	{
		WorkflowDataSet workflowDataSet = new WorkflowDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@stageUID", stageUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		workflowDataSet.EnforceConstraints = false;
		FillTypedDataSet(workflowDataSet, new string[5] { "WorkflowPhase", "WorkflowStage", "WorkflowStageCustomFields", "WorkflowStagePDPs", "WorkflowStageStrategicImpact" }, "MSP_WORKFLOW_ReadWorkflowStage", sqlParameter);
		return workflowDataSet;
	}

	public WorkflowDataSet ReadWorkflowStages()
	{
		WorkflowDataSet workflowDataSet = new WorkflowDataSet();
		workflowDataSet.EnforceConstraints = false;
		FillTypedDataSet(workflowDataSet, new string[5] { "WorkflowPhase", "WorkflowStage", "WorkflowStageCustomFields", "WorkflowStagePDPs", "WorkflowStageStrategicImpact" }, "MSP_WORKFLOW_ReadWorkflowStages");
		return workflowDataSet;
	}

	public WorkflowDataSet ReadWorkflowStagesByProjectUIDList(ISet<Guid> projUids)
	{
		WorkflowDataSet workflowDataSet = new WorkflowDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@proj_uids", DAL.SubDal.IEnumerableToSqlDataRecords(projUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		workflowDataSet.EnforceConstraints = false;
		FillTypedDataSet(workflowDataSet, new string[5] { "WorkflowPhase", "WorkflowStage", "WorkflowStageCustomFields", "WorkflowStagePDPs", "WorkflowStageStrategicImpact" }, "MSP_WORKFLOW_ReadWorkflowStages_ByProjectUIDList", sqlParameter);
		return workflowDataSet;
	}

	[DAL.BuildVersionClassReference(typeof(AddAdditionalWorkflowFieldsDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public WorkflowDataSet ReadWorkflowStatus_Obsolete(Guid projUid)
	{
		SqlInMemoryDataCache.SqlCacheKey cacheKey = _sqlDataCache.CreateCacheKeyForSqlStoredProcedure("MSP_WORKFLOW_ReadWorkflowStatus", projUid);
		if (_sqlDataCache.TryGetCachedData(cacheKey, out var cachedData))
		{
			return (WorkflowDataSet)cachedData;
		}
		WorkflowDataSet workflowDataSet = new ReadWorkflowStatus_ObsoleteWorkflowDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@proj_uid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		workflowDataSet.EnforceConstraints = false;
		FillTypedDataSet(workflowDataSet, new string[2] { "WorkflowStatus", "WorkflowInstance" }, "MSP_WORKFLOW_ReadWorkflowStatus", sqlParameter);
		return (WorkflowDataSet)_sqlDataCache.CacheData(cacheKey, workflowDataSet);
	}

	[DAL.BuildVersionClassReference(typeof(AddAdditionalWorkflowFieldsDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public BatchResultForQuery<WorkflowDataSet> ReadWorkflowStatus_Obsolete(ISqlBatchRequest batch, Guid projUid, Action<BatchResultForQuery<WorkflowDataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@proj_uid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		string[] tableNames = new string[2] { "WorkflowStatus", "WorkflowInstance" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_WORKFLOW_ReadWorkflowStatus", sqlParameter);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<WorkflowDataSet>, WorkflowDataSet>(command, tableNames, callback);
	}

	public WorkflowDataSet ReadWorkflowStatus(Guid projUid)
	{
		SqlInMemoryDataCache.SqlCacheKey cacheKey = _sqlDataCache.CreateCacheKeyForSqlStoredProcedure("MSP_WORKFLOW_ReadWorkflowStatus2", projUid);
		if (_sqlDataCache.TryGetCachedData(cacheKey, out var cachedData))
		{
			return (WorkflowDataSet)cachedData;
		}
		WorkflowDataSet workflowDataSet = new WorkflowDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@proj_uid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		workflowDataSet.EnforceConstraints = false;
		FillTypedDataSet(workflowDataSet, new string[2] { "WorkflowStatus", "WorkflowInstance" }, "MSP_WORKFLOW_ReadWorkflowStatus2", sqlParameter);
		return (WorkflowDataSet)_sqlDataCache.CacheData(cacheKey, workflowDataSet);
	}

	public BatchResultForQuery<WorkflowDataSet> ReadWorkflowStatus(ISqlBatchRequest batch, Guid projUid, Action<BatchResultForQuery<WorkflowDataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@proj_uid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		string[] tableNames = new string[2] { "WorkflowStatus", "WorkflowInstance" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_WORKFLOW_ReadWorkflowStatus2", sqlParameter);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<WorkflowDataSet>, WorkflowDataSet>(command, tableNames, callback);
	}

	public WorkflowDataSet ReadWorkflowStatusPhasesAndStages(Guid projUid)
	{
		SqlInMemoryDataCache.SqlCacheKey cacheKey = _sqlDataCache.CreateCacheKeyForSqlStoredProcedure("MSP_WORKFLOW_ReadWorkflowStatusPhasesAndStages", projUid);
		if (_sqlDataCache.TryGetCachedData(cacheKey, out var cachedData))
		{
			return (WorkflowDataSet)cachedData;
		}
		WorkflowDataSet workflowDataSet = new ReadWorkflowStatusPhasesAndStagesWorkflowDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@proj_uid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		workflowDataSet.EnforceConstraints = false;
		FillTypedDataSet(workflowDataSet, new string[7] { "WorkflowStatus", "WorkflowInstance", "WorkflowPhase", "WorkflowStage", "WorkflowStageCustomFields", "WorkflowStagePDPs", "WorkflowStageStrategicImpact" }, "MSP_WORKFLOW_ReadWorkflowStatusPhasesAndStages", sqlParameter);
		return (WorkflowDataSet)_sqlDataCache.CacheData(cacheKey, workflowDataSet);
	}

	public BatchResultForQuery<WorkflowDataSet> ReadWorkflowStatusPhasesAndStages(ISqlBatchRequest batch, Guid projUid, Action<BatchResultForQuery<WorkflowDataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@proj_uid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		string[] tableNames = new string[7] { "WorkflowStatus", "WorkflowInstance", "WorkflowPhase", "WorkflowStage", "WorkflowStageCustomFields", "WorkflowStagePDPs", "WorkflowStageStrategicImpact" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_WORKFLOW_ReadWorkflowStatusPhasesAndStages", sqlParameter);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<WorkflowDataSet>, WorkflowDataSet>(command, tableNames, callback);
	}

	public IProjectServerDataReader ReadWorkspaceTemplateForProject(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		return ExecuteStoredProcedureDataReader("MSP_WORKFLOW_ReadWorkspaceTemplateForProject", sqlParameter);
	}

	public void SetEnterpriseProjectTypeDefaultSiteAutocreateProperty(byte autocreateSubwebs)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@autocreateSubwebs", autocreateSubwebs, SqlDbType.TinyInt, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WORKFLOW_SetEnterpriseProjectTypeDefaultSiteAutocreateProperty", sqlParameter);
	}

	public void SetEnterpriseProjectTypeDefaultSiteForSharePointPermissionMode(string defaultUrl, Guid defaultServerId)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@defaultUrl", defaultUrl, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@defaultServerId", defaultServerId, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WORKFLOW_SetEnterpriseProjectTypeDefaultSiteForSharePointPermissionMode", sqlParameter, sqlParameter2);
	}

	public void SetEnterpriseProjectTypeDefaultSiteProperties(string defaultUrl, int defaultLanguage, Guid defaultServerId)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@defaultUrl", defaultUrl, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@defaultLanguage", defaultLanguage, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@defaultServerId", defaultServerId, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WORKFLOW_SetEnterpriseProjectTypeDefaultSiteProperties", sqlParameter, sqlParameter2, sqlParameter3);
	}

	public void SetEnterpriseProjectTypeProjectUserSyncFlag(short userSyncEnum)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@userSyncEnum", userSyncEnum, SqlDbType.SmallInt, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WORKFLOW_SetEnterpriseProjectTypeProjectUserSyncFlag", sqlParameter);
	}

	public void SetWorkflowEPTTaskListSyncFlag(bool taskListSyncFlag)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@taskListSyncFlag", taskListSyncFlag, SqlDbType.Bit, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WORKFLOW_SetEnterpriseProjectTypeTaskListSyncFlag", sqlParameter);
	}

	public void UpdateWorkflowInstanceWithEnterpriseProjectTypeName(Guid projectTypeUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projectTypeUid", projectTypeUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WORKFLOW_UpdateWorkflowInstanceWithEnterpriseProjectTypeName", sqlParameter);
	}

	public void UpdateWorkflowStatusWithInstance(Guid projUid, Guid instanceUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@instanceUid", instanceUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WORKFLOW_UpdateWorkflowStatusWithInstance", sqlParameter, sqlParameter2);
	}

	public void UpdateWorkflowPhases(DataTable table)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@added", WorkflowPhasesDataTableRecords(table, DataRowState.Added), "TVP_WorkflowPhases_Data");
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@updated", WorkflowPhasesDataTableRecords(table, DataRowState.Modified), "TVP_WorkflowPhases_Data");
		SqlParameter sqlParameter3 = CreateStoredProcedureTableParameter("@deleted", WorkflowPhasesKeyTableRecords(table, DataRowState.Deleted), "TVP_WorkflowPhases_Keys");
		ExecuteStoredProcedureNoResult("MSP_UpdateTable_WorkflowPhases", sqlParameter, sqlParameter2, sqlParameter3);
	}

	private IEnumerable<SqlDataRecord> WorkflowPhasesDataTableRecords(DataTable table, DataRowState rowState)
	{
		return DataTableToSqlDataRecords(table, rowState, new SqlMetaData("PHASE_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("PHASE_NAME", SqlDbType.NVarChar, 255L), new SqlMetaData("PHASE_DESCRIPTION", SqlDbType.NVarChar, 1000L));
	}

	private IEnumerable<SqlDataRecord> WorkflowPhasesKeyTableRecords(DataTable table, DataRowState rowState)
	{
		return DataTableToSqlDataRecords(table, rowState, new SqlMetaData("PHASE_UID", SqlDbType.UniqueIdentifier));
	}
}
