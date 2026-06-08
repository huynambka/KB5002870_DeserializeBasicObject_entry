using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.Errors;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

internal interface IQueueAccess
{
	IQueuePerfMon PerfMon { get; set; }

	void UpdateSettings(int sqlRetryLimit, int sqlRetryInterval);

	void GetNextGroup(out Group msgGroup, out JobTicket jobTicket, Guid serverUID);

	void ReadMessage(Group msgGroup, out Message msg);

	void ReadMessageById(Group msgGroup, int msgId, out Message msg);

	void PopMessage(Group msgGroup, Message msg);

	void BeginMessageGroup(Group msgGroup, Guid serverUID, JobTicket jobTicket, TimeSpan wakeupTime, bool forceSend);

	void SendMessage(Group msgGroup, Message msg);

	void EndMessageGroup(Group msgGroup, bool forceSend);

	void CompleteGroup(Guid groupId, Guid serverUid, Guid correlationId, bool skipLockNextAvailableGroupInCorrelation, out Group nextGroupInCorrelation, out JobTicket nextGroupJobTicket, out int unlockedGroupCount);

	int FailGroup(Guid groupId, Guid serverUid, Guid correlationId, bool skipLockNextAvailableGroupInCorrelation, out Group nextGroupInCorrelation, out JobTicket nextGroupJobTicket);

	void FailBlockGroup(Group msgGroup);

	void SkipGroup(Guid groupId, Guid serverUid, Guid correlationId, bool skipLockNextAvailableGroupInCorrelation, out Group nextGroupInCorrelation, out JobTicket nextGroupJobTicket);

	void PurgeGroup(Group msgGroup);

	QueueConstants.GroupState CancelGroup(Group msgGroup, out Guid serverId, QueueConstants.AdminAction adminAction, bool cancelSendIncomplete, bool cancelLockedForReceiving, out int unlockedGroupCount);

	void CancelGroupAndGetNextGroupInCorrelation(Guid groupId, Guid serverUid, Guid correlationId, QueueConstants.AdminAction adminAction, bool cancelSendIncomplete, bool cancelLockedForReceiving, bool skipLockNextAvailableGroupInCorrelation, out Group nextGroupInCorrelation, out JobTicket nextGroupJobTicket, out int unlockedGroupCount);

	void UnlockServerGroups(Guid serverUID, out int unlockedGroupCount);

	int CountDuplicateMessages(Group msgGroup);

	void SetGroupSleep(Group msgGroup, TimeSpan wakeupTime);

	void GetGroupInfoForUID(out Group msgGroup, out QueueConstants.GroupState state, out PSClientError error, Guid? jobUID, Guid? groupUID);

	void SetGroupState(Group msgGroup, QueueConstants.GroupState? state);

	void SetGroupAdminAction(Group msgGroup, QueueConstants.AdminAction action);

	void ArchiveGroup(Group msgGroup);

	void SetGroupErrorInfo(Group msgGroup, PSError err);

	JobTicket GetJobTicketForFailedGroup(Guid correlationUID);

	JobTicket[] GetJobTicketsForTrackingID(Guid TrackingId);

	Guid[] GetBlockedCorrelations();

	void UnblockCorrelation(Guid CorrelationUID);

	QueueConstants.GroupState CancelCorrelation(Guid? resUID, Guid correlationUID, out Group msgGroup, out Guid serverId, bool cancelSendIncomplete);

	void RetryCorrelation(Guid CorrelationUID, QueueConstants.AdminAction adminAction);

	void PurgeJobs(Guid? CorrelationUID, QueueConstants.QueueMsgType? messageType, int? history, bool purgeAllStates);

	void PurgeArchivedJobs(Guid[] CorrelationUIDs, QueueConstants.QueueMsgType[] messageTypes, QueueConstants.GroupState[] groupStates, int? history);

	object GetJobInfo(Group msgGroup);

	void SetJobInfo(Group msgGroup, object jobInfo);

	object GetQueueLocalStorage(Group msgGroup);

	void SetQueueLocalStorage(Group msgGroup, object queueLocalStorage);

	void UpdateQueueStats(Group msgGroup, QueueConstants.StatType statType);

