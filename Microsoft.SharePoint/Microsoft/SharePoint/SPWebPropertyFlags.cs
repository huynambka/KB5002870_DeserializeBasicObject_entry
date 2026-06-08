using System;

namespace Microsoft.SharePoint
{
	// Token: 0x02001703 RID: 5891
	[Flags]
	internal enum SPWebPropertyFlags
	{
		// Token: 0x04009646 RID: 38470
		PresenceEnabled = 1,
		// Token: 0x04009647 RID: 38471
		EnhPresenceEnabled = 2,
		// Token: 0x04009648 RID: 38472
		WebViewDisabled = 4,
		// Token: 0x04009649 RID: 38473
		SyndicationDisabled = 8,
		// Token: 0x0400964A RID: 38474
		WebFeedDisabled = 16,
		// Token: 0x0400964B RID: 38475
		QuickLaunchEnabled = 32,
		// Token: 0x0400964C RID: 38476
		TreeViewEnabled = 64,
		// Token: 0x0400964D RID: 38477
		ParserDisabled = 128,
		// Token: 0x0400964E RID: 38478
		Unprovisioned = 256,
		// Token: 0x0400964F RID: 38479
		CacheAllSchema = 512,
		// Token: 0x04009650 RID: 38480
		HasFGP = 1024,
		// Token: 0x04009651 RID: 38481
		ASPXPageIndexAlways = 2048,
		// Token: 0x04009652 RID: 38482
		ASPXPageIndexNever = 4096,
		// Token: 0x04009653 RID: 38483
		WebTranLocked = 8192,
		// Token: 0x04009654 RID: 38484
		CheckForTranLock = 16384,
		// Token: 0x04009655 RID: 38485
		UIVersionConfigurationEnabled = 32768,
		// Token: 0x04009656 RID: 38486
		HasWebScopedUserCustomActions = 65536,
		// Token: 0x04009657 RID: 38487
		HasListScopedUserCustomActions = 131072,
		// Token: 0x04009658 RID: 38488
		NeedToRunFirstBrowseUpgradeActions = 262144,
		// Token: 0x04009659 RID: 38489
		ExcludeFromOfflineClient = 524288,
		// Token: 0x0400965A RID: 38490
		EnableMinimalDownload = 1048576,
		// Token: 0x0400965B RID: 38491
		Unused3 = 2097152,
		// Token: 0x0400965C RID: 38492
		HideSiteContentsLink = 4194304,
		// Token: 0x0400965D RID: 38493
		Unused2 = 8388608,
		// Token: 0x0400965E RID: 38494
		MembersCanShare = 16777216,
		// Token: 0x0400965F RID: 38495
		IsLockedForAppUpgrade = 33554432,
		// Token: 0x04009660 RID: 38496
		ContainsConfidentialInfo = 67108864,
		// Token: 0x04009661 RID: 38497
		DisableAppViews = 134217728,
		// Token: 0x04009662 RID: 38498
		DisableFlows = 268435456,
		// Token: 0x04009663 RID: 38499
		CommentsOnSitePagesDisabled = 536870912,
		// Token: 0x04009664 RID: 38500
		UseAccessRequestDefault = 1073741824,
		// Token: 0x04009665 RID: 38501
		InvalidFlags = -1
	}
}
