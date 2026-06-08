using System;

namespace Microsoft.SharePoint.FileSync;

internal class SyncConstants
{
	internal class OrderByIndexed
	{
		internal const string FileRef = "<OrderBy Override='TRUE'><FieldRef Name='FileDirRef' Ascending='TRUE' /><FieldRef Name='FileLeafRef' Ascending='TRUE' /></OrderBy>";

		internal const string ID = "<OrderBy Override='TRUE'><FieldRef Name='ID' Ascending='TRUE' /></OrderBy>";
	}

	internal class FieldNames
	{
		internal const string Modified = "Modified";

		internal const string Created = "Created";

		internal const string TotalFileStreamSize = "SMTotalFileStreamSize";

		internal const string UnifiedCompliancePolicyUIAction = "_ip_UnifiedCompliancePolicyUIAction";

		internal const string Author = "Author";

		internal const string AppAuthor = "AppAuthor";

		internal const string DatePictureTaken = "vti_exif_DatePictureTaken";
	}

	internal enum XClientErrorCodes
	{
		LibraryUnsupportedCheckout,
		LibraryUnsupportedSchema,
		LibraryUnsupportedIRM,
		LibraryUnsupportedColumnValid,
		LibraryUnsupportedConfig,
		LibraryUnsupportedModeration,
		LibraryUnsupportedDraftItemSecurity,
		LibraryUnsupportedItemLevelPermissions,
		DisableSync,
		AccessDenied,
		BadArgument,
		ChildItemCountExceeded,
		InsufficientSpaceAvailable,
		ItemAlreadyExists,
		ItemDoesNotExist,
		LockMismatch,
		MaxDocumentCountExceeded,
		MaxItemCountExceeded,
		ParentFailed,
		PathTooLong,
		RelationshipNameAlreadyExists,
		UploadSessionIncomplete,
		UploadSessionNotFound,
		UploadSessionInProgress,
		VersionNumberDoesNotMatch,
		UploadSessionRetry,
		InvalidCharactersInRelationshipName,
		MachineIsNotAllowedToSync,
		DocumentCheckedOut,
		ServiceReadOnly,
		FileAlreadyExists,
		ParserNotSupported,
		UserNotSupported,
		SubscriptionCountExceeded,
		InvalidPerms,
		InvalidFileType,
		ScopeDoesNotExist,
		FileTooLarge,
		MinorVersionLimitExceeded,
		WebPushNotSupported,
		CannotSendNotification,
		IrmRejected,
		HashMismatch
	}

	internal const string SegmentNameAPI = "_api";

	internal const string SegmentNameSPFileSync = "SPFileSync";

	internal const string SegmentNameSync = "Sync";

	internal const string SegmentNameSubscription = "Subscription";

	internal const string SegmentNameRootFolder = "RootFolder";

	internal const string SegmentNameItem = "Item";

	internal const string SegmentNameItems = "Items";

	internal const string SegmentNamePolicy = "Policy";

	internal const string SegmentNameStats = "Stats";

	internal const string SegmentNameTelemetry = "Telemetry";

	internal const string SegmentNameVtiBinClientSvc = "_vti_bin/client.svc";

	internal const string HttpGetMethod = "GET";

	internal const string HttpPutMethod = "PUT";

	internal const string HttpPostMethod = "POST";

	internal const string HttpDeleteMethod = "DELETE";

	internal const string HttpBitsPostMethod = "BITS_POST";

	internal const string ViewKey = "View";

	internal const string SkyDriveSyncValue = "SkyDriveSync";

	internal const string SkyDriveSyncQR5Value = "SkyDriveSyncQR5";

	internal const string FilterKey = "Filter";

	internal const string FilterChangesValue = "Changes";

	internal const string InlineBlobsKey = "InlineBlobs";

	internal const string TrueValue = "True";

	internal const string FalseValue = "False";

	internal const string MaxItemCountKey = "MaxItemCount";

