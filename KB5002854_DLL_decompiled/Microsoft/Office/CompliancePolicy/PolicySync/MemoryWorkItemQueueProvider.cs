using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

public sealed class MemoryWorkItemQueueProvider : IWorkItemQueueProvider
{
	private readonly object syncObject = new object();

	private readonly IndexedQueue internalQueue = new IndexedQueue();

	private readonly Timer dispatchTimer;

	private IWorkItemQueueProvider persistentQueueProvider;

	private HostStateProvider hostStateProvider;

	private bool isDispatchScheduled;

	private ExecutionLog logProvider;

	private SyncAgentConfiguration config;

	public MemoryWorkItemQueueProvider(IWorkItemQueueProvider persistentQueueProvider, JobDispatcherBase jobDispatcher, SyncAgentContextBase syncAgentContext)
	{
		ArgumentValidator.ThrowIfNull("persistentQueueProvider", persistentQueueProvider);
		ArgumentValidator.ThrowIfNull("jobDispatcher", jobDispatcher);
		ArgumentValidator.ThrowIfNull("syncAgentContext", syncAgentContext);
		hostStateProvider = syncAgentContext.HostStateProvider;
		this.persistentQueueProvider = persistentQueueProvider;
		jobDispatcher.WorkItemQueue = this;
		logProvider = syncAgentContext.LogProvider;
		config = syncAgentContext.SyncAgentConfig;
		if (config.DispatcherTriggerInterval.HasValue)
		{
			dispatchTimer = new Timer(jobDispatcher.Dispatch, null, TimeSpan.FromMilliseconds(-1.0), TimeSpan.FromMilliseconds(-1.0));
		}
	}

