using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

internal class Sender
{
	private Group _messageGroup;

	private JobTicket _jobTicket;

	private TimeSpan _wakeupTime = TimeSpan.Zero;

	private IQueueAccess _queueAccess;

	private Guid _serverUID;

	private IPlatformContext _context;

	private QueueConstants.QueueID _queueId;

	private bool _forceSend;

	private bool _endMessageGroupCalled;

	private List<Message> _messageList = new List<Message>();

	public ReadOnlyCollection<Message> MessageList => _messageList.AsReadOnly();

	public void RequestQueueRendezvous(Guid rendezvousUID, QueueConstants.QueueMsgType rendezvousMsg, QueueConstants.QueueMsgType msgId)
	{
		_queueAccess.RequestQueueRendezvous(rendezvousUID, rendezvousMsg, msgId, QueueConstants.RendezvousState.Initialized);
	}

	public void LaunchQueueRendezvous(Guid rendezvousUID)
	{
		_queueAccess.LaunchQueueRendezvous(rendezvousUID);
	}

	public Sender(IPlatformContext context, Guid serverUID)
	{
		_context = context;
		_serverUID = serverUID;
		_queueId = QueueConstants.QueueID.ProjectQ;
		_queueAccess = new ProjQueueAccess(_context);
	}

	public Guid BeginMessageGroup(QueueConstants.QueueMsgType messageType, QueueConstants.QueueMsgPriority priority, Guid correlationId, bool useDerivedCorrelation = false)
	{
		return BeginMessageGroup(messageType, priority, QueueConstants.CorrelationPriority.StandardPriority, correlationId, null, null, null, null, useDerivedCorrelation);
	}

	public Guid BeginMessageGroup(QueueConstants.QueueMsgType messageType, QueueConstants.QueueMsgPriority priority, Guid correlationId, Guid jobUID, bool useDerivedCorrelation = false)
	{
		return BeginMessageGroup(messageType, priority, QueueConstants.CorrelationPriority.StandardPriority, correlationId, null, new JobTicket(jobUID, _context.TrackingId, correlationId), null, null, useDerivedCorrelation);
	}

	public Guid BeginMessageGroup(QueueConstants.QueueMsgType messageType, QueueConstants.QueueMsgPriority priority, Guid correlationId, Guid? rendezvousUID, Guid jobUID, bool useDerivedCorrelation = false)
	{
		return BeginMessageGroup(messageType, priority, QueueConstants.CorrelationPriority.StandardPriority, correlationId, rendezvousUID, new JobTicket(jobUID, _context.TrackingId, correlationId), null, null, useDerivedCorrelation);
	}

	public Guid BeginMessageGroup(QueueConstants.QueueMsgType messageType, QueueConstants.QueueMsgPriority priority, Guid correlationId, JobTicket jobTicket, bool useDerivedCorrelation = false)
	{
		return BeginMessageGroup(messageType, priority, QueueConstants.CorrelationPriority.StandardPriority, correlationId, null, jobTicket, null, null, useDerivedCorrelation);
	}

	public Guid BeginMessageGroup(QueueConstants.QueueMsgType messageType, QueueConstants.QueueMsgPriority priority, QueueConstants.CorrelationPriority correlationPriority, Guid correlationId, Guid? rendezvousUID, JobTicket jobTicket, TimeSpan? nwakeupTime, bool? nforceSend, bool useDerivedCorrelation = false)
	{
		if (_endMessageGroupCalled)
		{
			throw new InvalidOperationException("EndMessageGroup already called on this instance of Sender. Instantiate a new Sender for a new message group.");
		}
		CreateMessageGroup(messageType, priority, correlationPriority, correlationId, rendezvousUID, jobTicket, nwakeupTime, nforceSend, useDerivedCorrelation);
		return _jobTicket.JobUID;
	}

	public Guid UnsafeBeginMessageGroup(QueueConstants.QueueMsgType messageType, QueueConstants.QueueMsgPriority priority, QueueConstants.CorrelationPriority correlationPriority, Guid correlationId, Guid? rendezvousUID, JobTicket jobTicket, TimeSpan? nwakeupTime, bool? nforceSend)
	{
		CreateMessageGroup(messageType, priority, correlationPriority, correlationId, rendezvousUID, jobTicket, nwakeupTime, nforceSend);
		_queueAccess.BeginMessageGroup(_messageGroup, _serverUID, _jobTicket, _wakeupTime, _forceSend);
		return _jobTicket.JobUID;
	}

