using System;
using System.Threading;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.Errors;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

internal class MessageProcessorContext
{
	private volatile QueueProcReturnType _returnValue;

	private volatile IQueueAccess _queueAccess;

	private QueueSettings _queueSettings;

	private volatile Group _messageGroup;

	private volatile JobTicket _jobTicket;

	private volatile QueueConstants.AdminAction _adminAction;

	private volatile PSError _groupPSError;

	private volatile int _messageRetryCount;

	private volatile int _messageRetryLimitOverride;

	private volatile int _sleepBeforeRetryOverride;

	private volatile int _groupRetryCount;

	private volatile QueueConstants.BlockPolicy _blockOnFailurePolicy;

	private volatile bool _autoSetPercentComplete;

	private TimeSpan _wakeupTime;

	private volatile bool _lastMessageSucceeded;

	private volatile int _lastMessageProcessed;

	private DateTime _timeStarted;

	private DateTime _timeStopped;

	private volatile bool _jobWasRetried;

	private volatile string _stageName;

	private volatile int _percentComplete;

	private volatile Message _currentMessage;

	private volatile QueueConstants.GroupState _groupState;

	public QueueProcReturnType ReturnValue
	{
		get
		{
			return _returnValue;
		}
		set
		{
			_returnValue = value;
		}
	}

	public IQueueAccess QueueAccess => _queueAccess;

	public QueueSettings Settings => _queueSettings;

	public Group MessageGroup => _messageGroup;

	public JobTicket GroupJobTicket => _jobTicket;

	public QueueConstants.AdminAction AdminAction
	{
		get
		{
			lock (this)
			{
				return _adminAction;
			}
		}
		set
		{
			lock (this)
			{
				_adminAction = value;
			}
		}
	}

	public PSError GroupPSError
	{
		get
		{
			return _groupPSError;
		}
		set
		{
			_groupPSError = value;
		}
	}

	public int MessageRetryCount
	{
		get
		{
			return _messageRetryCount;
		}
		set
		{
			_messageRetryCount = value;
		}
	}

	public int MessageRetryLimitOverride
	{
		get
		{
			return _messageRetryLimitOverride;
		}
		set
		{
			_messageRetryLimitOverride = value;
		}
	}

	public int SleepBeforeRetryOverride
	{
		get
		{
			return _sleepBeforeRetryOverride;
		}
		set
		{
			_sleepBeforeRetryOverride = value;
		}
	}

	public int GroupRetryCount
	{
		get
		{
			return _groupRetryCount;
		}
		set
		{
			_groupRetryCount = value;
		}
	}

	public QueueConstants.BlockPolicy BlockOnFailurePolicy
	{
		get
		{
			return _blockOnFailurePolicy;
		}
		set
		{
			_blockOnFailurePolicy = value;
		}
	}

	public bool AutoSetPercentComplete
	{
		get
		{
			return _autoSetPercentComplete;
		}
		set
		{
			_autoSetPercentComplete = value;
		}
	}

	public TimeSpan WakeupTime
	{
		get
		{
			return _wakeupTime;
		}
		set
		{
			_wakeupTime = value;
		}
	}

	public bool GroupAsleep => _wakeupTime > TimeSpan.Zero;

	public bool LastMessageSucceeded
	{
		get
		{
			return _lastMessageSucceeded;
		}
		set
		{
			_lastMessageSucceeded = value;
		}
	}

	public int LastMessageProcessed
	{
		get
		{
			return _lastMessageProcessed;
		}
		set
		{
			_lastMessageProcessed = value;
		}
	}

	public bool MPCanceled => CancellationToken.IsCancellationRequested;

	public bool MPExitProcessing
	{
		get
		{
			if (!GroupAsleep && (ReturnValue == QueueProcReturnType.Retry || ReturnValue == QueueProcReturnType.Success))
			{
				return MPCanceled;
			}
			return true;
		}
	}

	public bool MPComplete
	{
		get
		{
			if (LastMessageProcessed == MessageGroup.LastMessageId && LastMessageSucceeded)
			{
				return !MPExitProcessing;
			}
			return false;
		}
	}

	public DateTime TimeStarted
	{
		get
		{
			return _timeStarted;
		}
		set
		{
			_timeStarted = value;
		}
	}

	public DateTime TimeStopped
	{
		get
		{
			return _timeStopped;
		}
		set
		{
			_timeStopped = value;
		}
	}

	public TimeSpan ProcessingTime => _timeStopped - _timeStarted;

	public DateTime TimeCreated => MessageGroup.CreatedDate;

	public TimeSpan WaitingTime
	{
		get
		{
			if (MessageGroup.ReadyForProcessingDate != DateTime.MinValue)
			{
				return MessageGroup.ProcessingDate - MessageGroup.ReadyForProcessingDate;
			}
			return MessageGroup.ProcessingDate - MessageGroup.CreatedDate;
		}
	}

	public bool JobWasRetried
	{
		get
		{
			return _jobWasRetried;
		}
		set
		{
			_jobWasRetried = value;
		}
	}

	public string StageName
	{
		get
		{
			return _stageName;
		}
		set
		{
			_stageName = value;
		}
	}

	public int PercentComplete
	{
		get
		{
			return _percentComplete;
		}
		set
		{
			_percentComplete = value;
			QueueAccess.UpdatePercentComplete(MessageGroup, _percentComplete);
		}
	}

	public Message CurrentMessage
	{
		get
		{
			return _currentMessage;
		}
		set
		{
			_currentMessage = value;
		}
	}

	public QueueConstants.GroupState GroupState
	{
		get
		{
			return _groupState;
		}
		set
		{
			_groupState = value;
		}
	}

	public CancellationToken CancellationToken { get; private set; }

	public string CancellationMessage { get; set; }

	public Guid ServerUid { get; private set; }

	public MessageProcessorContext(IQueueAccess queueAccess, QueueSettings queueSettings, Group messageGroup, JobTicket jobTicket, QueueConstants.GroupState groupState, CancellationToken cancellationToken, Guid serverUid)
	{
		_queueAccess = queueAccess;
		_queueSettings = queueSettings;
		_messageGroup = messageGroup;
		_jobTicket = jobTicket;
		_groupPSError = new PSError();
		_adminAction = QueueConstants.AdminAction.None;
		_returnValue = QueueProcReturnType.Retry;
		_messageRetryCount = 0;
		_groupRetryCount = 0;
		_messageRetryLimitOverride = _queueSettings.MessageRetryLimit;
		_sleepBeforeRetryOverride = _queueSettings.MessageRetryInterval;
		_blockOnFailurePolicy = QueueConstants.BlockPolicy.Undefined;
		_autoSetPercentComplete = true;
		_wakeupTime = TimeSpan.Zero;
		_lastMessageSucceeded = true;
		_lastMessageProcessed = -1;
		_timeStarted = DateTime.UtcNow;
		_timeStopped = DateTime.UtcNow;
		_jobWasRetried = false;
		_stageName = string.Empty;
		_percentComplete = 0;
		_currentMessage = null;
		_groupState = groupState;
		CancellationToken = cancellationToken;
		ServerUid = serverUid;
	}
}
