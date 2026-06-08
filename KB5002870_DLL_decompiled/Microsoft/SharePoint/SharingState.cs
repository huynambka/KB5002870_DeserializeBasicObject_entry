using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType]
public enum SharingState
{
	Unspecified,
	On,
	Off
}
