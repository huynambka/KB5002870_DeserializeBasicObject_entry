using System;
using System.Collections.Generic;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

internal abstract class JobBase
{
	internal HostStateProvider HostStateProvider { get; private set; }

	internal ExecutionLog LogProvider { get; private set; }

	internal SyncAgentContextBase SyncAgentContext { get; private set; }

	protected IEnumerable<WorkItemBase> WorkItems { get; private set; }

	protected Action<JobBase> OnJobCompleted { get; private set; }

	protected JobBase(IEnumerable<WorkItemBase> workItems, Action<JobBase> onJobCompleted, SyncAgentContextBase syncAgentContext)
	{
		ArgumentValidator.ThrowIfCollectionNullOrEmpty("workItems", workItems);
		ArgumentValidator.ThrowIfNull("onJobCompleted", onJobCompleted);
		ArgumentValidator.ThrowIfNull("syncAgentContext", syncAgentContext);
		WorkItems = workItems;
		HostStateProvider = syncAgentContext.HostStateProvider;
		OnJobCompleted = onJobCompleted;
		LogProvider = syncAgentContext.LogProvider;
		SyncAgentContext = syncAgentContext;
	}

	public abstract void Begin(object state);

	public IEnumerable<WorkItemBase> End()
	{
		return WorkItems;
	}
}
