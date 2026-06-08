using System;
using System.Security.Permissions;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.CompliancePolicy.PolicySync;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[Serializable]
public sealed class SPSyncAgentConfiguration : SyncAgentConfiguration
{
	public int PolicySyncJobBatchFetchLimit { get; private set; }

	public int StatusUpdateJobBatchFetchLimit { get; private set; }

	public override Workload WorkLoad
	{
		get
		{
			return Workload.SharePoint | Workload.OneDriveForBusiness | Workload.ModernGroup;
		}
		protected set
		{
		}
	}

	public SPSyncAgentConfiguration(int maxOperationalRetryTimes, Workload workload, bool asyncCallSyncSvc, int ioBatchSize, int maxSyncWorkItemsPerJob, int maxPublishWorkItemsPerJob, TimeSpan jobDispatcherWaitIntervalWhenStarve, int parallelJobDispatcherMaxPendingJobNumber, int maxQueueLength, bool reEnqueueNonSuccessWorkItem, TimeSpan? dispatcherTriggerInterval, string certificateSubject, string partnerName, bool enablePolicyApplication, TimeSpan workItemExecuteDelayTime, TimeSpan policySyncSLA, bool enableMonitor, int policySyncJobBatchFetchLimit, int statusUpdateJobBatchFetchLimit, string workItemRetryStrategy = null)
		: base(maxOperationalRetryTimes, workload, asyncCallSyncSvc, ioBatchSize, maxSyncWorkItemsPerJob, maxPublishWorkItemsPerJob, jobDispatcherWaitIntervalWhenStarve, parallelJobDispatcherMaxPendingJobNumber, maxQueueLength, reEnqueueNonSuccessWorkItem, dispatcherTriggerInterval, certificateSubject, partnerName, enablePolicyApplication, workItemExecuteDelayTime, policySyncSLA, enableMonitor, workItemRetryStrategy)
	{
		if (policySyncJobBatchFetchLimit <= 0)
		{
			throw new ArgumentException("policySyncJobBatchFetchLimit must be positive");
		}
		if (statusUpdateJobBatchFetchLimit <= 0)
		{
			throw new ArgumentException("statusUpdateJobBatchFetchLimit must be positive");
		}
		PolicySyncJobBatchFetchLimit = policySyncJobBatchFetchLimit;
		StatusUpdateJobBatchFetchLimit = statusUpdateJobBatchFetchLimit;
	}
}
