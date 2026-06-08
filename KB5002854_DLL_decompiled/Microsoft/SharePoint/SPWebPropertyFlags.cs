using System;

namespace Microsoft.SharePoint;

[Flags]
internal enum SPWebPropertyFlags
{
	PresenceEnabled = 1,
	EnhPresenceEnabled = 2,
	WebViewDisabled = 4,
	SyndicationDisabled = 8,
	WebFeedDisabled = 0x10,
	QuickLaunchEnabled = 0x20,
	TreeViewEnabled = 0x40,
	ParserDisabled = 0x80,
	Unprovisioned = 0x100,
	CacheAllSchema = 0x200,
	HasFGP = 0x400,
	ASPXPageIndexAlways = 0x800,
	ASPXPageIndexNever = 0x1000,
	WebTranLocked = 0x2000,
	CheckForTranLock = 0x4000,
	UIVersionConfigurationEnabled = 0x8000,
	HasWebScopedUserCustomActions = 0x10000,
	HasListScopedUserCustomActions = 0x20000,
	NeedToRunFirstBrowseUpgradeActions = 0x40000,
	ExcludeFromOfflineClient = 0x80000,
	EnableMinimalDownload = 0x100000,
	Unused3 = 0x200000,
	HideSiteContentsLink = 0x400000,
	Unused2 = 0x800000,
	MembersCanShare = 0x1000000,
	IsLockedForAppUpgrade = 0x2000000,
	ContainsConfidentialInfo = 0x4000000,
	DisableAppViews = 0x8000000,
	DisableFlows = 0x10000000,
	CommentsOnSitePagesDisabled = 0x20000000,
	UseAccessRequestDefault = 0x40000000,
	InvalidFlags = -1
}
