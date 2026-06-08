using System;
using System.Threading;

namespace Microsoft.AnalysisServices.Streaming.Azure;

public sealed class TaskWaitHandler
{
	private const int TASK_TIMEOUT_IN_MIN = 30;

	private Guid imageID;

	private AutoResetEvent autoResetEvent;

	private volatile bool completeSuccess;

	public TaskWaitHandler(Guid imageID)
	{
		this.imageID = imageID;
		autoResetEvent = new AutoResetEvent(initialState: false);
	}

	public bool WaitUntilItemisActive(out bool timedOut)
	{
		timedOut = false;
		bool flag = autoResetEvent.WaitOne(TimeSpan.FromMinutes(30.0));
		timedOut = !flag;
		if (flag)
		{
			return completeSuccess;
		}
		return false;
	}

	public void SetCompleteSuccess()
	{
		completeSuccess = true;
		autoResetEvent.Set();
	}

	public void SetCompleteFailure()
	{
		autoResetEvent.Set();
	}
}
