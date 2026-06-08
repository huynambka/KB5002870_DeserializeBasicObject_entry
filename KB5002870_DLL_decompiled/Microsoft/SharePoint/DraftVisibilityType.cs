using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType]
[SubsetCallableType]
public enum DraftVisibilityType
{
	Reader,
	Author,
	Approver
}
