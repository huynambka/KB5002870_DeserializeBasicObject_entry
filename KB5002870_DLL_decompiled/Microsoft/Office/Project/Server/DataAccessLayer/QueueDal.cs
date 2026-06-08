using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Server.BusinessLayer.Queue;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.DataAccessLayer.Generated;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Exceptions;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class QueueDal : QueueDalBase
{
	internal QueueDal(DAL dal)
		: base(dal, DataStoreEnum.WorkingStore)
	{
	}

	public virtual int BeginMessageGroup(string prefix, Guid GroupUID, Guid CorrelationUID, Guid ResUID, Guid? RendezvousUID, int MessageType, int Priority, int correlationPriority, Guid ServerUID, Guid JobUID, Guid TrackingId, Guid JobInfoUID, byte[] jobInfo, Guid ulsCorrelationId, byte[] contextInfo, int wakeupTimeSeconds, bool forceSend)
	{
		return ExecuteStoredProcedureReturnVal(prefix + "Begin_Message_Group", DAL.SubDal.CreateStoredProcedureParameter("@GroupUID", GroupUID, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@CorrelationUID", CorrelationUID, DbType.Guid, ParameterDirection.Input), RendezvousUID.HasValue ? DAL.SubDal.CreateStoredProcedureParameter("@RendezvousUID", RendezvousUID.Value, DbType.Guid, ParameterDirection.Input) : DAL.SubDal.CreateStoredProcedureParameter("@RendezvousUID", DBNull.Value, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@MessageType", MessageType, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@Priority", Priority, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@CorrelationPriority", correlationPriority, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@ServerUID", ServerUID, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@JobUID", JobUID, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@TrackingID", TrackingId, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@ResUID", ResUID, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@JobInfoUID", JobInfoUID, DbType.Guid, ParameterDirection.Input), (jobInfo != null) ? DAL.SubDal.CreateStoredProcedureParameter("@JobInfo", jobInfo, SqlDbType.Image, ParameterDirection.Input) : DAL.SubDal.CreateStoredProcedureParameter("@JobInfo", DBNull.Value, SqlDbType.Image, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@UlsCorrelationUID", ulsCorrelationId, DbType.Guid, ParameterDirection.Input), (contextInfo != null) ? DAL.SubDal.CreateStoredProcedureParameter("@PSContextInfo", contextInfo, SqlDbType.Image, ParameterDirection.Input) : DAL.SubDal.CreateStoredProcedureParameter("@PSContextInfo", DBNull.Value, SqlDbType.Image, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@wakeupTimeSeconds", wakeupTimeSeconds, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@forceSend", forceSend, DbType.Boolean, ParameterDirection.Input));
	}

	public virtual int EndMessageGroup(string prefix, Guid GroupUID, Guid CorrelationUID, bool forceSend)
	{
		return ExecuteStoredProcedureReturnVal(prefix + "End_Message_Group", DAL.SubDal.CreateStoredProcedureParameter("@GroupUID", GroupUID, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@CorrelationUID", CorrelationUID, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@forceSend", forceSend, DbType.Boolean, ParameterDirection.Input));
	}

	public virtual int CompleteGroup(string prefix, Guid GroupUID, out int unlockedGroupCount)
	{
		unlockedGroupCount = 0;
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@unlockedGroupCount", unlockedGroupCount, DbType.Int32, ParameterDirection.Output);
		int result = ExecuteStoredProcedureReturnVal(prefix + "Complete_Group", DAL.SubDal.CreateStoredProcedureParameter("@GroupUID", GroupUID, DbType.Guid, ParameterDirection.Input), sqlParameter);
		unlockedGroupCount = Convert.ToInt32(sqlParameter.Value);
		return result;
	}

	public virtual int FailGroup(string prefix, Guid GroupUID, out int unlockedGroupCount)
	{
		unlockedGroupCount = 0;
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@unlockedGroupCount", unlockedGroupCount, DbType.Int32, ParameterDirection.Output);
		int num = -1;
		num = ExecuteStoredProcedureReturnVal(prefix + "Fail_Group", DAL.SubDal.CreateStoredProcedureParameter("@GroupUID", GroupUID, DbType.Guid, ParameterDirection.Input), sqlParameter);
		unlockedGroupCount = Convert.ToInt32(sqlParameter.Value);
		return num;
	}

	public virtual int FailBlockGroup(string prefix, Guid GroupUID)
	{
		return ExecuteStoredProcedureReturnVal(prefix + "Fail_Block_Group", DAL.SubDal.CreateStoredProcedureParameter("@GroupUID", GroupUID, DbType.Guid, ParameterDirection.Input));
	}

	public virtual int SkipGroup(string prefix, Guid GroupUID)
	{
		return ExecuteStoredProcedureReturnVal(prefix + "Skip_Group", DAL.SubDal.CreateStoredProcedureParameter("@GroupUID", GroupUID, DbType.Guid, ParameterDirection.Input));
	}

	public virtual int PurgeGroup(string prefix, Guid GroupUID)
	{
		return ExecuteStoredProcedureReturnVal(prefix + "Purge_Group", DAL.SubDal.CreateStoredProcedureParameter("@GroupUID", GroupUID, DbType.Guid, ParameterDirection.Input));
	}

	public virtual int CancelGroup(string prefix, Guid GroupUID, out int groupState, out Guid serverId, int adminAction, bool cancelSendIncomplete, bool cancelLockedForSending, out int unlockedGroupCount)
	{
		int num = -1;
		groupState = 0;
		serverId = Guid.Empty;
		unlockedGroupCount = 0;
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@groupState", groupState, DbType.Int32, ParameterDirection.Output);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@serverID", serverId, DbType.Guid, ParameterDirection.Output);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@unlockedGroupCount", unlockedGroupCount, DbType.Int32, ParameterDirection.Output);
		num = ExecuteStoredProcedureReturnVal(prefix + "Cancel_Group", DAL.SubDal.CreateStoredProcedureParameter("@GroupUID", GroupUID, DbType.Guid, ParameterDirection.Input), sqlParameter, sqlParameter2, DAL.SubDal.CreateStoredProcedureParameter("@adminAction", adminAction, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@cancelSendIncomplete", cancelSendIncomplete, DbType.Boolean, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@cancelLockedForSending", cancelLockedForSending, DbType.Boolean, ParameterDirection.Input), sqlParameter3);
		if (sqlParameter.Value is int)
		{
			groupState = (int)sqlParameter.Value;
		}
		if (sqlParameter2.Value is Guid)
		{
			serverId = (Guid)sqlParameter2.Value;
		}
		unlockedGroupCount = Convert.ToInt32(sqlParameter3.Value);
		return num;
	}

	public virtual int CancelCorrelation(string prefix, Guid? resUID, Guid correlationUID, out Guid groupUID, out int groupState, out Guid serverId, bool cancelSendIncomplete)
	{
		int num = -1;
		groupState = 0;
		groupUID = Guid.Empty;
		serverId = Guid.Empty;
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@groupUID", groupUID, DbType.Guid, ParameterDirection.Output);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@groupState", groupState, DbType.Int32, ParameterDirection.Output);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@serverID", serverId, DbType.Guid, ParameterDirection.Output);
		num = ExecuteStoredProcedureReturnVal(prefix + "Cancel_Correlation", resUID.HasValue ? DAL.SubDal.CreateStoredProcedureParameter("@resUID", resUID.Value, DbType.Guid, ParameterDirection.Input) : DAL.SubDal.CreateStoredProcedureParameter("@resUID", DBNull.Value, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@correlationUID", correlationUID, DbType.Guid, ParameterDirection.Input), sqlParameter, sqlParameter2, sqlParameter3, DAL.SubDal.CreateStoredProcedureParameter("@cancelSendIncomplete", cancelSendIncomplete, DbType.Boolean, ParameterDirection.Input));
		if (sqlParameter2.Value is int)
		{
			groupState = (int)sqlParameter2.Value;
		}
		if (sqlParameter.Value is Guid)
		{
			groupUID = (Guid)sqlParameter.Value;
		}
		if (sqlParameter3.Value is Guid)
		{
			serverId = (Guid)sqlParameter3.Value;
		}
		return num;
	}

	public virtual DataSet GetGroupInfoForUID(string prefix, Guid? JobUID, Guid? GroupUID)
	{
		DataSet dataSet = new DataSet();
		dataSet.Locale = CultureInfo.InvariantCulture;
		FillTypedDataSet(dataSet, new string[0], prefix + "Get_Group_Info_For_UID", JobUID.HasValue ? DAL.SubDal.CreateStoredProcedureParameter("@JobUID", JobUID.Value, DbType.Guid, ParameterDirection.Input) : DAL.SubDal.CreateStoredProcedureParameter("@JobUID", DBNull.Value, DbType.Guid, ParameterDirection.Input), GroupUID.HasValue ? DAL.SubDal.CreateStoredProcedureParameter("@GroupUID", GroupUID.Value, DbType.Guid, ParameterDirection.Input) : DAL.SubDal.CreateStoredProcedureParameter("@GroupUID", DBNull.Value, DbType.Guid, ParameterDirection.Input));
		if (dataSet != null)
		{
			dataSet.Tables[0].TableName = "Group";
		}
		return dataSet;
	}

	public virtual DataSet GetJobTicketForFailedGroup(string prefix, Guid CorrelationUID)
	{
		DataSet dataSet = new DataSet();
		dataSet.Locale = CultureInfo.InvariantCulture;
		FillTypedDataSet(dataSet, new string[0], prefix + "Get_JobTicket_For_Failed_Group", DAL.SubDal.CreateStoredProcedureParameter("@CorrelationUID", CorrelationUID, DbType.Guid, ParameterDirection.Input));
		if (dataSet != null)
		{
			dataSet.Tables[0].TableName = "Group";
		}
		return dataSet;
	}

	public virtual DataSet LockNextAvailableGroup(string prefix, Guid ServerUID)
	{
		DataSet dataSet = new DataSet();
		dataSet.Locale = CultureInfo.InvariantCulture;
		try
		{
			FillTypedDataSet(dataSet, new string[0], prefix + "Lock_Next_Available_Group_With_Timeout", 90, DAL.SubDal.CreateStoredProcedureParameter("@ServerUID", ServerUID, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@machineName", Environment.MachineName, DbType.String, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@serviceName", ((SPPersistedObject)_dal.Context.SharedApplication).Id.ToString(null, CultureInfo.InvariantCulture), DbType.String, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@lockTimeoutMilliseconds", 90000, DbType.Int32, ParameterDirection.Input));
		}
		catch (SqlException ex)
		{
			if (ex.State == 2)
			{
				throw new SqlApplicationLockFailureException("Error getting application lock in LockNextAvailableGroup", ex);
			}
			throw;
		}
		if (dataSet != null)
		{
			dataSet.Tables[0].PrimaryKey = new DataColumn[1] { dataSet.Tables[0].Columns["GRP_UID"] };
			dataSet.Tables[0].TableName = "Group";
		}
		return dataSet;
	}

	public DataSet LockNextAvailableGroupInCorrelation(string prefix, Guid ServerUID, Guid correlationId)
	{
		DataSet dataSet = new DataSet();
		dataSet.Locale = CultureInfo.InvariantCulture;
		FillTypedDataSet(dataSet, new string[0], prefix + "Lock_Next_Available_Group_In_Correlation", 90, DAL.SubDal.CreateStoredProcedureParameter("@ServerUID", ServerUID, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@correlationId", correlationId, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@machineName", Environment.MachineName, DbType.String, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@serviceName", ((SPPersistedObject)_dal.Context.SharedApplication).Id.ToString(null, CultureInfo.InvariantCulture), DbType.String, ParameterDirection.Input));
		if (dataSet != null)
		{
			dataSet.Tables[0].PrimaryKey = new DataColumn[1] { dataSet.Tables[0].Columns["GRP_UID"] };
			dataSet.Tables[0].TableName = "Group";
		}
		return dataSet;
	}

	public virtual DataSet GetNextBlockingGroup(string prefix)
	{
		DataSet dataSet = new DataSet();
		dataSet.Locale = CultureInfo.InvariantCulture;
		FillTypedDataSet(dataSet, new string[0], prefix + "Get_Next_Blocking_Group");
		if (dataSet != null)
		{
			dataSet.Tables[0].PrimaryKey = new DataColumn[1] { dataSet.Tables[0].Columns["GRP_UID"] };
			dataSet.Tables[0].TableName = "Group";
		}
		return dataSet;
	}

	public virtual int PopMessage(string prefix, int MessageID, Guid GroupUID)
	{
		return ExecuteStoredProcedureReturnVal(prefix + "Pop_Message", DAL.SubDal.CreateStoredProcedureParameter("@MessageID", MessageID, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@GroupUID", GroupUID, DbType.Guid, ParameterDirection.Input));
	}

	public virtual DataSet ReadMessage(string prefix, Guid GroupUID)
	{
		DataSet dataSet = new DataSet();
		dataSet.Locale = CultureInfo.InvariantCulture;
		FillTypedDataSet(dataSet, new string[0], prefix + "Read_Message", DAL.SubDal.CreateStoredProcedureParameter("@GroupUID", GroupUID, DbType.Guid, ParameterDirection.Input));
		if (dataSet != null)
		{
			dataSet.Tables[0].PrimaryKey = new DataColumn[1] { dataSet.Tables[0].Columns["MSG_ID"] };
			dataSet.Tables[0].TableName = "Message";
		}
		return dataSet;
	}

	public virtual DataSet ReadMessageById(string prefix, Guid GroupUID, int MsgId)
	{
		DataSet dataSet = new DataSet();
		dataSet.Locale = CultureInfo.InvariantCulture;
		FillTypedDataSet(dataSet, new string[0], prefix + "Read_Message_By_ID", DAL.SubDal.CreateStoredProcedureParameter("@GroupUID", GroupUID, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@MsgID", MsgId, DbType.Int32, ParameterDirection.Input));
		if (dataSet != null)
		{
			dataSet.Tables[0].PrimaryKey = new DataColumn[1] { dataSet.Tables[0].Columns["MSG_ID"] };
			dataSet.Tables[0].TableName = "Message";
		}
		return dataSet;
	}

	public virtual int SendMessage(string prefix, int MessageID, Guid GroupUID, string BodyType, byte[] MessageBody)
	{
		return ExecuteStoredProcedureReturnVal(prefix + "Send_Message", DAL.SubDal.CreateStoredProcedureParameter("@MessageID", MessageID, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@GroupUID", GroupUID, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@BodyType", BodyType, DbType.String, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@MessageBody", MessageBody, SqlDbType.Image, ParameterDirection.Input));
	}

	public virtual int SetGroupErrorInfo(string prefix, Guid GroupUID, string errorObject)
	{
		return ExecuteStoredProcedureReturnVal(prefix + "Set_Group_Error_Info", DAL.SubDal.CreateStoredProcedureParameter("@GroupUID", GroupUID, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@errorObject", errorObject, DbType.AnsiString, ParameterDirection.Input));
	}

	public virtual int SetGroupState(string prefix, Guid GroupUID, int? State)
	{
		return ExecuteStoredProcedureReturnVal(prefix + "Set_Group_State", DAL.SubDal.CreateStoredProcedureParameter("@GroupUID", GroupUID, DbType.Guid, ParameterDirection.Input), State.HasValue ? DAL.SubDal.CreateStoredProcedureParameter("@State", State.Value, DbType.Int32, ParameterDirection.Input) : DAL.SubDal.CreateStoredProcedureParameter("@State", DBNull.Value, DbType.Int32, ParameterDirection.Input));
	}

	public virtual int SetGroupAdminAction(string prefix, Guid GroupUID, int lastAction)
	{
		return ExecuteStoredProcedureReturnVal(prefix + "Set_Group_Admin_Action", DAL.SubDal.CreateStoredProcedureParameter("@GroupUID", GroupUID, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@lastAction", lastAction, DbType.Int32, ParameterDirection.Input));
	}

	public virtual int ArchiveGroup(string prefix, Guid GroupUID)
	{
		return ExecuteStoredProcedureReturnVal(prefix + "Archive_Group", DAL.SubDal.CreateStoredProcedureParameter("@GroupUID", GroupUID, DbType.Guid, ParameterDirection.Input));
	}

	public virtual int UnlockServerGroups(string prefix, Guid ServerUID, out int unlockedGroupCount)
	{
		unlockedGroupCount = 0;
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@unlockedGroupCount", unlockedGroupCount, DbType.Int32, ParameterDirection.Output);
		int result = ExecuteStoredProcedureReturnVal(prefix + "Unlock_Server_Groups", DAL.SubDal.CreateStoredProcedureParameter("@ServerUID", ServerUID, DbType.Guid, ParameterDirection.Input), sqlParameter);
		unlockedGroupCount = Convert.ToInt32(sqlParameter.Value);
		return result;
	}

	public virtual int CountExtraMessages(string prefix, Guid GroupUID, Guid CorrelationUID, int MessageType)
	{
		return (int)ExecuteStoredProcedureScalar(prefix + "Count_Extra_Messages", DAL.SubDal.CreateStoredProcedureParameter("@GroupUID", GroupUID, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@CorrelationUID", CorrelationUID, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@MessageType", MessageType, DbType.Int32, ParameterDirection.Input));
	}

	public virtual int SetGroupSleep(string prefix, Guid GroupUID, int wakeupTimeSeconds)
	{
		return ExecuteStoredProcedureReturnVal(prefix + "Set_Group_Sleep", DAL.SubDal.CreateStoredProcedureParameter("@GroupUID", GroupUID, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@wakeupTimeSeconds", wakeupTimeSeconds, DbType.Int32, ParameterDirection.Input));
	}

	public virtual int UnblockCorrelation(string prefix, Guid CorrelationUID)
	{
		return ExecuteStoredProcedureReturnVal(prefix + "Unblock_Correlation", DAL.SubDal.CreateStoredProcedureParameter("@CorrelationUID", CorrelationUID, DbType.Guid, ParameterDirection.Input));
	}

	public virtual int RetryCorrelation(string prefix, Guid CorrelationUID, int adminAction)
	{
		return ExecuteStoredProcedureReturnVal(prefix + "Retry_Correlation", DAL.SubDal.CreateStoredProcedureParameter("@CorrelationUID", CorrelationUID, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@adminAction", adminAction, DbType.Int32, ParameterDirection.Input));
	}

	public virtual int PurgeJobs(string prefix, Guid? CorrelationUID, int? messageType, int? history, bool purgeAllStates)
	{
		return ExecuteStoredProcedureReturnVal(prefix + "Purge_Jobs", CorrelationUID.HasValue ? DAL.SubDal.CreateStoredProcedureParameter("@CorrelationUID", CorrelationUID.Value, DbType.Guid, ParameterDirection.Input) : DAL.SubDal.CreateStoredProcedureParameter("@CorrelationUID", DBNull.Value, DbType.Guid, ParameterDirection.Input), messageType.HasValue ? DAL.SubDal.CreateStoredProcedureParameter("@messageType", messageType.Value, DbType.Int32, ParameterDirection.Input) : DAL.SubDal.CreateStoredProcedureParameter("@messageType", DBNull.Value, DbType.Int32, ParameterDirection.Input), history.HasValue ? DAL.SubDal.CreateStoredProcedureParameter("@history", history.Value, DbType.Int32, ParameterDirection.Input) : DAL.SubDal.CreateStoredProcedureParameter("@history", DBNull.Value, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@purgeAllStates", purgeAllStates, DbType.Boolean, ParameterDirection.Input));
	}

	public int PurgeArchiveJobs(IEnumerable<Guid> CorrelationUIDs, IEnumerable<QueueConstants.QueueMsgType> messageTypes, IEnumerable<QueueConstants.GroupState> groupStates, int? history)
	{
		bool filterOnCorrelationId = CorrelationUIDs?.Any() ?? false;
		bool filterOnMessageType = messageTypes?.Any() ?? false;
		bool filterOnGroupState = groupStates?.Any() ?? false;
		return PurgeArchivedJobs(filterOnCorrelationId, CorrelationUIDs.ToSafeSet(), filterOnMessageType, messageTypes.ToSafeIntSet(), filterOnGroupState, groupStates.ToSafeIntSet(), history);
	}

	public int PurgeQueueStats(IEnumerable<QueueConstants.QueueMsgType> msgTypeList)
	{
		bool filterOnMsgType = msgTypeList?.Any() ?? false;
		return PurgeQueueStats(filterOnMsgType, msgTypeList.ToSafeIntSet());
	}

	public virtual DataSet GetJobTicketsForTrackingID(string prefix, Guid TrackingId)
	{
		DataSet dataSet = new DataSet();
		dataSet.Locale = CultureInfo.InvariantCulture;
		FillTypedDataSet(dataSet, new string[0], prefix + "Get_JobTickets_For_TrackingID", DAL.SubDal.CreateStoredProcedureParameter("@TrackingID", TrackingId, DbType.Guid, ParameterDirection.Input));
		if (dataSet != null)
		{
			dataSet.Tables[0].TableName = "Group";
		}
		return dataSet;
	}

	public virtual DataSet GetBlockedCorrelations(string prefix)
	{
		DataSet dataSet = new DataSet();
		dataSet.Locale = CultureInfo.InvariantCulture;
		FillTypedDataSet(dataSet, new string[0], prefix + "Get_Blocked_Correlations");
		if (dataSet != null)
		{
			dataSet.Tables[0].TableName = "Group";
		}
		return dataSet;
	}

	public virtual DataSet GetJobInfo(string prefix, Guid GroupUID)
	{
		DataSet dataSet = new DataSet();
		dataSet.Locale = CultureInfo.InvariantCulture;
		FillTypedDataSet(dataSet, new string[0], prefix + "Get_Job_Info", DAL.SubDal.CreateStoredProcedureParameter("@GroupUID", GroupUID, DbType.Guid, ParameterDirection.Input));
		if (dataSet != null)
		{
			dataSet.Tables[0].TableName = "Group";
		}
		return dataSet;
	}

	public virtual int UpdateJobInfo(string prefix, Guid GroupUID, byte[] jobInfo)
	{
		int num = -1;
		SqlParameter sqlParameter = null;
		sqlParameter = ((jobInfo == null) ? DAL.SubDal.CreateStoredProcedureParameter("@JobInfo", DBNull.Value, SqlDbType.Image, ParameterDirection.Input) : DAL.SubDal.CreateStoredProcedureParameter("@JobInfo", jobInfo, SqlDbType.Image, ParameterDirection.Input));
		return ExecuteStoredProcedureReturnVal(prefix + "Update_Job_Info", DAL.SubDal.CreateStoredProcedureParameter("@GroupUID", GroupUID, DbType.Guid, ParameterDirection.Input), sqlParameter);
	}

	public virtual DataSet GetQueueLocalStorage(string prefix, Guid GroupUID)
	{
		DataSet dataSet = null;
		dataSet = new DataSet();
		dataSet.Locale = CultureInfo.InvariantCulture;
		FillTypedDataSet(dataSet, new string[0], prefix + "Get_Queue_Local_Storage", DAL.SubDal.CreateStoredProcedureParameter("@GroupUID", GroupUID, DbType.Guid, ParameterDirection.Input));
		if (dataSet != null)
		{
			dataSet.Tables[0].TableName = "Group";
		}
		return dataSet;
	}

	public virtual int UpdateQueueLocalStorage(string prefix, Guid GroupUID, byte[] queueLocalStorage)
	{
		int num = -1;
		SqlParameter sqlParameter = null;
		sqlParameter = ((queueLocalStorage == null) ? DAL.SubDal.CreateStoredProcedureParameter("@QueueLocalStorage", DBNull.Value, SqlDbType.Image, ParameterDirection.Input) : DAL.SubDal.CreateStoredProcedureParameter("@QueueLocalStorage", queueLocalStorage, SqlDbType.Image, ParameterDirection.Input));
		return ExecuteStoredProcedureReturnVal(prefix + "Update_Queue_Local_Storage", DAL.SubDal.CreateStoredProcedureParameter("@GroupUID", GroupUID, DbType.Guid, ParameterDirection.Input), sqlParameter);
	}

	public virtual int UpdateQueueStatsProcessingTime(string prefix, Guid groupUID)
	{
		return ExecuteStoredProcedureReturnVal(prefix + "Update_Queue_Stats_Processing_Time", DAL.SubDal.CreateStoredProcedureParameter("@groupUID", groupUID, DbType.Guid, ParameterDirection.Input));
	}

	public virtual int UpdatePercentComplete(string prefix, Guid groupUID, int percentComplete)
	{
		return ExecuteStoredProcedureReturnVal(prefix + "Update_Percent_Complete", DAL.SubDal.CreateStoredProcedureParameter("@groupUID", groupUID, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@percentComplete", percentComplete, DbType.Int32, ParameterDirection.Input));
	}

	public virtual int GetExpectedWaitTimeForJob(string prefix, Guid? jobUID, Guid? TrackingId, int? msgType, bool hypothetical)
	{
		int num = 0;
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@expectedTime", 0, DbType.Int32, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult(prefix + "Get_Expected_Wait_Time_For_Job", jobUID.HasValue ? DAL.SubDal.CreateStoredProcedureParameter("@jobUID", jobUID.Value, DbType.Guid, ParameterDirection.Input) : DAL.SubDal.CreateStoredProcedureParameter("@jobUID", DBNull.Value, DbType.Guid, ParameterDirection.Input), TrackingId.HasValue ? DAL.SubDal.CreateStoredProcedureParameter("@TrackingID", TrackingId.Value, DbType.Guid, ParameterDirection.Input) : DAL.SubDal.CreateStoredProcedureParameter("@TrackingID", DBNull.Value, DbType.Guid, ParameterDirection.Input), msgType.HasValue ? DAL.SubDal.CreateStoredProcedureParameter("@msgType", msgType.Value, DbType.Int32, ParameterDirection.Input) : DAL.SubDal.CreateStoredProcedureParameter("@msgType", DBNull.Value, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@hypothetical", hypothetical, DbType.Boolean, ParameterDirection.Input), sqlParameter);
		return (int)sqlParameter.Value;
	}

	public virtual int GetExpectedWaitTimeForQueuePosition(string prefix, int msgType, int qidValue)
	{
		int num = 0;
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@expectedTime", 0, DbType.Int32, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult(prefix + "Get_Expected_Wait_Time_For_QPOS", DAL.SubDal.CreateStoredProcedureParameter("@msgType", msgType, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@qidValue", qidValue, DbType.Int32, ParameterDirection.Input), sqlParameter);
		return (int)sqlParameter.Value;
	}

	public DataSet GetStatusOfJobsList(IEnumerable<Guid> jobUIDList, IEnumerable<Guid> trackingIDList, IEnumerable<Guid> jobInfoUIDList, IEnumerable<Guid> resUIDList, IEnumerable<Guid> correlationUIDList, IEnumerable<QueueConstants.QueueMsgType> msgTypeList, IEnumerable<QueueConstants.GroupState> groupStateList, bool wantErrorInfo, int? history, DateTime? utcStartDate, DateTime? utcEndDate, int? rowLimit, int? sortColumn, int? sortOrder, bool wantJobsQLS)
	{
		bool filterOnJobId = jobUIDList?.Any() ?? false;
		bool filterOnTrackingId = trackingIDList?.Any() ?? false;
		bool filterOnJobInfoId = jobInfoUIDList?.Any() ?? false;
		bool filterOnResId = resUIDList?.Any() ?? false;
		bool filterOnCorrelationId = correlationUIDList?.Any() ?? false;
		bool filterOnMsgType = msgTypeList?.Any() ?? false;
		bool filterOnGroupState = groupStateList?.Any() ?? false;
		return GetStatusOfJobsList(filterOnJobId, jobUIDList.ToSafeSet(), filterOnTrackingId, trackingIDList.ToSafeSet(), filterOnJobInfoId, jobInfoUIDList.ToSafeSet(), filterOnResId, resUIDList.ToSafeSet(), filterOnCorrelationId, correlationUIDList.ToSafeSet(), filterOnMsgType, msgTypeList.ToSafeIntSet(), filterOnGroupState, groupStateList.ToSafeIntSet(), wantErrorInfo, history, utcStartDate, utcEndDate, rowLimit, sortColumn, sortOrder, wantJobsQls: false);
	}

	public virtual DataSet GetStatusOfAllJobsForCorrelation(string prefix, Guid correlationUid)
	{
		DataSet dataSet = new DataSet();
		dataSet.Locale = CultureInfo.InvariantCulture;
		FillTypedDataSet(dataSet, new string[0], prefix + "Get_Status_Of_All_Jobs_For_Correlation", DAL.SubDal.CreateStoredProcedureParameter("@correlationUid", correlationUid, DbType.Guid, ParameterDirection.Input));
		if (dataSet != null)
		{
			dataSet.Tables[0].TableName = "Status";
		}
		return dataSet;
	}

	public int GetJobCount(IEnumerable<Guid> correlationUIDs, IEnumerable<QueueConstants.GroupState> groupStates, IEnumerable<QueueConstants.QueueMsgType> msgTypes)
	{
		bool filterOnCorrelationId = correlationUIDs?.Any() ?? false;
		bool filterOnGroupState = groupStates?.Any() ?? false;
		bool filterOnMsgType = msgTypes?.Any() ?? false;
		return GetJobCount(filterOnCorrelationId, correlationUIDs.ToSafeSet(), filterOnGroupState, groupStates.ToSafeIntSet(), filterOnMsgType, msgTypes.ToSafeIntSet());
	}

	public virtual void GetJobCountPerfMon(string prefix, out int totalCount, int idMarker, out int newJobCount, out int newIdMarker)
	{
		totalCount = 0;
		newJobCount = 0;
		newIdMarker = -1;
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@totalCount", totalCount, DbType.Int32, ParameterDirection.Output);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@newJobCount", newJobCount, DbType.Int32, ParameterDirection.Output);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@newIdMarker", newIdMarker, DbType.Int32, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult(prefix + "Get_Job_Count_PerfMon", sqlParameter, DAL.SubDal.CreateStoredProcedureParameter("@idMarker", idMarker, DbType.Int32, ParameterDirection.Input), sqlParameter2, sqlParameter3);
		totalCount = (int)sqlParameter.Value;
		newJobCount = (int)sqlParameter2.Value;
		newIdMarker = (int)sqlParameter3.Value;
	}

	public virtual int GetJobCountSimple(string prefix, Guid correlationUID, int groupState, int msgType)
	{
		return (int)ExecuteStoredProcedureScalar(prefix + "Get_Job_Count_Simple", DAL.SubDal.CreateStoredProcedureParameter("@correlationID", correlationUID, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@groupState", groupState, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@msgType", msgType, DbType.Int32, ParameterDirection.Input));
	}

	public virtual int GetPendingCountForCorrelation(string prefix, Guid correlationUID)
	{
		return (int)ExecuteStoredProcedureScalar(prefix + "Get_Pending_Count_For_Correlation", DAL.SubDal.CreateStoredProcedureParameter("@correlationID", correlationUID, DbType.Guid, ParameterDirection.Input));
	}

	public virtual void GetFailedJobForCorrelation(string prefix, Guid correlationUID, out Guid failedJobUID, out Guid failedJobOwner)
	{
		failedJobUID = Guid.Empty;
		failedJobOwner = Guid.Empty;
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@failedJobUID", failedJobUID, DbType.Guid, ParameterDirection.Output);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@failedJobOwner", failedJobOwner, DbType.Guid, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult(prefix + "Get_Failed_JobID_For_Correlation", DAL.SubDal.CreateStoredProcedureParameter("@correlationID", correlationUID, DbType.Guid, ParameterDirection.Input), sqlParameter, sqlParameter2);
		if (sqlParameter.Value is Guid)
		{
			failedJobUID = (Guid)sqlParameter.Value;
		}
		if (sqlParameter2.Value is Guid)
		{
			failedJobOwner = (Guid)sqlParameter2.Value;
		}
	}

	public virtual int AddRendezvousFilter(string prefix, Guid rendezvousUID, int rendezvousMsg, int filteredMsg)
	{
		return ExecuteStoredProcedureReturnVal(prefix + "Add_Rendezvous_Filter", DAL.SubDal.CreateStoredProcedureParameter("@rendezvousUID", rendezvousUID, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@rendezvousMsg", rendezvousMsg, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@filteredMsg", filteredMsg, DbType.Int32, ParameterDirection.Input));
	}

	public virtual int AutoReleaseRendezvousMessage(string prefix, out int unlockedGroupCount)
	{
		unlockedGroupCount = 0;
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@unlockedGroupCount", unlockedGroupCount, DbType.Int32, ParameterDirection.Output);
		bool flag = OptimizeAutoReleaseRendezvousMessageDatabaseUpgrade.IsInstalled(_dal);
		string storedProcedureName = string.Format("{0}{1}", prefix, flag ? "Auto_Release_Rendezvous_MessageOptimized" : "Auto_Release_Rendezvous_Message");
		int result = ExecuteStoredProcedureReturnVal(storedProcedureName, sqlParameter);
		unlockedGroupCount = Convert.ToInt32(sqlParameter.Value);
		return result;
	}

	public virtual int AutoCompleteRendezvous(string prefix, int queueId)
	{
		return ExecuteStoredProcedureReturnVal(prefix + "Auto_Complete_Rendezvous", DAL.SubDal.CreateStoredProcedureParameter("@queueId", queueId, DbType.Int32, ParameterDirection.Input));
	}

	public virtual int AutoClearRendezvous(string prefix)
	{
		return ExecuteStoredProcedureReturnVal(prefix + "Auto_Clear_Rendezvous");
	}

	public virtual int AutoClearRendezvousFilter(string prefix, out int currentFilteredGroupCount)
	{
		currentFilteredGroupCount = 0;
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@currentFilteredGroupCount", currentFilteredGroupCount, DbType.Int32, ParameterDirection.Output);
		int result = ExecuteStoredProcedureReturnVal(prefix + "Auto_Clear_Rendezvous_Filter", sqlParameter);
		currentFilteredGroupCount = Convert.ToInt32(sqlParameter.Value);
		return result;
	}

	public virtual int ActivateRendezvousFilter(string prefix, Guid rendezvousUID)
	{
		return ExecuteStoredProcedureReturnVal(prefix + "Activate_Rendezvous_Filter", DAL.SubDal.CreateStoredProcedureParameter("@rendezvousUID", rendezvousUID, DbType.Guid, ParameterDirection.Input));
	}

	public virtual bool ValidateRendezvous(string prefix, Guid rendezvousUID)
	{
		bool flag = false;
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@isValid", flag, DbType.Boolean, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult(prefix + "Validate_Rendezvous", DAL.SubDal.CreateStoredProcedureParameter("@rendezvousUID", rendezvousUID, DbType.Guid, ParameterDirection.Input), sqlParameter);
		return (bool)sqlParameter.Value;
	}

	public virtual int RecordQueueRendezvous(string prefix, Guid rendezvousUID, int msgType, int queueId, int state)
	{
		return ExecuteStoredProcedureReturnVal(prefix + "Record_Queue_Rendezvous", DAL.SubDal.CreateStoredProcedureParameter("@rendezvousUID", rendezvousUID, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@msgType", msgType, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@queueID", queueId, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@state", state, DbType.Int32, ParameterDirection.Input));
	}

	public virtual int RequestQueueRendezvous(string prefix, Guid rendezvousUID, int rendezvousMsg, int msgType, int queueId, int state)
	{
		return ExecuteStoredProcedureReturnVal(prefix + "Request_Queue_Rendezvous", DAL.SubDal.CreateStoredProcedureParameter("@rendezvousUID", rendezvousUID, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@rendezvousMsg", rendezvousMsg, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@msgType", msgType, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@queueID", queueId, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@state", state, DbType.Int32, ParameterDirection.Input));
	}

	public virtual int LaunchQueueRendezvous(string prefix, Guid rendezvousUID)
	{
		return ExecuteStoredProcedureReturnVal(prefix + "Launch_Queue_Rendezvous", DAL.SubDal.CreateStoredProcedureParameter("@rendezvousUID", rendezvousUID, DbType.Guid, ParameterDirection.Input));
	}

	public virtual int LiftOff(string prefix)
	{
		return ExecuteStoredProcedureReturnVal(prefix + "Lift_Off");
	}

	public virtual int AlarmClock(string prefix, Guid groupId, out int unlockedGroupCount)
	{
		unlockedGroupCount = 0;
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@unlockedGroupCount", unlockedGroupCount, DbType.Int32, ParameterDirection.Output);
		int result = ExecuteStoredProcedureReturnVal(prefix + "Alarm_Clock", DAL.SubDal.CreateStoredProcedureParameter("@groupId", groupId, DbType.Guid, ParameterDirection.Input), sqlParameter);
		unlockedGroupCount = Convert.ToInt32(sqlParameter.Value);
		return result;
	}

	public virtual DataSet GetSleepingGroups(string prefix)
	{
		DataSet dataSet = new DataSet();
		dataSet.Locale = CultureInfo.InvariantCulture;
		FillTypedDataSet(dataSet, new string[0], prefix + "Get_Sleeping_Groups");
		return dataSet;
	}

	public virtual int UpdateUnblockAttempt(string prefix, Guid GroupUID, int unblockTimeOut)
	{
		return ExecuteStoredProcedureReturnVal(prefix + "Update_Unblock_Attempt", DAL.SubDal.CreateStoredProcedureParameter("@GroupUID", GroupUID, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@UnblockTimeOut", unblockTimeOut, DbType.Int32, ParameterDirection.Input));
	}

	public void SendMessageGroup(string prefix, Group msgGroup, JobTicket jobTicket, Guid serverId, int wakeupTimeSeconds, bool forceSend, IEnumerable<Message> messages)
	{
		QueueGroupMessagesUdtRecord record = new QueueGroupMessagesUdtRecord();
		int num = SendMessageGroup(msgGroup.GroupId, msgGroup.CorrelationId, msgGroup.RendezvousId, (int)msgGroup.MessageType, (int)msgGroup.Priority, (int)msgGroup.CorrelationPriority, serverId, jobTicket.JobUID, jobTicket.TrackingId, msgGroup.ResId, jobTicket.JobInfoUID, jobTicket.JobInfoBytes, msgGroup.ContextInfo.UlsCorrelationUid, msgGroup.ContextInfoBytes, wakeupTimeSeconds, forceSend, messages.Select(delegate(Message message2)
		{
			record.MSG_ID = message2.MessageId;
			record.MSG_QUEUE_BODY = message2.MessageBytes;
			record.MSG_QUEUE_BODY_TYPE = message2.BodyType.ToString();
			return record;
		}));
		switch (num)
		{
		case -1:
		{
			_dal.Context.Error.AddGeneralErrorTag(1671382u, ULSCat.msoulscat_PS_QueueJobHandler, "Queue", PSErrorID.GeneralQueueCorrelationBlocked, msgGroup.CorrelationId, jobTicket.JobUID, msgGroup.MessageType);
			GetFailedJobForCorrelation(prefix, msgGroup.CorrelationId, out var failedJobUID, out var failedJobOwner);
			string message = string.Format(CultureInfo.InvariantCulture, "correlation {0} is blocked by a failed job uid {1}, owner {2}", new object[3] { msgGroup.CorrelationId, failedJobUID, failedJobOwner });
			throw new CorrelationBlockedException(message);
		}
		default:
			throw new QueueException(string.Format(CultureInfo.InvariantCulture, "BeginMessageGroup failed with error {0}", new object[1] { num }));
		case 0:
			break;
		}
	}

	public virtual bool MessageHasBeenProcessed(int messageId, Guid groupUID)
	{
		int num = (int)ExecuteStoredProcedureScalar("MSP_QUEUE_BK_RECORD_EXISTS", DAL.SubDal.CreateStoredProcedureParameter("@messageID", messageId, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@groupUID", groupUID, DbType.Guid, ParameterDirection.Input));
		return num > 0;
	}

	public virtual int RecordMessage(int messageId, Guid groupUID)
	{
		return ExecuteStoredProcedureNoResult("MSP_QUEUE_ADD_BK_RECORD", DAL.SubDal.CreateStoredProcedureParameter("@messageID", messageId, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@groupUID", groupUID, DbType.Guid, ParameterDirection.Input));
	}

	public virtual int CleanupBookkeeping(Guid groupUID)
	{
		return ExecuteStoredProcedureNoResult("MSP_CLEAR_BK_RECORDS", DAL.SubDal.CreateStoredProcedureParameter("@groupUID", groupUID, DbType.Guid, ParameterDirection.Input));
	}

	public bool JobExists(Guid correlationUid, QueueConstants.GroupState groupState, QueueConstants.QueueMsgType messageType)
	{
		if (correlationUid == Guid.Empty)
		{
			throw new ArgumentException("correlationUid shouldn't be empty", "correlatoinUid");
		}
		string cmdText = "\r\nIF EXISTS (\r\n\tSELECT GRP_QUEUE_ID\r\n\t   FROM pjdraft.MSP_TVF_QUEUE_PROJECT_GROUP(@siteId)\r\n\t   WHERE GRP_QUEUE_STATE=@groupState\r\n\t\t AND GRP_QUEUE_MESSAGE_TYPE=@groupMessageType\r\n\t\t AND CORRELATION_UID=@correlationUid)\r\n\r\nBEGIN\r\n\tSELECT 1 AS ReturnValue\r\nEND\r\nELSE BEGIN\r\n\tSELECT 0 as ReturnValue\r\nEND";
		using (SqlCommand sqlCommand = new SqlCommand(cmdText))
		{
			sqlCommand.Parameters.Add(new SqlParameter("@siteId", _dal.Context.SiteId));
			sqlCommand.Parameters.Add(new SqlParameter("@groupState", groupState));
			sqlCommand.Parameters.Add(new SqlParameter("@groupMessageType", messageType));
			sqlCommand.Parameters.Add(new SqlParameter("@correlationUid", correlationUid));
			int num = (int)ExecuteCommandScalar(sqlCommand);
			if (num > 0)
			{
				return true;
			}
		}
		return false;
	}
}
