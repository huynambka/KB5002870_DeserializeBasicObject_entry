using System;

namespace Microsoft.Office.Audit.Schema.SLAPI.SharePoint
{
	// Token: 0x02000297 RID: 663
	internal enum SPAuditPolicy
	{
		// Token: 0x0400164C RID: 5708
		None,
		// Token: 0x0400164D RID: 5709
		ExternalSharing,
		// Token: 0x0400164E RID: 5710
		ShareWithExistingGuestsOnly,
		// Token: 0x0400164F RID: 5711
		ShareWithGuests,
		// Token: 0x04001650 RID: 5712
		ShareUsingAnonymousLinks,
		// Token: 0x04001651 RID: 5713
		RequireAnonymousLinksExpireInDays,
		// Token: 0x04001652 RID: 5714
		RequireAcceptingAccountMatchInvitedAccount,
		// Token: 0x04001653 RID: 5715
		SharingDomainRestrictionMode,
		// Token: 0x04001654 RID: 5716
		AllowDomainList,
		// Token: 0x04001655 RID: 5717
		DenyDomainList,
		// Token: 0x04001656 RID: 5718
		BccSharingInvitations,
		// Token: 0x04001657 RID: 5719
		BccSharingInvitationsList,
		// Token: 0x04001658 RID: 5720
		DefaultShareLinkType,
		// Token: 0x04001659 RID: 5721
		FileAnonymousLinkPermission,
		// Token: 0x0400165A RID: 5722
		FolderAnonymousLinkPermission,
		// Token: 0x0400165B RID: 5723
		OwnerNotificationReshare,
		// Token: 0x0400165C RID: 5724
		OwnerNotificationAccept,
		// Token: 0x0400165D RID: 5725
		WhoCanShareAllowList,
		// Token: 0x0400165E RID: 5726
		PreventExternalUsersFromResharing,
		// Token: 0x0400165F RID: 5727
		OwnerNotificationAnonymous,
		// Token: 0x04001660 RID: 5728
		GenerateMobileFriendlyUrls,
		// Token: 0x04001661 RID: 5729
		IPAddressEnforcement,
		// Token: 0x04001662 RID: 5730
		IPAddressAllowList,
		// Token: 0x04001663 RID: 5731
		IdleSessionSignOutForUnmanagedDevices,
		// Token: 0x04001664 RID: 5732
		BlockDownloadOfViewableFilesOnUnmanagedDevices,
		// Token: 0x04001665 RID: 5733
		BlockDownloadOfAllFilesOnUnmanagedDevices,
		// Token: 0x04001666 RID: 5734
		GuestSharingGroupAllowList,
		// Token: 0x04001667 RID: 5735
		CreateSiteWithUnifiedGroup,
		// Token: 0x04001668 RID: 5736
		AllowSiteOwnerstoCreateGroupsForExistingSites,
		// Token: 0x04001669 RID: 5737
		LegacyAuthProtocolsEnabled,
		// Token: 0x0400166A RID: 5738
		EmailAttestationEnabled,
		// Token: 0x0400166B RID: 5739
		EmailAttestationTimePeriod,
		// Token: 0x0400166C RID: 5740
		DefaultLinkPermission,
		// Token: 0x0400166D RID: 5741
		AllowGuestUserSignIn,
		// Token: 0x0400166E RID: 5742
		ShowPeoplePickerSuggestionsForGuestUsers,
		// Token: 0x0400166F RID: 5743
		BlockAccessOnUnmanagedDevices,
		// Token: 0x04001670 RID: 5744
		AllowLimitedAccessOnUnmanagedDevices,
		// Token: 0x04001671 RID: 5745
		SPOBlockAccessPolicy,
		// Token: 0x04001672 RID: 5746
		SPOBlockAccessFromAppPolicy,
		// Token: 0x04001673 RID: 5747
		SPOUseAppEnforcedRestrictionPolicy,
		// Token: 0x04001674 RID: 5748
		ViewOnlyForBlockDownloadPolicy,
		// Token: 0x04001675 RID: 5749
		EmailAuthGuestsDisabledPolicy,
		// Token: 0x04001676 RID: 5750
		ApplyAppEnforcedRestrictionsToAdHocRecipients,
		// Token: 0x04001677 RID: 5751
		AllowedSecurityGroupsForODBList,
		// Token: 0x04001678 RID: 5752
		LimitedAccessBlockClientSidePreviewers
	}
}