	internal const string SyncTokenKey = "SyncToken";

	internal const string Web3sExpandKey = "Web3s.Expand";

	internal const string QuotaStateValue = "QuotaState";

	internal const string DepthKey = "Depth";

	internal const string Web3sPagingKey = "Web3s.paging";

	internal const string VerifyKey = "Verify";

	internal const string FoldersOnlyKey = "FoldersOnly";

	internal const string ResourceNameKey = "@ResourceName";

	internal const string AcceptKey = "Accept";

	internal const string AcceptAnyValue = "*/*";

	internal const string AllowKey = "Allow";

	internal const string TextPlainValue = "Text/Plain";

	internal const string TextXmlValue = "Text/Xml";

	internal const string ApplicationXmlValue = "Application/Xml";

	internal const string ApplicationWeb3sXmlValue = "Application/Web3s+xml";

	internal const string MultipartRelatedValue = "multipart/related";

	internal const string ApplicationAnyValue = "Application/*";

	internal const string ApplicationValueSyncVerification = "OneDriveSyncVerification";

	internal const string ContentTypeKey = "Content-Type";

	internal const string ContentLengthKey = "Content-Length";

	internal const string ContentRangeKey = "Content-Range";

	internal const string AcceptEncodingKey = "Accept-Encoding";

	internal const string XRequestDigestKey = "X-RequestDigest";

	internal const string XSyncTokenKey = "X-SyncToken";

	internal const string XSyncOptionsKey = "X-SyncOptions";

	internal const string XRequestStatsKey = "X-RequestStats";

	internal const string HierarchicalKnowledgeValue = "HierarchicalKnowledge";

	internal const string XResourceIDKey = "X-ResourceID";

	internal const string ETagKey = "ETag";

	internal const string XSyncStatusKey = "X-SyncStatus";

	internal const string XSyncStatusFullDataValue = "FullData";

	internal const string XSyncStatusIncrementalValue = "IncrementalChanges";

	internal const string XSyncStatusNoChangesValue = "NoChanges";

	internal const string XSyncStatusResyncNeededValue = "ResyncNeeded";

	internal const string XResyncActionKey = "X-ResyncAction";

	internal const string XResyncActionReuploadValue = "Reupload";

	internal const string XResyncActionDifferentialUploadValue = "DifferentialUpload";

	internal const string XResyncActionResetReuploadValue = "ResetReupload";

	internal const string XHasMoreDataKey = "X-HasMoreData";

	internal const string XQuotaStateKey = "X-QuotaState";

	internal const string BitsPacketTypeKey = "BITS-Packet-Type";

	internal const string BitsSupportedProtocolsKey = "BITS-Supported-Protocols";

	internal const string BitsSessionIdKey = "BITS-Session-Id";

	internal const string BitsReceivedContentRangeKey = "BITS-Received-Content-Range";

	internal const string BitsExpirationDateTimeKey = "BITS-Expiration-DateTime";

	internal const string BitsExpectedContentRangeKey = "BITS-Expected-Content-Range";

	internal const string BitsExpectedFinalLengthKey = "BITS-Expected-Final-Length";

	internal const string BITSReplyURLKey = "BITS-Reply-URL";

	internal const string BitsCreateSessionValue = "Create-Session";

	internal const string BitsEnsureSessionValue = "Ensure-Session";

	internal const string BitsCancelSessionValue = "Cancel-Session";

	internal const string BitsQuerySessionValue = "Query-Session";

	internal const string BitsFragmentValue = "Fragment";

	internal const string BitsAckValue = "Ack";

	internal const string IdentityEncodingValue = "Identity";

	internal const string IfMatchKey = "If-Match";

	internal const string XSyncErrorKey = "X-SyncError";

	internal const string XCustomIdentityKey = "X-CustomIdentity";

	internal const string OriginatorIdKey = "SkyDriveSync";

	internal const string ContentLocation = "Content-Location";

	internal const string Location = "Location";

