using System;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.DataAccessLayer.Generated;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class ResourcePlanDal : ResourcePlanDalBase
{
	private static readonly string _resourcePlanAssignmentByRes = "MSP_DATAEDIT_GET_RESOURCE_PLAN_ASSIGNMENT_DATA_BY_RESOURCE";

	private static readonly string _resourcePlanAssignmentByAssn = "MSP_DATAEDIT_GET_RESOURCE_PLAN_ASSIGNMENT_DATA_BY_ASSIGNMENT";

	private static readonly string _resourcePlanHeader = "MSP_DATAEDIT_GET_RESOURCE_PLAN_HEADER";

	private static readonly string _resourcePlanAssignments = "MSP_DATAEDIT_GET_RESOURCE_PLAN_ASSIGNMENTS";

	private static readonly string[] _ResPlanAssignmentFields = new string[29]
	{
		"PROJ_UID", "ASSN_NAME", "ASSN_UID", "RES_UID", "ASSN_WORK", "ASSN_REG_WORK", "ASSN_OVT_WORK", "ASSN_REM_WORK", "ASSN_REM_OVT_WORK", "ASSN_ACT_WORK",
		"ASSN_ACT_OVT_WORK", "ASSN_START_DATE", "ASSN_FINISH_DATE", "ASSN_STOP_DATE", "ASSN_RESUME_DATE", "ASSN_ACT_START", "ASSN_ACT_FINISH", "ASSN_DELAY", "ASSN_COST", "ASSN_OVT_COST",
		"ASSN_REM_COST", "ASSN_REM_OVT_COST", "ASSN_ACT_COST", "ASSN_ACT_OVT_COST", "ASSN_CONTOUR_DATA", "ASSN_UNITS", "ASSN_LEVELING_DELAY", "ASSN_COST_RATE_TABLE", "ASSN_BOOKING_TYPE"
	};

	private static readonly TableInfo _ResourcePlanAssignmentTableInfo = new TableInfo("SummaryResourceAssignment", "MSP_RESOURCE_PLAN_ASSIGNMENTS", _ResPlanAssignmentFields, new string[2] { "PROJ_UID", "ASSN_UID" });

	private static TableInfo _resCustomFieldsTableInfo = new TableInfo("SummaryResourceAssignmentCustomFields", "MSP_RESOURCE_PLAN_ASSN_CUSTOM_FIELD_VALUES", new string[13]
	{
		"CUSTOM_FIELD_UID", "PROJ_UID", "ASSN_UID", "MD_PROP_UID", "MD_PROP_ID", "FIELD_TYPE_ENUM", "FLAG_VALUE", "TEXT_VALUE", "DATE_VALUE", "NUM_VALUE",
		"DUR_VALUE", "DUR_FMT", "CODE_VALUE"
	}, new string[1] { "CUSTOM_FIELD_UID" });

	private static readonly TableInfo _ResourcePlanHeaderTableInfo = new TableInfo("ResourcePlanHeader", "MSP_RESOURCE_PLANS", new string[5] { "PROJ_UID", "RESPLAN_UTILIZATION_TYPE", "RESPLAN_UTILIZATION_DATE", "RESPLAN_START_DATE", "RESPLAN_FINISH_DATE" }, new string[1] { "PROJ_UID" });

	internal ResourcePlanDal(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
	}

	public SummaryResourceAssignmentDataSet ReadResourcePlanAssignment(Guid projGuid, Guid itemID, bool byResourceUid)
	{
		SummaryResourceAssignmentDataSet summaryResourceAssignmentDataSet = new SummaryResourceAssignmentDataSet();
		string text = null;
		string text2 = null;
		if (byResourceUid)
		{
			text = "@RES_UID";
			text2 = _resourcePlanAssignmentByRes;
		}
		else
		{
			text = "@ASSN_UID";
			text2 = _resourcePlanAssignmentByAssn;
		}
		FillTypedDataSet(summaryResourceAssignmentDataSet, new string[1] { "SummaryResourceAssignment" }, text2, DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projGuid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter(text, itemID, DbType.Guid, ParameterDirection.Input));
		return summaryResourceAssignmentDataSet;
	}

	public bool ReadResourcePlanHeader(Guid projectID, ref short utilizationType, ref DateTime utilizationDate, ref DateTime startDate, ref DateTime finishDate)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@RESPLAN_UTILIZATION_TYPE", DBNull.Value, DbType.Int16, ParameterDirection.Output);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@RESPLAN_UTILIZATION_DATE", DBNull.Value, DbType.DateTime, ParameterDirection.Output);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@RESPLAN_EXISTS", DBNull.Value, DbType.Boolean, ParameterDirection.Output);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@RESPLAN_START_DATE", DBNull.Value, DbType.DateTime, ParameterDirection.Output);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@RESPLAN_FINISH_DATE", DBNull.Value, DbType.DateTime, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult(_resourcePlanHeader, DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projectID, DbType.Guid, ParameterDirection.Input), sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5);
		if (DBNull.Value != sqlParameter3.Value && (bool)sqlParameter3.Value)
		{
			if (DBNull.Value != sqlParameter.Value)
			{
				utilizationType = (short)sqlParameter.Value;
			}
			if (DBNull.Value != sqlParameter2.Value)
			{
				utilizationDate = (DateTime)sqlParameter2.Value;
			}
			if (DBNull.Value != sqlParameter4.Value)
			{
				startDate = (DateTime)sqlParameter4.Value;
			}
			if (DBNull.Value != sqlParameter5.Value)
			{
				finishDate = (DateTime)sqlParameter5.Value;
			}
			return true;
		}
		return false;
	}

	public DataSet ReadResourcesInResourcePlan(Guid projGuid)
	{
		return ExecuteStoredProcedureDataSet(_resourcePlanAssignments, DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projGuid, DbType.Guid, ParameterDirection.Input));
	}

	public void AcquireNextRevisionCounter(Guid projUid, out int revRank, out int revCount)
	{
		revCount = 0;
		revRank = 0;
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@proj_uid", projUid, DbType.Guid, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@rev_next_seed", 0, DbType.Int32, ParameterDirection.Output);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@rev_rank", 0, DbType.Int32, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_COUNTER_AcquireNextResourcePlanRevisionCounter", sqlParameter, sqlParameter2, sqlParameter3);
		revCount = (int)sqlParameter2.Value;
		revRank = (int)sqlParameter3.Value;
	}

	public void GetLatestRevisionCounter(Guid projUid, out int revRank, out int revCount)
	{
		revCount = -1;
		revRank = -1;
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@proj_uid", projUid, DbType.Guid, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@rev_seed", 0, DbType.Int32, ParameterDirection.Output);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@rev_rank", 0, DbType.Int32, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_COUNTER_GetLatestResourcePlanRevisionCounter", sqlParameter, sqlParameter2, sqlParameter3);
		revCount = (int)sqlParameter2.Value;
		revRank = (int)sqlParameter3.Value;
	}

	public void SetCurrentResourcePlanRevisionCounter(Guid projUid, int revRank, int revCount)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@proj_uid", projUid, DbType.Guid, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@rev_seed", revCount, DbType.Int32, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@rev_rank", revRank, DbType.Int32, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_COUNTER_SetCurrentResourcePlanRevisionCounter", sqlParameter, sqlParameter2, sqlParameter3);
	}

	public void WriteResourcePlanViaADONET(DataSet rds, int revisionCounter)
	{
		UpdateDataTables(new TableInfo[3] { _ResourcePlanHeaderTableInfo, _resCustomFieldsTableInfo, _ResourcePlanAssignmentTableInfo }, rds, revisionCounter);
	}

	public int PublishResourcePlan(Guid projUID, int lastPubRev, int state, int opcode, ref int value, out string stageName)
	{
		int num = -1;
		stageName = string.Empty;
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@value", value, DbType.Int32, ParameterDirection.InputOutput);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@stageName", stageName, SqlDbType.NVarChar, 255, ParameterDirection.InputOutput);
		num = ExecuteStoredProcedureReturnVal("MSP_PUBLISH_RESOURCE_PLAN", DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUID, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@state", state, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@opCode", opcode, DbType.Int32, ParameterDirection.Input), sqlParameter, sqlParameter2);
		value = (int)sqlParameter.Value;
		stageName = (string)sqlParameter2.Value;
		return num;
	}

	public decimal GetServerResPlanFTESetting()
	{
		ReadOnlyServerSettings readOnlySettings = ServerSettings.GetReadOnlySettings(_dal.Context);
		return readOnlySettings.GetValue<decimal>("WADMIN_RESPLAN_FTE");
	}

	public Microsoft.Office.Project.Server.Library.ResourcePlan.ResPlanStatus ReadResourcePlanStatus(Guid uid)
	{
		return (Microsoft.Office.Project.Server.Library.ResourcePlan.ResPlanStatus)ExecuteStoredProcedureReturnVal("MSP_RESOURCE_PLANS_ResourcePlanExists", DAL.SubDal.CreateStoredProcedureParameter("@id", uid, DbType.Guid, ParameterDirection.Input));
	}

	public virtual void GetResourcePlanDataTyped(Guid projectUid, out object resourcePlanUtilizationType, out object resourcePlanUtilizationDate)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@ResourcePlanUtilizationType", SqlDbType.SmallInt, ParameterDirection.Output);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@ResourcePlanUtilizationDate", SqlDbType.DateTime, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_REPORTING_GET_RESOURCE_PLAN_DATA", sqlParameter, sqlParameter2, sqlParameter3);
		resourcePlanUtilizationType = sqlParameter2.Value;
		resourcePlanUtilizationDate = sqlParameter3.Value;
	}

	public virtual ReportingAssignmentResourcePlanDeletedDataSet GetDeletedResourcePlanPostRevisionTyped(Guid ProjectUID, int LastKnownRevisionCounter)
	{
		ReportingAssignmentResourcePlanDeletedDataSet reportingAssignmentResourcePlanDeletedDataSet = null;
		reportingAssignmentResourcePlanDeletedDataSet = new ReportingAssignmentResourcePlanDeletedDataSet();
		FillTypedDataSet(reportingAssignmentResourcePlanDeletedDataSet, new string[1] { "DeletedAssignmentData" }, "MSP_REPORTING_GET_DELETED_ASSIGNMENTS_RESOURCE_PLAN_POST_REVISION_COUNTER", DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", ProjectUID, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@LastKnownRevisionCounter", LastKnownRevisionCounter, DbType.Int32, ParameterDirection.Input));
		return reportingAssignmentResourcePlanDeletedDataSet;
	}

	public bool DeleteCustomFieldValuesForDeletedResourceCustomFields(Guid projUID, int DELETED_REV_COUNTER, DateTime DELETED_DATE)
	{
		int num = 0;
		num = ExecuteStoredProcedureReturnVal("MSP_RESOURCE_PLANS_DELETE_CUSTOM_FIELD_VALUES_FOR_DELETED_RES_CUSTOM_FIELDS", DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUID, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@DELETED_REV_COUNTER", DELETED_REV_COUNTER, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@DELETED_DATE", DELETED_DATE, DbType.DateTime, ParameterDirection.Input));
		return num == 1;
	}
}
