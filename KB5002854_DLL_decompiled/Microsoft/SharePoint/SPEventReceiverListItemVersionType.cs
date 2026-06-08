using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[SubsetCallableType]
public enum SPEventReceiverListItemVersionType
{
	InvalidVersion,
	SpecificVersion,
	AllMinorVersions,
	AllVersions
}
