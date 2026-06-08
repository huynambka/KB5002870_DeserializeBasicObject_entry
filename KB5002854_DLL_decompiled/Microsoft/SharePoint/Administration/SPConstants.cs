using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPConstants
{
	internal const string CellStorageCaller = "CellStorageCaller";

	internal const string CellStorageCallerCobalt = "Cobalt";

	internal const string CellStorageCallerWAC = "WAC";

	internal const string CobaltRequestUsageDataKey = "CobaltRequestUsageData";

	internal const string RequestUsagePerfNetworkKey = "PerfNetInfo";

	internal const string FileSyncRequestDataKey = "FileSyncRequestData";

	internal const string FileSyncResponseDataKey = "FileSyncResponseData";

	internal const string WopiRequestKey = "WopiRequest";

	internal const string CompleteRequestWasCalledKey = "CompleteRequestWasCalled";

	internal const string PerfStatsResponseWriteDurationMs = "RWD";

	internal const string PerfStatsResponseAsyncWriteDurationMs = "AWD";

	internal const string PerfStatsResponseNonOverlappedWriteDurationMs = "NWD";

	internal const string PerfStatsCobaltStreamReadDurationMs = "CRD";

	internal const string PerfStatsCobaltStreamNonOveralppedReadDurationMs = "NRD";

	internal const string PerfStatsBytesWrittenToClient = "BWTC";

	internal const string PerfStatsFillJunkArrayDurationMs = "FAD";

	internal const string PerfStatsPerformanceTrace = "PFT";

	internal const string PerfStatsFirstByteReadDurationMs = "FRD";

	internal const string PerfStatsFirstByteWrittenDurationMs = "FWD";

	internal const string PerfStatsParallelUploadMetrics = "PUM";

	internal const string PrefetchStreamItem = "prefetchStream";

	internal const string PrefetchDisposeStreamItem = "prefetchStreamToDispose";

	internal const string PerfStatsRequestTimelineMs = "requestTimelineMs";

	internal const string PerfStatsRequestTimelineForModules = "requestTimeForModules";

	internal const string ApplicationName = "Microsoft SharePoint Foundation";

	internal const string ApplicationNameShort = "SharePoint Foundation";

	internal const string ApplicationVersion = "2010";

	internal const string IisInstanceIdKey = "INSTANCE_ID";

	internal const int InvalidIisInstanceId = -1;

	internal const int InvalidZoneId = -1;

	internal const int DefaultOrphanedODBSitesRetention = 30;

	internal const int MaxOrphanedODBSitesRetention = 3650;

	internal const string CredentialValueName = "CredentialKeyDPEnt";

	internal const string CredentialValueNameNoEntropy = "CredentialKeyDP";

	internal const string CredentialValueNameOld = "CredentialKey";

	internal const string RequestFromAstoria = "Microsoft.SharePoint.Linq.DataService";

	internal const string EndpointPathAndQuery = "Microsoft.SharePoint.Linq.DataService.OriginalPathAndQuery";

	internal const int MaxTPTextLength = 255;

	internal const int VServerFriendlyNameMaxLength = 64;

	internal const int MappedUrlPrefixMaxLength = 256;

	internal const int CharsetEncodingMaxLength = 128;

	internal const int TimerJobNameMaxLength = 255;

	internal const int TimerWebAppNameMaxLength = 255;

	internal const int TimerErrorMessageMaxLength = 1000;

	internal const int TimerDatabaseNameMaxLength = 128;

	internal const string FarmUserKey = "WSSFarmUser";

	internal const string FarmPasswordKey = "WSSFarmPassword";

	internal const string WMSDEInstanceName = "Sharepoint";

	internal const string WYukonInstanceName = "Microsoft##SSEE";

	internal const string WYukonDataSource = "np:\\\\.\\pipe\\MSSQL$Microsoft##SSEE\\sql\\query";

	internal const string DatabaseOwnerRole = "db_owner";

	internal const string DatabaseAccessAdminRole = "db_accessadmin";

	internal const string SPReadOnlyRole = "SPReadOnly";

	internal const string SPDataAccessRole = "SPDataAccess";

	internal const string SPDataAdminRole = "SPDataAdmin";

	internal const string SPSchemaAdminRole = "SPSchemaAdmin";

	internal const string SPServerAdminRole = "SPServerAdmin";

	internal const int DeletedConcurrencyError = 50002;

	internal const int UpdatedConcurrencyError = 50003;

	internal const int NotLockOwnerError = 50004;

	internal const int DatabaseCapacityError = 50005;

	internal const int DuplicateNoZoneUrlError = 50101;

	internal const int DuplicateIntranetUrlError = 50102;

	internal const int DuplicateExtranetUrlError = 50103;

	internal const int DuplicateCustomUrlError = 50104;

	internal const int ClassGuidsOutOfSync = 50105;

	internal const int ZoneMaxValue = 4;

	internal const string V2PropertiesKey = "V2Properties";

	internal const string V2UsedHostHeaderModeKey = "V2UsedHostHeaderMode";

	internal const int DefaultScriptCommandTimeout = 300;

	internal const int DefaultTokenTimeOutInMinutes = 1440;

	internal const int DefaultDynamicClaimCacheTimeOutInMinutes = 5;

	internal const uint DefaultSiteMasterValidationIntervalInHours = 24u;

	internal const uint MaxTenantStoreValueLength = 100000u;

	internal const uint MaxSiteSubscriptionSettingsValueLength = 5000u;

	internal const int WorkflowCPUThrottle = 70;

	internal const int WorkflowEventDeliveryBatchSize = 100;

	internal const int WorkflowEventDeliveryThrottle = 15;

	internal const int WorkflowTimeoutMinutes = 5;

	internal const int DefaultDaysBeforeExpiryToChangePassword = 2;

	internal const int DefaultDaysBeforeChangeToEmail = 5;

	internal const int DefaultPasswordChangeGuardTime = 45;

	internal const int DefaultMaxTriesToChangePassword = 5;

	internal const int DefaultDaysBeforePasswordExpirationToSendEmail = 10;

	internal const int DefaultWorkItemBatchSize = 100;

	internal const int DefaultWorkItemThrottle = 0;

	internal const int DefaultSqlCommandTimeout = 0;

	internal const int DefaultMaxItemsPerThrottledOperation = 5000;

	internal const int AllowedMinimumItemsPerThrottledOperation = 2000;

	internal const int DefaultMaxItemsPerThrottledOperationOverride = 20000;

	internal const int DefaultMaximumQueryLookupFields = 12;

	internal const int DefaultMaxListItemRowStorage = 1;

	internal const int DefaultCascadeDeleteMaximumItemLimit = 1000;

	internal const int DefaultCascadeDeleteTimeoutMultiplier = 120;

	internal const double DefaultWarningAndMaximumRatio = 0.6;

	internal const int DefaultWarningListItems = 3000;

	internal const uint DefaultUnThrottleWindowStartHour = 22u;

	internal const uint DefaultUpgradeReminderDelay = 30u;

	internal const string DefaultFormTemplate = "ListForm";

	internal const string DefaultCSRFormTemplate = "CSRListForm";

	internal const int MaximumFileSizeDefault = 10240;

	internal const int LargeObjectCLRSize = 64320;

	internal const int LargeFileSQLSize = 5209920;

	internal const int SQLLockEscalateLimit = 4500;

	internal const int FileReadChunkSize = 64320;

	internal const int FileWriteChunkSize = 64320;

	internal const int MaxFileWriteChunkSize = 2097152;

	internal const int PreviewParitionMaxFileSizeForSQLWrite = 262144;

	internal const int FileStreamMinDrainSize = 0;

	internal const int FileStreamMaxDrainSize = 62914560;

	internal const int FileDrainMaxBytesPerSecond = 4473924;

	internal const int DrainingBatchSize = 60;

	internal const int DrainTimeout = 60000;

	internal const int DrainVerifyDOP = 10;

	internal const long DrainMemoryUsage = 314572800L;

	internal const long FeatureCacheHighWaterMark = 10485760L;

	internal const long FeatureCacheLowWaterMark = 5242880L;

	internal const int FeatureCacheTrimInterval = 180000;

	internal const string BrowserUserAgent = "Mozilla";

	internal const string OServerRootRegistryKey = "Software\\Microsoft\\Office Server\\16.0";

	internal const string InstallPathRootRegistryKeyName = "InstallPathRoot";

	internal const string WSSRootRegistryKey = "Software\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS";

	internal const string ServicesRegistryKeyName = "Services";

	internal const string ServiceProxiesRegistryKeyName = "ServiceProxies";

	internal const string SolutionIdRegistryName = "SolutionId";

	internal const string ServiceNameRegistryName = "ServiceName";

	internal const string ServiceInstanceNameRegistryName = "ServiceInstanceName";

	internal const string ServiceProxyNameRegistryName = "ServiceProxyName";

	internal const string AssemblyQualifiedNameRegistryName = "AssemblyQualifiedName";

	internal const string ComponentsToRegisterRegistryName = "ComponentsToRegister";

	internal const string SecurityRegistryKeyName = "ResourcesToSecure";

	internal const string ResourceTypeRegistryName = "ResourceType";

	internal const string ResourceNameRegistryName = "ResourceName";

	internal const string SecurityGroupRegistryName = "SecurityGroup";

	internal const string PermissionsRegistryName = "Permissions";

	internal const string SingleBoxOnlyRegistryName = "SingleBoxOnly";

	internal const string DataPathRegistryName = "DataPath";

	internal const int SqlServerAndInstanceMaxLength = 135;

	internal const int SqlDatabaseNameMaxLength = 128;

	internal const int SqlLoginMaxLength = 128;

	internal const int SqlPasswordMaxLength = 128;

	internal const string AuthTypeIisServerVariable = "AUTH_TYPE";

	internal const string AuthUserIisServerVariable = "AUTH_USER";

	internal const string AuthForceWindowsModeIisServerVariable = "AUTH_FORCE_WINDOWS_MODE";

	internal const string AuthForceWindowsModeIgnoreCacheIisServerVariable = "AUTH_FORCE_WINDOWS_MODE_NOCACHE";

	internal const string HttpAuthorizationIisServerVariable = "HTTP_AUTHORIZATION";

	internal const string QueryStringIisServerVariable = "QUERY_STRING";

	internal const string LogonUserIisServerVariable = "LOGON_USER";

	internal const string RemotePortIisServerVariable = "REMOTE_PORT";

	internal const string ForcedAuthenticationForCacheIisItem = "ForcedSignout";

	internal const string HttpSessionStateIdKey = "HttpSessionState.SessionID";

	internal const string CurrentThreadUserLoginKey = "SPThreadContext.UserLogin";

	internal const string CurrentThreadUserKey = "SPThreadContext.UserKey";

	internal const string CurrentThreadShrinkMessageKey = "SPThreadContext.ShrinkMessageKey";

	internal const string BrowserCEIPEnabledProperty = "BSqmEnabled";

	internal const int CoauthoringMinAuthors = 2;

	internal const int CoauthoringMaxAuthors = 99;

	internal const int DefaultCoauthoringVersionPeriod = 30;

	internal const string NoRibbonRenderProperty = "x-noribbon";

	internal const string Header_MinimizeProcessing = "x-minimizeprocessing";

	internal const string SiteCollectionPlaceHolder = "~sitecollection";

	internal const string SitePlaceHolder = "~site";

	internal const int DefaultRefCountTrackingMaxCallStacks = 32;

	internal const int DefaultSMTPTimeoutInSeconds = 90;

	internal const string ContentAppPermissionProviderTypeId = "f81d8446-53a4-4752-a2d4-834f87a2e267";

	internal const string BdcConnectionAppPermissionProviderTypeId = "387db76f-037d-489b-b8f7-905ccf8adb9c";

	internal const string LayoutsRoot = "/_layouts/";

	internal const string LayoutsRootRelative = "_layouts/";

	internal const string ControlTemplates = "_controltemplates";

	internal const string ControlTemplatesRootRelative = "_controltemplates/";

	internal const string ControlTemplatesRoot = "/_controltemplates/";

	public const long MaxSiteQuotaMB = 26214400L;

	public const long MaxSiteQuotaWarningMB = 25574400L;

	internal const long MaxODBSiteQuotaMB = 5242880L;

	internal const long BytesInMB = 1048576L;

	internal const long MaxSiteQuotaBytes = 27487790694400L;

	internal const long MaxSiteQuotaWarningBytes = 26816702054400L;

	internal const int MaxDomainNameSize = 255;

	internal const string ContextInfoRESTfulRequestAlias = "contextinfo";

	internal const string SampleUrlWeb = "{apiroot}/web";

	internal const string SampleUrlListCollection = "{apiroot}/web/lists";

	internal const string SampleUrlList = "{apiroot}/web/lists({listid})";

	internal const string SampleUrlSite = "{apiroot}/site";

	internal const string SampleUrlWorkflowTemplateCollection = "{apiroot}/web/workflowtemplates";

	internal const string SampleUrlWorkflowTemplate = "{apiroot}/web/workflowtemplates({workflowtemplateid})";

	internal const string SampleUrlNavigationNodeCollection = "{apiroot}/web/navigation/quicklaunch";

	internal const string SampleUrlNavigationNode = "{apiroot}/web/navigation/getnodebyid({navigationnodeid})";

	internal const string SampleUrlNavigation = "{apiroot}/web/navigation";

	internal const string SampleUrlWebTemplateCollection = "{apiroot}/web/GetAvailableWebTemplates({languageid},{includecrosslanguage})";

	internal const string SampleUrlWebTemplate = "{apiroot}/web/GetAvailableWebTemplates({languageid},{includecrosslanguage})/getbyname({templatename})";

	internal const string SampleUrlMigrationJobStatus = "{apiroot}/migration/GetMigrationJobStatus(({JobId})";

	internal const string SampleUrlMigrationJobStatusCollection = "{apiroot}/migration/GetMigrationJobStatus(({JobId})";

	internal const string SampleUrlLimitedWebPartManager = "{apiroot}/web/getfilebyserverrelativeurl({FileRelativeUrl})/GetLimitedWebPartManager({PersonalizationScopeId})";

	internal const string SampleUrlUtility = "{apiroot}/SP_Utilities_Utility";

	internal const string SampleUrlWebProxy = "{apiroot}/SP_WebProxy";

	internal const string SampleUrlWebPartDefinitionCollection = "{apiroot}/web/getfilebyserverrelativeurl({FileRelativeUrl})/GetLimitedWebPartManager({PersonalizationScopeId})/WebParts";

	internal const string SampleUrlWebPartDefinition = "{apiroot}/web/getfilebyserverrelativeurl({FileRelativeUrl})/GetLimitedWebPartManager({PersonalizationScopeId})/WebParts/getbyid({webpartdefid})";

	internal const string SampleUrlWebInformationCollection = "{apiroot}/web/WebInfos";

	internal const string SampleUrlWebInformation = "{apiroot}/web/webinfos({webid})";

	internal const string SampleUrlViewCollection = "{apiroot}/web/lists({listid})/Views";

	internal const string SampleUrlView = "{apiroot}/web/lists({listid})/Views({viewid})";

	internal const string SampleUrlViewFieldCollection = "{apiroot}/web/lists({listid})/Views({viewid})/ViewFields";

	internal const string SampleUrlGroupCollection = "{apiroot}/web/sitegroups";

	internal const string SampleUrlGroup = "{apiroot}/web/sitegroups({groupid})";

	internal const string SampleUrlUserCollection = "{apiroot}/web/sitegroups({groupid})/users";

	internal const string SampleUrlUser = "{apiroot}/web/sitegroups({groupid})/users({loginname})";

	internal const string SampleUrlUserCustomActionCollection = "{apiroot}/web/UserCustomActions";

	internal const string SampleUrlUserCustomAction = "{apiroot}/web/UserCustomActions({usercustomactionid})";

	internal const string SampleUrlRegionalSettings = "{apiroot}/web/RegionalSettings";

	internal const string SampleUrlTimeZoneCollection = "{apiroot}/web/RegionalSettings/TimeZones";

	internal const string SampleUrlTimeZone = "{apiroot}/web/RegionalSettings/TimeZones({timzoneid})";

	internal const string SampleUrlThemeInfo = "{apiroot}/web/ThemeInfo";

	internal const string SampleUrlListTemplateCollection = "{apiroot}/web/ListTemplates";

	internal const string SampleUrlListTemplate = "{apiroot}/web/ListTemplates({templatename})";

	internal const string SampleUrlSiteUpgradeInfo = "{apiroot}/site/UpgradeInfo";

	internal const string SampleUrlRoleDefinitionCollection = "{apiroot}/web/roledefinitions";

	internal const string SampleUrlRoleDefinition = "{apiroot}/web/roledefinitions({roledefinitionid})";

	internal const string SampleUrlRoleAssignmentCollection = "{apiroot}/web/RoleAssignments";

	internal const string SampleUrlRoleAssignment = "{apiroot}/web/RoleAssignments({principalid})";

	internal const string SampleUrlRoleDefinitionBindingCollection = "{apiroot}/web/RoleAssignments({principalid})/RoleDefinitionBindings";

	internal const string SampleUrlRelatedFieldCollection = "{apiroot}/web/lists({listid})/GetRelatedFields()";

	internal const string SampleUrlRelatedField = "{apiroot}/web/lists({listid})/GetRelatedFields()/GetByFieldId({fieldid})";

	internal const string SampleUrlRecycleBinItemCollection = "{apiroot}/web/RecycleBin";

	internal const string SampleUrlRecycleBinItem = "{apiroot}/web/RecycleBin({recyclebinitemid})";

	internal const string SampleUrlPropertyValues = "{apiroot}/web/AllProperties";

	internal const string SampleUrlListItemCollection = "{apiroot}/web/lists({listid})/getitems({query})";

	internal const string SampleUrlListItemEntityCollection = "{apiroot}/web/lists({listid})/items";

	internal const string SampleUrlListItem = "{apiroot}/web/lists({listid})/items({itemid})";

	internal const string SampleUrlSererSettings = "{apiroot}/sp_serversettings";

	internal const string SampleUrlLanguage = "{apiroot}/sp_serversettings.getglobalinstalledlanguages({compatibilitylevel})";

	internal const string SampleUrlInformationRightsManagementSettings = "{apiroot}/web/lists({listid})/InformationRightsManagementSettings";

	internal const string SampleUrlInformationRightsManagementFileSettings = "{apiroot}/web/folders/getbyurl({folderrelativeurl})/files/getbyurl({filerelativeurl})/InformationRightsManagementSettings";

	internal const string SampleUrlFormCollection = "{apiroot}/web/lists({listid})/forms";

	internal const string SampleUrlForm = "{apiroot}/web/lists({listid})/forms({formid})";

	internal const string SampleUrlFolderCollection = "{apiroot}/web/folders";

	internal const string SampleUrlFolder = "{apiroot}/web/folders/getbyurl({folderrelativeurl})";

	internal const string SampleUrlFileCollection = "{apiroot}/web/folders/getbyurl({folderrelativeurl})/files";

	internal const string SampleUrlFile = "{apiroot}/web/folders/getbyurl({folderrelativeurl})/files/getbyurl({filerelativeurl})";

	internal const string SampleUrlFileVersionCollection = "{apiroot}/web/folders/getbyurl({folderrelativeurl})/files/getbyurl({filerelativeurl})/versions";

	internal const string SampleUrlFileVersion = "{apiroot}/web/folders/getbyurl({folderrelativeurl})/files/getbyurl({filerelativeurl})/versions({versionid})";

	internal const string SampleUrlFieldStringValues = "{apiroot}/web/lists({listid})/items({itemid})/fieldvaluesashtml";

	internal const string SampleUrlFieldCollection = "{apiroot}/web/lists({listid})/fields";

	internal const string SampleUrlField = "{apiroot}/web/lists({listid})/fields({fieldid})";

	internal const string SampleUrlFeatureCollection = "{apiroot}/web/features";

	internal const string SampleUrlFeature = "{apiroot}/web/features({featureid})";

	internal const string SampleUrlEventReceiverDefinitionCollection = "{apiroot}/web/eventreceivers";

	internal const string SampleUrlEventReceiverDefinition = "{apiroot}/web/eventreceivers({eventreceiverid})";

	internal const string SampleUrlContentTypeCollection = "{apiroot}/web/lists({listid})/contenttypes";

	internal const string SampleUrlContentType = "{apiroot}/web/lists({listid})/contenttypes({contenttypeid})";

	internal const string SampleUrlFieldLinkCollection = "{apiroot}/web/lists({listid})/contenttypes({contenttypeid})/fieldlinks";

	internal const string SampleUrlFieldLink = "{apiroot}/web/lists({listid})/contenttypes({contenttypeid})/fieldlinks({fieldlinkid})";

	internal const string SampleUrlChangeCollection = "{apiroot}/web/getchanges({changequery})";

	internal const string SampleUrlSharedWithUserCollectionn = "{apiroot}/web/getchanges({changequery})/SharedWithUsersHint";

	internal const string SampleUrlFileVersionEventCollection = "{apiroot}/web/lists({listid})/VersionEvents";

	internal const string SampleUrlBasePermissions = "{apiroot}/web/lists({listid})/effectivebasepermissions";

	internal const string SampleUrlAttachmentCollection = "{apiroot}/web/lists({listid})/items({itemid})/attachmentfiles";

	internal const string SampleUrlAttachment = "{apiroot}/web/lists({listid})/items({itemid})/attachmentfiles({filename})";

	internal const string SampleUrlAppCollection = "{apiroot}/web/apptiles";

	internal const string SampleUrlHubSites = "{apiroot}/HubSites";

	internal const string SampleUrlHubSite = "{apiroot}/HubSites/HubSite({id})";

	internal const int DefaultCorporateCuratedGalleryAppQueryInterval = 1800;

	internal const string AudienceUriString = "urn:schemas-microsoft-com:sharepoint:service";

	internal const string LocalhostString = "localhost";

	internal const string Send401ForceAuthenticationContextItemKey = "Send401ForceAuthenticationContextItemKey";

	internal const string NegativeSiteMapContextItemPrefix = "NegativeSiteMap.";

	internal const string SharePointSystemAccountName = "SHAREPOINT\\system";

	internal const string SharePointSystemAccountSid = "S-1-0-0";

	internal const int DefaultDenyPermissionsMaskRefreshInMinutes = 1440;

	internal const int DefaultSiteSubscriptionCacheRefreshInMinutes = 60;

	internal const int DefaultPersonalSiteQuotaRefreshInMinutes = 1440;

	internal const string O365CommunityEndpoint = "http://community.office365.com/{0}/default.aspx";

	internal const string OfficeSupportUrl = "http://office.microsoft.com/{0}/support";

	internal const string CommunitySearchEndpoint = "https://communitysearch-public.sharepoint.com";

	internal const string PunycodePrefix = "xn--";

	internal const string ServerFilenameRenameToken_Percent = "\u200b％";

	internal const string ClientFilenameTokenDecoded_Percent = "%";

	internal const string ClientFilenameTokenEncoded_Percent = "%25";

	internal const string ServerFilenameRenameToken_Punt = "\u200b＃";

	internal const string ClientFilenameTokenDecoded_Punt = "#";

	internal const string ClientFilenameTokenEncoded_Punt = "%23";

	internal const string ServiceName = "CircuitBreaker";

	internal const int MaxCBServiceWaitSeconds = 180;

	internal const string CBServiceKeyPath = "SYSTEM\\CurrentControlSet\\services";

	internal const string StartState = "Start";

	internal const uint MaxPageSizeForSiteQuery = 5000u;

	internal const string AllowListPrefix = "allow:";

	internal const string DenyListPrefix = "deny:";

	internal const int MaxDomainCounts = 30;

	internal const int MaxDomainCountsV2 = 60;

	internal const int MaxDomainCountsForTenant = 1000;

	internal const int DefaultFileStoreUploadBufferBlockSize = 12582912;

	internal const int DefaultFileStoreUploadBufferLength = 10;

	internal const int DefaultFileStoreMemoryBudgetForTemporaryBufferAllocations = 16777216;

	internal const int DefaultFileStoreAlwaysInMemoryThresholdForTemporaryBufferAllocations = 1048576;

	internal const int DefaultFileStoreSizeThresholdForTrackingTemporaryBufferAllocations = 12288;

	internal const int DefaultFileStoreMaxPerRequestParallelSqlBlobReads = 10;

	internal const int DefaultFileStoreMaxPerRequestParallelRbsBlobReads = 10;

	internal const int DefaultFileStoreStreamPrefetchSize = 25165824;

	internal const int DefaultFileStoreAltStreamPrefetchSize = 16777216;

	internal const int DefaultFileStoreBlobIndexBranchingFactor = 800;

	internal const int DefaultFileStoreBlobIndexKeySize = 24;

	internal const int DefaultFileStoreBlobIndexValueSize = 82;

	internal const int DefaultFileStoreSqlIndexBlobTargetSize = 65536;

	internal const int DefaultFileStoreAbsIndexBlobTargetSize = 1048576;

	internal const int DefaultTransmitBufferSize = 1048576;

	internal const string PeoplePickerSearchReplicatedMasterSIDPropertyName = "msexchmasteraccountsid";

	internal const int StreamIdIndexWordSSR = 0;

	internal const int StreamIdIndexPowerPointSSR = 0;

	internal const int StreamIdIndexVisioSSR = 0;

	internal const int StreamIdIndexExcelSSR = 1;

	internal const string StreamScopeForSSRFetch = "/preview/";

	internal const string PreFetchAndCacheSSR = "usecachedssr";

	internal const string PrefetchAndCacheSSRCorrelationId = "prefetchSSRCorrelationId";

	internal const uint MaxSupportedSSRSizeForCache = 2097152u;

	internal const long AMSIContentSizeLimitSystemMax = 1073741824L;

	internal const long AMSIContentSizeLimitDefault = 1073741824L;

	internal const string WOPIDiagnosticsDataHeader = "X-WOPI-Diagnostics";

	internal const string WOPIDiagnosticsDataKey = "WOPIDiagnosticsDataKey";

	internal const string WOPINoEmitNavInfo = "WOPINoEmitNavInfo";

	internal const string SSRCacheHitStatus = "SSRCacheHitStatus";

	internal const string SSRFoundInCache = "SSRFoundInCache";

	internal const string SSRFoundInStoreButNotInCache = "SSRFoundInStoreButNotInCache";

	internal const string SSRNotFoundInStoreAndCache = "SSRNotFoundInStoreAndCache";

	internal static readonly string SharePointErrorHeader = "SharePointError";

	internal static readonly string ConfigDbKeyName = SPUtilityInternal.VKEY_FPSEV3ConfigDb;

	internal static readonly string SharePointConfigurationKeyName = SPUtilityInternal.VKEY_FPSEVer;

	internal static readonly string FarmAdminKeyName = SPUtilityInternal.VKEY_FPSEFarmAdmin;

	internal static readonly string ApplicationCredentialKeyName = SPUtilityInternal.VKEY_FPSEVerSecureGlobal;

	internal static readonly string AllUnassignedWebSiteHostName = "SharePoint";

	internal static readonly string AdminObjectName = "WSS_Administration";

	internal static readonly string DefaultAdminContentDbName = "WSS_AdminContent";

	internal static readonly string FarmAdministratorsGroupId = "Farm Administrators";

	internal static readonly string DelegatedAdministratorsGroupId = "Delegated Administrators";

	internal static readonly string AdminSiteName = "SharePoint Central Administration v4";

	internal static readonly string AdminSiteNamePreviousVersion = "SharePoint Central Administration v3";

	internal static readonly string SharePointDefaultWebAppName = "SharePoint - {0}{1}";

	internal static readonly int MaxFileAccessAttempts = 10;

	internal static readonly int DefaultMaxAuditLogTrimmingRetention = 30;

	internal static readonly int MaxAuditLogRetentionInDays = 90;

	internal static readonly int MaxFileAccessDelay = 1000;

	internal static readonly string ConfigDbDsn2ValueName = "dsn2";

	internal static readonly string ConfigDbDsnValueName = "dsn";

	internal static readonly string ConfigDbIdValueName = "Id";

	internal static readonly string ConfigCacheReadSLAValueName = "ReadSLA";

	internal static readonly string ConfigCacheWriteSLAValueName = "WriteSLA";

	internal static readonly string ServerIdValueName = "ServerId";

	internal static readonly string AdminServerLocationName = "AdminServerLocation";

	internal static readonly string VersionName = "Version";

	internal static readonly string ApplicationCredentialValueName = "AppCredentialKey";

	internal static readonly string CentralAdministrationURLValueName = "CentralAdministrationURL";

	internal static readonly string AlwaysRouteToSelf = "AlwaysRouteToSelf";

	internal static readonly string RouteToSelfIfPossible = "RouteToSelfIfPossible";

	internal static readonly string RouteToSameRoleIfPossible = "RouteToSameRoleIfPossible";

	internal static readonly string DatabaseCollation = SqlSession.DefaultCollation;

	internal static readonly string ServerCollationPart1 = "SQL_Latin1_General";

	internal static readonly string ServerCollationPart2 = "CI_AS";

	internal static readonly string RequestFromAdminPort = "Microsoft.SharePoint.AdminPort";

	internal static readonly string AdminWorkerProcessGroupName = "WSS_ADMIN_WPG";

	internal static readonly string FarmAdminGroupName = "WSS_RESTRICTED_WPG_V4";

	internal static readonly string WorkerProcessGroupName = "WSS_WPG";

	internal static readonly string ContentApplicationSqlRole = "WSS_Content_Application_Pools";

	internal static readonly string ThreadContextCompatibilityLevel = "SPThreadContext.CompatibilityLevel";

	internal static readonly string ThreadContextUserOverrideLanguages = "SPThreadContext.UserOverrideLanguages";

	internal static readonly string ThreadContextUserAcceptLanguages = "SPThreadContext.UserAcceptLanguages";

	internal static readonly string ThreadContextUserPreferredUILanguages = "SPThreadContext.UserPreferredUILanguages";

	internal static readonly string ShellAccessRole = "SharePoint_Shell_Access";

	internal static readonly int SiteNameMaxLength = 128;

	internal static readonly int MaximumSiteLength = SiteNameMaxLength;

	internal static readonly int SitePathMaxLength = 255;

	internal static readonly int PersistedObjectNameMaxLength = 128;

	internal static readonly int DisplayNameMaxLength = 128;

	internal static readonly int ServerAddressMaxLength = 128;

	internal static readonly int ServiceInstanceMaxLength = 128;

	internal static readonly int ConnectionStringMaxLength = 384;

	internal static readonly int MailAddressMaxLength = 128;

	internal static readonly int VersionMaxLength = 64;

	internal static int MaxDependenciesPerObject = 32;

	internal static readonly int InvalidRowVersion = -1;

	internal static readonly int ObjectTableColumns = 6;

	internal static readonly Version YukonProductVersion = new Version(9, 0, 0, 0);

	internal static readonly string EmptyGuidArgumentExceptionMessage = "Value cannot be Guid.Empty.";

	internal static readonly string InvalidObjectIdArgumentExceptionMessage = "Value does not have a valid object identifier. (Guid.Empty)";

	internal static readonly string ServiceConfigurationInUseExceptionMessage = "This service configuration is in use.  Please remove all participants before attempting to delete this.";

	internal static readonly string BlobConcurrencyExceptionMessage = "Blob was updated or removed during read.";

	internal static string DefaultLocalObjectName = "";

	internal static string SerializedObjectElement = "object";

	internal static string SerializedFieldElement = "fld";

	internal static string SerializedSystemFieldElement = "sFld";

	internal static string SerializedFieldType = "type";

	internal static string SerializedFieldName = "name";

	internal static string SerializedFieldValue = "value";

	internal static string NullTypeValue = "null";

	internal static string SerializedFaultyTypeElement = "Faulty";

	internal static string IisFilterSchemaClassName = "IIsFilter";

	internal static string IisWebSiteSchemaClassName = "IIsWebServer";

	internal static string IisVirtualDirectorySchemaClassName = "IIsWebVirtualDir";

	internal static string IisApplicationPoolSchemaClassName = "IIsApplicationPool";

	internal static string IisWebFileSchemaClassName = "IIsWebFile";

	internal static readonly string vtiBuildVersionFormat = "vti_buildversion:SR|{0}";

	internal static readonly string vtiMetadictFormat = "vti_extenderversion:SR|{0}";

	internal static readonly string vtiEncoding = "vti_encoding:SR|utf8-nl";

	internal static string TimerServiceNamePreviousVersion = "SPTimerV3";

	internal static string TimerServiceName = "SPTimerV4";

	internal static string AdminServiceName = "SPAdminV4";

	internal static string VssWriterServiceName = "SPWriterV4";

	internal static string TraceServiceName = "SPTraceV4";

	internal static string UserCodeServiceName = "SPUserCodeV4";

	internal static string CacheServiceName = "AppFabricCachingService";

	internal static string CachedProvisioningSPSite = "PROVISIONING_SPSITE";

	internal static readonly TimeSpan DefaultAsynchronousJobTimeout = new TimeSpan(0, 12, 0, 0);

	internal static string SearchProviderNamePropertyName = "SearchProviderName";

	internal static readonly string RequestGuid = "@RequestGuid";

	internal static readonly string[] OfficeClientUserAgents = new string[4] { "Microsoft Data Access Internet Publishing Provider Protocol Discovery", "MSFrontPage", "Test for Web Form Existence", "Microsoft Office" };

	internal static readonly string EdgeProbesURISuffix = "sharepointonline.com.akadns.net";

	internal static readonly int MaxFileNameUniquifierPrefixSuffixLength = 10;

	internal static readonly Guid StreamIdGuidForWordSSR = new Guid("61774fff-6563-6964-7478-6d6c00000000");

	internal static readonly Guid StreamIdGuidForPowerPointSSR = new Guid("74654fff-7a62-7069-0000-000000000000");

	internal static readonly Guid StreamIdGuidForVisioSSR = new Guid("70664fff-7064-676e-0000-000000000000");

	internal static readonly Guid StreamIdGuidForExcelSSR = new Guid("6e634fff-6a74-6f73-6e00-000000000000");

	internal static readonly Dictionary<string, int> SystemPredefinedTargetedEndpoints = new Dictionary<string, int>
	{
		{ "/_vti_bin/WebPartPages.asmx", 1 },
		{ "/_admin/BDC/AddBDCApplication.aspx", 1 },
		{ "/BusinessDataMetadataCatalog/BDCMetadata.bdcm", 1 },
		{ "/_layouts/15/qr.aspx", 1 }
	};

	internal static readonly Guid killswitchStatsUpdateForContentDBs = new Guid("456d8cc0-de15-4f2d-9296-39ed22bd2122");

	internal static string EndOfSupportNotificationLink = "https://go.microsoft.com/fwlink/?LinkId=2198656";

	internal static DateTime EndOfSupportDate = TimeZoneInfo.ConvertTimeToUtc(new DateTime(2026, 7, 14), TimeZoneInfo.FindSystemTimeZoneById("Pacific Standard Time"));

	internal static DateTime ScsEndOfSupportDate = TimeZoneInfo.ConvertTimeToUtc(new DateTime(2025, 6, 30), TimeZoneInfo.FindSystemTimeZoneById("Pacific Standard Time"));

	internal static readonly HashSet<string> SignoutRefererSystemPredefinedAllowList = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		"/_layouts/15/SignOut.aspx", "/_layouts/15/1033/initstrings.js", "/_layouts/15/init.js", "/_layouts/15/theming.js", "/ScriptResource.axd", "/_layouts/15/blank.js", "/ScriptResource.axd", "/WebResource.axd", "/_layouts/15/1033/styles/corev15.css", "/_layouts/15/1033/styles/error.css",
		"/_layouts/15/images/favicon.ico", "/_layouts/15/1033/strings.js", "/_layouts/15/core.js"
	};

	internal static string ScsEndOfSupportNotificationLink = "https://go.microsoft.com/fwlink/?linkid=2286927";
}
