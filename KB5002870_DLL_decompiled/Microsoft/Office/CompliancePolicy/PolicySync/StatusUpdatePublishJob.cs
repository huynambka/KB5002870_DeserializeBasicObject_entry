using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.ServiceModel;
using System.Text;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

internal sealed class StatusUpdatePublishJob : JobBase
{
	private const int DefaultStatusObjectBatchSize = 100;

	private Queue<SyncStatusUpdateWorkitem> workItemQueue;

	private Queue<IEnumerable<UnifiedPolicyStatus>> asyncQueue = new Queue<IEnumerable<UnifiedPolicyStatus>>();

	private int statusObjectBatchSize;

	private IPolicySyncWebserviceClient SyncSvcClient { get; set; }

	public StatusUpdatePublishJob(IEnumerable<SyncStatusUpdateWorkitem> workItems, Action<JobBase> onJobCompleted, SyncAgentContext syncAgentContext)
		: this(workItems, onJobCompleted, syncAgentContext, 100)
	{
	}

	internal StatusUpdatePublishJob(IEnumerable<SyncStatusUpdateWorkitem> workItems, Action<JobBase> onJobCompleted, SyncAgentContext syncAgentContext, int statusObjectBatchSize)
		: base(workItems, onJobCompleted, syncAgentContext)
	{
		if (!base.WorkItems.Any())
		{
			throw new ArgumentException("Status update job must contain at least one work item");
		}
		if (statusObjectBatchSize <= 0)
		{
			throw new ArgumentException("statusObjectBatchSize must be greater than zero");
		}
		workItemQueue = new Queue<SyncStatusUpdateWorkitem>(base.WorkItems.Count());
		foreach (SyncStatusUpdateWorkitem workItem in base.WorkItems)
		{
			workItemQueue.Enqueue(workItem);
		}
		this.statusObjectBatchSize = statusObjectBatchSize;
	}

	public override void Begin(object state)
	{
		SafeExecute(delegate
		{
			BeginImpl(state);
		});
	}

	internal bool InitializeJob()
	{
		bool result = false;
		SyncStatusUpdateWorkitem syncStatusUpdateWorkitem = (SyncStatusUpdateWorkitem)base.WorkItems.First();
		string partnerName = base.SyncAgentContext.SyncAgentConfig.PartnerName;
		string statusUpdateSvcUrl = syncStatusUpdateWorkitem.StatusUpdateSvcUrl;
		try
		{
			if (base.SyncAgentContext.SyncAgentConfig.AsyncCallSyncSvc && base.WorkItems.Count() > 1)
			{
				throw new ArgumentException("For publish status job, only one work item per job is allowed in async mode. The input work item count is instead " + base.WorkItems.Count());
			}
			SyncAgentContext syncAgentContext = (SyncAgentContext)base.SyncAgentContext;
			if (base.SyncAgentContext.SyncAgentConfig.CertificateSubject == null)
			{
				ICredentials credential = base.SyncAgentContext.CredentialFactory.GetCredential(syncStatusUpdateWorkitem.TenantContext);
				SyncSvcClient = syncAgentContext.SyncSvcClientFactory.CreatePolicySyncWebserviceClient(new EndpointAddress(statusUpdateSvcUrl), credential, partnerName);
			}
			else
			{
				X509Certificate2 credential2 = base.SyncAgentContext.CredentialFactory.GetCredential(base.SyncAgentContext.SyncAgentConfig.CertificateSubject);
				SyncSvcClient = syncAgentContext.SyncSvcClientFactory.CreatePolicySyncWebserviceClient(new EndpointAddress(statusUpdateSvcUrl), credential2, partnerName);
			}
			result = true;
		}
		catch (SyncAgentExceptionBase item)
		{
			foreach (WorkItemBase workItem in base.WorkItems)
			{
				workItem.Errors.Add(item);
				WorkItemCompleted(workItem);
			}
		}
		return result;
	}

	internal void SafeExecute(Action executionDelegate)
	{
		try
		{
			GrayException.MapAndReportGrayExceptions(executionDelegate);
		}
		catch (GrayException ex)
		{
			SyncAgentPermanentException ex2 = new SyncAgentPermanentException(ex.Message, ex, isPerObjectException: false);
			foreach (WorkItemBase workItem in base.WorkItems)
			{
				workItem.Errors.Add(new SyncAgentPermanentException($"Permanent error in async status publishing web service invocation - Begin. Details: {ex2.Message}", ex2));
				WorkItemCompleted(workItem);
			}
			JobCompleted();
		}
	}

	internal void BeginImpl(object state)
	{
		if (InitializeJob())
		{
			if (base.SyncAgentContext.SyncAgentConfig.AsyncCallSyncSvc)
			{
				while (workItemQueue.Any() && !base.HostStateProvider.IsShuttingDown())
				{
					SyncStatusUpdateWorkitem workItem = workItemQueue.Dequeue();
					BeginExecute(workItem);
				}
				return;
			}
			while (workItemQueue.Any() && !base.HostStateProvider.IsShuttingDown())
			{
				SyncStatusUpdateWorkitem workItem2 = workItemQueue.Dequeue();
				ExecuteWorkItem(workItem2);
				WorkItemCompleted(workItem2);
			}
		}
		JobCompleted();
	}