	internal const string XClientErrorCodeKey = "X-ClientErrorCode";

	internal const string MaxFileSizeExceedValue = "MaxFileSizeExceeded";

	internal const string UploadSessionNotFoundValue = "UploadSessionNotFound";

	internal const string RelationshipNameAlreadyExistsValue = "RelationshipNameAlreadyExists";

	internal const string UnknownValue = "Unknown";

	internal const string UploadSessionIncompleteValue = "UploadSessionIncomplete";

	internal const string UploadSessionInProgress = "UploadSessionInProgress";

	internal const string UploadSessionRetry = "UploadSessionRetry";

	internal const string MaxFolderCountExceededValue = "MaxFolderCountExceeded";

	internal const string InvalidCharactersInRelationshipName = "InvalidCharactersInRelationshipName";

	internal const string BITSErrorContextNoneValue = "0x0";

	internal const string BITSErrorcontextUnknownValue = "0x1";

	internal const string BITSErrorcontextLocalFileValue = "0x4";

	internal const string BITSErrorcontextRemoteFileValue = "0x5";

	internal const string BITSErrorcontextTransportValue = "0x6";

	internal const string BITSErrorcontextRemoteAppValue = "0x7";

	internal const string UserAgentBannedValue = "UserAgentBanned";

	internal const string DocumentCheckedOut = "DocumentCheckedOut";

	internal const string InvalidFileType = "InvalidFileType";

	internal const string XEnableDeleteAllSubscriptionsKey = "X-EnableDeleteAllSubscriptions";

	internal const string XSubscriptionIdToNotNotifyKey = "X-SubscriptionIdToNotNotify";

	internal const string XForceRecalculateHashKey = "X-ForceRecalculateHash";

	internal const string XSyncRestrictionsKey = "X-SyncRestrictions";

	internal const string XRestrictedReadCapabilitiesKey = "X-RestrictedReadCapabilities";

	internal const string XRestrictedWriteCapabilitiesKey = "X-RestrictedWriteCapabilities";

	internal const string XFileSizeKey = "X-FileSize";

	internal const string ApplicationDeltaValue = "application/Delta";

	internal const string ApplicationSignatureValue = "application/signature";

	internal const string XWNSDiagnosticsKey = "X-WNSDiagnostics";

	internal const string XThrottlingStateKey = "X-ThrottlingState";

	internal const string XThrottlingOverrideKey = "X-ThrottlingOverride";

	internal const string XSyncVerificationThrottlingStateKey = "X-SyncVerificationThrottlingState";

	internal const string XSyncVerificationThrottlingOverrideKey = "X-SyncVerificationThrottlingOverride";

	internal const string XItemThrottlingStateKey = "X-ItemThrottlingState";

	internal const string XItemThrottlingOverrideKey = "X-ItemThrottlingOverride";

	internal const string XFileThrottlingSupportedExtensionsKey = "X-FileThrottlingSupportedExtensions";

	internal const string XRetryAfterKey = "X-Retry-After";

	internal const string RetryAfterKey = "Retry-After";

	internal const string DefaultXThrottlingStateValue = "0";

	internal const string XResyncReasonKey = "X-ResyncReason";

	internal const string XIrmEnabledKey = "X-IrmEnabled";

	internal const string XIrmRejectKey = "X-IrmReject";

	internal const string XIrmDocumentAccessExpireDaysKey = "X-IrmDocumentAccessExpireDays";

	internal const string XTransientReadOnlyKey = "X-TransientReadOnly";

	internal const string XResponseStructureKey = "X-ResponseStructure";

	internal const string ResponseStructureFlatValue = "Flat";

	internal const string RequestApplicationKey = "Application";

	internal const string XSyncFeaturesKey = "X-SyncFeatures";

	internal const string XParsableFileEnumerationKey = "X-ParsableFileEnumeration";

	internal const string XIrmPolicyStateKey = "X-IrmPolicyState";

