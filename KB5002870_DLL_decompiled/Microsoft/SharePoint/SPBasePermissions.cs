using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[Flags]
[SubsetCallableTreatAsExternalType]
public enum SPBasePermissions : ulong
{
	EmptyMask = 0uL,
	ViewListItems = 1uL,
	AddListItems = 2uL,
	EditListItems = 4uL,
	DeleteListItems = 8uL,
	ApproveItems = 0x10uL,
	OpenItems = 0x20uL,
	ViewVersions = 0x40uL,
	DeleteVersions = 0x80uL,
	CancelCheckout = 0x100uL,
	ManagePersonalViews = 0x200uL,
	ManageLists = 0x800uL,
	ViewFormPages = 0x1000uL,
	AnonymousSearchAccessList = 0x2000uL,
	ReviewListItems = 0x4000uL,
	Open = 0x10000uL,
	ViewPages = 0x20000uL,
	AddAndCustomizePages = 0x40000uL,
	ApplyThemeAndBorder = 0x80000uL,
	ApplyStyleSheets = 0x100000uL,
	ViewUsageData = 0x200000uL,
	CreateSSCSite = 0x400000uL,
	ManageSubwebs = 0x800000uL,
	CreateGroups = 0x1000000uL,
	ManagePermissions = 0x2000000uL,
	BrowseDirectories = 0x4000000uL,
	BrowseUserInfo = 0x8000000uL,
	AddDelPrivateWebParts = 0x10000000uL,
	UpdatePersonalWebParts = 0x20000000uL,
	ManageWeb = 0x40000000uL,
	AnonymousSearchAccessWebLists = 0x80000000uL,
	UseClientIntegration = 0x1000000000uL,
	UseRemoteAPIs = 0x2000000000uL,
	ManageAlerts = 0x4000000000uL,
	CreateAlerts = 0x8000000000uL,
	EditMyUserInfo = 0x10000000000uL,
	ViewItemsRequiresOpen = 0x1000000000000uL,
	EnumeratePermissions = 0x4000000000000000uL,
	FullMask = 0x7FFFFFFFFFFFFFFFuL
}
