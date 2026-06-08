using System.Collections.Generic;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

public abstract class JobDispatcherBase
{
	private IWorkItemQueueProvider workItemQueue;

	public IWorkItemQueueProvider WorkItemQueue
	{
		protected get
		{
			return workItemQueue;
		}
		set
		{
			ArgumentValidator.ThrowIfNull("WorkItemQueue", value);
			workItemQueue = value;
		}
	}

	internal IJobFactory JobFactory { get; private set; }

	protected HostStateProvider HostStateProvider { get; private set; }

	protected ExecutionLog LogProvider { get; private set; }

	protected SyncAgentContextBase SyncAgentContext { get; private set; }

	protected int MaxWorkItemsPerJob { get; private set; }

	public JobDispatcherBase(SyncAgentContextBase syncAgentContext, int maxWorkItemsPerJob)
	{
		ArgumentValidator.ThrowIfNull("syncAgentContext", syncAgentContext);
		ArgumentValidator.ThrowIfZeroOrNegative("maxWorkItemsPerJob", maxWorkItemsPerJob);
		HostStateProvider = syncAgentContext.HostStateProvider;
		JobFactory = syncAgentContext.JobFactory;
		LogProvider = syncAgentContext.LogProvider;
		SyncAgentContext = syncAgentContext;
		MaxWorkItemsPerJob = maxWorkItemsPerJob;
	}

	public abstract void Dispatch(object state);

	internal static IEnumerable<WorkItemBase> TrimWorkItemsOverBatchSizeLimit(IEnumerable<WorkItemBase> workItems)
	{
		List<WorkItemBase> list = new List<WorkItemBase>(8);
		foreach (WorkItemBase workItem in workItems)
		{
			WorkItemBase workItemBase = workItem.Split();
			if (workItemBase != null)
			{
				list.Add(workItemBase);
			}
		}
		return list;
	}

	internal virtual void OnJobCompleted(JobBase job)
	{
		OnWorkItemsComplete(job.End());
	}

	protected void OnWorkItemsComplete(IEnumerable<WorkItemBase> workItems)
	{
		foreach (WorkItemBase workItem in workItems)
		{
			if (!HostStateProvider.IsShuttingDown())
			{
				workItemQueue.OnWorkItemCompleted(workItem);
				continue;
			}
			break;
		}
	}
}