	internal const string DefaultFrequentUpdateRetryAfterValue = "60";

	internal const string LongerFrequentUpdateRetryAfterValue = "180";

	internal const string MachineDomainInfoKey = "X-MachineDomainInfo";

	internal const string ClientMachineIdKey = "X-MachineId";

	internal const string RootFolderName = "RootFolder";

	internal const string FolderItemType = "Folder";

	internal const string DocumentItemType = "Document";

	internal const string FolderElementName = "Folder";

	internal const string DocumentElementName = "Document";

	internal const string ItemTypeElementName = "ItemType";

	internal const string ResourceIDElementName = "ResourceID";

	internal const string SizeElementName = "Size";

	internal const string FolderSizeElementName = "TotalSubItemSize";

	internal const string ETagElementName = "ETag";

	internal const string DateCreatedElementName = "DateCreated";

	internal const string DateModifiedElementName = "DateModified";

	internal const string DateCreatedOnClientElementName = "DateCreatedOnClient";

	internal const string DateModifiedOnClientElementName = "DateModifiedOnClient";

	internal const string RelationshipNameElementName = "RelationshipName";

	internal const string ParentResourceIDElementName = "ParentResourceID";

	internal const string IsDeletedElementName = "IsDeleted";

	internal const string ModifierIdentityElementName = "ModifierIdentity";

	internal const string CustomIdentityElementName = "CustomIdentity";

	internal const string NameElementName = "Name";

	internal const string ValueElementName = "Value";

	internal const string ProgIdElementName = "ProgId";

	internal const string ProgIdSchemaElementName = "ProgId.XSchema.sdx.live.com";

	internal const string PathElementName = "Path";

	internal const string ItemsElementName = "Items";

	internal const string CobaltUploadStateElementName = "fsshttpstate.xschema.storage.live.com";

	internal const string InitialUploadCompletedElementName = "InitialUploadCompleted";

	internal const string PartialUploadInProgressElementName = "PartialUploadInProgress";

	internal const string SchemaVersionElementName = "SchemaVersion";

	internal const string SchemaInstanceIdElementName = "SchemaInstanceId";

	internal const string FileAttributesElementName = "FileAttributes";

	internal const string FolderAttribsElementName = "FolderAttribs";

	internal const string SpaceUsedElementName = "SpaceUsed";

	internal const string SpaceGrantedElementName = "SpaceGranted";

	internal const string SpaceDeletedUsedElementName = "SpaceDeletedUsed";

	internal const string NotificationSubscriptionElementName = "NotificationSubscription";

	internal const string SubscriptionIDElementName = "SubscriptionId";

	internal const string ChannelURLElementName = "Url";

	internal const string SecondsToExpiryElementName = "SecondsToExpiry";

	internal const string ScenariosElementName = "Scenarios";

	internal const string DestinationTypeElementName = "DestinationType";

	internal const string SubmissionDateTimeElementName = "SubmissionDateTime";

	internal const string ExpirationDateTimeElementName = "ExpirationDateTime";

	internal const string WebPushAppServerPublicKeyElementName = "WebPushAppServerPublicKey";

	internal const string QuotaStateElementName = "QuotaState";

	internal const string QuotaNormalValue = "Normal";

	internal const string QuotaExceededValue = "Exceeded";

	internal const string QuotaNearingValue = "Nearing";

	internal const string QuotaUnknownValue = "Unknown";

	internal const string DocumentStreamsElementName = "DocumentStreams";

	internal const string DocumentStreamElementName = "DocumentStream";

	internal const string DocumentStreamNameElementName = "DocumentStreamName";

	internal const string DocumentStreamTypeElementName = "DocumentStreamType";

	internal const string FragmentSessionIdElementName = "FragmentSessionId";

	internal const string StreamSegmentsElementName = "StreamSegments";

	internal const string StreamSegmentElementName = "StreamSegment";

	internal const string OffsetElementName = "Offset";

	internal const string LengthElementName = "Length";

