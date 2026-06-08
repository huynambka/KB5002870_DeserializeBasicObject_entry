using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[SubsetCallableType]
public enum SPUserSolutionStatus
{
	Deactivated,
	Activated,
	Disabled,
	Installing
}
