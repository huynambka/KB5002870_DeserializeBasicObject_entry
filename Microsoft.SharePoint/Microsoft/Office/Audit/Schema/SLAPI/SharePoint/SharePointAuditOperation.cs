using System;

namespace Microsoft.Office.Audit.Schema.SLAPI.SharePoint
{
	// Token: 0x0200032C RID: 812
	public enum SharePointAuditOperation
	{
		// Token: 0x04001B70 RID: 7024
		AccessDelegationOnMySiteCleaneupEnabledSet,
		// Token: 0x04001B71 RID: 7025
		AccessInvitationAccepted,
		// Token: 0x04001B72 RID: 7026
		AccessInvitationCreated,
		// Token: 0x04001B73 RID: 7027
		AccessInvitationExpired,
		// Token: 0x04001B74 RID: 7028
		AccessInvitationRevoked,
		// Token: 0x04001B75 RID: 7029
		AccessInvitationUpdated,
		// Token: 0x04001B76 RID: 7030
		AccessRequestApproved,
		// Token: 0x04001B77 RID: 7031
		AccessRequestCreated,
		// Token: 0x04001B78 RID: 7032
		AccessRequestExpired,
		// Token: 0x04001B79 RID: 7033
		AccessRequestRejected,
		// Token: 0x04001B7A RID: 7034
		ActivationEnabled,
		// Token: 0x04001B7B RID: 7035
		AdministratorAddedToTermStore,
		// Token: 0x04001B7C RID: 7036
		AdministratorDeletedFromTermStore,
		// Token: 0x04001B7D RID: 7037
		AllowGroupCreationSet,
		// Token: 0x04001B7E RID: 7038
		AppCatalogCreated,
		// Token: 0x04001B7F RID: 7039
		AuditPolicyRemoved,
		// Token: 0x04001B80 RID: 7040
		AuditPolicyUpdate,
		// Token: 0x04001B81 RID: 7041
		AzureStreamingEnabledSet,
		// Token: 0x04001B82 RID: 7042
		CollaborationTypeModified,
		// Token: 0x04001B83 RID: 7043
		CommentCreated,
		// Token: 0x04001B84 RID: 7044
		CommentDeleted,
		// Token: 0x04001B85 RID: 7045
		CreateSSOApplication,
		// Token: 0x04001B86 RID: 7046
		CustomizeExemptUsers,
		// Token: 0x04001B87 RID: 7047
		DefaultLanguageChangedInTermStore,
		// Token: 0x04001B88 RID: 7048
		DeleteSSOApplication,
		// Token: 0x04001B89 RID: 7049
		DocumentsResultsScopeSet,
		// Token: 0x04001B8A RID: 7050
		ExemptUserAgentSet,
		// Token: 0x04001B8B RID: 7051
		ExternalSharingSet,
		// Token: 0x04001B8C RID: 7052
		FileCheckOutDiscarded,
		// Token: 0x04001B8D RID: 7053
		FileCheckedIn,
		// Token: 0x04001B8E RID: 7054
		FileCheckedOut,
		// Token: 0x04001B8F RID: 7055
		FileCopied,
		// Token: 0x04001B90 RID: 7056
		FileDeleted,
		// Token: 0x04001B91 RID: 7057
		FileDownloaded,
		// Token: 0x04001B92 RID: 7058
		[Obsolete]
		FileFetched,
		// Token: 0x04001B93 RID: 7059
		FileModified,
		// Token: 0x04001B94 RID: 7060
		FileMoved,
		// Token: 0x04001B95 RID: 7061
		FileRenamed,
		// Token: 0x04001B96 RID: 7062
		FileRestored,
		// Token: 0x04001B97 RID: 7063
		FileUploaded,
		// Token: 0x04001B98 RID: 7064
		[Obsolete]
		FileViewed,
		// Token: 0x04001B99 RID: 7065
		GlobalExpSettingSet,
		// Token: 0x04001B9A RID: 7066
		GroupAdded,
		// Token: 0x04001B9B RID: 7067
		GroupRemoved,
		// Token: 0x04001B9C RID: 7068
		GroupUpdated,
		// Token: 0x04001B9D RID: 7069
		HostSiteSet,
		// Token: 0x04001B9E RID: 7070
		IRMEnabledSet,
		// Token: 0x04001B9F RID: 7071
		LanguageAddedToTermStore,
		// Token: 0x04001BA0 RID: 7072
		LanguageRemovedFromTermStore,
		// Token: 0x04001BA1 RID: 7073
		LegacyWorkflowEnabledSet,
		// Token: 0x04001BA2 RID: 7074
		MaxQuotaModified,
		// Token: 0x04001BA3 RID: 7075
		MaxResourceUsageModified,
		// Token: 0x04001BA4 RID: 7076
		MigrateO14ActivitiesEnabledSet,
		// Token: 0x04001BA5 RID: 7077
		MySiteMicroBlogEmailsEnabledSet,
		// Token: 0x04001BA6 RID: 7078
		MySitePublicEnabledSet,
		// Token: 0x04001BA7 RID: 7079
		NewsFeedEnabledSet,
		// Token: 0x04001BA8 RID: 7080
		OfficeOnDemandSet,
		// Token: 0x04001BA9 RID: 7081
		PeopleResultsScopeSet,
		// Token: 0x04001BAA RID: 7082
		PreviewModeEnabledSet,
		// Token: 0x04001BAB RID: 7083
		QuotaWarningEnabledModified,
		// Token: 0x04001BAC RID: 7084
		RenderingEnabled,
		// Token: 0x04001BAD RID: 7085
		ResourceWarningEnabledModified,
		// Token: 0x04001BAE RID: 7086
		SSOGroupCredentialsSet,
		// Token: 0x04001BAF RID: 7087
		SSOUserCredentialsSet,
		// Token: 0x04001BB0 RID: 7088
		SearchCenterUrlSet,
		// Token: 0x04001BB1 RID: 7089
		SecondaryMySiteOwnerSet,
		// Token: 0x04001BB2 RID: 7090
		SendToConnectionAdded,
		// Token: 0x04001BB3 RID: 7091
		SendToConnectionRemoved,
		// Token: 0x04001BB4 RID: 7092
		SharedLinkCreated,
		// Token: 0x04001BB5 RID: 7093
		SharedLinkDisabled,
		// Token: 0x04001BB6 RID: 7094
		SharingRevoked,
		// Token: 0x04001BB7 RID: 7095
		SharingSet,
		// Token: 0x04001BB8 RID: 7096
		SiteAdminChangeRequest,
		// Token: 0x04001BB9 RID: 7097
		SiteCollectionAdminAdded,
		// Token: 0x04001BBA RID: 7098
		SiteCollectionCreated,
		// Token: 0x04001BBB RID: 7099
		SitePermissionsModified,
		// Token: 0x04001BBC RID: 7100
		SiteRenamed,
		// Token: 0x04001BBD RID: 7101
		SyncGetChanges,
		// Token: 0x04001BBE RID: 7102
		UpdateSSOApplication,
		// Token: 0x04001BBF RID: 7103
		UserAddedToGroup,
		// Token: 0x04001BC0 RID: 7104
		UserRemovedFromGroup,
		// Token: 0x04001BC1 RID: 7105
		eDiscoveryHoldApplied,
		// Token: 0x04001BC2 RID: 7106
		eDiscoveryHoldRemoved,
		// Token: 0x04001BC3 RID: 7107
		eDiscoverySearchPerformed,
		// Token: 0x04001BC4 RID: 7108
		UnmanagedSyncClientBlocked,
		// Token: 0x04001BC5 RID: 7109
		ManagedSyncClientAllowed,
		// Token: 0x04001BC6 RID: 7110
		FileSyncDownloadedFull,
		// Token: 0x04001BC7 RID: 7111
		FileSyncUploadedFull,
		// Token: 0x04001BC8 RID: 7112
		FileSyncDownloadedPartial,
		// Token: 0x04001BC9 RID: 7113
		FileSyncUploadedPartial,
		// Token: 0x04001BCA RID: 7114
		ODBNextUXSettings,
		// Token: 0x04001BCB RID: 7115
		DisableSharingForNonOwners,
		// Token: 0x04001BCC RID: 7116
		WebMembersCanShareModified,
		// Token: 0x04001BCD RID: 7117
		WebRequestAccessModified,
		// Token: 0x04001BCE RID: 7118
		WACTokenShared,
		// Token: 0x04001BCF RID: 7119
		AccessRequestUpdated,
		// Token: 0x04001BD0 RID: 7120
		PermissionsModified,
		// Token: 0x04001BD1 RID: 7121
		AddedToGroup,
		// Token: 0x04001BD2 RID: 7122
		AddedToSiteCollection,
		// Token: 0x04001BD3 RID: 7123
		RemovedFromGroup,
		// Token: 0x04001BD4 RID: 7124
		RemovedFromSiteCollection,
		// Token: 0x04001BD5 RID: 7125
		SharingInvitationAccepted,
		// Token: 0x04001BD6 RID: 7126
		SharingInvitationCreated,
		// Token: 0x04001BD7 RID: 7127
		SharingInvitationExpired,
		// Token: 0x04001BD8 RID: 7128
		SharingInvitationRevoked,
		// Token: 0x04001BD9 RID: 7129
		SharingInvitationUpdated,
		// Token: 0x04001BDA RID: 7130
		VideoRequested,
		// Token: 0x04001BDB RID: 7131
		FileAccessed,
		// Token: 0x04001BDC RID: 7132
		FilePreviewed,
		// Token: 0x04001BDD RID: 7133
		SPListNextUXSettings,
		// Token: 0x04001BDE RID: 7134
		SharingPolicyChanged,
		// Token: 0x04001BDF RID: 7135
		AnonymousLinkCreated,
		// Token: 0x04001BE0 RID: 7136
		AnonymousLinkUsed,
		// Token: 0x04001BE1 RID: 7137
		AnonymousLinkRemoved,
		// Token: 0x04001BE2 RID: 7138
		AnonymousLinkInvalid,
		// Token: 0x04001BE3 RID: 7139
		CompanyLinkCreated,
		// Token: 0x04001BE4 RID: 7140
		CompanyLinkUsed,
		// Token: 0x04001BE5 RID: 7141
		CompanyLinkRemoved,
		// Token: 0x04001BE6 RID: 7142
		CompanyLinkInvalid,
		// Token: 0x04001BE7 RID: 7143
		AnonymousLinkUpdated,
		// Token: 0x04001BE8 RID: 7144
		RemovedFromSharedWithMe,
		// Token: 0x04001BE9 RID: 7145
		ODBSyncButtonModeChanged,
		// Token: 0x04001BEA RID: 7146
		SiteCollectionAdminRemoved,
		// Token: 0x04001BEB RID: 7147
		ComplianceSettingChanged,
		// Token: 0x04001BEC RID: 7148
		SiteCreated,
		// Token: 0x04001BED RID: 7149
		SiteDeleted,
		// Token: 0x04001BEE RID: 7150
		FolderCopied,
		// Token: 0x04001BEF RID: 7151
		FolderDeleted,
		// Token: 0x04001BF0 RID: 7152
		FolderModified,
		// Token: 0x04001BF1 RID: 7153
		FolderMoved,
		// Token: 0x04001BF2 RID: 7154
		FolderRenamed,
		// Token: 0x04001BF3 RID: 7155
		FolderRestored,
		// Token: 0x04001BF4 RID: 7156
		FolderCreated,
		// Token: 0x04001BF5 RID: 7157
		UPCustomPropertyImportCompleted,
		// Token: 0x04001BF6 RID: 7158
		PageViewed,
		// Token: 0x04001BF7 RID: 7159
		SearchQueryPerformed,
		// Token: 0x04001BF8 RID: 7160
		SearchResultReturned,
		// Token: 0x04001BF9 RID: 7161
		TeamSiteSyncButtonModeChanged,
		// Token: 0x04001BFA RID: 7162
		FileDeletedFirstStageRecycleBin,
		// Token: 0x04001BFB RID: 7163
		FileDeletedSecondStageRecycleBin,
		// Token: 0x04001BFC RID: 7164
		FolderDeletedFirstStageRecycleBin,
		// Token: 0x04001BFD RID: 7165
		FolderDeletedSecondStageRecycleBin,
		// Token: 0x04001BFE RID: 7166
		SharingInvitationBlocked,
		// Token: 0x04001BFF RID: 7167
		CommentAdded,
		// Token: 0x04001C00 RID: 7168
		ApproveForDelete,
		// Token: 0x04001C01 RID: 7169
		ExtendRetention,
		// Token: 0x04001C02 RID: 7170
		NewSubsiteInModernSetting,
		// Token: 0x04001C03 RID: 7171
		DeviceAccessPolicyChanged,
		// Token: 0x04001C04 RID: 7172
		NetworkAccessPolicyChanged,
		// Token: 0x04001C05 RID: 7173
		PermissionLevelAdded,
		// Token: 0x04001C06 RID: 7174
		PermissionLevelRemoved,
		// Token: 0x04001C07 RID: 7175
		PermissionLevelModified,
		// Token: 0x04001C08 RID: 7176
		DisableGroupify,
		// Token: 0x04001C09 RID: 7177
		NewsPageViewSignaled,
		// Token: 0x04001C0A RID: 7178
		SharingInheritanceReset,
		// Token: 0x04001C0B RID: 7179
		SharingInheritanceBroken,
		// Token: 0x04001C0C RID: 7180
		PermissionLevelInheritanceBroken,
		// Token: 0x04001C0D RID: 7181
		FileVersionDeleted,
		// Token: 0x04001C0E RID: 7182
		FileVersionsAllMinorsDeleted,
		// Token: 0x04001C0F RID: 7183
		FileVersionsAllDeleted,
		// Token: 0x04001C10 RID: 7184
		FileVersionRecycled,
		// Token: 0x04001C11 RID: 7185
		FileVersionsAllMinorsRecycled,
		// Token: 0x04001C12 RID: 7186
		FileVersionsAllRecycled,
		// Token: 0x04001C13 RID: 7187
		GroupSettingChanged,
		// Token: 0x04001C14 RID: 7188
		FileAccessedExtended,
		// Token: 0x04001C15 RID: 7189
		FileModifiedExtended,
		// Token: 0x04001C16 RID: 7190
		PageViewedExtended,
		// Token: 0x04001C17 RID: 7191
		ApprovedOperatorAction,
		// Token: 0x04001C18 RID: 7192
		ClientViewSignaled,
		// Token: 0x04001C19 RID: 7193
		FileMalwareDetected,
		// Token: 0x04001C1A RID: 7194
		FileMalwareCleaned,
		// Token: 0x04001C1B RID: 7195
		FileMalwareDeleted,
		// Token: 0x04001C1C RID: 7196
		FileMalwareInfectionStateReverted,
		// Token: 0x04001C1D RID: 7197
		SiteGeoMoveScheduled,
		// Token: 0x04001C1E RID: 7198
		SiteGeoMoveCancelled,
		// Token: 0x04001C1F RID: 7199
		SiteGeoMoveCompleted,
		// Token: 0x04001C20 RID: 7200
		GeoQuotaAllocated,
		// Token: 0x04001C21 RID: 7201
		GeoAdminAdded,
		// Token: 0x04001C22 RID: 7202
		GeoAdminDeleted,
		// Token: 0x04001C23 RID: 7203
		RecordDelete,
		// Token: 0x04001C24 RID: 7204
		AllowedDataLocationAdded,
		// Token: 0x04001C25 RID: 7205
		AllowedDataLocationDeleted,
		// Token: 0x04001C26 RID: 7206
		SecureLinkCreated,
		// Token: 0x04001C27 RID: 7207
		SecureLinkDeleted,
		// Token: 0x04001C28 RID: 7208
		AddedToSecureLink,
		// Token: 0x04001C29 RID: 7209
		RemovedFromSecureLink,
		// Token: 0x04001C2A RID: 7210
		ActivitySignaledFromClient,
		// Token: 0x04001C2B RID: 7211
		SecureLinkUsed,
		// Token: 0x04001C2C RID: 7212
		ActivitySignaled,
		// Token: 0x04001C2D RID: 7213
		ListCreated,
		// Token: 0x04001C2E RID: 7214
		ListViewed,
		// Token: 0x04001C2F RID: 7215
		ListUpdated,
		// Token: 0x04001C30 RID: 7216
		ListDeleted,
		// Token: 0x04001C31 RID: 7217
		ItemSocialActivityAdded,
		// Token: 0x04001C32 RID: 7218
		ConnectedSiteSettingModified,
		// Token: 0x04001C33 RID: 7219
		CustomFieldOrLookupTableCreated,
		// Token: 0x04001C34 RID: 7220
		CustomFieldOrLookupTableDeleted,
		// Token: 0x04001C35 RID: 7221
		CustomFieldOrLookupTableModified,
		// Token: 0x04001C36 RID: 7222
		DelegateModified,
		// Token: 0x04001C37 RID: 7223
		DelegateRemoved,
		// Token: 0x04001C38 RID: 7224
		EngagementAccepted,
		// Token: 0x04001C39 RID: 7225
		EngagementModified,
		// Token: 0x04001C3A RID: 7226
		EngagementRejected,
		// Token: 0x04001C3B RID: 7227
		EnterpriseCalendarModified,
		// Token: 0x04001C3C RID: 7228
		EntityDeleted,
		// Token: 0x04001C3D RID: 7229
		EntityExported,
		// Token: 0x04001C3E RID: 7230
		EntityForceCheckedIn,
		// Token: 0x04001C3F RID: 7231
		LookAndFeelModified,
		// Token: 0x04001C40 RID: 7232
		PermissionSyncSettingModified,
		// Token: 0x04001C41 RID: 7233
		PermissionTemplateModified,
		// Token: 0x04001C42 RID: 7234
		PortfolioDataAccessed,
		// Token: 0x04001C43 RID: 7235
		PortfolioDataModified,
		// Token: 0x04001C44 RID: 7236
		ProjectAccessed,
		// Token: 0x04001C45 RID: 7237
		ProjectCheckedIn,
		// Token: 0x04001C46 RID: 7238
		ProjectCheckedOut,
		// Token: 0x04001C47 RID: 7239
		ProjectCreated,
		// Token: 0x04001C48 RID: 7240
		ProjectDeleted,
		// Token: 0x04001C49 RID: 7241
		ProjectForceCheckedIn,
		// Token: 0x04001C4A RID: 7242
		ProjectModified,
		// Token: 0x04001C4B RID: 7243
		ProjectPublished,
		// Token: 0x04001C4C RID: 7244
		ProjectWorkflowRestarted,
		// Token: 0x04001C4D RID: 7245
		PWASettingsAccessed,
		// Token: 0x04001C4E RID: 7246
		PWASettingsModified,
		// Token: 0x04001C4F RID: 7247
		QueueJobStateModified,
		// Token: 0x04001C50 RID: 7248
		ReportingAccessed,
		// Token: 0x04001C51 RID: 7249
		ReportingSettingModified,
		// Token: 0x04001C52 RID: 7250
		ResourceAccessed,
		// Token: 0x04001C53 RID: 7251
		ResourceCheckedIn,
		// Token: 0x04001C54 RID: 7252
		ResourceCheckedOut,
		// Token: 0x04001C55 RID: 7253
		ResourceCreated,
		// Token: 0x04001C56 RID: 7254
		ResourceDeleted,
		// Token: 0x04001C57 RID: 7255
		ResourceForceCheckedIn,
		// Token: 0x04001C58 RID: 7256
		ResourceModified,
		// Token: 0x04001C59 RID: 7257
		ResourceRedacted,
		// Token: 0x04001C5A RID: 7258
		ResourcePlanCheckedInOrOut,
		// Token: 0x04001C5B RID: 7259
		ResourcePlanPublished,
		// Token: 0x04001C5C RID: 7260
		ResourcePlanModified,
		// Token: 0x04001C5D RID: 7261
		SecurityCategoryModified,
		// Token: 0x04001C5E RID: 7262
		SecurityGroupModified,
		// Token: 0x04001C5F RID: 7263
		StatusReportModified,
		// Token: 0x04001C60 RID: 7264
		TaskStatusAccessed,
		// Token: 0x04001C61 RID: 7265
		TaskStatusApproved,
		// Token: 0x04001C62 RID: 7266
		TaskStatusRejected,
		// Token: 0x04001C63 RID: 7267
		TaskStatusSaved,
		// Token: 0x04001C64 RID: 7268
		TaskStatusSubmitted,
		// Token: 0x04001C65 RID: 7269
		TimesheetAccessed,
		// Token: 0x04001C66 RID: 7270
		TimesheetApproved,
		// Token: 0x04001C67 RID: 7271
		TimesheetDeleted,
		// Token: 0x04001C68 RID: 7272
		TimesheetRejected,
		// Token: 0x04001C69 RID: 7273
		TimesheetSaved,
		// Token: 0x04001C6A RID: 7274
		TimesheetSubmitted,
		// Token: 0x04001C6B RID: 7275
		UserPermissionModified,
		// Token: 0x04001C6C RID: 7276
		WorkflowModified,
		// Token: 0x04001C6D RID: 7277
		UserAtMentioned
	}
}
