using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003394 RID: 13204
	internal class SyncConstants
	{
		// Token: 0x0601EEDC RID: 126684 RVA: 0x00AA9633 File Offset: 0x00AA7833
		private SyncConstants()
		{
		}

		// Token: 0x04019706 RID: 104198
		internal const string SegmentNameAPI = "_api";

		// Token: 0x04019707 RID: 104199
		internal const string SegmentNameSPFileSync = "SPFileSync";

		// Token: 0x04019708 RID: 104200
		internal const string SegmentNameSync = "Sync";

		// Token: 0x04019709 RID: 104201
		internal const string SegmentNameSubscription = "Subscription";

		// Token: 0x0401970A RID: 104202
		internal const string SegmentNameRootFolder = "RootFolder";

		// Token: 0x0401970B RID: 104203
		internal const string SegmentNameItem = "Item";

		// Token: 0x0401970C RID: 104204
		internal const string SegmentNameItems = "Items";

		// Token: 0x0401970D RID: 104205
		internal const string SegmentNamePolicy = "Policy";

		// Token: 0x0401970E RID: 104206
		internal const string SegmentNameStats = "Stats";

		// Token: 0x0401970F RID: 104207
		internal const string SegmentNameTelemetry = "Telemetry";

		// Token: 0x04019710 RID: 104208
		internal const string SegmentNameVtiBinClientSvc = "_vti_bin/client.svc";

		// Token: 0x04019711 RID: 104209
		internal const string HttpGetMethod = "GET";

		// Token: 0x04019712 RID: 104210
		internal const string HttpPutMethod = "PUT";

		// Token: 0x04019713 RID: 104211
		internal const string HttpPostMethod = "POST";

		// Token: 0x04019714 RID: 104212
		internal const string HttpDeleteMethod = "DELETE";

		// Token: 0x04019715 RID: 104213
		internal const string HttpBitsPostMethod = "BITS_POST";

		// Token: 0x04019716 RID: 104214
		internal const string ViewKey = "View";

		// Token: 0x04019717 RID: 104215
		internal const string SkyDriveSyncValue = "SkyDriveSync";

		// Token: 0x04019718 RID: 104216
		internal const string SkyDriveSyncQR5Value = "SkyDriveSyncQR5";

		// Token: 0x04019719 RID: 104217
		internal const string FilterKey = "Filter";

		// Token: 0x0401971A RID: 104218
		internal const string FilterChangesValue = "Changes";

		// Token: 0x0401971B RID: 104219
		internal const string InlineBlobsKey = "InlineBlobs";

		// Token: 0x0401971C RID: 104220
		internal const string TrueValue = "True";

		// Token: 0x0401971D RID: 104221
		internal const string FalseValue = "False";

		// Token: 0x0401971E RID: 104222
		internal const string MaxItemCountKey = "MaxItemCount";

		// Token: 0x0401971F RID: 104223
		internal const string SyncTokenKey = "SyncToken";

		// Token: 0x04019720 RID: 104224
		internal const string Web3sExpandKey = "Web3s.Expand";

		// Token: 0x04019721 RID: 104225
		internal const string QuotaStateValue = "QuotaState";

		// Token: 0x04019722 RID: 104226
		internal const string DepthKey = "Depth";

		// Token: 0x04019723 RID: 104227
		internal const string Web3sPagingKey = "Web3s.paging";

		// Token: 0x04019724 RID: 104228
		internal const string VerifyKey = "Verify";

		// Token: 0x04019725 RID: 104229
		internal const string FoldersOnlyKey = "FoldersOnly";

		// Token: 0x04019726 RID: 104230
		internal const string ResourceNameKey = "@ResourceName";

		// Token: 0x04019727 RID: 104231
		internal const string AcceptKey = "Accept";

		// Token: 0x04019728 RID: 104232
		internal const string AcceptAnyValue = "*/*";

		// Token: 0x04019729 RID: 104233
		internal const string AllowKey = "Allow";

		// Token: 0x0401972A RID: 104234
		internal const string TextPlainValue = "Text/Plain";

		// Token: 0x0401972B RID: 104235
		internal const string TextXmlValue = "Text/Xml";

		// Token: 0x0401972C RID: 104236
		internal const string ApplicationXmlValue = "Application/Xml";

		// Token: 0x0401972D RID: 104237
		internal const string ApplicationWeb3sXmlValue = "Application/Web3s+xml";

		// Token: 0x0401972E RID: 104238
		internal const string MultipartRelatedValue = "multipart/related";

		// Token: 0x0401972F RID: 104239
		internal const string ApplicationAnyValue = "Application/*";

		// Token: 0x04019730 RID: 104240
		internal const string ApplicationValueSyncVerification = "OneDriveSyncVerification";

		// Token: 0x04019731 RID: 104241
		internal const string ContentTypeKey = "Content-Type";

		// Token: 0x04019732 RID: 104242
		internal const string ContentLengthKey = "Content-Length";

		// Token: 0x04019733 RID: 104243
		internal const string ContentRangeKey = "Content-Range";

		// Token: 0x04019734 RID: 104244
		internal const string AcceptEncodingKey = "Accept-Encoding";

		// Token: 0x04019735 RID: 104245
		internal const string XRequestDigestKey = "X-RequestDigest";

		// Token: 0x04019736 RID: 104246
		internal const string XSyncTokenKey = "X-SyncToken";

		// Token: 0x04019737 RID: 104247
		internal const string XSyncOptionsKey = "X-SyncOptions";

		// Token: 0x04019738 RID: 104248
		internal const string XRequestStatsKey = "X-RequestStats";

		// Token: 0x04019739 RID: 104249
		internal const string HierarchicalKnowledgeValue = "HierarchicalKnowledge";

		// Token: 0x0401973A RID: 104250
		internal const string XResourceIDKey = "X-ResourceID";

		// Token: 0x0401973B RID: 104251
		internal const string ETagKey = "ETag";

		// Token: 0x0401973C RID: 104252
		internal const string XSyncStatusKey = "X-SyncStatus";

		// Token: 0x0401973D RID: 104253
		internal const string XSyncStatusFullDataValue = "FullData";

		// Token: 0x0401973E RID: 104254
		internal const string XSyncStatusIncrementalValue = "IncrementalChanges";

		// Token: 0x0401973F RID: 104255
		internal const string XSyncStatusNoChangesValue = "NoChanges";

		// Token: 0x04019740 RID: 104256
		internal const string XSyncStatusResyncNeededValue = "ResyncNeeded";

		// Token: 0x04019741 RID: 104257
		internal const string XResyncActionKey = "X-ResyncAction";

		// Token: 0x04019742 RID: 104258
		internal const string XResyncActionReuploadValue = "Reupload";

		// Token: 0x04019743 RID: 104259
		internal const string XResyncActionDifferentialUploadValue = "DifferentialUpload";

		// Token: 0x04019744 RID: 104260
		internal const string XResyncActionResetReuploadValue = "ResetReupload";

		// Token: 0x04019745 RID: 104261
		internal const string XHasMoreDataKey = "X-HasMoreData";

		// Token: 0x04019746 RID: 104262
		internal const string XQuotaStateKey = "X-QuotaState";

		// Token: 0x04019747 RID: 104263
		internal const string BitsPacketTypeKey = "BITS-Packet-Type";

		// Token: 0x04019748 RID: 104264
		internal const string BitsSupportedProtocolsKey = "BITS-Supported-Protocols";

		// Token: 0x04019749 RID: 104265
		internal const string BitsSessionIdKey = "BITS-Session-Id";

		// Token: 0x0401974A RID: 104266
		internal const string BitsReceivedContentRangeKey = "BITS-Received-Content-Range";

		// Token: 0x0401974B RID: 104267
		internal const string BitsExpirationDateTimeKey = "BITS-Expiration-DateTime";

		// Token: 0x0401974C RID: 104268
		internal const string BitsExpectedContentRangeKey = "BITS-Expected-Content-Range";

		// Token: 0x0401974D RID: 104269
		internal const string BitsExpectedFinalLengthKey = "BITS-Expected-Final-Length";

		// Token: 0x0401974E RID: 104270
		internal const string BITSReplyURLKey = "BITS-Reply-URL";

		// Token: 0x0401974F RID: 104271
		internal const string BitsCreateSessionValue = "Create-Session";

		// Token: 0x04019750 RID: 104272
		internal const string BitsEnsureSessionValue = "Ensure-Session";

		// Token: 0x04019751 RID: 104273
		internal const string BitsCancelSessionValue = "Cancel-Session";

		// Token: 0x04019752 RID: 104274
		internal const string BitsQuerySessionValue = "Query-Session";

		// Token: 0x04019753 RID: 104275
		internal const string BitsFragmentValue = "Fragment";

		// Token: 0x04019754 RID: 104276
		internal const string BitsAckValue = "Ack";

		// Token: 0x04019755 RID: 104277
		internal const string IdentityEncodingValue = "Identity";

		// Token: 0x04019756 RID: 104278
		internal const string IfMatchKey = "If-Match";

		// Token: 0x04019757 RID: 104279
		internal const string XSyncErrorKey = "X-SyncError";

		// Token: 0x04019758 RID: 104280
		internal const string XCustomIdentityKey = "X-CustomIdentity";

		// Token: 0x04019759 RID: 104281
		internal const string OriginatorIdKey = "SkyDriveSync";

		// Token: 0x0401975A RID: 104282
		internal const string ContentLocation = "Content-Location";

		// Token: 0x0401975B RID: 104283
		internal const string Location = "Location";

		// Token: 0x0401975C RID: 104284
		internal const string XClientErrorCodeKey = "X-ClientErrorCode";

		// Token: 0x0401975D RID: 104285
		internal const string MaxFileSizeExceedValue = "MaxFileSizeExceeded";

		// Token: 0x0401975E RID: 104286
		internal const string UploadSessionNotFoundValue = "UploadSessionNotFound";

		// Token: 0x0401975F RID: 104287
		internal const string RelationshipNameAlreadyExistsValue = "RelationshipNameAlreadyExists";

		// Token: 0x04019760 RID: 104288
		internal const string UnknownValue = "Unknown";

		// Token: 0x04019761 RID: 104289
		internal const string UploadSessionIncompleteValue = "UploadSessionIncomplete";

		// Token: 0x04019762 RID: 104290
		internal const string UploadSessionInProgress = "UploadSessionInProgress";

		// Token: 0x04019763 RID: 104291
		internal const string UploadSessionRetry = "UploadSessionRetry";

		// Token: 0x04019764 RID: 104292
		internal const string MaxFolderCountExceededValue = "MaxFolderCountExceeded";

		// Token: 0x04019765 RID: 104293
		internal const string InvalidCharactersInRelationshipName = "InvalidCharactersInRelationshipName";

		// Token: 0x04019766 RID: 104294
		internal const string BITSErrorContextNoneValue = "0x0";

		// Token: 0x04019767 RID: 104295
		internal const string BITSErrorcontextUnknownValue = "0x1";

		// Token: 0x04019768 RID: 104296
		internal const string BITSErrorcontextLocalFileValue = "0x4";

		// Token: 0x04019769 RID: 104297
		internal const string BITSErrorcontextRemoteFileValue = "0x5";

		// Token: 0x0401976A RID: 104298
		internal const string BITSErrorcontextTransportValue = "0x6";

		// Token: 0x0401976B RID: 104299
		internal const string BITSErrorcontextRemoteAppValue = "0x7";

		// Token: 0x0401976C RID: 104300
		internal const string UserAgentBannedValue = "UserAgentBanned";

		// Token: 0x0401976D RID: 104301
		internal const string DocumentCheckedOut = "DocumentCheckedOut";

		// Token: 0x0401976E RID: 104302
		internal const string InvalidFileType = "InvalidFileType";

		// Token: 0x0401976F RID: 104303
		internal const string XEnableDeleteAllSubscriptionsKey = "X-EnableDeleteAllSubscriptions";

		// Token: 0x04019770 RID: 104304
		internal const string XSubscriptionIdToNotNotifyKey = "X-SubscriptionIdToNotNotify";

		// Token: 0x04019771 RID: 104305
		internal const string XForceRecalculateHashKey = "X-ForceRecalculateHash";

		// Token: 0x04019772 RID: 104306
		internal const string XSyncRestrictionsKey = "X-SyncRestrictions";

		// Token: 0x04019773 RID: 104307
		internal const string XRestrictedReadCapabilitiesKey = "X-RestrictedReadCapabilities";

		// Token: 0x04019774 RID: 104308
		internal const string XRestrictedWriteCapabilitiesKey = "X-RestrictedWriteCapabilities";

		// Token: 0x04019775 RID: 104309
		internal const string XFileSizeKey = "X-FileSize";

		// Token: 0x04019776 RID: 104310
		internal const string ApplicationDeltaValue = "application/Delta";

		// Token: 0x04019777 RID: 104311
		internal const string ApplicationSignatureValue = "application/signature";

		// Token: 0x04019778 RID: 104312
		internal const string XWNSDiagnosticsKey = "X-WNSDiagnostics";

		// Token: 0x04019779 RID: 104313
		internal const string XThrottlingStateKey = "X-ThrottlingState";

		// Token: 0x0401977A RID: 104314
		internal const string XThrottlingOverrideKey = "X-ThrottlingOverride";

		// Token: 0x0401977B RID: 104315
		internal const string XSyncVerificationThrottlingStateKey = "X-SyncVerificationThrottlingState";

		// Token: 0x0401977C RID: 104316
		internal const string XSyncVerificationThrottlingOverrideKey = "X-SyncVerificationThrottlingOverride";

		// Token: 0x0401977D RID: 104317
		internal const string XItemThrottlingStateKey = "X-ItemThrottlingState";

		// Token: 0x0401977E RID: 104318
		internal const string XItemThrottlingOverrideKey = "X-ItemThrottlingOverride";

		// Token: 0x0401977F RID: 104319
		internal const string XFileThrottlingSupportedExtensionsKey = "X-FileThrottlingSupportedExtensions";

		// Token: 0x04019780 RID: 104320
		internal const string XRetryAfterKey = "X-Retry-After";

		// Token: 0x04019781 RID: 104321
		internal const string RetryAfterKey = "Retry-After";

		// Token: 0x04019782 RID: 104322
		internal const string DefaultXThrottlingStateValue = "0";

		// Token: 0x04019783 RID: 104323
		internal const string XResyncReasonKey = "X-ResyncReason";

		// Token: 0x04019784 RID: 104324
		internal const string XIrmEnabledKey = "X-IrmEnabled";

		// Token: 0x04019785 RID: 104325
		internal const string XIrmRejectKey = "X-IrmReject";

		// Token: 0x04019786 RID: 104326
		internal const string XIrmDocumentAccessExpireDaysKey = "X-IrmDocumentAccessExpireDays";

		// Token: 0x04019787 RID: 104327
		internal const string XTransientReadOnlyKey = "X-TransientReadOnly";

		// Token: 0x04019788 RID: 104328
		internal const string XResponseStructureKey = "X-ResponseStructure";

		// Token: 0x04019789 RID: 104329
		internal const string ResponseStructureFlatValue = "Flat";

		// Token: 0x0401978A RID: 104330
		internal const string RequestApplicationKey = "Application";

		// Token: 0x0401978B RID: 104331
		internal const string XSyncFeaturesKey = "X-SyncFeatures";

		// Token: 0x0401978C RID: 104332
		internal const string XParsableFileEnumerationKey = "X-ParsableFileEnumeration";

		// Token: 0x0401978D RID: 104333
		internal const string XIrmPolicyStateKey = "X-IrmPolicyState";

		// Token: 0x0401978E RID: 104334
		internal const string DefaultFrequentUpdateRetryAfterValue = "60";

		// Token: 0x0401978F RID: 104335
		internal const string LongerFrequentUpdateRetryAfterValue = "180";

		// Token: 0x04019790 RID: 104336
		internal const string MachineDomainInfoKey = "X-MachineDomainInfo";

		// Token: 0x04019791 RID: 104337
		internal const string ClientMachineIdKey = "X-MachineId";

		// Token: 0x04019792 RID: 104338
		internal const string RootFolderName = "RootFolder";

		// Token: 0x04019793 RID: 104339
		internal const string FolderItemType = "Folder";

		// Token: 0x04019794 RID: 104340
		internal const string DocumentItemType = "Document";

		// Token: 0x04019795 RID: 104341
		internal const string FolderElementName = "Folder";

		// Token: 0x04019796 RID: 104342
		internal const string DocumentElementName = "Document";

		// Token: 0x04019797 RID: 104343
		internal const string ItemTypeElementName = "ItemType";

		// Token: 0x04019798 RID: 104344
		internal const string ResourceIDElementName = "ResourceID";

		// Token: 0x04019799 RID: 104345
		internal const string SizeElementName = "Size";

		// Token: 0x0401979A RID: 104346
		internal const string FolderSizeElementName = "TotalSubItemSize";

		// Token: 0x0401979B RID: 104347
		internal const string ETagElementName = "ETag";

		// Token: 0x0401979C RID: 104348
		internal const string DateCreatedElementName = "DateCreated";

		// Token: 0x0401979D RID: 104349
		internal const string DateModifiedElementName = "DateModified";

		// Token: 0x0401979E RID: 104350
		internal const string DateCreatedOnClientElementName = "DateCreatedOnClient";

		// Token: 0x0401979F RID: 104351
		internal const string DateModifiedOnClientElementName = "DateModifiedOnClient";

		// Token: 0x040197A0 RID: 104352
		internal const string RelationshipNameElementName = "RelationshipName";

		// Token: 0x040197A1 RID: 104353
		internal const string ParentResourceIDElementName = "ParentResourceID";

		// Token: 0x040197A2 RID: 104354
		internal const string IsDeletedElementName = "IsDeleted";

		// Token: 0x040197A3 RID: 104355
		internal const string ModifierIdentityElementName = "ModifierIdentity";

		// Token: 0x040197A4 RID: 104356
		internal const string CustomIdentityElementName = "CustomIdentity";

		// Token: 0x040197A5 RID: 104357
		internal const string NameElementName = "Name";

		// Token: 0x040197A6 RID: 104358
		internal const string ValueElementName = "Value";

		// Token: 0x040197A7 RID: 104359
		internal const string ProgIdElementName = "ProgId";

		// Token: 0x040197A8 RID: 104360
		internal const string ProgIdSchemaElementName = "ProgId.XSchema.sdx.live.com";

		// Token: 0x040197A9 RID: 104361
		internal const string PathElementName = "Path";

		// Token: 0x040197AA RID: 104362
		internal const string ItemsElementName = "Items";

		// Token: 0x040197AB RID: 104363
		internal const string CobaltUploadStateElementName = "fsshttpstate.xschema.storage.live.com";

		// Token: 0x040197AC RID: 104364
		internal const string InitialUploadCompletedElementName = "InitialUploadCompleted";

		// Token: 0x040197AD RID: 104365
		internal const string PartialUploadInProgressElementName = "PartialUploadInProgress";

		// Token: 0x040197AE RID: 104366
		internal const string SchemaVersionElementName = "SchemaVersion";

		// Token: 0x040197AF RID: 104367
		internal const string SchemaInstanceIdElementName = "SchemaInstanceId";

		// Token: 0x040197B0 RID: 104368
		internal const string FileAttributesElementName = "FileAttributes";

		// Token: 0x040197B1 RID: 104369
		internal const string FolderAttribsElementName = "FolderAttribs";

		// Token: 0x040197B2 RID: 104370
		internal const string SpaceUsedElementName = "SpaceUsed";

		// Token: 0x040197B3 RID: 104371
		internal const string SpaceGrantedElementName = "SpaceGranted";

		// Token: 0x040197B4 RID: 104372
		internal const string SpaceDeletedUsedElementName = "SpaceDeletedUsed";

		// Token: 0x040197B5 RID: 104373
		internal const string NotificationSubscriptionElementName = "NotificationSubscription";

		// Token: 0x040197B6 RID: 104374
		internal const string SubscriptionIDElementName = "SubscriptionId";

		// Token: 0x040197B7 RID: 104375
		internal const string ChannelURLElementName = "Url";

		// Token: 0x040197B8 RID: 104376
		internal const string SecondsToExpiryElementName = "SecondsToExpiry";

		// Token: 0x040197B9 RID: 104377
		internal const string ScenariosElementName = "Scenarios";

		// Token: 0x040197BA RID: 104378
		internal const string DestinationTypeElementName = "DestinationType";

		// Token: 0x040197BB RID: 104379
		internal const string SubmissionDateTimeElementName = "SubmissionDateTime";

		// Token: 0x040197BC RID: 104380
		internal const string ExpirationDateTimeElementName = "ExpirationDateTime";

		// Token: 0x040197BD RID: 104381
		internal const string WebPushAppServerPublicKeyElementName = "WebPushAppServerPublicKey";

		// Token: 0x040197BE RID: 104382
		internal const string QuotaStateElementName = "QuotaState";

		// Token: 0x040197BF RID: 104383
		internal const string QuotaNormalValue = "Normal";

		// Token: 0x040197C0 RID: 104384
		internal const string QuotaExceededValue = "Exceeded";

		// Token: 0x040197C1 RID: 104385
		internal const string QuotaNearingValue = "Nearing";

		// Token: 0x040197C2 RID: 104386
		internal const string QuotaUnknownValue = "Unknown";

		// Token: 0x040197C3 RID: 104387
		internal const string DocumentStreamsElementName = "DocumentStreams";

		// Token: 0x040197C4 RID: 104388
		internal const string DocumentStreamElementName = "DocumentStream";

		// Token: 0x040197C5 RID: 104389
		internal const string DocumentStreamNameElementName = "DocumentStreamName";

		// Token: 0x040197C6 RID: 104390
		internal const string DocumentStreamTypeElementName = "DocumentStreamType";

		// Token: 0x040197C7 RID: 104391
		internal const string FragmentSessionIdElementName = "FragmentSessionId";

		// Token: 0x040197C8 RID: 104392
		internal const string StreamSegmentsElementName = "StreamSegments";

		// Token: 0x040197C9 RID: 104393
		internal const string StreamSegmentElementName = "StreamSegment";

		// Token: 0x040197CA RID: 104394
		internal const string OffsetElementName = "Offset";

		// Token: 0x040197CB RID: 104395
		internal const string LengthElementName = "Length";

		// Token: 0x040197CC RID: 104396
		internal const string SourceResourceIDElementName = "SourceResourceID";

		// Token: 0x040197CD RID: 104397
		internal const string SourceETagElementName = "SourceETag";

		// Token: 0x040197CE RID: 104398
		internal const string SourceStreamNameElementName = "SourceStreamName";

		// Token: 0x040197CF RID: 104399
		internal const string MimeTypeElementName = "MimeType";

		// Token: 0x040197D0 RID: 104400
		internal const string DataSizeElementName = "DataSize";

		// Token: 0x040197D1 RID: 104401
		internal const string PreAuthURLElementName = "PreAuthURL";

		// Token: 0x040197D2 RID: 104402
		internal const string XorHashElementName = "XORHash";

		// Token: 0x040197D3 RID: 104403
		internal const string HashAlgorithmValueXor = "XORHash";

		// Token: 0x040197D4 RID: 104404
		internal const string DefaultStreamName = "Binary";

		// Token: 0x040197D5 RID: 104405
		internal const string HashElementName = "Hash";

		// Token: 0x040197D6 RID: 104406
		internal const string VersionTokenElementName = "VersionToken";

		// Token: 0x040197D7 RID: 104407
		internal const string PermissionsElementName = "Permissions";

		// Token: 0x040197D8 RID: 104408
		internal const string CheckedOutStateElementName = "CheckedOutState";

		// Token: 0x040197D9 RID: 104409
		internal const string CheckedOutByUserElementName = "CheckedOutByUser";

		// Token: 0x040197DA RID: 104410
		internal const string WriteValidationTokenElementName = "WriteValidationToken";

		// Token: 0x040197DB RID: 104411
		internal const string IrmEnabledElementName = "IrmEnabled";

		// Token: 0x040197DC RID: 104412
		internal const string IrmDocumentAccessExpireDaysElementName = "IrmDocumentAccessExpireDays";

		// Token: 0x040197DD RID: 104413
		internal const string DecryptedElementName = "Decrypted";

		// Token: 0x040197DE RID: 104414
		internal const string WriteModeElementName = "WriteMode";

		// Token: 0x040197DF RID: 104415
		internal const string WriteStatusElementName = "WriteStatus";

		// Token: 0x040197E0 RID: 104416
		internal const string OfficeCollabElementName = "officecollab.xschema.storage.live.com";

		// Token: 0x040197E1 RID: 104417
		internal const string CollabVectorClockVersionElementName = "ClockVectorVersion";

		// Token: 0x040197E2 RID: 104418
		internal const string CollabVectorClockElementName = "ClockVector";

		// Token: 0x040197E3 RID: 104419
		internal const string VirusStatusElementName = "VirusStatus";

		// Token: 0x040197E4 RID: 104420
		internal const string SharingLevelElementName = "SharingLevel";

		// Token: 0x040197E5 RID: 104421
		internal const string IrmPolicyStateElementName = "IrmPolicyState";

		// Token: 0x040197E6 RID: 104422
		internal const string JumpLinkElementName = "jumplink.xschema.storage.live.com";

		// Token: 0x040197E7 RID: 104423
		internal const string StatusSuccess = "Success";

		// Token: 0x040197E8 RID: 104424
		internal const string StatusAccessDenied = "AccessDenied";

		// Token: 0x040197E9 RID: 104425
		internal const string StatusBadArgument = "BadArgument";

		// Token: 0x040197EA RID: 104426
		internal const string StatusChildItemCountExceeded = "ChildItemCountExceeded";

		// Token: 0x040197EB RID: 104427
		internal const string StatusContainerNotEmpty = "ContainerNotEmpty";

		// Token: 0x040197EC RID: 104428
		internal const string StatusCycleDetected = "CycleDetected";

		// Token: 0x040197ED RID: 104429
		internal const string StatusInsufficientSpaceAvailable = "InsufficientSpaceAvailable";

		// Token: 0x040197EE RID: 104430
		internal const string StatusItemAlreadyExists = "ItemAlreadyExists";

		// Token: 0x040197EF RID: 104431
		internal const string StatusItemDoesNotExist = "ItemDoesNotExist";

		// Token: 0x040197F0 RID: 104432
		internal const string StatusLockMismatch = "LockMismatch";

		// Token: 0x040197F1 RID: 104433
		internal const string StatusMaxDocumentCountExceeded = "MaxDocumentCountExceeded";

		// Token: 0x040197F2 RID: 104434
		internal const string StatusMaxFolderCountExceeded = "MaxFolderCountExceeded";

		// Token: 0x040197F3 RID: 104435
		internal const string StatusMaxItemCountExceeded = "MaxItemCountExceeded";

		// Token: 0x040197F4 RID: 104436
		internal const string StatusParentDidNotSucceed = "ParentDidNotSucceed";

		// Token: 0x040197F5 RID: 104437
		internal const string StatusPathIsTooLong = "PathIsTooLong";

		// Token: 0x040197F6 RID: 104438
		internal const string StatusRelationshipNameAlreadyExists = "RelationshipNameAlreadyExists";

		// Token: 0x040197F7 RID: 104439
		internal const string StatusRestoreIsOnlyAllowedOnSoftDeletedItems = "RestoreIsOnlyAllowedOnSoftDeletedItems";

		// Token: 0x040197F8 RID: 104440
		internal const string StatusServiceNotAvailable = "ServiceNotAvailable";

		// Token: 0x040197F9 RID: 104441
		internal const string StatusServiceReadOnly = "ServiceReadOnly";

		// Token: 0x040197FA RID: 104442
		internal const string StatusSqlError = "SqlError";

		// Token: 0x040197FB RID: 104443
		internal const string StatusStreamNotSupportedForAssembly = "StreamNotSupportedForAssembly";

		// Token: 0x040197FC RID: 104444
		internal const string StatusUnknown = "Unknown";

		// Token: 0x040197FD RID: 104445
		internal const string StatusUploadSessionIncomplete = "UploadSessionIncomplete";

		// Token: 0x040197FE RID: 104446
		internal const string StatusUploadSessionNotFound = "UploadSessionNotFound";

		// Token: 0x040197FF RID: 104447
		internal const string StatusUploadSessionInProgress = "UploadSessionInProgress";

		// Token: 0x04019800 RID: 104448
		internal const string StatusUploadSessionRetry = "UploadSessionRetry";

		// Token: 0x04019801 RID: 104449
		internal const string StatusVersionNumberDoesNotMatch = "VersionNumberDoesNotMatch";

		// Token: 0x04019802 RID: 104450
		internal const string StatusInternalError = "InternalError";

		// Token: 0x04019803 RID: 104451
		internal const string StatusRetry = "Retry";

		// Token: 0x04019804 RID: 104452
		internal const string StatusInvalidCharactersInRelationshipName = "InvalidCharactersInRelationshipName";

		// Token: 0x04019805 RID: 104453
		internal const string StatusDocumentCheckedOut = "DocumentCheckedOut";

		// Token: 0x04019806 RID: 104454
		internal const string StatusFileAlreadyExists = "FileAlreadyExists";

		// Token: 0x04019807 RID: 104455
		internal const string StatusCannotMoveThickets = "CannotMoveThickets";

		// Token: 0x04019808 RID: 104456
		internal const string StatusMinorVersionLimitExceeded = "MinorVersionLimitExceeded";

		// Token: 0x04019809 RID: 104457
		internal const string PerformanceTraceElementName = "PerformanceTrace";

		// Token: 0x0401980A RID: 104458
		internal const string StatusCancelledByEventReceiver = "CanceledByEventReceiver";

		// Token: 0x0401980B RID: 104459
		internal const string StatusHashMismatch = "HashMismatch";

		// Token: 0x0401980C RID: 104460
		internal const string RequestThrottled = "RequestThrottled";

		// Token: 0x0401980D RID: 104461
		internal const string DateTimeFormatString = "O";

		// Token: 0x0401980E RID: 104462
		internal const string IntFormatString = "D";

		// Token: 0x0401980F RID: 104463
		internal const int DefaultMaxItemCount = 200;

		// Token: 0x04019810 RID: 104464
		internal const int MinMaxItemCount = 0;

		// Token: 0x04019811 RID: 104465
		internal const int MaxMaxItemCount = 1000;

		// Token: 0x04019812 RID: 104466
		internal const int InvalidPageIndex = -1;

		// Token: 0x04019813 RID: 104467
		internal const int InvalidPageSize = -1;

		// Token: 0x04019814 RID: 104468
		internal const int DefaultPageIndex = 0;

		// Token: 0x04019815 RID: 104469
		internal const int DefaultPageSize = 200;

		// Token: 0x04019816 RID: 104470
		internal const int MaxPageSize = 1000;

		// Token: 0x04019817 RID: 104471
		internal const int DefaultItemDepth = 0;

		// Token: 0x04019818 RID: 104472
		internal const int ItemDepthMin = 0;

		// Token: 0x04019819 RID: 104473
		internal const int ItemDepthMax = 1;

		// Token: 0x0401981A RID: 104474
		internal const int MaxTombstoneQueriesPerRequest = 5;

		// Token: 0x0401981B RID: 104475
		internal const int MaxInternalPageCount = 2;

		// Token: 0x0401981C RID: 104476
		internal const int MaxItemsInWhereInClause = 15;

		// Token: 0x0401981D RID: 104477
		internal const long MaxMultipartFileSize = 26214400L;

		// Token: 0x0401981E RID: 104478
		internal const int MaxQueriesForIncrementalResults = 4;

		// Token: 0x0401981F RID: 104479
		internal const int MaxGroupsToCheck = 50;

		// Token: 0x04019820 RID: 104480
		internal const int MaxPermScopesToCheck = 50;

		// Token: 0x04019821 RID: 104481
		internal const string OrderByIDPagingTokenFormat = "Paged=TRUE&p_SortBehavior=0&p_ID={0}";

		// Token: 0x04019822 RID: 104482
		internal const string ChangeLogPagingTokenFormat = "Paged_CT={0}";

		// Token: 0x04019823 RID: 104483
		internal const string SyncTokenFormatV1 = "{0};#{1};#{2};#{3}";

		// Token: 0x04019824 RID: 104484
		internal const string SyncTokenFormatV2 = "{0};#{1};#{2};#{3};#{4}";

		// Token: 0x04019825 RID: 104485
		internal const string SyncTokenFormatV3 = "{0};#{1};#{2};#{3};#{4};#{5}";

		// Token: 0x04019826 RID: 104486
		internal const string SyncTokenSPListIdentifier = "p_ID=";

		// Token: 0x04019827 RID: 104487
		internal const string SyncTokenChangeQueryIdentifier = "Paged_CT=";

		// Token: 0x04019828 RID: 104488
		internal const int SyncTokenInvalidVersion = -1;

		// Token: 0x04019829 RID: 104489
		internal const int SyncTokenVersion1 = 1;

		// Token: 0x0401982A RID: 104490
		internal const int SyncTokenVersion2 = 2;

		// Token: 0x0401982B RID: 104491
		internal const int SyncTokenVersion3 = 3;

		// Token: 0x0401982C RID: 104492
		internal const string ChangeLogPageTokenDelimiter = ",";

		// Token: 0x0401982D RID: 104493
		internal const int ChangeLogPageTokenTotalParts = 3;

		// Token: 0x0401982E RID: 104494
		internal const string DummyETagSuffix = ",";

		// Token: 0x0401982F RID: 104495
		internal const string DownloadPage = "download.aspx";

		// Token: 0x04019830 RID: 104496
		internal const string DownloadPageUniqueIdQueryParam = "UniqueId";

		// Token: 0x04019831 RID: 104497
		internal const string DownloadPageUserAgentQueryParam = "UserAgent";

		// Token: 0x04019832 RID: 104498
		internal const string DownloadPageSkySyncUserAgentValue = "SkySync";

		// Token: 0x04019833 RID: 104499
		internal const string ParsableFilesQuery = "<Where><Eq><FieldRef Name='_Parsable'/><Value Type='Lookup'>4</Value></Eq></Where><OrderBy Override='TRUE'><FieldRef Name='ID' Ascending='TRUE' /></OrderBy>";

		// Token: 0x04019834 RID: 104500
		internal static readonly string[] SyncTokenDelimiter = new string[] { ";#" };

		// Token: 0x04019835 RID: 104501
		internal static char[] CommaDelimiter = new char[] { ',' };

		// Token: 0x04019836 RID: 104502
		internal static Guid SkySyncVerificationThrottling = new Guid("c4ca9fc9-2f07-421d-9980-d9d0d7ca4a11");

		// Token: 0x04019837 RID: 104503
		internal static Guid SyncFileThrottling = new Guid("40f1155f-9f27-43df-a25b-6e78d9f8a54e");

		// Token: 0x02003395 RID: 13205
		internal class OrderByIndexed
		{
			// Token: 0x04019838 RID: 104504
			internal const string FileRef = "<OrderBy Override='TRUE'><FieldRef Name='FileDirRef' Ascending='TRUE' /><FieldRef Name='FileLeafRef' Ascending='TRUE' /></OrderBy>";

			// Token: 0x04019839 RID: 104505
			internal const string ID = "<OrderBy Override='TRUE'><FieldRef Name='ID' Ascending='TRUE' /></OrderBy>";
		}

		// Token: 0x02003396 RID: 13206
		internal class FieldNames
		{
			// Token: 0x0401983A RID: 104506
			internal const string Modified = "Modified";

			// Token: 0x0401983B RID: 104507
			internal const string Created = "Created";

			// Token: 0x0401983C RID: 104508
			internal const string TotalFileStreamSize = "SMTotalFileStreamSize";

			// Token: 0x0401983D RID: 104509
			internal const string UnifiedCompliancePolicyUIAction = "_ip_UnifiedCompliancePolicyUIAction";

			// Token: 0x0401983E RID: 104510
			internal const string Author = "Author";

			// Token: 0x0401983F RID: 104511
			internal const string AppAuthor = "AppAuthor";

			// Token: 0x04019840 RID: 104512
			internal const string DatePictureTaken = "vti_exif_DatePictureTaken";
		}

		// Token: 0x02003397 RID: 13207
		internal enum XClientErrorCodes
		{
			// Token: 0x04019842 RID: 104514
			LibraryUnsupportedCheckout,
			// Token: 0x04019843 RID: 104515
			LibraryUnsupportedSchema,
			// Token: 0x04019844 RID: 104516
			LibraryUnsupportedIRM,
			// Token: 0x04019845 RID: 104517
			LibraryUnsupportedColumnValid,
			// Token: 0x04019846 RID: 104518
			LibraryUnsupportedConfig,
			// Token: 0x04019847 RID: 104519
			LibraryUnsupportedModeration,
			// Token: 0x04019848 RID: 104520
			LibraryUnsupportedDraftItemSecurity,
			// Token: 0x04019849 RID: 104521
			LibraryUnsupportedItemLevelPermissions,
			// Token: 0x0401984A RID: 104522
			DisableSync,
			// Token: 0x0401984B RID: 104523
			AccessDenied,
			// Token: 0x0401984C RID: 104524
			BadArgument,
			// Token: 0x0401984D RID: 104525
			ChildItemCountExceeded,
			// Token: 0x0401984E RID: 104526
			InsufficientSpaceAvailable,
			// Token: 0x0401984F RID: 104527
			ItemAlreadyExists,
			// Token: 0x04019850 RID: 104528
			ItemDoesNotExist,
			// Token: 0x04019851 RID: 104529
			LockMismatch,
			// Token: 0x04019852 RID: 104530
			MaxDocumentCountExceeded,
			// Token: 0x04019853 RID: 104531
			MaxItemCountExceeded,
			// Token: 0x04019854 RID: 104532
			ParentFailed,
			// Token: 0x04019855 RID: 104533
			PathTooLong,
			// Token: 0x04019856 RID: 104534
			RelationshipNameAlreadyExists,
			// Token: 0x04019857 RID: 104535
			UploadSessionIncomplete,
			// Token: 0x04019858 RID: 104536
			UploadSessionNotFound,
			// Token: 0x04019859 RID: 104537
			UploadSessionInProgress,
			// Token: 0x0401985A RID: 104538
			VersionNumberDoesNotMatch,
			// Token: 0x0401985B RID: 104539
			UploadSessionRetry,
			// Token: 0x0401985C RID: 104540
			InvalidCharactersInRelationshipName,
			// Token: 0x0401985D RID: 104541
			MachineIsNotAllowedToSync,
			// Token: 0x0401985E RID: 104542
			DocumentCheckedOut,
			// Token: 0x0401985F RID: 104543
			ServiceReadOnly,
			// Token: 0x04019860 RID: 104544
			FileAlreadyExists,
			// Token: 0x04019861 RID: 104545
			ParserNotSupported,
			// Token: 0x04019862 RID: 104546
			UserNotSupported,
			// Token: 0x04019863 RID: 104547
			SubscriptionCountExceeded,
			// Token: 0x04019864 RID: 104548
			InvalidPerms,
			// Token: 0x04019865 RID: 104549
			InvalidFileType,
			// Token: 0x04019866 RID: 104550
			ScopeDoesNotExist,
			// Token: 0x04019867 RID: 104551
			FileTooLarge,
			// Token: 0x04019868 RID: 104552
			MinorVersionLimitExceeded,
			// Token: 0x04019869 RID: 104553
			WebPushNotSupported,
			// Token: 0x0401986A RID: 104554
			CannotSendNotification,
			// Token: 0x0401986B RID: 104555
			IrmRejected,
			// Token: 0x0401986C RID: 104556
			HashMismatch
		}
	}
}
