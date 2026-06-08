namespace Microsoft.SharePoint.Administration;

internal class SPGlobalConfigInternal
{
	internal const string TAG_Inclusion = "inclusion";

	internal const string TAG_Inclusions = "inclusions";

	internal const string PROP_AdminPort = "adminport";

	internal const string PROP_AdminPortUsesSsl = "adminportusesssl";

	internal const string PROP_OldGlobalAdminGroup = "oldglobaladmingroup";

	internal const string PROP_GlobalAdminGroup = "globaladmingroup";

	internal const string PROP_SSC = "ssc";

	internal const string PROP_SSC_CONTACT = "ssc-contact";

	internal const string PROP_HtmlTrOn = "htmltranson";

	internal const string PROP_HtmlTrLBPath = "htmltranslbpath";

	internal const string PROP_HtmlTrMaxSize = "htmltransmaxsize";

	internal const string PROP_HtmlTrMaxCacheSize = "htmltransmaxcachesize";

	internal const string PROP_HtmlTrTimeout = "htmltranstimeout";

	internal const string PROP_DeadWebSendEmail = "delete-web-send-email";

	internal const string PROP_DeadWebAutoDelete = "dead-site-auto-delete";

	internal const string PROP_DeadWebNotifyAfter = "dead-site-notify-after";

	internal const string PROP_DeadWebNumNotifications = "dead-site-num-notifications";

	internal const string PROP_DefaultTimeZone = "defaulttimezone";

	internal const string PROP_DefaultQuotaTemplate = "defaultquotatemplate";

	internal const string PROP_IsCNHosted = "IsCNHosted";

	internal const string PROP_DisableNetbiosDomainControllerResolveKey = "disable-netbios-dc-resolve";

	internal const string PROP_DisableNetbiosDomainControllerResolveValueTrue = "true";

	internal const string PROP_DisableNetbiosDomainControllerResolveValueFalse = "false";

	internal const string PROP_EmailResolveActiveDirectoryDisableKey = "disable-active-directory-resolve";

	internal const string PROP_EmailResolveTrustedEnableKey = "enable-trusted-resolve";

	internal const string PROP_BooleanConfigurationValueTrue = "true";

	internal const string PROP_BooleanConfigurationValueFalse = "false";

	internal const string PROP_MaxFilePostSize = "max-file-post-size";

	internal const string PROP_LargeFileChunkSize = "large-file-chunk-size";

	internal const string PROP_AlertsEnabled = "alerts-enabled";

	internal const string PROP_AlertsLimited = "alerts-limited";

	internal const string PROP_AlertsMaximum = "alerts-maximum";

	internal const string PROP_AlertsMaximumQuerySet = "alerts-maximum-query-set";

	internal const string PROP_AlertsEventBatchSize = "alerts-event-batch-size";

	internal const string PROP_AlertFlags = "alert-flags";

	internal const string PROP_JobIncomingEmail = "job-email-delivery";

	internal const string PROP_JobPendingDLs = "job-pending-distribution-lists";

	internal const string PROP_JobWatsonPolicy = "job-watson-policy";

	internal const string PROP_JobSolutionDeployment = "job-solution-deployment";

	internal const string PROP_JobUpgrade = "job-upgrade";

	internal const string PROP_JobAntivirus = "job-antivirus";

	internal const string PROP_JobRerunDiscovery = "job-rerun-discovery";

	internal const string PROP_JobIncidentDetection = "job-spo-incident-detection";

	internal const string PROP_TimerInitialSweepInterval = "timer-initial-sweep-interval";

	internal const string PROP_TimerSweepInterval = "timer-sweep-interval";

	internal const string PROP_TimerLockRefreshInterval = "timer-lock-refresh-interval";

	internal const string PROP_TimerLockTimeout = "timer-lock-timeout";

	internal const string PROP_SecurityValidationEnabled = "securityvalidation-enabled";

	internal const string PROP_SecurityValidationExpire = "securityvalidation-expire";

	internal const string PROP_SecurityValidationTimeout = "securityvalidation-timeout";

	internal const string PROP_TokenTimeout = "token-timeout";

	internal const string PROP_ConnectionTimeout = "database-connection-timeout";

	internal const string PROP_CommandTimeout = "database-command-timeout";

	internal const string PROP_FullTextSearchEnabled = "fulltextsearchenabled";

	internal const string Yes = "yes";

	internal const string No = "no";

	internal const string PROP_AVDownloadScanEnabled = "avdownloadscanenabled";

	internal const string PROP_AVUploadScanEnabled = "avuploadscanenabled";

	internal const string PROP_AVCleaningEnabled = "avcleaningenabled";

	internal const string PROP_AVAllowDownload = "avallowdownload";

	internal const string PROP_AVTimeout = "avtimeout";

	internal const string PROP_AVNumberOfThreads = "avnumberofthreads";

	internal const string PROP_IrmRMSEnabled = "irmrmsenabled";

	internal const string PROP_IrmAddinsEnabled = "irmaddinsenabled";

	internal const string PROP_IrmRMSUseAD = "irmrmsusead";

	internal const string PROP_IrmRMSCertServer = "irmrmscertserver";

	internal const string PROP_ADAccountCreationMode = "createadaccounts";

	internal const string PROP_ADAccountDomain = "adaccountdomain";

	internal const string PROP_ADAccountOU = "adaccountou";

	internal const string PROP_ADSendEmail = "send-ad-email";

	internal const string PROP_PresenceEnabled = "presenceenabled";

	internal const string PROP_ViewStateMachineValidationKey = "viewstatevalidationkey";

