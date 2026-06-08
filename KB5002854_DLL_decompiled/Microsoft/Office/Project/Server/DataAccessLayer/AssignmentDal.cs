using System;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Office.Project.DataEdit.SummaryResourceAssignments;
using Microsoft.Office.Project.Server.DataAccessLayer.Generated;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class AssignmentDal : AssignmentDalBase
{
	internal enum AssignmentFieldEnum
	{
		AllFields
	}

	private static readonly string _paramItemUID = "@ITEM_UID";

	private static readonly string _paramProjectUID = "@PROJ_UID";

	private static readonly string[] _SRAFields = new string[31]
	{
		"PROJ_UID", "ASSN_NAME", "ASSN_UID", "RES_UID", "ASSN_WORK", "ASSN_REG_WORK", "ASSN_OVT_WORK", "ASSN_REM_WORK", "ASSN_REM_OVT_WORK", "ASSN_ACT_WORK",
		"ASSN_ACT_OVT_WORK", "ASSN_START_DATE", "ASSN_FINISH_DATE", "ASSN_STOP_DATE", "ASSN_RESUME_DATE", "ASSN_ACT_START", "ASSN_ACT_FINISH", "ASSN_DELAY", "ASSN_COST", "ASSN_OVT_COST",
		"ASSN_REM_COST", "ASSN_REM_OVT_COST", "ASSN_ACT_COST", "ASSN_ACT_OVT_COST", "ASSN_CONTOUR_DATA", "ASSN_UNITS", "ASSN_LEVELING_DELAY", "ASSN_COST_RATE_TABLE", "ASSN_BOOKING_TYPE", "ASSN_IS_OVERALLOCATED",
		"MOD_REV_RANK"
	};

	private static readonly TableInfo _SummaryResourceAssignmentTableInfo = new TableInfo("SummaryResourceAssignment", "MSP_ASSN_ENTERPRISE", _SRAFields, new string[3] { "ASSN_UID", "PROJ_UID", "RES_UID" });

	internal AssignmentDal(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
	}

	public SummaryResourceAssignmentDataSet ReadSummaryResourceAssignment(Guid projectUID, Guid resourceUID)
	{
		SummaryResourceAssignmentDataSet summaryResourceAssignmentDataSet = new SummaryResourceAssignmentDataSet();
		FillTypedDataSet(summaryResourceAssignmentDataSet, new string[1] { "SummaryResourceAssignment" }, "MSP_SRA_GetData", DAL.SubDal.CreateStoredProcedureParameter(_paramProjectUID, projectUID, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter(_paramItemUID, resourceUID, DbType.Guid, ParameterDirection.Input));
		return summaryResourceAssignmentDataSet;
	}

	public DataSet GetProjectLevelSRAGuids(Guid resUid, bool includeProposedBookings)
	{
		Guid serverSRAProjGuid = SRADoc.serverSRAProjGuid;
		return ExecuteStoredProcedureDataSet("MSP_SRA_GetAllProjectLevelSRAs", DAL.SubDal.CreateStoredProcedureParameter("@proj_uid", serverSRAProjGuid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@includeProposedBookings", includeProposedBookings, DbType.Boolean, ParameterDirection.Input));
	}

	public DataSet GetAllEnterpriseResourcesForSRAUpdate(Guid projUid)
	{
		return ExecuteStoredProcedureDataSet("MSP_SRA_GetEnterpriseResourcesForSRAUpdate", DAL.SubDal.CreateStoredProcedureParameter("@proj_uid", projUid, DbType.Guid, ParameterDirection.Input));
	}

	public Guid GetSRAGuid(Guid projUid, Guid resUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@proj_uid", projUid, DbType.Guid, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, DbType.Guid, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@assn_uid", DBNull.Value, DbType.Guid, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_SRA_GetSRAGuid", sqlParameter, sqlParameter2, sqlParameter3);
		Guid result = Guid.Empty;
		if (sqlParameter3.Value != DBNull.Value)
		{
			result = (Guid)sqlParameter3.Value;
		}
		return result;
	}

	public DataSet GetSRAGuidsForResources(Guid projUid, Guid[] resUidArray)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@proj_uid", projUid, DbType.Guid, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@res_uid_list", PSDBUtility.GuidArrayToCommaDelimitedString(resUidArray), DbType.String, ParameterDirection.Input);
		return ExecuteStoredProcedureDataSet("MSP_SRA_GetSRAGuids", sqlParameter, sqlParameter2);
	}

	public virtual int DeleteSummaryResourceAssignment(Guid projUid, Guid resUid)
	{
		DateTime utcNow = DateTime.UtcNow;
		return ExecuteStoredProcedureNoResult("MSP_SRA_Delete", DAL.SubDal.CreateStoredProcedureParameter("@proj_uid", projUid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@PROJ_DEL_ENT_DELETED_DATE", utcNow, DbType.DateTime, ParameterDirection.Input));
	}

	public Guid LockSRA(Guid resUid)
	{
		Guid serverSRAProjGuid = SRADoc.serverSRAProjGuid;
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@proj_uid", serverSRAProjGuid, DbType.Guid, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, DbType.Guid, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@assn_uid", DBNull.Value, DbType.Guid, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_SRA_LockServerLevelSRA", sqlParameter, sqlParameter2, sqlParameter3);
		Guid result = Guid.Empty;
		if (sqlParameter3.Value != DBNull.Value)
		{
			result = (Guid)sqlParameter3.Value;
		}
		return result;
	}

	public void GetNextSRARevisionCounter(Guid resUid, out int revRank, out int revCount)
	{
		Guid serverSRAProjGuid = SRADoc.serverSRAProjGuid;
		revCount = 0;
		revRank = 0;
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@proj_uid", serverSRAProjGuid, DbType.Guid, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, DbType.Guid, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@rev_next_seed", 0, DbType.Int32, ParameterDirection.Output);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@rev_rank", 0, DbType.Int32, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_SRA_GetNextRevisionCounter", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
		revCount = (int)sqlParameter3.Value;
		revRank = (int)sqlParameter4.Value;
	}

	public void WriteSummaryResourceAssignmentsViaADONET(DataSet rds, int revisionCounter)
	{
		UpdateDataTable(_SummaryResourceAssignmentTableInfo, rds.Tables[0], revisionCounter);
	}

	public virtual ReportingAssignmentUidPKListDataSet GetDeletedAssignmentsPostRevisionTyped(Guid? ProjectUID, int LastKnownRevisionCounter)
	{
		ReportingAssignmentUidPKListDataSet reportingAssignmentUidPKListDataSet = null;
		reportingAssignmentUidPKListDataSet = new ReportingAssignmentUidPKListDataSet();
		FillTypedDataSet(reportingAssignmentUidPKListDataSet, new string[1] { "AssignmentUidList" }, "MSP_REPORTING_GET_DELETED_ASSIGNMENTS_POST_REVISION_COUNTER", DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", ProjectUID.HasValue ? ((object)ProjectUID.Value) : DBNull.Value, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@LastKnownRevisionCounter", LastKnownRevisionCounter, DbType.Int32, ParameterDirection.Input));
		return reportingAssignmentUidPKListDataSet;
	}

	internal bool ValidateServerLevelSummaryResourceAssignment(Guid rscGuid, Guid serverSRAGuid)
	{
		int num = ExecuteStoredProcedureReturnVal("MSP_SRA_ValidateServerLevelSRA", DAL.SubDal.CreateStoredProcedureParameter("@resUid", rscGuid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@sraUid", serverSRAGuid, DbType.Guid, ParameterDirection.Input));
		return num == 1;
	}
}
