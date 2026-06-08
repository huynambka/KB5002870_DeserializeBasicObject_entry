using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType]
public enum SharingLinkKind
{
	Uninitialized,
	Direct,
	OrganizationView,
	OrganizationEdit,
	AnonymousView,
	AnonymousEdit,
	Flexible
}
