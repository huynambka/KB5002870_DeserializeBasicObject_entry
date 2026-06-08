using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Workflow;

[SubsetCallableType]
public enum SPWorkflowRunOptions
{
	Synchronous = 1,
	SynchronousAllowPostpone = 3,
	Asynchronous = 6
}
