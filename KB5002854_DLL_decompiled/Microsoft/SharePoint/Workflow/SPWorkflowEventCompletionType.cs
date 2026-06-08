using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Workflow;

[SubsetCallableType]
public enum SPWorkflowEventCompletionType
{
	NotApplicable = -1,
	Completed,
	FailedOnStart,
	Errored,
	ExternallyTerminated,
	InternallyTerminated
}
