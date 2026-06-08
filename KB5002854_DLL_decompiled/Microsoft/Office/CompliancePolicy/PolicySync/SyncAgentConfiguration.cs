using System;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

[Serializable]
public class SyncAgentConfiguration
{
	private static readonly TimeSpan DefaultWorkItemAsyncExecuteWaitTimeSpan = TimeSpan.FromSeconds(120.0);

	private RetryStrategy omWorkItemRetryStrategy;

	private string strWorkItemRetryStrategy;

	public int MaxOperationalRetryTimes { get; protected set; }

	public virtual Workload WorkLoad { get; protected set; }

	public bool AsyncCallSyncSvc { get; protected set; }

	public int IoBatchSize { get; protected set; }

	public int MaxSyncWorkItemsPerJob { get; protected set; }

	public int MaxPublishWorkItemsPerJob { get; protected set; }

	public string CertificateSubject { get; protected set; }

	public string PartnerName { get; protected set; }

	public TimeSpan WorkItemAsyncExecuteWaitTime { get; internal set; }

	public TimeSpan JobDispatcherWaitIntervalWhenStarve { get; protected set; }

	public int ParallelJobDispatcherMaxPendingJobNumber { get; protected set; }

	public int MaxQueueLength { get; protected set; }

	public bool ReEnqueueNonSuccessWorkItem { get; protected set; }

	public TimeSpan? DispatcherTriggerInterval { get; protected set; }

	public TimeSpan WorkItemExecuteDelayTime { get; protected set; }

	public bool EnablePolicyApplication { get; protected set; }

	public TimeSpan PolicySyncSLA { get; protected set; }

	public bool EnableMonitor { get; protected set; }

	public RetryStrategy RetryStrategy
	{
		get
		{
			if (omWorkItemRetryStrategy == null)
			{
				omWorkItemRetryStrategy = new RetryStrategy(strWorkItemRetryStrategy);
			}
			return omWorkItemRetryStrategy;
		}
	}

	protected string WorkItemRetryStrategy
	{
		set
		{
			strWorkItemRetryStrategy = value;
		}
	}

	public SyncAgentConfiguration(int maxOperationalRetryTimes, Workload workload, bool asyncCallSyncSvc, int ioBatchSize, int maxSyncWorkItemsPerJob, int maxPublishWorkItemsPerJob, TimeSpan jobDispatcherWaitIntervalWhenStarve, int parallelJobDispatcherMaxPendingJobNumber, int maxQueueLength, bool reEnqueueNonSuccessWorkItem, TimeSpan? dispatcherTriggerInterval, string certificateSubject, string partnerName, bool enablePolicyApplication, TimeSpan workItemExecuteDelayTime, TimeSpan policySyncSLA, bool enableMonitor, string workItemRetryStrategy)
	{
		ArgumentValidator.ThrowIfNegative("maxOperationalRetryTimes", maxOperationalRetryTimes);
		ArgumentValidator.ThrowIfZeroOrNegative("ioBatchSize", ioBatchSize);
		ArgumentValidator.ThrowIfZeroOrNegative("maxSyncWorkItemsPerJob", maxSyncWorkItemsPerJob);
		ArgumentValidator.ThrowIfZeroOrNegative("maxPublishWorkItemsPerJob", maxPublishWorkItemsPerJob);
		ArgumentValidator.ThrowIfNegativeTimeSpan("jobDispatcherWaitIntervalWhenStarve", jobDispatcherWaitIntervalWhenStarve);
		ArgumentValidator.ThrowIfZeroOrNegative("parallelJobDispatcherMaxPendingJobNumber", parallelJobDispatcherMaxPendingJobNumber);
		ArgumentValidator.ThrowIfZeroOrNegative("maxQueueLength", maxQueueLength);
		ArgumentValidator.ThrowIfNegativeTimeSpan("workItemExecuteDelayTime", workItemExecuteDelayTime);
		ArgumentValidator.ThrowIfNegativeTimeSpan("policySyncSLA", policySyncSLA);
		if (dispatcherTriggerInterval.HasValue)
		{
			ArgumentValidator.ThrowIfNegativeTimeSpan("dispatcherTriggerInterval", dispatcherTriggerInterval.Value);
		}
		MaxOperationalRetryTimes = maxOperationalRetryTimes;
		WorkLoad = workload;
		AsyncCallSyncSvc = asyncCallSyncSvc;
		IoBatchSize = ioBatchSize;
		MaxSyncWorkItemsPerJob = maxSyncWorkItemsPerJob;
		MaxPublishWorkItemsPerJob = maxPublishWorkItemsPerJob;
		JobDispatcherWaitIntervalWhenStarve = jobDispatcherWaitIntervalWhenStarve;
		ParallelJobDispatcherMaxPendingJobNumber = parallelJobDispatcherMaxPendingJobNumber;
		MaxQueueLength = maxQueueLength;
		ReEnqueueNonSuccessWorkItem = reEnqueueNonSuccessWorkItem;
		DispatcherTriggerInterval = dispatcherTriggerInterval;
		CertificateSubject = certificateSubject;
		PartnerName = partnerName;
		EnablePolicyApplication = enablePolicyApplication;
		strWorkItemRetryStrategy = workItemRetryStrategy;
		WorkItemExecuteDelayTime = workItemExecuteDelayTime;
		PolicySyncSLA = policySyncSLA;
		EnableMonitor = enableMonitor;
		WorkItemAsyncExecuteWaitTime = DefaultWorkItemAsyncExecuteWaitTimeSpan;
	}

	protected SyncAgentConfiguration()
	{
	}
}
