using System;
using System.Threading;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

internal class MessageContext
{
	private MessageProcessorContext _mpContext;

	private MessageProcessorContext MPContext => _mpContext;

	public QueueConstants.BlockPolicy BlockOnFailurePolicy
	{
		get
		{
			return MPContext.BlockOnFailurePolicy;
		}
		set
		{
			MPContext.BlockOnFailurePolicy = value;
		}
	}

	public QueueProcReturnType ReturnValue
	{
		get
		{
			return MPContext.ReturnValue;
		}
		set
		{
			MPContext.ReturnValue = value;
		}
	}

	public QueueConstants.AdminAction AdminAction
	{
		set
		{
			MPContext.AdminAction = value;
		}
	}

	public TimeSpan WakeupTime
	{
		set
		{
			MPContext.WakeupTime = value;
		}
	}

	public int MessageRetryCount => MPContext.MessageRetryCount;

	public bool AutoSetPercentComplete
	{
		set
		{
			MPContext.AutoSetPercentComplete = value;
		}
	}

	public int MessageRetryLimitOverride
	{
		get
		{
			return MPContext.MessageRetryLimitOverride;
		}
		set
		{
			MPContext.MessageRetryLimitOverride = value;
		}
	}

	public int SleepBeforeRetryOverride
	{
		get
		{
			return MPContext.SleepBeforeRetryOverride;
		}
		set
		{
			MPContext.SleepBeforeRetryOverride = value;
		}
	}

	public bool LastMessageSucceeded => MPContext.LastMessageSucceeded;

	public int LastMessageProcessed => MPContext.LastMessageProcessed;

	public string StageName
	{
		get
		{
			return MPContext.StageName;
		}
		set
		{
			MPContext.StageName = value;
		}
	}

	public CancellationToken CancellationToken => _mpContext.CancellationToken;

	public string CancellationMessage
	{
		get
		{
			return _mpContext.CancellationMessage;
		}
		set
		{
			_mpContext.CancellationMessage = value;
		}
	}

	public MessageContext(MessageProcessorContext mpContext)
	{
		_mpContext = mpContext;
	}

	public JobInfoData GetJobInfoData()
	{
		JobInfoData jobInfoData = MPContext.QueueAccess.GetJobInfo(MPContext.MessageGroup) as JobInfoData;
		if (jobInfoData == null)
		{
			jobInfoData = new JobInfoData();
		}
		return jobInfoData;
	}

	public void SetJobInfoData(JobInfoData jobInfo)
	{
		MPContext.QueueAccess.SetJobInfo(MPContext.MessageGroup, jobInfo);
	}

	public object GetQueueLocalStorage()
	{
		return MPContext.QueueAccess.GetQueueLocalStorage(MPContext.MessageGroup);
	}

	public void SetQueueLocalStorage(object qlsObject)
	{
		MPContext.QueueAccess.SetQueueLocalStorage(MPContext.MessageGroup, qlsObject);
	}

	public void UpdatePercentComplete(int percentComplete)
	{
		MPContext.PercentComplete = percentComplete;
	}
}