	private void CreateMessageGroup(QueueConstants.QueueMsgType messageType, QueueConstants.QueueMsgPriority priority, QueueConstants.CorrelationPriority correlationPriority, Guid correlationId, Guid? rendezvousUID, JobTicket jobTicket, TimeSpan? nwakeupTime, bool? nforceSend, bool useDerivedCorrelation = false)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		string text = string.Format(CultureInfo.InvariantCulture, "processing BeginMessageGroup for message group {0}", new object[1] { messageType });
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			ValidateParams(correlationId, rendezvousUID, jobTicket, nwakeupTime, nforceSend);
			PSContextInfoQStorage queueBlob = new PSContextInfoQStorage(_context.ContextInfo, _context.EncodedClaims);
			QueueBlobObject queueBlobObject = new QueueBlobObject(queueBlob);
			if (useDerivedCorrelation)
			{
				correlationId = QueueUtils.GetDerivedCorrelationUid(correlationId);
			}
			_messageGroup = new Group(PSUtility.NewSequentialUid(), correlationId, _context.ResId, rendezvousUID, messageType, priority, correlationPriority, queueBlobObject);
			_context.Error.SendTraceTag(947152997u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Verbose, "[QUEUE] [SENDER] queue id {0}: BeginMessageGroup(group id {1}, correlation id {2}, message type {3}, priority {4}, useDerivedCorrelation {6}): JobUID: {5}", _queueId, _messageGroup.GroupId, _messageGroup.CorrelationId, _messageGroup.MessageType, _messageGroup.Priority, _jobTicket.JobUID, useDerivedCorrelation);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void ValidateParams(Guid correlationId, Guid? rendezvousUID, JobTicket jobTicket, TimeSpan? nwakeupTime, bool? nforceSend)
	{
		if (correlationId == Guid.Empty)
		{
			_context.Error.AddGeneralErrorTag(603021u, ULSCat.msoulscat_PS_ProjectServerQueue, "Queue", PSErrorID.GeneralQueueInvalidCorrelationUID);
			throw new InvalidUIDException("CorrelationUID cannot be Guid.Empty");
		}
		if (rendezvousUID.HasValue && rendezvousUID.Value == Guid.Empty)
		{
			_context.Error.AddGeneralErrorTag(603022u, ULSCat.msoulscat_PS_ProjectServerQueue, "Queue", PSErrorID.GeneralQueueInvalidRendezvousUID);
			throw new InvalidUIDException("RendezvousUID cannot be Guid.Empty");
		}
		_jobTicket = jobTicket;
		if (_jobTicket == null)
		{
			_jobTicket = new JobTicket(PSUtility.NewSequentialUid(), _context.TrackingId, correlationId);
		}
		if (_jobTicket.JobUID == Guid.Empty)
		{
			_context.Error.AddGeneralErrorTag(603023u, ULSCat.msoulscat_PS_ProjectServerQueue, "Queue", PSErrorID.GeneralQueueInvalidJobUID);
			throw new InvalidUIDException("JobUID cannot be Guid.Empty");
		}
		if (_jobTicket.TrackingId == Guid.Empty)
		{
			_context.Error.AddGeneralErrorTag(603024u, ULSCat.msoulscat_PS_ProjectServerQueue, "Queue", PSErrorID.GeneralQueueInvalidTrackingUID);
			throw new InvalidUIDException("JobGroupUID cannot be Guid.Empty");
		}
		if (_jobTicket.JobInfoUID == Guid.Empty)
		{
			_context.Error.AddGeneralErrorTag(603025u, ULSCat.msoulscat_PS_ProjectServerQueue, "Queue", PSErrorID.GeneralQueueInvalidJobInfoUID);
			throw new InvalidUIDException("JobInfoUID cannot be Guid.Empty");
		}
		if (nwakeupTime.HasValue)
		{
			_wakeupTime = nwakeupTime.Value;
		}
		if (nforceSend.HasValue)
		{
			_forceSend = nforceSend.Value;
		}
	}

