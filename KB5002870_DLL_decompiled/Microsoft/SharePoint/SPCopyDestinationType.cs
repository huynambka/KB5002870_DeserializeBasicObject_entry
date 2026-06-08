using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[SubsetCallableType]
public enum SPCopyDestinationType
{
	None,
	Update,
	NoUpdate,
	Ignore
}
