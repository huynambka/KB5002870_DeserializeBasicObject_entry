using System;

namespace Microsoft.SharePoint.Portal.Security;

[Flags]
internal enum ESPSSiteRight : uint
{
	eEmptyMask = 0u,
	eManagePeople = 1u,
	eUseSubscriptions = 2u,
	eManageAudiences = 4u,
	eCreatePersonalSite = 8u,
	eManageSearchIndexing = 0x10u,
	eUseSearch = 0x20u,
	eManageSubscriptions = 0x40u,
	eManageSite = 0x80u,
	eCreateSSCSite = 0x100u,
	eBrowseUserInfo = 0x200u
}
