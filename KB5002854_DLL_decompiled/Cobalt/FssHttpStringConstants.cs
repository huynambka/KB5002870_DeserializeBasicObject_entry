using System.Runtime.InteropServices;

namespace Cobalt;

[StructLayout(LayoutKind.Sequential, Size = 1)]
public struct FssHttpStringConstants
{
	public const string WhoAmI = "WhoAmI";

	public const string ServerTime = "ServerTime";

	public const string Coauth = "Coauth";

	public const string SchemaLock = "SchemaLock";

	public const string ExclusiveLock = "ExclusiveLock";

	public const string Cell = "Cell";

	public const string GetVersions = "GetVersions";

	public const string GetDocMetaInfo = "GetDocMetaInfo";

	public const string LockStatus = "LockStatus";

	public const string EditorsTable = "EditorsTable";

	public const string AmIAlone = "AmIAlone";

	public const string CoauthRequestType = "CoauthRequestType";

	public const string SchemaLockRequestType = "SchemaLockRequestType";

	public const string ExclusiveLockRequestType = "ExclusiveLockRequestType";

	public const string EditorsTableRequestType = "EditorsTableRequestType";

	public const string MetadataKey = "Key";

	public const string MetadataValue = "Value";

	public const string Timeout = "Timeout";

	public const string AllowFallbackToExclusive = "AllowFallbackToExclusive";

	public const string DoNotAddToEditorsTable = "DoNotAddToEditorsTable";

	public const string ExclusiveLockId = "ExclusiveLockID";

	public const string ReleaseLockOnConversionToExclusiveFailure = "ReleaseLockOnConversionToExclusiveFailure";

	public const string SchemaLockId = "SchemaLockID";

	public const string LockId = "LockID";

	public const string ClientId = "ClientID";

	public const string AsEditor = "AsEditor";

	public const string LockType = "LockType";

	public const string LockedBy = "LockedBy";

	public const string CheckOutType = "CheckOutType";

	public const string CheckedOutBy = "CheckedOutBy";

	public const string CoauthStatus = "CoauthStatus";

	public const string ExclusiveLockReturnReason = "ExclusiveLockReturnReason";

	public const string TransitionId = "TransitionID";

	public const string UserName = "UserName";

	public const string UserLogin = "UserLogin";

	public const string UserEmailAddress = "UserEmailAddress";

	public const string UserSipAddress = "UserSIPAddress";

	public const string UserIsAnonymous = "UserIsAnonymous";

	public const string ErrorCode = "ErrorCode";

	public const string ErrorMessage = "ErrorMessage";

	public const string HResult = "HResult";

	public const string Version = "Version";

	public const string VersionTokenData = "VersionTokenData";

	public const string Versions = "Versions";

	public const string MinorVersion = "MinorVersion";

	public const string CorrelationId = "CorrelationId";

	public const string Request = "Request";

	public const string SubRequest = "SubRequest";

	public const string SubRequestData = "SubRequestData";

	public const string Response = "Response";

	public const string SubResponse = "SubResponse";

	public const string SubResponseData = "SubResponseData";

	public const string RequestCollection = "RequestCollection";

	public const string ResponseCollection = "ResponseCollection";

	public const string RequestVersion = "RequestVersion";

	public const string ResponseVersion = "ResponseVersion";

	public const string RequestToken = "RequestToken";

	public const string SubRequestToken = "SubRequestToken";

	public const string Url = "Url";

	public const string UrlIsEncoded = "UrlIsEncoded";

	public const string Interval = "Interval";

	public const string MetaData = "MetaData";

	public const string TestOption = "TestOption";

	public const string ResourceID = "ResourceID";

	public const string ParentFolderResourceId = "ParentFolderResourceID";

	public const string UseResourceId = "UseResourceID";

	public const string HealthScore = "HealthScore";

	public const string IntervalOverride = "IntervalOverride";

	public const string WebUrl = "WebUrl";

	public const string WebUrlIsEncoded = "WebUrlIsEncoded";

	public const string Type = "Type";

	public const string DependsOn = "DependsOn";

	public const string DependencyType = "DependencyType";

	public const string UserAgent = "UserAgent";

	public const string UserAgentClient = "UserAgentClient";

	public const string UserAgentPlatform = "UserAgentPlatform";

	public const string Build = "Build";

	public const string BinaryDataSize = "BinaryDataSize";

	public const string CoalesceHResult = "CoalesceHResult";

	public const string ContainsHotboxData = "ContainsHotboxData";

	public const string HaveOnlyDemotionChanges = "HaveOnlyDemotionChanges";

	public const string Etag = "Etag";

	public const string CreateTime = "CreateTime";

	public const string LastModifiedTime = "LastModifiedTime";

	public const string ModifiedBy = "ModifiedBy";