	public void Enqueue(WorkItemBase item)
	{
		ArgumentValidator.ThrowIfNull("item", item);
		if (hostStateProvider.IsShuttingDown())
		{
			SyncAgentTransientException ex = new SyncAgentTransientException("Queue is shutting down", isPerObjectException: false, SyncAgentErrorCode.EnqueueErrorShutDown);
			logProvider.LogOneEntry("UnifiedPolicySyncAgent", item.TenantContext.TenantId.ToString(), item.ExternalIdentity, ExecutionLog.EventType.Error, string.Empty, $"In-memory {item.GetType().Name} Queue is shutting down", ex);
			throw ex;
		}
		lock (syncObject)
		{
			logProvider.LogOneEntry("UnifiedPolicySyncAgent", item.TenantContext.TenantId.ToString(), item.ExternalIdentity, ExecutionLog.EventType.Information, $"In-memory {item.GetType().Name} Queue Length", $"In-memory {item.GetType().Name} Queue Length: {internalQueue.Count()}", null);
			item.ResetStatus();
			if (item.ExecuteTimeUTC == default(DateTime))
			{
				item.ExecuteTimeUTC = DateTime.UtcNow + config.WorkItemExecuteDelayTime;
			}
			WorkItemBase similarItem = null;
			if (internalQueue.TryGetValue(item.GetPrimaryKey(), out similarItem))
			{
				if (similarItem.IsEqual(item))
				{
					if (item.HasPersistentBackUp)
					{
						Utility.DoWorkAndLogIfFail(delegate
						{
							persistentQueueProvider.Delete(item);
						}, logProvider, item.TenantContext.TenantId.ToString(), item.ExternalIdentity, ExecutionLog.EventType.Warning, string.Empty, $"Duped {item.GetType().Name} WI {item.WorkItemId} of Tenant {item.TenantContext.TenantId} can't be removed from the WI store", reThrowKnownException: false);
					}
					logProvider.LogOneEntry("UnifiedPolicySyncAgent", item.TenantContext.TenantId.ToString(), item.ExternalIdentity, ExecutionLog.EventType.Information, string.Empty, $"{item.GetType().Name} Notification {item.ExternalIdentity} is de-duped due to the existence of Notification {similarItem.ExternalIdentity}", null);
					return;
				}
				if (!similarItem.Merge(item))
				{
					SyncAgentTransientException ex2 = new SyncAgentTransientException("The item insertion has failed due to conflict", isPerObjectException: false, SyncAgentErrorCode.EnqueueErrorMergeConflict);
					logProvider.LogOneEntry("UnifiedPolicySyncAgent", item.TenantContext.TenantId.ToString(), item.ExternalIdentity, ExecutionLog.EventType.Error, string.Empty, $"{item.GetType().Name} Notification {item.ExternalIdentity} fails to be merged into Notification {similarItem.ExternalIdentity} due to merge conflict", ex2);
					throw ex2;
				}
				Utility.DoWorkAndLogIfFail(delegate
				{
					persistentQueueProvider.Update(similarItem);
				}, logProvider, item.TenantContext.TenantId.ToString(), item.ExternalIdentity, ExecutionLog.EventType.Error, string.Empty, $"{item.GetType().Name} WI {item.WorkItemId} of Tenant {item.TenantContext.TenantId} can't be saved to the WI store", reThrowKnownException: true);
				if (item.HasPersistentBackUp)
				{
					Utility.DoWorkAndLogIfFail(delegate
					{
						persistentQueueProvider.Delete(item);
					}, logProvider, item.TenantContext.TenantId.ToString(), item.ExternalIdentity, ExecutionLog.EventType.Warning, string.Empty, $"Merged {item.GetType().Name} WI {item.WorkItemId} of Tenant {item.TenantContext.TenantId} can't be removed from the WI store", reThrowKnownException: false);
				}
				internalQueue.Enqueue(similarItem);
				logProvider.LogOneEntry("UnifiedPolicySyncAgent", item.TenantContext.TenantId.ToString(), item.ExternalIdentity, ExecutionLog.EventType.Information, string.Empty, $"{item.GetType().Name} Notification {item.ExternalIdentity} is merged into Notification {similarItem.ExternalIdentity}. The execution is scheduled at {similarItem.ExecuteTimeUTC}.", null);
				return;
			}
			if (IsFull())
			{
				SyncAgentTransientException ex3 = new SyncAgentTransientException("Queue is full", isPerObjectException: false, SyncAgentErrorCode.EnqueueErrorQueueFull);
				logProvider.LogOneEntry("UnifiedPolicySyncAgent", item.TenantContext.TenantId.ToString(), item.ExternalIdentity, ExecutionLog.EventType.Error, string.Empty, $"In-memory {item.GetType().Name} Queue is full", ex3);
				throw ex3;
			}
			if (!item.HasPersistentBackUp)
			{
				Utility.DoWorkAndLogIfFail(delegate
				{
					persistentQueueProvider.Enqueue(item);
				}, logProvider, item.TenantContext.TenantId.ToString(), item.ExternalIdentity, ExecutionLog.EventType.Error, string.Empty, $"New {item.GetType().Name} WI {item.WorkItemId} of Tenant {item.TenantContext.TenantId} can't be saved to the WI store", reThrowKnownException: true);
			}
			internalQueue.Enqueue(item);
			logProvider.LogOneEntry("UnifiedPolicySyncAgent", item.TenantContext.TenantId.ToString(), item.ExternalIdentity, ExecutionLog.EventType.Information, string.Empty, $"New {item.GetType().Name} WI {item.WorkItemId} of Tenant {item.TenantContext.TenantId} is enqueued. The execution is scheduled at {item.ExecuteTimeUTC}.", null);
			if (dispatchTimer != null && !isDispatchScheduled)
			{
				logProvider.LogOneEntry("UnifiedPolicySyncAgent", item.TenantContext.TenantId.ToString(), item.ExternalIdentity, ExecutionLog.EventType.Information, string.Empty, $"The dispatcher is scheduled at {DateTime.UtcNow + config.DispatcherTriggerInterval.Value}.", null);
				SetDispatcherSchedule(schedule: true);
			}
		}
	}

