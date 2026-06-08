using System;

namespace Microsoft.SharePoint;

[Flags]
[Obsolete("Use SPBasePermissions instead")]
public enum SPRights
{
	EmptyMask = 0,
	ViewListItems = 1,
	AddListItems = 2,
	EditListItems = 4,
	DeleteListItems = 8,
	CancelCheckout = 0x100,
	ManagePersonalViews = 0x200,
	ManageListPermissions = 0x400,
	ManageLists = 0x800,
	AnonymousSearchAccessList = 0x2000,
	AnonymousSearchAccessWebLists = 0x4000,
	OpenWeb = 0x10000,
	ViewPages = 0x20000,
	AddAndCustomizePages = 0x40000,
	ApplyThemeAndBorder = 0x80000,
	ApplyStyleSheets = 0x100000,
	ViewUsageData = 0x200000,
	CreateSSCSite = 0x400000,
	ManageSubwebs = 0x800000,
	CreatePersonalGroups = 0x1000000,
	ManageRoles = 0x2000000,
	BrowseDirectories = 0x4000000,
	BrowseUserInfo = 0x8000000,
	AddDelPrivateWebParts = 0x10000000,
	UpdatePersonalWebParts = 0x20000000,
	ManageWeb = 0x40000000,
	FullMask = -1
}
