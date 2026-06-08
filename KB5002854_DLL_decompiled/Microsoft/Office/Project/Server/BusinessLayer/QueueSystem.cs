using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.ServiceModel;
using System.Text;
using System.Web;
using System.Web.Services.Protocols;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.Queue;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Errors;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class QueueSystem : BusinessObject
{
	private const int oneWeek = 168;

	private const int maxRows = 500;

	private static readonly Guid ResourceCapacityTimeRangeCorelationUid = new Guid("{0B4F770D-8874-465D-AD51-6973F0F72F94}");

	internal static readonly Guid AdSyncMessageCorelationUid = new Guid("{711BAA26-265C-41d3-A1F9-5E964D7A762D}");

	private static readonly Guid EpmRefreshCorelationUid = new Guid("{62A8B71A-D6BD-4d8e-BEBE-A85776EB010D}");

	private static readonly Guid WssRefreshCorelationUid = new Guid("{F5F77175-5D03-4958-9E4D-DC61FA02A3DF}");

	private static readonly Guid TSRefreshCorelationUid = new Guid("{1B9E2885-2AD0-4b7e-9FDB-5417EC76F2D9}");

	private static readonly Guid rdsFiscalPeriodsTCorrelationGuid = new Guid("{F820A4F1-866B-4194-AEB4-01B8A8B6D210}");

	private static readonly Guid rdsCommitedDecisionsSyncCorrelationGuid = new Guid("{B12E86AF-58BB-4bdb-8E38-E38B8547B9F2}");

	private static readonly Guid QueueCleanupCorrelationUid = new Guid("{6C86D1DF-B1E1-4e96-9EA6-EBAB6CBFF374}");

	private Security _securityWorkerObject;

	public Security GetSecurityWorkerObject()
	{
		if (_securityWorkerObject == null)
		{
			_securityWorkerObject = new Security(_context);
		}
		return _securityWorkerObject;
	}

	public QueueSystem(IPlatformContext context)
		: base(context)
	{
	}

	public Sender GetQueueSender()
	{
		return new Sender(_context, PSUtility.NewSequentialUid());
	}

	internal QueueServiceProxy GetQueueServiceProxy(Guid? serverId = null)
	{
		return QueueServiceProxy.GetInstance(((SPPersistedObject)_context.SharedApplication).Id, serverId);
	}

	public void CancelJobAndCorrelation(Guid jobId, bool cancelSendIncompleteJobs)
	{
		CancelJob(jobId, cancelCorrelationJobs: true, cancelSendIncompleteJobs);
	}

	public void CancelJob(Guid jobUID, bool cancelCorrelationJobs, bool cancelSendIncompleteJobs)
	{
		try
		{
			_context.Error.SendTraceTag(947152487u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] [PSI] CancelJob({0},{1},{2})", jobUID, cancelCorrelationJobs.ToString(), cancelSendIncompleteJobs.ToString());
			try
			{
				if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Verbose))
				{
					string text = string.Empty;
					string text2 = string.Empty;
					string text3 = string.Empty;
					string text4 = string.Empty;
					HttpContext current = HttpContext.Current;
					if (current != null && current.Request != null)
					{
						text = ((!string.IsNullOrEmpty(current.Request.UserHostAddress)) ? current.Request.UserHostAddress : string.Empty);
						text2 = ((!string.IsNullOrEmpty(current.Request.UserHostName)) ? current.Request.UserHostName : string.Empty);
						text3 = ((!string.IsNullOrEmpty(current.Request.UserAgent)) ? current.Request.UserAgent : string.Empty);
						text4 = ((!string.IsNullOrEmpty(current.Request.RawUrl)) ? current.Request.RawUrl : string.Empty);
					}
					ULS.SendTraceTag(845509483u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Verbose, "[QUEUE] [PSI] CancelJob jobUID: {0}, callstack: {1}\n, UserHostAddress: {2}, UserHostName: {3}, UserAgent: {4}, RawURL: {5}", jobUID, new StackTrace().ToString(), text, text2, text3, text4);
				}
			}
			catch (Exception ex)
			{
				_context.Error.SendTraceTag(845509484u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] [PSI] {0}", ex);
			}
			QueueConstants.GroupState state = QueueConstants.GroupState.Unknown;
			GetQueueInfoForJobUID(jobUID, out state, out var msgGroup);
			if (state == QueueConstants.GroupState.Unknown)
			{
				_context.Error.AddGeneralErrorTag(929575784u, ULSCat.msoulscat_PS_ProjectServerQueue, "Queue", PSErrorID.GeneralQueueInvalidJobUID);
				return;
			}
			AuditLogger.LogAudit(_context, (SharePointAuditOperation)223, (ProjectEntity)14);
			if (cancelCorrelationJobs)
			{
				CancelCorrelation(msgGroup.CorrelationId, cancelSendIncompleteJobs, cancelProcessingJobs: true);
				return;
			}
			IQueueAccess queueAccess = GetQueueAccess();
			state = queueAccess.CancelGroup(msgGroup, out var serverId, QueueConstants.AdminAction.CancelJob, cancelSendIncompleteJobs, cancelLockedForReceiving: false, out var unlockedGroupCount);
			QueueUtils.NotifyJobsAvailableToQueueService(_context, unlockedGroupCount);
			if (state == QueueConstants.GroupState.LockedForReceiving)
			{
				PostCancelJob(msgGroup.GroupId, serverId);
			}
		}
		catch (QueueException ex2)
		{
			_context.Error.SendTraceTag(959788402u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] [PSI] {0} {1}", "Caught QueueException: ", ex2);
		}
	}

	public void CancelJobSimple(Guid jobUID)
	{
		try
		{
			_context.Error.SendTraceTag(947152488u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] [PSI] CancelJobSimple({0})", jobUID);
			QueueConstants.GroupState state = QueueConstants.GroupState.Unknown;
			GetQueueInfoForJobUID(jobUID, out state, out var msgGroup);
			if (state == QueueConstants.GroupState.Unknown)
			{
				_context.Error.AddGeneralErrorTag(929575786u, ULSCat.msoulscat_PS_ProjectServerQueue, "Queue", PSErrorID.GeneralQueueInvalidJobUID);
			}
			else
			{
				CancelCorrelation(msgGroup.CorrelationId, cancelSendIncompleteJobs: false, cancelProcessingJobs: true);
			}
		}
		catch (QueueException ex)
		{
			_context.Error.SendTraceTag(959788403u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] [PSI] {0} {1}", "Caught QueueException: ", ex);
		}
	}

	private QueueConstants.QueueID GetQueueInfoForJobUID(Guid jobUID, out QueueConstants.GroupState state, out Group msgGroup)
	{
		PSClientError error = null;
		IQueueAccess queueAccess = GetQueueAccess();
		queueAccess.GetGroupInfoForUID(out msgGroup, out state, out error, jobUID, null);
		if (state != QueueConstants.GroupState.Unknown)
		{
			return QueueConstants.QueueID.ProjectQ;
		}
		return QueueConstants.QueueID.UnknownQ;
	}

	public void CancelCorrelation(Guid correlationUID, bool cancelSendIncompleteJobs)
	{
		CancelCorrelation(correlationUID, cancelSendIncompleteJobs, null);
	}

	public void CancelCorrelation(Guid correlationUID, bool cancelSendIncompleteJobs, PSError error)
	{
		try
		{
			Guid? resUID = null;
			if (!_context.Security.GetGlobalPermissions()[PSSecurityGlobalPermission.ManageQueue])
			{
				resUID = _context.ResId;
			}
			_context.Error.SendTraceTag(947152489u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] [PSI] CancelCorrelation({0},{1})", correlationUID, cancelSendIncompleteJobs.ToString());
			CancelCorrelation(resUID, correlationUID, cancelSendIncompleteJobs, cancelProcessingJobs: true, error);
		}
		catch (QueueException ex)
		{
			_context.Error.SendTraceTag(959788404u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] [PSI] {0} {1}", "Caught QueueException: ", ex);
		}
	}

	internal void CancelCorrelation(Guid correlationUID, bool cancelSendIncompleteJobs, bool cancelProcessingJobs)
	{
		CancelCorrelation(null, correlationUID, cancelSendIncompleteJobs, cancelProcessingJobs);
	}

	internal void CancelCorrelation(Guid? resUID, Guid correlationUID, bool cancelSendIncompleteJobs, bool cancelProcessingJobs)
	{
		CancelCorrelation(resUID, correlationUID, cancelSendIncompleteJobs, cancelProcessingJobs, null);
	}

	internal void CancelCorrelation(Guid? resUID, Guid correlationUID, bool cancelSendIncompleteJobs, bool cancelProcessingJobs, PSError error)
	{
		IQueueAccess queueAccess = GetQueueAccess();
		Group msgGroup;
		Guid serverId;
		QueueConstants.GroupState groupState = queueAccess.CancelCorrelation(resUID, correlationUID, out msgGroup, out serverId, cancelSendIncompleteJobs);
		if (msgGroup != null)
		{
			if (error != null)
			{
				queueAccess.SetGroupErrorInfo(msgGroup, error);
			}
			if (cancelProcessingJobs && groupState == QueueConstants.GroupState.LockedForReceiving)
			{
				PostCancelJob(msgGroup.GroupId, serverId);
			}
		}
	}

	private void PostCancelJob(Guid jobId, Guid serverId)
	{
		QueueUtils.RetryActionWithIgnoreExceptionPredicate(delegate
		{
			using QueueServiceProxy queueServiceProxy = GetQueueServiceProxy(serverId);
			queueServiceProxy.CancelJob(_context.Site.ID, jobId);
		}, delegate(Exception ex)
		{
			_context.Error.SendTraceTag(2406363u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "failed to send cancel notification to queue for site {0}, exception {1}", _context.Site.ID, ex);
			return ex is EndpointNotFoundException || ex is CommunicationException || ex is SoapException || ex is TargetInvocationException || ex is TimeoutException;
		}, () => false, 2, out var _);
	}

	internal Guid[] GetServicedSiteIds(Guid serverId)
	{
		using QueueServiceProxy queueServiceProxy = GetQueueServiceProxy(serverId);
		return queueServiceProxy.GetServicedSiteIds();
	}

	internal QueueInFlightJobData[] GetInFlightJobData(Guid serverId)
	{
		using QueueServiceProxy queueServiceProxy = GetQueueServiceProxy(serverId);
		return queueServiceProxy.GetInFlightJobData();
	}

	internal QueueServiceInternalStateData[] GetServiceInternalStateData(Guid serverId)
	{
		using QueueServiceProxy queueServiceProxy = GetQueueServiceProxy(serverId);
		return queueServiceProxy.GetServiceInternalStateData();
	}

	internal void UnlockServerGroups(Guid serverId)
	{
		IQueueAccess queueAccess = GetQueueAccess();
		queueAccess.UnlockServerGroups(serverId, out var unlockedGroupCount);
		ULS.SendTraceTag(2151822u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Verbose, "unlocked {0} groups assigned to server {1}", unlockedGroupCount, ((SPPersistedObjectCollection<SPServer>)(object)SPFarm.Local.Servers)[serverId].Address);
		QueueUtils.NotifyJobsAvailableToQueueService(_context, unlockedGroupCount);
	}

	public QueueConstants.JobState GetJobCompletionState(Guid jobUID, out string errorString)
	{
		QueueConstants.JobState result = QueueConstants.JobState.Unknown;
		bool flag = false;
		errorString = string.Empty;
		try
		{
			IQueueAccess queueAccess = GetQueueAccess();
			queueAccess.GetGroupInfoForUID(out var msgGroup, out var state, out var error, jobUID, null);
			flag = msgGroup.ResId == _context.ResId;
			if (!flag)
			{
				switch (msgGroup.MessageType)
				{
				case QueueConstants.QueueMsgType.TimesheetDelete:
				case QueueConstants.QueueMsgType.TimesheetRecall:
				case QueueConstants.QueueMsgType.TimesheetReview:
				case QueueConstants.QueueMsgType.TimesheetSubmit:
				case QueueConstants.QueueMsgType.TimesheetUpdate:
					flag = _context.Security.AccessCheckGlobal(PSSecurityGlobalPermission.LogOn);
					break;
				default:
					flag = _context.Security.AccessCheckGlobal(PSSecurityGlobalPermission.ManageQueue);
					break;
				}
			}
			if (flag)
			{
				_context.Error.SendTraceTag(947152490u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] [PSI] GetJobCompletionState({0}, out errorString)", jobUID);
				if (error != null)
				{
					errorString = error.GetAllErrorsXmlString();
				}
				result = GroupStateToJobState(state);
			}
			else
			{
				_context.Error.AddGeneralErrorTag(929575789u, ULSCat.msoulscat_PS_ProjectServerQueue, "Queue", PSErrorID.GeneralSecurityAccessDenied);
			}
		}
		catch (QueueException ex)
		{
			_context.Error.SendTraceTag(959788405u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] [PSI] {0} {1}", "Caught QueueException: ", ex);
		}
		return result;
	}

	public QueueConstants.JobState GetJobCompletionState(Guid jobUID, out PSClientError err)
	{
		IQueueAccess queueAccess = GetQueueAccess();
		queueAccess.GetGroupInfoForUID(out var _, out var state, out err, jobUID, null);
		return GroupStateToJobState(state);
	}

	public JobTicket GetJobTicketForFailedGroup(Guid correlationUID)
	{
		IQueueAccess queueAccess = GetQueueAccess();
		return queueAccess.GetJobTicketForFailedGroup(correlationUID);
	}

	public JobTicket[] GetJobTicketsForTrackingID(Guid trackingID)
	{
		IQueueAccess queueAccess = GetQueueAccess();
		return queueAccess.GetJobTicketsForTrackingID(trackingID);
	}

	public Guid[] GetBlockedCorrelations()
	{
		IQueueAccess queueAccess = GetQueueAccess();
		return queueAccess.GetBlockedCorrelations();
	}

	public object GetQueueMessage(Guid jobId, int messageId)
	{
		Message message = null;
		try
		{
			IQueueAccess queueAccess = GetQueueAccess();
			queueAccess.GetGroupInfoForUID(out var msgGroup, out var state, out var _, jobId, null);
			if (state == QueueConstants.GroupState.Unknown)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "unknown group state for jobId {0}", new object[1] { jobId }));
			}
			if (msgGroup.ResId == _context.ResId || _context.Security.AccessCheckGlobal(PSSecurityGlobalPermission.ManageQueue))
			{
				if (state != QueueConstants.GroupState.Unknown)
				{
					message = GetQueueMessage(msgGroup, messageId);
				}
			}
			else
			{
				_context.Error.AddGeneralErrorTag(959805288u, ULSCat.msoulscat_PS_ProjectServerQueue, "Queue", PSErrorID.GeneralSecurityAccessDenied);
			}
		}
		catch (QueueException ex)
		{
			_context.Error.SendTraceTag(959805289u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] [PSI] {0} {1}", "Caught QueueException: ", ex);
		}
		return message.MessageBody;
	}

	public object ReadQueueMessage(Guid jobId, int messageId)
	{
		object result = null;
		IQueueAccess queueAccess = GetQueueAccess();
		queueAccess.GetGroupInfoForUID(out var msgGroup, out var state, out var _, jobId, null);
		if (state != QueueConstants.GroupState.Unknown)
		{
			Message queueMessage = GetQueueMessage(msgGroup, messageId);
			if (queueMessage != null)
			{
				result = queueMessage.MessageBody;
			}
		}
		return result;
	}

	private Message GetQueueMessage(Group group, int messageId)
	{
		IQueueAccess queueAccess = GetQueueAccess();
		queueAccess.ReadMessageById(group, messageId, out var msg);
		return msg;
	}

	public void UnblockCorrelation(Guid correlationGUID)
	{
		try
		{
			_context.Error.SendTraceTag(947152491u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] [PSI] UnblockCorrelation({0})", correlationGUID);
			UnblockCorrelationInternal(correlationGUID);
		}
		catch (QueueException ex)
		{
			_context.Error.SendTraceTag(959788408u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] [PSI] {0} {1}", "Caught QueueException: ", ex);
		}
	}

	private void UnblockCorrelationInternal(Guid CorrelationUID)
	{
		IQueueAccess queueAccess = GetQueueAccess();
		queueAccess.UnblockCorrelation(CorrelationUID);
	}

	public void UnblockBlockedCorrelations()
	{
		Guid[] blockedCorrelations = GetBlockedCorrelations();
		if (blockedCorrelations != null)
		{
			Guid[] array = blockedCorrelations;
			foreach (Guid guid in array)
			{
				_context.Error.SendTraceTag(947152492u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] Unblocking {0}", guid);
				UnblockCorrelation(guid);
			}
		}
	}

	public void RetryJob(Guid JobGUID)
	{
		try
		{
			_context.Error.SendTraceTag(947152493u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] [PSI] RetryJob({0})", JobGUID);
			GetQueueInfoForJobUID(JobGUID, out var state, out var msgGroup);
			switch (state)
			{
			case QueueConstants.GroupState.Unknown:
				_context.Error.AddGeneralErrorTag(929575793u, ULSCat.msoulscat_PS_ProjectServerQueue, "Queue", PSErrorID.GeneralQueueInvalidJobUID);
				break;
			default:
				_context.Error.AddGeneralErrorTag(929575794u, ULSCat.msoulscat_PS_ProjectServerQueue, "Queue", PSErrorID.GeneralQueueCannotRetryJob);
				break;
			case QueueConstants.GroupState.CompletedFailure:
				RetryCorrelation(msgGroup.CorrelationId, QueueConstants.AdminAction.RetryJob);
				break;
			}
		}
		catch (QueueException ex)
		{
			_context.Error.SendTraceTag(959788409u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] [PSI] {0} {1}", "Caught QueueException: ", ex);
		}
	}

	public void RetryCorrelation(Guid correlationGUID)
	{
		try
		{
			_context.Error.SendTraceTag(947152494u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] [PSI] RetryCorrelation({0})", correlationGUID);
			RetryCorrelation(correlationGUID, QueueConstants.AdminAction.RetryCorrelation);
		}
		catch (QueueException ex)
		{
			_context.Error.SendTraceTag(959788410u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] [PSI] {0} {1}", "Caught QueueException: ", ex);
		}
	}

	internal void RetryCorrelation(Guid CorrelationUID, QueueConstants.AdminAction adminAction)
	{
		IQueueAccess queueAccess = GetQueueAccess();
		AuditLogger.LogAudit(_context, (SharePointAuditOperation)223, (ProjectEntity)14);
		queueAccess.RetryCorrelation(CorrelationUID, adminAction);
		QueueUtils.NotifyJobsAvailableToQueueService(_context, 1);
	}

	public void PurgeJobs(Guid? correlationUID, QueueConstants.QueueMsgType? messageType, int? hoursHistory, bool purgeAllStates)
	{
		IQueueAccess queueAccess = GetQueueAccess();
		queueAccess.PurgeJobs(correlationUID, messageType, hoursHistory, purgeAllStates);
	}

	public void PurgeArchivedJobs(Guid[] correlationUIDs, QueueConstants.QueueMsgType[] messageTypes, QueueConstants.GroupState[] groupStates, int? hoursHistory)
	{
		IQueueAccess queueAccess = GetQueueAccess();
		queueAccess.PurgeArchivedJobs(correlationUIDs, messageTypes, groupStates, hoursHistory);
	}

	public void QueuePurgeArchivedJobs(Guid jobUid, QueueConstants.QueueID queueId, Guid? correlationUID, QueueConstants.QueueMsgType? messageType, int? hoursHistory)
	{
		try
		{
			if (_context.Security.AccessCheckGlobalAnyOf(new Guid[2]
			{
				PSSecurityGlobalPermission.ManageQueue,
				PSSecurityGlobalPermission.CleanupProjectServerDatabase
			}))
			{
				_context.Error.SendTraceTag(947152496u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] [PSI] {0}", "PurgeArchivedJobs(...)");
				Guid[] correlationUIDs = null;
				if (correlationUID.HasValue)
				{
					correlationUIDs = new Guid[1] { correlationUID.Value };
				}
				QueueConstants.QueueMsgType[] messageTypes = null;
				if (messageType.HasValue)
				{
					messageTypes = new QueueConstants.QueueMsgType[1] { messageType.Value };
				}
				SendQueueCleanupMessageGroup(jobUid, correlationUIDs, messageTypes, null, hoursHistory);
			}
			else
			{
				_context.Error.AddGeneralErrorTag(929575801u, ULSCat.msoulscat_PS_ProjectServerQueue, "Queue", PSErrorID.GeneralSecurityAccessDenied);
			}
		}
		catch (QueueException ex)
		{
			_context.Error.SendTraceTag(959788641u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] [PSI] {0} {1}", "Caught QueueException: ", ex);
		}
	}

	internal void SendQueueCleanupMessageGroup(Guid jobUid, Guid[] correlationUIDs, QueueConstants.QueueMsgType[] messageTypes, QueueConstants.GroupState[] groupStates, int? hoursHistory)
	{
		Sender queueSender = GetQueueSender();
		queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.QueueCleanup, QueueConstants.QueueMsgPriority.StandardPriority, QueueCleanupCorrelationUid, jobUid);
		queueSender.Send(new QueueCleanupMessage2(correlationUIDs, messageTypes, groupStates, hoursHistory));
		queueSender.EndMessageGroup();
	}

	public void PurgeBlockedCorrelations()
	{
		Guid[] blockedCorrelations = GetBlockedCorrelations();
		if (blockedCorrelations != null)
		{
			Guid[] array = blockedCorrelations;
			foreach (Guid guid in array)
			{
				_context.Error.SendTraceTag(947152497u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] {0} Flushing {1}", _context.Site.Url, guid);
				PurgeJobs(guid, null, null, purgeAllStates: true);
			}
		}
	}

	public void BumpPriority(Guid correlationUID, QueueConstants.QueueMsgType messageType)
	{
		QueueConstants.QueueMsgPriority priorityForMessageType = GetPriorityForMessageType(messageType);
		BumpPriority(correlationUID, priorityForMessageType, QueueConstants.CorrelationPriority.HighPriority);
	}

	private void BumpPriority(Guid correlationUID, QueueConstants.QueueMsgPriority groupPriority, QueueConstants.CorrelationPriority correlationPriority)
	{
		Sender queueSender = GetQueueSender();
		queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.BumpPriority, groupPriority, correlationPriority, correlationUID, null, null, null, null);
		queueSender.EndMessageGroup();
	}

	public int GetProposedJobWaitTime(Guid correlationUID, QueueConstants.QueueMsgType messageType)
	{
		int result = 0;
		try
		{
			_context.Error.SendTraceTag(947152498u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] [PSI] GetProposedJobWaitTime({0},{1})", correlationUID, messageType.ToString());
			QueueValidationUtils.ValidateQueueMsgType(_context, messageType, throwException: true);
			QueueConstants.QueueMsgPriority priorityForMessageType = GetPriorityForMessageType(messageType);
			Guid guid = PSUtility.NewSequentialUid();
			Sender queueSender = GetQueueSender();
			queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.TimerMessage, priorityForMessageType, correlationUID, guid);
			queueSender.EndMessageGroup();
			result = GetQueueWaitTime(guid, null, messageType, proposed: true);
		}
		catch (QueueException ex)
		{
			_context.Error.SendTraceTag(959788642u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] [PSI] {0} {1}", "Caught QueueException: ", ex);
		}
		return result;
	}

	public int GetJobGroupWaitTime(Guid trackingID, QueueConstants.QueueMsgType messageType)
	{
		int result = 0;
		try
		{
			_context.Error.SendTraceTag(947152499u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] [PSI] GetJobGroupWaitTime({0},{1})", trackingID, messageType.ToString());
			QueueValidationUtils.ValidateQueueMsgType(_context, messageType, throwException: true);
			result = GetQueueWaitTime(null, trackingID, messageType, proposed: false);
		}
		catch (QueueException ex)
		{
			_context.Error.SendTraceTag(959788643u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] [PSI] {0} {1}", "Caught QueueException: ", ex);
		}
		return result;
	}

	public int GetJobGroupWaitTimeSimple(Guid trackingID)
	{
		int result = 0;
		try
		{
			_context.Error.SendTraceTag(947152500u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] [PSI] GetJobGroupWaitTimeSimple({0})", trackingID);
			result = GetQueueWaitTime(null, trackingID, null, proposed: false);
		}
		catch (QueueException ex)
		{
			_context.Error.SendTraceTag(959788644u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] [PSI] {0} {1}", "Caught QueueException: ", ex);
		}
		return result;
	}

	public int GetJobWaitTime(Guid jobID)
	{
		int result = 0;
		bool flag = false;
		try
		{
			QueueConstants.GroupState state = QueueConstants.GroupState.Unknown;
			Group msgGroup;
			QueueConstants.QueueID queueInfoForJobUID = GetQueueInfoForJobUID(jobID, out state, out msgGroup);
			flag = msgGroup.ResId == _context.ResId || _context.Security.AccessCheckGlobal(PSSecurityGlobalPermission.ManageQueue);
			if (!flag)
			{
				_context.Error.AddGeneralErrorTag(946105973u, ULSCat.msoulscat_PS_ProjectServerQueue, "Queue", PSErrorID.GeneralSecurityAccessDenied);
			}
			if (flag)
			{
				_context.Error.SendTraceTag(947152501u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] [PSI] GetJobWaitTime({0})", jobID);
				if (queueInfoForJobUID != QueueConstants.QueueID.UnknownQ)
				{
					result = GetQueueWaitTime(jobID, null, null, proposed: false);
				}
			}
		}
		catch (QueueException ex)
		{
			_context.Error.SendTraceTag(959788645u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] [PSI] {0} {1}", "Caught QueueException: ", ex);
		}
		return result;
	}

	public int GetQueueWaitTime(Guid? jobUID, Guid? trackingID, QueueConstants.QueueMsgType? messageType, bool proposed)
	{
		IQueueAccess queueAccess = GetQueueAccess();
		return queueAccess.GetExpectedWaitTimeForJob(jobUID, trackingID, messageType, proposed);
	}

	public QueueStatusDataSet ReadAllJobStatusSimple(DateTime fromDate, DateTime toDate, int maxRows, bool includeWaitTime, QueueConstants.SortColumn sortColumn, QueueConstants.SortOrder sortOrder)
	{
		QueueStatusDataSet queueStatusDataSet = new QueueStatusDataSet();
		try
		{
			_context.Error.SendTraceTag(947152502u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] [PSI] {0}", "ReadAllJobStatusSimple(" + fromDate.ToString() + "," + toDate.ToString() + "," + maxRows + "," + includeWaitTime + ")");
			QueueValidationUtils.ValidateFromToDate(_context, fromDate, toDate, throwException: true);
			GetStatusOfQueueJobsList(queueStatusDataSet, null, null, null, null, null, null, null, wantErrorInfo: false, null, includeWaitTime, fromDate, toDate, maxRows, sortColumn, sortOrder);
		}
		catch (QueueException ex)
		{
			_context.Error.SendTraceTag(959788646u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] [PSI] {0} {1}", "Caught QueueException: ", ex);
		}
		return queueStatusDataSet;
	}

	internal QueueStatusDataSet ReadStatusForJobInfoUids(Guid[] jobInfoUids)
	{
		QueueStatusDataSet queueStatusDataSet = new QueueStatusDataSet();
		GetStatusOfQueueJobsList(queueStatusDataSet, null, null, jobInfoUids, null, null, null, null, wantErrorInfo: false, null, includeWaitTime: false, null, null, null, null, null);
		return queueStatusDataSet;
	}

	private void AddColumns(QueueStatusDataSet ds, string defaultProjName, string defaultOwnerName)
	{
		if (ds != null && !_context.Error.HasErrors)
		{
			AddProjectNameColumn(ds, defaultProjName);
			AddOwnerColumn(ds, defaultOwnerName);
		}
	}

	private void AddProjectNameColumn(QueueStatusDataSet ds, string defaultProjectName)
	{
		ds.Status.Columns.Add("JobName", typeof(string));
		StringBuilder csvGuids = new StringBuilder();
		(from row in ds.Status.Rows.OfType<QueueStatusDataSet.StatusRow>()
			select row.JobInfoGUID).Distinct().Apply(delegate(Guid guid)
		{
			if (csvGuids.Length > 0)
			{
				csvGuids.Append(",");
			}
			csvGuids.Append(guid);
		});
		DataSet projectNameFromProjectUidCsv = _context.Dal.Working.Project.GetProjectNameFromProjectUidCsv(csvGuids.ToString());
		Dictionary<Guid, string> dictionary = projectNameFromProjectUidCsv.Tables[0].Rows.OfType<DataRow>().ToDictionary((DataRow row) => (Guid)row["PROJ_UID"], (DataRow row) => (string)row["PROJ_NAME"]);
		foreach (QueueStatusDataSet.StatusRow row in ds.Status.Rows)
		{
			if (dictionary.ContainsKey(row.JobInfoGUID))
			{
				row["JobName"] = dictionary[row.JobInfoGUID];
			}
			else
			{
				row["JobName"] = defaultProjectName;
			}
		}
	}

	private void AddOwnerColumn(QueueStatusDataSet ds, string defaultOwnerName)
	{
		Resource resource = new Resource(_context);
		Dictionary<Guid, string> dictionary = new Dictionary<Guid, string>();
		Guid[] resGuids = (from row in ds.Status.Rows.OfType<QueueStatusDataSet.StatusRow>()
			select row.ResourceGUID).ToArray();
		ResourceDataSet resourceDataSet = resource.UserGuidsToNames(resGuids);
		dictionary = resourceDataSet.Resources.OfType<ResourceDataSet.ResourcesRow>().ToDictionary((ResourceDataSet.ResourcesRow row) => row.RES_UID, (ResourceDataSet.ResourcesRow row) => row.RES_NAME);
		ds.Status.Columns.Add("Owner", typeof(string));
		foreach (QueueStatusDataSet.StatusRow row in ds.Status.Rows)
		{
			if (!dictionary.TryGetValue(row.ResourceGUID, out var value))
			{
				value = defaultOwnerName;
			}
			row["Owner"] = value;
		}
	}

	public QueueStatusDataSet ReadJobStatusUI(QueueStatusRequestDataSet qsrDS, bool includeWaitTime, string defaultProjName, string defaultOwnerName, QueueConstants.SortColumn sortColumn, QueueConstants.SortOrder sortOrder)
	{
		QueueStatusDataSet queueStatusDataSet = ReadJobStatus(qsrDS, includeWaitTime, sortColumn, sortOrder);
		AddColumns(queueStatusDataSet, defaultProjName, defaultOwnerName);
		return queueStatusDataSet;
	}

	public QueueStatusDataSet ReadAllJobStatusUI(QueueConstants.JobState[] jobStates, QueueConstants.QueueMsgType[] messageTypes, DateTime fromDate, DateTime toDate, int maxRows, bool includeWaitTime, string defaultProjName, string defaultOwnerName, QueueConstants.SortColumn sortColumn, QueueConstants.SortOrder sortOrder)
	{
		QueueStatusDataSet queueStatusDataSet = ReadAllJobStatus(jobStates, messageTypes, fromDate, toDate, maxRows, includeWaitTime, sortColumn, sortOrder);
		AddColumns(queueStatusDataSet, defaultProjName, defaultOwnerName);
		return queueStatusDataSet;
	}

	public QueueStatusDataSet ReadQueueLocalStorageForJobs(QueueConstants.JobState[] jobStates, QueueConstants.QueueMsgType[] messageTypes, Guid[] correlationUIDs, DateTime fromDate, DateTime toDate, int maxRows, bool includeWaitTime, QueueConstants.SortColumn sortColumn, QueueConstants.SortOrder sortOrder)
	{
		QueueStatusDataSet queueStatusDataSet = new QueueStatusDataSet();
		try
		{
			_context.Error.SendTraceTag(964194168u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] {0}", "QueueLocalStorageForJobs(...)");
			QueueValidationUtils.ValidateFromToDate(_context, fromDate, toDate, throwException: true);
			if (jobStates != null)
			{
				foreach (QueueConstants.JobState jobState in jobStates)
				{
					QueueValidationUtils.ValidateJobState(_context, jobState, throwException: true);
				}
			}
			if (messageTypes != null)
			{
				foreach (QueueConstants.QueueMsgType msgType in messageTypes)
				{
					QueueValidationUtils.ValidateQueueMsgType(_context, msgType, throwException: true);
				}
			}
			QueueConstants.GroupState[] messageStateList = JobStateListToGroupStateList(jobStates);
			GetStatusAndQueueLocalStorageOfQueueJobsList(queueStatusDataSet, null, null, null, null, null, messageTypes, messageStateList, wantErrorInfo: false, null, includeWaitTime, fromDate, toDate, maxRows, sortColumn, sortOrder);
		}
		catch (QueueException ex)
		{
			_context.Error.SendTraceTag(964194169u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] {0} {1}", "Caught QueueException: ", ex);
			queueStatusDataSet = null;
		}
		return queueStatusDataSet;
	}

	public QueueStatusDataSet ReadProjectJobStatusUI(Guid[] projectGUIDs, QueueConstants.QueueMsgType[] messageTypes, QueueConstants.JobState[] JobCompletionStates, DateTime fromDate, DateTime toDate, int maxRows, bool includeWaitTime, string defaultProjName, string defaultOwnerName, QueueConstants.SortColumn sortColumn, QueueConstants.SortOrder sortOrder)
	{
		QueueStatusDataSet queueStatusDataSet = ReadProjectJobStatus(projectGUIDs, messageTypes, JobCompletionStates, fromDate, toDate, maxRows, includeWaitTime, sortColumn, sortOrder);
		AddColumns(queueStatusDataSet, defaultProjName, defaultOwnerName);
		return queueStatusDataSet;
	}

	public QueueStatusDataSet ReadMyJobStatusUI(QueueConstants.QueueMsgType[] messageTypes, QueueConstants.JobState[] JobCompletionState, DateTime fromDate, DateTime toDate, int maxRows, bool includeWaitTime, string defaultProjName, string defaultOwnerName, QueueConstants.SortColumn sortColumn, QueueConstants.SortOrder sortOrder)
	{
		QueueStatusDataSet queueStatusDataSet = ReadMyJobStatus(messageTypes, JobCompletionState, fromDate, toDate, maxRows, includeWaitTime, sortColumn, sortOrder);
		AddColumns(queueStatusDataSet, defaultProjName, defaultOwnerName);
		return queueStatusDataSet;
	}

	public QueueStatusDataSet ReadAllJobStatus(QueueConstants.JobState[] jobStates, QueueConstants.QueueMsgType[] messageTypes, DateTime fromDate, DateTime toDate, int maxRows, bool includeWaitTime, QueueConstants.SortColumn sortColumn, QueueConstants.SortOrder sortOrder)
	{
		QueueStatusDataSet queueStatusDataSet = new QueueStatusDataSet();
		try
		{
			_context.Error.SendTraceTag(947152503u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Verbose, "[QUEUE] [PSI] ReadAllJobStatus(...)");
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "ReadAllJobStatus: ");
			QueueValidationUtils.ValidateFromToDate(_context, fromDate, toDate, throwException: true);
			if (jobStates != null)
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "job states = ");
				foreach (QueueConstants.JobState jobState in jobStates)
				{
					QueueValidationUtils.ValidateJobState(_context, jobState, throwException: true);
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0} ", new object[1] { jobState });
				}
			}
			if (messageTypes != null)
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "message types = ");
				foreach (QueueConstants.QueueMsgType queueMsgType in messageTypes)
				{
					QueueValidationUtils.ValidateQueueMsgType(_context, queueMsgType, throwException: true);
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0} ", new object[1] { queueMsgType });
				}
			}
			_context.Error.SendTraceTag(1115396u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Verbose, stringBuilder.ToString());
			QueueConstants.GroupState[] messageStateList = JobStateListToGroupStateList(jobStates);
			GetStatusOfQueueJobsList(queueStatusDataSet, null, null, null, null, null, messageTypes, messageStateList, wantErrorInfo: false, null, includeWaitTime, fromDate, toDate, maxRows, sortColumn, sortOrder);
		}
		catch (QueueException ex)
		{
			_context.Error.SendTraceTag(959788647u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] [PSI] {0} {1}", "Caught QueueException: ", ex);
		}
		return queueStatusDataSet;
	}

	public QueueStatusDataSet ReadProjectJobStatus(Guid[] projectGUIDs, QueueConstants.QueueMsgType[] messageTypes, QueueConstants.JobState[] JobCompletionStates, DateTime fromDate, DateTime toDate, int maxRows, bool includeWaitTime, QueueConstants.SortColumn sortColumn, QueueConstants.SortOrder sortOrder)
	{
		_context.Error.SendTraceTag(2130245u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Verbose, "ReadProjectJobStatus called with project ids ({0}), message types ({1}), job completion states ({2}), from date {3}, to date {4}, max rows {5}, include wait time {6}, sort column {7}, sort order {8}", (projectGUIDs == null) ? "null" : string.Join(", ", projectGUIDs), (messageTypes == null) ? "null" : string.Join(", ", messageTypes), (JobCompletionStates == null) ? "null" : string.Join(", ", JobCompletionStates), fromDate, toDate, maxRows, includeWaitTime, sortColumn, sortOrder);
		QueueStatusDataSet result = new QueueStatusDataSet();
		try
		{
			bool flag = _context.Security.AccessCheckGlobalAnyOf(new Guid[3]
			{
				PSSecurityGlobalPermission.ManageQueue,
				PSSecurityGlobalPermission.CleanupProjectServerDatabase,
				PSSecurityGlobalPermission.NewProject
			});
			if (!flag && projectGUIDs != null && projectGUIDs.Length > 0)
			{
				flag = true;
				for (int i = 0; i < projectGUIDs.Length; i++)
				{
					if (!flag)
					{
						break;
					}
					flag = _context.Security.AccessCheckProjectAnyOf(new Guid[7]
					{
						PSSecurityCategoryPermission.DeleteProject,
						PSSecurityCategoryPermission.PublishProject,
						PSSecurityCategoryPermission.SaveProject,
						PSSecurityCategoryPermission.BuildTeamOnProject,
						PSSecurityCategoryPermission.ManageResourcePlan,
						PSSecurityCategoryPermission.EditProjectProperties,
						PSSecurityCategoryPermission.ViewProjectDetailsInProjectCenter
					}, projectGUIDs[i]);
				}
			}
			if (flag)
			{
				QueueValidationUtils.ValidateFromToDate(_context, fromDate, toDate, throwException: true);
				result = ReadProjectJobStatusInternal(projectGUIDs, messageTypes, JobCompletionStates, fromDate, toDate, maxRows, includeWaitTime, sortColumn, sortOrder);
			}
			else
			{
				ULS.SendTraceTag(542619u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "resource {0} did not have one of the following global permissions: {1}, {2}, {3}, and for project(s) ({4}), did not have one of the category permissions: {5}, {6}, {7}, {8}, {9}, {10}, {11}", _context.ResId, PSSecurityGlobalPermission.ManageQueue, PSSecurityGlobalPermission.CleanupProjectServerDatabase, PSSecurityGlobalPermission.NewProject, string.Join(",", projectGUIDs), PSSecurityCategoryPermission.DeleteProject, PSSecurityCategoryPermission.PublishProject, PSSecurityCategoryPermission.SaveProject, PSSecurityCategoryPermission.BuildTeamOnProject, PSSecurityCategoryPermission.ManageResourcePlan, PSSecurityCategoryPermission.EditProjectProperties, PSSecurityCategoryPermission.ViewProjectDetailsInProjectCenter);
				_context.Error.AddGeneralErrorTag(929575987u, ULSCat.msoulscat_PS_ProjectServerQueue, "Queue", PSErrorID.GeneralSecurityAccessDenied);
			}
		}
		catch (QueueException ex)
		{
			_context.Error.SendTraceTag(959788648u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] [PSI] {0} {1}", "Caught QueueException: ", ex);
		}
		return result;
	}

	internal QueueStatusDataSet ReadProjectJobStatusInternal(Guid[] projectGUIDs, QueueConstants.QueueMsgType[] messageTypes, QueueConstants.JobState[] JobCompletionStates, DateTime fromDate, DateTime toDate, int maxRows, bool includeWaitTime, QueueConstants.SortColumn sortColumn, QueueConstants.SortOrder sortOrder)
	{
		QueueStatusDataSet queueStatusDataSet = new QueueStatusDataSet();
		_context.Error.SendTraceTag(947152504u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] [PSI] {0}", "ReadProjectJobStatus(...)");
		if (JobCompletionStates != null)
		{
			foreach (QueueConstants.JobState jobState in JobCompletionStates)
			{
				QueueValidationUtils.ValidateJobState(_context, jobState, throwException: true);
			}
		}
		if (messageTypes != null)
		{
			foreach (QueueConstants.QueueMsgType msgType in messageTypes)
			{
				QueueValidationUtils.ValidateQueueMsgType(_context, msgType, throwException: true);
			}
		}
		QueueConstants.GroupState[] messageStateList = JobStateListToGroupStateList(JobCompletionStates);
		GetStatusOfQueueJobsList(queueStatusDataSet, null, null, projectGUIDs, null, null, messageTypes, messageStateList, wantErrorInfo: false, null, includeWaitTime, fromDate, toDate, maxRows, sortColumn, sortOrder);
		return queueStatusDataSet;
	}

	public QueueStatusDataSet GetJobsForCorrelationAndStatus(Guid[] correlationUIDs, QueueConstants.JobState[] JobCompletionStates, QueueConstants.QueueMsgType[] messageTypeList)
	{
		QueueStatusDataSet queueStatusDataSet = new QueueStatusDataSet();
		QueueConstants.GroupState[] messageStateList = JobStateListToGroupStateList(JobCompletionStates);
		GetStatusOfQueueJobsList(queueStatusDataSet, null, null, null, null, correlationUIDs, messageTypeList, messageStateList, wantErrorInfo: false, null, includeWaitTime: false, null, null, null, null, null);
		return queueStatusDataSet;
	}

	public QueueStatusDataSet ReadMyJobStatus(QueueConstants.QueueMsgType[] messageTypes, QueueConstants.JobState[] JobCompletionState, DateTime fromDate, DateTime toDate, int maxRows, bool includeWaitTime, QueueConstants.SortColumn sortColumn, QueueConstants.SortOrder sortOrder)
	{
		QueueStatusDataSet result = new QueueStatusDataSet();
		try
		{
			_context.Error.SendTraceTag(947152505u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] [PSI] {0}", "ReadMyJobStatus(...)");
			if (JobCompletionState != null)
			{
				foreach (QueueConstants.JobState jobState in JobCompletionState)
				{
					QueueValidationUtils.ValidateJobState(_context, jobState, throwException: true);
				}
			}
			if (messageTypes != null)
			{
				foreach (QueueConstants.QueueMsgType msgType in messageTypes)
				{
					QueueValidationUtils.ValidateQueueMsgType(_context, msgType, throwException: true);
				}
			}
			QueueValidationUtils.ValidateFromToDate(_context, fromDate, toDate, throwException: true);
			result = ReadMyJobStatusInternal(messageTypes, JobCompletionState, wantErrorInfo: false, fromDate, toDate, maxRows, includeWaitTime, sortColumn, sortOrder);
		}
		catch (QueueException ex)
		{
			_context.Error.SendTraceTag(959788649u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] [PSI] {0} {1}", "Caught QueueException: ", ex);
		}
		return result;
	}

	public int GetMyJobCount(QueueConstants.QueueMsgType[] messageTypes, QueueConstants.JobState[] JobCompletionState, DateTime fromDate, DateTime toDate, int maxRows)
	{
		int result = 0;
		try
		{
			QueueStatusDataSet queueStatusDataSet = new QueueStatusDataSet();
			_context.Error.SendTraceTag(947152506u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] [PSI] {0}", "GetMyJobCount(...)");
			if (JobCompletionState != null)
			{
				foreach (QueueConstants.JobState jobState in JobCompletionState)
				{
					QueueValidationUtils.ValidateJobState(_context, jobState, throwException: true);
				}
			}
			if (messageTypes != null)
			{
				foreach (QueueConstants.QueueMsgType msgType in messageTypes)
				{
					QueueValidationUtils.ValidateQueueMsgType(_context, msgType, throwException: true);
				}
			}
			QueueValidationUtils.ValidateFromToDate(_context, fromDate, toDate, throwException: true);
			queueStatusDataSet = ReadMyJobStatusInternal(messageTypes, JobCompletionState, wantErrorInfo: false, fromDate, toDate, maxRows, includeWaitTime: false, QueueConstants.SortColumn.Undefined, QueueConstants.SortOrder.Undefined);
			result = queueStatusDataSet.Status.Rows.Count;
		}
		catch (QueueException ex)
		{
			_context.Error.SendTraceTag(959788650u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] [PSI] {0} {1}", "Caught QueueException: ", ex);
		}
		return result;
	}

	private QueueStatusDataSet ReadMyJobStatusInternal(QueueConstants.QueueMsgType[] messageTypes, QueueConstants.JobState[] JobCompletionState, bool wantErrorInfo, DateTime fromDate, DateTime toDate, int maxRows, bool includeWaitTime, QueueConstants.SortColumn sortColumn, QueueConstants.SortOrder sortOrder)
	{
		QueueStatusDataSet queueStatusDataSet = new QueueStatusDataSet();
		_context.Error.SendTraceTag(947152688u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] [PSI] {0}", "ReadMyJobStatus(...)");
		Guid[] resUIDList = new Guid[1] { _context.ResId };
		QueueConstants.GroupState[] messageStateList = JobStateListToGroupStateList(JobCompletionState);
		GetStatusOfQueueJobsList(queueStatusDataSet, null, null, null, resUIDList, null, messageTypes, messageStateList, wantErrorInfo, null, includeWaitTime, fromDate, toDate, maxRows, sortColumn, sortOrder);
		return queueStatusDataSet;
	}

	public QueueStatusDataSet ReadJobStatus(QueueStatusRequestDataSet qsrDS, bool includeWaitTime, QueueConstants.SortColumn sortColumn, QueueConstants.SortOrder sortOrder)
	{
		if (qsrDS == null)
		{
			return null;
		}
		QueueStatusDataSet queueStatusDataSet = new QueueStatusDataSet();
		try
		{
			_context.Error.SendTraceTag(947152689u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Verbose, "[QUEUE] [PSI] ReadJobStatus(...), includeWaitTime = {0}, sortColumn = {1}, sortOrder = {2}", includeWaitTime, sortColumn, sortOrder);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "ReadJobStatus: ");
			QueueStatusRequestDataSet.StatusRequestDataTable statusRequest = qsrDS.StatusRequest;
			foreach (QueueStatusRequestDataSet.StatusRequestRow item in statusRequest)
			{
				Guid[] array = null;
				Guid[] trackingIDList = null;
				if (!item.IsJobGUIDNull() && item.JobGUID != Guid.Empty)
				{
					array = new Guid[1] { item.JobGUID };
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "job id = {0} ", new object[1] { item.JobGUID });
				}
				else if (!item.IsJobGroupGUIDNull() && item.JobGroupGUID != Guid.Empty)
				{
					trackingIDList = new Guid[1] { item.JobGroupGUID };
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "job group id = {0} ", new object[1] { item.JobGroupGUID });
				}
				QueueConstants.QueueMsgType[] messageTypeList = null;
				if (array == null && item.MessageType != -1)
				{
					QueueConstants.QueueMsgType messageType = (QueueConstants.QueueMsgType)item.MessageType;
					QueueValidationUtils.ValidateQueueMsgType(_context, messageType, throwException: true);
					messageTypeList = new QueueConstants.QueueMsgType[1] { messageType };
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "message type = {0} ", new object[1] { messageType });
				}
				QueueConstants.GroupState[] messageStateList = null;
				if (array == null && item.JobCompletionState != -1)
				{
					QueueConstants.JobState jobCompletionState = (QueueConstants.JobState)item.JobCompletionState;
					QueueValidationUtils.ValidateJobState(_context, jobCompletionState, throwException: true);
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "job completion state = {0} ", new object[1] { jobCompletionState });
					QueueConstants.GroupState groupState = JobStateToGroupState(jobCompletionState);
					messageStateList = new QueueConstants.GroupState[1] { groupState };
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "group state = {0} ", new object[1] { groupState });
				}
				_context.Error.SendTraceTag(1115397u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Verbose, stringBuilder.ToString());
				GetStatusOfQueueJobsList(queueStatusDataSet, array, trackingIDList, null, null, null, messageTypeList, messageStateList, wantErrorInfo: true, null, includeWaitTime, null, null, null, sortColumn, sortOrder);
			}
		}
		catch (QueueException ex)
		{
			_context.Error.SendTraceTag(959788651u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] [PSI] {0} {1}", "Caught QueueException: ", ex);
		}
		return queueStatusDataSet;
	}

	public QueueStatusDataSet ReadJobStatusSimple(Guid[] jobUIDs, bool includeWaitTime)
	{
		return ReadJobStatusSimple(jobUIDs, null, includeWaitTime);
	}

	public QueueStatusDataSet ReadJobStatusSimple(Guid[] jobUIDs, Guid[] correlationGuids, bool includeWaitTime)
	{
		if (jobUIDs == null)
		{
			return null;
		}
		QueueStatusDataSet queueStatusDataSet = new QueueStatusDataSet();
		try
		{
			_context.Error.SendTraceTag(947152690u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.VerboseEx, "[QUEUE] [PSI] {0}", "ReadJobStatusSimple(...)");
			GetStatusOfQueueJobsList(queueStatusDataSet, jobUIDs, null, null, null, correlationGuids, null, null, wantErrorInfo: true, null, includeWaitTime, null, null, null, null, null);
			bool flag = false;
			QueueStatusDataSet.StatusDataTable status = queueStatusDataSet.Status;
			if (queueStatusDataSet.Status.Rows.Count > 0)
			{
				flag = true;
				foreach (QueueStatusDataSet.StatusRow item in status)
				{
					flag = item.ResourceGUID == _context.ResId;
					if (!flag)
					{
						_context.Error.SendTraceTag(1377989u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Verbose, "user with resource id {0} was not the owner {1} of the job {2}, proceeding to check ManageQueue permission for the caller", _context.ResId, item.ResourceGUID, item.JobGUID);
						break;
					}
				}
			}
			if (!flag)
			{
				flag = _context.Security.AccessCheckGlobal(PSSecurityGlobalPermission.ManageQueue);
			}
			if (!flag)
			{
				_context.Error.AddGeneralErrorTag(929575993u, ULSCat.msoulscat_PS_ProjectServerQueue, "Queue", PSErrorID.GeneralSecurityAccessDenied);
				queueStatusDataSet = null;
			}
		}
		catch (QueueException ex)
		{
			_context.Error.SendTraceTag(959788652u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] [PSI] {0} {1}", "Caught QueueException: ", ex);
		}
		return queueStatusDataSet;
	}

	public int GetJobCount(Guid[] CorrelationGUIDs, QueueConstants.JobState[] jobStates, QueueConstants.QueueMsgType[] messageTypes)
	{
		int result = 0;
		try
		{
			_context.Error.SendTraceTag(947152691u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] [PSI] {0}", "GetJobCount(...)");
			if (jobStates != null)
			{
				foreach (QueueConstants.JobState jobState in jobStates)
				{
					QueueValidationUtils.ValidateJobState(_context, jobState, throwException: true);
				}
			}
			if (messageTypes != null)
			{
				foreach (QueueConstants.QueueMsgType msgType in messageTypes)
				{
					QueueValidationUtils.ValidateQueueMsgType(_context, msgType, throwException: true);
				}
			}
			QueueConstants.GroupState[] groupStates = JobStateListToGroupStateList(jobStates);
			result = GetJobCount(CorrelationGUIDs, groupStates, messageTypes);
		}
		catch (QueueException ex)
		{
			_context.Error.SendTraceTag(959788653u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] [PSI] {0} {1}", "Caught QueueException: ", ex);
		}
		return result;
	}

	internal int GetJobCount(Guid[] correlationUIDs, QueueConstants.GroupState[] groupStates, QueueConstants.QueueMsgType[] messageTypes)
	{
		IQueueAccess queueAccess = GetQueueAccess();
		return queueAccess.GetJobCount(correlationUIDs, groupStates, messageTypes);
	}

	internal int GetUnprocessedJobCountSimple(Guid correlationUID, QueueConstants.JobState jobState, QueueConstants.QueueMsgType messageType)
	{
		int result = 0;
		try
		{
			result = GetUnprocessedJobCountSimple(correlationUID, JobStateToGroupState(jobState), messageType);
		}
		catch (QueueException ex)
		{
			_context.Error.SendTraceTag(959996469u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] [PSI] {0} {1}", "Caught QueueException: ", ex);
		}
		return result;
	}

	private int GetUnprocessedJobCountSimple(Guid correlationUID, QueueConstants.GroupState groupState, QueueConstants.QueueMsgType messageType)
	{
		IQueueAccess queueAccess = GetQueueAccess();
		return queueAccess.GetJobCountSimple(correlationUID, groupState, messageType);
	}

	internal int GetPendingCountForCorrelation(Guid correlationUID)
	{
		IQueueAccess queueAccess = GetQueueAccess();
		return queueAccess.GetPendingCountForCorrelation(correlationUID);
	}

	internal bool GetFailedJobAndOwnerForCorrelation(Guid correlationUID, out Guid jobUID, out Guid resUID)
	{
		IQueueAccess queueAccess = GetQueueAccess();
		return queueAccess.GetFailedJobForCorrelation(correlationUID, out jobUID, out resUID);
	}

	internal void GetPendingOrFailedJob(Guid correlationUID, out int pendingCount, out bool hasFailed, out Guid failedJobUID, out Guid failedJobResUID)
	{
		pendingCount = GetPendingCountForCorrelation(correlationUID);
		hasFailed = GetFailedJobAndOwnerForCorrelation(correlationUID, out failedJobUID, out failedJobResUID);
	}

	internal QueueStatusDataSet ReadJobStatusForCorrelation(Guid[] correlationUIDs)
	{
		QueueStatusDataSet queueStatusDataSet = new QueueStatusDataSet();
		IQueueAccess queueAccess = GetQueueAccess();
		DataSet statusOfJobsListForCorrelation = queueAccess.GetStatusOfJobsListForCorrelation(correlationUIDs);
		RefineQueueStatus(statusOfJobsListForCorrelation, queueStatusDataSet, includeWaitTime: false);
		return queueStatusDataSet;
	}

	public QueueStatusDataSet ReadAllJobStatusForCorrelation(Guid correlationUid)
	{
		QueueStatusDataSet queueStatusDataSet = new QueueStatusDataSet();
		IQueueAccess queueAccess = GetQueueAccess();
		DataSet statusOfAllJobsForCorrelation = queueAccess.GetStatusOfAllJobsForCorrelation(correlationUid);
		RefineQueueStatus(statusOfAllJobsForCorrelation, queueStatusDataSet, includeWaitTime: false);
		AddColumns(queueStatusDataSet, string.Empty, string.Empty);
		return queueStatusDataSet;
	}

	public int GetTotalUnprocessedJobsInQueue()
	{
		int result = 0;
		try
		{
			_context.Error.SendTraceTag(947152692u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] [PSI] {0}", "GetTotalUnprocessedJobsInQueue()");
			QueueConstants.GroupState[] groupStates = new QueueConstants.GroupState[6]
			{
				QueueConstants.GroupState.Unlocked,
				QueueConstants.GroupState.LockedForSending,
				QueueConstants.GroupState.LockedForReceiving,
				QueueConstants.GroupState.OnHold,
				QueueConstants.GroupState.Sleeping,
				QueueConstants.GroupState.ReadyForLaunch
			};
			result = GetJobCount(null, groupStates, null);
		}
		catch (QueueException ex)
		{
			_context.Error.SendTraceTag(959788654u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] [PSI] {0} {1}", "Caught QueueException: ", ex);
		}
		return result;
	}

	public string ReadQueueConfiguration(QueueConstants.QueueID queueId)
	{
		throw new NotSupportedException();
	}

	public void SetQueueConfiguration(QueueConstants.QueueID queueId, string name, string value)
	{
		throw new NotSupportedException();
	}

	public void PurgeQueueStatistics(QueueConstants.QueueMsgType[] messageTypes)
	{
		try
		{
			_context.Error.SendTraceTag(947152695u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] [PSI] {0}", "PurgeQueueStatistics(...)");
			if (messageTypes != null)
			{
				foreach (QueueConstants.QueueMsgType msgType in messageTypes)
				{
					QueueValidationUtils.ValidateQueueMsgType(_context, msgType, throwException: true);
				}
			}
			PurgeQueueStatistics(QueueConstants.QueueID.ProjectQ, messageTypes);
			PurgeQueueStatistics(QueueConstants.QueueID.TimesheetQ, messageTypes);
		}
		catch (QueueException ex)
		{
			_context.Error.SendTraceTag(959788657u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] [PSI] {0} {1}", "Caught QueueException: ", ex);
		}
	}

	public void PurgeQueueStatistics(QueueConstants.QueueID queueId, QueueConstants.QueueMsgType[] messageTypes)
	{
		IQueueAccess queueAccess = GetQueueAccess();
		queueAccess.PurgeQueueStats(messageTypes);
	}

	private void GetStatusOfQueueJobsList(QueueStatusDataSet ds, Guid[] jobUIDList, Guid[] trackingIDList, Guid[] jobInfoUIDList, Guid[] resUIDList, Guid[] correlationUIDList, QueueConstants.QueueMsgType[] messageTypeList, QueueConstants.GroupState[] messageStateList, bool wantErrorInfo, int? hoursHistory, bool includeWaitTime, DateTime? startDate, DateTime? endDate, int? rowLimit, QueueConstants.SortColumn? sortColumn, QueueConstants.SortOrder? sortOrder)
	{
		IQueueAccess queueAccess = GetQueueAccess();
		DataSet statusOfJobsList = queueAccess.GetStatusOfJobsList(jobUIDList, trackingIDList, jobInfoUIDList, resUIDList, correlationUIDList, messageTypeList, messageStateList, wantErrorInfo, HistoryDefault(hoursHistory), startDate, endDate, RowLimitDefault(rowLimit), sortColumn, sortOrder);
		RefineQueueStatus(statusOfJobsList, ds, includeWaitTime);
	}

	private void GetStatusAndQueueLocalStorageOfQueueJobsList(QueueStatusDataSet ds, Guid[] jobUIDList, Guid[] trackingIDList, Guid[] jobInfoUIDList, Guid[] resUIDList, Guid[] correlationUIDList, QueueConstants.QueueMsgType[] messageTypeList, QueueConstants.GroupState[] messageStateList, bool wantErrorInfo, int? hoursHistory, bool includeWaitTime, DateTime? startDate, DateTime? endDate, int? rowLimit, QueueConstants.SortColumn? sortColumn, QueueConstants.SortOrder? sortOrder)
	{
		IQueueAccess queueAccess = GetQueueAccess();
		DataSet queueLocalStorageForJobs = queueAccess.GetQueueLocalStorageForJobs(jobUIDList, trackingIDList, jobInfoUIDList, resUIDList, correlationUIDList, messageTypeList, messageStateList, wantErrorInfo, HistoryDefault(hoursHistory), startDate, endDate, RowLimitDefault(rowLimit), sortColumn, sortOrder);
		RefineQueueStatus(queueLocalStorageForJobs, ds, includeWaitTime);
	}

	private static bool rowIsCompleteRow(DataRow row)
	{
		if (row["GRP_QUEUE_MESSAGE_TYPE"] is int && row["GRP_QUEUE_STATE"] is int && row["QID"] is int && row["LAST_ADMIN_ACTION"] is int && row["PERCENT_COMPLETE"] is int && row["CREATED_DATE"] is DateTime && row["GRP_QUEUE_PRIORITY"] is int && row["CPRIORITY"] is int && row["CORRELATION_UID"] is Guid && row["JOB_UID"] is Guid && row["TRACKING_UID"] is Guid && row["JOB_INFO_UID"] is Guid && row["RES_UID"] is Guid)
		{
			return true;
		}
		return false;
	}

	private void RefineQueueStatus(DataSet rawStatus, QueueStatusDataSet refinedStatus, bool includeWaitTime)
	{
		string allErrorsXmlString = new PSError().GetAllErrorsXmlString();
		DataTable dataTable = rawStatus.Tables["Status"];
		QueueStatusDataSet.StatusDataTable status = refinedStatus.Status;
		foreach (DataRow row in dataTable.Rows)
		{
			if (rowIsCompleteRow(row))
			{
				QueueStatusDataSet.StatusRow statusRow = status.NewStatusRow();
				statusRow.MessageType = (int)row["GRP_QUEUE_MESSAGE_TYPE"];
				statusRow.JobCompletionState = (int)GroupStateToJobState((QueueConstants.GroupState)row["GRP_QUEUE_STATE"]);
				statusRow.QueuePosition = (int)row["QID"];
				statusRow.LastAdminAction = (int)row["LAST_ADMIN_ACTION"];
				if (row["GRP_QUEUE_ERROR_INFO"] is string)
				{
					statusRow.ErrorInfo = (string)row["GRP_QUEUE_ERROR_INFO"];
				}
				else
				{
					statusRow.ErrorInfo = allErrorsXmlString;
				}
				statusRow.PercentComplete = (int)row["PERCENT_COMPLETE"];
				DateTime utcDateTime = (DateTime)row["CREATED_DATE"];
				statusRow.QueueEntryTime = PlatformContextUtility.UTCToLocalTime(utcDateTime, _context);
				statusRow.QueueProcessingTime = DateTime.MinValue;
				if (row["PROCESSING_DATE"] is DateTime)
				{
					DateTime utcDateTime2 = (DateTime)row["PROCESSING_DATE"];
					statusRow.QueueProcessingTime = PlatformContextUtility.UTCToLocalTime(utcDateTime2, _context);
				}
				statusRow.QueueCompletedTime = DateTime.MinValue;
				if (row["COMPLETED_DATE"] is DateTime)
				{
					DateTime utcDateTime3 = (DateTime)row["COMPLETED_DATE"];
					statusRow.QueueCompletedTime = PlatformContextUtility.UTCToLocalTime(utcDateTime3, _context);
				}
				if (row["GRP_QUEUE_WAKEUP"] is DateTime)
				{
					DateTime utcDateTime4 = (DateTime)row["GRP_QUEUE_WAKEUP"];
					statusRow.QueueWakeupTime = PlatformContextUtility.UTCToLocalTime(utcDateTime4, _context);
				}
				statusRow.WaitTime = 0;
				statusRow.GroupPriority = (int)row["GRP_QUEUE_PRIORITY"];
				statusRow.CorrelationPriority = (int)row["CPRIORITY"];
				statusRow.CorrelationGUID = (Guid)row["CORRELATION_UID"];
				statusRow.JobGUID = (Guid)row["JOB_UID"];
				statusRow.JobGroupGUID = (Guid)row["TRACKING_UID"];
				statusRow.JobInfoGUID = (Guid)row["JOB_INFO_UID"];
				statusRow.ResourceGUID = (Guid)row["RES_UID"];
				statusRow.QueueID = 1;
				statusRow.MachineName = row["MACHINE_NAME"] as string;
				statusRow.ServiceName = row["SERVICE_NAME"] as string;
				if (row.Table.Columns.Contains("QUEUE_LOCAL_STORAGE") && row["QUEUE_LOCAL_STORAGE"] != DBNull.Value && row["QUEUE_LOCAL_STORAGE"] is byte[])
				{
					byte[] queueLocalStorage = (byte[])row["QUEUE_LOCAL_STORAGE"];
					statusRow.QueueLocalStorage = queueLocalStorage;
				}
				if (includeWaitTime && statusRow.QueuePosition > 0)
				{
					IQueueAccess queueAccess = GetQueueAccess();
					statusRow.WaitTime = queueAccess.GetExpectedWaitTimeForQueuePosition((QueueConstants.QueueMsgType)statusRow.MessageType, statusRow.QueuePosition);
				}
				if (row.Table.Columns.Contains("SERVER_UID") && row["SERVER_UID"] != DBNull.Value && row["SERVER_UID"] is Guid)
				{
					statusRow.ServerId = (Guid)row["SERVER_UID"];
				}
				status.AddStatusRow(statusRow);
			}
		}
	}

	private static QueueConstants.GroupState[] JobStateListToGroupStateList(QueueConstants.JobState[] jobStates)
	{
		QueueConstants.GroupState[] array = null;
		if (jobStates != null && jobStates.Length > 0)
		{
			array = new QueueConstants.GroupState[jobStates.Length];
			for (int i = 0; i < jobStates.Length; i++)
			{
				array[i] = JobStateToGroupState(jobStates[i]);
			}
		}
		return array;
	}

	public IQueueAccess GetQueueAccess()
	{
		return new ProjQueueAccess(_context);
	}

	internal static QueueConstants.JobState GroupStateToJobState(QueueConstants.GroupState groupState)
	{
		if (QueueConstants.GroupStateMap.ContainsKey(groupState))
		{
			return (QueueConstants.JobState)QueueConstants.GroupStateMap[groupState];
		}
		return QueueConstants.JobState.Unknown;
	}

	internal static QueueConstants.GroupState JobStateToGroupState(QueueConstants.JobState jobState)
	{
		if (QueueConstants.JobStateMap.ContainsKey(jobState))
		{
			return (QueueConstants.GroupState)QueueConstants.JobStateMap[jobState];
		}
		return QueueConstants.GroupState.Unknown;
	}

	private QueueConstants.QueueMsgPriority GetPriorityForMessageType(QueueConstants.QueueMsgType messageType)
	{
		QueueConstants.QueueMsgPriority queueMsgPriority = QueueConstants.QueueMsgPriority.Unknown;
		if (!QueueConstants.QueueMsgTable.ContainsKey(messageType))
		{
			_context.Error.SendTraceTag(947152696u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] {0}", "message type not listed in QueueMsgTable. This is a bug");
			throw new QueueException("Can't get Priority for MessageType: " + messageType);
		}
		return ((QueueConstants.QueueMsgInfo)QueueConstants.QueueMsgTable[messageType]).MsgPriority;
	}

	private static int? HistoryDefault(int? hoursHistory)
	{
		if (!hoursHistory.HasValue)
		{
			return null;
		}
		if (hoursHistory.Value < 0)
		{
			return 168;
		}
		if (hoursHistory.Value == 0)
		{
			return null;
		}
		return hoursHistory;
	}

	private static int? RowLimitDefault(int? rowLimit)
	{
		if (!rowLimit.HasValue)
		{
			return null;
		}
		if (rowLimit.Value < 0)
		{
			return 500;
		}
		if (rowLimit.Value == 0)
		{
			return null;
		}
		return rowLimit;
	}

	public static void SendCreateWssSiteMessage(IPlatformContext clientContext, Guid projectUID, string wssURL, Guid projectSiteModeFeatureUID, bool isFullPublish, int lastRevCounter, JobTicket jobTicket)
	{
		QueueSystem queueSystem = new QueueSystem(clientContext);
		Sender queueSender = queueSystem.GetQueueSender();
		queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.CreateWssSite, QueueConstants.QueueMsgPriority.StandardPriority, projectUID, jobTicket);
		queueSender.Send(new CreateWssSiteMessage(projectUID, wssURL, projectSiteModeFeatureUID, isFullPublish, lastRevCounter));
		queueSender.EndMessageGroup();
	}

	public static void SendDeleteWssSiteMessage(IPlatformContext clientContext, Guid projectUID, Guid wstsServerUID, string wstsSubwebName, JobTicket jobTicket)
	{
		QueueSystem queueSystem = new QueueSystem(clientContext);
		Sender queueSender = queueSystem.GetQueueSender();
		queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.DeleteWssSite, QueueConstants.QueueMsgPriority.StandardPriority, projectUID, jobTicket);
		queueSender.Send(new DeleteWssSiteMessage(projectUID, wstsServerUID, wstsSubwebName));
		queueSender.EndMessageGroup();
	}

	public static void SendTimerMessage(IPlatformContext context, QueueConstants.QueueMsgPriority priority, Guid correlationUID, JobTicket jobTicket)
	{
		QueueSystem queueSystem = new QueueSystem(context);
		Sender queueSender = queueSystem.GetQueueSender();
		queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.TimerMessage, priority, correlationUID, jobTicket);
		TimerMessage messageBody = new TimerMessage();
		queueSender.Send(messageBody);
		queueSender.EndMessageGroup();
	}

	public static void SendReportingProjectPublish(IPlatformContext clientContext, Guid projectUID, JobTicket jobTicket, ReportingProjectPublishType projectPublishType)
	{
		SendReportingProjectPublish(clientContext, projectUID, jobTicket, projectPublishType, isPartOfRefresh: false);
	}

	public static void SendReportingProjectPublish(IPlatformContext clientContext, Guid projectUID, JobTicket jobTicket, ReportingProjectPublishType projectPublishType, bool isPartOfRefresh)
	{
		ReportProjectPublishMessageEx reportProjectPublishMessageEx = null;
		try
		{
			reportProjectPublishMessageEx = new ReportProjectPublishMessageEx(projectUID, projectPublishType, isPartOfRefresh);
			QueueSystem queueSystem = new QueueSystem(clientContext);
			Sender queueSender = queueSystem.GetQueueSender();
			queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.ReportingProjectPublish, QueueConstants.QueueMsgPriority.MediumLowPriority, projectUID, jobTicket);
			queueSender.Send(reportProjectPublishMessageEx);
			queueSender.EndMessageGroup();
			clientContext.Error.SendTraceTag(1110802u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, "Successfully queued the RDS message {0}. Message body: {1}.", reportProjectPublishMessageEx.GetType().Name, reportProjectPublishMessageEx.ToString());
		}
		catch (Exception ex)
		{
			string text = "null";
			if (reportProjectPublishMessageEx != null)
			{
				text = reportProjectPublishMessageEx.ToString();
			}
			clientContext.Error.SendTraceTag(947152737u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to queue the RDS message {0}. Messaage body: {1}. Error: {2}.", new object[3]
			{
				reportProjectPublishMessageEx.GetType().Name,
				text,
				ex
			}));
			throw;
		}
	}

	public static void SendReportingProjectSummaryPublish(IPlatformContext clientContext, Guid projectUID, JobTicket jobTicket, bool isFullSummaryPublish)
	{
		ReportSummaryProjectPublishMessageEx reportSummaryProjectPublishMessageEx = null;
		try
		{
			reportSummaryProjectPublishMessageEx = new ReportSummaryProjectPublishMessageEx(projectUID, fullSummaryPublish: false);
			QueueSystem queueSystem = new QueueSystem(clientContext);
			Sender queueSender = queueSystem.GetQueueSender();
			queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.ReportingSummaryPublish, QueueConstants.QueueMsgPriority.MediumLowPriority, projectUID, jobTicket);
			queueSender.Send(reportSummaryProjectPublishMessageEx);
			queueSender.EndMessageGroup();
		}
		catch (Exception ex)
		{
			string text = "null";
			if (reportSummaryProjectPublishMessageEx != null)
			{
				text = reportSummaryProjectPublishMessageEx.ToString();
			}
			clientContext.Error.SendTraceTag(963327086u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to queue the RDS message {0}. Messaage body: {1}. Error: {2}.", new object[3]
			{
				reportSummaryProjectPublishMessageEx.GetType().Name,
				text,
				ex
			}));
			throw;
		}
	}

	public static void SendReportingProjectDelete(IPlatformContext clientContext, Guid projectUID)
	{
		SendReportingProjectDelete(clientContext, projectUID, isPartOfRefresh: false);
	}

	public static void SendReportingProjectDelete(IPlatformContext clientContext, Guid projectUID, bool isPartOfRefresh)
	{
		ReportProjectDeleteMessageEx reportProjectDeleteMessageEx = null;
		try
		{
			reportProjectDeleteMessageEx = new ReportProjectDeleteMessageEx(projectUID, isPartOfRefresh);
			QueueSystem queueSystem = new QueueSystem(clientContext);
			Sender queueSender = queueSystem.GetQueueSender();
			queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.ReportingProjectDelete, QueueConstants.QueueMsgPriority.MediumLowPriority, projectUID);
			queueSender.Send(reportProjectDeleteMessageEx);
			queueSender.EndMessageGroup();
		}
		catch (Exception ex)
		{
			string text = "null";
			if (reportProjectDeleteMessageEx != null)
			{
				text = reportProjectDeleteMessageEx.ToString();
			}
			clientContext.Error.SendTraceTag(947152738u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to queue the RDS message {0}. Messaage body: {1}. Error: {2}.", new object[3]
			{
				reportProjectDeleteMessageEx.GetType().Name,
				text,
				ex
			}));
			throw;
		}
	}

	public static void SendReportingLookupTableChange(IPlatformContext clientContext, Guid lookupTableUID, ReportingChangeType changeType, ReportingLookupTableChange lookupTableChangeType)
	{
		Guid empty = Guid.Empty;
		SendReportingLookupTableChange(clientContext, lookupTableUID, changeType, lookupTableChangeType, isPartOfRefresh: false, empty);
	}

	public static void SendReportingLookupTableChange(IPlatformContext clientContext, Guid lookupTableUID, ReportingChangeType changeType, ReportingLookupTableChange lookupTableChangeType, bool isPartOfRefresh, Guid refreshTrackingUid)
	{
		ReportLookupTableSyncMessageEx reportLookupTableSyncMessageEx = null;
		try
		{
			reportLookupTableSyncMessageEx = new ReportLookupTableSyncMessageEx(lookupTableUID, changeType, lookupTableChangeType, isPartOfRefresh);
			JobTicket jobTicket = CreateReportingJobTicket(PSUtility.NewSequentialUid(), clientContext.TrackingId, refreshTrackingUid, reportLookupTableSyncMessageEx.LookupTableUID);
			QueueSystem queueSystem = new QueueSystem(clientContext);
			try
			{
				Sender queueSender = queueSystem.GetQueueSender();
				SendReportingLookupTableChange(jobTicket, queueSender, reportLookupTableSyncMessageEx);
			}
			catch (CorrelationBlockedException)
			{
				clientContext.Error.ClearGeneralError("Queue", PSErrorID.GeneralQueueCorrelationBlocked);
				queueSystem.CancelCorrelation(lookupTableUID, cancelSendIncompleteJobs: true, cancelProcessingJobs: false);
				Sender queueSender2 = queueSystem.GetQueueSender();
				SendReportingLookupTableChange(jobTicket, queueSender2, reportLookupTableSyncMessageEx);
			}
		}
		catch (Exception ex2)
		{
			string text = "null";
			if (reportLookupTableSyncMessageEx != null)
			{
				text = reportLookupTableSyncMessageEx.ToString();
			}
			clientContext.Error.SendTraceTag(947152739u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to queue the RDS message {0}. Messaage body: {1}. Error: {2}.", new object[3]
			{
				reportLookupTableSyncMessageEx.GetType().Name,
				text,
				ex2
			}));
			throw;
		}
	}

	private static void SendReportingLookupTableChange(JobTicket jobTicket, Sender sender, ReportLookupTableSyncMessageEx lookupMsg)
	{
		sender.BeginMessageGroup(QueueConstants.QueueMsgType.ReportingLookupTableSync, QueueConstants.QueueMsgPriority.MediumLowPriority, lookupMsg.LookupTableUID, jobTicket);
		sender.Send(lookupMsg);
		sender.EndMessageGroup();
	}

	public static void SendReportingCustomFieldMetadataChange(IPlatformContext clientContext, Guid customFieldUID, ReportingChangeType changeType)
	{
		Guid empty = Guid.Empty;
		SendReportingCustomFieldMetadataChange(clientContext, customFieldUID, changeType, isPartOfRefresh: false, empty);
	}

	public static void SendReportingCustomFieldMetadataChange(IPlatformContext clientContext, Guid customFieldUID, ReportingChangeType changeType, bool isPartOfRefresh, Guid refreshTrackingUid)
	{
		ReportCustomFieldMetadataSyncMessageEx reportCustomFieldMetadataSyncMessageEx = null;
		try
		{
			reportCustomFieldMetadataSyncMessageEx = new ReportCustomFieldMetadataSyncMessageEx(customFieldUID, changeType, isPartOfRefresh);
			JobTicket jobTicket = CreateReportingJobTicket(PSUtility.NewSequentialUid(), clientContext.TrackingId, refreshTrackingUid, reportCustomFieldMetadataSyncMessageEx.CustomFieldTypeUID);
			QueueSystem queueSystem = new QueueSystem(clientContext);
			try
			{
				Sender queueSender = queueSystem.GetQueueSender();
				SendReportingCustomFieldMetadataChange(jobTicket, queueSender, reportCustomFieldMetadataSyncMessageEx);
			}
			catch (CorrelationBlockedException)
			{
				clientContext.Error.ClearGeneralError("Queue", PSErrorID.GeneralQueueCorrelationBlocked);
				queueSystem.CancelCorrelation(customFieldUID, cancelSendIncompleteJobs: true, cancelProcessingJobs: false);
				Sender queueSender2 = queueSystem.GetQueueSender();
				SendReportingCustomFieldMetadataChange(jobTicket, queueSender2, reportCustomFieldMetadataSyncMessageEx);
			}
		}
		catch (Exception ex2)
		{
			string text = "null";
			if (reportCustomFieldMetadataSyncMessageEx != null)
			{
				text = reportCustomFieldMetadataSyncMessageEx.ToString();
			}
			clientContext.Error.SendTraceTag(947152740u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to queue the RDS message {0}. Messaage body: {1}. Error: {2}.", new object[3]
			{
				reportCustomFieldMetadataSyncMessageEx.GetType().Name,
				text,
				ex2
			}));
			throw;
		}
	}

	private static void SendReportingCustomFieldMetadataChange(JobTicket jobTicket, Sender sender, ReportCustomFieldMetadataSyncMessageEx customFieldMsg)
	{
		sender.BeginMessageGroup(QueueConstants.QueueMsgType.ReportingCustomFieldMetadataSync, QueueConstants.QueueMsgPriority.MediumLowPriority, customFieldMsg.CustomFieldTypeUID, jobTicket);
		sender.Send(customFieldMsg);
		sender.EndMessageGroup();
	}

	public static void SendReportingUserViewRefresh(IPlatformContext clientContext, Guid entityTypeGuid)
	{
		Guid empty = Guid.Empty;
		SendReportingUserViewRefresh(clientContext, entityTypeGuid, isPartOfRefresh: false, empty);
	}

	public static void SendReportingUserViewRefresh(IPlatformContext clientContext, Guid entityTypeGuid, bool isPartOfRefresh, Guid refreshTrackingUid)
	{
		if (!RDBUtils.IsRDBUserViewsEnabled())
		{
			clientContext.Error.SendTraceTag(8945799u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, "RDBUserViews are not enabled");
			return;
		}
		ReportEntityUserViewRefreshMessageEx reportEntityUserViewRefreshMessageEx = null;
		try
		{
			reportEntityUserViewRefreshMessageEx = new ReportEntityUserViewRefreshMessageEx(entityTypeGuid, isPartOfRefresh);
			JobTicket jobTicket = CreateReportingJobTicket(PSUtility.NewSequentialUid(), clientContext.TrackingId, refreshTrackingUid, reportEntityUserViewRefreshMessageEx.EntityTypeGuid);
			QueueSystem queueSystem = new QueueSystem(clientContext);
			try
			{
				Sender queueSender = queueSystem.GetQueueSender();
				SendReportingUserViewRefresh(jobTicket, queueSender, reportEntityUserViewRefreshMessageEx);
			}
			catch (CorrelationBlockedException)
			{
				clientContext.Error.ClearGeneralError("Queue", PSErrorID.GeneralQueueCorrelationBlocked);
				queueSystem.CancelCorrelation(entityTypeGuid, cancelSendIncompleteJobs: true, cancelProcessingJobs: false);
				Sender queueSender2 = queueSystem.GetQueueSender();
				SendReportingUserViewRefresh(jobTicket, queueSender2, reportEntityUserViewRefreshMessageEx);
			}
		}
		catch (Exception ex2)
		{
			string text = "null";
			if (reportEntityUserViewRefreshMessageEx != null)
			{
				text = reportEntityUserViewRefreshMessageEx.ToString();
			}
			clientContext.Error.SendTraceTag(947152741u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to queue the RDS message {0}. Message body: {1}. Error: {2}.", new object[3]
			{
				reportEntityUserViewRefreshMessageEx.GetType().Name,
				text,
				ex2
			}));
			throw;
		}
	}

	private static void SendReportingUserViewRefresh(JobTicket jobTicket, Sender sender, ReportEntityUserViewRefreshMessageEx userViewMsg)
	{
		sender.BeginMessageGroup(QueueConstants.QueueMsgType.ReportingEntityUserViewRefresh, QueueConstants.QueueMsgPriority.MediumLowPriority, userViewMsg.EntityTypeGuid, jobTicket);
		sender.Send(userViewMsg);
		sender.EndMessageGroup();
	}

	public static void SendBaseCalendarChanged(IPlatformContext clientContext, Guid calendarUid)
	{
		SendBaseCalendarChanged(clientContext, calendarUid, isPartOfRefresh: false);
	}

	public static void SendBaseCalendarChanged(IPlatformContext clientContext, Guid calendarUid, bool isPartOfRefresh)
	{
		ReportBaseCalendarSyncMessageEx reportBaseCalendarSyncMessageEx = null;
		try
		{
			reportBaseCalendarSyncMessageEx = new ReportBaseCalendarSyncMessageEx(calendarUid, isPartOfRefresh);
			QueueSystem queueSystem = new QueueSystem(clientContext);
			try
			{
				Sender queueSender = queueSystem.GetQueueSender();
				SendBaseCalendarChanged(queueSender, reportBaseCalendarSyncMessageEx);
			}
			catch (CorrelationBlockedException)
			{
				clientContext.Error.ClearGeneralError("Queue", PSErrorID.GeneralQueueCorrelationBlocked);
				queueSystem.CancelCorrelation(calendarUid, cancelSendIncompleteJobs: true, cancelProcessingJobs: false);
				Sender queueSender2 = queueSystem.GetQueueSender();
				SendBaseCalendarChanged(queueSender2, reportBaseCalendarSyncMessageEx);
			}
		}
		catch (Exception ex2)
		{
			string text = "null";
			if (reportBaseCalendarSyncMessageEx != null)
			{
				text = reportBaseCalendarSyncMessageEx.ToString();
			}
			clientContext.Error.SendTraceTag(947152742u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to queue the RDS message {0}. Message body: {1}. Error: {2}.", new object[3]
			{
				reportBaseCalendarSyncMessageEx.GetType().Name,
				text,
				ex2
			}));
			throw;
		}
	}

	public static void SendReportingResourceChanged(IPlatformContext clientContext, Guid resourceUID, ReportingResourceChangeType resourceChangeType, ReportingChangeType changeType)
	{
		Guid empty = Guid.Empty;
		SendReportingResourceChanged(clientContext, resourceUID, resourceChangeType, changeType, isPartOfRefresh: false, empty);
	}

	public static void SendReportingResourceChanged(IPlatformContext clientContext, Guid resourceUID, ReportingResourceChangeType resourceChangeType, ReportingChangeType changeType, bool isPartOfRefresh, Guid refreshTrackingUid)
	{
		ReportResourceSyncMessageEx reportResourceSyncMessageEx = null;
		try
		{
			reportResourceSyncMessageEx = new ReportResourceSyncMessageEx(resourceUID, resourceChangeType, changeType, isPartOfRefresh);
			JobTicket jobTicket = CreateReportingJobTicket(PSUtility.NewSequentialUid(), clientContext.TrackingId, refreshTrackingUid, reportResourceSyncMessageEx.ResourceUID);
			QueueSystem queueSystem = new QueueSystem(clientContext);
			try
			{
				Sender queueSender = queueSystem.GetQueueSender();
				SendReportingResourceChanged(jobTicket, queueSender, reportResourceSyncMessageEx);
			}
			catch (CorrelationBlockedException)
			{
				clientContext.Error.ClearGeneralError("Queue", PSErrorID.GeneralQueueCorrelationBlocked);
				queueSystem.CancelCorrelation(resourceUID, cancelSendIncompleteJobs: true, cancelProcessingJobs: false);
				Sender queueSender2 = queueSystem.GetQueueSender();
				SendReportingResourceChanged(jobTicket, queueSender2, reportResourceSyncMessageEx);
			}
		}
		catch (Exception ex2)
		{
			string text = "null";
			if (reportResourceSyncMessageEx != null)
			{
				text = reportResourceSyncMessageEx.ToString();
			}
			clientContext.Error.SendTraceTag(947152743u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to queue the RDS message {0}. Messaage body: {1}. Error: {2}.", new object[3]
			{
				reportResourceSyncMessageEx.GetType().Name,
				text,
				ex2
			}));
			throw;
		}
	}

	private static void SendBaseCalendarChanged(Sender sender, ReportBaseCalendarSyncMessageEx baseCalendarChangeMessage)
	{
		sender.BeginMessageGroup(QueueConstants.QueueMsgType.ReportingBaseCalendarSync, QueueConstants.QueueMsgPriority.MediumLowPriority, baseCalendarChangeMessage.CalendarUID);
		sender.Send(baseCalendarChangeMessage);
		sender.EndMessageGroup();
	}

	private static void SendReportingResourceChanged(JobTicket jobTicket, Sender sender, ReportResourceSyncMessageEx resourceChangeMessage)
	{
		sender.BeginMessageGroup(QueueConstants.QueueMsgType.ReportingResourceSync, QueueConstants.QueueMsgPriority.MediumLowPriority, resourceChangeMessage.ResourceUID, jobTicket);
		sender.Send(resourceChangeMessage);
		sender.EndMessageGroup();
	}

	public static void SendReportingResourcesCapacityUpdate(Guid jobUid, IPlatformContext clientContext, ReportResourceCapacityRangeUpdateMessageEx resourceCapacityMessage)
	{
		Guid empty = Guid.Empty;
		SendReportingResourcesCapacityUpdate(jobUid, clientContext, resourceCapacityMessage, empty);
	}

	public static void SendReportingResourcesCapacityUpdate(Guid jobUid, IPlatformContext clientContext, ReportResourceCapacityRangeUpdateMessageEx resourceCapacityMessage, Guid refreshTrackingUid)
	{
		try
		{
			JobTicket jobTicket = CreateReportingJobTicket(jobUid, clientContext.TrackingId, refreshTrackingUid, ResourceCapacityTimeRangeCorelationUid);
			QueueSystem queueSystem = new QueueSystem(clientContext);
			try
			{
				Sender queueSender = queueSystem.GetQueueSender();
				SendReportingResourcesCapacityUpdate(jobTicket, queueSender, resourceCapacityMessage);
			}
			catch (CorrelationBlockedException)
			{
				clientContext.Error.ClearGeneralError("Queue", PSErrorID.GeneralQueueCorrelationBlocked);
				queueSystem.CancelCorrelation(ResourceCapacityTimeRangeCorelationUid, cancelSendIncompleteJobs: true, cancelProcessingJobs: false);
				Sender queueSender2 = queueSystem.GetQueueSender();
				SendReportingResourcesCapacityUpdate(jobTicket, queueSender2, resourceCapacityMessage);
			}
		}
		catch (Exception ex2)
		{
			string text = "null";
			if (resourceCapacityMessage != null)
			{
				text = resourceCapacityMessage.ToString();
			}
			clientContext.Error.SendTraceTag(947152744u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to queue the RDS message {0}. Message body: {1}. Error: {2}.", new object[3]
			{
				resourceCapacityMessage.GetType().Name,
				text,
				ex2
			}));
			throw;
		}
	}

	private static void SendReportingResourcesCapacityUpdate(JobTicket jobTicket, Sender sender, ReportResourceCapacityRangeUpdateMessageEx resourceCapacityMessage)
	{
		sender.BeginMessageGroup(QueueConstants.QueueMsgType.ReportingResourcesCapacityRangeSync, QueueConstants.QueueMsgPriority.MediumLowPriority, ResourceCapacityTimeRangeCorelationUid, jobTicket);
		sender.Send(resourceCapacityMessage);
		sender.EndMessageGroup();
	}

	public static void SendReportingAttributeCubeSettingsChanged(IPlatformContext clientContext, Guid attributeUid, Guid olapDatabaseUid)
	{
		SendReportingAttributeCubeSettingsChanged(clientContext, attributeUid, olapDatabaseUid, isPartOfRefresh: false);
	}

	public static void SendReportingAttributeCubeSettingsChanged(IPlatformContext clientContext, Guid attributeUid, Guid olapDatabaseUid, bool isPartOfRefresh)
	{
		ReportAttributeCubeSettingsSyncMessageEx2 reportAttributeCubeSettingsSyncMessageEx = null;
		try
		{
			reportAttributeCubeSettingsSyncMessageEx = new ReportAttributeCubeSettingsSyncMessageEx2(attributeUid, olapDatabaseUid, isPartOfRefresh);
			QueueSystem queueSystem = new QueueSystem(clientContext);
			try
			{
				Sender queueSender = queueSystem.GetQueueSender();
				SendReportingAttributeCubeSettingsChanged(queueSender, reportAttributeCubeSettingsSyncMessageEx);
			}
			catch (CorrelationBlockedException)
			{
				clientContext.Error.ClearGeneralError("Queue", PSErrorID.GeneralQueueCorrelationBlocked);
				queueSystem.CancelCorrelation(attributeUid, cancelSendIncompleteJobs: true, cancelProcessingJobs: false);
				Sender queueSender2 = queueSystem.GetQueueSender();
				SendReportingAttributeCubeSettingsChanged(queueSender2, reportAttributeCubeSettingsSyncMessageEx);
			}
		}
		catch (Exception ex2)
		{
			string text = "null";
			if (reportAttributeCubeSettingsSyncMessageEx != null)
			{
				text = reportAttributeCubeSettingsSyncMessageEx.ToString();
			}
			clientContext.Error.SendTraceTag(947152745u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to queue the RDS message {0}. Messaage body: {1}. Error: {2}.", new object[3]
			{
				reportAttributeCubeSettingsSyncMessageEx.GetType().Name,
				text,
				ex2
			}));
			throw;
		}
	}

	public static void SendReportingOlapDatabaseSettingsChanged(IPlatformContext clientContext, Guid olapDatabaseUid, bool IsInactiveTasksEnabled)
	{
		ReportOlapDatabaseSettingsSyncMessageEx2 reportOlapDatabaseSettingsSyncMessageEx = null;
		try
		{
			reportOlapDatabaseSettingsSyncMessageEx = new ReportOlapDatabaseSettingsSyncMessageEx2(olapDatabaseUid, IsInactiveTasksEnabled, isPartOfRefresh: false);
			QueueSystem queueSystem = new QueueSystem(clientContext);
			try
			{
				SendReportingOlapDatabaseSettingsChanged(queueSystem, reportOlapDatabaseSettingsSyncMessageEx);
			}
			catch (CorrelationBlockedException)
			{
				clientContext.Error.ClearGeneralError("Queue", PSErrorID.GeneralQueueCorrelationBlocked);
				queueSystem.CancelCorrelation(reportOlapDatabaseSettingsSyncMessageEx.CorrelationID, cancelSendIncompleteJobs: true, cancelProcessingJobs: false);
				SendReportingOlapDatabaseSettingsChanged(queueSystem, reportOlapDatabaseSettingsSyncMessageEx);
			}
		}
		catch (Exception ex2)
		{
			string text = "null";
			if (reportOlapDatabaseSettingsSyncMessageEx != null)
			{
				text = reportOlapDatabaseSettingsSyncMessageEx.ToString();
			}
			clientContext.Error.SendTraceTag(963064683u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to queue the RDS message {0}. Message body: {1}. Error: {2}.", new object[3]
			{
				reportOlapDatabaseSettingsSyncMessageEx.GetType().Name,
				text,
				ex2
			}));
			throw;
		}
	}

	public static void SendReportingAttributeCubeDepartmentChanged(IPlatformContext clientContext, Guid attributeUid, Guid olapDatabaseUid, Guid customFieldPropUid)
	{
		ReportAttributeCubeDepartmentSyncMessageEx2 reportAttributeCubeDepartmentSyncMessageEx = null;
		try
		{
			reportAttributeCubeDepartmentSyncMessageEx = new ReportAttributeCubeDepartmentSyncMessageEx2(attributeUid, olapDatabaseUid, customFieldPropUid, isPartOfRefresh: false);
			QueueSystem queueSystem = new QueueSystem(clientContext);
			try
			{
				Sender queueSender = queueSystem.GetQueueSender();
				SendReportingAttributeCubeProjectDepartmentChanged(queueSender, reportAttributeCubeDepartmentSyncMessageEx);
			}
			catch (CorrelationBlockedException)
			{
				clientContext.Error.ClearGeneralError("Queue", PSErrorID.GeneralQueueCorrelationBlocked);
				queueSystem.CancelCorrelation(reportAttributeCubeDepartmentSyncMessageEx.CorrelationID, cancelSendIncompleteJobs: true, cancelProcessingJobs: false);
				Sender queueSender2 = queueSystem.GetQueueSender();
				SendReportingAttributeCubeProjectDepartmentChanged(queueSender2, reportAttributeCubeDepartmentSyncMessageEx);
			}
		}
		catch (Exception ex2)
		{
			string text = "null";
			if (reportAttributeCubeDepartmentSyncMessageEx != null)
			{
				text = reportAttributeCubeDepartmentSyncMessageEx.ToString();
			}
			clientContext.Error.SendTraceTag(880291944u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to queue the RDS message {0}. Message body: {1}. Error: {2}.", new object[3]
			{
				reportAttributeCubeDepartmentSyncMessageEx.GetType().Name,
				text,
				ex2
			}));
			throw;
		}
	}

	private static void SendReportingOlapDatabaseSettingsChanged(QueueSystem queueSystem, ReportOlapDatabaseSettingsSyncMessageEx2 settingMsg)
	{
		Sender queueSender = queueSystem.GetQueueSender();
		queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.ReportingOlapDatabaseSettingsSync, QueueConstants.QueueMsgPriority.MediumLowPriority, settingMsg.CorrelationID);
		queueSender.Send(settingMsg);
		queueSender.EndMessageGroup();
	}

	private static void SendReportingAttributeCubeProjectDepartmentChanged(Sender sender, ReportAttributeCubeDepartmentSyncMessageEx2 settingMsg)
	{
		sender.BeginMessageGroup(QueueConstants.QueueMsgType.ReportingAttributeCubeDepartmentSync, QueueConstants.QueueMsgPriority.MediumLowPriority, settingMsg.CorrelationID);
		sender.Send(settingMsg);
		sender.EndMessageGroup();
	}

	private static void SendReportingAttributeCubeSettingsChanged(Sender sender, ReportAttributeCubeSettingsSyncMessageEx2 settingMsg)
	{
		sender.BeginMessageGroup(QueueConstants.QueueMsgType.ReportingAttributeCubeSettingsSync, QueueConstants.QueueMsgPriority.MediumLowPriority, settingMsg.AttributeUID);
		sender.Send(settingMsg);
		sender.EndMessageGroup();
	}

	public static void SendFiscalPeriodChangeMessage(IPlatformContext clientContext)
	{
		Guid empty = Guid.Empty;
		SendFiscalPeriodChangeMessage(clientContext, isPartOfRefresh: false, empty);
	}

	public static void SendFiscalPeriodChangeMessage(IPlatformContext clientContext, bool isPartOfRefresh, Guid refreshTrackingUid)
	{
		ReportFiscalPeriodSyncMessageEx reportFiscalPeriodSyncMessageEx = null;
		try
		{
			reportFiscalPeriodSyncMessageEx = new ReportFiscalPeriodSyncMessageEx(ReportingChangeType.Alter, isPartOfRefresh);
			JobTicket jobTicket = CreateReportingJobTicket(PSUtility.NewSequentialUid(), clientContext.TrackingId, refreshTrackingUid, rdsFiscalPeriodsTCorrelationGuid);
			QueueSystem queueSystem = new QueueSystem(clientContext);
			try
			{
				Sender queueSender = queueSystem.GetQueueSender();
				SendFiscalPeriodChangeMessage(jobTicket, queueSender, reportFiscalPeriodSyncMessageEx);
			}
			catch (CorrelationBlockedException)
			{
				clientContext.Error.ClearGeneralError("Queue", PSErrorID.GeneralQueueCorrelationBlocked);
				queueSystem.CancelCorrelation(rdsFiscalPeriodsTCorrelationGuid, cancelSendIncompleteJobs: true, cancelProcessingJobs: false);
				Sender queueSender2 = queueSystem.GetQueueSender();
				SendFiscalPeriodChangeMessage(jobTicket, queueSender2, reportFiscalPeriodSyncMessageEx);
			}
		}
		catch (Exception ex2)
		{
			string text = "null";
			if (reportFiscalPeriodSyncMessageEx != null)
			{
				text = reportFiscalPeriodSyncMessageEx.ToString();
			}
			clientContext.Error.SendTraceTag(947152746u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to queue the RDS message {0}. Message body: {1}. Error: {2}.", new object[3]
			{
				reportFiscalPeriodSyncMessageEx.GetType().Name,
				text,
				ex2
			}));
			throw;
		}
	}

	private static void SendFiscalPeriodChangeMessage(JobTicket jobTicket, Sender sender, ReportFiscalPeriodSyncMessageEx fiscalPeriodMsg)
	{
		sender.BeginMessageGroup(QueueConstants.QueueMsgType.ReportingFiscalPeriodsSync, QueueConstants.QueueMsgPriority.MediumLowPriority, rdsFiscalPeriodsTCorrelationGuid, jobTicket);
		sender.Send(fiscalPeriodMsg);
		sender.EndMessageGroup();
	}

	public static void SendFiscalPeriodDeleteMessage(IPlatformContext clientContext, int[] iFiscalPeriods)
	{
		Guid empty = Guid.Empty;
		SendFiscalPeriodDeleteMessage(clientContext, iFiscalPeriods, isPartOfRefresh: false, empty);
	}

	public static void SendFiscalPeriodDeleteMessage(IPlatformContext clientContext, int[] iFiscalPeriods, bool isPartOfRefresh, Guid refreshTrackingUid)
	{
		ReportFiscalPeriodSyncMessageEx reportFiscalPeriodSyncMessageEx = null;
		try
		{
			reportFiscalPeriodSyncMessageEx = new ReportFiscalPeriodSyncMessageEx(ReportingChangeType.Delete, iFiscalPeriods, isPartOfRefresh);
			JobTicket jobTicket = CreateReportingJobTicket(PSUtility.NewSequentialUid(), clientContext.TrackingId, refreshTrackingUid, rdsFiscalPeriodsTCorrelationGuid);
			QueueSystem queueSystem = new QueueSystem(clientContext);
			try
			{
				Sender queueSender = queueSystem.GetQueueSender();
				SendFiscalPeriodChangeMessage(jobTicket, queueSender, reportFiscalPeriodSyncMessageEx);
			}
			catch (CorrelationBlockedException)
			{
				clientContext.Error.ClearGeneralError("Queue", PSErrorID.GeneralQueueCorrelationBlocked);
				queueSystem.CancelCorrelation(rdsFiscalPeriodsTCorrelationGuid, cancelSendIncompleteJobs: true, cancelProcessingJobs: false);
				Sender queueSender2 = queueSystem.GetQueueSender();
				SendFiscalPeriodChangeMessage(jobTicket, queueSender2, reportFiscalPeriodSyncMessageEx);
			}
		}
		catch (Exception ex2)
		{
			string text = "null";
			if (reportFiscalPeriodSyncMessageEx != null)
			{
				text = reportFiscalPeriodSyncMessageEx.ToString();
			}
			clientContext.Error.SendTraceTag(947152747u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to queue the RDS message {0}. Message body: {1}. Error: {2}.", new object[3]
			{
				reportFiscalPeriodSyncMessageEx.GetType().Name,
				text,
				ex2
			}));
			throw;
		}
	}

	private static void SendReportingEptSync(Guid correlationUID, JobTicket jobTicket, Sender sender, ReportEptSyncMessage eptSyncMsg)
	{
		sender.BeginMessageGroup(QueueConstants.QueueMsgType.ReportEptSync, QueueConstants.QueueMsgPriority.MediumLowPriority, correlationUID, jobTicket);
		sender.Send(eptSyncMsg);
		sender.EndMessageGroup();
	}

	public static void SendReportingEptSync(Guid enterpriseProjectTypeUID, EnterpriseProjectTypeSyncAction action, IPlatformContext clientContext, Guid refreshTrackingUid)
	{
		ReportEptSyncMessage reportEptSyncMessage = null;
		try
		{
			JobTicket jobTicket = CreateReportingJobTicket(PSUtility.NewSequentialUid(), clientContext.TrackingId, refreshTrackingUid, enterpriseProjectTypeUID);
			reportEptSyncMessage = new ReportEptSyncMessage(enterpriseProjectTypeUID, action, refreshTrackingUid != Guid.Empty);
			QueueSystem queueSystem = new QueueSystem(clientContext);
			try
			{
				Sender queueSender = queueSystem.GetQueueSender();
				SendReportingEptSync(enterpriseProjectTypeUID, jobTicket, queueSender, reportEptSyncMessage);
			}
			catch (CorrelationBlockedException)
			{
				clientContext.Error.ClearGeneralError("Queue", PSErrorID.GeneralQueueCorrelationBlocked);
				queueSystem.CancelCorrelation(enterpriseProjectTypeUID, cancelSendIncompleteJobs: true, cancelProcessingJobs: false);
				Sender queueSender2 = queueSystem.GetQueueSender();
				SendReportingEptSync(enterpriseProjectTypeUID, jobTicket, queueSender2, reportEptSyncMessage);
			}
		}
		catch (Exception ex2)
		{
			string text = "null";
			if (reportEptSyncMessage != null)
			{
				text = reportEptSyncMessage.ToString();
			}
			clientContext.Error.SendTraceTag(963196727u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to queue the RDS message {0}. Messaage body: {1}. Error: {2}.", new object[3]
			{
				reportEptSyncMessage.GetType().Name,
				text,
				ex2
			}));
			throw;
		}
	}

	private static void SendReportingSolutionCommitedDecisionChange(JobTicket jobTicket, Sender sender, ReportCommitedSolutionDecisionSyncMessage commitSyncMessage)
	{
		sender.BeginMessageGroup(QueueConstants.QueueMsgType.ReportingSolutionCommitedDecisionSync, QueueConstants.QueueMsgPriority.MediumLowPriority, rdsCommitedDecisionsSyncCorrelationGuid, jobTicket);
		sender.Send(commitSyncMessage);
		sender.EndMessageGroup();
	}

	public static void SendReportingSolutionCommitedDecisionChange(Guid optimizerSolutionUid, IPlatformContext clientContext, Guid refreshTrackingUid)
	{
		ReportCommitedSolutionDecisionSyncMessage reportCommitedSolutionDecisionSyncMessage = null;
		try
		{
			JobTicket jobTicket = CreateReportingJobTicket(PSUtility.NewSequentialUid(), clientContext.TrackingId, refreshTrackingUid, rdsCommitedDecisionsSyncCorrelationGuid);
			reportCommitedSolutionDecisionSyncMessage = new ReportCommitedSolutionDecisionSyncMessage(optimizerSolutionUid, refreshTrackingUid != Guid.Empty);
			QueueSystem queueSystem = new QueueSystem(clientContext);
			SendReportingSolutionCommitedDecisionChange(jobTicket, queueSystem.GetQueueSender(), reportCommitedSolutionDecisionSyncMessage);
		}
		catch (Exception ex)
		{
			string text = "null";
			if (reportCommitedSolutionDecisionSyncMessage != null)
			{
				text = reportCommitedSolutionDecisionSyncMessage.ToString();
			}
			clientContext.Error.SendTraceTag(963473200u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to queue the RDS message {0}. Messaage body: {1}. Error: {2}.", new object[3]
			{
				reportCommitedSolutionDecisionSyncMessage.GetType().Name,
				text,
				ex
			}));
			throw;
		}
	}

	public static void SendTimesheetProjectAggregationMessage(IPlatformContext clientContext, Guid periodUid, bool isPartOfRefresh)
	{
		ReportTimesheetProjectAggregationMessage reportTimesheetProjectAggregationMessage = null;
		try
		{
			reportTimesheetProjectAggregationMessage = new ReportTimesheetProjectAggregationMessage(periodUid, isPartOfRefresh);
			QueueSystem queueSystem = new QueueSystem(clientContext);
			try
			{
				Sender queueSender = queueSystem.GetQueueSender();
				SendTimesheetProjectAggregationMessage(queueSender, reportTimesheetProjectAggregationMessage);
			}
			catch (CorrelationBlockedException)
			{
				clientContext.Error.ClearGeneralError("Queue", PSErrorID.GeneralQueueCorrelationBlocked);
				queueSystem.CancelCorrelation(periodUid, cancelSendIncompleteJobs: true, cancelProcessingJobs: false);
				Sender queueSender2 = queueSystem.GetQueueSender();
				SendTimesheetProjectAggregationMessage(queueSender2, reportTimesheetProjectAggregationMessage);
			}
		}
		catch (Exception ex2)
		{
			string text = "null";
			if (reportTimesheetProjectAggregationMessage != null)
			{
				text = reportTimesheetProjectAggregationMessage.ToString();
			}
			clientContext.Error.SendTraceTag(895709543u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to queue the RDS message {0}. Message body: {1}. Error: {2}.", new object[3]
			{
				reportTimesheetProjectAggregationMessage.GetType().Name,
				text,
				ex2
			}));
			throw;
		}
	}

	private static void SendTimesheetProjectAggregationMessage(Sender sender, ReportTimesheetProjectAggregationMessage timesheetProjectAggregationMsg)
	{
		sender.BeginMessageGroup(QueueConstants.QueueMsgType.ReportingTimesheetProjectAggregation, QueueConstants.QueueMsgPriority.LowPriority, timesheetProjectAggregationMsg.PeriodUid);
		sender.Send(timesheetProjectAggregationMsg);
		sender.EndMessageGroup();
	}

	public static void SendTimesheetSaveMessage(IPlatformContext clientContext, Guid timesheetUid)
	{
		SendTimesheetSaveMessage(clientContext, timesheetUid, isPartOfRefresh: false);
	}

	public static void SendTimesheetSaveMessage(IPlatformContext clientContext, Guid timesheetUid, bool isPartOfRefresh)
	{
		ReportTimesheetSaveMessageEx reportTimesheetSaveMessageEx = null;
		try
		{
			reportTimesheetSaveMessageEx = new ReportTimesheetSaveMessageEx(timesheetUid, isPartOfRefresh);
			QueueSystem queueSystem = new QueueSystem(clientContext);
			Sender queueSender = queueSystem.GetQueueSender();
			queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.ReportingTimesheetSave, QueueConstants.QueueMsgPriority.MediumLowPriority, timesheetUid);
			queueSender.Send(reportTimesheetSaveMessageEx);
			queueSender.EndMessageGroup();
		}
		catch (Exception ex)
		{
			string text = "null";
			if (reportTimesheetSaveMessageEx != null)
			{
				text = reportTimesheetSaveMessageEx.ToString();
			}
			clientContext.Error.SendTraceTag(947152748u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to queue the RDS message {0}. Messaage body: {1}. Error: {2}.", new object[3]
			{
				reportTimesheetSaveMessageEx.GetType().Name,
				text,
				ex
			}));
			clientContext.Error.AddGeneralErrorTag(929576040u, ULSCat.msoulscat_PS_ProjectReporting, "SendTimesheetSaveMessage failed to queue the message", PSErrorID.ReportingQueueMessageSubmitFailed, reportTimesheetSaveMessageEx.GetType().Name, text, ex.Message);
		}
	}

	public static void SendTimesheetAdjustMessage(IPlatformContext clientContext, Guid timesheetUid, Guid adjustmentUid)
	{
		SendTimesheetAdjustMessage(clientContext, timesheetUid, adjustmentUid, isPartOfRefresh: false);
	}

	public static void SendTimesheetAdjustMessage(IPlatformContext clientContext, Guid timesheetUid, Guid adjustmentUid, bool isPartOfRefresh)
	{
		ReportTimesheetAdjustMessageEx reportTimesheetAdjustMessageEx = null;
		try
		{
			reportTimesheetAdjustMessageEx = new ReportTimesheetAdjustMessageEx(timesheetUid, adjustmentUid, isPartOfRefresh);
			QueueSystem queueSystem = new QueueSystem(clientContext);
			Sender queueSender = queueSystem.GetQueueSender();
			queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.ReportingTimesheetAdjust, QueueConstants.QueueMsgPriority.MediumLowPriority, timesheetUid);
			queueSender.Send(reportTimesheetAdjustMessageEx);
			queueSender.EndMessageGroup();
		}
		catch (Exception ex)
		{
			string text = "null";
			if (reportTimesheetAdjustMessageEx != null)
			{
				text = reportTimesheetAdjustMessageEx.ToString();
			}
			clientContext.Error.SendTraceTag(947152749u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to queue the RDS message {0}. Messaage body: {1}. Error: {2}.", new object[3]
			{
				reportTimesheetAdjustMessageEx.GetType().Name,
				text,
				ex
			}));
			clientContext.Error.AddGeneralErrorTag(929576041u, ULSCat.msoulscat_PS_ProjectReporting, "SendTimesheetAdjustMessage failed to queue the message", PSErrorID.ReportingQueueMessageSubmitFailed, reportTimesheetAdjustMessageEx.GetType().Name, text, ex.Message);
		}
	}

	public static void SendTimesheetStatusChangeMessage(IPlatformContext clientContext, Guid timesheetUid, TimesheetEnum.Status newStatus, DateTime modifiedDate, Guid resourceUid, string resourceName)
	{
		SendTimesheetStatusChangeMessage(clientContext, timesheetUid, newStatus, modifiedDate, resourceUid, resourceName, isPartOfRefresh: false);
	}

	public static void SendTimesheetStatusChangeMessage(IPlatformContext clientContext, Guid timesheetUid, TimesheetEnum.Status newStatus, DateTime modifiedDate, Guid resourceUid, string resourceName, bool isPartOfRefresh)
	{
		ReportTimesheetStatusSyncMessageEx reportTimesheetStatusSyncMessageEx = null;
		try
		{
			reportTimesheetStatusSyncMessageEx = new ReportTimesheetStatusSyncMessageEx(timesheetUid, newStatus, modifiedDate, resourceUid, resourceName, isPartOfRefresh);
			QueueSystem queueSystem = new QueueSystem(clientContext);
			Sender queueSender = queueSystem.GetQueueSender();
			queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.ReportingTimesheetStatusSync, QueueConstants.QueueMsgPriority.MediumLowPriority, timesheetUid);
			queueSender.Send(reportTimesheetStatusSyncMessageEx);
			queueSender.EndMessageGroup();
		}
		catch (Exception ex)
		{
			string text = "null";
			if (reportTimesheetStatusSyncMessageEx != null)
			{
				text = reportTimesheetStatusSyncMessageEx.ToString();
			}
			clientContext.Error.SendTraceTag(947152750u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to queue the RDS message {0}. Message body: {1}. Error: {2}.", new object[3]
			{
				reportTimesheetStatusSyncMessageEx.GetType().Name,
				text,
				ex
			}));
			clientContext.Error.AddGeneralErrorTag(929576042u, ULSCat.msoulscat_PS_ProjectReporting, "SendTimesheetStatusChangeMessage failed to queue the message", PSErrorID.ReportingQueueMessageSubmitFailed, reportTimesheetStatusSyncMessageEx.GetType().Name, text, ex.Message);
		}
	}

	public static void SendTimesheetPeriodModifyMessage(IPlatformContext clientContext, Guid periodUid, DateTime periodStartDate, DateTime periodEndDate, string periodName, TimesheetEnum.PeriodState periodStatus)
	{
		SendTimesheetPeriodModifyMessage(clientContext, periodUid, periodStartDate, periodEndDate, periodName, periodStatus, isPartOfRefresh: false);
	}

	public static void SendTimesheetPeriodModifyMessage(IPlatformContext clientContext, Guid periodUid, DateTime periodStartDate, DateTime periodEndDate, string periodName, TimesheetEnum.PeriodState periodStatus, bool isPartOfRefresh)
	{
		ReportTimesheetPeriodSyncMessageEx reportTimesheetPeriodSyncMessageEx = null;
		try
		{
			reportTimesheetPeriodSyncMessageEx = new ReportTimesheetPeriodSyncMessageEx(periodUid, periodStartDate, periodEndDate, periodName, periodStatus, isPartOfRefresh);
			QueueSystem queueSystem = new QueueSystem(clientContext);
			Sender queueSender = queueSystem.GetQueueSender();
			queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.ReportingTimesheetPeriodSync, QueueConstants.QueueMsgPriority.MediumLowPriority, periodUid);
			queueSender.Send(reportTimesheetPeriodSyncMessageEx);
			queueSender.EndMessageGroup();
		}
		catch (Exception ex)
		{
			string text = "null";
			if (reportTimesheetPeriodSyncMessageEx != null)
			{
				text = reportTimesheetPeriodSyncMessageEx.ToString();
			}
			clientContext.Error.SendTraceTag(947152751u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to queue the RDS message {0}. Message body: {1}. Error: {2}.", new object[3]
			{
				reportTimesheetPeriodSyncMessageEx.GetType().Name,
				text,
				ex
			}));
			clientContext.Error.AddGeneralErrorTag(929576043u, ULSCat.msoulscat_PS_ProjectReporting, "SendTimesheetPeriodModifyMessage failed to queue the message", PSErrorID.ReportingQueueMessageSubmitFailed, reportTimesheetPeriodSyncMessageEx.GetType().Name, text, ex.Message);
		}
	}

	public static void SendTimesheetClassCreateMessage(IPlatformContext clientContext, Guid classUid, TimesheetEnum.LineClassType classType, string className, string classDescription)
	{
		SendTimesheetClassCreateMessage(clientContext, classUid, classType, className, classDescription, isPartOfRefresh: false);
	}

	public static void SendTimesheetClassCreateMessage(IPlatformContext clientContext, Guid classUid, TimesheetEnum.LineClassType classType, string className, string classDescription, bool isPartOfRefresh)
	{
		ReportTimesheetClassSyncMessageEx reportTimesheetClassSyncMessageEx = null;
		try
		{
			reportTimesheetClassSyncMessageEx = new ReportTimesheetClassSyncMessageEx(classUid, classType, className, classDescription, isPartOfRefresh);
			QueueSystem queueSystem = new QueueSystem(clientContext);
			Sender queueSender = queueSystem.GetQueueSender();
			queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.ReportingTimesheetClassSync, QueueConstants.QueueMsgPriority.MediumLowPriority, classUid);
			queueSender.Send(reportTimesheetClassSyncMessageEx);
			queueSender.EndMessageGroup();
		}
		catch (Exception ex)
		{
			string text = "null";
			if (reportTimesheetClassSyncMessageEx != null)
			{
				text = reportTimesheetClassSyncMessageEx.ToString();
			}
			clientContext.Error.SendTraceTag(947152752u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to queue the RDS message {0}. Message body: {1}. Error: {2}.", new object[3]
			{
				reportTimesheetClassSyncMessageEx.GetType().Name,
				text,
				ex
			}));
			clientContext.Error.AddGeneralErrorTag(929576044u, ULSCat.msoulscat_PS_ProjectReporting, "SendTimesheetClassCreateMessage failed to queue the message", PSErrorID.ReportingQueueMessageSubmitFailed, reportTimesheetClassSyncMessageEx.GetType().Name, text, ex.Message);
		}
	}

	public static void SendTimesheetDeleteMessage(IPlatformContext clientContext, Guid timesheetUid)
	{
		SendTimesheetDeleteMessage(clientContext, timesheetUid, isPartOfRefresh: false);
	}

	public static void SendTimesheetDeleteMessage(IPlatformContext clientContext, Guid timesheetUid, bool isPartOfRefresh)
	{
		ReportTimesheetDeleteMessageEx reportTimesheetDeleteMessageEx = null;
		try
		{
			reportTimesheetDeleteMessageEx = new ReportTimesheetDeleteMessageEx(timesheetUid, isPartOfRefresh);
			QueueSystem queueSystem = new QueueSystem(clientContext);
			Sender queueSender = queueSystem.GetQueueSender();
			queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.ReportingTimesheetDelete, QueueConstants.QueueMsgPriority.MediumLowPriority, timesheetUid);
			queueSender.Send(reportTimesheetDeleteMessageEx);
			queueSender.EndMessageGroup();
		}
		catch (Exception ex)
		{
			string text = "null";
			if (reportTimesheetDeleteMessageEx != null)
			{
				text = reportTimesheetDeleteMessageEx.ToString();
			}
			clientContext.Error.SendTraceTag(947152753u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to queue the RDS message {0}. Message body: {1}. Error: {2}.", new object[3]
			{
				reportTimesheetDeleteMessageEx.GetType().Name,
				text,
				ex
			}));
			clientContext.Error.AddGeneralErrorTag(929576045u, ULSCat.msoulscat_PS_ProjectReporting, "SendTimesheetDeleteMessage failed to queue the message", PSErrorID.ReportingQueueMessageSubmitFailed, reportTimesheetDeleteMessageEx.GetType().Name, text, ex.Message);
		}
	}

	public static void SendTimesheetPeriodDeleteMessage(IPlatformContext clientContext, Guid periodUid)
	{
		SendTimesheetPeriodDeleteMessage(clientContext, periodUid, isPartOfRefresh: false);
	}

	public static void SendTimesheetPeriodDeleteMessage(IPlatformContext clientContext, Guid periodUid, bool isPartOfRefresh)
	{
		ReportTimesheetPeriodDeleteMessageEx reportTimesheetPeriodDeleteMessageEx = null;
		try
		{
			reportTimesheetPeriodDeleteMessageEx = new ReportTimesheetPeriodDeleteMessageEx(periodUid, isPartOfRefresh);
			QueueSystem queueSystem = new QueueSystem(clientContext);
			Sender queueSender = queueSystem.GetQueueSender();
			queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.ReportingTimesheetPeriodDelete, QueueConstants.QueueMsgPriority.MediumLowPriority, periodUid);
			queueSender.Send(reportTimesheetPeriodDeleteMessageEx);
			queueSender.EndMessageGroup();
		}
		catch (Exception ex)
		{
			string text = "null";
			if (reportTimesheetPeriodDeleteMessageEx != null)
			{
				text = reportTimesheetPeriodDeleteMessageEx.ToString();
			}
			clientContext.Error.SendTraceTag(947152754u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to queue the RDS message {0}. Message body: {1}. Error: {2}.", new object[3]
			{
				reportTimesheetPeriodDeleteMessageEx.GetType().Name,
				text,
				ex
			}));
			clientContext.Error.AddGeneralErrorTag(929576046u, ULSCat.msoulscat_PS_ProjectReporting, "SendTimesheetPeriodDeleteMessage failed to queue the message", PSErrorID.ReportingQueueMessageSubmitFailed, reportTimesheetPeriodDeleteMessageEx.GetType().Name, text, ex.Message);
		}
	}

	public static void SendSynchronizeSPList(Guid jobUid, IPlatformContext clientContext, Guid projectUid, PWSListTemplateType templateType)
	{
		Microsoft.Office.Project.Server.Library.Reporting.WSSReportingSyncTypes wSSReportingSyncTypes = Microsoft.Office.Project.Server.Library.Reporting.WSSReportingSyncTypes.All;
		switch (templateType)
		{
		default:
			return;
		case PWSListTemplateType.Documents:
			wSSReportingSyncTypes = Microsoft.Office.Project.Server.Library.Reporting.WSSReportingSyncTypes.Documents;
			break;
		case PWSListTemplateType.Risks:
			wSSReportingSyncTypes = Microsoft.Office.Project.Server.Library.Reporting.WSSReportingSyncTypes.Risks;
			break;
		case PWSListTemplateType.Issues:
			wSSReportingSyncTypes = Microsoft.Office.Project.Server.Library.Reporting.WSSReportingSyncTypes.Issues;
			break;
		}
		SendSynchronizeProjectWorkspaceMessage(jobUid, clientContext, projectUid, forceFullSync: false, wSSReportingSyncTypes, isPartOfRefresh: false, Guid.Empty);
	}

	public static void SendSynchronizeProjectWorkspaceMessage(Guid jobUid, IPlatformContext clientContext, Guid projectUid, bool forceFullSync)
	{
		Guid empty = Guid.Empty;
		SendSynchronizeProjectWorkspaceMessage(jobUid, clientContext, projectUid, forceFullSync, Microsoft.Office.Project.Server.Library.Reporting.WSSReportingSyncTypes.All, isPartOfRefresh: false, empty);
	}

	private bool IsSynchronizeProjectWorkspaceJobNeeded(Guid projectUID, QueueConstants.QueueMsgType msgType)
	{
		IQueueAccess queueAccess = GetQueueAccess();
		return !queueAccess.JobExists(projectUID, QueueConstants.GroupState.Unlocked, msgType);
	}

	public static void SendSynchronizeProjectWorkspaceMessage(Guid jobUid, IPlatformContext clientContext, Guid projectUid, bool forceFullSync, Microsoft.Office.Project.Server.Library.Reporting.WSSReportingSyncTypes synchType, bool isPartOfRefresh, Guid refreshTrackingUid)
	{
		WSSSyncMessageEx wSSSyncMessageEx = null;
		try
		{
			wSSSyncMessageEx = new WSSSyncMessageEx(projectUid, forceFullSync, synchType, isPartOfRefresh);
			JobTicket jobTicket = CreateReportingJobTicket(jobUid, clientContext.TrackingId, refreshTrackingUid, projectUid);
			QueueSystem queueSystem = new QueueSystem(clientContext);
			Sender queueSender = queueSystem.GetQueueSender();
			QueueConstants.QueueMsgType queueMsgType = synchType switch
			{
				Microsoft.Office.Project.Server.Library.Reporting.WSSReportingSyncTypes.Issues => QueueConstants.QueueMsgType.ReportingWSSIssueSync, 
				Microsoft.Office.Project.Server.Library.Reporting.WSSReportingSyncTypes.Risks => QueueConstants.QueueMsgType.ReportingWSSRiskSync, 
				Microsoft.Office.Project.Server.Library.Reporting.WSSReportingSyncTypes.Documents => QueueConstants.QueueMsgType.ReportingWSSDocSync, 
				Microsoft.Office.Project.Server.Library.Reporting.WSSReportingSyncTypes.Deliverables => QueueConstants.QueueMsgType.ReportingWSSDeliverableSync, 
				_ => QueueConstants.QueueMsgType.ReportingWSSSync, 
			};
			if ((queueMsgType == QueueConstants.QueueMsgType.ReportingWSSIssueSync || queueMsgType == QueueConstants.QueueMsgType.ReportingWSSRiskSync || queueMsgType == QueueConstants.QueueMsgType.ReportingWSSDocSync) && !queueSystem.IsSynchronizeProjectWorkspaceJobNeeded(projectUid, queueMsgType))
			{
				clientContext.Error.SendTraceTag(19944333u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "{0} job already exists for project {1}. Skip adding it.", new object[2] { queueMsgType, projectUid }));
			}
			else
			{
				queueSender.BeginMessageGroup(queueMsgType, QueueConstants.QueueMsgPriority.MediumLowPriority, projectUid, jobTicket);
				queueSender.Send(wSSSyncMessageEx);
				queueSender.EndMessageGroup();
			}
		}
		catch (Exception ex)
		{
			string text = "null";
			if (wSSSyncMessageEx != null)
			{
				text = wSSSyncMessageEx.ToString();
			}
			clientContext.Error.SendTraceTag(947152755u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to queue the RDS message {0}. Messaage body: {1}. Error: {2}.", new object[3]
			{
				wSSSyncMessageEx.GetType().Name,
				text,
				ex
			}));
			throw;
		}
	}

	public static void SendReportingRefresh(MessageAreaType messageAreaType, RefreshErrorMode refreshErrorMode, bool lockRDBOnErrors, IPlatformContext clientContext, TimeSpan sleepTime, JobTicket jobTicket)
	{
		if (messageAreaType == MessageAreaType.All)
		{
			InternalSendReportingRefresh(MessageAreaType.Epm, refreshErrorMode, lockRDBOnErrors, clientContext, sleepTime, jobTicket);
			InternalSendReportingRefresh(MessageAreaType.Wss, refreshErrorMode, lockRDBOnErrors, clientContext, sleepTime, jobTicket);
			InternalSendReportingRefresh(MessageAreaType.Timesheet, refreshErrorMode, lockRDBOnErrors, clientContext, sleepTime, jobTicket);
		}
		else
		{
			InternalSendReportingRefresh(messageAreaType, refreshErrorMode, lockRDBOnErrors, clientContext, sleepTime, jobTicket);
		}
	}

	public static Guid GetReportingRefreshCorrelationUIDForArea(MessageAreaType messageAreaType)
	{
		return messageAreaType switch
		{
			MessageAreaType.Epm => EpmRefreshCorelationUid, 
			MessageAreaType.Wss => WssRefreshCorelationUid, 
			MessageAreaType.Timesheet => TSRefreshCorelationUid, 
			_ => throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Invalid message area type specified: {0}", new object[1] { messageAreaType })), 
		};
	}

	private static void InternalSendReportingRefresh(MessageAreaType messageAreaType, RefreshErrorMode refreshErrorMode, bool lockRDBOnErrors, IPlatformContext clientContext, TimeSpan sleepTime, JobTicket jobTicket)
	{
		ReportRefreshMessage reportRefreshMessage = new ReportRefreshMessage(messageAreaType, refreshErrorMode, lockRDBOnErrors, sleepTime);
		try
		{
			QueueSystem queueSystem = new QueueSystem(clientContext);
			Sender queueSender = queueSystem.GetQueueSender();
			queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.ReportingRefresh, QueueConstants.QueueMsgPriority.MediumHighPriority, GetReportingRefreshCorrelationUIDForArea(messageAreaType), jobTicket);
			queueSender.Send(reportRefreshMessage);
			queueSender.EndMessageGroup();
		}
		catch (Exception ex)
		{
			string text = "null";
			if (reportRefreshMessage != null)
			{
				text = reportRefreshMessage.ToString();
			}
			clientContext.Error.SendTraceTag(959788658u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "Failed to queue the RDS message {0}. Messaage body: {1}. Error: {2}.", reportRefreshMessage.GetType().Name, text, ex);
			throw;
		}
	}

	private static JobTicket CreateReportingJobTicket(Guid jobUid, Guid trackingUid, Guid refreshTrackingUid, Guid correlationUid)
	{
		return new JobTicket(jobUid, trackingUid, (refreshTrackingUid != Guid.Empty) ? refreshTrackingUid : correlationUid);
	}

	public static void SendNotificationMessage(IPlatformContext clientContext, NotificationData notificationData)
	{
		try
		{
			QueueSystem queueSystem = new QueueSystem(clientContext);
			Sender queueSender = queueSystem.GetQueueSender();
			queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.NotificationMessage, QueueConstants.QueueMsgPriority.LowPriority, PSUtility.NewSequentialUid());
			queueSender.Send(notificationData);
			queueSender.EndMessageGroup();
		}
		catch (Exception ex)
		{
			string text = "null";
			if (notificationData != null)
			{
				text = notificationData.ToString();
			}
			clientContext.Error.SendTraceTag(947152756u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "Failed to queue the Notification message {0}. Messaage body: {1}. Error: {2}.", notificationData.GetType().Name, text, ex);
		}
	}

	public static void SendAdSyncErpMessage(IPlatformContext context, Guid jobUid, QueueConstants.QueueMsgPriority priority)
	{
		QueueSystem queueSystem = new QueueSystem(context);
		Sender queueSender = queueSystem.GetQueueSender();
		queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.AdSyncERP, priority, AdSyncMessageCorelationUid, jobUid);
		queueSender.Send(new AdSyncERPMessage());
		queueSender.EndMessageGroup();
	}

	public static void SendAdSyncGroupMessage(IPlatformContext context, Guid jobUid, QueueConstants.QueueMsgPriority priority)
	{
		QueueSystem queueSystem = new QueueSystem(context);
		Sender queueSender = queueSystem.GetQueueSender();
		queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.AdSyncGroup, priority, AdSyncMessageCorelationUid, jobUid);
		queueSender.Send(new AdSyncGroupMessage());
		queueSender.EndMessageGroup();
	}

	internal void UnlockStaleServerGroups()
	{
		IQueueAccess queueAccess = GetQueueAccess();
		queueAccess.UnlockStaleServerGroups(out var unlockedGroupCount);
		ULS.SendTraceTag(2151823u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Verbose, "unlocked stale server groups, count = {0}", unlockedGroupCount);
		QueueUtils.NotifyJobsAvailableToQueueService(_context, unlockedGroupCount);
	}

	internal QueueStatusDataSet GetStaleServerGroups()
	{
		IQueueAccess queueAccess = GetQueueAccess();
		return queueAccess.GetStaleServerGroups();
	}

	public IEnumerable<Guid> GetTimedOutServers()
	{
		IQueueAccess queueAccess = GetQueueAccess();
		return queueAccess.GetTimedOutServers();
	}

	public int GetProcessingServerCount()
	{
		IQueueAccess queueAccess = GetQueueAccess();
		return queueAccess.GetProcessingServerCount();
	}

	public int GetWaitingCorrelationCount()
	{
		IQueueAccess queueAccess = GetQueueAccess();
		return queueAccess.GetWaitingCorrelationCount();
	}
}