	internal void BeginExecute(SyncStatusUpdateWorkitem workItem)
	{
		base.LogProvider.LogOneEntry("UnifiedPolicySyncAgent", workItem.TenantContext.TenantId.ToString(), workItem.ExternalIdentity, ExecutionLog.EventType.Information, "Unified Policy Status Publish WorkItem Begin", $"Unified Policy Status Publish WorkItem Begin with {workItem.StatusUpdates.Count()} status objects. {Utility.GetThreadPoolStatus()}", null);
		LogStatusesToPublish(workItem);
		workItem.TryCount++;
		try
		{
			CommonUtility.Split(workItem.StatusUpdates, statusObjectBatchSize).ToList().ForEach(delegate(IEnumerable<UnifiedPolicyStatus> x)
			{
				asyncQueue.Enqueue(x);
			});
			if (asyncQueue.Any())
			{
				SyncSvcClient.BeginPublishStatus(new PublishStatusRequest
				{
					CallerContext = SyncCallerContext.Create(base.SyncAgentContext.SyncAgentConfig.PartnerName),
					ConfigurationStatuses = asyncQueue.Dequeue()
				}, PublishStatusAsyncCallback, workItem);
			}
		}
		catch (SyncAgentPermanentException ex)
		{
			workItem.Errors.Add(new SyncAgentPermanentException($"Permanent error in async status publishing web service invocation - BeginPublishStatus. Details: {ex.Message}", ex));
			CompleteAsyncCall(workItem);
		}
		catch (SyncAgentTransientException ex2)
		{
			workItem.Errors.Add(new SyncAgentTransientException($"Transient error in async status publishing web service invocation - BeginPublishStatus. Details: {ex2.Message}", ex2));
			CompleteAsyncCall(workItem);
		}
	}

	internal void PublishStatusAsyncCallback(IAsyncResult result)
	{
		SafeExecute(delegate
		{
			PublishStatusAsyncCallbackImpl(result);
		});
	}

	internal void PublishStatusAsyncCallbackImpl(IAsyncResult result)
	{
		SyncStatusUpdateWorkitem syncStatusUpdateWorkitem = null;
		syncStatusUpdateWorkitem = ((!(result.AsyncState is AsyncCallStateObject asyncCallStateObject)) ? (result.AsyncState as SyncStatusUpdateWorkitem) : ((SyncStatusUpdateWorkitem)asyncCallStateObject.CallerStateObject));
		ArgumentValidator.ThrowIfNull("asyncResult.State for PublishStatusAsyncCallbackImpl must not be null and of SyncStatusUpdateWorkitem type", syncStatusUpdateWorkitem);
		try
		{
			SyncSvcClient.EndPublishStatus(result);
		}
		catch (SyncAgentPermanentException ex)
		{
			syncStatusUpdateWorkitem.Errors.Add(new SyncAgentTransientException($"Permanent error in async status publishing web service invocation - PublishStatusAsyncCallback. Details: {ex.Message}", ex));
		}
		catch (SyncAgentTransientException ex2)
		{
			syncStatusUpdateWorkitem.Errors.Add(new SyncAgentTransientException($"Transient error in async status publishing web service invocation - PublishStatusAsyncCallback. Details: {ex2.Message}", ex2));
		}
		if (asyncQueue.Any())
		{
			SyncSvcClient.BeginPublishStatus(new PublishStatusRequest
			{
				CallerContext = SyncCallerContext.Create(base.SyncAgentContext.SyncAgentConfig.PartnerName),
				ConfigurationStatuses = asyncQueue.Dequeue()
			}, PublishStatusAsyncCallback, syncStatusUpdateWorkitem);
		}
		else
		{
			CompleteAsyncCall(syncStatusUpdateWorkitem);
		}
	}

	internal void CompleteAsyncCall(SyncStatusUpdateWorkitem workItem)
	{
		WorkItemCompleted(workItem);
		if (!workItemQueue.Any())
		{
			JobCompleted();
		}
	}

