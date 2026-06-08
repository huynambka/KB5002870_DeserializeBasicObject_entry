using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Workflow;

[SubsetCallableType]
public enum SPWorkflowAssignedToFilter
{
	None,
	CurrentUserAndGroups
}