	internal const string SourceResourceIDElementName = "SourceResourceID";

	internal const string SourceETagElementName = "SourceETag";

	internal const string SourceStreamNameElementName = "SourceStreamName";

	internal const string MimeTypeElementName = "MimeType";

	internal const string DataSizeElementName = "DataSize";

	internal const string PreAuthURLElementName = "PreAuthURL";

	internal const string XorHashElementName = "XORHash";

	internal const string HashAlgorithmValueXor = "XORHash";

	internal const string DefaultStreamName = "Binary";

	internal const string HashElementName = "Hash";

	internal const string VersionTokenElementName = "VersionToken";

	internal const string PermissionsElementName = "Permissions";

	internal const string CheckedOutStateElementName = "CheckedOutState";

	internal const string CheckedOutByUserElementName = "CheckedOutByUser";

	internal const string WriteValidationTokenElementName = "WriteValidationToken";

	internal const string IrmEnabledElementName = "IrmEnabled";

	internal const string IrmDocumentAccessExpireDaysElementName = "IrmDocumentAccessExpireDays";

	internal const string DecryptedElementName = "Decrypted";

	internal const string WriteModeElementName = "WriteMode";

	internal const string WriteStatusElementName = "WriteStatus";

	internal const string OfficeCollabElementName = "officecollab.xschema.storage.live.com";

	internal const string CollabVectorClockVersionElementName = "ClockVectorVersion";

	internal const string CollabVectorClockElementName = "ClockVector";

	internal const string VirusStatusElementName = "VirusStatus";

	internal const string SharingLevelElementName = "SharingLevel";

	internal const string IrmPolicyStateElementName = "IrmPolicyState";

	internal const string JumpLinkElementName = "jumplink.xschema.storage.live.com";

	internal const string StatusSuccess = "Success";

	internal const string StatusAccessDenied = "AccessDenied";

	internal const string StatusBadArgument = "BadArgument";

	internal const string StatusChildItemCountExceeded = "ChildItemCountExceeded";

	internal const string StatusContainerNotEmpty = "ContainerNotEmpty";

	internal const string StatusCycleDetected = "CycleDetected";

	internal const string StatusInsufficientSpaceAvailable = "InsufficientSpaceAvailable";

	internal const string StatusItemAlreadyExists = "ItemAlreadyExists";

	internal const string StatusItemDoesNotExist = "ItemDoesNotExist";

	internal const string StatusLockMismatch = "LockMismatch";

	internal const string StatusMaxDocumentCountExceeded = "MaxDocumentCountExceeded";

	internal const string StatusMaxFolderCountExceeded = "MaxFolderCountExceeded";

	internal const string StatusMaxItemCountExceeded = "MaxItemCountExceeded";

	internal const string StatusParentDidNotSucceed = "ParentDidNotSucceed";

	internal const string StatusPathIsTooLong = "PathIsTooLong";

	internal const string StatusRelationshipNameAlreadyExists = "RelationshipNameAlreadyExists";

	internal const string StatusRestoreIsOnlyAllowedOnSoftDeletedItems = "RestoreIsOnlyAllowedOnSoftDeletedItems";

	internal const string StatusServiceNotAvailable = "ServiceNotAvailable";

	internal const string StatusServiceReadOnly = "ServiceReadOnly";

	internal const string StatusSqlError = "SqlError";

	internal const string StatusStreamNotSupportedForAssembly = "StreamNotSupportedForAssembly";

	internal const string StatusUnknown = "Unknown";

	internal const string StatusUploadSessionIncomplete = "UploadSessionIncomplete";

	internal const string StatusUploadSessionNotFound = "UploadSessionNotFound";

	internal const string StatusUploadSessionInProgress = "UploadSessionInProgress";

	internal const string StatusUploadSessionRetry = "UploadSessionRetry";

	internal const string StatusVersionNumberDoesNotMatch = "VersionNumberDoesNotMatch";

