namespace Microsoft.Vroom.Helpers;

public static class Constants
{
	public const string AadObjectIdKey = "oid";

	public const string AdditionalConstraints = "AdditionalConstraints";

	public const string AppAssertedMsServiceProtocolName = "app_asserted_user_msservice_v1";

	public const string AppAssertedProtocolName = "app_asserted_user_v1";

	public const string Authorization = "Authorization";

	public const string AuthorizationIdentityNotFound = "Authorization_IdentityNotFound";

	public const string AuthTokenRequestParameter = "authToken";

	public const string CacheAccessLevel = "CacheAccessLevel";

	public const string CacheEncryptionSecretKey = "cacheEncryptionSecretKey";

	public const string CacheEntryAgeInMilliseconds = "AgeInMilliSeconds";

	public const string CacheKey = "CacheKey";

	public const string ClientWorkloadParameterName = "clientWorkload";

	public const string ConnectionClosed = "ConnectionClosed";

	public const string DocumentsCount = "DocumentsCount";

	public const string DocIdNotFound = "DocIdNotFound";

	public const string EmptyUserId = "EmptyUserId";

	public const string ErrorCode = "ErrorCode";

	public const string ErrorInvalidIdMalformed = "ErrorInvalidIdMalformed";

	public const string FarmIdQueryStringParameter = "farmId";

	public const string FarmLabelQueryStringParameter = "farmLabel";

	public const string FeatureNotFlighted = "FeatureNotFlighted";

	public const string InvalidSmtp = "InvalidSmtp";

	public const string LpcVersionOverride = "LivePersonaCardVersionOverride";

	public const string LpcLocalVersionOverride = "localhost";

	public const string LpcLocalVersionLivePersonaCardResourceKeyPrefix = "livepersonacard";

	public const string LpcLocalVersionLivePersonaCardResourceUrl = "https://localhost:3333/assets/livepersonacard.js";

	public const string LpcLocalVersionLivePersonaCardStringsResourceKeyPrefix = "livepersonacardstrings";

	public const string LpcLocalVersionLivePersonaCardStringsResourceUrl = "https://localhost:3333/assets/livepersonacardstrings.js";

	public const string MemoizeResultSource = "MemoizeResultSource";

	public const string NotFound = "NotFound";

	public const string NotFoundNoAadIdAndSmtp = "NotFound_NoSmtpAndAadId";

	public const string NotFoundEham = "NotFound_Eham";

	public const string NoContent = "NoContent";

	public const string BadRequest = "BadRequest";

	public const string OfficeGraphDisabled = "OfficeGraphDisabled";

	public const string QueryType = "QueryType";

	public const string LokiContext = "LokiContext";

	public const string RetryAfterHeaderName = "Retry-After";

	public const string PersonaType = "PersonaType";

	public const string HintedPersonaType = "HintedPersonaType";

	public const string RequestIdRequestParameter = "requestId";

	public const string SecurityTokenExpired = "SecurityTokenExpired";

	public const string AuthException = "AuthException";

	public const string SecurityTokenException = "SecurityTokenException";

	public const string SharePointMySiteNotFound = "SharePointMySiteNotFound";

	public const string SharePountUrlType = "SharePountUrlType";

	public const string TargetAadObjectId = "TargetAadObjectId";

	public const string SpoUrl = "SpoUrl";

	public const string UnresolvedSmtp = "UnableToResolveSmtp";

	public const string UnresolvedPersona = "UnresolvedPersona";

	public const string UnsupportedViewType = "UnsupportedViewType";

	public const string UserInfoReadyDuration = "UserInfoReadyDuration";

	public const string TelephoneProtocol = "tel:";

	public const string CiscoTelephoneProtocol = "ciscotel:";

	public const string ImProtocol = "sip:";

	public const string CiscoImProtocol = "ciscoim:";

	public const string CacheName = "CacheName";

	public const string ProviderServiceName = "ProviderServiceName";

	public const string ConsumerUser = "ConsumerUser";

	public const string ScenarioContextPersonaDisplayNameKey = "PersonaDisplayName";

	public const string ScenarioContextInvalidateCacheKey = "InvalidateCache";

	public const string LpcClientValue = "LPC";

	public const string StorageException = "StorageException";

	public const string NullStorageAccount = "NullStorageAccount";

