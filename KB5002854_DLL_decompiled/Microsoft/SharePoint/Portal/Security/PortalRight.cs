using System;

namespace Microsoft.SharePoint.Portal.Security;

[Flags]
[Obsolete("This enum is obsolete.")]
public enum PortalRight : uint
{
	EmptyMask = 0u,
	ManageSubscriptions = 0x400000u,
	UseSubscriptions = 0x20000u,
	ManagePeople = 0x10000u,
	ManageAudiences = 0x40000u,
	CreatePersonalSite = 0x80000u,
	ManageSearchIndexing = 0x100000u,
	UseSearch = 0x200000u,
	ManageSite = 0x800000u,
	CreateSSCSite = 0x1000000u,
	BrowseUserInfo = 0x2000000u,
	AllSiteRights = 0x3C20000u,
	ViewArea = 1u,
	AddListItems = 2u,
	EditListItems = 4u,
	DeleteListItems = 8u,
	CancelCheckout = 0x10u,
	ManagePersonalViews = 0x20u,
	ViewPages = 0x40u,
	AddAndCustomizePages = 0x80u,
	ApplyStyleSheets = 0x100u,
	BrowseDirectories = 0x200u,
	AddDelPrivateWebParts = 0x400u,
	UpdatePersonalWebParts = 0x800u,
	CreateCategory = 0x1000u,
	ManageCategory = 0x2000u,
	ManageCategorySecurity = 0x4000u,
	AllCategoryRights = 0x7FFFu
}
