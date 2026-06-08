using System;

namespace Microsoft.SharePoint.Portal.Security;

[Flags]
internal enum stsRight
{
	eSTSEmptyMask = 0,
	eSTSViewListItems = 1,
	eSTSInsertListItems = 2,
	eSTSEditListItems = 4,
	eSTSDeleteListItems = 8,
	eSTSCancelCheckOut = 0x100,
	eSTSManagePersonalViews = 0x200,
	eSTSManageLists = 0x800,
	eSTSOpenWeb = 0x10000,
	eSTSViewPages = 0x20000,
	eSTSWriteWebPages = 0x40000,
	eSTSLinkStyleSheet = 0x100000,
	eSTSViewUsageData = 0x200000,
	eSTSBrowseDirectories = 0x4000000,
	eSTSAddDelPersonalWebParts = 0x10000000,
	eSTSUpdatePersonalWebParst = 0x20000000,
	eSTSManageSubWebs = 0x800000,
	eSTSCreateSSCSite = 0x400000,
	eSTSManageRole = 0x2000000,
	eSTSBrowseUserInfo = 0x8000000,
	eSTSManageListPermissions = 0x400,
	eSTSAllPrivilege = -1
}