	public const string ResponsePropertiesToLog = "ResponsePropertiesToLog";

	public const string GraphRequestDiagnosticsId = "x-ms-ags-diagnostic";

	public const string GraphRequestDiagnostics = "GraphDiagnostics";

	public const string GraphRequestTimestampId = "date";

	public const string GraphRequestTimestamp = "GraphRequestTimestamp";

	public const string GraphRequestDurationId = "Duration";

	public const string GraphRequestDuration = "GraphRequestDuration";

	public const string NotPrivateDl = "NotPrivateDistributionList";

	public const string NotGroupOrDl = "PersonaNotGroupOrDistributionList";

	public const string StiTokenNull = "StiTokenNull";

	public const string RecipientTypeDetails = "RecipientTypeDetails";

	public const string UserReleaseTrack = "UserReleaseTrack";

	public const string RootCorrelationId = "RootCorrelationId";

	public const string CorrelationId = "CorrelationId";

	public const string TenantDoesNotHaveSpoLicense = "TenantDoesNotHaveSpoLicense";

	public const string InvalidCallForConsumerContext = "InvalidCallForConsumerContext";

	public const string AcceptHeaderKey = "Accept";

	public const string UserAgentHeaderKey = "user-agent";

	public const string UserHostAddress = "user-host-address";

	public const string MailBoxAnchorHeaderKey = "X-AnchorMailbox";

	public const string PreferHeaderKey = "Prefer";

	public const string IfNoneMatchHeaderName = "If-None-Match";

	public const string EtagHeaderName = "ETag";

	public const string CalculatedBeTargetPropertyName = "CalculatedBETarget";

	public const string CalculatedBeTargetHeaderName = "X-CalculatedBETarget";

	public const string ServerHeaderName = "Server";

	public const string DataSourceRequestId = "request-id";

	public const string ClientRequestIdHeaderKey = "client-request-id";

	public const string ScenarioTagHeaderKey = "ScenarioTag";

	public const string ContentTypeJson = "application/json";

	public const string ContentTypeJsonOdataVerbose = "application/json;odata=verbose";

	public const string ContentTypeJsonOdataVerboseUtf8 = "application/json;odata=verbose;charset=utf-8";

	public const string ContentTypeJsonOdataMetadataMinimal = "application/json;odata.metadata=minimal";

	public const string ContentTypeBinary = "application/octet-stream";

	public const string OutboundRequestDurationHeaderName = "X-OutboundRequestDuration";

	public const string RateLimitLimitHeaderName = "Rate-Limit-Limit";

	public const string RateLimitRemainingHeaderName = "Rate-Limit-Remaining";

	public const string RateLimitResetHeaderName = "Rate-Limit-Reset";

	public const string QoSTypePropertyName = "QoSType";

	public const string QoSTypeOutbound = "Outbound";

	public const string ReleaseTrackStagedRollout = "StagedRollout";

	public const string ReleaseTrackStagedRolloutOne = "StagedRolloutOne";

	public const string ReleaseTrackStagedRolloutTwo = "StagedRolloutTwo";

	public const string ReleaseTrackFirstRelease = "FirstRelease";

	public const string ReleaseTrackDogfood = "Dogfood";

	public const string ReleaseTrackCompass = "Compass";

	public const string ReleaseTrackNone = "None";

	public const string ResponseSizeBytesPropertyName = "ResponseSizeBytes";

	public const string ExternalCorrelationIdPropertyName = "ExternalCorrelationId";

	public const string WorkloadPropertyName = "Workload";

	public const string OutboundRequestDurationPropertyName = "PlainOutboundRequestDurationMS";

	public const string StatusCodePropertyName = "StatusCode";

	public const string MethodPropertyName = "Method";

	public const string RateLimitLimitPropertyName = "RateLimitLimit";

	public const string RateLimitRemainingPropertyName = "RateLimitRemaining";

	public const string RateLimitResetPropertyName = "RateLimitReset";

	public const string WebServerPropertyName = "WebServer";

	public const string MsGraphErrorCodePropertyName = "MsGraphErrorCode";

	public const string ExternalErrorPropertyName = "ExternalError";

	public const string OlsPersonaIdQueryStringParameter = "olsPersonaId";

	public const string SmtpQueryStringParameter = "smtp";

	public const string AadObjectIdQueryStringParameter = "aadObjectId";
}
