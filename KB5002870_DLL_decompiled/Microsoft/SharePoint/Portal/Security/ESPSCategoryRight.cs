using System;

namespace Microsoft.SharePoint.Portal.Security;

[Flags]
internal enum ESPSCategoryRight : uint
{
	eViewArea = 1u,
	eAddListItems = 2u,
	eEditListItems = 4u,
	eDeleteListItems = 8u,
	eCancelCheckout = 0x10u,
	eManagePersonalViews = 0x20u,
	eViewPages = 0x40u,
	eWriteWebPages = 0x80u,
	eLinkStyleSheet = 0x100u,
	eBrowseDirectories = 0x200u,
	eAddDelPersonalWebParts = 0x400u,
	eUpdatePersonalWebParts = 0x800u,
	eCreateCategory = 0x1000u,
	eManageCategory = 0x2000u,
	eManageCategorySecurity = 0x4000u,
	eAllCategoryRights = 0x7FFFu
}
