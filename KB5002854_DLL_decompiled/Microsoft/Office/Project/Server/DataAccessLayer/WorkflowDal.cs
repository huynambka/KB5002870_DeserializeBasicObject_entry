using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Office.Project.Server.DataAccessLayer.Generated;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SqlServer.Server;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class WorkflowDal : WorkflowDalBase
{
	private static readonly TableInfo workflowStageTableInfo = new TableInfo("WorkflowStage", "MSP_WORKFLOW_STAGES", new string[6] { "STAGE_NAME", "PHASE_UID", "STAGE_DESCRIPTION", "CHECKIN_REQUIRED", "STAGE_SUBMIT_DESCRIPTION", "STATUS_PDP_UID" }, new string[1] { "STAGE_UID" }, hasShadowTable: false, hasTimestamps: false);

	private static readonly TableInfo workflowStageCFTableInfo = new TableInfo("WorkflowStageCustomFields", "MSP_WORKFLOW_STAGE_CUSTOM_FIELDS", new string[2] { "REQUIRED", "READ_ONLY" }, new string[2] { "STAGE_UID", "MD_PROP_UID" }, hasShadowTable: false, hasTimestamps: false);

	private static readonly TableInfo workflowStageStrategicTableInfo = new TableInfo("WorkflowStageStrategicImpact", "MSP_WORKFLOW_STAGE_STRATEGIC_IMPACT", new string[1] { "BEHAVIOR" }, new string[1] { "STAGE_UID" }, hasShadowTable: false, hasTimestamps: false);

	private static readonly TableInfo workflowStagePDPsTableInfo = new TableInfo("WorkflowStagePDPs", "MSP_WORKFLOW_STAGE_PDPS", new string[5] { "PDP_ID", "PDP_NAME", "PDP_POSITION", "PDP_STAGE_DESCRIPTION", "PDP_REQUIRES_ATTENTION" }, new string[2] { "STAGE_UID", "PDP_UID" }, hasShadowTable: false, hasTimestamps: false);

	private static readonly TableInfo workflowInstanceTableInfo_Obsolete = new TableInfo("WorkflowInstances", "MSP_WORKFLOW_INSTANCES", new string[4] { "WORKFLOW_INSTANCE_UID", "WORKFLOW_ENGINE_VERSION", "ENTERPRISE_PROJECT_TYPE_UID", "ENTERPRISE_PROJECT_TYPE_NAME" }, new string[1] { "PROJ_UID" }, hasShadowTable: false, hasTimestamps: false);

	private static readonly TableInfo workflowInstanceTableInfo = new TableInfo("WorkflowInstances", "MSP_WORKFLOW_INSTANCES", new string[8] { "WORKFLOW_INSTANCE_UID", "WORKFLOW_ENGINE_VERSION", "ENTERPRISE_PROJECT_TYPE_UID", "ENTERPRISE_PROJECT_TYPE_NAME", "WORKFLOW_OWNER", "WORKFLOW_ERROR", "WORKFLOW_ERROR_RESPONSE_CODE", "WORKFLOW_CREATED_DATE" }, new string[1] { "PROJ_UID" }, hasShadowTable: false, hasTimestamps: false);

	private static readonly TableInfo workflowStatusTableInfo = new TableInfo("WorkflowStatus", "MSP_WORKFLOW_STATUS", new string[9] { "STAGE_STATUS", "STAGE_INFO", "STAGE_ORDER", "STAGE_ENTRY_DATE", "STAGE_COMPLETION_DATE", "WORKFLOW_MOD_DATE", "SUBMITTED_DATE", "NEXT_STAGE1", "NEXT_STAGE2" }, new string[3] { "WORKFLOW_INSTANCE_UID", "PROJ_UID", "STAGE_UID" }, hasShadowTable: false, hasTimestamps: true);

	private static readonly TableInfo enterpriseProjectTypesTableInfo = new TableInfo("EnterpriseProjectType", "MSP_ENTERPRISE_PROJECT_TYPES", new string[21]
	{
		"ENTERPRISE_PROJECT_TYPE_NAME", "ENTERPRISE_PROJECT_TYPE_DESCRIPTION", "WORKFLOW_ASSOCIATION_UID", "WORKFLOW_ASSOCIATION_NAME", "IS_DEFAULT_PROJECT_TYPE", "DEPARTMENT_UID", "ENTERPRISE_PROJECT_PLAN_TEMPLATE_UID", "ENTERPRISE_PROJECT_WORKSPACE_TEMPLATE_NAME", "ENTERPRISE_PROJECT_TYPE_ORDER", "ENTERPRISE_PROJECT_TYPE_IMAGE_URL",
		"IS_MANAGED_PROJECT", "PROJ_IDENTIFIER_PREFIX", "PROJ_IDENTIFIER_SEED", "PROJ_IDENTIFIER_POSTFIX", "PROJ_IDENTIFIER_MINDIGIT", "AUTO_CREATE_SUBWEBS", "WSTS_SERVER_UID", "WSS_SERVER_URL", "WSS_DEFAULT_LANGUAGE", "SYNC_USERS_TO_PROJECT_SITE",
		"SYNC_TASKS_TO_TASKLIST"
	}, new string[1] { "ENTERPRISE_PROJECT_TYPE_UID" }, hasShadowTable: false, hasTimestamps: false);

	private static readonly TableInfo enterpriseProjectTypeDepartmentsTableInfo = new TableInfo("EnterpriseProjectTypeDepartments", "MSP_ENTERPRISE_PROJECT_TYPE_DEPARTMENTS", new string[2] { "ENTERPRISE_PROJECT_TYPE_UID", "DEPARTMENT_UID" }, new string[2] { "ENTERPRISE_PROJECT_TYPE_UID", "DEPARTMENT_UID" }, hasShadowTable: false, hasTimestamps: false);

	private static readonly TableInfo enterpriseProjectTypePDPsTableInfo = new TableInfo("EnterpriseProjectTypePDPs", "MSP_ENTERPRISE_PROJECT_TYPE_PDPS", new string[4] { "PDP_UID", "PDP_ID", "PDP_NAME", "PDP_POSITION" }, new string[3] { "ENTERPRISE_PROJECT_TYPE_UID", "PDP_UID", "IS_CREATE_PDP" }, hasShadowTable: false, hasTimestamps: false);

	internal WorkflowDal(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
	}

	public static bool ShouldUseAdditionalWorkflowFields(DAL dal)
	{
		if (AddAdditionalWorkflowFieldsDatabaseUpgrade.IsInstalled(dal))
		{
			return !KillSwitch.AdditionalWorkflowFieldsKillSwitch_IsActivated;
		}
		return false;
	}

	internal void UpdateWorkflowPhasesViaADONET(WorkflowDataSet workflowDS)
	{
		_store = DataStoreEnum.PublishedStore;
		UpdateWorkflowPhases(workflowDS.WorkflowPhase);
	}

	internal bool CheckDuplicatePhaseName(Guid phaseUID, string phaseName)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@retval", -1, DbType.Int32, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_WORKFLOW_CheckDuplicatePhaseNames", DAL.SubDal.CreateStoredProcedureParameter("@phaseUid", phaseUID, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@phaseName", phaseName, DbType.String, ParameterDirection.Input), sqlParameter);
		return (int)sqlParameter.Value == 0;
	}

	internal bool CheckPhaseHasStages(Guid phaseUID)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@retval", -1, DbType.Int32, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_WORKFLOW_CheckPhaseHasStages", DAL.SubDal.CreateStoredProcedureParameter("@phaseUid", phaseUID, DbType.Guid, ParameterDirection.Input), sqlParameter);
		return (int)sqlParameter.Value == 0;
	}

	internal void UpdateWorkflowStagesViaADONET(WorkflowDataSet workflowDS)
	{
		try
		{
			_store = DataStoreEnum.PublishedStore;
			_dal.BeginTransaction();
			UpdateDataTables(new TableInfo[4] { workflowStageTableInfo, workflowStageCFTableInfo, workflowStageStrategicTableInfo, workflowStagePDPsTableInfo }, workflowDS);
			_dal.CommitTransaction();
		}
		catch (SqlException)
		{
			_dal.RollbackTransaction();
			throw;
		}
	}

	internal bool CheckDuplicateStageName(Guid stageUID, string stageName)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@retval", -1, DbType.Int32, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_WORKFLOW_CheckDuplicateStageNames", DAL.SubDal.CreateStoredProcedureParameter("@stageUid", stageUID, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@stageName", stageName, DbType.String, ParameterDirection.Input), sqlParameter);
		return (int)sqlParameter.Value == 0;
	}

	internal bool CheckProjectsInStage(Guid stageUID)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@retval", -1, DbType.Int32, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_WORKFLOW_CheckProjectsInStage", DAL.SubDal.CreateStoredProcedureParameter("@stageUid", stageUID, DbType.Guid, ParameterDirection.Input), sqlParameter);
		return (int)sqlParameter.Value == 0;
	}

	internal bool CheckStageExists(Guid stageUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@retval", -1, DbType.Int32, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_WORKFLOW_CheckStageExists", DAL.SubDal.CreateStoredProcedureParameter("@stageUid", stageUid, DbType.Guid, ParameterDirection.Input), sqlParameter);
		return (int)sqlParameter.Value != 0;
	}

	internal void UpdateWorkflowInstanceViaADONET(WorkflowDataSet workflowDS)
	{
		try
		{
			_store = DataStoreEnum.PublishedStore;
			_dal.BeginTransaction();
			if (ShouldUseAdditionalWorkflowFields(_dal))
			{
				UpdateDataTable(workflowInstanceTableInfo, workflowDS.WorkflowInstance);
			}
			else
			{
				UpdateDataTable(workflowInstanceTableInfo_Obsolete, workflowDS.WorkflowInstance);
			}
			_dal.CommitTransaction();
		}
		catch (SqlException)
		{
			_dal.RollbackTransaction();
			throw;
		}
	}

	internal WorkflowDataSet ReadWorkflowStatus(Guid proj_uid, bool readPhasesAndStages)
	{
		if (readPhasesAndStages)
		{
			return ReadWorkflowStatusPhasesAndStages(proj_uid);
		}
		if (ShouldUseAdditionalWorkflowFields(_dal))
		{
			return ReadWorkflowStatus(proj_uid);
		}
		return ReadWorkflowStatus_Obsolete(proj_uid);
	}

	internal WorkflowDataSet GetWorkflowInstanceForProject(Guid proj_uid)
	{
		if (ShouldUseAdditionalWorkflowFields(_dal))
		{
			return ReadWorkflowInstanceForProject(proj_uid);
		}
		return ReadWorkflowInstanceForProject_Obsolete(proj_uid);
	}

	internal void UpdateWorkflowStatusViaADONET(WorkflowDataSet workflowDS)
	{
		try
		{
			_store = DataStoreEnum.PublishedStore;
			_dal.BeginTransaction();
			UpdateDataTable(workflowStatusTableInfo, workflowDS.WorkflowStatus);
			_dal.CommitTransaction();
		}
		catch (SqlException)
		{
			_dal.RollbackTransaction();
			throw;
		}
	}

	internal int CheckCustomFieldForProject(Guid proj_uid, Guid md_prop_uid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@retval", -1, DbType.Int32, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_WORKFLOW_CheckCustomFieldForProject", DAL.SubDal.CreateStoredProcedureParameter("@proj_uid", proj_uid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@md_prop_uid", md_prop_uid, DbType.Guid, ParameterDirection.Input), sqlParameter);
		return (int)sqlParameter.Value;
	}

	internal DataSet WorkflowDependencyOnPDP(Guid pdp_uid)
	{
		DataSet dataSet = new DataSet();
		FillTypedDataSet(dataSet, new string[0], "MSP_WORKFLOW_WorkflowDependencyOnPDP", DAL.SubDal.CreateStoredProcedureParameter("@pdp_uid", pdp_uid, DbType.Guid, ParameterDirection.Input));
		return dataSet;
	}

	internal void CleanUpDeletedPDPUsage(Guid pdp_uid)
	{
		ExecuteStoredProcedureNoResult("MSP_WORKFLOW_CleanUpDeletedPDPUsage", DAL.SubDal.CreateStoredProcedureParameter("@pdp_uid", pdp_uid, DbType.Guid, ParameterDirection.Input));
	}

	internal void UpdateEnterpriseProjectTypeViaADONET(WorkflowDataSet workflowDS, bool bUseTransaction)
	{
		try
		{
			_store = DataStoreEnum.PublishedStore;
			if (bUseTransaction)
			{
				_dal.BeginTransaction();
			}
			UpdateDataTables(new TableInfo[3] { enterpriseProjectTypesTableInfo, enterpriseProjectTypeDepartmentsTableInfo, enterpriseProjectTypePDPsTableInfo }, workflowDS);
			if (bUseTransaction)
			{
				_dal.CommitTransaction();
			}
		}
		catch (SqlException)
		{
			if (bUseTransaction)
			{
				_dal.RollbackTransaction();
			}
			throw;
		}
	}

	internal bool CheckDuplicateEnterpriseProjectTypeName(Guid projectTypeUid, string projectTypeName)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@retval", -1, DbType.Int32, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_WORKFLOW_CheckDuplicateEnterpriseProjectTypeNames", DAL.SubDal.CreateStoredProcedureParameter("@projectTypeUid", projectTypeUid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@projectTypeName", projectTypeName, DbType.String, ParameterDirection.Input), sqlParameter);
		return (int)sqlParameter.Value == 0;
	}

	internal bool CheckEnterpriseProjectTypeHasProjects(Guid projectTypeUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@retval", -1, DbType.Int32, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_WORKFLOW_CheckEnterpriseProjectTypeHasProjects", DAL.SubDal.CreateStoredProcedureParameter("@projectTypeUid", projectTypeUid, DbType.Guid, ParameterDirection.Input), sqlParameter);
		return (int)sqlParameter.Value == 0;
	}

	internal int GetEventSubscriptionCount(Guid instanceUid, string eventName, Guid correlationID)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@retval", -1, DbType.Int32, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_WORKFLOW_EVENTS_GetEventSubscriptionCount", DAL.SubDal.CreateStoredProcedureParameter("@instanceUid", instanceUid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@eventName", eventName, DbType.String, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@correlationId", correlationID, DbType.Guid, ParameterDirection.Input), sqlParameter);
		return (int)sqlParameter.Value;
	}

	internal void AddEvent(Guid instanceUid, string eventName, Guid correlationID, Guid subscriptionUid)
	{
		ExecuteStoredProcedureNoResult("MSP_WORKFLOW_EVENTS_AddEvent", DAL.SubDal.CreateStoredProcedureParameter("@instanceUid", instanceUid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@eventName", eventName, DbType.String, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@correlationId", correlationID, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@subscriptionUid", subscriptionUid, DbType.Guid, ParameterDirection.Input));
	}

	internal void DeleteAllEventsForInstance(Guid instanceUid)
	{
		ExecuteStoredProcedureNoResult("MSP_WORKFLOW_EVENTS_DeleteAllEventsForInstance", DAL.SubDal.CreateStoredProcedureParameter("@instanceUid", instanceUid, DbType.Guid, ParameterDirection.Input));
	}

	internal void DeleteEvent(Guid subscriptionUid)
	{
		ExecuteStoredProcedureNoResult("MSP_WORKFLOW_EVENTS_DeleteEvent", DAL.SubDal.CreateStoredProcedureParameter("@subscriptionUid", subscriptionUid, DbType.Guid, ParameterDirection.Input));
	}

	public int ReadCurrentWorkflowStageForProjectNoResult(Guid projUid, ref Guid currentStageUid, ref string currentStageName, ref Guid currentStatusPdpUid)
	{
		int num = -1;
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@currentStageUid", currentStageUid, DbType.Guid, ParameterDirection.Output);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@currentStageName", currentStageName, SqlDbType.NVarChar, 255, ParameterDirection.Output);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@currentStatusPdp", currentStatusPdpUid, DbType.Guid, ParameterDirection.Output);
		num = ExecuteStoredProcedureNoResult("MSP_WORKFLOW_ReadCurrentWorkflowStageForProject", DAL.SubDal.CreateStoredProcedureParameter("@projUid", projUid, DbType.Guid, ParameterDirection.Input), sqlParameter, sqlParameter2, sqlParameter3);
		currentStageUid = (Guid)sqlParameter.Value;
		currentStageName = (string)sqlParameter2.Value;
		currentStatusPdpUid = (Guid)sqlParameter3.Value;
		return num;
	}

	internal void CleanupProjectPlanTemplateForProject(Guid projUid)
	{
		ExecuteStoredProcedureNoResult("MSP_WORKFLOW_CleanupProjectPlanTemplateForProject", DAL.SubDal.CreateStoredProcedureParameter("@projUid", projUid, DbType.Guid, ParameterDirection.Input));
	}

	internal void AssociateDefaultEnterpriseProjectType()
	{
		ExecuteStoredProcedureNoResult("MSP_WORKFLOW_AssociateDefaultEnterpriseProjectType");
	}

	public ReportingWorkflowPhaseDataSet GetWorkflowPhaseDataForReporting(Guid phaseUID)
	{
		if (phaseUID == Guid.Empty)
		{
			throw new ArgumentException($"Invalid argument passed: phaseUID={phaseUID}");
		}
		ReportingWorkflowPhaseDataSet reportingWorkflowPhaseDataSet = new ReportingWorkflowPhaseDataSet();
		FillTypedDataSet(reportingWorkflowPhaseDataSet, new string[1] { "WorkflowPhase" }, "MSP_GetPhaseDataForReporting", DAL.SubDal.CreateStoredProcedureParameter("@PhaseUID", phaseUID, DbType.Guid, ParameterDirection.Input));
		return reportingWorkflowPhaseDataSet;
	}

	public ReportingWorkflowPhaseDataSet GetAllWorkflowPhasesDataForReporting()
	{
		ReportingWorkflowPhaseDataSet reportingWorkflowPhaseDataSet = new ReportingWorkflowPhaseDataSet();
		FillTypedDataSet(reportingWorkflowPhaseDataSet, new string[1] { "WorkflowPhase" }, "MSP_GetPhaseDataForReporting", DAL.SubDal.CreateStoredProcedureParameter("@PhaseUID", Guid.Empty, DbType.Guid, ParameterDirection.Input));
		return reportingWorkflowPhaseDataSet;
	}

	public ReportingWorkflowStageDataSet GetWorkflowStageDataForReporting(Guid stageUID)
	{
		if (stageUID == Guid.Empty)
		{
			throw new ArgumentException($"Invalid argument passed: stageUID={stageUID}");
		}
		ReportingWorkflowStageDataSet reportingWorkflowStageDataSet = new ReportingWorkflowStageDataSet();
		FillTypedDataSet(reportingWorkflowStageDataSet, new string[1] { "WorkflowStage" }, "MSP_GetStageDataForReporting", DAL.SubDal.CreateStoredProcedureParameter("@StageUID", stageUID, DbType.Guid, ParameterDirection.Input));
		return reportingWorkflowStageDataSet;
	}

	public ReportingWorkflowStageDataSet GetAllWorkflowStagesDataForReporting()
	{
		ReportingWorkflowStageDataSet reportingWorkflowStageDataSet = new ReportingWorkflowStageDataSet();
		FillTypedDataSet(reportingWorkflowStageDataSet, new string[1] { "WorkflowStage" }, "MSP_GetStageDataForReporting", DAL.SubDal.CreateStoredProcedureParameter("@StageUID", Guid.Empty, DbType.Guid, ParameterDirection.Input));
		return reportingWorkflowStageDataSet;
	}

	public ReportingEnterpriseProjectTypeDataSet GetEptDataForReporting(Guid eptUID, string layoutsDir)
	{
		if (eptUID == Guid.Empty)
		{
			throw new ArgumentException($"Invalid argument passed: eptUID={eptUID}");
		}
		return ReadEPTDataInternal(eptUID, layoutsDir);
	}

	public ReportingEnterpriseProjectTypeDataSet GetAllEptsDataForReporting(string layoutsDir)
	{
		return ReadEPTDataInternal(Guid.Empty, layoutsDir);
	}

	private ReportingEnterpriseProjectTypeDataSet ReadEPTDataInternal(Guid eptUid, string layoutsDir)
	{
		ReportingEnterpriseProjectTypeDataSet reportingEnterpriseProjectTypeDataSet = new ReportingEnterpriseProjectTypeDataSet();
		FillTypedDataSet(reportingEnterpriseProjectTypeDataSet, new string[1] { "EnterpriseProjectType" }, "MSP_GetEnterpriseProjectTypeDataForReporting", DAL.SubDal.CreateStoredProcedureParameter("@EnterpriseProjectTypeUID", eptUid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@layoutsFolder", layoutsDir, DbType.String, ParameterDirection.Input));
		return reportingEnterpriseProjectTypeDataSet;
	}

	public ReportingWorkflowStatusInformationDataSet GetWorkflowStatusInformationForProjectForReporting(Guid projUID)
	{
		ReportingWorkflowStatusInformationDataSet reportingWorkflowStatusInformationDataSet = new ReportingWorkflowStatusInformationDataSet();
		FillTypedDataSet(reportingWorkflowStatusInformationDataSet, new string[1] { "WorkflowStatusInformation" }, "MSP_GetWorkflowStatusInformationForReporting", DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projUID, DbType.Guid, ParameterDirection.Input));
		return reportingWorkflowStatusInformationDataSet;
	}

	public void UpdatePDPInfo(Guid pdpUid, string pdpUrl, string pdpDisplayName)
	{
		PdpInfoUdtRecord[] pdpInfo = new PdpInfoUdtRecord[1]
		{
			new PdpInfoUdtRecord
			{
				PdpUid = pdpUid,
				PdpUrl = pdpUrl,
				PdpDisplayName = pdpDisplayName
			}
		};
		UpdatePDPInfos(pdpInfo);
	}

	[DAL.BuildVersionClassReference(typeof(ReadWorkflowInstancesForProjectsDatabaseUpgrade))]
	public new WorkflowDataSet ReadWorkflowInstancesForProjects(ISet<Guid> projUids)
	{
		if (ReadWorkflowInstancesForProjectsDatabaseUpgrade.IsInstalled(_dal))
		{
			return base.ReadWorkflowInstancesForProjects(projUids);
		}
		WorkflowDataSet result = new WorkflowDataSet();
		string text = "\r\n   SELECT\r\n      wi.WORKFLOW_INSTANCE_UID,\r\n      wi.WORKFLOW_ENGINE_VERSION,\r\n      wi.PROJ_UID,\r\n      wi.ENTERPRISE_PROJECT_TYPE_UID,\r\n      wi.ENTERPRISE_PROJECT_TYPE_NAME";
		if (ShouldUseAdditionalWorkflowFields(_dal))
		{
			text += ",\r\n      wi.WORKFLOW_OWNER,\r\n      wi.WORKFLOW_ERROR,\r\n      wi.WORKFLOW_ERROR_RESPONSE_CODE,\r\n      wi.WORKFLOW_CREATED_DATE";
		}
		text += "\r\n   FROM\r\n      pjpub.MSP_TVF_WORKFLOW_INSTANCES(@siteId) wi\r\n      INNER JOIN @proj_uids p on wi.PROJ_UID=Item\r\n      WHERE wi.WORKFLOW_INSTANCE_UID IS NOT NULL\r\n\r\n   SELECT \r\n      WS.WORKFLOW_INSTANCE_UID,\r\n      WS.PROJ_UID,\r\n      WS.STAGE_UID,\r\n      WS.STAGE_STATUS,\r\n      WS.SUBMITTED_DATE\r\n   FROM pjpub.MSP_TVF_WORKFLOW_STATUS(@siteId) WS\r\n      INNER JOIN @proj_uids on WS.PROJ_UID = Item\r\n   WHERE\r\n      WS.STAGE_STATUS in (1,2,3,5,6)\r\n";
		SqlCommand cmd = CreateSqlCommand(text, DataStoreEnum.PublishedStore);
		try
		{
			SqlParameter value = CreateStoredProcedureTableParameter("@proj_uids", DAL.SubDal.IEnumerableToSqlDataRecords(projUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
			cmd.Parameters.Add(value);
			_dal.RunInActiveSession(delegate(IProjectServerSqlSession sess)
			{
				sess.FillDataTable(cmd, result.WorkflowInstance);
			});
		}
		finally
		{
			if (cmd != null)
			{
				((IDisposable)cmd).Dispose();
			}
		}
		return result;
	}
}
