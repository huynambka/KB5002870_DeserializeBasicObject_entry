using System;

namespace Microsoft.SharePoint.Workflow;

internal abstract class SPWorkflowHostService
{
	public abstract string Id { get; }

	public abstract bool IsGlobal { get; }

	public abstract bool IsReentrant { get; }

	public object SyncRoot => this;

	public abstract SPWorkflowInstance CreateInstance(SPWorkflow workflow);

	public abstract void ReleaseInstance(Guid instanceId);

	public abstract void TerminateInstance(Guid instanceId);

	public abstract bool WaitUntilInstanceIdle(SPWorkflowInstance workflow, TimeSpan timeOut);

	public abstract bool DehydrateInstance(SPWorkflowInstance workflow);

	public abstract bool WaitUntilAllInstancesIdle(TimeSpan timeOut);

	public abstract bool Stop(TimeSpan timeOut);
}
