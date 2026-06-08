using System;
using System.Threading;
using Microsoft.Ceres.ContentEngine.ContentPush.AzureBroker;

namespace Microsoft.Ceres.ContentEngine.ContentPush.MetaDataRequests;

internal sealed class TaskSchedulerImpl : ITaskScheduler
{
	private readonly TaskScheduler scheduler;

	public CancellationToken Token => scheduler.Token;

	internal TaskSchedulerImpl(TaskScheduler scheduler)
	{
		this.scheduler = scheduler;
	}

	public bool RunActionInLoop(Action work, string name)
	{
		return scheduler.RunActionInLoop(work, name);
	}
}
