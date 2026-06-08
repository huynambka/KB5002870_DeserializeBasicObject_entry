using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading;
using Cil;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Errors;
using Microsoft.Office.Project.Server.GlobalEnums;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

internal class MessageProcessor : IDisposable
{
	private static ConcurrentDictionary<Guid, MessageProcessor> s_messageProcessors = new ConcurrentDictionary<Guid, MessageProcessor>();

	private IPlatformContext _context;

	private IQueuePerfMon _perfMon;

	private MessageProcessorContext _mpContext;

	private CancellationTokenSource _messageCancellationTokenSource = new CancellationTokenSource();

	private CancellationTokenSource _cancellationTokenSource;

	private SafeCallbackManager _safeCallbackManager = new SafeCallbackManager();

	private IQueueAccess _queueAccess;

	private Guid _serverId;

	private bool _disposed;

	public MessageProcessorContext MPContext => _mpContext;

	public static QueueInFlightJobData[] GetInFlightJobData()
	{
		Dictionary<Guid, HashSet<Guid>> jobIdsBySiteId = new Dictionary<Guid, HashSet<Guid>>();
		foreach (MessageProcessor value2 in s_messageProcessors.Values)
		{
			Guid siteGuid = value2.MPContext.MessageGroup.ContextInfo.SiteGuid;
			Guid jobUID = value2.MPContext.GroupJobTicket.JobUID;
			if (!jobIdsBySiteId.TryGetValue(siteGuid, out var value))
			{
				value = new HashSet<Guid>();
				jobIdsBySiteId.Add(siteGuid, value);
			}
			value.Add(jobUID);
		}
		return jobIdsBySiteId.Keys.AsParallel().SelectMany(delegate(Guid siteId)
		{
			QueueStatusRequestDataSet queueStatusRequestDataSet = new QueueStatusRequestDataSet();
			foreach (Guid item in jobIdsBySiteId[siteId])
			{
				QueueStatusRequestDataSet.StatusRequestRow statusRequestRow = queueStatusRequestDataSet.StatusRequest.NewStatusRequestRow();
				statusRequestRow.JobGUID = item;
				queueStatusRequestDataSet.StatusRequest.AddStatusRequestRow(statusRequestRow);
			}
			queueStatusRequestDataSet.StatusRequest.AcceptChanges();
			IPlatformContext platformContext = ContextFactory.CreatePlatformContextForQueue(siteId, (SPUrlZone)0);
			try
			{
				QueueSystem queueSystem = new QueueSystem(platformContext);
				QueueStatusDataSet queueStatusDataSet = queueSystem.ReadJobStatus(queueStatusRequestDataSet, includeWaitTime: true, QueueConstants.SortColumn.Undefined, QueueConstants.SortOrder.Undefined);
				return queueStatusDataSet.Status.Rows.OfType<QueueStatusDataSet.StatusRow>().Select(delegate(QueueStatusDataSet.StatusRow row)
				{
					DateTime dateTime = PlatformContextUtility.LocalTimeToUTC(row.QueueEntryTime, platformContext);
					DateTime dateTime2 = PlatformContextUtility.LocalTimeToUTC(row.QueueProcessingTime, platformContext);
					return new QueueInFlightJobData
					{
						JobId = row.JobGUID,
						MessageType = (QueueConstants.QueueMsgType)row.MessageType,
						JobState = (QueueConstants.JobState)row.JobCompletionState,
						SiteId = siteId,
						SiteUrl = platformContext.Site.Url,
						ServerName = ((SPPersistedObject)SPServer.Local).DisplayName,
						QueueEntryTime = dateTime,
						QueuePickupTime = dateTime2,
						JobWaitTime = (dateTime2 - dateTime).TotalMilliseconds,
						JobProcessingDuration = (DateTime.UtcNow - dateTime2).TotalMilliseconds
					};
				}).ToArray();
			}
			finally
			{
				if (platformContext != null)
				{
					platformContext.Dispose();
				}
			}
		}).ToArray();
	}

	private MessageProcessor(CancellationToken schedulerCancellationToken, IPlatformContext context, Group messageGroup, JobTicket jobTicket, QueueSettings settings, IQueuePerfMon pf, QueueConstants.GroupState groupState, Guid serverId)
	{
		_context = context;
		_perfMon = pf;
		_queueAccess = new ProjQueueAccess(_context, settings.SqlRetryLimit, settings.SqlRetryInterval, settings.QueueTimeout);
		_cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(_messageCancellationTokenSource.Token, schedulerCancellationToken);
		_queueAccess.PerfMon = _perfMon;
		_mpContext = new MessageProcessorContext(_queueAccess, settings, messageGroup, jobTicket, groupState, _cancellationTokenSource.Token, serverId);
		_serverId = serverId;
		MPContext.AdminAction = QueueConstants.AdminAction.None;
	}

