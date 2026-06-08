using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.Serialization;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SqlServer.Server;

namespace Microsoft.Office.Project.Server.DataAccessLayer.Generated;

internal abstract class StatusingDalBase : DAL.SubDal
{
	protected class IncrementalAssignmentUdtRecord
	{
		internal Guid AssignmentUID;

		internal int LastProjectRevision;

		internal int LastStatusRevision;

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<IncrementalAssignmentUdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("AssignmentUID", SqlDbType.UniqueIdentifier), new SqlMetaData("LastProjectRevision", SqlDbType.Int), new SqlMetaData("LastStatusRevision", SqlDbType.Int));
			foreach (IncrementalAssignmentUdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.AssignmentUID, udtRecord.LastProjectRevision, udtRecord.LastStatusRevision);
				yield return sqlRecord;
			}
		}
	}

	[Serializable]
	private class ReadAllStatusApprovalsForManagerStatusApprovalDataSet : StatusApprovalDataSet, ISerializable
	{
		public ReadAllStatusApprovalsForManagerStatusApprovalDataSet()
		{
			DataColumnCollection columns = base.StatusApprovals.Columns;
			columns.Remove("IS_PUBLISHED");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(StatusApprovalDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadAllStatusApprovalsForManagerNoTasksStatusApprovalDataSet : StatusApprovalDataSet, ISerializable
	{
		public ReadAllStatusApprovalsForManagerNoTasksStatusApprovalDataSet()
		{
			DataColumnCollection columns = base.StatusApprovals.Columns;
			columns.Remove("RES_TYPE");
			columns.Remove("IS_PUBLISHED");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(StatusApprovalDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadStatusApprovalHistoryStatusApprovalDataSet : StatusApprovalDataSet, ISerializable
	{
		public ReadStatusApprovalHistoryStatusApprovalDataSet()
		{
			DataColumnCollection columns = base.StatusApprovals.Columns;
			columns.Remove("RES_NAME_OWNER");
			columns.Remove("RES_TYPE");
			columns.Remove("ASSN_ERROR_TOOLTIP");
			columns.Remove("ASSN_TRANS_COMMENT");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(StatusApprovalDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadTransactionsStatusTransactionDataSet : StatusTransactionDataSet, ISerializable
	{
		public ReadTransactionsStatusTransactionDataSet()
		{
			DataColumnCollection columns = base.StatusTransactions.Columns;
			columns.Remove("ASSN_TRANS_COMMENT");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(StatusTransactionDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadTimePhasedDataForAssignmentsStatusingPageLoadDataSet : StatusingPageLoadDataSet, ISerializable
	{
		public ReadTimePhasedDataForAssignmentsStatusingPageLoadDataSet()
		{
			DataColumnCollection columns = base.Assignments.Columns;
			columns.Remove("ASSN_IS_CONFIRMED1");
			DataColumnCollection columns2 = base.Tasks.Columns;
			columns2.Remove("TASK_HIERARCHY");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(StatusingPageLoadDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadTimePhasedDataForAssignments_Optimized_ObsoleteStatusingPageLoadDataSet : StatusingPageLoadDataSet, ISerializable
	{
		public ReadTimePhasedDataForAssignments_Optimized_ObsoleteStatusingPageLoadDataSet()
		{
			DataColumnCollection columns = base.Assignments.Columns;
			columns.Remove("ASSN_IS_CONFIRMED1");
			DataColumnCollection columns2 = base.Tasks.Columns;
			columns2.Remove("TASK_HIERARCHY");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(StatusingPageLoadDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadTimePhasedDataForAssignments_OptimizedWithNoLocksStatusingPageLoadDataSet : StatusingPageLoadDataSet, ISerializable
	{
		public ReadTimePhasedDataForAssignments_OptimizedWithNoLocksStatusingPageLoadDataSet()
		{
			DataColumnCollection columns = base.Assignments.Columns;
			columns.Remove("ASSN_IS_CONFIRMED1");
			DataColumnCollection columns2 = base.Tasks.Columns;
			columns2.Remove("TASK_HIERARCHY");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(StatusingPageLoadDataSet));
			base.GetObjectData(info, context);
		}
	}

	internal StatusingDalBase(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
	}

	public void DeleteExchangeSubscriptions(Guid resourceUid, ISet<string> subscriptionIds)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resourceUid", resourceUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@subscriptionIds", DAL.SubDal.IEnumerableToSqlDataRecords(subscriptionIds, new SqlMetaData("Item", SqlDbType.NVarChar, -1L)), "UniqueStringArray");
		ExecuteStoredProcedureNoResult("MSP_ExchangeSync_DeleteExchangeSubscriptions", sqlParameter, sqlParameter2);
	}

	public ExchangeProfileDataSet ReadResourcesForExchangeCalOofSync()
	{
		ExchangeProfileDataSet exchangeProfileDataSet = new ExchangeProfileDataSet();
		exchangeProfileDataSet.EnforceConstraints = false;
		FillTypedDataSet(exchangeProfileDataSet, new string[1] { "Profile" }, "MSP_ExchangeSync_GetResourcesForCalendarOofSyncing");
		return exchangeProfileDataSet;
	}

	public ExchangePullTasksDataSet ReadUserTasksForExchangePullByEwsId(ISet<string> ewsIds)
	{
		ExchangePullTasksDataSet exchangePullTasksDataSet = new ExchangePullTasksDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@ewsIds", DAL.SubDal.IEnumerableToSqlDataRecords(ewsIds, new SqlMetaData("Item", SqlDbType.NVarChar, -1L)), "UniqueStringArray");
		exchangePullTasksDataSet.EnforceConstraints = false;
		FillTypedDataSet(exchangePullTasksDataSet, new string[1] { "PullTasks" }, "MSP_ExchangeSync_PullTasksByEwsIds", sqlParameter);
		return exchangePullTasksDataSet;
	}

	public ExchangeSyncDataSet ReadAssignmentsByMsxFolder(ISet<string> ewsParentFolderids, string ewsSubscriptionFolderid)
	{
		ExchangeSyncDataSet exchangeSyncDataSet = new ExchangeSyncDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@ews_parent_folderids", DAL.SubDal.IEnumerableToSqlDataRecords(ewsParentFolderids, new SqlMetaData("Item", SqlDbType.NVarChar, -1L)), "UniqueStringArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@ews_subscription_folderid", ewsSubscriptionFolderid, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		exchangeSyncDataSet.EnforceConstraints = false;
		FillTypedDataSet(exchangeSyncDataSet, new string[2] { "ExchangeCache", "ExchangeSubscription" }, "MSP_ExchangeSync_ReadAssignmentsByMsxFolder", sqlParameter, sqlParameter2);
		return exchangeSyncDataSet;
	}

	public ExchangeSyncDataSet ReadUserTasksForExchangeSyncByEwsIds(ISet<string> ewsIds)
	{
		ExchangeSyncDataSet exchangeSyncDataSet = new ExchangeSyncDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@ewsIds", DAL.SubDal.IEnumerableToSqlDataRecords(ewsIds, new SqlMetaData("Item", SqlDbType.NVarChar, -1L)), "UniqueStringArray");
		exchangeSyncDataSet.EnforceConstraints = false;
		FillTypedDataSet(exchangeSyncDataSet, new string[5] { "Projects", "Assignments", "ExchangeCache", "ExchangeSubscription", "AssignmentTransactionComments" }, "MSP_ExchangeSync_ReadTasksByEwsIds", sqlParameter);
		return exchangeSyncDataSet;
	}

	public DataSet ExportAssignmentsHistoryUserDataDetails(ISet<Guid> transactionList)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@transactionList", DAL.SubDal.IEnumerableToSqlDataRecords(transactionList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		FillTypedDataSet(dataSet, new string[0], "MSP_ExportAssignmentsHistoryUserDataDetails", sqlParameter);
		dataSet.Tables[0].TableName = "Transactions";
		dataSet.Tables[1].TableName = "TransactionsComments";
		return dataSet;
	}

	public DataSet ExportAssignmentsHistoryUserDataList(Guid resUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_ExportAssignmentsHistoryUserDataList", sqlParameter);
		return dataSet;
	}

	public void DeleteSavedAssignment(Guid projUid, Guid assnUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@ASSN_UID", assnUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_STATUS_APPROVAL_DELETE_SAVED_ASSIGNMENT", sqlParameter, sqlParameter2);
	}

	public void DeleteSubmittedAssignment(Guid projUid, Guid assnUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@ASSN_UID", assnUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_STATUS_APPROVAL_DELETE_SUBMITTED_ASSIGNMENT", sqlParameter, sqlParameter2);
	}

	public DataSet ReadAllTaskBaselinesForProject(Guid projUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_STATUS_APPROVAL_READ_ALL_TASK_BASELINES_FOR_PROJECT", sqlParameter);
		return dataSet;
	}

	public DataSet ReadApprovalGridData(ISet<Guid> resUidList, ISet<Guid> projUidList, ISet<Guid> assnUidList)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@RES_UID_LIST", DAL.SubDal.IEnumerableToSqlDataRecords(resUidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@PROJ_UID_LIST", DAL.SubDal.IEnumerableToSqlDataRecords(projUidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter3 = CreateStoredProcedureTableParameter("@ASSN_UID_LIST", DAL.SubDal.IEnumerableToSqlDataRecords(assnUidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		FillTypedDataSet(dataSet, new string[0], "MSP_STATUS_APPROVAL_READ_APPROVAL_GRID_DATA", sqlParameter, sqlParameter2, sqlParameter3);
		return dataSet;
	}

	public DataSet ReadEnterpriseResourcesForApprovalGrid(ISet<Guid> resUidList)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@RES_UID_LIST", DAL.SubDal.IEnumerableToSqlDataRecords(resUidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		FillTypedDataSet(dataSet, new string[0], "MSP_STATUS_APPROVAL_READ_ENTERPRISE_RESOURCES_FOR_APPROVAL_GRID", sqlParameter);
		return dataSet;
	}

	public DataSet ReadInvalidUnprocessedDelegationsForProject(Guid projUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_STATUS_APPROVAL_READ_INVALID_UNPROCESSED_DELEGATIONS_FOR_PROJECT", sqlParameter);
		return dataSet;
	}

	public DataSet ReadTasksForApprovalGrid(ISet<Guid> taskUidList)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@TASK_UID_LIST", DAL.SubDal.IEnumerableToSqlDataRecords(taskUidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		FillTypedDataSet(dataSet, new string[0], "MSP_STATUS_APPROVAL_READ_TASKS_FOR_APPROVAL_GRID", sqlParameter);
		return dataSet;
	}

	public void UpdateSavedAssignmentsAsReadyToSubmit(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_STATUS_APPROVAL_UPDATE_SAVED_ASSIGNMENTS_AS_READY_TO_SUBMIT", sqlParameter);
	}

	public void CheckSubmittedStatusApprovals(Guid projectUid, Guid managerUid, out int submittedCount, out int inProcessCount)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@ManagerUID", managerUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@SubmittedCount", SqlDbType.Int, ParameterDirection.Output);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@InProcessCount", SqlDbType.Int, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_CheckSubmittedStatusApprovals", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
		submittedCount = (int)sqlParameter3.Value;
		inProcessCount = (int)sqlParameter4.Value;
	}

	public void ClearUpdateConflictsFromAssignmentsSaved(ISet<Guid> assnUids)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@assn_uids", DAL.SubDal.IEnumerableToSqlDataRecords(assnUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_ClearUpdateConflictsFromAssignmentsSaved", sqlParameter);
	}

	[DAL.BuildVersionClassReference(typeof(FixClearUpdateConflictsFromSavedDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public void ClearUpdateConflictsFromSaved_Obsolete(string taskUidList, string assnUidList)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@task_uid_list", taskUidList, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@assn_uid_list", assnUidList, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_ClearUpdateConflictsFromSaved", sqlParameter, sqlParameter2);
	}

	public void ClearUpdateConflictsFromSubmitted(string taskUidList, string assnUidList)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@task_uid_list", taskUidList, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@assn_uid_list", assnUidList, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_ClearUpdateConflictsFromSubmitted", sqlParameter, sqlParameter2);
	}

	public void CreateSavedTasksForProject(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@proj_uid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_CreateSavedTasksForProject", sqlParameter);
	}

	public void DeleteStatusReportsOlderThan(DateTime p0)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@p0", p0, SqlDbType.DateTime, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_DeleteSROlderThan", sqlParameter);
	}

	public void DeleteStatusApprovalHistories(string uidList, Guid managerUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@uid_list", uidList, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@manager_uid", managerUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_DeleteStatusApprovalHistories", sqlParameter, sqlParameter2);
	}

	public void DeleteStatusApprovalHistory(string uidList)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@uid_list", uidList, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_DeleteStatusApprovalHistory", sqlParameter);
	}

	public void DeleteStatusApprovalHistoryForManager(Guid managerUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@manager_uid", managerUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_DeleteStatusApprovalHistoryForManager", sqlParameter);
	}

	public void DeleteStatusingInformationForProject(string projectUidList, bool deleteSaved, bool deleteTransactions, DateTime minDeleteDate, DateTime maxDeleteDate)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJECT_UID_LIST", projectUidList, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@DELETE_SAVED", deleteSaved, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@DELETE_TRANSACTIONS", deleteTransactions, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@MIN_DELETE_DATE", minDeleteDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@MAX_DELETE_DATE", maxDeleteDate, SqlDbType.DateTime, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_DeleteStatusingInformationForProject", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5);
	}

	public void PreprocessUpdateConflicts(Guid projUid, bool isFullPublish)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@IS_FULL_PUBLISH", isFullPublish, SqlDbType.Bit, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_PreprocessUpdateConflicts", sqlParameter, sqlParameter2);
	}

	public StatusApprovalDataSet ReadAllStatusApprovalsForManager(Guid managerUid, Guid projectUid, short filterApproval, int maxDepth)
	{
		StatusApprovalDataSet statusApprovalDataSet = new ReadAllStatusApprovalsForManagerStatusApprovalDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@manager_uid", managerUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@project_uid", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@filter_approval", filterApproval, SqlDbType.SmallInt, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@max_depth", maxDepth, SqlDbType.Int, ParameterDirection.Input);
		statusApprovalDataSet.EnforceConstraints = false;
		FillTypedDataSet(statusApprovalDataSet, new string[1] { "StatusApprovals" }, "MSP_WEB_SP_QRY_ReadAllStatusApprovalsForManager", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
		return statusApprovalDataSet;
	}

	public StatusApprovalDataSet ReadAllStatusApprovalsForManagerNoTasks(Guid managerUid, Guid projectUid, short filterApproval)
	{
		StatusApprovalDataSet statusApprovalDataSet = new ReadAllStatusApprovalsForManagerNoTasksStatusApprovalDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@manager_uid", managerUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@project_uid", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@filter_approval", filterApproval, SqlDbType.SmallInt, ParameterDirection.Input);
		statusApprovalDataSet.EnforceConstraints = false;
		FillTypedDataSet(statusApprovalDataSet, new string[1] { "StatusApprovals" }, "MSP_WEB_SP_QRY_ReadAllStatusApprovalsForManagerNoTasks", sqlParameter, sqlParameter2, sqlParameter3);
		return statusApprovalDataSet;
	}

	public DataSet ReadLocalizedValuesForAssignmentCustomFields(int lcid, string mdPropUidSecondaryList, string ltStructUidList)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@LCID", lcid, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@MD_PROP_UID_SECONDARY_LIST", mdPropUidSecondaryList, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@LT_STRUCT_UID_LIST", ltStructUidList, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_ReadLocalizedValuesForAssignmentCustomFields", sqlParameter, sqlParameter2, sqlParameter3);
		return dataSet;
	}

	public StatusApprovalDataSet ReadStatusApprovalHistory(Guid projectUid, Guid managerUid, short assnTransStateEnum1, short assnTransStateEnum2, bool managerOnly, DateTime? startDate, DateTime? endDate)
	{
		StatusApprovalDataSet statusApprovalDataSet = new ReadStatusApprovalHistoryStatusApprovalDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@project_uid", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@manager_uid", managerUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@assn_trans_state_enum1", assnTransStateEnum1, SqlDbType.SmallInt, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@assn_trans_state_enum2", assnTransStateEnum2, SqlDbType.SmallInt, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@manager_only", managerOnly, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@startDate", startDate.HasValue ? ((object)startDate.Value) : DBNull.Value, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter7 = DAL.SubDal.CreateStoredProcedureParameter("@endDate", endDate.HasValue ? ((object)endDate.Value) : DBNull.Value, SqlDbType.DateTime, ParameterDirection.Input);
		statusApprovalDataSet.EnforceConstraints = false;
		FillTypedDataSet(statusApprovalDataSet, new string[1] { "StatusApprovals" }, "MSP_WEB_SP_QRY_ReadStatusApprovalHistory", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6, sqlParameter7);
		return statusApprovalDataSet;
	}

	public StatusProgressRequestDataSet ReadStatusProgressRequest(Guid managerUid, string assnUidList)
	{
		StatusProgressRequestDataSet statusProgressRequestDataSet = new StatusProgressRequestDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@manager_uid", managerUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@assn_uid_list", assnUidList, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		statusProgressRequestDataSet.EnforceConstraints = false;
		FillTypedDataSet(statusProgressRequestDataSet, new string[2] { "Manager", "Assignments" }, "MSP_WEB_SP_QRY_ReadStatusProgressRequest", sqlParameter, sqlParameter2);
		return statusProgressRequestDataSet;
	}

	public StatusTransactionDataSet ReadTransaction(Guid assnTransUid)
	{
		StatusTransactionDataSet statusTransactionDataSet = new StatusTransactionDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@assn_trans_uid", assnTransUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		statusTransactionDataSet.EnforceConstraints = false;
		FillTypedDataSet(statusTransactionDataSet, new string[1] { "StatusTransactions" }, "MSP_WEB_SP_QRY_ReadTransaction", sqlParameter);
		return statusTransactionDataSet;
	}

	public StatusTransactionDataSet ReadTransactions(ISet<Guid> assnUids, ISet<int> allowStates)
	{
		StatusTransactionDataSet statusTransactionDataSet = new ReadTransactionsStatusTransactionDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@assn_uids", DAL.SubDal.IEnumerableToSqlDataRecords(assnUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@allow_states", DAL.SubDal.IEnumerableToSqlDataRecords(allowStates, new SqlMetaData("Item", SqlDbType.Int)), "UniqueInt32Array");
		statusTransactionDataSet.EnforceConstraints = false;
		FillTypedDataSet(statusTransactionDataSet, new string[1] { "StatusTransactions" }, "MSP_WEB_SP_QRY_ReadTransactions4", sqlParameter, sqlParameter2);
		return statusTransactionDataSet;
	}

	public StatusTransactionDataSet ReadTransactionsForApply(string uidList, short allowState)
	{
		StatusTransactionDataSet statusTransactionDataSet = new StatusTransactionDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@uid_list", uidList, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@allow_state", allowState, SqlDbType.SmallInt, ParameterDirection.Input);
		statusTransactionDataSet.EnforceConstraints = false;
		FillTypedDataSet(statusTransactionDataSet, new string[1] { "StatusTransactions" }, "MSP_WEB_SP_QRY_ReadTransactionsForApply", sqlParameter, sqlParameter2);
		return statusTransactionDataSet;
	}

	public StatusTransactionDataSet ReadTransactionsForDelegationReject(string uidList)
	{
		StatusTransactionDataSet statusTransactionDataSet = new StatusTransactionDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@uid_list", uidList, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		statusTransactionDataSet.EnforceConstraints = false;
		FillTypedDataSet(statusTransactionDataSet, new string[1] { "StatusTransactions" }, "MSP_WEB_SP_QRY_ReadTransactionsForDelegationReject", sqlParameter);
		return statusTransactionDataSet;
	}

	public StatusTransactionDataSet ReadTransactionsForManager(Guid managerUid, Guid projectUid, short allowState)
	{
		StatusTransactionDataSet statusTransactionDataSet = new StatusTransactionDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@manager_uid", managerUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@project_uid", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@allow_state", allowState, SqlDbType.SmallInt, ParameterDirection.Input);
		statusTransactionDataSet.EnforceConstraints = false;
		FillTypedDataSet(statusTransactionDataSet, new string[1] { "StatusTransactions" }, "MSP_WEB_SP_QRY_ReadTransactionsForManager", sqlParameter, sqlParameter2, sqlParameter3);
		return statusTransactionDataSet;
	}

	public BatchResultForQuery<StatusTransactionDataSet> ReadTransactionsForManager(ISqlBatchRequest batch, Guid managerUid, Guid projectUid, short allowState, Action<BatchResultForQuery<StatusTransactionDataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@manager_uid", managerUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@project_uid", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@allow_state", allowState, SqlDbType.SmallInt, ParameterDirection.Input);
		string[] tableNames = new string[1] { "StatusTransactions" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_WEB_SP_QRY_ReadTransactionsForManager", sqlParameter, sqlParameter2, sqlParameter3);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<StatusTransactionDataSet>, StatusTransactionDataSet>(command, tableNames, callback);
	}

	public StatusTransactionDataSet ReadTransactionsForProject(Guid projUid, short allowState)
	{
		StatusTransactionDataSet statusTransactionDataSet = new StatusTransactionDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@proj_uid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@allow_state", allowState, SqlDbType.SmallInt, ParameterDirection.Input);
		statusTransactionDataSet.EnforceConstraints = false;
		FillTypedDataSet(statusTransactionDataSet, new string[1] { "StatusTransactions" }, "MSP_WEB_SP_QRY_ReadTransactionsForProject", sqlParameter, sqlParameter2);
		return statusTransactionDataSet;
	}

	public BatchResultForQuery<StatusTransactionDataSet> ReadTransactionsForProject(ISqlBatchRequest batch, Guid projUid, short allowState, Action<BatchResultForQuery<StatusTransactionDataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@proj_uid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@allow_state", allowState, SqlDbType.SmallInt, ParameterDirection.Input);
		string[] tableNames = new string[1] { "StatusTransactions" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_WEB_SP_QRY_ReadTransactionsForProject", sqlParameter, sqlParameter2);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<StatusTransactionDataSet>, StatusTransactionDataSet>(command, tableNames, callback);
	}

	public DataSet ReadTransactionsState(ISet<Guid> uidList, ISet<int> allowStates)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@uid_list", DAL.SubDal.IEnumerableToSqlDataRecords(uidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@allow_states", DAL.SubDal.IEnumerableToSqlDataRecords(allowStates, new SqlMetaData("Item", SqlDbType.Int)), "UniqueInt32Array");
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_ReadTransactionsState", sqlParameter, sqlParameter2);
		dataSet.Tables[0].PrimaryKey = new DataColumn[1] { dataSet.Tables[0].Columns["ASSN_TRANS_UID"] };
		dataSet.Tables[0].TableName = "TransactionState";
		return dataSet;
	}

	public StatusTransactionDataSet ReadUnpublishedTransactionsForAssignment(Guid assnUid)
	{
		StatusTransactionDataSet statusTransactionDataSet = new StatusTransactionDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@assn_uid", assnUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		statusTransactionDataSet.EnforceConstraints = false;
		FillTypedDataSet(statusTransactionDataSet, new string[1] { "StatusTransactions" }, "MSP_WEB_SP_QRY_ReadUnpublishedTransactionsForAssignment", sqlParameter);
		return statusTransactionDataSet;
	}

	public DataSet ReadUpdateConflictsFromSaved(Guid projUid, bool readAll)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@READ_ALL", readAll, SqlDbType.Bit, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_ReadUpdateConflictsFromSaved", sqlParameter, sqlParameter2);
		dataSet.Tables[0].TableName = "MSP_ASSIGNMENTS_SAVED";
		return dataSet;
	}

	public void RejectDelegation(Guid assnTransUid, string newAssnUidList)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@assn_trans_uid", assnTransUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@new_assn_uid_list", newAssnUidList, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_RejectDelegation", sqlParameter, sqlParameter2);
	}

	public void RestoreSavedTask(Guid taskUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@task_uid", taskUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_RestoreSavedTask", sqlParameter);
	}

	public void RestoreSubmittedAssignment(Guid assnUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@assn_uid", assnUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_RestoreSubmittedAssignment", sqlParameter);
	}

	public void StatusApprovalCreateSavedTask(Guid taskUid, Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@TASK_UID", taskUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_StatusApprovalCreateSavedTask", sqlParameter, sqlParameter2);
	}

	public int StatusApprovalSetApplied(ISet<Guid> uidList, short assnTransErrorEnum, short assnTransStateEnum, Guid correlationUid)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@uid_list", DAL.SubDal.IEnumerableToSqlDataRecords(uidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@assn_trans_error_enum", assnTransErrorEnum, SqlDbType.SmallInt, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@assn_trans_state_enum", assnTransStateEnum, SqlDbType.SmallInt, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@correlationUid", correlationUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		return ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_StatusApprovalSetApplied2", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
	}

	public int StatusApprovalSetPending(string uidList, Guid jobUid, Guid resUid, string assnTransComment)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@uid_list", uidList, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@job_uid", jobUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@ASSN_TRANS_COMMENT", assnTransComment, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		return ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_StatusApprovalSetPending", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
	}

	public DataSet ValidateStatusManagerForSavedAssignments(Guid resUid, string assnUidList)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@RES_UID", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@ASSN_UID_LIST", assnUidList, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_StatusApprovalValidateStatusManagerForSavedAssignments", sqlParameter, sqlParameter2);
		return dataSet;
	}

	public void CreateNewAssignment(Guid taskUid, Guid projUid, Guid resUid, Guid assnUid, string taskName)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@TASK_UID", taskUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@RES_UID", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@ASSN_UID", assnUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@TASK_NAME", taskName, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_Statusing_CreateNewAssignment", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5);
	}

	public DataSet CreateSavedTask(Guid p0, Guid p1, Guid p2)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@p0", p0, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@p1", p1, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@p2", p2, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_Statusing_CreateSavedTask", sqlParameter, sqlParameter2, sqlParameter3);
		dataSet.Tables[0].PrimaryKey = new DataColumn[1] { dataSet.Tables[0].Columns["ASSN_UID"] };
		dataSet.Tables[1].PrimaryKey = new DataColumn[1] { dataSet.Tables[1].Columns["TASK_UID"] };
		dataSet.Tables[0].TableName = "MSP_ASSIGNMENTS_SAVED";
		dataSet.Tables[1].TableName = "MSP_TASKS_SAVED";
		return dataSet;
	}

	public void CreateTransaction(Guid transid, byte transtype, byte state, byte action, Guid submitter, Guid delegatee, Guid assignment, Guid task, bool submit, DateTime delegateDate, string comment, byte[] assnChangeData, byte[] taskChangeData)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@transid", transid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@transtype", transtype, SqlDbType.TinyInt, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@state", state, SqlDbType.TinyInt, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@action", action, SqlDbType.TinyInt, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@submitter", submitter, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@delegatee", delegatee, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter7 = DAL.SubDal.CreateStoredProcedureParameter("@assignment", assignment, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter8 = DAL.SubDal.CreateStoredProcedureParameter("@task", task, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter9 = DAL.SubDal.CreateStoredProcedureParameter("@submit", submit, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter10 = DAL.SubDal.CreateStoredProcedureParameter("@delegate_date", delegateDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter11 = DAL.SubDal.CreateStoredProcedureParameter("@comment", comment, SqlDbType.NVarChar, 1000, ParameterDirection.Input);
		SqlParameter sqlParameter12 = DAL.SubDal.CreateStoredProcedureParameter("@assn_change_data", assnChangeData, SqlDbType.VarBinary, -1, ParameterDirection.Input);
		SqlParameter sqlParameter13 = DAL.SubDal.CreateStoredProcedureParameter("@task_change_data", taskChangeData, SqlDbType.VarBinary, -1, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_Statusing_CreateTransaction", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6, sqlParameter7, sqlParameter8, sqlParameter9, sqlParameter10, sqlParameter11, sqlParameter12, sqlParameter13);
	}

	public DataSet ExportAssignmentsSavedUserData(Guid resUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_Statusing_ExportAssignmentsSavedUserData", sqlParameter);
		dataSet.Tables[0].PrimaryKey = new DataColumn[1] { dataSet.Tables[0].Columns["ASSN_UID"] };
		dataSet.Tables[0].TableName = "Tasks";
		dataSet.Tables[1].TableName = "Assignments";
		dataSet.Tables[2].TableName = "CustomFields";
		return dataSet;
	}

	public DataSet ExportAssignmentsSubmittedUserData(Guid resUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_Statusing_ExportAssignmentsSubmittedUserData", sqlParameter);
		dataSet.Tables[0].TableName = "Tasks";
		dataSet.Tables[1].TableName = "Assignments";
		dataSet.Tables[2].TableName = "CustomFields";
		return dataSet;
	}

	public DataSet GetNewTaskCount(Guid resid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resid", resid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_Statusing_GetNewTaskCount", sqlParameter);
		dataSet.Tables[0].TableName = "MSP_ASSIGNMENTS_SAVED";
		return dataSet;
	}

	public DataSet GetResourcesAssignmentsForTasks(ISet<Guid> taskUids, ISet<Guid> resUids)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@TASK_UIDS", DAL.SubDal.IEnumerableToSqlDataRecords(taskUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@RES_UIDS", DAL.SubDal.IEnumerableToSqlDataRecords(resUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_Statusing_GetResourcesAssignmentsForTasks", sqlParameter, sqlParameter2);
		dataSet.Tables[0].PrimaryKey = new DataColumn[1] { dataSet.Tables[0].Columns["ASSN_UID"] };
		dataSet.Tables[0].TableName = "Assignments";
		return dataSet;
	}

	public DataSet ImportTimesheetActuals(Guid resuid, Guid perioduid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resuid", resuid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@perioduid", perioduid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_Statusing_ImportTimesheetActuals", sqlParameter, sqlParameter2);
		dataSet.Tables[0].PrimaryKey = new DataColumn[2]
		{
			dataSet.Tables[0].Columns["TS_LINE_UID"],
			dataSet.Tables[0].Columns["TS_ACT_START_DATE"]
		};
		dataSet.Tables[0].TableName = "MSP_TIMESHEET_ACTUALS";
		return dataSet;
	}

	public DataSet QueryTransactionDelta(Guid p0)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@p0", p0, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_Statusing_QueryTransactionDelta", sqlParameter);
		dataSet.Tables[0].TableName = "MSP_ASSIGNMENT_TRANSACTIONS";
		return dataSet;
	}

	public StatusingAssignmentsDataSet ReadAssignments(string tsList)
	{
		StatusingAssignmentsDataSet statusingAssignmentsDataSet = new StatusingAssignmentsDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@tsList", tsList, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		statusingAssignmentsDataSet.EnforceConstraints = false;
		FillTypedDataSet(statusingAssignmentsDataSet, new string[1] { "Assignments" }, "MSP_WEB_SP_QRY_Statusing_ReadAssignment", sqlParameter);
		return statusingAssignmentsDataSet;
	}

	public StatusingAssignmentDependenciesDataSet ReadAssignmentDependencies(Guid p0)
	{
		StatusingAssignmentDependenciesDataSet statusingAssignmentDependenciesDataSet = new StatusingAssignmentDependenciesDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@p0", p0, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		statusingAssignmentDependenciesDataSet.EnforceConstraints = false;
		FillTypedDataSet(statusingAssignmentDependenciesDataSet, new string[2] { "PreDependencies", "PostDependencies" }, "MSP_WEB_SP_QRY_Statusing_ReadAssignmentDependencies", sqlParameter);
		return statusingAssignmentDependenciesDataSet;
	}

	public BatchResultForQuery<StatusingAssignmentDependenciesDataSet> ReadAssignmentDependencies(ISqlBatchRequest batch, Guid p0, Action<BatchResultForQuery<StatusingAssignmentDependenciesDataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@p0", p0, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		string[] tableNames = new string[2] { "PreDependencies", "PostDependencies" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_WEB_SP_QRY_Statusing_ReadAssignmentDependencies", sqlParameter);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<StatusingAssignmentDependenciesDataSet>, StatusingAssignmentDependenciesDataSet>(command, tableNames, callback);
	}

	public DelegationDataSet ReadAssignmentsForDelegation(Guid resUid, byte filter, Guid p1)
	{
		DelegationDataSet delegationDataSet = new DelegationDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@filter", filter, SqlDbType.TinyInt, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@p1", p1, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		delegationDataSet.EnforceConstraints = false;
		FillTypedDataSet(delegationDataSet, new string[2] { "DelegatableAssignments", "TeamMembers" }, "MSP_WEB_SP_QRY_Statusing_ReadAssignmentsForDelegation", sqlParameter, sqlParameter2, sqlParameter3);
		return delegationDataSet;
	}

	public AssnHistoryDataSet ReadAssignmentTransactionHistory(Guid itemid, int itemtype, Guid resid)
	{
		AssnHistoryDataSet assnHistoryDataSet = new AssnHistoryDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@itemid", itemid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@itemtype", itemtype, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@resid", resid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		assnHistoryDataSet.EnforceConstraints = false;
		FillTypedDataSet(assnHistoryDataSet, new string[2] { "History", "CustomFields" }, "MSP_WEB_SP_QRY_Statusing_ReadAssignmentTransactionHistory", sqlParameter, sqlParameter2, sqlParameter3);
		return assnHistoryDataSet;
	}

	public BatchResultForQuery<AssnHistoryDataSet> ReadAssignmentTransactionHistory(ISqlBatchRequest batch, Guid itemid, int itemtype, Guid resid, Action<BatchResultForQuery<AssnHistoryDataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@itemid", itemid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@itemtype", itemtype, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@resid", resid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		string[] tableNames = new string[2] { "History", "CustomFields" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_WEB_SP_QRY_Statusing_ReadAssignmentTransactionHistory", sqlParameter, sqlParameter2, sqlParameter3);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<AssnHistoryDataSet>, AssnHistoryDataSet>(command, tableNames, callback);
	}

	public DataSet ReadCustomFieldsForStausingViews()
	{
		DataSet dataSet = new DataSet();
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_Statusing_ReadCustomFieldsForStausingViews");
		return dataSet;
	}

	public DataSet ReadEnterpriseAssignmentCustomFieldGuids()
	{
		DataSet dataSet = new DataSet();
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_Statusing_ReadEnterpriseAssignmentCustomFieldGuids");
		return dataSet;
	}

	public ImportTimesheetDataSet ReadImportTimesheetData(Guid resid, Guid period)
	{
		ImportTimesheetDataSet importTimesheetDataSet = new ImportTimesheetDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resid", resid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@period", period, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		importTimesheetDataSet.EnforceConstraints = false;
		FillTypedDataSet(importTimesheetDataSet, new string[1] { "Lines" }, "MSP_WEB_SP_QRY_Statusing_ReadImportTimesheetData", sqlParameter, sqlParameter2);
		return importTimesheetDataSet;
	}

	public ScheduleDataSet ReadSchedule(Guid resid, DateTime start, DateTime finish)
	{
		ScheduleDataSet scheduleDataSet = new ScheduleDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resid", resid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@start", start, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@finish", finish, SqlDbType.DateTime, ParameterDirection.Input);
		scheduleDataSet.EnforceConstraints = false;
		FillTypedDataSet(scheduleDataSet, new string[1] { "Schedule" }, "MSP_WEB_SP_QRY_Statusing_ReadSchedule", sqlParameter, sqlParameter2, sqlParameter3);
		return scheduleDataSet;
	}

	public DataSet ReadStatusForAssignments(ISet<Guid> assnUids, Guid resUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@ASSN_UIDS", DAL.SubDal.IEnumerableToSqlDataRecords(assnUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@RES_UID", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_Statusing_ReadStatusForAssignments", sqlParameter, sqlParameter2);
		dataSet.Tables[0].PrimaryKey = new DataColumn[1] { dataSet.Tables[0].Columns["ASSN_UID"] };
		dataSet.Tables[0].TableName = "Assignments";
		return dataSet;
	}

	protected DataSet ReadStatusIncremental(IEnumerable<IncrementalAssignmentUdtRecord> assnUids, Guid resUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@assn_uids", IncrementalAssignmentUdtRecord.ToSqlDataRecords(assnUids), "IncrementalAssignment");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_Statusing_ReadStatusIncremental", sqlParameter, sqlParameter2);
		dataSet.Tables[0].PrimaryKey = new DataColumn[1] { dataSet.Tables[0].Columns["ASSN_UID"] };
		dataSet.Tables[0].TableName = "Assignments";
		return dataSet;
	}

	public StatusingTaskContactDataSet ReadTaskContacts(Guid p0, Guid p1)
	{
		StatusingTaskContactDataSet statusingTaskContactDataSet = new StatusingTaskContactDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@p0", p0, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@p1", p1, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		statusingTaskContactDataSet.EnforceConstraints = false;
		FillTypedDataSet(statusingTaskContactDataSet, new string[4] { "ProjectManager", "ApprovalManager", "Assignments", "ProjectTeam" }, "MSP_WEB_SP_QRY_Statusing_ReadTaskContacts", sqlParameter, sqlParameter2);
		return statusingTaskContactDataSet;
	}

	public BatchResultForQuery<StatusingTaskContactDataSet> ReadTaskContacts(ISqlBatchRequest batch, Guid p0, Guid p1, Action<BatchResultForQuery<StatusingTaskContactDataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@p0", p0, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@p1", p1, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		string[] tableNames = new string[4] { "ProjectManager", "ApprovalManager", "Assignments", "ProjectTeam" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_WEB_SP_QRY_Statusing_ReadTaskContacts", sqlParameter, sqlParameter2);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<StatusingTaskContactDataSet>, StatusingTaskContactDataSet>(command, tableNames, callback);
	}

	public DataSet ReadTaskName(Guid p0)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@p0", p0, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_Statusing_ReadTaskName", sqlParameter);
		return dataSet;
	}

	public DataSet ReadTaskPublishedNote(Guid p0)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@p0", p0, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_Statusing_ReadTaskPublishedNote", sqlParameter);
		dataSet.Tables[0].PrimaryKey = new DataColumn[1] { dataSet.Tables[0].Columns["TASK_UID"] };
		dataSet.Tables[0].TableName = "MSP_TASKS";
		return dataSet;
	}

	public DataSet ReadTeamMembers(Guid resid, bool teamResources)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resid", resid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@teamResources", teamResources, SqlDbType.Bit, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_Statusing_ReadTeamMembers", sqlParameter, sqlParameter2);
		dataSet.Tables[0].PrimaryKey = new DataColumn[1] { dataSet.Tables[0].Columns["RES_UID"] };
		dataSet.Tables[0].TableName = "Resources";
		return dataSet;
	}

	public StatusingPageLoadDataSet ReadTimePhasedDataForAssignments(ISet<Guid> assnUids)
	{
		StatusingPageLoadDataSet statusingPageLoadDataSet = new ReadTimePhasedDataForAssignmentsStatusingPageLoadDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@ASSN_UIDS", DAL.SubDal.IEnumerableToSqlDataRecords(assnUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		statusingPageLoadDataSet.EnforceConstraints = false;
		FillTypedDataSet(statusingPageLoadDataSet, new string[8] { "EnterpriseGlobalCalendar", "EnterpriseGlobalProject", "Assignments", "Tasks", "Projects", "Resources", "Calendars", "LocalBaseCalendars" }, "MSP_WEB_SP_QRY_Statusing_ReadTimePhasedDataForAssignments", sqlParameter);
		return statusingPageLoadDataSet;
	}

	public BatchResultForQuery<StatusingPageLoadDataSet> ReadTimePhasedDataForAssignments(ISqlBatchRequest batch, ISet<Guid> assnUids, Action<BatchResultForQuery<StatusingPageLoadDataSet>> callback = null)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@ASSN_UIDS", DAL.SubDal.IEnumerableToSqlDataRecords(assnUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		string[] tableNames = new string[8] { "EnterpriseGlobalCalendar", "EnterpriseGlobalProject", "Assignments", "Tasks", "Projects", "Resources", "Calendars", "LocalBaseCalendars" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_WEB_SP_QRY_Statusing_ReadTimePhasedDataForAssignments", sqlParameter);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<StatusingPageLoadDataSet>, StatusingPageLoadDataSet>(command, tableNames, callback);
	}

	[DAL.BuildVersionClassReference(typeof(ReadStatusTimephasedDataForResourceOptimizedDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public StatusingPageLoadDataSet ReadTimePhasedDataForAssignments_Optimized_Obsolete(ISet<Guid> assnUids)
	{
		StatusingPageLoadDataSet statusingPageLoadDataSet = new ReadTimePhasedDataForAssignments_Optimized_ObsoleteStatusingPageLoadDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@ASSN_UIDS", DAL.SubDal.IEnumerableToSqlDataRecords(assnUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		statusingPageLoadDataSet.EnforceConstraints = false;
		FillTypedDataSet(statusingPageLoadDataSet, new string[8] { "EnterpriseGlobalCalendar", "EnterpriseGlobalProject", "Assignments", "Tasks", "Projects", "Resources", "Calendars", "LocalBaseCalendars" }, "MSP_WEB_SP_QRY_Statusing_ReadTimePhasedDataForAssignments_Optimized", sqlParameter);
		return statusingPageLoadDataSet;
	}

	[DAL.BuildVersionClassReference(typeof(ReadStatusTimephasedDataForResourceOptimizedDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public BatchResultForQuery<StatusingPageLoadDataSet> ReadTimePhasedDataForAssignments_Optimized_Obsolete(ISqlBatchRequest batch, ISet<Guid> assnUids, Action<BatchResultForQuery<StatusingPageLoadDataSet>> callback = null)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@ASSN_UIDS", DAL.SubDal.IEnumerableToSqlDataRecords(assnUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		string[] tableNames = new string[8] { "EnterpriseGlobalCalendar", "EnterpriseGlobalProject", "Assignments", "Tasks", "Projects", "Resources", "Calendars", "LocalBaseCalendars" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_WEB_SP_QRY_Statusing_ReadTimePhasedDataForAssignments_Optimized", sqlParameter);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<StatusingPageLoadDataSet>, StatusingPageLoadDataSet>(command, tableNames, callback);
	}

	public StatusingPageLoadDataSet ReadTimePhasedDataForAssignments_OptimizedWithNoLocks(ISet<Guid> assnUids)
	{
		StatusingPageLoadDataSet statusingPageLoadDataSet = new ReadTimePhasedDataForAssignments_OptimizedWithNoLocksStatusingPageLoadDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@ASSN_UIDS", DAL.SubDal.IEnumerableToSqlDataRecords(assnUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		statusingPageLoadDataSet.EnforceConstraints = false;
		FillTypedDataSet(statusingPageLoadDataSet, new string[8] { "EnterpriseGlobalCalendar", "EnterpriseGlobalProject", "Assignments", "Tasks", "Projects", "Resources", "Calendars", "LocalBaseCalendars" }, "MSP_WEB_SP_QRY_Statusing_ReadTimePhasedDataForAssignments_Optimized_WithNoLocks", sqlParameter);
		return statusingPageLoadDataSet;
	}

	public BatchResultForQuery<StatusingPageLoadDataSet> ReadTimePhasedDataForAssignments_OptimizedWithNoLocks(ISqlBatchRequest batch, ISet<Guid> assnUids, Action<BatchResultForQuery<StatusingPageLoadDataSet>> callback = null)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@ASSN_UIDS", DAL.SubDal.IEnumerableToSqlDataRecords(assnUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		string[] tableNames = new string[8] { "EnterpriseGlobalCalendar", "EnterpriseGlobalProject", "Assignments", "Tasks", "Projects", "Resources", "Calendars", "LocalBaseCalendars" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_WEB_SP_QRY_Statusing_ReadTimePhasedDataForAssignments_Optimized_WithNoLocks", sqlParameter);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<StatusingPageLoadDataSet>, StatusingPageLoadDataSet>(command, tableNames, callback);
	}

	public void SubmitAssignment(Guid p0, Guid p1, Guid p2, byte[] p3, byte[] p4, string p5)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@p0", p0, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@p1", p1, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@p2", p2, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@p3", p3, SqlDbType.VarBinary, -1, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@p4", p4, SqlDbType.VarBinary, -1, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@p5", p5, SqlDbType.NVarChar, 1000, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_Statusing_SubmitAssignment", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6);
	}

	public DataSet TaskAlreadyAssigned(Guid assnUid, Guid resUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@assn_uid", assnUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_Statusing_TaskAlreadyAssigned", sqlParameter, sqlParameter2);
		return dataSet;
	}

	public int UpdateStatusApprovalForManager(Guid managerUid, Guid assnUid, Guid assnTransUid, short assnTransActionEnum)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@MANAGER_UID", managerUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@ASSN_UID", assnUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@ASSN_TRANS_UID", assnTransUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@ASSN_TRANS_ACTION_ENUM", assnTransActionEnum, SqlDbType.SmallInt, ParameterDirection.Input);
		return ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_UpdateStatusApprovalForManager", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
	}

	public int UpdateTransaction(Guid assnUid, short allowState, byte[] assnChangeData, byte[] taskChangeData)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@assn_uid", assnUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@allow_state", allowState, SqlDbType.SmallInt, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@assn_change_data", assnChangeData, SqlDbType.VarBinary, -1, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@task_change_data", taskChangeData, SqlDbType.VarBinary, -1, ParameterDirection.Input);
		return ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_UpdateTransaction", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
	}

	public void UpdateTransactionAssnChangeData(Guid assnTransUid, byte[] assnChangeData)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@assn_trans_uid", assnTransUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@assn_change_data", assnChangeData, SqlDbType.VarBinary, -1, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_UpdateTransactionAssnChangeData", sqlParameter, sqlParameter2);
	}
}
