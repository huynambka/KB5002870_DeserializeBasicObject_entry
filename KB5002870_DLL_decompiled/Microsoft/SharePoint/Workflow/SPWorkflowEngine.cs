using System;
using System.Collections.ObjectModel;

namespace Microsoft.SharePoint.Workflow;

internal abstract class SPWorkflowEngine
{
	public abstract string Id { get; }

	public abstract bool IsGlobal { get; }

	public abstract bool IsReentrant { get; }

	internal abstract bool RunWorkflow(SPWorkflowHostService host, SPWorkflow workflow, Collection<SPWorkflowEvent> events, TimeSpan timeOut);

	internal abstract SPWorkflow CreateWorkflow(object context, SPWorkflowAssociation assoc, SPWorkflowEvent startEvent, bool bCreateOnly);
}
