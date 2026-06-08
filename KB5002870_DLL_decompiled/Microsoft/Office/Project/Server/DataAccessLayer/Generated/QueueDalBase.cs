using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.Serialization;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SqlServer.Server;

namespace Microsoft.Office.Project.Server.DataAccessLayer.Generated;

internal abstract class QueueDalBase : DAL.SubDal
{
	protected class QueueGroupMessagesUdtRecord
	{
		internal int MSG_ID;

		internal string MSG_QUEUE_BODY_TYPE;

		internal byte[] MSG_QUEUE_BODY;

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<QueueGroupMessagesUdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("MSG_ID", SqlDbType.Int), new SqlMetaData("MSG_QUEUE_BODY_TYPE", SqlDbType.NVarChar, 255L), new SqlMetaData("MSG_QUEUE_BODY", SqlDbType.VarBinary, -1L));
			foreach (QueueGroupMessagesUdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.MSG_ID, udtRecord.MSG_QUEUE_BODY_TYPE, udtRecord.MSG_QUEUE_BODY);
				yield return sqlRecord;
			}
		}
	}

	[Serializable]
	private class GetStatusOfJobsListForProjectDetailsQueueStatusDataSet : QueueStatusDataSet, ISerializable
	{
		public GetStatusOfJobsListForProjectDetailsQueueStatusDataSet()
		{
			DataColumnCollection columns = base.Status.Columns;
			columns.Remove("QueueID");
			columns.Remove("JobCompletionState");
			columns.Remove("LastAdminAction");
			columns.Remove("ErrorInfo");
			columns.Remove("PercentComplete");
			columns.Remove("QueueEntryTime");
			columns.Remove("QueueProcessingTime");
			columns.Remove("QueueCompletedTime");
			columns.Remove("QueueWakeupTime");
			columns.Remove("WaitTime");
			columns.Remove("CorrelationPriority");
			columns.Remove("CorrelationGUID");
			columns.Remove("JobGUID");
			columns.Remove("JobGroupGUID");
			columns.Remove("JobInfoGUID");
			columns.Remove("ResourceGUID");
			columns.Remove("MachineName");
			columns.Remove("ServiceName");
			columns.Remove("QueueLocalStorage");
			columns.Remove("ServerId");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(QueueStatusDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class GetStaleServerGroupsQueueStatusDataSet : QueueStatusDataSet, ISerializable
	{
		public GetStaleServerGroupsQueueStatusDataSet()
		{
			DataColumnCollection columns = base.Status.Columns;
			columns.Remove("QueueID");
			columns.Remove("MessageType");
			columns.Remove("JobCompletionState");
			columns.Remove("QueuePosition");
			columns.Remove("LastAdminAction");
			columns.Remove("ErrorInfo");
			columns.Remove("PercentComplete");
			columns.Remove("QueueEntryTime");
			columns.Remove("QueueProcessingTime");
			columns.Remove("QueueCompletedTime");
			columns.Remove("QueueWakeupTime");
			columns.Remove("WaitTime");
			columns.Remove("GroupPriority");
			columns.Remove("GroupState");
			columns.Remove("CorrelationPriority");
			columns.Remove("CorrelationGUID");
			columns.Remove("JobGUID");
			columns.Remove("JobInfoGUID");
			columns.Remove("ResourceGUID");
			columns.Remove("MachineName");
			columns.Remove("ServiceName");
			columns.Remove("QueueLocalStorage");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(QueueStatusDataSet));
			base.GetObjectData(info, context);
		}
	}

	internal QueueDalBase(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
	}

	public DataSet GetQueueJobsCreatedByUser(Guid userUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@UserUID", userUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_GET_USER_QUEUE_JOBS", sqlParameter);
		dataSet.Tables[0].TableName = "QueueData";
		return dataSet;
	}

	public int GetJobCount(bool filterOnCorrelationId, ISet<Guid> correlationIdList, bool filterOnGroupState, ISet<int> groupStateList, bool filterOnMsgType, ISet<int> msgTypeList)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@filterOnCorrelationId", filterOnCorrelationId, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@correlationIDList", DAL.SubDal.IEnumerableToSqlDataRecords(correlationIdList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@filterOnGroupState", filterOnGroupState, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter4 = CreateStoredProcedureTableParameter("@groupStateList", DAL.SubDal.IEnumerableToSqlDataRecords(groupStateList, new SqlMetaData("Item", SqlDbType.Int)), "UniqueInt32Array");
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@filterOnMsgType", filterOnMsgType, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter6 = CreateStoredProcedureTableParameter("@msgTypeList", DAL.SubDal.IEnumerableToSqlDataRecords(msgTypeList, new SqlMetaData("Item", SqlDbType.Int)), "UniqueInt32Array");
		SqlParameter sqlParameter7 = DAL.SubDal.CreateStoredProcedureParameter("@jobCount", SqlDbType.Int, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_ProjQ_Get_Job_Count", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6, sqlParameter7);
		return (int)sqlParameter7.Value;
	}

	public DataSet GetStatusOfJobsList(bool filterOnJobId, ISet<Guid> jobUidList, bool filterOnTrackingId, ISet<Guid> trackingIdList, bool filterOnJobInfoId, ISet<Guid> jobInfoUidList, bool filterOnResId, ISet<Guid> resUidList, bool filterOnCorrelationId, ISet<Guid> correlationUidList, bool filterOnMsgType, ISet<int> msgTypeList, bool filterOnGroupState, ISet<int> groupStateList, bool wantErrorInfo, int? history, DateTime? startDate, DateTime? endDate, int? rowLimit, int? sortColumn, int? sortOrder, bool wantJobsQls)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@filterOnJobId", filterOnJobId, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@jobUIDList", DAL.SubDal.IEnumerableToSqlDataRecords(jobUidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@filterOnTrackingId", filterOnTrackingId, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter4 = CreateStoredProcedureTableParameter("@TrackingIDList", DAL.SubDal.IEnumerableToSqlDataRecords(trackingIdList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@filterOnJobInfoId", filterOnJobInfoId, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter6 = CreateStoredProcedureTableParameter("@jobInfoUIDList", DAL.SubDal.IEnumerableToSqlDataRecords(jobInfoUidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter7 = DAL.SubDal.CreateStoredProcedureParameter("@filterOnResId", filterOnResId, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter8 = CreateStoredProcedureTableParameter("@resUIDList", DAL.SubDal.IEnumerableToSqlDataRecords(resUidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter9 = DAL.SubDal.CreateStoredProcedureParameter("@filterOnCorrelationId", filterOnCorrelationId, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter10 = CreateStoredProcedureTableParameter("@correlationUIDList", DAL.SubDal.IEnumerableToSqlDataRecords(correlationUidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter11 = DAL.SubDal.CreateStoredProcedureParameter("@filterOnMsgType", filterOnMsgType, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter12 = CreateStoredProcedureTableParameter("@msgTypeList", DAL.SubDal.IEnumerableToSqlDataRecords(msgTypeList, new SqlMetaData("Item", SqlDbType.Int)), "UniqueInt32Array");
		SqlParameter sqlParameter13 = DAL.SubDal.CreateStoredProcedureParameter("@filterOnGroupState", filterOnGroupState, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter14 = CreateStoredProcedureTableParameter("@groupStateList", DAL.SubDal.IEnumerableToSqlDataRecords(groupStateList, new SqlMetaData("Item", SqlDbType.Int)), "UniqueInt32Array");
		SqlParameter sqlParameter15 = DAL.SubDal.CreateStoredProcedureParameter("@wantErrorInfo", wantErrorInfo, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter16 = DAL.SubDal.CreateStoredProcedureParameter("@history", history.HasValue ? ((object)history.Value) : DBNull.Value, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter17 = DAL.SubDal.CreateStoredProcedureParameter("@startDate", startDate.HasValue ? ((object)startDate.Value) : DBNull.Value, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter18 = DAL.SubDal.CreateStoredProcedureParameter("@endDate", endDate.HasValue ? ((object)endDate.Value) : DBNull.Value, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter19 = DAL.SubDal.CreateStoredProcedureParameter("@rowLimit", rowLimit.HasValue ? ((object)rowLimit.Value) : DBNull.Value, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter20 = DAL.SubDal.CreateStoredProcedureParameter("@sortColumn", sortColumn.HasValue ? ((object)sortColumn.Value) : DBNull.Value, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter21 = DAL.SubDal.CreateStoredProcedureParameter("@sortOrder", sortOrder.HasValue ? ((object)sortOrder.Value) : DBNull.Value, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter22 = DAL.SubDal.CreateStoredProcedureParameter("@wantJobsQLS", wantJobsQls, SqlDbType.Bit, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_ProjQ_Get_Status_Of_Jobs_List", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6, sqlParameter7, sqlParameter8, sqlParameter9, sqlParameter10, sqlParameter11, sqlParameter12, sqlParameter13, sqlParameter14, sqlParameter15, sqlParameter16, sqlParameter17, sqlParameter18, sqlParameter19, sqlParameter20, sqlParameter21, sqlParameter22);
		dataSet.Tables[0].TableName = "Status";
		return dataSet;
	}

	public DataSet GetStatusOfJobsListForCorrelation(ISet<Guid> correlationUidList)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@correlationUIDList", DAL.SubDal.IEnumerableToSqlDataRecords(correlationUidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		FillTypedDataSet(dataSet, new string[0], "MSP_ProjQ_Get_Status_Of_Jobs_List_For_Correlation", sqlParameter);
		dataSet.Tables[0].TableName = "Status";
		return dataSet;
	}

	public QueueStatusDataSet GetStatusOfJobsListForProjectDetails(Guid projectUid, ISet<int> msgTypeList, ISet<int> groupStateList, DateTime startDate, DateTime endDate)
	{
		QueueStatusDataSet queueStatusDataSet = new GetStatusOfJobsListForProjectDetailsQueueStatusDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projectUid", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@msgTypeList", DAL.SubDal.IEnumerableToSqlDataRecords(msgTypeList, new SqlMetaData("Item", SqlDbType.Int)), "UniqueInt32Array");
		SqlParameter sqlParameter3 = CreateStoredProcedureTableParameter("@groupStateList", DAL.SubDal.IEnumerableToSqlDataRecords(groupStateList, new SqlMetaData("Item", SqlDbType.Int)), "UniqueInt32Array");
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@startDate", startDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@endDate", endDate, SqlDbType.DateTime, ParameterDirection.Input);
		queueStatusDataSet.EnforceConstraints = false;
		FillTypedDataSet(queueStatusDataSet, new string[1] { "Status" }, "MSP_ProjQ_Get_Status_Of_Jobs_List_For_Project_Details", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5);
		return queueStatusDataSet;
	}

	public BatchResultForQuery<QueueStatusDataSet> GetStatusOfJobsListForProjectDetails(ISqlBatchRequest batch, Guid projectUid, ISet<int> msgTypeList, ISet<int> groupStateList, DateTime startDate, DateTime endDate, Action<BatchResultForQuery<QueueStatusDataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projectUid", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@msgTypeList", DAL.SubDal.IEnumerableToSqlDataRecords(msgTypeList, new SqlMetaData("Item", SqlDbType.Int)), "UniqueInt32Array");
		SqlParameter sqlParameter3 = CreateStoredProcedureTableParameter("@groupStateList", DAL.SubDal.IEnumerableToSqlDataRecords(groupStateList, new SqlMetaData("Item", SqlDbType.Int)), "UniqueInt32Array");
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@startDate", startDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@endDate", endDate, SqlDbType.DateTime, ParameterDirection.Input);
		string[] tableNames = new string[1] { "Status" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_ProjQ_Get_Status_Of_Jobs_List_For_Project_Details", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<QueueStatusDataSet>, QueueStatusDataSet>(command, tableNames, callback);
	}

	public DataSet GetTimedOutServers(int timeoutMinutes)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@timeoutMinutes", timeoutMinutes, SqlDbType.Int, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_ProjQ_Get_Timed_Out_Servers", sqlParameter);
		dataSet.Tables[0].TableName = "Servers";
		return dataSet;
	}

	public void GetWaitingCorrelationCount(out int count)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@count", SqlDbType.Int, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_ProjQ_Get_Waiting_Correlation_Count", sqlParameter);
		count = (int)sqlParameter.Value;
	}

	public QueueStatusDataSet GetStaleServerGroups(ISet<Guid> onlineQueueServerIds)
	{
		QueueStatusDataSet queueStatusDataSet = new GetStaleServerGroupsQueueStatusDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@onlineQueueServerIds", DAL.SubDal.IEnumerableToSqlDataRecords(onlineQueueServerIds, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		queueStatusDataSet.EnforceConstraints = false;
		FillTypedDataSet(queueStatusDataSet, new string[1] { "Status" }, "MSP_ProjQ_GetStaleServerGroups", sqlParameter);
		return queueStatusDataSet;
	}

	public QueueMessageDataSet PostMessageProcessing(bool autosetPercentComplete, int percentComplete, int popMessageId, Guid groupId)
	{
		QueueMessageDataSet queueMessageDataSet = new QueueMessageDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@autosetPercentComplete", autosetPercentComplete, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@percentComplete", percentComplete, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@popMessageId", popMessageId, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@groupId", groupId, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		queueMessageDataSet.EnforceConstraints = false;
		FillTypedDataSet(queueMessageDataSet, new string[1] { "Message" }, "MSP_ProjQ_PostMessageProcessing", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
		return queueMessageDataSet;
	}

	public int PurgeArchivedJobs(bool filterOnCorrelationId, ISet<Guid> correlationUids, bool filterOnMessageType, ISet<int> messageTypes, bool filterOnGroupState, ISet<int> groupStates, int? history)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@filterOnCorrelationId", filterOnCorrelationId, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@CorrelationUIDs", DAL.SubDal.IEnumerableToSqlDataRecords(correlationUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@filterOnMessageType", filterOnMessageType, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter4 = CreateStoredProcedureTableParameter("@messageTypes", DAL.SubDal.IEnumerableToSqlDataRecords(messageTypes, new SqlMetaData("Item", SqlDbType.Int)), "UniqueInt32Array");
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@filterOnGroupState", filterOnGroupState, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter6 = CreateStoredProcedureTableParameter("@groupStates", DAL.SubDal.IEnumerableToSqlDataRecords(groupStates, new SqlMetaData("Item", SqlDbType.Int)), "UniqueInt32Array");
		SqlParameter sqlParameter7 = DAL.SubDal.CreateStoredProcedureParameter("@history", history.HasValue ? ((object)history.Value) : DBNull.Value, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter8 = DAL.SubDal.CreateStoredProcedureParameter("@lastError", SqlDbType.Int, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_ProjQ_Purge_Archived_Jobs", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6, sqlParameter7, sqlParameter8);
		return (int)sqlParameter8.Value;
	}

	public int PurgeQueueStats(bool filterOnMsgType, ISet<int> msgTypeList)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@filterOnMsgType", filterOnMsgType, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@msgTypeList", DAL.SubDal.IEnumerableToSqlDataRecords(msgTypeList, new SqlMetaData("Item", SqlDbType.Int)), "UniqueInt32Array");
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@lastError", SqlDbType.Int, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_ProjQ_Purge_Queue_Stats", sqlParameter, sqlParameter2, sqlParameter3);
		return (int)sqlParameter3.Value;
	}

	protected int SendMessageGroup(Guid groupId, Guid correlationId, Guid? rendezvousId, int messageType, int priority, int correlationPriority, Guid serverId, Guid jobId, Guid trackingId, Guid resId, Guid jobInfoId, byte[] jobInfo, Guid ulsCorrelationId, byte[] psContextInfo, int wakeupTimeSeconds, bool forceSend, IEnumerable<QueueGroupMessagesUdtRecord> messages)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@groupId", groupId, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@correlationId", correlationId, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@rendezvousId", rendezvousId.HasValue ? ((object)rendezvousId.Value) : DBNull.Value, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@messageType", messageType, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@priority", priority, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@correlationPriority", correlationPriority, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter7 = DAL.SubDal.CreateStoredProcedureParameter("@serverId", serverId, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter8 = DAL.SubDal.CreateStoredProcedureParameter("@jobId", jobId, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter9 = DAL.SubDal.CreateStoredProcedureParameter("@trackingId", trackingId, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter10 = DAL.SubDal.CreateStoredProcedureParameter("@resId", resId, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter11 = DAL.SubDal.CreateStoredProcedureParameter("@jobInfoId", jobInfoId, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter12 = DAL.SubDal.CreateStoredProcedureParameter("@jobInfo", jobInfo, SqlDbType.VarBinary, -1, ParameterDirection.Input);
		SqlParameter sqlParameter13 = DAL.SubDal.CreateStoredProcedureParameter("@ulsCorrelationId", ulsCorrelationId, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter14 = DAL.SubDal.CreateStoredProcedureParameter("@psContextInfo", psContextInfo, SqlDbType.VarBinary, -1, ParameterDirection.Input);
		SqlParameter sqlParameter15 = DAL.SubDal.CreateStoredProcedureParameter("@wakeupTimeSeconds", wakeupTimeSeconds, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter16 = DAL.SubDal.CreateStoredProcedureParameter("@forceSend", forceSend, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter17 = CreateStoredProcedureTableParameter("@messages", QueueGroupMessagesUdtRecord.ToSqlDataRecords(messages), "QueueGroupMessages");
		SqlParameter sqlParameter18 = DAL.SubDal.CreateStoredProcedureParameter("@lastError", SqlDbType.Int, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_ProjQ_Send_Message_Group_2", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6, sqlParameter7, sqlParameter8, sqlParameter9, sqlParameter10, sqlParameter11, sqlParameter12, sqlParameter13, sqlParameter14, sqlParameter15, sqlParameter16, sqlParameter17, sqlParameter18);
		return (int)sqlParameter18.Value;
	}

	public void UnlockStaleServerGroups(out int unlockedGroupCount, ISet<Guid> onlineQueueServerIds)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@unlockedGroupCount", SqlDbType.Int, ParameterDirection.Output);
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@onlineQueueServerIds", DAL.SubDal.IEnumerableToSqlDataRecords(onlineQueueServerIds, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		ExecuteStoredProcedureNoResult("MSP_ProjQ_UnlockStaleServerGroups", sqlParameter, sqlParameter2);
		unlockedGroupCount = (int)sqlParameter.Value;
	}
}
