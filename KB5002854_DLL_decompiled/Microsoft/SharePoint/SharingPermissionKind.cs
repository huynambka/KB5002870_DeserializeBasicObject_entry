using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(IsBeta = true)]
internal enum SharingPermissionKind
{
	Group,
	Role
}
