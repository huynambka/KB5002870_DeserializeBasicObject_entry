namespace Microsoft.SharePoint.FileSync;

internal static class SyncErrorCode
{
	internal const int BadRequest = 400;

	internal const int NotFound = 404;

	internal const int MethodNotAllowed = 405;

	internal const int NotAcceptable = 406;

	internal const int Conflict = 409;

	internal const int InternalServer = 500;

	internal const int NotImplemented = 501;

	internal const int ServiceUnavailable = 503;

	internal const int ArgumentNull = 3001;

	internal const int ArgumentOutRange = 3002;

	internal const int InvalidOperation = 3003;

	internal const int NotSupported = 3004;

	internal const int InvalidUrl = 3005;

	internal const int QueryExceededThreshold = 3006;

	internal const int ResourceNotFound = 3007;

	internal const int ParentResourceNotFound = 3007;

	internal const int ResourceAlreadyExists = 3008;

	internal const int InvalidResourceType = 3009;

	internal const int ServerError = 3010;

	internal const int ListVersionConflict = 3011;

	internal const int DeleteFolderWithSubWebs = 3012;

	internal const int BitsCommitFailed = 3013;

	internal const int Unknown = 3014;

	internal const int InsufficientSpace = 3015;

	internal const int ParentFailed = 3016;

	internal const int UploadSessionIncomplete = 3017;

	internal const int IrmLibraryNotImplemented = 3018;

	internal const int RequiredFieldOrValidationFormulaNotSupported = 3019;

	internal const int LibraryRequiringCheckoutNotSupported = 3020;

	internal const int ChildTombstoneFetchFailure = 3021;

	internal const int ChangeTokenExpired = 3022;

	internal const int OrphanRecordDetected = 3023;

	internal const int MissingOrInvalidData = 3024;

	internal const int InvalidOrTooComplexQuery = 3025;

	internal const int QueryThrottled = 3026;

	internal const int GenericQueryException = 3027;

	internal const int GenericQueryProcessingException = 3028;

	internal const int DatabaseError = 3029;

	internal const int ExcludeFromOfflineClientNotSupported = 3030;

	internal const int MachineIsNotAllowedToSync = 3031;

	internal const int ModeratedLibraryNotSupported = 3032;

	internal const int DocumentCheckedOut = 3033;

	internal const int ParserNotSupported = 3034;

	internal const int UserNotSupported = 3035;

	internal const int SubscriptionCountExceeded = 3036;

	internal const int ChangeTokenFromFuture = 3037;

	internal const int InvalidPerms = 3038;

	internal const int InvalidFileType = 3039;

	internal const int LibraryWithUnsupportedDraftItemSecurity = 3040;

	internal const int LibraryWithUnsupportedItemLevelPermissions = 3041;

	internal const int SecurityChange = 3042;

	internal const int ListSchemaChange = 3043;

	internal const int CannotSendNotification = 3044;

	internal const int WebPushNotSupported = 3045;

	internal const int ETagMissMatch = 4001;

	internal const int QueryInvalidDocumentStream = 4002;

	internal const int InvalidRequest = 4004;

	internal const int AccessDenied = 4005;

	internal const int BadArgument = 4006;

	internal const int ItemDoesNotExist = 4007;

	internal const int ChildItemCountExeeded = 4008;

	internal const int MacDocumentCountExceeded = 4009;

	internal const int MaxFolderCountExceeded = 4010;

	internal const int MaxItemCountExceeded = 4011;

	internal const int PathTooLong = 4012;

	internal const int RelationshipNameAlreadExists = 4013;

	internal const int VersionNumberDoesNotMatch = 4014;

	internal const int ItemAlreadyExist = 4015;

	internal const int UploadSessionNotFound = 4016;

	internal const int InvalidSyncToken = 4017;

	internal const int UploadSessionInProgress = 4018;

	internal const int UploadSessionRetry = 4019;

	internal const int StreamInfoUnavailable = 4020;

	internal const int CompoundOperationNotSupported = 4021;

	internal const int ConcurrentUpdateConflict = 4022;

	internal const int ScopeDoesNotExist = 4023;

	internal const int ResyncRequested = 4024;
}
