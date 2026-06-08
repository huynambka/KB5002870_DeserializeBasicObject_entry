using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing;

[ClientCallableType(ServerTypeId = "D9A4EE1F-AEDD-4F8C-8A9E-EE421E32C162")]
internal enum SharingDomainRestrictionMode
{
	None,
	AllowList,
	BlockList
}