	public const string CoalesceErrorMessage = "CoalesceErrorMessage";

	public const string SubResponseStreamInvalid = "SubResponseStreamInvalid";

	public const string Coalesce = "Coalesce";

	public const string GetFileProps = "GetFileProps";

	public const string CoauthVersioning = "CoauthVersioning";

	public const string ContentChangeUnit = "ContentChangeUnit";

	public const string ClientFileId = "ClientFileID";

	public const string PartitionId = "PartitionID";

	public const string ExpectNoFileExists = "ExpectNoFileExists";

	public const string BypassLockId = "BypassLockID";

	public const string Versioning = "Versioning";

	public const string VersioningRequestType = "VersioningRequestType";

	public const string Events = "Events";

	public const string Event = "Event";

	public const string Number = "Number";

	public const string IsCurrent = "IsCurrent";

	public const string GetVersionList = "GetVersionList";

	public const string User = "User";

	public const string UserTable = "UserTable";

	public const string UserId = "UserId";

	public const string RestoreVersion = "RestoreVersion";

	public const string Id = "Id";

	public const string VtiBinCellStorageSvc = "_vti_bin/cellstorage.svc/CellStorageService";

	public const string VtiBinCobaltAshx = "_vti_bin/Cobalt.ashx";

	public const string DocUrl = "DocUrl";

	public const string SharepointSoapSchema = "http://schemas.microsoft.com/sharepoint/soap/";

	public const string Success = "Success";

	public const string None = "None";

	public const string CellRequestFail = "CellRequestFail";

	public const string OnExecute = "OnExecute";

	public const string OnSuccess = "OnSuccess";

	public const string OnFail = "OnFail";

	public const string OnNotSupported = "OnNotSupported";

	public const string OnSuccessOrNotSupported = "OnSuccessOrNotSupported";

	public const string DependentOnlyOnNotSupportedRequestGetSupported = "DependentOnlyOnNotSupportedRequestGetSupported";

	public const string DependentOnlyOnSuccessRequestFailed = "DependentOnlyOnSuccessRequestFailed";

	public const string DependentOnlyOnFailRequestSucceeded = "DependentOnlyOnFailRequestSucceeded";

	public const string DependentRequestNotExecuted = "DependentRequestNotExecuted";

	public const string RequestIntervalAttribute = "Interval";

	public const string RequestMetaDataAttribute = "MetaData";

	public const string ServerCorrelationId = "ServerCorrelationId";

	public const string ShouldReturnDisambiguatedFileName = "ShouldReturnDisambiguatedFileName";

	public const string SuggestedFileName = "SuggestedFileName";

	public const string FileOperation = "FileOperation";

	public const string Rename = "Rename";

	public const string Delete = "DeleteFile";

	public const string NewFileName = "NewFileName";

	public const string DestinationFolderResourceId = "DestinationFolderResourceId";

	public const string DestinationFolderPath = "DestinationFolderPath";

	public const string DocId = "DocId";

	public const string OriginatorId = "OriginatorId";

	public const string OnlyIfAllEditorsSupportRename = "OnlyIfAllEditorsSupportRename";

	public const string ClientPersistableFileId = "ClientPersistableFileId";

	public const string Properties = "Properties";

	public const string PropertyGet = "PropertyGet";

	public const string PropertyEnumerate = "PropertyEnumerate";

	public const string GeneralOperation = "General";

	public const string GeneralOperationRequestType = "GeneralRequestType";

	public const string Capabilities = "Capabilities";

	public const string MajorVersionNumber = "MajorVersionNumber";

	public const string MinorVersionNumber = "MinorVersionNumber";

	public const string DiagnosticOptions = "DiagnosticOptions";

	public const string EnableLogging = "EnableLogging";

	public const string GetBuildNumber = "GetBuildNumber";

	public const string GetTelemetryInfo = "GetTelemetryInfo";

	public const string CachePerformanceTrace = "CachePerformanceTrace";

	public const string CachedPerformanceTraceKey = "CachedPerformanceTraceKey";

	public const string PerformanceTraceType = "PerformanceTraceType";

	public const string PerformanceTraceEventThresholdMsec = "PerformanceTraceEventThresholdMsec";

	public const string ForcedRequestBatchFailures = "ForcedRequestBatchFailures";

	public const string VerbosityLevel = "VerbosityLevel";

	public const string EnableLoggingTags = "EnableTags";

	public const string LoggingTag = "Tag";

	public const string LoggingTagId = "Id";

	public const string LoggingContent = "LogContent";

	public const string TelemetryInfo = "TelemetryInfo";

	public const string BuildNumber = "BuildNumber";

	public const string GenericRequestPropertiesOption = "GenericProperties";

	public const string GenericRequestPropertyElement = "Property";

	public const string PropertyId = "Id";

	public const string PropertyValue = "Value";
}