	public void Send(object messageBody)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected O, but got Unknown
		if (_endMessageGroupCalled)
		{
			throw new InvalidOperationException("EndMessageGroup already called on this instance of Sender. Instantiate a new Sender for a new message group.");
		}
		string text = string.Format(CultureInfo.InvariantCulture, "processing Send for message {0}, message group {1}", new object[2]
		{
			(messageBody != null) ? messageBody.GetType().Name : "(null)",
			_messageGroup.MessageType
		});
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			_messageGroup.LastMessageId++;
			Message message = new Message(_messageGroup.LastMessageId, messageBody);
			_context.Error.SendTraceTag(947152998u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Verbose, "[QUEUE] [SENDER] {0}: Send( {1} ): ID: {2} GroupUID: {3}", _queueId, message.MessageBody, _messageGroup.LastMessageId, _messageGroup.GroupId);
			_messageList.Add(message);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public void UnsafeSend(byte[] messageBody)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		string text = string.Format(CultureInfo.InvariantCulture, "processing UnsafeSend for message {0}, message group {1}", new object[2]
		{
			(messageBody != null) ? messageBody.GetType().Name : "(null)",
			_messageGroup.MessageType
		});
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			_messageGroup.LastMessageId++;
			Message message = new Message(_messageGroup.LastMessageId, messageBody);
			_context.Error.SendTraceTag(603026u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Verbose, "[QUEUE] [SENDER] {0}: UnsafeSend( {1} ): ID: {2} GroupUID: {3}", _queueId, message.MessageBody, _messageGroup.LastMessageId, _messageGroup.GroupId);
			_queueAccess.SendMessage(_messageGroup, message);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public void EndMessageGroup()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		if (_endMessageGroupCalled)
		{
			throw new InvalidOperationException("EndMessageGroup already called on this instance of Sender. Instantiate a new Sender for a new message group.");
		}
		string text = string.Format(CultureInfo.InvariantCulture, "processing EndMessageGroup for message group {0}", new object[1] { _messageGroup.MessageType });
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			if (_messageGroup != null)
			{
				_context.Error.SendTraceTag(947152999u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Verbose, "[QUEUE] [SENDER] {0}: EndMessageGroup(): GroupUID: {1}", _queueId, _messageGroup.GroupId);
				_queueAccess.SendMessageGroup(_messageGroup, _jobTicket, _serverUID, (int)_wakeupTime.TotalSeconds, _forceSend, _messageList);
			}
			_messageGroup = null;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		NotifyQueueService();
		_endMessageGroupCalled = true;
	}

	public void UnsafeEndMessageGroup()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		string text = string.Format(CultureInfo.InvariantCulture, "processing EndMessageGroup for message group {0}", new object[1] { _messageGroup.MessageType });
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			if (_messageGroup != null)
			{
				_context.Error.SendTraceTag(603027u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Verbose, "[QUEUE] [SENDER] {0}: UnsafeEndMessageGroup(): GroupUID: {1}", _queueId, _messageGroup.GroupId);
				_queueAccess.EndMessageGroup(_messageGroup, _forceSend);
			}
			NotifyQueueService();
			_messageGroup = null;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public void UnsafeCancelMessageGroup()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		string text = string.Format(CultureInfo.InvariantCulture, "processing CancelMessageGroup for message group {0}", new object[1] { _messageGroup.MessageType });
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			if (_messageGroup != null)
			{
				_context.Error.SendTraceTag(947153000u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Verbose, "[QUEUE] [SENDER] {0}: CancelMessageGroup(): GroupUID: {1}", _queueId, _messageGroup.GroupId);
				_queueAccess.PurgeGroup(_messageGroup);
			}
			_messageGroup = null;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public void UnsafeResumeMessageGroup(Guid jobUID)
	{
		UnsafeResumeMessageGroup(jobUID, forceSend: false);
	}

	public void UnsafeResumeMessageGroup(Guid jobUID, bool forceSend)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		string text = string.Format(CultureInfo.InvariantCulture, "processing ResumeMessageGroup for jobUid {0}", new object[1] { jobUID });
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			_forceSend = forceSend;
			QueueConstants.GroupState state = QueueConstants.GroupState.Unknown;
			PSClientError error = null;
			_queueAccess.GetGroupInfoForUID(out _messageGroup, out state, out error, jobUID, null);
			if (state != QueueConstants.GroupState.LockedForSending)
			{
				throw new QueueException("Can't resume group: State = " + QueueSystem.GroupStateToJobState(state));
			}
			_context.Error.SendTraceTag(947153001u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Verbose, "[QUEUE] [SENDER] {0}: ResumeMessageGroup(): GroupUID: {1}", _queueId, _messageGroup.GroupId);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void NotifyQueueService()
	{
		BatchQueueNotification batchQueueNotification = BatchQueueNotification.LookupInstance();
		if (batchQueueNotification != null)
		{
			batchQueueNotification.AccumulateJobNotification(1);
		}
		else
		{
			QueueUtils.NotifyJobsAvailableToQueueService(_context, 1);
		}
	}
}
