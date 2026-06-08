using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[SubsetCallableType]
public enum SPModerationStatusType
{
	Approved,
	Denied,
	Pending,
	Draft,
	Scheduled
}
