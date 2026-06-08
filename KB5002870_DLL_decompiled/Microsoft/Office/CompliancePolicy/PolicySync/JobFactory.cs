using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

internal sealed class JobFactory : IJobFactory
{
	public JobBase CreateJob(IEnumerable<WorkItemBase> workItems, Action<JobBase> onJobCompleted, SyncAgentContextBase syncAgentContext)
	{
		ArgumentValidator.ThrowIfCollectionNullOrEmpty("workItems", workItems);
		ArgumentValidator.ThrowIfNull("syncAgentContext", syncAgentContext);
		WorkItemBase workItemBase = workItems.First();
		JobBase jobBase = null;
		if (workItemBase is SyncWorkItem && syncAgentContext is SyncAgentContext)
		{
			return new SyncJob(workItems, onJobCompleted, (SyncAgentContext)syncAgentContext);
		}
		if (workItemBase is SyncStatusUpdateWorkitem && syncAgentContext is SyncAgentContext)
		{
			return new StatusUpdatePublishJob(workItems.Cast<SyncStatusUpdateWorkitem>(), onJobCompleted, (SyncAgentContext)syncAgentContext);
		}
		if (workItemBase is FileSyncWorkItem && syncAgentContext is FileSyncAgentContext)
		{
			return new FileSyncJob(workItems.Cast<FileSyncWorkItem>(), onJobCompleted, (FileSyncAgentContext)syncAgentContext);
		}
		throw new NotSupportedException($"This specified WorkItem and sync agent context combination is not supported. WI:{workItemBase.GetType()}, SyncAgentContext:{syncAgentContext.GetType()}");
	}
}
