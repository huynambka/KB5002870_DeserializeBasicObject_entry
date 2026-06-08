using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Workflow;

[SubsetCallableType]
public enum SPWorkflowPostponedEventType
{
	None,
	Start,
	Load
}