	public static MessageProcessor CreateInstance(CancellationToken schedulerCancellationToken, IPlatformContext context, Group messageGroup, JobTicket jobTicket, QueueSettings settings, IQueuePerfMon pf, QueueConstants.GroupState groupState, Guid serverId)
	{
		MessageProcessor messageProcessor = new MessageProcessor(schedulerCancellationToken, context, messageGroup, jobTicket, settings, pf, groupState, serverId);
		if (!s_messageProcessors.TryAdd(messageGroup.GroupId, messageProcessor))
		{
			messageProcessor.Dispose();
			throw new InvalidOperationException("could not add message processor to set of message processors, for group " + messageGroup.GroupId);
		}
		return messageProcessor;
	}

	public static MessageProcessor LookupInstance(Guid groupId)
	{
		MessageProcessor value = null;
		if (!s_messageProcessors.TryGetValue(groupId, out value))
		{
			ULS.SendTraceTag(1869133u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Verbose, "could not find message processor for group {0}", groupId);
		}
		return value;
	}

	private void ThreadEntry()
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected O, but got Unknown
		try
		{
			MPContext.TimeStarted = DateTime.UtcNow;
			string text = string.Format(CultureInfo.InvariantCulture, "Processing message group {0}, uid {1}", new object[2]
			{
				_mpContext.MessageGroup.MessageType,
				_mpContext.MessageGroup.GroupId
			});
			SPMonitoredScope val = new SPMonitoredScope(text);
			try
			{
				MPContext.QueueAccess.SetGroupErrorInfo(MPContext.MessageGroup, new PSError());
				HandleMessages();
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			_context.Error.SendEventTag(959788136u, ULSCat.msoulscat_PS_QueueJobHandler, PSUlsEventID.QueueUnexpectedException, "ProjectQ", ex);
			_context.Error.SendTraceTag(947139188u, ULSCat.msoulscat_PS_QueueJobHandler, ULSTraceLevel.Medium, "[QUEUE] {0}", ex);
			throw;
		}
		finally
		{
			MPContext.TimeStopped = DateTime.UtcNow;
		}
	}

	public void Execute(out Group nextGroupInCorrelation, out JobTicket nextGroupJobTicket)
	{
		nextGroupInCorrelation = null;
		nextGroupJobTicket = null;
		Group localNextGroupInCorrelation = null;
		JobTicket localNextGroupJobTicket = null;
		_safeCallbackManager.RunCallbackAction(delegate
		{
			bool flag = true;
			while (flag)
			{
				ThreadEntry();
				flag = HandleProcessor(out localNextGroupInCorrelation, out localNextGroupJobTicket);
			}
		});
		nextGroupInCorrelation = localNextGroupInCorrelation;
		nextGroupJobTicket = localNextGroupJobTicket;
	}

	public void Cancel()
	{
		_safeCallbackManager.RunCallbackAction(delegate
		{
			_messageCancellationTokenSource.Cancel(throwOnFirstException: true);
		});
	}

