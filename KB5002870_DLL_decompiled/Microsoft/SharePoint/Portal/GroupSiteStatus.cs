using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Portal;

[ClientCallableType(ServerTypeId = "{3FE6E002-D9EB-4BA8-9C35-38EE26A7CF34}", ValueObject = true)]
public enum GroupSiteStatus
{
	NotFound,
	Provisioning,
	Ready,
	Error
}
