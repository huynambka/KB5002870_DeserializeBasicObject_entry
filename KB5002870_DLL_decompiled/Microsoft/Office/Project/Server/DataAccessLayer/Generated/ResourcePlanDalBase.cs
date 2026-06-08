using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.Serialization;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SqlServer.Server;

namespace Microsoft.Office.Project.Server.DataAccessLayer.Generated;

internal abstract class ResourcePlanDalBase : DAL.SubDal
{
	[Serializable]
	private class ReadResourcePlanResourcePlanDataSet : ResourcePlanDataSet, ISerializable
	{
		public ReadResourcePlanResourcePlanDataSet()
		{
			DataColumnCollection columns = base.PlanResources.Columns;
			columns.Remove("ASSN_START_DATE");
			columns.Remove("ASSN_FINISH_DATE");
			columns.Remove("ASSN_WORK");
			columns.Remove("RES_REQUIRES_ENGAGEMENTS");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ResourcePlanDataSet));
			base.GetObjectData(info, context);
		}
	}

	internal ResourcePlanDalBase(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
	}

	public void DeleteResourcePlanAssignments(Guid projUid, string assnUids, DateTime deletedDate, int deletedRevCounter)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@assn_uids", assnUids, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@DELETED_DATE", deletedDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@DELETED_REV_COUNTER", deletedRevCounter, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DATAEDIT_DELETE_RESOURCE_PLAN_ASSIGNMENTS", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
	}

	public ResourcePlanDataSet ReadResourcePlan(Guid projUid, ISet<Guid> resUids, Guid userUid, Guid permUid)
	{
		ResourcePlanDataSet resourcePlanDataSet = new ReadResourcePlanResourcePlanDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@proj_uid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@res_uids", DAL.SubDal.IEnumerableToSqlDataRecords(resUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@user_uid", userUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@perm_uid", permUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		resourcePlanDataSet.EnforceConstraints = false;
		FillTypedDataSet(resourcePlanDataSet, new string[2] { "PlanResources", "PlanAssignmentCustomFields" }, "MSP_ReadResourcePlan_2", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
		return resourcePlanDataSet;
	}

	public ReportingAssignmentListDataSet GetResourcePlanUIDListForTPDataChangesPostRevision(Guid projectUid, int lastKnownRevisionCounter)
	{
		ReportingAssignmentListDataSet reportingAssignmentListDataSet = new ReportingAssignmentListDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LastKnownRevisionCounter", lastKnownRevisionCounter, SqlDbType.Int, ParameterDirection.Input);
		reportingAssignmentListDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingAssignmentListDataSet, new string[1] { "AssignmentUidList" }, "MSP_REPORTING_GET_ASSIGNMENT_RESOURCE_PLAN_UID_LIST_FOR_TIMEPHASED_DATACHANGES", sqlParameter, sqlParameter2);
		return reportingAssignmentListDataSet;
	}

	public ReportingAssignmentResourcePlanDataSet GetInsertedResourcePlanDataPostRevision(Guid projectUid, int lastKnownRevisionCounter)
	{
		ReportingAssignmentResourcePlanDataSet reportingAssignmentResourcePlanDataSet = new ReportingAssignmentResourcePlanDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LastKnownRevisionCounter", lastKnownRevisionCounter, SqlDbType.Int, ParameterDirection.Input);
		reportingAssignmentResourcePlanDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingAssignmentResourcePlanDataSet, new string[1] { "AssignmentData" }, "MSP_REPORTING_GET_INSERTED_RESOURCE_PLAN_ASSIGNMENT_DATA_POST_REVISION_COUNTER", sqlParameter, sqlParameter2);
		return reportingAssignmentResourcePlanDataSet;
	}

	public ReportingCustomFieldCodeDataSet GetResourcePlanCF_CODEValues(Guid projectUid, int lastKnownRevisionCounter)
	{
		ReportingCustomFieldCodeDataSet reportingCustomFieldCodeDataSet = new ReportingCustomFieldCodeDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LastKnownRevisionCounter", lastKnownRevisionCounter, SqlDbType.Int, ParameterDirection.Input);
		reportingCustomFieldCodeDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingCustomFieldCodeDataSet, new string[1] { "CustomFieldCodeData" }, "MSP_REPORTING_GET_RESOURCE_PLAN_CF_CODE_VALUES_CHANGED_POST_REVISION_COUNTER", sqlParameter, sqlParameter2);
		return reportingCustomFieldCodeDataSet;
	}

	public ReportingCustomFieldDateTimeDataSet GetResourcePlanCF_DATEValues(Guid projectUid, int lastKnownRevisionCounter)
	{
		ReportingCustomFieldDateTimeDataSet reportingCustomFieldDateTimeDataSet = new ReportingCustomFieldDateTimeDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LastKnownRevisionCounter", lastKnownRevisionCounter, SqlDbType.Int, ParameterDirection.Input);
		reportingCustomFieldDateTimeDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingCustomFieldDateTimeDataSet, new string[1] { "CustomFieldDateTimeData" }, "MSP_REPORTING_GET_RESOURCE_PLAN_CF_DATE_VALUES_CHANGED_POST_REVISION_COUNTER", sqlParameter, sqlParameter2);
		return reportingCustomFieldDateTimeDataSet;
	}

	public ReportingCustomFieldDecimalDataSet GetResourcePlanCF_DURATIONValues(Guid projectUid, int lastKnownRevisionCounter)
	{
		ReportingCustomFieldDecimalDataSet reportingCustomFieldDecimalDataSet = new ReportingCustomFieldDecimalDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LastKnownRevisionCounter", lastKnownRevisionCounter, SqlDbType.Int, ParameterDirection.Input);
		reportingCustomFieldDecimalDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingCustomFieldDecimalDataSet, new string[1] { "CustomFieldDecimalData" }, "MSP_REPORTING_GET_RESOURCE_PLAN_CF_DURATION_VALUES_CHANGED_POST_REVISION_COUNTER", sqlParameter, sqlParameter2);
		return reportingCustomFieldDecimalDataSet;
	}

	public ReportingCustomFieldBooleanDataSet GetResourcePlanCF_FLAGValues(Guid projectUid, int lastKnownRevisionCounter)
	{
		ReportingCustomFieldBooleanDataSet reportingCustomFieldBooleanDataSet = new ReportingCustomFieldBooleanDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LastKnownRevisionCounter", lastKnownRevisionCounter, SqlDbType.Int, ParameterDirection.Input);
		reportingCustomFieldBooleanDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingCustomFieldBooleanDataSet, new string[1] { "CustomFieldBooleanData" }, "MSP_REPORTING_GET_RESOURCE_PLAN_CF_FLAG_VALUES_CHANGED_POST_REVISION_COUNTER", sqlParameter, sqlParameter2);
		return reportingCustomFieldBooleanDataSet;
	}

	public ReportingCustomFieldDecimalDataSet GetResourcePlanCF_NUMBERValues(Guid projectUid, int lastKnownRevisionCounter)
	{
		ReportingCustomFieldDecimalDataSet reportingCustomFieldDecimalDataSet = new ReportingCustomFieldDecimalDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LastKnownRevisionCounter", lastKnownRevisionCounter, SqlDbType.Int, ParameterDirection.Input);
		reportingCustomFieldDecimalDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingCustomFieldDecimalDataSet, new string[1] { "CustomFieldDecimalData" }, "MSP_REPORTING_GET_RESOURCE_PLAN_CF_NUMBER_VALUES_CHANGED_POST_REVISION_COUNTER", sqlParameter, sqlParameter2);
		return reportingCustomFieldDecimalDataSet;
	}

	public ReportingCustomFieldStringDataSet GetResourcePlanCF_TEXTValues(Guid projectUid, int lastKnownRevisionCounter)
	{
		ReportingCustomFieldStringDataSet reportingCustomFieldStringDataSet = new ReportingCustomFieldStringDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LastKnownRevisionCounter", lastKnownRevisionCounter, SqlDbType.Int, ParameterDirection.Input);
		reportingCustomFieldStringDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingCustomFieldStringDataSet, new string[1] { "CustomFieldStringData" }, "MSP_REPORTING_GET_RESOURCE_PLAN_CF_TEXT_VALUES_CHANGED_POST_REVISION_COUNTER", sqlParameter, sqlParameter2);
		return reportingCustomFieldStringDataSet;
	}

	public ReportingCustomFieldValueDeleteDataSet GetResourcePlanCF_ValueDeleted(Guid projectUid, int lastKnownRevisionCounter)
	{
		ReportingCustomFieldValueDeleteDataSet reportingCustomFieldValueDeleteDataSet = new ReportingCustomFieldValueDeleteDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LastKnownRevisionCounter", lastKnownRevisionCounter, SqlDbType.Int, ParameterDirection.Input);
		reportingCustomFieldValueDeleteDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingCustomFieldValueDeleteDataSet, new string[1] { "CustomFieldDeletedData" }, "MSP_REPORTING_GET_RESOURCE_PLAN_CF_VALUES_DELETED_POST_REVISION_COUNTER", sqlParameter, sqlParameter2);
		return reportingCustomFieldValueDeleteDataSet;
	}

	public ReportingAssignmentResourcePlanDataSet GetUpdatedResourcePlanDataPostRevision(Guid projectUid, int lastKnownRevisionCounter)
	{
		ReportingAssignmentResourcePlanDataSet reportingAssignmentResourcePlanDataSet = new ReportingAssignmentResourcePlanDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LastKnownRevisionCounter", lastKnownRevisionCounter, SqlDbType.Int, ParameterDirection.Input);
		reportingAssignmentResourcePlanDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingAssignmentResourcePlanDataSet, new string[1] { "AssignmentData" }, "MSP_REPORTING_GET_UPDATED_RESOURCE_PLAN_ASSIGNMENT_DATA_POST_REVISION_COUNTER", sqlParameter, sqlParameter2);
		return reportingAssignmentResourcePlanDataSet;
	}

	public DataSet ReadResourcePlanProjectIdsByResource(Guid resUid, DateTime startDate, DateTime endDate)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@RES_UID", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@StartDate", startDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@EndDate", endDate, SqlDbType.DateTime, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_RESOURCE_PLAN_ReadResourcePlanProjectIdsByResource", sqlParameter, sqlParameter2, sqlParameter3);
		return dataSet;
	}

	public DataSet ReadResourceValidationDataByUIDList(Guid projUid, string resUids)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@res_uids", resUids, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_RESOURCE_PLAN_ReadResourceValidationDataByUIDList", sqlParameter, sqlParameter2);
		return dataSet;
	}

	public void DeleteResourcePlan(Guid projUid, DateTime deletedDate, int deletedRevCounter)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@DELETED_DATE", deletedDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@DELETED_REV_COUNTER", deletedRevCounter, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_RESOURCE_PLANS_DeletePlan", sqlParameter, sqlParameter2, sqlParameter3);
	}

	public DataSet CheckOutResourcePlans(Guid[] arrayToCheckOut, bool checkOnly)
	{
		return ExecuteStoredProcedureDataSet("MSP_Checkout_ResourcePlans", DAL.SubDal.CreateStoredProcedureParameter("@user_res_uid", _dal.Context.ResId, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@uid_list", PSDBUtility.GuidArrayToCommaDelimitedString(arrayToCheckOut), DbType.AnsiString, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@item_count", arrayToCheckOut.Length, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@current_date", DateTime.UtcNow, DbType.DateTime, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@check_only", checkOnly, DbType.Boolean, ParameterDirection.Input));
	}

	public DataSet CheckInResourcePlans(Guid[] arrayToCheckIn, Guid spuid, bool force)
	{
		return ExecuteStoredProcedureDataSet("MSP_Checkin_ResourcePlans", DAL.SubDal.CreateStoredProcedureParameter("@user_res_uid", spuid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@uid_list", PSDBUtility.GuidArrayToCommaDelimitedString(arrayToCheckIn), DbType.AnsiString, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@item_count", arrayToCheckIn.Length, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@force", force, DbType.Boolean, ParameterDirection.Input));
	}

	public DataSet CheckInResourcePlans(Guid[] arrayToCheckIn, bool force)
	{
		return CheckInResourcePlans(arrayToCheckIn, _dal.Context.ResId, force);
	}

	public DataSet VerifyCheckedOutResourcePlans(Guid[] arrayToVerify)
	{
		return ExecuteStoredProcedureDataSet("MSP_VerifyCheckedOut_ResourcePlans", DAL.SubDal.CreateStoredProcedureParameter("@user_res_uid", _dal.Context.ResId, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@uid_list", PSDBUtility.GuidArrayToCommaDelimitedString(arrayToVerify), DbType.AnsiString, ParameterDirection.Input));
	}
}