	internal void ExecuteWorkItem(SyncStatusUpdateWorkitem workItem)
	{
		base.LogProvider.LogOneEntry("UnifiedPolicySyncAgent", workItem.TenantContext.TenantId.ToString(), workItem.ExternalIdentity, ExecutionLog.EventType.Information, "Unified Policy Status Publish WorkItem Begin", $"Unified Policy Status Publish WorkItem Begin with {workItem.StatusUpdates.Count()} status objects. {Utility.GetThreadPoolStatus()}", null);
		LogStatusesToPublish(workItem);
		workItem.TryCount++;
		try
		{
			PublishStatusInBatchesWrapper(workItem.StatusUpdates, delegate(IEnumerable<UnifiedPolicyStatus> objectsToPublish)
			{
				SyncSvcClient.PublishStatus(new PublishStatusRequest
				{
					CallerContext = SyncCallerContext.Create(base.SyncAgentContext.SyncAgentConfig.PartnerName),
					ConfigurationStatuses = objectsToPublish
				});
			});
		}
		catch (SyncAgentPermanentException ex)
		{
			workItem.Errors.Add(new SyncAgentPermanentException($"Permanent error in status publishing web service invocation - BeginPublishStatus. Details: {ex.Message}", ex));
		}
		catch (SyncAgentTransientException ex2)
		{
			workItem.Errors.Add(new SyncAgentTransientException($"Transient error in status publishing web service invocation - BeginPublishStatus. Details: {ex2.Message}", ex2));
		}
	}

	internal void PublishStatusInBatchesWrapper(IEnumerable<UnifiedPolicyStatus> statusUpdates, Action<IEnumerable<UnifiedPolicyStatus>> publishStatusDelegate)
	{
		UnifiedPolicyStatus[] array = statusUpdates.ToArray();
		for (int i = 0; i < array.Length; i += statusObjectBatchSize)
		{
			IEnumerable<UnifiedPolicyStatus> enumerable = array.Subset(i, statusObjectBatchSize);
			if (enumerable.Any())
			{
				publishStatusDelegate(enumerable);
			}
		}
	}

	private void WorkItemCompleted(WorkItemBase workItem)
	{
		if (workItem.Errors != null && workItem.Errors.Any())
		{
			workItem.Status = WorkItemStatus.Fail;
			foreach (SyncAgentExceptionBase error in workItem.Errors)
			{
				base.LogProvider.LogOneEntry("UnifiedPolicySyncAgent", workItem.TenantContext.TenantId.ToString(), workItem.ExternalIdentity, ExecutionLog.EventType.Error, "Unified Policy Status Publish WorkItem Error", "Unified Policy Status Publish WorkItem Error", error);
			}
		}
		else
		{
			workItem.Status = WorkItemStatus.Success;
		}
		base.LogProvider.LogOneEntry("UnifiedPolicySyncAgent", workItem.TenantContext.TenantId.ToString(), workItem.ExternalIdentity, ExecutionLog.EventType.Information, "Unified Policy Status Publish WorkItem End", $"Unified Policy Status Publish WorkItem End. Result is {workItem.Status}. TryCount is {workItem.TryCount}.", null);
	}

	private void JobCompleted()
	{
		if (SyncSvcClient != null)
		{
			SyncSvcClient.Dispose();
			SyncSvcClient = null;
		}
		if (base.SyncAgentContext.SyncAgentConfig.EnableMonitor)
		{
			TriggerAlertIfNecessary();
		}
		base.OnJobCompleted(this);
		PublishPerfData();
	}

	private void TriggerAlertIfNecessary()
	{
		WorkItemBase workItemBase = base.WorkItems.FirstOrDefault((WorkItemBase p) => p.Errors.Any((SyncAgentExceptionBase ex) => ex is SyncAgentPermanentException));
		if (workItemBase != null)
		{
			base.SyncAgentContext.MonitorProvider.PublishEvent("UnifiedPolicySync.PermanentStatusPublishError", workItemBase.TenantContext.TenantId.ToString(), $"Timestamp={DateTime.UtcNow};Sync status notification Id={workItemBase.ExternalIdentity}", workItemBase.Errors.Last((SyncAgentExceptionBase ex) => ex is SyncAgentPermanentException));
		}
	}

	private void PublishPerfData()
	{
		int num = 0;
		foreach (WorkItemBase workItem in base.WorkItems)
		{
			if (workItem.Errors.Any())
			{
				num += workItem.Errors.Count((SyncAgentExceptionBase p) => p is SyncAgentPermanentException);
			}
		}
		if (num > 0)
		{
			base.SyncAgentContext.PerfCounterProvider.IncrementBy("Status Update Permanent Error Number", num);
			base.SyncAgentContext.PerfCounterProvider.IncrementBy("Status Update Permanent Error Number Per Second", num);
		}
	}

	private void LogStatusesToPublish(SyncStatusUpdateWorkitem workItem)
	{
		IEnumerable<UnifiedPolicyStatus> statusUpdates = workItem.StatusUpdates;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append($"Unified Policy Status Publish WorkItem Details: Count: {statusUpdates.Count()}; Objects: ");
		foreach (UnifiedPolicyStatus statusUpdate in workItem.StatusUpdates)
		{
			stringBuilder.Append($"{statusUpdate.ToString()};");
		}
		base.LogProvider.LogOneEntry("UnifiedPolicySyncAgent", workItem.TenantContext.TenantId.ToString(), workItem.ExternalIdentity, ExecutionLog.EventType.Information, "Unified Policy Status Publish WorkItem Details", stringBuilder.ToString(), null);
	}
}
