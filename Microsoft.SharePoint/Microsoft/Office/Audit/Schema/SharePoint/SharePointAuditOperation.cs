using System;

namespace Microsoft.Office.Audit.Schema.SharePoint
{
	// Token: 0x02000305 RID: 773
	public enum SharePointAuditOperation
	{
		// Token: 0x0400196C RID: 6508
		AccessDelegationOnMySiteCleaneupEnabledSet,
		// Token: 0x0400196D RID: 6509
		AccessInvitationAccepted,
		// Token: 0x0400196E RID: 6510
		AccessInvitationCreated,
		// Token: 0x0400196F RID: 6511
		AccessInvitationExpired,
		// Token: 0x04001970 RID: 6512
		AccessInvitationRevoked,
		// Token: 0x04001971 RID: 6513
		AccessInvitationUpdated,
		// Token: 0x04001972 RID: 6514
		AccessRequestApproved,
		// Token: 0x04001973 RID: 6515
		AccessRequestCreated,
		// Token: 0x04001974 RID: 6516
		AccessRequestExpired,
		// Token: 0x04001975 RID: 6517
		AccessRequestRejected,
		// Token: 0x04001976 RID: 6518
		ActivationEnabled,
		// Token: 0x04001977 RID: 6519
		AdministratorAddedToTermStore,
		// Token: 0x04001978 RID: 6520
		AdministratorDeletedFromTermStore,
		// Token: 0x04001979 RID: 6521
		AllowGroupCreationSet,
		// Token: 0x0400197A RID: 6522
		AppCatalogCreated,
		// Token: 0x0400197B RID: 6523
		AuditPolicyRemoved,
		// Token: 0x0400197C RID: 6524
		AuditPolicyUpdate,
		// Token: 0x0400197D RID: 6525
		AzureStreamingEnabledSet,
		// Token: 0x0400197E RID: 6526
		CollaborationTypeModified,
		// Token: 0x0400197F RID: 6527
		CommentCreated,
		// Token: 0x04001980 RID: 6528
		CommentDeleted,
		// Token: 0x04001981 RID: 6529
		CreateSSOApplication,
		// Token: 0x04001982 RID: 6530
		CustomizeExemptUsers,
		// Token: 0x04001983 RID: 6531
		DefaultLanguageChangedInTermStore,
		// Token: 0x04001984 RID: 6532
		DeleteSSOApplication,
		// Token: 0x04001985 RID: 6533
		DocumentsResultsScopeSet,
		// Token: 0x04001986 RID: 6534
		ExemptUserAgentSet,
		// Token: 0x04001987 RID: 6535
		ExternalSharingSet,
		// Token: 0x04001988 RID: 6536
		FileCheckOutDiscarded,
		// Token: 0x04001989 RID: 6537
		FileCheckedIn,
		// Token: 0x0400198A RID: 6538
		FileCheckedOut,
		// Token: 0x0400198B RID: 6539
		FileCopied,
		// Token: 0x0400198C RID: 6540
		FileDeleted,
		// Token: 0x0400198D RID: 6541
		FileDownloaded,
		// Token: 0x0400198E RID: 6542
		[Obsolete]
		FileFetched,
		// Token: 0x0400198F RID: 6543
		FileModified,
		// Token: 0x04001990 RID: 6544
		FileMoved,
		// Token: 0x04001991 RID: 6545
		FileRenamed,
		// Token: 0x04001992 RID: 6546
		FileRestored,
		// Token: 0x04001993 RID: 6547
		FileUploaded,
		// Token: 0x04001994 RID: 6548
		[Obsolete]
		FileViewed,
		// Token: 0x04001995 RID: 6549
		GlobalExpSettingSet,
		// Token: 0x04001996 RID: 6550
		GroupAdded,
		// Token: 0x04001997 RID: 6551
		GroupRemoved,
		// Token: 0x04001998 RID: 6552
		GroupUpdated,
		// Token: 0x04001999 RID: 6553
		HostSiteSet,
		// Token: 0x0400199A RID: 6554
		IRMEnabledSet,
		// Token: 0x0400199B RID: 6555
		LanguageAddedToTermStore,
		// Token: 0x0400199C RID: 6556
		LanguageRemovedFromTermStore,
		// Token: 0x0400199D RID: 6557
		LegacyWorkflowEnabledSet,
		// Token: 0x0400199E RID: 6558
		MaxQuotaModified,
		// Token: 0x0400199F RID: 6559
		MaxResourceUsageModified,
		// Token: 0x040019A0 RID: 6560
		MigrateO14ActivitiesEnabledSet,
		// Token: 0x040019A1 RID: 6561
		MySiteMicroBlogEmailsEnabledSet,
		// Token: 0x040019A2 RID: 6562
		MySitePublicEnabledSet,
		// Token: 0x040019A3 RID: 6563
		NewsFeedEnabledSet,
		// Token: 0x040019A4 RID: 6564
		OfficeOnDemandSet,
		// Token: 0x040019A5 RID: 6565
		PeopleResultsScopeSet,
		// Token: 0x040019A6 RID: 6566
		PreviewModeEnabledSet,
		// Token: 0x040019A7 RID: 6567
		QuotaWarningEnabledModified,
		// Token: 0x040019A8 RID: 6568
		RenderingEnabled,
		// Token: 0x040019A9 RID: 6569
		ResourceWarningEnabledModified,
		// Token: 0x040019AA RID: 6570
		SSOGroupCredentialsSet,
		// Token: 0x040019AB RID: 6571
		SSOUserCredentialsSet,
		// Token: 0x040019AC RID: 6572
		SearchCenterUrlSet,
		// Token: 0x040019AD RID: 6573
		SecondaryMySiteOwnerSet,
		// Token: 0x040019AE RID: 6574
		SendToConnectionAdded,
		// Token: 0x040019AF RID: 6575
		SendToConnectionRemoved,
		// Token: 0x040019B0 RID: 6576
		SharedLinkCreated,
		// Token: 0x040019B1 RID: 6577
		SharedLinkDisabled,
		// Token: 0x040019B2 RID: 6578
		SharingRevoked,
		// Token: 0x040019B3 RID: 6579
		SharingSet,
		// Token: 0x040019B4 RID: 6580
		SiteAdminChangeRequest,
		// Token: 0x040019B5 RID: 6581
		SiteCollectionAdminAdded,
		// Token: 0x040019B6 RID: 6582
		SiteCollectionCreated,
		// Token: 0x040019B7 RID: 6583
		SitePermissionsModified,
		// Token: 0x040019B8 RID: 6584
		SiteRenamed,
		// Token: 0x040019B9 RID: 6585
		SyncGetChanges,
		// Token: 0x040019BA RID: 6586
		UpdateSSOApplication,
		// Token: 0x040019BB RID: 6587
		UserAddedToGroup,
		// Token: 0x040019BC RID: 6588
		UserRemovedFromGroup,
		// Token: 0x040019BD RID: 6589
		eDiscoveryHoldApplied,
		// Token: 0x040019BE RID: 6590
		eDiscoveryHoldRemoved,
		// Token: 0x040019BF RID: 6591
		eDiscoverySearchPerformed,
		// Token: 0x040019C0 RID: 6592
		UnmanagedSyncClientBlocked,
		// Token: 0x040019C1 RID: 6593
		ManagedSyncClientAllowed,
		// Token: 0x040019C2 RID: 6594
		FileSyncDownloadedFull,
		// Token: 0x040019C3 RID: 6595
		FileSyncUploadedFull,
		// Token: 0x040019C4 RID: 6596
		FileSyncDownloadedPartial,
		// Token: 0x040019C5 RID: 6597
		FileSyncUploadedPartial,
		// Token: 0x040019C6 RID: 6598
		ODBNextUXSettings,
		// Token: 0x040019C7 RID: 6599
		DisableSharingForNonOwners,
		// Token: 0x040019C8 RID: 6600
		WebMembersCanShareModified,
		// Token: 0x040019C9 RID: 6601
		WebRequestAccessModified,
		// Token: 0x040019CA RID: 6602
		WACTokenShared,
		// Token: 0x040019CB RID: 6603
		AccessRequestUpdated,
		// Token: 0x040019CC RID: 6604
		PermissionsModified,
		// Token: 0x040019CD RID: 6605
		AddedToGroup,
		// Token: 0x040019CE RID: 6606
		AddedToSiteCollection,
		// Token: 0x040019CF RID: 6607
		RemovedFromGroup,
		// Token: 0x040019D0 RID: 6608
		RemovedFromSiteCollection,
		// Token: 0x040019D1 RID: 6609
		SharingInvitationAccepted,
		// Token: 0x040019D2 RID: 6610
		SharingInvitationCreated,
		// Token: 0x040019D3 RID: 6611
		SharingInvitationExpired,
		// Token: 0x040019D4 RID: 6612
		SharingInvitationRevoked,
		// Token: 0x040019D5 RID: 6613
		SharingInvitationUpdated,
		// Token: 0x040019D6 RID: 6614
		VideoRequested,
		// Token: 0x040019D7 RID: 6615
		FileAccessed,
		// Token: 0x040019D8 RID: 6616
		FilePreviewed,
		// Token: 0x040019D9 RID: 6617
		SPListNextUXSettings,
		// Token: 0x040019DA RID: 6618
		SharingPolicyChanged,
		// Token: 0x040019DB RID: 6619
		AnonymousLinkCreated,
		// Token: 0x040019DC RID: 6620
		AnonymousLinkUsed,
		// Token: 0x040019DD RID: 6621
		AnonymousLinkRemoved,
		// Token: 0x040019DE RID: 6622
		AnonymousLinkInvalid,
		// Token: 0x040019DF RID: 6623
		CompanyLinkCreated,
		// Token: 0x040019E0 RID: 6624
		CompanyLinkUsed,
		// Token: 0x040019E1 RID: 6625
		CompanyLinkRemoved,
		// Token: 0x040019E2 RID: 6626
		CompanyLinkInvalid,
		// Token: 0x040019E3 RID: 6627
		AnonymousLinkUpdated,
		// Token: 0x040019E4 RID: 6628
		RemovedFromSharedWithMe,
		// Token: 0x040019E5 RID: 6629
		ODBSyncButtonModeChanged,
		// Token: 0x040019E6 RID: 6630
		SiteCollectionAdminRemoved,
		// Token: 0x040019E7 RID: 6631
		ComplianceSettingChanged,
		// Token: 0x040019E8 RID: 6632
		SiteCreated,
		// Token: 0x040019E9 RID: 6633
		SiteDeleted,
		// Token: 0x040019EA RID: 6634
		FolderCopied,
		// Token: 0x040019EB RID: 6635
		FolderDeleted,
		// Token: 0x040019EC RID: 6636
		FolderModified,
		// Token: 0x040019ED RID: 6637
		FolderMoved,
		// Token: 0x040019EE RID: 6638
		FolderRenamed,
		// Token: 0x040019EF RID: 6639
		FolderRestored,
		// Token: 0x040019F0 RID: 6640
		FolderCreated,
		// Token: 0x040019F1 RID: 6641
		UPCustomPropertyImportCompleted,
		// Token: 0x040019F2 RID: 6642
		PageViewed,
		// Token: 0x040019F3 RID: 6643
		SearchQueryPerformed,
		// Token: 0x040019F4 RID: 6644
		SearchResultReturned,
		// Token: 0x040019F5 RID: 6645
		TeamSiteSyncButtonModeChanged,
		// Token: 0x040019F6 RID: 6646
		FileDeletedFirstStageRecycleBin,
		// Token: 0x040019F7 RID: 6647
		FileDeletedSecondStageRecycleBin,
		// Token: 0x040019F8 RID: 6648
		FolderDeletedFirstStageRecycleBin,
		// Token: 0x040019F9 RID: 6649
		FolderDeletedSecondStageRecycleBin,
		// Token: 0x040019FA RID: 6650
		SharingInvitationBlocked,
		// Token: 0x040019FB RID: 6651
		CommentAdded,
		// Token: 0x040019FC RID: 6652
		ApproveForDelete,
		// Token: 0x040019FD RID: 6653
		ExtendRetention,
		// Token: 0x040019FE RID: 6654
		NewSubsiteInModernSetting,
		// Token: 0x040019FF RID: 6655
		DeviceAccessPolicyChanged,
		// Token: 0x04001A00 RID: 6656
		NetworkAccessPolicyChanged,
		// Token: 0x04001A01 RID: 6657
		PermissionLevelAdded,
		// Token: 0x04001A02 RID: 6658
		PermissionLevelRemoved,
		// Token: 0x04001A03 RID: 6659
		PermissionLevelModified,
		// Token: 0x04001A04 RID: 6660
		DisableGroupify,
		// Token: 0x04001A05 RID: 6661
		NewsPageViewSignaled,
		// Token: 0x04001A06 RID: 6662
		SharingInheritanceReset,
		// Token: 0x04001A07 RID: 6663
		SharingInheritanceBroken,
		// Token: 0x04001A08 RID: 6664
		PermissionLevelInheritanceBroken,
		// Token: 0x04001A09 RID: 6665
		FileVersionDeleted,
		// Token: 0x04001A0A RID: 6666
		FileVersionsAllMinorsDeleted,
		// Token: 0x04001A0B RID: 6667
		FileVersionsAllDeleted,
		// Token: 0x04001A0C RID: 6668
		FileVersionRecycled,
		// Token: 0x04001A0D RID: 6669
		FileVersionsAllMinorsRecycled,
		// Token: 0x04001A0E RID: 6670
		FileVersionsAllRecycled,
		// Token: 0x04001A0F RID: 6671
		GroupSettingChanged,
		// Token: 0x04001A10 RID: 6672
		FileAccessedExtended,
		// Token: 0x04001A11 RID: 6673
		FileModifiedExtended,
		// Token: 0x04001A12 RID: 6674
		PageViewedExtended,
		// Token: 0x04001A13 RID: 6675
		ApprovedOperatorAction,
		// Token: 0x04001A14 RID: 6676
		ClientViewSignaled,
		// Token: 0x04001A15 RID: 6677
		FileMalwareDetected,
		// Token: 0x04001A16 RID: 6678
		FileMalwareCleaned,
		// Token: 0x04001A17 RID: 6679
		FileMalwareDeleted,
		// Token: 0x04001A18 RID: 6680
		FileMalwareInfectionStateReverted,
		// Token: 0x04001A19 RID: 6681
		SiteGeoMoveScheduled,
		// Token: 0x04001A1A RID: 6682
		SiteGeoMoveCancelled,
		// Token: 0x04001A1B RID: 6683
		SiteGeoMoveCompleted,
		// Token: 0x04001A1C RID: 6684
		GeoQuotaAllocated,
		// Token: 0x04001A1D RID: 6685
		GeoAdminAdded,
		// Token: 0x04001A1E RID: 6686
		GeoAdminDeleted,
		// Token: 0x04001A1F RID: 6687
		RecordDelete,
		// Token: 0x04001A20 RID: 6688
		AllowedDataLocationAdded,
		// Token: 0x04001A21 RID: 6689
		AllowedDataLocationDeleted,
		// Token: 0x04001A22 RID: 6690
		SecureLinkCreated,
		// Token: 0x04001A23 RID: 6691
		SecureLinkDeleted,
		// Token: 0x04001A24 RID: 6692
		AddedToSecureLink,
		// Token: 0x04001A25 RID: 6693
		RemovedFromSecureLink,
		// Token: 0x04001A26 RID: 6694
		ActivitySignaledFromClient,
		// Token: 0x04001A27 RID: 6695
		SecureLinkUsed,
		// Token: 0x04001A28 RID: 6696
		ActivitySignaled,
		// Token: 0x04001A29 RID: 6697
		ListCreated,
		// Token: 0x04001A2A RID: 6698
		ListViewed,
		// Token: 0x04001A2B RID: 6699
		ListUpdated,
		// Token: 0x04001A2C RID: 6700
		ListDeleted,
		// Token: 0x04001A2D RID: 6701
		ItemSocialActivityAdded,
		// Token: 0x04001A2E RID: 6702
		ConnectedSiteSettingModified,
		// Token: 0x04001A2F RID: 6703
		CustomFieldOrLookupTableCreated,
		// Token: 0x04001A30 RID: 6704
		CustomFieldOrLookupTableDeleted,
		// Token: 0x04001A31 RID: 6705
		CustomFieldOrLookupTableModified,
		// Token: 0x04001A32 RID: 6706
		DelegateModified,
		// Token: 0x04001A33 RID: 6707
		DelegateRemoved,
		// Token: 0x04001A34 RID: 6708
		EngagementAccepted,
		// Token: 0x04001A35 RID: 6709
		EngagementModified,
		// Token: 0x04001A36 RID: 6710
		EngagementRejected,
		// Token: 0x04001A37 RID: 6711
		EnterpriseCalendarModified,
		// Token: 0x04001A38 RID: 6712
		EntityDeleted,
		// Token: 0x04001A39 RID: 6713
		EntityExported,
		// Token: 0x04001A3A RID: 6714
		EntityForceCheckedIn,
		// Token: 0x04001A3B RID: 6715
		LookAndFeelModified,
		// Token: 0x04001A3C RID: 6716
		PermissionSyncSettingModified,
		// Token: 0x04001A3D RID: 6717
		PermissionTemplateModified,
		// Token: 0x04001A3E RID: 6718
		PortfolioDataAccessed,
		// Token: 0x04001A3F RID: 6719
		PortfolioDataModified,
		// Token: 0x04001A40 RID: 6720
		ProjectAccessed,
		// Token: 0x04001A41 RID: 6721
		ProjectCheckedIn,
		// Token: 0x04001A42 RID: 6722
		ProjectCheckedOut,
		// Token: 0x04001A43 RID: 6723
		ProjectCreated,
		// Token: 0x04001A44 RID: 6724
		ProjectDeleted,
		// Token: 0x04001A45 RID: 6725
		ProjectForceCheckedIn,
		// Token: 0x04001A46 RID: 6726
		ProjectModified,
		// Token: 0x04001A47 RID: 6727
		ProjectPublished,
		// Token: 0x04001A48 RID: 6728
		ProjectWorkflowRestarted,
		// Token: 0x04001A49 RID: 6729
		PWASettingsAccessed,
		// Token: 0x04001A4A RID: 6730
		PWASettingsModified,
		// Token: 0x04001A4B RID: 6731
		QueueJobStateModified,
		// Token: 0x04001A4C RID: 6732
		ReportingAccessed,
		// Token: 0x04001A4D RID: 6733
		ReportingSettingModified,
		// Token: 0x04001A4E RID: 6734
		ResourceAccessed,
		// Token: 0x04001A4F RID: 6735
		ResourceCheckedIn,
		// Token: 0x04001A50 RID: 6736
		ResourceCheckedOut,
		// Token: 0x04001A51 RID: 6737
		ResourceCreated,
		// Token: 0x04001A52 RID: 6738
		ResourceDeleted,
		// Token: 0x04001A53 RID: 6739
		ResourceForceCheckedIn,
		// Token: 0x04001A54 RID: 6740
		ResourceModified,
		// Token: 0x04001A55 RID: 6741
		ResourceRedacted,
		// Token: 0x04001A56 RID: 6742
		ResourcePlanCheckedInOrOut,
		// Token: 0x04001A57 RID: 6743
		ResourcePlanPublished,
		// Token: 0x04001A58 RID: 6744
		ResourcePlanModified,
		// Token: 0x04001A59 RID: 6745
		SecurityCategoryModified,
		// Token: 0x04001A5A RID: 6746
		SecurityGroupModified,
		// Token: 0x04001A5B RID: 6747
		StatusReportModified,
		// Token: 0x04001A5C RID: 6748
		TaskStatusAccessed,
		// Token: 0x04001A5D RID: 6749
		TaskStatusApproved,
		// Token: 0x04001A5E RID: 6750
		TaskStatusRejected,
		// Token: 0x04001A5F RID: 6751
		TaskStatusSaved,
		// Token: 0x04001A60 RID: 6752
		TaskStatusSubmitted,
		// Token: 0x04001A61 RID: 6753
		TimesheetAccessed,
		// Token: 0x04001A62 RID: 6754
		TimesheetApproved,
		// Token: 0x04001A63 RID: 6755
		TimesheetDeleted,
		// Token: 0x04001A64 RID: 6756
		TimesheetRejected,
		// Token: 0x04001A65 RID: 6757
		TimesheetSaved,
		// Token: 0x04001A66 RID: 6758
		TimesheetSubmitted,
		// Token: 0x04001A67 RID: 6759
		UserPermissionModified,
		// Token: 0x04001A68 RID: 6760
		WorkflowModified,
		// Token: 0x04001A69 RID: 6761
		UserAtMentioned
	}
}
