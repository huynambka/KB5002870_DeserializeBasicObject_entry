using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Ceres.Common.Concurrent;
using Microsoft.Ceres.Common.Utils.Concurrent;
using Microsoft.Ceres.Diagnostics;

namespace Microsoft.Ceres.ContentEngine.ContentPush.AzureBroker;

internal class TaskScheduler : ITaskScheduler
{
	private readonly List<Task> allTask;

	private readonly List<TaskWorker> allWorkers;

	private readonly string instance;

	private readonly CancellationTokenSource tokenSource;

	private readonly IThreadManager manager;

	public CancellationToken Token => tokenSource.Token;

	public TaskScheduler(IThreadManager manager, string instance, CancellationTokenSource tokenSource)
	{
		this.manager = manager;
		this.instance = instance;
		this.tokenSource = tokenSource;
		allTask = new List<Task>();
		allWorkers = new List<TaskWorker>();
	}

	public bool RunActionInLoop(Action<object> work, string name, object parameterObject)
	{
		TaskWorker worker = new TaskWorker(work, tokenSource.Token, name, instance, catchAll: true, parameterObject);
		return RunActionInLoop(worker);
	}

	public bool RunActionInLoop(Action work, string name)
	{
		TaskWorker worker = new TaskWorker(work, tokenSource.Token, name, instance, catchAll: true);
		return RunActionInLoop(worker);
	}

	public bool RunActionInLoop(TaskWorker worker)
	{
		lock (allWorkers)
		{
			if (tokenSource.IsCancellationRequested)
			{
				return false;
			}
			allWorkers.Add(worker);
		}
		manager.StartWorker((IWorker)(object)worker);
		return true;
	}

	public void Stop()
	{
		ULS.SendTraceTag(7174285u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100, "Azure Broker: Stopping service.");
		tokenSource.Cancel();
		lock (allWorkers)
		{
			foreach (TaskWorker allWorker in allWorkers)
			{
				((AbstractWorker)allWorker).InitiateStop();
			}
		}
	}

	public void WaitAll(TimeSpan timeout)
	{
		lock (allWorkers)
		{
			DateTime dateTime = DateTime.UtcNow + timeout;
			foreach (TaskWorker allWorker in allWorkers)
			{
				int num = Math.Max((int)(dateTime - DateTime.UtcNow).TotalMilliseconds, 1);
				if (!((AbstractWorker)allWorker).JoinWorker(num))
				{
					throw new TimeoutException("Failed stopping all tasks within timeout");
				}
			}
		}
		ULS.SendTraceTag(7174286u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100, "Azure Broker: All tasks done.");
	}

	public bool IsDone()
	{
		if (!Token.IsCancellationRequested)
		{
			return false;
		}
		if (allTask.All((Task t) => t.IsCompleted))
		{
			return allWorkers.All((TaskWorker w) => w.IsDone());
		}
		return false;
	}
}