	internal const string StatusInternalError = "InternalError";

	internal const string StatusRetry = "Retry";

	internal const string StatusInvalidCharactersInRelationshipName = "InvalidCharactersInRelationshipName";

	internal const string StatusDocumentCheckedOut = "DocumentCheckedOut";

	internal const string StatusFileAlreadyExists = "FileAlreadyExists";

	internal const string StatusCannotMoveThickets = "CannotMoveThickets";

	internal const string StatusMinorVersionLimitExceeded = "MinorVersionLimitExceeded";

	internal const string PerformanceTraceElementName = "PerformanceTrace";

	internal const string StatusCancelledByEventReceiver = "CanceledByEventReceiver";

	internal const string StatusHashMismatch = "HashMismatch";

	internal const string RequestThrottled = "RequestThrottled";

	internal const string DateTimeFormatString = "O";

	internal const string IntFormatString = "D";

	internal const int DefaultMaxItemCount = 200;

	internal const int MinMaxItemCount = 0;

	internal const int MaxMaxItemCount = 1000;

	internal const int InvalidPageIndex = -1;

	internal const int InvalidPageSize = -1;

	internal const int DefaultPageIndex = 0;

	internal const int DefaultPageSize = 200;

	internal const int MaxPageSize = 1000;

	internal const int DefaultItemDepth = 0;

	internal const int ItemDepthMin = 0;

	internal const int ItemDepthMax = 1;

	internal const int MaxTombstoneQueriesPerRequest = 5;

	internal const int MaxInternalPageCount = 2;

	internal const int MaxItemsInWhereInClause = 15;

	internal const long MaxMultipartFileSize = 26214400L;

	internal const int MaxQueriesForIncrementalResults = 4;

	internal const int MaxGroupsToCheck = 50;

	internal const int MaxPermScopesToCheck = 50;

	internal const string OrderByIDPagingTokenFormat = "Paged=TRUE&p_SortBehavior=0&p_ID={0}";

	internal const string ChangeLogPagingTokenFormat = "Paged_CT={0}";

	internal const string SyncTokenFormatV1 = "{0};#{1};#{2};#{3}";

	internal const string SyncTokenFormatV2 = "{0};#{1};#{2};#{3};#{4}";

	internal const string SyncTokenFormatV3 = "{0};#{1};#{2};#{3};#{4};#{5}";

	internal const string SyncTokenSPListIdentifier = "p_ID=";

	internal const string SyncTokenChangeQueryIdentifier = "Paged_CT=";

	internal const int SyncTokenInvalidVersion = -1;

	internal const int SyncTokenVersion1 = 1;

	internal const int SyncTokenVersion2 = 2;

	internal const int SyncTokenVersion3 = 3;

	internal const string ChangeLogPageTokenDelimiter = ",";

	internal const int ChangeLogPageTokenTotalParts = 3;

	internal const string DummyETagSuffix = ",";

	internal const string DownloadPage = "download.aspx";

	internal const string DownloadPageUniqueIdQueryParam = "UniqueId";

	internal const string DownloadPageUserAgentQueryParam = "UserAgent";

	internal const string DownloadPageSkySyncUserAgentValue = "SkySync";

	internal const string ParsableFilesQuery = "<Where><Eq><FieldRef Name='_Parsable'/><Value Type='Lookup'>4</Value></Eq></Where><OrderBy Override='TRUE'><FieldRef Name='ID' Ascending='TRUE' /></OrderBy>";

	internal static readonly string[] SyncTokenDelimiter = new string[1] { ";#" };

	internal static char[] CommaDelimiter = new char[1] { ',' };

	internal static Guid SkySyncVerificationThrottling = new Guid("c4ca9fc9-2f07-421d-9980-d9d0d7ca4a11");

	internal static Guid SyncFileThrottling = new Guid("40f1155f-9f27-43df-a25b-6e78d9f8a54e");

	private SyncConstants()
	{
	}
}