	public IList<WorkItemBase> Dequeue(int maxCount)
	{
		ArgumentValidator.ThrowIfZeroOrNegative("maxCount", maxCount);
		if (hostStateProvider.IsShuttingDown())
		{
			return null;
		}
		lock (syncObject)
		{
			return internalQueue.Dequeue(maxCount);
		}
	}

	public IList<WorkItemBase> GetAll()
	{
		throw new NotSupportedException("GetAll() isn't supported by in-memory queue");
	}

	public bool IsEmpty()
	{
		if (hostStateProvider.IsShuttingDown())
		{
			return true;
		}
		lock (syncObject)
		{
			return internalQueue.IsEmpty();
		}
	}

	public void Update(WorkItemBase item)
	{
		throw new NotSupportedException("Update() isn't supported by in-memory queue");
	}

	public void Delete(WorkItemBase item)
	{
		throw new NotSupportedException("Delete() isn't supported by in-memory queue");
	}

	public void OnWorkItemCompleted(WorkItemBase item)
	{
		if (hostStateProvider.IsShuttingDown())
		{
			return;
		}
		WorkItemStatus status = item.Status;
		SyncAgentExceptionBase exception = ((item.Errors != null && item.Errors.Any()) ? item.Errors.Last() : null);
		lock (syncObject)
		{
			logProvider.LogOneEntry("UnifiedPolicySyncAgent", item.TenantContext.TenantId.ToString(), item.ExternalIdentity, (status != WorkItemStatus.Fail) ? ExecutionLog.EventType.Information : ExecutionLog.EventType.Error, string.Empty, "Entered OnWorkItemCompleted", exception);
			if (status == WorkItemStatus.Success || (WorkItemStatus.Fail == status && !config.RetryStrategy.CanRetry(item.TryCount)))
			{
				Utility.DoWorkAndLogIfFail(delegate
				{
					persistentQueueProvider.Delete(item);
				}, logProvider, item.TenantContext.TenantId.ToString(), item.ExternalIdentity, ExecutionLog.EventType.Warning, string.Empty, $"{status} WI {item.WorkItemId} of Tenant {item.TenantContext.TenantId} can't be removed from the WI store", reThrowKnownException: false);
				return;
			}
			item.ExecuteTimeUTC = DateTime.UtcNow + config.RetryStrategy.GetRetryInterval(item.TryCount);
			if (WorkItemStatus.NotStarted != status)
			{
				Utility.DoWorkAndLogIfFail(delegate
				{
					persistentQueueProvider.Update(item);
				}, logProvider, item.TenantContext.TenantId.ToString(), item.ExternalIdentity, ExecutionLog.EventType.Warning, string.Empty, $"{status} WI {item.WorkItemId} of Tenant {item.TenantContext.TenantId} can't be saved to the WI store", reThrowKnownException: false);
			}
			if (config.ReEnqueueNonSuccessWorkItem)
			{
				Utility.DoWorkAndLogIfFail(delegate
				{
					Enqueue(item);
				}, logProvider, item.TenantContext.TenantId.ToString(), item.ExternalIdentity, ExecutionLog.EventType.Error, string.Empty, $"{status} WI {item.WorkItemId} of Tenant {item.TenantContext.TenantId}  can't be re-inserted back to the queue", reThrowKnownException: false);
			}
		}
	}

	public void OnAllWorkItemDispatched()
	{
		if (hostStateProvider.IsShuttingDown())
		{
			return;
		}
		lock (syncObject)
		{
			if (dispatchTimer != null)
			{
				SetDispatcherSchedule(!internalQueue.IsEmpty());
			}
		}
	}

	private void SetDispatcherSchedule(bool schedule)
	{
		if (schedule)
		{
			dispatchTimer.Change(config.DispatcherTriggerInterval.Value, TimeSpan.FromMilliseconds(-1.0));
		}
		else
		{
			dispatchTimer.Change(-1, -1);
		}
		isDispatchScheduled = schedule;
	}

	private bool IsFull()
	{
		if (hostStateProvider.IsShuttingDown())
		{
			return true;
		}
		return config.MaxQueueLength == internalQueue.Count();
	}
}