	internal const string PROP_ViewStateMachineDecryptionKey = "viewstatedecryptionkey";

	internal const string PROP_NewIndicatorCutOff = "days-to-show-new-icon";

	internal const string PROP_EventHandlersEnabled = "eventhandlersenabled";

	internal const string PROP_DspEnabled = "data-retrieval-services-enabled";

	internal const string PROP_DspResponseSize = "data-retrieval-services-response-size";

	internal const string PROP_DspUpdate = "data-retrieval-services-update";

	internal const string PROP_DspTimeout = "data-retrieval-services-timeout";

	internal const string PROP_DspInherit = "data-retrieval-services-inherit";

	internal const string PROP_OleDbProviderList = "data-retrieval-services-oledb-providers";

	internal const string PROP_DscEnabled = "data-source-controls-enabled";

	internal const string PROP_DspEnabledList = "data-retrieval-services-enabled-list";

	internal const string PROP_DspResponseSizeList = "data-retrieval-services-response-size-list";

	internal const string PROP_DspUpdateList = "data-retrieval-services-update-list";

	internal const string PROP_DspTimeoutList = "data-retrieval-services-timeout-list";

	internal const string PROP_DspEnabledShort = "enabled";

	internal const string PROP_DspResponseSizeShort = "response-size";

	internal const string PROP_DspUpdateShort = "update";

	internal const string PROP_DspTimeoutShort = "timeout";

	internal const string PROP_DscEnabledShort = "enabled";

	internal const string PROP_ChangeLogExpirationEnabled = "change-log-expiration-enabled";

	internal const string PROP_ChangeLogRetentionPeriod = "change-log-retention-period";

	internal const string PROP_EventLogRetentionPeriod = "event-log-retention-period";

	internal const string PROP_RecycleBinEnabled = "recycle-bin-enabled";

	internal const string PROP_RecycleBinCleanupEnabled = "recycle-bin-cleanup-enabled";

	internal const string PROP_RecycleBinRetentionPeriod = "recycle-bin-retention-period";

	internal const string PROP_SecondStageRecycleBinQuota = "second-stage-recycle-bin-quota";

	internal const string PROP_PeoplePickerSearchActiveDirectoryForests = "peoplepicker-searchadforests";

	internal const string PROP_PeoplePickerActiveDirectoryCustomQuery = "peoplepicker-searchadcustomquery";

	internal const string PROP_PeoplePickerActiveDirectoryCustomFilter = "peoplepicker-searchadcustomfilter";

	internal const string PROP_PeoplePickerOnlySearchWithinSiteCollection = "peoplepicker-onlysearchwithinsitecollection";

	internal const string PROP_PeoplePickerPeopleEditorOnlyResolveWithinSiteCollection = "peoplepicker-peopleeditoronlyresolvewithinsitecollection";

	internal const string PROP_PeoplePickerDistributionListSearchDomains = "peoplepicker-distributionlistsearchdomains";

	internal const string PROP_PeoplePickerActiveDirectorySearchTimeout = "peoplepicker-activedirectorysearchtimeout";

	internal const string PROP_PeoplePickerNoWindowsAccountsForNonWindowsAuthenticationMode = "peoplepicker-nowindowsaccountsfornonwindowsauthenticationmode";

	internal const string PROP_PeoplePickerServiceAccountDirectoryPaths = "peoplepicker-serviceaccountdirectorypaths";

	internal const string RequestFromAdminPort = "Microsoft.SharePoint.AdminPort";

	internal const string PROP_AuditGlobalMask = "auditing-global-mask";

	internal const string PROP_MinTimeBetweenSyncs = "min-time-between-syncs";

	internal const string PROP_RecommendedTimeBetweenSyncs = "recommended-time-between-syncs";

	internal const string PROP_MaxBulkDocumentSyncSize = "max-bulk-document-sync-size";

	internal const string PROP_MaxRecommendedEmbeddedFileSize = "max-recommended-embedded-file-size";

	internal const string PROP_DefaultZoneOutgoingUrl = "defaultzoneoutgoingurl";

	internal const string PROP_IntranetZoneOutgoingUrl = "intranetzoneoutgoingurl";

	internal const string PROP_InternetZoneOutgoingUrl = "internetzoneoutgoingurl";

	internal const string PROP_ExtranetZoneOutgoingUrl = "extranetzoneoutgoingurl";

	internal const string PROP_CustomZoneOutgoingUrl = "customzoneoutgoingurl";

	internal const string PROP_WorkflowCPUThrottle = "workflow-cpu-throttle";

	internal const string PROP_WorkflowTimerJobCPUThrottle = "workflow-timerjob-cpu-throttle";

	internal const string PROP_WorkflowEventDeliveryBatchSize = "workflow-eventdelivery-batchsize";

	internal const string PROP_WorkflowEventDeliveryThrottle = "workflow-eventdelivery-throttle";

	internal const string PROP_WorkflowTimeoutMinutes = "workflow-eventdelivery-timeout";

	internal const string PROP_WorkItemEventDeliveryBatchSize = "workitem-eventdelivery-batchsize";

	internal const string PROP_WorkItemEventDeliveryThrottle = "workitem-eventdelivery-throttle";

	internal const string PROP_QueryResultMax = "query-maximumresult";

	internal const string PROP_ClientQueryMaxResourcesPerRequest = "clientcallablesettings-maxresourceperrequest";

	internal const string PROP_ClientQueryMaxObjectPaths = "clientcallablesettings-maxobjectpaths";

	internal const string PROP_ClientQueryEnableStackTrace = "clientcallablesettings-enablestacktrace";
}
