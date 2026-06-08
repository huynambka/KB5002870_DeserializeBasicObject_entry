using System;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.SecureStoreService.Server;

internal abstract class Task : ITask
{
	public static readonly TimeSpan MinTaskInterval = TimeSpan.FromMinutes(5.0);

	private DateTime nextTaskScheduledTime;

	private TimeSpan interval;

	private bool enabled;

	public DateTime NextTaskRunTime => nextTaskScheduledTime;

	public bool Enabled
	{
		get
		{
			return enabled;
		}
		set
		{
			enabled = value;
		}
	}

	public Task(TimeSpan interval, bool enabled)
	{
		if (interval < MinTaskInterval)
		{
			ULS.SendTraceTag(1701605688u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Invalid time interval. interval=" + interval);
			string message = Resources.ResourceManager.GetString("Task_InvalidTaskInterval");
			throw new ArgumentException(message);
		}
		this.interval = interval;
		this.enabled = enabled;
		nextTaskScheduledTime = DateTime.UtcNow;
	}

	public void Execute()
	{
		if (Enabled && NextTaskRunTime < DateTime.UtcNow)
		{
			ULS.SendTraceTag(1701605689u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Verbose, "Task.Execute: Calling OnExecute()");
			OnExecute();
			IncrementNextTaskRunTime();
			ULS.SendTraceTag(1701605936u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Verbose, "Task.Execute: Completed call OnExecute()");
		}
		else
		{
			ULS.SendTraceTag(1701605937u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Verbose, "Task.Execute: Skipping... Enabled=" + Enabled + "NextTaskRunTime=" + nextTaskScheduledTime.ToString("dd MMM YYYY HH:mm:ss", CultureInfo.InvariantCulture));
		}
	}

	protected abstract void OnExecute();

	private void IncrementNextTaskRunTime()
	{
		nextTaskScheduledTime = DateTime.UtcNow + interval;
		ULS.SendTraceTag(1701605938u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Verbose, "Task.IncrementNextTaskRunTime: IncrementNextTaskRunTime=" + nextTaskScheduledTime.ToString("dd MMM YYYY HH:mm:ss", CultureInfo.InvariantCulture));
	}
}