	void PurgeQueueStats(QueueConstants.QueueMsgType[] msgTypeList);

	void UpdatePercentComplete(Group msgGroup, int percentComplete);

	int GetExpectedWaitTimeForJob(Guid? jobUID, Guid? trackingID, QueueConstants.QueueMsgType? msgType, bool hypothetical);

	int GetExpectedWaitTimeForQueuePosition(QueueConstants.QueueMsgType msgType, int queuePosition);

	DataSet GetStatusOfJobsList(Guid[] jobUIDList, Guid[] trackingIDList, Guid[] jobInfoUIDList, Guid[] resUIDList, Guid[] correlationUIDList, QueueConstants.QueueMsgType[] msgTypeList, QueueConstants.GroupState[] groupStateList, bool wantErrorInfo, int? history, DateTime? startDate, DateTime? endDate, int? rowLimit, QueueConstants.SortColumn? sortColumn, QueueConstants.SortOrder? sortOrder);

	DataSet GetQueueLocalStorageForJobs(Guid[] jobUIDList, Guid[] trackingIDList, Guid[] jobInfoUIDList, Guid[] resUIDList, Guid[] correlationUIDList, QueueConstants.QueueMsgType[] msgTypeList, QueueConstants.GroupState[] groupStateList, bool wantErrorInfo, int? history, DateTime? startDate, DateTime? endDate, int? rowLimit, QueueConstants.SortColumn? sortColumn, QueueConstants.SortOrder? sortOrder);

	DataSet GetStatusOfAllJobsForCorrelation(Guid correlationUid);

	DataSet GetStatusOfJobsListForCorrelation(Guid[] correlationUIDList);

	int GetJobCount(Guid[] correlationUIDs, QueueConstants.GroupState[] groupStates, QueueConstants.QueueMsgType[] msgTypes);

	int GetJobCountPerfMon(out int totalCount, int idMarker, out int newJobCount);

	int GetJobCountSimple(Guid correlationUID, QueueConstants.GroupState groupState, QueueConstants.QueueMsgType msgType);

	int GetPendingCountForCorrelation(Guid correlationUID);

	bool GetFailedJobForCorrelation(Guid correlationUID, out Guid jobUID, out Guid resUID);

	void AddRendezvousFilter(Guid rendezvousUID, QueueConstants.QueueMsgType rendezvousMsg, QueueConstants.QueueMsgType filteredMsg);

	void ActivateRendezvousFilter(Guid rendezvousUID);

	void RequestQueueRendezvous(Guid rendezvousUID, QueueConstants.QueueMsgType rendezvousMsg, QueueConstants.QueueMsgType msgType, QueueConstants.RendezvousState state);

	void LaunchQueueRendezvous(Guid rendezvousUID);

	void RecordQueueRendezvous(Guid rendezvousUID, QueueConstants.QueueMsgType msgType, QueueConstants.RendezvousState state);

	int AutoReleaseRendezvousMessage();

	void AutoCompleteRendezvous();

	void AutoClearRendezvous();

	int AutoClearRendezvousFilter();

	bool ValidateRendezvous(Guid rendezvousUID);

	bool JobExists(Guid correlationUid, QueueConstants.GroupState groupState, QueueConstants.QueueMsgType messageType);

	void LiftOff();

	int AlarmClock(Guid groupId);

	void GetNextBlockingGroup(out Group msgGroup, out JobTicket jobTicket, out QueueConstants.GroupState groupState);

	void UpdateUnblockAttempt(Group msgGroup, int timeOut);

	void SendMessageGroup(Group msgGroup, JobTicket jobTicket, Guid serverId, int wakeupTimeSeconds, bool forceSend, IEnumerable<Message> messages);

	void PostMessageProcessing(Group group, bool autosetPercentComplete, int percentComplete, int popMessageId, out Message message);

	IEnumerable<Group> GetSleepingGroups();

	void UnlockStaleServerGroups(out int unlockedGroupCount);

	QueueStatusDataSet GetStaleServerGroups();

	IEnumerable<Guid> GetTimedOutServers();

	int GetProcessingServerCount();

	int GetWaitingCorrelationCount();
}
