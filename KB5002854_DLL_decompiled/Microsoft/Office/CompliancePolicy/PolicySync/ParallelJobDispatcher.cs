using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

public class ParallelJobDispatcher : JobDispatcherBase
{
	private static readonly TimeSpan DefaultPendingWorkItemExpirationTimeSpan = TimeSpan.FromMinutes(30.0);

	private readonly Dictionary<Guid, DateTime> pendingWorkItemDict = new Dictionary<Guid, DateTime>();

	private readonly object syncObject = new object();

	private int currentPendingJobNumber;

	private TimeSpan pendingWorkItemExpirationTimeSpan;

	private Timer dispatchTimer;

	public ParallelJobDispatcher(SyncAgentContextBase syncAgentContext, int maxWorkItemsPerJob)
		: this(syncAgentContext, maxWorkItemsPerJob, DefaultPendingWorkItemExpirationTimeSpan)
	{
	}

	internal ParallelJobDispatcher(SyncAgentContextBase syncAgentContext, int maxWorkItemsPerJob, TimeSpan pendingWorkItemExpirationTimeSpan)
		: base(syncAgentContext, maxWorkItemsPerJob)
	{
		dispatchTimer = new Timer(Dispatch, null, TimeSpan.FromMilliseconds(-1.0), TimeSpan.FromMilliseconds(-1.0));
		this.pendingWorkItemExpirationTimeSpan = pendingWorkItemExpirationTimeSpan;
	}

	public override void Dispatch(object state)
	{
		ArgumentValidator.ThrowIfNull("WorkItemQueue", base.WorkItemQueue);
		base.LogProvider.LogOneEntry("UnifiedPolicySyncAgent", null, ExecutionLog.EventType.Information, "Parallel dispatcher is triggered. " + Utility.GetThreadPoolStatus(), null);
		ClearExpiredPendingWorkItems();
		int num = base.SyncAgentContext.SyncAgentConfig.ParallelJobDispatcherMaxPendingJobNumber - currentPendingJobNumber;
		for (int i = 0; i < num; i++)
		{
			if (base.HostStateProvider.IsShuttingDown())
			{
				break;
			}
			IList<WorkItemBase> list = base.WorkItemQueue.Dequeue(base.MaxWorkItemsPerJob);
			if (list == null)
			{
				break;
			}
			List<WorkItemBase> list2 = RemovePendingWorkItems(list);
			list2.AddRange(JobDispatcherBase.TrimWorkItemsOverBatchSizeLimit(list));
			if (list2.Any())
			{
				OnWorkItemsComplete(list2);
			}
			if (!list.Any())
			{
				continue;
			}
			JobBase jobBase = base.JobFactory.CreateJob(list, OnJobCompleted, base.SyncAgentContext);
			lock (syncObject)
			{
				foreach (WorkItemBase item in list)
				{
					Guid primaryKey = item.GetPrimaryKey();
					if (!pendingWorkItemDict.ContainsKey(primaryKey))
					{
						pendingWorkItemDict.Add(primaryKey, DateTime.UtcNow + pendingWorkItemExpirationTimeSpan);
					}
				}
				currentPendingJobNumber++;
			}
			if (!ThreadPool.QueueUserWorkItem(jobBase.Begin))
			{
				base.LogProvider.LogOneEntry("UnifiedPolicySyncAgent", null, ExecutionLog.EventType.Warning, ".net thread pool fails to spawn a thread to begin a job", null);
				OnJobCompleted(jobBase);
				break;
			}
			WorkItemBase workItemBase = list.First();
			base.LogProvider.LogOneEntry("UnifiedPolicySyncAgent", workItemBase.TenantContext.TenantId.ToString(), workItemBase.ExternalIdentity, ExecutionLog.EventType.Information, string.Empty, $"Notification {workItemBase.ExternalIdentity} has been scheduled with .net thread pool.", null);
		}
		if (!base.HostStateProvider.IsShuttingDown())
		{
			if (base.WorkItemQueue.IsEmpty())
			{
				base.WorkItemQueue.OnAllWorkItemDispatched();
			}
			else
			{
				dispatchTimer.Change(base.SyncAgentContext.SyncAgentConfig.JobDispatcherWaitIntervalWhenStarve, TimeSpan.FromMilliseconds(-1.0));
			}
		}
	}

	internal override void OnJobCompleted(JobBase job)
	{
		lock (syncObject)
		{
			bool flag = false;
			IEnumerable<WorkItemBase> enumerable = job.End();
			foreach (WorkItemBase item in enumerable)
			{
				if (pendingWorkItemDict.Remove(item.GetPrimaryKey()))
				{
					flag = true;
				}
			}
			if (flag)
			{
				currentPendingJobNumber--;
			}
		}
		base.OnJobCompleted(job);
	}

	private List<WorkItemBase> RemovePendingWorkItems(IList<WorkItemBase> newWorkItems)
	{
		List<WorkItemBase> list = new List<WorkItemBase>(0);
		lock (syncObject)
		{
			foreach (WorkItemBase newWorkItem in newWorkItems)
			{
				if (pendingWorkItemDict.ContainsKey(newWorkItem.GetPrimaryKey()))
				{
					list.Add(newWorkItem);
				}
			}
			foreach (WorkItemBase item in list)
			{
				newWorkItems.Remove(item);
			}
			return list;
		}
	}

	private void ClearExpiredPendingWorkItems()
	{
		lock (syncObject)
		{
			List<KeyValuePair<Guid, DateTime>> list = pendingWorkItemDict.Where((KeyValuePair<Guid, DateTime> pendingWorkItem) => DateTime.UtcNow > pendingWorkItem.Value).ToList();
			foreach (KeyValuePair<Guid, DateTime> item in list)
			{
				if (pendingWorkItemDict.Remove(item.Key))
				{
					currentPendingJobNumber--;
				}
			}
		}
	}
}
