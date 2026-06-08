using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.Serialization;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SqlServer.Server;

namespace Microsoft.Office.Project.Server.DataAccessLayer.Generated;

internal abstract class AssignmentDalBase : DAL.SubDal
{
	[Serializable]
	private class GetTimesheetProjectAssignmentTimephasedDataReportingAssignmentTimephasedDataSet : ReportingAssignmentTimephasedDataSet, ISerializable
	{
		public GetTimesheetProjectAssignmentTimephasedDataReportingAssignmentTimephasedDataSet()
		{
			DataColumnCollection columns = base.AssignmentTimephasedData.Columns;
			columns.Remove("AssignmentModifiedDate");
			columns.Remove("FiscalPeriodUID");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ReportingAssignmentTimephasedDataSet));
			base.GetObjectData(info, context);
		}
	}

	internal AssignmentDalBase(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
	}

	public IProjectServerDataReader GetAssignmentCustomFieldValues(Guid projectUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		return ExecuteStoredProcedureDataReader("MSP_GetAssignmentCustomFieldValues", sqlParameter);
	}

	public ReportingAssignmentBudgetBaselineDataSet GetBudgetBaselineAssignmentNonTimephasedData(Guid projectUid)
	{
		ReportingAssignmentBudgetBaselineDataSet reportingAssignmentBudgetBaselineDataSet = new ReportingAssignmentBudgetBaselineDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		reportingAssignmentBudgetBaselineDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingAssignmentBudgetBaselineDataSet, new string[1] { "AssignmentBudgetBaselineData" }, "MSP_GetBudgetBaselineAssignmentNonTimephasedData", sqlParameter);
		return reportingAssignmentBudgetBaselineDataSet;
	}

	public ReportingAssignmentDataSet GetFixedCostAssignmentNonTimephasedData(Guid projectUid)
	{
		ReportingAssignmentDataSet reportingAssignmentDataSet = new ReportingAssignmentDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		reportingAssignmentDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingAssignmentDataSet, new string[1] { "AssignmentData" }, "MSP_GetFixedCostAssignmentNonTimephasedData", sqlParameter);
		return reportingAssignmentDataSet;
	}

	public DataSet GetFixedCostBaselineAssignmentNonTimephasedData(Guid projectUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_GetFixedCostBaselineAssignmentNonTimephasedData", sqlParameter);
		return dataSet;
	}

	public ReportingAssignmentCoreBaselineDataSet GetRegularAssignmentBaselineData2(Guid projectUid)
	{
		ReportingAssignmentCoreBaselineDataSet reportingAssignmentCoreBaselineDataSet = new ReportingAssignmentCoreBaselineDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		reportingAssignmentCoreBaselineDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingAssignmentCoreBaselineDataSet, new string[1] { "AssignmentBaselineData" }, "MSP_GetRegularAssignmentBaselineData2", sqlParameter);
		return reportingAssignmentCoreBaselineDataSet;
	}

	public IProjectServerDataReader GetResourcePlanAssignmentCustomFieldValues(Guid projectUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		return ExecuteStoredProcedureDataReader("MSP_GetResourcePlanAssignmentCustomFieldValues", sqlParameter);
	}

	public ReportingAssignmentResourcePlanDataSet GetResourcePlanAssignmentNonTimephasedData(Guid projectUid)
	{
		ReportingAssignmentResourcePlanDataSet reportingAssignmentResourcePlanDataSet = new ReportingAssignmentResourcePlanDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		reportingAssignmentResourcePlanDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingAssignmentResourcePlanDataSet, new string[1] { "AssignmentData" }, "MSP_GetResourcePlanAssignmentNonTimephasedData", sqlParameter);
		return reportingAssignmentResourcePlanDataSet;
	}

	public ReportingCustomFieldCodeDataSet GetAssignmentCF_CODEValues(Guid projectUid, int lastKnownRevisionCounter)
	{
		ReportingCustomFieldCodeDataSet reportingCustomFieldCodeDataSet = new ReportingCustomFieldCodeDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LastKnownRevisionCounter", lastKnownRevisionCounter, SqlDbType.Int, ParameterDirection.Input);
		reportingCustomFieldCodeDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingCustomFieldCodeDataSet, new string[1] { "CustomFieldCodeData" }, "MSP_REPORTING_GET_ASSIGNMENT_CF_CODE_VALUES_CHANGED_POST_REVISION_COUNTER", sqlParameter, sqlParameter2);
		return reportingCustomFieldCodeDataSet;
	}

	public ReportingCustomFieldDateTimeDataSet GetAssignmentCF_DATEValues(Guid projectUid, int lastKnownRevisionCounter)
	{
		ReportingCustomFieldDateTimeDataSet reportingCustomFieldDateTimeDataSet = new ReportingCustomFieldDateTimeDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LastKnownRevisionCounter", lastKnownRevisionCounter, SqlDbType.Int, ParameterDirection.Input);
		reportingCustomFieldDateTimeDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingCustomFieldDateTimeDataSet, new string[1] { "CustomFieldDateTimeData" }, "MSP_REPORTING_GET_ASSIGNMENT_CF_DATE_VALUES_CHANGED_POST_REVISION_COUNTER", sqlParameter, sqlParameter2);
		return reportingCustomFieldDateTimeDataSet;
	}

	public ReportingCustomFieldDecimalDataSet GetAssignmentCF_DURATIONValues(Guid projectUid, int lastKnownRevisionCounter)
	{
		ReportingCustomFieldDecimalDataSet reportingCustomFieldDecimalDataSet = new ReportingCustomFieldDecimalDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LastKnownRevisionCounter", lastKnownRevisionCounter, SqlDbType.Int, ParameterDirection.Input);
		reportingCustomFieldDecimalDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingCustomFieldDecimalDataSet, new string[1] { "CustomFieldDecimalData" }, "MSP_REPORTING_GET_ASSIGNMENT_CF_DURATION_VALUES_CHANGED_POST_REVISION_COUNTER", sqlParameter, sqlParameter2);
		return reportingCustomFieldDecimalDataSet;
	}

	public ReportingCustomFieldBooleanDataSet GetAssignmentCF_FLAGValues(Guid projectUid, int lastKnownRevisionCounter)
	{
		ReportingCustomFieldBooleanDataSet reportingCustomFieldBooleanDataSet = new ReportingCustomFieldBooleanDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LastKnownRevisionCounter", lastKnownRevisionCounter, SqlDbType.Int, ParameterDirection.Input);
		reportingCustomFieldBooleanDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingCustomFieldBooleanDataSet, new string[1] { "CustomFieldBooleanData" }, "MSP_REPORTING_GET_ASSIGNMENT_CF_FLAG_VALUES_CHANGED_POST_REVISION_COUNTER", sqlParameter, sqlParameter2);
		return reportingCustomFieldBooleanDataSet;
	}

	public ReportingCustomFieldDecimalDataSet GetAssignmentCF_NUMBERValues(Guid projectUid, int lastKnownRevisionCounter)
	{
		ReportingCustomFieldDecimalDataSet reportingCustomFieldDecimalDataSet = new ReportingCustomFieldDecimalDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LastKnownRevisionCounter", lastKnownRevisionCounter, SqlDbType.Int, ParameterDirection.Input);
		reportingCustomFieldDecimalDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingCustomFieldDecimalDataSet, new string[1] { "CustomFieldDecimalData" }, "MSP_REPORTING_GET_ASSIGNMENT_CF_NUMBER_VALUES_CHANGED_POST_REVISION_COUNTER", sqlParameter, sqlParameter2);
		return reportingCustomFieldDecimalDataSet;
	}

	public ReportingCustomFieldStringDataSet GetAssignmentCF_TEXTValues(Guid projectUid, int lastKnownRevisionCounter)
	{
		ReportingCustomFieldStringDataSet reportingCustomFieldStringDataSet = new ReportingCustomFieldStringDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LastKnownRevisionCounter", lastKnownRevisionCounter, SqlDbType.Int, ParameterDirection.Input);
		reportingCustomFieldStringDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingCustomFieldStringDataSet, new string[1] { "CustomFieldStringData" }, "MSP_REPORTING_GET_ASSIGNMENT_CF_TEXT_VALUES_CHANGED_POST_REVISION_COUNTER", sqlParameter, sqlParameter2);
		return reportingCustomFieldStringDataSet;
	}

	public ReportingCustomFieldValueDeleteDataSet GetAssignmentCF_ValueDeleted(Guid projectUid, int lastKnownRevisionCounter)
	{
		ReportingCustomFieldValueDeleteDataSet reportingCustomFieldValueDeleteDataSet = new ReportingCustomFieldValueDeleteDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LastKnownRevisionCounter", lastKnownRevisionCounter, SqlDbType.Int, ParameterDirection.Input);
		reportingCustomFieldValueDeleteDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingCustomFieldValueDeleteDataSet, new string[1] { "CustomFieldDeletedData" }, "MSP_REPORTING_GET_ASSIGNMENT_CF_VALUES_DELETED_POST_REVISION_COUNTER", sqlParameter, sqlParameter2);
		return reportingCustomFieldValueDeleteDataSet;
	}

	public ReportingAssignmentListDataSet GetAssignmentUIDListForTPDataChangesPostRevision(Guid projectUid, int lastKnownRevisionCounter, short fOnlySummary)
	{
		ReportingAssignmentListDataSet reportingAssignmentListDataSet = new ReportingAssignmentListDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LastKnownRevisionCounter", lastKnownRevisionCounter, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@fOnlySummary", fOnlySummary, SqlDbType.SmallInt, ParameterDirection.Input);
		reportingAssignmentListDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingAssignmentListDataSet, new string[1] { "AssignmentUidList" }, "MSP_REPORTING_GET_ASSIGNMENT_UID_LIST_FOR_TIMEPHASED_DATACHANGES", sqlParameter, sqlParameter2, sqlParameter3);
		return reportingAssignmentListDataSet;
	}

	public ReportingAssignmentBudgetDataSet GetChangedAssignmentBudgetDataPostRevision(Guid projectUid, int lastKnownRevisionCounter)
	{
		ReportingAssignmentBudgetDataSet reportingAssignmentBudgetDataSet = new ReportingAssignmentBudgetDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LastKnownRevisionCounter", lastKnownRevisionCounter, SqlDbType.Int, ParameterDirection.Input);
		reportingAssignmentBudgetDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingAssignmentBudgetDataSet, new string[1] { "AssignmentData" }, "MSP_REPORTING_GET_CHANGED_ASSIGNMENT_BUDGET_DATA_POST_REVISION_COUNTER", sqlParameter, sqlParameter2);
		return reportingAssignmentBudgetDataSet;
	}

	public ReportingBaselineDeletedDataSet GetDeletedAssignmentBaselineDataPostRevision(Guid projectUid, int lastKnownRevisionCounter)
	{
		ReportingBaselineDeletedDataSet reportingBaselineDeletedDataSet = new ReportingBaselineDeletedDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LastKnownRevisionCounter", lastKnownRevisionCounter, SqlDbType.Int, ParameterDirection.Input);
		reportingBaselineDeletedDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingBaselineDeletedDataSet, new string[1] { "DeletedBaselineDataset" }, "MSP_REPORTING_GET_DELETED_ASSIGNMENT_BASELINE_POST_REVISION_COUNTER", sqlParameter, sqlParameter2);
		return reportingBaselineDeletedDataSet;
	}

	public ReportingAssignmentCoreBaselineDataSet GetInsertedAssignmentBaselineDataPostRevision2(Guid projectUid, int lastKnownRevisionCounter)
	{
		ReportingAssignmentCoreBaselineDataSet reportingAssignmentCoreBaselineDataSet = new ReportingAssignmentCoreBaselineDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LastKnownRevisionCounter", lastKnownRevisionCounter, SqlDbType.Int, ParameterDirection.Input);
		reportingAssignmentCoreBaselineDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingAssignmentCoreBaselineDataSet, new string[1] { "AssignmentBaselineData" }, "MSP_REPORTING_GET_INSERTED_ASSIGNMENT_BASELINE_DATA_POST_REVISION_COUNTER2", sqlParameter, sqlParameter2);
		return reportingAssignmentCoreBaselineDataSet;
	}

	public ReportingAssignmentCoreDataSet GetInsertedAssignmentDataPostRevision(Guid projectUid, int lastKnownRevisionCounter)
	{
		ReportingAssignmentCoreDataSet reportingAssignmentCoreDataSet = new ReportingAssignmentCoreDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LastKnownRevisionCounter", lastKnownRevisionCounter, SqlDbType.Int, ParameterDirection.Input);
		reportingAssignmentCoreDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingAssignmentCoreDataSet, new string[1] { "AssignmentData" }, "MSP_REPORTING_GET_INSERTED_ASSIGNMENT_DATA_POST_REVISION_COUNTER", sqlParameter, sqlParameter2);
		return reportingAssignmentCoreDataSet;
	}

	public ReportingAssignmentCoreBaselineDataSet GetUpdatedAssignmentBaselineDataPostRevision2(Guid projectUid, int lastKnownRevisionCounter)
	{
		ReportingAssignmentCoreBaselineDataSet reportingAssignmentCoreBaselineDataSet = new ReportingAssignmentCoreBaselineDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LastKnownRevisionCounter", lastKnownRevisionCounter, SqlDbType.Int, ParameterDirection.Input);
		reportingAssignmentCoreBaselineDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingAssignmentCoreBaselineDataSet, new string[1] { "AssignmentBaselineData" }, "MSP_REPORTING_GET_UPDATED_ASSIGNMENT_BASELINE_DATA_POST_REVISION_COUNTER2", sqlParameter, sqlParameter2);
		return reportingAssignmentCoreBaselineDataSet;
	}

	public ReportingAssignmentCoreBudgetBaselineDataSet GetChangedAssignmentBudgetBaselineDataPostRevision(Guid projectUid, int lastKnownRevisionCounter)
	{
		ReportingAssignmentCoreBudgetBaselineDataSet reportingAssignmentCoreBudgetBaselineDataSet = new ReportingAssignmentCoreBudgetBaselineDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LastKnownRevisionCounter", lastKnownRevisionCounter, SqlDbType.Int, ParameterDirection.Input);
		reportingAssignmentCoreBudgetBaselineDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingAssignmentCoreBudgetBaselineDataSet, new string[1] { "AssignmentCoreBudgetBaselineData" }, "MSP_REPORTING_GET_UPDATED_ASSIGNMENT_BUDGET_BASELINE_DATA_POST_REVISION_COUNTER", sqlParameter, sqlParameter2);
		return reportingAssignmentCoreBudgetBaselineDataSet;
	}

	public ReportingAssignmentCoreDataSet GetUpdatedAssignmentDataPostRevision(Guid projectUid, int lastKnownRevisionCounter)
	{
		ReportingAssignmentCoreDataSet reportingAssignmentCoreDataSet = new ReportingAssignmentCoreDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LastKnownRevisionCounter", lastKnownRevisionCounter, SqlDbType.Int, ParameterDirection.Input);
		reportingAssignmentCoreDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingAssignmentCoreDataSet, new string[1] { "AssignmentData" }, "MSP_REPORTING_GET_UPDATED_ASSIGNMENT_DATA_POST_REVISION_COUNTER", sqlParameter, sqlParameter2);
		return reportingAssignmentCoreDataSet;
	}

	public ReportingAssignmentDataSet GetTimesheetProjectAssignmentData()
	{
		ReportingAssignmentDataSet reportingAssignmentDataSet = new ReportingAssignmentDataSet();
		reportingAssignmentDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingAssignmentDataSet, new string[1] { "AssignmentData" }, "MSP_ReportingGetTimesheetProjectAssignmentData");
		return reportingAssignmentDataSet;
	}

	public ReportingAssignmentTimephasedDataSet GetTimesheetProjectAssignmentTimephasedData()
	{
		ReportingAssignmentTimephasedDataSet reportingAssignmentTimephasedDataSet = new GetTimesheetProjectAssignmentTimephasedDataReportingAssignmentTimephasedDataSet();
		reportingAssignmentTimephasedDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingAssignmentTimephasedDataSet, new string[1] { "AssignmentTimephasedData" }, "MSP_ReportingGetTimesheetProjectAssignmentTimephasedData");
		return reportingAssignmentTimephasedDataSet;
	}

	public DataSet CheckOutSummaryResourceAssignments(Guid[] arrayToCheckOut, bool checkOnly)
	{
		return ExecuteStoredProcedureDataSet("MSP_Checkout_SummaryResourceAssignments", DAL.SubDal.CreateStoredProcedureParameter("@user_res_uid", _dal.Context.ResId, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@uid_list", PSDBUtility.GuidArrayToCommaDelimitedString(arrayToCheckOut), DbType.AnsiString, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@item_count", arrayToCheckOut.Length, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@current_date", DateTime.UtcNow, DbType.DateTime, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@check_only", checkOnly, DbType.Boolean, ParameterDirection.Input));
	}

	public DataSet CheckInSummaryResourceAssignments(Guid[] arrayToCheckIn, Guid spuid, bool force)
	{
		return ExecuteStoredProcedureDataSet("MSP_Checkin_SummaryResourceAssignments", DAL.SubDal.CreateStoredProcedureParameter("@user_res_uid", spuid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@uid_list", PSDBUtility.GuidArrayToCommaDelimitedString(arrayToCheckIn), DbType.AnsiString, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@item_count", arrayToCheckIn.Length, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@force", force, DbType.Boolean, ParameterDirection.Input));
	}

	public DataSet CheckInSummaryResourceAssignments(Guid[] arrayToCheckIn, bool force)
	{
		return CheckInSummaryResourceAssignments(arrayToCheckIn, _dal.Context.ResId, force);
	}

	public DataSet VerifyCheckedOutSummaryResourceAssignments(Guid[] arrayToVerify)
	{
		return ExecuteStoredProcedureDataSet("MSP_VerifyCheckedOut_SummaryResourceAssignments", DAL.SubDal.CreateStoredProcedureParameter("@user_res_uid", _dal.Context.ResId, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@uid_list", PSDBUtility.GuidArrayToCommaDelimitedString(arrayToVerify), DbType.AnsiString, ParameterDirection.Input));
	}

	public void UpdateAssignment(DataTable table)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@added", AssignmentDataTableRecords(table, DataRowState.Added), "TVP_Assignment_Data");
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@updated", AssignmentDataTableRecords(table, DataRowState.Modified), "TVP_Assignment_Data");
		SqlParameter sqlParameter3 = CreateStoredProcedureTableParameter("@deleted", AssignmentKeyTableRecords(table, DataRowState.Deleted), "TVP_Assignment_Keys");
		ExecuteStoredProcedureNoResult("MSP_UpdateTable_Assignment", sqlParameter, sqlParameter2, sqlParameter3);
	}

	private IEnumerable<SqlDataRecord> AssignmentDataTableRecords(DataTable table, DataRowState rowState)
	{
		return DataTableToSqlDataRecords(table, rowState, new SqlMetaData("ASSN_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("PROJ_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("TASK_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("RES_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("RESERVED_DATA", SqlDbType.Char, 1L), new SqlMetaData("ASSN_ENTSUMPROJID", SqlDbType.Int), new SqlMetaData("ASSN_ACT_FINISH", SqlDbType.DateTime), new SqlMetaData("ASSN_ACT_START", SqlDbType.DateTime), new SqlMetaData("ASSN_ACWP", SqlDbType.Decimal, 25, 6), new SqlMetaData("ASSN_BCWP", SqlDbType.Decimal, 25, 6), new SqlMetaData("ASSN_BCWS", SqlDbType.Decimal, 25, 6), new SqlMetaData("ASSN_RES_TYPE", SqlDbType.Bit), new SqlMetaData("ASSN_IS_OVERALLOCATED", SqlDbType.Bit), new SqlMetaData("ASSN_WORK_CONTOUR", SqlDbType.SmallInt), new SqlMetaData("ASSN_START_VAR", SqlDbType.Int), new SqlMetaData("ASSN_FINISH_VAR", SqlDbType.Int), new SqlMetaData("ASSN_UPDATE_NEEDED", SqlDbType.Bit), new SqlMetaData("ASSN_HAS_LINKED_FIELDS", SqlDbType.Bit), new SqlMetaData("ASSN_IS_CONFIRMED", SqlDbType.Bit), new SqlMetaData("ASSN_RESPONSE_PENDING", SqlDbType.Bit), new SqlMetaData("ASSN_HAS_NOTES", SqlDbType.Bit), new SqlMetaData("ASSN_TEAM_STATUS_PENDING", SqlDbType.Bit), new SqlMetaData("ASSN_START_DATE", SqlDbType.DateTime), new SqlMetaData("ASSN_FINISH_DATE", SqlDbType.DateTime), new SqlMetaData("ASSN_DELAY", SqlDbType.Int), new SqlMetaData("ASSN_DELAY_FMT", SqlDbType.SmallInt), new SqlMetaData("ASSN_LEVELING_DELAY", SqlDbType.Int), new SqlMetaData("ASSN_COST_RATE_TABLE", SqlDbType.SmallInt), new SqlMetaData("ASSN_MATERIAL_RATE_FMT", SqlDbType.SmallInt), new SqlMetaData("ASSN_UNITS", SqlDbType.Decimal, 25, 6), new SqlMetaData("ASSN_WORK", SqlDbType.Decimal, 25, 6), new SqlMetaData("ASSN_ACT_WORK", SqlDbType.Decimal, 25, 6), new SqlMetaData("ASSN_REG_WORK", SqlDbType.Decimal, 25, 6), new SqlMetaData("ASSN_REM_WORK", SqlDbType.Decimal, 25, 6), new SqlMetaData("ASSN_COST", SqlDbType.Decimal, 25, 6), new SqlMetaData("ASSN_ACT_COST", SqlDbType.Decimal, 25, 6), new SqlMetaData("ASSN_REM_COST", SqlDbType.Decimal, 25, 6), new SqlMetaData("ASSN_OVT_WORK", SqlDbType.Decimal, 25, 6), new SqlMetaData("ASSN_ACT_OVT_WORK", SqlDbType.Decimal, 25, 6), new SqlMetaData("ASSN_REM_OVT_WORK", SqlDbType.Decimal, 25, 6), new SqlMetaData("ASSN_ACT_OVT_COST", SqlDbType.Decimal, 25, 6), new SqlMetaData("ASSN_REM_OVT_COST", SqlDbType.Decimal, 25, 6), new SqlMetaData("ASSN_RTF_NOTES", SqlDbType.VarBinary, -1L), new SqlMetaData("ASSN_BOOKING_TYPE", SqlDbType.SmallInt), new SqlMetaData("ASSN_PARENT_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("WASSN_REMOVED_BY_RES", SqlDbType.TinyInt), new SqlMetaData("TASK_NAME", SqlDbType.NVarChar, 255L), new SqlMetaData("WRES_UID_MANAGER", SqlDbType.UniqueIdentifier), new SqlMetaData("ASSN_LAST_WORK", SqlDbType.Decimal, 25, 6), new SqlMetaData("WASSN_COMMENTS", SqlDbType.NVarChar, -1L), new SqlMetaData("WASSN_HISTORY_NOTES", SqlDbType.NVarChar, -1L), new SqlMetaData("WASSN_NOTE_STATUS", SqlDbType.Int), new SqlMetaData("TASK_IS_SUMMARY", SqlDbType.Bit), new SqlMetaData("WASSN_IS_CONFIRMED", SqlDbType.Bit), new SqlMetaData("WASSN_MGR_UPDATED", SqlDbType.Bit), new SqlMetaData("WASSN_LOCKDOWN_BY_MANAGER", SqlDbType.Bit), new SqlMetaData("WASSN_CREATED_BY_RES_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("WASSN_CURRENT_TRACKING_MODE", SqlDbType.Int), new SqlMetaData("WASSN_UPDATE_TRACKING_MODE", SqlDbType.Int), new SqlMetaData("WASSN_SEND_UPDATE_NEEDED", SqlDbType.Bit), new SqlMetaData("WASSN_DELETED_IN_PROJ", SqlDbType.Bit), new SqlMetaData("WASSN_RESOURCE_UPDATE", SqlDbType.Bit), new SqlMetaData("WASSN_REQUEST_UPDATE", SqlDbType.Bit), new SqlMetaData("WASSN_UPDATES_ACCEPTED", SqlDbType.Bit), new SqlMetaData("WASSN_ACTUALS_PENDING", SqlDbType.TinyInt), new SqlMetaData("WASSN_DELEG_PENDING", SqlDbType.Bit), new SqlMetaData("WASSN_IS_DELEGATED", SqlDbType.Bit), new SqlMetaData("WASSN_IS_NEW_ASSN", SqlDbType.Bit), new SqlMetaData("WASSN_UPDATE_STATUS", SqlDbType.Int), new SqlMetaData("WASSN_LAST_DELEG_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("ASSN_PCT_WORK_COMPLETE", SqlDbType.SmallInt), new SqlMetaData("WASSN_SEND_UPDATE_DATE", SqlDbType.DateTime), new SqlMetaData("WASSN_SUMMARY_PROGRESS", SqlDbType.DateTime), new SqlMetaData("WRES_TEAM_LEAD_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("WNWRK_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("WNWORK_ENTRY_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("RES_UID_OWNER", SqlDbType.UniqueIdentifier), new SqlMetaData("WASSN_ASSIGNED_TO_EXISTING", SqlDbType.TinyInt), new SqlMetaData("RESERVED_DATA1", SqlDbType.Int), new SqlMetaData("RESERVED_DATA2", SqlDbType.Int), new SqlMetaData("RESERVED_DATA3", SqlDbType.Int), new SqlMetaData("ASSN_BINARY_DATA", SqlDbType.VarBinary, -1L), new SqlMetaData("ASSN_CONTOUR_DATA", SqlDbType.VarBinary, -1L), new SqlMetaData("ASSN_TD_MOD_DATE", SqlDbType.DateTime), new SqlMetaData("ASSN_TD_MOD_COUNTER", SqlDbType.Int), new SqlMetaData("ASSN_OVT_COST", SqlDbType.Decimal, 25, 6), new SqlMetaData("ASSN_RESUME_DATE", SqlDbType.DateTime), new SqlMetaData("ASSN_STOP_DATE", SqlDbType.DateTime), new SqlMetaData("ASSN_IS_PUBLISHED", SqlDbType.Bit), new SqlMetaData("ASSN_DEMAND_REQ", SqlDbType.TinyInt), new SqlMetaData("ASSN_COST_IS_VALID", SqlDbType.Bit), new SqlMetaData("ASSN_COST_IS_EDITED", SqlDbType.Bit), new SqlMetaData("ASSN_OTHER_TYPE", SqlDbType.TinyInt), new SqlMetaData("WASSN_UPDATE_CONFLICT", SqlDbType.Bit), new SqlMetaData("DELETED_FLAG", SqlDbType.Bit), new SqlMetaData("ASSN_CV", SqlDbType.Decimal, 25, 6), new SqlMetaData("ASSN_HYPERLINK_FRIENDLY_NAME", SqlDbType.NVarChar, 255L), new SqlMetaData("ASSN_HYPERLINK_ADDRESS", SqlDbType.NVarChar, 255L), new SqlMetaData("ASSN_HYPERLINK_SUB_ADDRESS", SqlDbType.NVarChar, 255L), new SqlMetaData("ASSN_NOTES", SqlDbType.NVarChar, 255L), new SqlMetaData("ASSN_VAC", SqlDbType.Decimal, 25, 6), new SqlMetaData("ASSN_SV", SqlDbType.Decimal, 25, 6), new SqlMetaData("ASSN_WORK_VAR", SqlDbType.Decimal, 25, 6), new SqlMetaData("ASSN_COST_VAR", SqlDbType.Decimal, 25, 6), new SqlMetaData("ASSN_BUDGET_WORK", SqlDbType.Decimal, 25, 6), new SqlMetaData("ASSN_BUDGET_COST", SqlDbType.Decimal, 25, 6), new SqlMetaData("ASSN_TASK_MANAGEMENT_FLAGS", SqlDbType.Int), new SqlMetaData("ASSN_SYS_IGNORE_RES_CAL", SqlDbType.Bit), new SqlMetaData("CREATED_DATE", SqlDbType.DateTime), new SqlMetaData("MOD_DATE", SqlDbType.DateTime), new SqlMetaData("ASSN_TRANS_ACTION_ENUM", SqlDbType.TinyInt), new SqlMetaData("CREATED_REV_COUNTER", SqlDbType.Int), new SqlMetaData("MOD_REV_COUNTER", SqlDbType.Int), new SqlMetaData("ASSN_WINPROJ_UNIQUE_ID", SqlDbType.Int));
	}

	private IEnumerable<SqlDataRecord> AssignmentKeyTableRecords(DataTable table, DataRowState rowState)
	{
		return DataTableToSqlDataRecords(table, rowState, new SqlMetaData("ASSN_UID", SqlDbType.UniqueIdentifier));
	}
}