	private void HandleMessages()
	{
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Expected O, but got Unknown
		MessageContext mContext = new MessageContext(MPContext);
		using ProcessMessageThread processMessageThread = new ProcessMessageThread(MPContext);
		int? num = null;
		try
		{
			MPContext.JobWasRetried = false;
			processMessageThread.BeginMessageGroup(MPContext.MessageGroup, MPContext.GroupJobTicket, mContext);
			MPContext.QueueAccess.ReadMessage(MPContext.MessageGroup, out var msg);
			if (MPContext.MPExitProcessing)
			{
				return;
			}
			Message message;
			do
			{
				message = msg;
				if (message == null)
				{
					message = new Message(-1, new object());
					MPContext.LastMessageProcessed = MPContext.MessageGroup.LastMessageId;
					num = null;
				}
				if (num.HasValue && message.MessageId <= num.Value)
				{
					string text = string.Format(CultureInfo.InvariantCulture, "current message id {0} should be greater than the last message id seen {1}", new object[2] { message.MessageId, num });
					ULS.ShipAssertTag(2130440u, ULSCat.msoulscat_PS_ProjectServerQueue, false, text);
					throw new InvalidOperationException(text);
				}
				if (ValidateBasicMessage(message, MPContext))
				{
					string text2 = $"[QUEUE] Processing message group {MPContext.MessageGroup.MessageType}, message id {message.MessageId}, message type {message.BodyType.Name}";
					SPMonitoredScope val = new SPMonitoredScope(text2, (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
					try
					{
						MPContext.CurrentMessage = message;
						ProcessMessage(message, mContext, processMessageThread);
						if (message.MessageId == -1)
						{
							MPContext.LastMessageProcessed = MPContext.MessageGroup.LastMessageId;
						}
						else
						{
							MPContext.LastMessageProcessed = message.MessageId;
						}
						MPContext.GroupPSError = new PSError(processMessageThread.GetPSError().GetAllErrorsXmlString());
						if (MPContext.LastMessageSucceeded)
						{
							int percentComplete = MPContext.LastMessageProcessed * 100 / MPContext.MessageGroup.LastMessageId;
							num = message.MessageId;
							MPContext.QueueAccess.PostMessageProcessing(MPContext.MessageGroup, MPContext.AutoSetPercentComplete, percentComplete, message.MessageId, out msg);
							MPContext.CurrentMessage = null;
						}
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				}
				else if (message.MessageId != -1 || MPContext.MessageGroup.MessageType != QueueConstants.QueueMsgType.ActiveMonitorCheck)
				{
					ULS.SendTraceTag(2450376u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "queue message {0} for group {1}, url {2} failed validation", message.MessageId, MPContext.MessageGroup.GroupId, _context.Site.Url);
				}
			}
			while (message.MessageId != -1 && message.MessageId != MPContext.MessageGroup.LastMessageId && MPContext.LastMessageSucceeded && !MPContext.MPExitProcessing);
		}
		catch (ThreadAbortException)
		{
			_context.Error.SendTraceTag(1936813155u, ULSCat.msoulscat_PS_QueueJobHandler, ULSTraceLevel.Medium, "[QUEUE] {0}", "Message processor shutting down");
		}
		catch (Exception ex2)
		{
			_context.Error.SendEventTag(1936813156u, ULSCat.msoulscat_PS_QueueJobHandler, PSUlsEventID.QueueUnexpectedException, "ProjectQ", ex2);
			throw;
		}
		finally
		{
			if (processMessageThread != null)
			{
				processMessageThread.EndMessageGroup(MPContext.MessageGroup, MPContext.GroupJobTicket, mContext, MPContext.MPComplete);
				MPContext.GroupPSError = new PSError(processMessageThread.GetPSError().GetAllErrorsXmlString());
			}
		}
	}

	private void ProcessMessage(Message msg, MessageContext mContext, ProcessMessageThread processMessageThread)
	{
		MPContext.MessageRetryLimitOverride = MPContext.Settings.MessageRetryLimit;
		MPContext.SleepBeforeRetryOverride = MPContext.Settings.MessageRetryInterval;
		MPContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.Undefined;
		MPContext.ReturnValue = QueueProcReturnType.Retry;
		MPContext.StageName = string.Empty;
		int num = 0;
		do
		{
			if (num > 0)
			{
				_context.Error.SendTraceTag(959788139u, ULSCat.msoulscat_PS_QueueJobHandler, ULSTraceLevel.Medium, "[QUEUE] Retry: {0} {1} {2}", num, MPContext.MessageGroup.MessageType, msg.BodyType);
			}
			processMessageThread.HandleMessage(msg, MPContext.MessageGroup, MPContext.GroupJobTicket, mContext);
			if (mContext.ReturnValue == QueueProcReturnType.Success)
			{
				continue;
			}
			if (!processMessageThread.PlatformContext.Dal.ConnectionValid)
			{
				MPContext.ReturnValue = QueueProcReturnType.RetryGroup;
				_context.Error.SendTraceTag(947139376u, ULSCat.msoulscat_PS_QueueJobHandler, ULSTraceLevel.Medium, "[QUEUE] IPlatformContext is invalid. Invoking group retry. message type = {0}", MPContext.MessageGroup.MessageType);
			}
			if (!MPContext.MPExitProcessing)
			{
				if (MPContext.SleepBeforeRetryOverride > 0 && !MPContext.MPCanceled)
				{
					Thread.Sleep(MPContext.SleepBeforeRetryOverride);
				}
				num = (MPContext.MessageRetryCount = num + 1);
				MPContext.JobWasRetried = true;
			}
		}
		while (mContext.ReturnValue != QueueProcReturnType.Success && !MPContext.MPExitProcessing && num <= MPContext.MessageRetryLimitOverride);
		if (mContext.ReturnValue == QueueProcReturnType.Retry || mContext.ReturnValue == QueueProcReturnType.RetryGroup || mContext.ReturnValue == QueueProcReturnType.AbortGroup)
		{
			_context.Error.SendTraceTag(959788140u, ULSCat.msoulscat_PS_QueueJobHandler, ULSTraceLevel.Medium, "[QUEUE] Message not processed: Group: {0} MsgId: {1} Type: {2}", MPContext.MessageGroup.GroupId, msg.MessageId, MPContext.MessageGroup.MessageType);
			MPContext.LastMessageSucceeded = false;
		}
		else
		{
			MPContext.LastMessageSucceeded = true;
		}
		if (MPContext.BlockOnFailurePolicy == QueueConstants.BlockPolicy.Undefined)
		{
			_context.Error.SendTraceTag(947139377u, ULSCat.msoulscat_PS_QueueJobHandler, ULSTraceLevel.Medium, "[QUEUE] [BlockPolicy] GroupType: {0} MessageObject: {1} Did not set Blocking Policy. Using Queue default.", MPContext.MessageGroup.MessageType, msg.BodyType.ToString());
		}
	}

	private bool ValidateBasicMessage(Message msg, MessageProcessorContext mpContext)
	{
		if (msg.MessageId == -1)
		{
			return false;
		}
		try
		{
			_ = msg.MessageBody;
		}
		catch (SerializationException ex)
		{
			_context.Error.SendTraceTag(1718774064u, ULSCat.msoulscat_PS_QueueJobHandler, ULSTraceLevel.High, "[QUEUE] Message for group {0} cannot be deserialized. Message type: {1}; Error: {2}. Cancelling the group.", mpContext.MessageGroup.GroupId, msg.BodyType, ex);
			mpContext.LastMessageSucceeded = false;
			mpContext.ReturnValue = QueueProcReturnType.CancelGroup;
			return false;
		}
		return true;
	}

	private bool HandleProcessor(out Group nextGroupInCorrelation, out JobTicket nextGroupJobTicket)
	{
		nextGroupInCorrelation = null;
		nextGroupJobTicket = null;
		PSError pSError = null;
		QueueConstants.GroupState groupState = QueueConstants.GroupState.Unknown;
		bool result = false;
		bool mPCanceled = MPContext.MPCanceled;
		if (MPContext.MPComplete || MPContext.ReturnValue == QueueProcReturnType.SucceedGroup)
		{
			_context.Error.SendTraceTag(905549u, ULSCat.msoulscat_PS_QueueJobHandler, ULSTraceLevel.Verbose, "[QUEUE] receiver {0}: Group completed successfully: {1} type = {2}", _context.Site.Url, MPContext.MessageGroup.GroupId, MPContext.MessageGroup.MessageType);
			if (MPContext.GroupPSError.HasErrors)
			{
				_context.Error.SendTraceTag(905550u, ULSCat.msoulscat_PS_QueueJobHandler, ULSTraceLevel.Medium, "[QUEUE] receiver {0}: NonFailed Job has errors: JobType {1} GroupUID: {2} CorrelationUID: {3} Errors: {4}", _context.Site.Url, MPContext.MessageGroup.MessageType, MPContext.MessageGroup.GroupId, MPContext.MessageGroup.CorrelationId, MPContext.GroupPSError.GetErrorListString());
			}
			_queueAccess.CompleteGroup(MPContext.MessageGroup.GroupId, MPContext.ServerUid, MPContext.MessageGroup.CorrelationId, mPCanceled, out nextGroupInCorrelation, out nextGroupJobTicket, out var unlockedGroupCount);
			QueueUtils.NotifyJobsAvailableToQueueService(_context, unlockedGroupCount);
			_queueAccess.UpdateQueueStats(MPContext.MessageGroup, QueueConstants.StatType.ProcessingTime);
			groupState = QueueConstants.GroupState.CompletedSuccess;
		}
		else if (MPContext.ReturnValue == QueueProcReturnType.SkipGroup)
		{
			_context.Error.SendTraceTag(905551u, ULSCat.msoulscat_PS_QueueJobHandler, ULSTraceLevel.Medium, "[QUEUE] receiver {0}: Group skipped: {1} type = {2}", _context.Site.Url, MPContext.MessageGroup.GroupId, MPContext.MessageGroup.MessageType);
			if (MPContext.GroupPSError.HasErrors)
			{
				_context.Error.SendTraceTag(905552u, ULSCat.msoulscat_PS_QueueJobHandler, ULSTraceLevel.Medium, "[QUEUE] receiver {0}: NonFailed Job has errors: JobType {1} GroupUID: {2} CorrelationUID: {3} Errors: {4}", _context.Site.Url, MPContext.MessageGroup.MessageType, MPContext.MessageGroup.GroupId, MPContext.MessageGroup.CorrelationId, MPContext.GroupPSError.GetErrorListString());
			}
			_queueAccess.SkipGroup(MPContext.MessageGroup.GroupId, MPContext.ServerUid, MPContext.MessageGroup.CorrelationId, mPCanceled, out nextGroupInCorrelation, out nextGroupJobTicket);
			_queueAccess.UpdateQueueStats(MPContext.MessageGroup, QueueConstants.StatType.ProcessingTime);
			groupState = QueueConstants.GroupState.Skipped;
		}
		else if (MPContext.ReturnValue == QueueProcReturnType.OnHold)
		{
			_context.Error.SendTraceTag(905553u, ULSCat.msoulscat_PS_QueueJobHandler, ULSTraceLevel.Medium, "[QUEUE] receiver {0}: Group going on hold: {1} type = {2}", _context.Site.Url, MPContext.MessageGroup.GroupId, MPContext.MessageGroup.MessageType);
			if (MPContext.GroupPSError.HasErrors)
			{
				_context.Error.SendTraceTag(905554u, ULSCat.msoulscat_PS_QueueJobHandler, ULSTraceLevel.Medium, "[QUEUE] receiver {0}: NonFailed Job has errors: JobType {1} GroupUID: {2} CorrelationUID: {3} Errors: {4}", _context.Site.Url, MPContext.MessageGroup.MessageType, MPContext.MessageGroup.GroupId, MPContext.MessageGroup.CorrelationId, MPContext.GroupPSError.GetErrorListString());
			}
			_queueAccess.SetGroupState(MPContext.MessageGroup, QueueConstants.GroupState.OnHold);
			groupState = QueueConstants.GroupState.Unlocked;
		}
		else if (MPContext.GroupAsleep)
		{
			_context.Error.SendTraceTag(905555u, ULSCat.msoulscat_PS_QueueJobHandler, ULSTraceLevel.Medium, "[QUEUE] receiver {0}: Group going to sleep: {1} type = {2}", _context.Site.Url, MPContext.MessageGroup.GroupId, MPContext.MessageGroup.MessageType);
			if (MPContext.GroupPSError.HasErrors)
			{
				_context.Error.SendTraceTag(905556u, ULSCat.msoulscat_PS_QueueJobHandler, ULSTraceLevel.Medium, "[QUEUE] {0}: NonFailed Job has errors: JobType {1} GroupUID: {2} CorrelationUID: {3} Errors: {4}", _context.Site.Url, MPContext.MessageGroup.MessageType.ToString(), MPContext.MessageGroup.GroupId, MPContext.MessageGroup.CorrelationId, MPContext.GroupPSError.GetErrorListString());
			}
			_queueAccess.SetGroupSleep(MPContext.MessageGroup, MPContext.WakeupTime);
			_queueAccess.SetGroupState(MPContext.MessageGroup, QueueConstants.GroupState.Sleeping);
			groupState = QueueConstants.GroupState.Unlocked;
		}
		else if (MPContext.MPCanceled || MPContext.ReturnValue == QueueProcReturnType.CancelGroup)
		{
			_context.Error.SendTraceTag(905557u, ULSCat.msoulscat_PS_QueueJobHandler, ULSTraceLevel.Medium, "[QUEUE] receiver {0}: Group canceled: {1} type = {2}", _context.Site.Url, MPContext.MessageGroup.GroupId, MPContext.MessageGroup.MessageType);
			if (MPContext.GroupPSError.HasErrors)
			{
				_context.Error.SendTraceTag(905558u, ULSCat.msoulscat_PS_QueueJobHandler, ULSTraceLevel.Medium, "[QUEUE] {0}: NonFailed Job has errors: JobType {1} GroupUID: {2} CorrelationUID: {3} Errors: {4}", _context.Site.Url, MPContext.MessageGroup.MessageType, MPContext.MessageGroup.GroupId, MPContext.MessageGroup.CorrelationId, MPContext.GroupPSError.GetErrorListString());
				pSError = new PSError(MPContext.GroupPSError.GetAllErrorsXmlStringStripped());
				_queueAccess.SetGroupErrorInfo(MPContext.MessageGroup, pSError);
			}
			_queueAccess.CancelGroupAndGetNextGroupInCorrelation(MPContext.MessageGroup.GroupId, _serverId, MPContext.MessageGroup.CorrelationId, MPContext.AdminAction, cancelSendIncomplete: false, cancelLockedForReceiving: true, mPCanceled, out nextGroupInCorrelation, out nextGroupJobTicket, out var unlockedGroupCount2);
			QueueUtils.NotifyJobsAvailableToQueueService(_context, unlockedGroupCount2);
			_queueAccess.UpdateQueueStats(MPContext.MessageGroup, QueueConstants.StatType.ProcessingTime);
			groupState = QueueConstants.GroupState.Canceled;
		}
		else if (MPContext.ReturnValue == QueueProcReturnType.RetryGroup && MPContext.GroupRetryCount < MPContext.Settings.GroupRetryLimit)
		{
			MPContext.GroupRetryCount++;
			_context.Error.SendTraceTag(905559u, ULSCat.msoulscat_PS_QueueJobHandler, ULSTraceLevel.Medium, "[QUEUE] receiver {0}: Retrying group {1} type = {2} retry# {3}", _context.Site.Url, MPContext.MessageGroup.GroupId, MPContext.MessageGroup.MessageType, MPContext.GroupRetryCount);
			groupState = QueueConstants.GroupState.LockedForReceiving;
			result = true;
		}
		else if (!MPContext.LastMessageSucceeded || MPContext.ReturnValue == QueueProcReturnType.AbortGroup || MPContext.GroupRetryCount >= MPContext.Settings.GroupRetryLimit)
		{
			string text = string.Empty;
			string text2 = string.Empty;
			if (MPContext.CurrentMessage != null)
			{
				text = MPContext.CurrentMessage.BodyType.ToString();
				text = text.Substring(text.LastIndexOf('.') + 1);
				text2 = MPContext.CurrentMessage.MessageId.ToString();
			}
			MPContext.GroupPSError.AddGeneralErrorTag(905560u, ULSCat.msoulscat_PS_QueueJobHandler, "Queue", PSErrorID.GeneralQueueJobFailed, MPContext.GroupJobTicket.JobUID, ((SPPersistedObject)SPServer.Local).Id, MPContext.MessageGroup.MessageType, text, text2, MPContext.StageName, MPContext.MessageGroup.ContextInfo.UlsCorrelationUid, MPContext.CancellationMessage);
			pSError = new PSError(MPContext.GroupPSError.GetAllErrorsXmlStringStripped());
			_queueAccess.SetGroupErrorInfo(MPContext.MessageGroup, pSError);
			if (!MPContext.LastMessageSucceeded || MPContext.ReturnValue == QueueProcReturnType.AbortGroup)
			{
				_context.Error.SendTraceTag(905561u, ULSCat.msoulscat_PS_QueueJobHandler, ULSTraceLevel.Medium, "[QUEUE] receiver {0}: Group {1} type = {2} aborted at Message {3}", _context.Site.Url, MPContext.MessageGroup.GroupId, MPContext.MessageGroup.MessageType, MPContext.LastMessageProcessed);
			}
			else
			{
				_context.Error.SendTraceTag(905562u, ULSCat.msoulscat_PS_QueueJobHandler, ULSTraceLevel.Medium, "[QUEUE] receiver {0}: Group retry limit exceeded {1} type = {2}", _context.Site.Url, MPContext.MessageGroup.GroupId, MPContext.MessageGroup.MessageType);
			}
			if (MPContext.BlockOnFailurePolicy == QueueConstants.BlockPolicy.Block || (MPContext.Settings.BlockCorrelationOnFailure && MPContext.BlockOnFailurePolicy == QueueConstants.BlockPolicy.Undefined))
			{
				_context.Error.SendTraceTag(905563u, ULSCat.msoulscat_PS_QueueJobHandler, ULSTraceLevel.Medium, "[QUEUE] receiver {0}: Group {1} correlation {2} type = {3} failed at Message {4} and is blocking the correlation Errors: {5}", _context.Site.Url, MPContext.MessageGroup.GroupId, MPContext.MessageGroup.CorrelationId, MPContext.MessageGroup.MessageType, MPContext.LastMessageProcessed, MPContext.GroupPSError.GetErrorListString());
				_queueAccess.FailBlockGroup(MPContext.MessageGroup);
				_queueAccess.UpdateQueueStats(MPContext.MessageGroup, QueueConstants.StatType.ProcessingTime);
				groupState = QueueConstants.GroupState.CompletedFailure;
			}
			else
			{
				_context.Error.SendTraceTag(905564u, ULSCat.msoulscat_PS_QueueJobHandler, ULSTraceLevel.Medium, "[QUEUE] receiver {0}: Group {1} correlation {2} type = {3} failed at Message {4} Errors: {5}", _context.Site.Url, MPContext.MessageGroup.GroupId, MPContext.MessageGroup.CorrelationId, MPContext.MessageGroup.MessageType, MPContext.LastMessageProcessed, MPContext.GroupPSError.GetErrorListString());
				int groupCount = _queueAccess.FailGroup(MPContext.MessageGroup.GroupId, MPContext.ServerUid, MPContext.MessageGroup.CorrelationId, mPCanceled, out nextGroupInCorrelation, out nextGroupJobTicket);
				QueueUtils.NotifyJobsAvailableToQueueService(_context, groupCount);
				_queueAccess.UpdateQueueStats(MPContext.MessageGroup, QueueConstants.StatType.ProcessingTime);
				groupState = QueueConstants.GroupState.CompletedFailureNotBlocking;
			}
		}
		else
		{
			MPContext.GroupRetryCount++;
			_context.Error.SendTraceTag(905565u, ULSCat.msoulscat_PS_QueueJobHandler, ULSTraceLevel.Medium, "[QUEUE] receiver {0}: Retrying group {1} type = {2} retry# {3}", _context.Site.Url, MPContext.MessageGroup.GroupId, MPContext.MessageGroup.MessageType, MPContext.GroupRetryCount);
			result = true;
			groupState = QueueConstants.GroupState.LockedForReceiving;
		}
		if (groupState != QueueConstants.GroupState.Unknown && groupState != QueueConstants.GroupState.LockedForSending && groupState != QueueConstants.GroupState.Unlocked)
		{
			_perfMon.JobComplete(MPContext.MessageGroup.MessageType, QueueSystem.GroupStateToJobState(groupState), MPContext.JobWasRetried, MPContext.WaitingTime, MPContext.ProcessingTime);
			QueueConstants.JobState jobState = QueueSystem.GroupStateToJobState(groupState);
			AddUsage(jobState);
			LogQueueJobStatusToGeneva(jobState);
		}
		try
		{
			if (MPContext.MessageGroup.MessageType != QueueConstants.QueueMsgType.NotificationMessage && MPContext.MessageGroup.ResId != Microsoft.Office.Project.Server.Library.Admin.ProjectServerSystemAccountResUid && (groupState == QueueConstants.GroupState.CompletedFailure || groupState == QueueConstants.GroupState.CompletedFailureNotBlocking))
			{
				using IPlatformContext platformContext = ContextFactory.CreatePlatformContextForQueueMessages(MPContext.MessageGroup.ContextInfo, needsReportingSchemaAccess: false);
				QueueJobFailedNotificationData2 notificationData = new QueueJobFailedNotificationData2(platformContext, null, MPContext.MessageGroup.ResId, MPContext.GroupJobTicket.JobUID, MPContext.MessageGroup.MessageType, QueueSystem.GroupStateToJobState(groupState), MPContext.PercentComplete, MPContext.MessageGroup.CreatedDate.ToLocalTime(), pSError);
				Notifications notifications = new Notifications(platformContext);
				notifications.SendNotification(notificationData, applySubscriptionMatching: true);
			}
		}
		catch (ProjectInstanceNotFoundException ex)
		{
			ULS.SendExceptionTag(1319328u, ULSCat.msoulscat_PS_QueueJobHandler, ex);
		}
		catch (NotificationException ex2)
		{
			ULS.SendExceptionTag(1319329u, ULSCat.msoulscat_PS_QueueJobHandler, ex2);
		}
		catch (ApplicationException ex3)
		{
			ULS.SendExceptionTag(1319330u, ULSCat.msoulscat_PS_QueueJobHandler, ex3);
		}
		catch (Exception ex4)
		{
			GeneralExceptionHandler.SendTraceTag(905568u, ULSCat.msoulscat_PS_QueueJobHandler, ULSTraceLevel.Medium, ex4, "[QUEUE] Exception during sending notification.");
			_context.Error.SendTraceTag(905569u, ULSCat.msoulscat_PS_QueueJobHandler, ULSTraceLevel.Medium, "[QUEUE] {0}", "ProjectQ: Sending QueueJobFailure notification failed.");
		}
		return result;
	}

	private bool AddUsage(QueueConstants.JobState jobState)
	{
		SPUsageManager local = SPUsageManager.Local;
		if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
		{
			return false;
		}
		QueueStatsUsageEntry queueStatsUsageEntry = new QueueStatsUsageEntry();
		((SPUsageEntry)queueStatsUsageEntry).SiteSubscriptionId = ((_context.Site.SiteSubscription == null) ? Guid.Empty : SPSiteSubscriptionIdentifier.op_Implicit(_context.Site.SiteSubscription.Id));
		queueStatsUsageEntry.SiteCollectionId = _context.Site.ID;
		queueStatsUsageEntry.JobTypeId = (int)MPContext.MessageGroup.MessageType;
		queueStatsUsageEntry.JobId = MPContext.GroupJobTicket.JobUID;
		queueStatsUsageEntry.CreationDate = MPContext.TimeCreated;
		queueStatsUsageEntry.WaitTime = System.Convert.ToInt64(MPContext.WaitingTime.TotalMilliseconds);
		queueStatsUsageEntry.ProcessingTime = System.Convert.ToInt64(MPContext.ProcessingTime.TotalMilliseconds);
		queueStatsUsageEntry.TotalTime = System.Convert.ToInt64(MPContext.WaitingTime.TotalMilliseconds + MPContext.ProcessingTime.TotalMilliseconds);
		queueStatsUsageEntry.CompletionState = (int)jobState;
		((SPUsageEntry)queueStatsUsageEntry).CorrelationId = ((MPContext.MessageGroup.ContextInfo != null) ? MPContext.MessageGroup.ContextInfo.UlsCorrelationUid : Guid.Empty);
		queueStatsUsageEntry.QueueCorrelationId = MPContext.MessageGroup.CorrelationId;
		QueueStatsUsageEntry queueStatsUsageEntry2 = queueStatsUsageEntry;
		try
		{
			return local.LogUsage((SPUsageEntry)(object)queueStatsUsageEntry2);
		}
		catch (Exception exception)
		{
			_context.Error.SendExceptionTag(1074629u, ULSCat.msoulscat_PS_ProjectOperations, exception);
		}
		return false;
	}

	private void LogQueueJobStatusToGeneva(QueueConstants.JobState jobState)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		int latencyMs = (int)MPContext.ProcessingTime.TotalMilliseconds;
		string operationIdSuffix = MPContext.MessageGroup.MessageType.ToString();
		Guid value = ((MPContext.MessageGroup.ContextInfo != null) ? MPContext.MessageGroup.ContextInfo.UlsCorrelationUid : Guid.Empty);
		GenevaLogger.LogGenevaEvent(_context, SPFeatureId.Project_Queue, operationIdSuffix, latencyMs, GetErrorType(jobState), jobState.ToString(), value);
	}

	private static QosErrorType GetErrorType(QueueConstants.JobState jobState)
	{
		switch (jobState)
		{
		case QueueConstants.JobState.Success:
			return (QosErrorType)0;
		case QueueConstants.JobState.CorrelationBlocked:
		case QueueConstants.JobState.Canceled:
			return (QosErrorType)1;
		case QueueConstants.JobState.Failed:
		case QueueConstants.JobState.FailedNotBlocking:
			return (QosErrorType)2;
		default:
			return (QosErrorType)(-1);
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool disposing)
	{
		if (_disposed)
		{
			return;
		}
		_disposed = true;
		if (disposing)
		{
			_safeCallbackManager.Dispose();
			if (!s_messageProcessors.TryRemove(_mpContext.MessageGroup.GroupId, out var _))
			{
				ULS.SendTraceTag(1869134u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.High, "unable to remove message processor for group {0} from set of message processors", _mpContext.MessageGroup.GroupId);
			}
			PSUtility.SafeDispose(ref _cancellationTokenSource);
			PSUtility.SafeDispose(ref _messageCancellationTokenSource);
		}
	}
}
