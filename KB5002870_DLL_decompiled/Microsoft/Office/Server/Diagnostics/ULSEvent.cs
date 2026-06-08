using Microsoft.Office.Server.Diagnostics.ULSEventTemplates;

namespace Microsoft.Office.Server.Diagnostics;

internal class ULSEvent : ULSEventBase
{
	private static ULSEvent_s _eventSearchServiceStarted;

	private static ULSEvent_s _eventSearchServiceStopped;

	private static ULSEvent_s _eventSearchGathererOutOfMemory;

	private static ULSEvent_ss _eventSearchSystemException;

	private static ULSEvent_s _eventSearchGathererConfigError;

	private static ULSEvent_s _eventSearchGathererTransactionCreateError;

	private static ULSEvent_ss _eventSearchGathererCrawlNotStarted;

	private static ULSEvent_ss _eventSearchGathererAdviseFailed;

	private static ULSEvent_ss _eventSearchGathererTransactionFailed;

	private static ULSEvent_s _eventSearchGathererObjectInitFailed;

	private static ULSEvent_ss _eventSearchGathererPluginInitFailed;

	private static ULSEvent_s _eventSearchGathererServiceInitFailed;

	private static ULSEvent_ss _eventSearchGathererCrawlSeedFailed;

	private static ULSEvent_ss _eventSearchGathererRegistryValueMissing;

	private static ULSEvent_ss _eventSearchGathererStatusChangeFailed;

	private static ULSEvent_s _eventSearchGathererResetStart;

	private static ULSEvent_s _eventSearchGathererPauseStart;

	private static ULSEvent_s _eventSearchGathererResumed;

	private static ULSEvent_ss _eventSearchGathererNoCrawlSeeds;

	private static ULSEvent_s _eventSearchGathererFromNotSet;

	private static ULSEvent_s _eventSearchGathererStopStart;

	private static ULSEvent_s _eventSearchGathererDiskFull;

	private static ULSEvent_ss _eventSearchGathererPluginManagerInitFailed;

	private static ULSEvent_s _eventSearchGathererAppInitFailed;

	private static ULSEvent_s _eventSearchGathererDaemonTerminated;

	private static ULSEvent_sss _eventSearchGathererProtocolHandlerLoadFailed;

	private static ULSEvent_sss _eventSearchGathererProtocolHandlerInitFailed;

	private static ULSEvent_s _eventSearchGathererInvalidNetworkAccessAccount;

	private static ULSEvent_sssss _eventSearchGathererLocalGroupNotExpanded;

	private static ULSEvent_ss _eventSearchGathererLocalGroupsCacheFlushed;

	private static ULSEvent_ss _eventSearchGathererPausedForDiskFull;

	private static ULSEvent_s _eventSearchIndexerLoadFail;

	private static ULSEvent_ss _eventSearchPluginException;

	private static ULSEvent_s _eventSearchPluginDatasourceError;

	private static ULSEvent_s _eventSearchPluginDatabaseError;

	private static ULSEvent_ssss _eventSearchPerfCountersNotLoaded;

	private static ULSEvent_ssss _eventSearchPerfCountersRegistryFailure;

	private static ULSEvent_sss _eventSearchPerfCountersAlreadyExist;

	private static ULSEvent_s _eventSearchSqlDumperError;

	private static ULSEvent_sssss _eventSearchDatabaseOutOfSpace;

	private static ULSEvent_s _eventSearchDatabaseSessionError;

	private static ULSEvent_sssss _eventSearchDatabaseError;

	private static ULSEvent_sss _eventRelegateQueryComponent;

	private static ULSEvent_sss _eventQueryRetryFailed;

	private static ULSEvent_s _eventCannotRelegateLastQueryComponent;

	private static ULSEvent_ss _eventRestoreQueryComponent;

	private static ULSEvent_s _eventSearchGathererDatabaseConnectionStringNotAvailable;

	private static ULSEvent_s _eventSearchGathererMetadataDBSchemaVersionError;

	private static ULSEvent_s _eventSearchGathererMetadataDBAccessError;

	private static ULSEvent_s _eventSearchGathererDBSchemaVersionError;

	private static ULSEvent_s _eventSearchGathererAdminDBSchemaVersionError;

	private static ULSEvent_sss _eventSearchIndexerInitIndexDownlevelFailed;

	private static ULSEvent_ss _eventSearchIndexerForceMergeFailedForRankingInfo;

	private static ULSEvent_ss _eventSearchIndexerLocalPropagationFailedForRankingInfo;

	private static ULSEvent_ssss _eventSearchIndexerCorruptIndexComponent;

	private static ULSEvent_ss _eventSearchIndexerMasterMergeReasonExternal;

	private static ULSEvent_sss _eventSearchIndexerMasterMergeReasonIndexLimit;

	private static ULSEvent_sss _eventSearchIndexerMasterMergeReasonExpectedDocs;

	private static ULSEvent_sss _eventSearchIndexerMasterMergeReasonNumber;

	private static ULSEvent_ss _eventSearchIndexerMasterMergeRestarted;

	private static ULSEvent_ss _eventSearchIndexerLowDiskSpace;

	private static ULSEvent_sss _eventSearchIndexerMasterMergeCantRestart;

	private static ULSEvent_sss _eventSearchIndexerMasterMergeCantStart;

	private static ULSEvent_ss _eventSearchIndexerMasterMergeAbortedLowDisk;

	private static ULSEvent_sss _eventSearchIndexerMasterMergeAborted;

	private static ULSEvent_ss _eventSearchIndexerMasterMergeCompleted;

	private static ULSEvent_sss _eventSearchIndexerUnableToLoadThesaurus;

	private static ULSEvent_ss _eventSearchIndexerThesaurusBOMMissing;

	private static ULSEvent_sss _eventSearchIndexerThesaurusBadFileFormat;

	private static ULSEvent_ss _eventSearchIndexerThesaurusBadFileFormatGlobal;

	private static ULSEvent_ss _eventSearchIndexerThesaurusUnableToLoadGlobal;

	private static ULSEvent_ss _eventSearchQueryUnableToCreateItem;

	private static ULSEvent_sss _eventSearchPropagationCommunicatonError;

	private static ULSEvent_s _eventSearchIndexerIndexCorruptionAfterRestart;

	private static ULSEvent_ss _eventAdminAudit_FullCrawlStarted;

	private static ULSEvent_ss _eventAdminAudit_IncCrawlStarted;

	private static ULSEvent_ss _eventAdminAudit_CrawlPaused;

	private static ULSEvent_ss _eventAdminAudit_CrawlStopped;

	private static ULSEvent_ss _eventAdminAudit_CrawlResumed;

	private static ULSEvent_ss _eventAdminAudit_StartAddressAdded;

	private static ULSEvent_ss _eventAdminAudit_StartAddressRemoved;

	private static ULSEvent_ss _eventAdminAudit_ScheduleModified;

	private static ULSEvent_ss _eventAdminAudit_ContentSourceSettingsModified;

	private static ULSEvent_ss _eventAdminAudit_ContentSourceAdded;

	private static ULSEvent_ss _eventAdminAudit_ContentSourceRemoved;

	private static ULSEvent_ss _eventAdminAudit_RuleAdded;

	private static ULSEvent_ss _eventAdminAudit_RuleRemoved;

	private static ULSEvent_ss _eventAdminAudit_RuleModified;

	private static ULSEvent_siis _eventAdminAudit_RuleOrderChanged;

	private static ULSEvent_ssss _eventSearchGathererHostUnavailable;

	private static ULSEvent_ss _eventQueryComponentAbandoned;

	private static ULSEvent_s _eventSearchDefaultIndexLocationNotFound;

	private static ULSEvent_ssss _eventSearchGathererDeletesPending;

	private static ULSEvent_sss _eventSearchIndexerMasterMergeTooManyRetries;

	private static ULSEvent_ssss _eventSearchGathererRecrawlsPending;

	private static ULSEvent_ss _eventSearchAdminComponentFailed;

	private static ULSEvent_s _eventGathererCSSConnector_FailedToConnectToCSS;

	private static ULSEvent_s _eventGathererCSSConnector_ConnectedToCSS;

	private static ULSEvent_s _eventQueryStart;

	private static ULSEvent_ssiiiiiiiiiiiiiis _eventQueryStop;

	private static ULSEvent_ _eventTripoliQueryStart;

	private static ULSEvent_ _eventTripoliQueryStop;

	private static ULSEvent_ _eventPropertyStoreQueryStart;

	private static ULSEvent_ _eventPropertyStoreQueryStop;

	private static ULSEvent_ _eventDuplicatesRemovalStart;

	private static ULSEvent_ _eventDuplicatesRemovalStop;

	private static ULSEvent_ _eventSecurityTrimmingStart;

	private static ULSEvent_ _eventSecurityTrimmingStop;

	private static ULSEvent_ssiiiiii _eventCrawlProgress;

	private static ULSEvent_siiiiiiiiiiiiiiisiiii _eventCrawledDocumentStats;

	private static ULSEvent_siiiii _eventCrawlerPing;

	private static ULSEvent_s _eventQueryComponentRelegated;

	private static ULSEvent_s _eventQueryComponentUnrelegated;

	private static ULSEvent_si _eventQueryComponentError;

	private static ULSEvent_s _eventQueryComponentSuccess;

	private static ULSEvent_s _eventQueryComponentUnrelegationRetry;

	private static ULSEvent_s _eventQueryProcessorTopologyViewTrace;

	private static ULSEvent_sssiiiiiiiiiiiiiiiiiiiiiiiiiii _eventFTQueryDone;

	private static ULSEvent_s _eventSearchContentPluginInit_CSSAddressesNotSet;

	private static ULSEvent_s _eventSearchContentPluginInit_DefaultFlowNotSet;

	private static ULSEvent_s _eventSearchContentPluginInit_TempDataLocationNotSet;

	private static ULSEvent_ssssiii _eventUIQueryDone;

	private static ULSEvent_Dssiiiisssss _eventUIQueryTimingsReceived;

	private static ULSEvent_Dsssssiii _eventUIQueryVerboseTimingsReceived;

	private static ULSEvent_ssssii _eventWebPartQueryDone;

	private static ULSEvent_Dsssssii _eventWebPartQueryTimingsReceived;

	private static ULSEvent_sssiiisis _eventOMQueryDone;

	private static ULSEvent_Dssiiiissssss _eventOMQueryTimingsReceived;

	private static ULSEvent_Dssssiiisis _eventOMQueryVerboseTimingsReceived;

	private static ULSEvent_ssss _eventQueryError;

	private static ULSEvent_Dsssss _eventQueryErrorReceived;

	private static ULSEvent_si _eventSearchPluginInternalError;

	private static ULSEvent_s _eventSearchPluginConfigReadError;

	private static ULSEvent_ss _eventSearchPluginConnectError;

	private static ULSEvent_s _eventSearchPluginWorkerThreadError;

	private static ULSEvent_s _eventSearchPluginPerfMonError;

	private static ULSEvent_sss _eventSearchWordBreakerFailedToLoad;

	private static ULSEvent_sss _eventSearchStemmerFailedToLoad;

	private static ULSEvent_sss _eventSearchDYMSuggestedFailedToLoad;

	private static ULSEvent_sss _eventSearchSpellingAlterationStemmerFailedToLoad;

	private static ULSEvent_sss _eventSearchSpeechRecognizerFailedToLoad;

	private static ULSEvent_sss _eventSearchComponentTransitionBegun;

	private static ULSEvent_ssss _eventSearchComponentTransitionCompleted;

	private static ULSEvent_ssss _eventSearchComponentTransitionCancelled;

	private static ULSEvent_sssss _eventSearchComponentTransitionWarning;

	private static ULSEvent_sssss _eventSearchComponentTransitionFailed;

	private static ULSEvent_s _eventSearchInternalDeadlockDetected;

	private static ULSEvent_s _eventSearchApplicationNeedsRemount;

	private static ULSEvent_sssss _eventLowDownTimeOSSUpgradeFailed;

	private static ULSEvent_ssssss _eventLowDownTimeOSSSynchronizationFailed;

	private static ULSEvent_s _eventSearchGathererAdminDBSchemaVersionPatchError;

	private static ULSEvent_s _eventSearchGathererMetadataDBSchemaVersionPatchError;

	private static ULSEvent_s _eventSearchGathererDBSchemaVersionPatchError;

	private static ULSEvent_ss _eventSearchServerPropagationWarningReport;

	private static ULSEvent_sss _eventSearchComponentInvalidIndexPath;

	private static ULSEvent_sss _eventSearchComponentIndexPathUnauthorized;

	private static ULSEvent_s _eventSearchDBSizeCloseToLimit;

	private static ULSEvent_ss _eventAdminAudit_SiteHitRuleAdded;

	private static ULSEvent_ss _eventAdminAudit_SiteHitRuleModified;

	private static ULSEvent_ss _eventAdminAudit_SiteHitRuleRemoved;

	private static ULSEvent_siis _eventAdminAudit_SiteHitRulePriorityModified;

	private static ULSEvent_ss _eventAdminAudit_FederatedLocationAdded;

	private static ULSEvent_ss _eventAdminAudit_FederatedLocationModified;

	private static ULSEvent_ss _eventAdminAudit_FederatedLocationRemoved;

	private static ULSEvent_sss _eventAdminAudit_ServerNameMappingAdded;

	private static ULSEvent_ss _eventAdminAudit_ServerNameMappingRemoved;

	private static ULSEvent_ss _eventAdminAudit_FileTypeAdded;

	private static ULSEvent_ss _eventAdminAudit_FileTypeRemoved;

	private static ULSEvent_s _eventAdminAudit_FileTypeAllRemoved;

	private static ULSEvent_sss _eventSearchGathererChangeLogError;

	private static ULSEvent_iiii _eventCrawlerHit;

	private static ULSEvent_sssis _eventSearchFlowDone;

	private static ULSEvent_ssssis _eventSearchOperatorDone;

	private static ULSEvent_ssis _eventIndexLookupDone;

	private static ULSEvent_s _eventSearchFoundationQueryProcessingComponentStarted;

	private static ULSEvent_s _eventSearchFoundationQueryProcessingComponentStopped;

	private static ULSEvent_sssssssssssss _eventQueryTags;

	private static ULSEvent_sss _eventQueryTagCustom;

	private static ULSEvent_Dssiiiissssss _eventOMQueryBucketTimingsReceived;

	private static ULSEvent_siiiiiiii _eventCrawlMonitoring;

	private static ULSEvent_ssiiiii _eventCrawlCurrentLoad;

	private static ULSEvent_GsGGs _eventQPQueryStarted;

	private static ULSEvent_GsGGsi _eventQPQueryDone;

	private static ULSEvent_Gsssssi _eventQPPerformanceCounter;

	private static ULSEvent_ssss _eventQueryThrottled;

	private static ULSEvent_sssi _eventDiagnosticsCounter;

	private static ULSEvent_ssssss _eventFlowTimeout;

	private static ULSEvent_s _eventOverDocCountLimit;

	private static ULSEvent_s _eventNearDocCountLimit;

	private static ULSEvent_sss _eventSearchGathererCrawlTargetUnavailable;

	private static ULSEvent_s _eventOSrvSharedResourceProviderProvisioningSuccess_s;

	private static ULSEvent_sss _eventOSrvParentFarmConnectionFailure_sss;

	private static ULSEvent_s _eventSpsAudienceCompilationFailed;

	private static ULSEvent_s _eventOSrvSharedResourceProviderRegistered_s;

	private static ULSEvent_ssss _eventOSrvApplicationServerJobFailure_ssss;

	private static ULSEvent_ssss _eventOSrvApplicationServerAdministrationServiceJobFailure_ssss;

	private static ULSEvent_sss _eventOSrvSharedResourceProviderTimerServiceJobFailed_sss;

	private static ULSEvent_ss _eventOSrvStaticSqmDataCollectionError_ss;

	private static ULSEvent_ss _eventOsrvFeaturePushdownMissingSiteTemplate;

	private static ULSEvent_ss _eventOSrvApplicationServerJobFailure_ss;

	private static ULSEvent_ss _eventOSrvApplicationServerAdministrationServiceJobFailure_ss;

	private static ULSEvent_ss _eventOSrvSqmSessionHandlerRegistrationFailed_ss;

	private static ULSEvent_siss _eventOSrvJobHandlerFailedWillRetry_sdss;

	private static ULSEvent_sii _eventOSrvJobHandlerFailedWontRetry_sdd;

	private static ULSEvent_ss _eventOSrvJobSchedulerFailed_ss;

	private static ULSEvent_ _eventSpsAudienceCompilationStarted;

	private static ULSEvent_ _eventSpsAudienceCompilationFinished;

	private static ULSEvent_ _eventSpsAudienceCompilationError;

	private static ULSEvent_ss _eventSpsSingleAudienceCompilationError;

	private static ULSEvent_ss _eventOSrvSPAdminStopCauseServiceProvisioningFailure_ss;

	private static ULSEvent_sss _eventOSrvADImportNeedToUpdateCredentials_sss;

	private static ULSEvent_ssss _eventOSrvADImportImportDCFailed_ssss;

	private static ULSEvent_s _eventOSrvADImportDirSyncFailed_s;

	private static ULSEvent_sss _eventOSrvADImportInvalidCredentials_sss;

	private static ULSEvent_ss _eventOSrvGeneralSuppressedException_ss;

	private static ULSEvent_s _eventStateServiceProxyNotFound_s;

	private static ULSEvent_ss _eventStateServiceApplicationNotFound_ss;

	private static ULSEvent_s _eventStateServiceDatabaseNotFound_s;

	private static ULSEvent_ss _eventStateServiceDataNotFound_ss;

	private static ULSEvent_ss _eventStateServiceExceptionThrown_ss;

	private static ULSEvent_s _eventEcmMetadataServiceOfflineFailure_s;

	private static ULSEvent_s _eventEcmMetadataServiceAccessDenied_s;

	private static ULSEvent_s _eventEcmMetadataServiceConnected_s;

	private static ULSEvent_s _eventOSrvSPCacheException;

	private static ULSEvent_s _eventOSrvSPCacheConfigException;

	private static ULSEvent_ss _eventOSrvSqlServerFailoverDetected;

	private static ULSEvent_ss _eventOSrvSqlServerFailbackDetected;

	private static ULSEvent_s _eventOSrvFederatedDirectoryCreateFailed;

	private static ULSEvent_s _eventOSrvFederatedDirectoryGetFailed;

	private static ULSEvent_s _eventOSrvFederatedDirectoryCommitFailed;

	private static ULSEvent_s _eventOSrvFederatedDirectoryLoadFailed;

	private static ULSEvent_s _eventOSrvFederatedDirectoryObjectExistsFailed;

	private static ULSEvent_sssss _eventMySiteProvisioningAllFailures;

	private static ULSEvent_ssss _eventMySiteEnqueueAllFailures;

	private static ULSEvent_sss _eventMySiteEnqueueUserNotFound;

	private static ULSEvent_sss _eventOSrvADImportCreateProfileImportExportIdFailed;

	private static ULSEvent_s _eventOSrvADImportProcessChangesFailed;

	private static ULSEvent_s _eventOSrvADImportScanDirSyncChangesFailed;

	private static ULSEvent_sss _eventOsrvSiteProvisioningFailure;

	private static ULSEvent_isi _eventULSFloodedEventSuppressedCritical;

	private static ULSEvent_isi _eventULSFloodedEventSuppressedError;

	private static ULSEvent_isi _eventULSFloodedEventSuppressedWarning;

	private static ULSEvent_isi _eventULSFloodedEventSuppressedInformational;

	private static ULSEvent_isi _eventULSFloodedEventSuppressedVerbose;

	private static ULSEvent_sxss _eventULSFailedToGetLogPath;

	private static ULSEvent_sss _eventAccSrvConfigDbAccessFailed_sss;

	private static ULSEvent_sssss _eventAccSrvConfigDbPropertySet_sssss;

	private static ULSEvent_ss _eventAccSrvUnexpectedError_ss;

	private static ULSEvent_ss _eventAccSrvTemplateFileMissing_ss;

	private static ULSEvent_ss _eventAccSrvInvalidTemplateFile_ss;

	private static ULSEvent_sss _eventAccSrvCannotAlterMSysASO_sss;

	private static ULSEvent_sss _eventAccSrvCannotCreateSessionCache_sss;

	private static ULSEvent_ss _eventAccSrvOutOfMemoryOnADS_ss;

	private static ULSEvent_L _eventAccSrvFailedToLoadCalcLibrary_u;

	private static ULSEvent_ss _eventAccSrvApplicationCreationSucceeded_ss;

	private static ULSEvent_sss _eventAccSrvApplicationCreationFailed_sss;

	private static ULSEvent_ss _eventAccSrvTemplateIOException_ss;

	private static ULSEvent_ss _eventAccSrvQPInvalidExecutionState_ss;

	private static ULSEvent_ssss _eventAccSrvWfeWebException_ssss;

	private static ULSEvent_ssss _eventAccSrvWfeSoapException_ssss;

	private static ULSEvent_ssss _eventAccSrvWfeUnableToReachAds_ssss;

	private static ULSEvent_s _eventAccSrvWfeInvalidSessionID_s;

	private static ULSEvent_sss _eventAccSrvWfeAdsNotAvailable_sss;

	private static ULSEvent_ _eventAccSrvLbNoAdsServers;

	private static ULSEvent_ss _eventAccSrvWfeAdsAdded_ss;

	private static ULSEvent_ss _eventAccSrvWfeAdsRemoved_ss;

	private static ULSEvent_ _eventAccSrvAdsUnableToObtainSPServiceOrInstances;

	private static ULSEvent_ _eventAccSrvAdsUnableToObtainAccessWebServiceInstance;

	private static ULSEvent_s _eventAccSrvWfeNoAccessWebServiceApplicationInProxy_s;

	private static ULSEvent_ _eventAccSrvWfeNoServiceContext;

	private static ULSEvent_ _eventAccSrvWfeNoDefaultAccessWebServiceApplicationProxy;

	private static ULSEvent_s _eventAccSrvWfeAccessWebServiceApplicationNotOnline_s;

	private static ULSEvent_ss _eventAccSrvCannotConnectToSecureStoreServicesForApplicationLogins;

	private static ULSEvent_ss _eventAccSrvCannotConnectToSecureStoreServicesForServerLogins;

	private static ULSEvent_s _eventAccSrvSqlSystemExceptionMappedToError_s;

	private static ULSEvent_s _eventAccSrvSqlSystemExceptionMappedToWarning_s;

	private static ULSEvent_ _eventAccSrvNoAvailableDatabaseServer;

	private static ULSEvent_s _eventAccSrvInconsistentDatabaseServerConfiguration_s;

	private static ULSEvent_s _eventAccSrvNoApplicationInfoForApp_s;

	private static ULSEvent_sss _eventAccSrvSqlUnableToConnect_sss;

	private static ULSEvent_ss _eventAccSrvFailedToRegisterDatabaseServer_ss;

	private static ULSEvent_s _eventAccSrvLocalDbCommunicationFailure_s;

	private static ULSEvent_s _eventAccSrvPackageManagerOperationException_s;

	private static ULSEvent_s _eventAccSrvSessionMemoryExceeded_s;

	private static ULSEvent_ssss _eventAccSrvUnauthorizedAttemptToAccessSession_ssss;

	private static ULSEvent_s _eventAccSrvWorkbookRefreshLockFailed_s;

	private static ULSEvent_sss _eventAccSrvWorkbookLoadFailed_sss;

	private static ULSEvent_ss _eventAccSrvMaxPrivateBytesExceeded_ss;

	private static ULSEvent_ss _eventAccSrvMemoryAllocationFailed_ss;

	private static ULSEvent_ _eventAccSrvWfeUnableToDelegate;

	private static ULSEvent_ssss _eventAccSrvConfigDbListEntryAdded_ssss;

	private static ULSEvent_ssssss _eventAccSrvConfigDbListEntryAdded_ssssss;

	private static ULSEvent_ssss _eventAccSrvConfigDbListEntryModified_ssss;

	private static ULSEvent_ssssss _eventAccSrvConfigDbListEntryModified_ssssss;

	private static ULSEvent_ssss _eventAccSrvConfigDbListEntryRemoved_ssss;

	private static ULSEvent_ssssss _eventAccSrvConfigDbListEntryRemoved_ssssss;

	private static ULSEvent_s _eventAccSrvProcessIdentityCantRetrieveFile_s;

	private static ULSEvent_ _eventAccSrvWfeLocalAdsNotRunning;

	private static ULSEvent_s _eventAccSrvWfeInternalError_s;

	private static ULSEvent_s _eventAccSrvEncryptionTooLowWfe_s;

	private static ULSEvent_sss _eventAccSrvWfeInternalErrorWithException_sss;

	private static ULSEvent_ssss _eventAccSrvUnsupportedDataCulture_ssss;

	private static ULSEvent_ssss _eventAccSrvUnsupportedUICulture_ssss;

	private static ULSEvent_s _eventAccSrvPartiallySupportedDataCulture_s;

	private static ULSEvent_ssss _eventAccSrvFailedToLoadWorkbook_WorkbookTooLarge_ssss;

	private static ULSEvent_ssss _eventAccSrvFailedToLoadWorkbook_WorkbookCacheFull_ssss;

	private static ULSEvent_sss _eventAccSrvFailedToLoadWorkbook_DiskFull_sss;

	private static ULSEvent_sss _eventAccSrvFailedToLoadWorkbook_LocationNotTrusted_sss;

	private static ULSEvent_sss _eventAccSrvFailedToLoadWorkbook_AccessDenied_sss;

	private static ULSEvent_sss _eventAccSrvFailedToLoadWorkbook_WorkbookLockedRead_sss;

	private static ULSEvent_sss _eventAccSrvFailedToLoadWorkbook_PathNotFound_sss;

	private static ULSEvent_sss _eventAccSrvFailedToLoadWorkbook_WorkbookCorrupt_sss;

	private static ULSEvent_ssss _eventAccSrvFailedToLoadWorkbook_Generic_ssss;

	private static ULSEvent_ssss _eventAccSrvFailedToLoadWorkbook_WorkbookNotSupported_ssss;

	private static ULSEvent_sss _eventAccSrvFailedToLoadWorkbook_WorkbookInternalLimit_sss;

	private static ULSEvent_ss _eventAccSrvIRMedWorkbook_ss;

	private static ULSEvent_ss _eventAccSrvUserExitedEditSession_ss;

	private static ULSEvent_ _eventAccSrvServiceStarting;

	private static ULSEvent_ _eventAccSrvServiceStopped;

	private static ULSEvent_s _eventAccSrvAccessDeniedToNonDomainAccount_s;

	private static ULSEvent_ss _eventAccSrvEncryptionTooLowEcs_ss;

	private static ULSEvent_ss _eventAccSrvInvalidDatabaseServerFirewallRules;

	private static ULSEvent_sss _eventAccSrvApplicationUpgradeFailed;

	private static ULSEvent_s _eventAccSrvSqlLoginFailed;

	private static ULSEvent_ss _eventAccSrvSSSForApplicationLoginsCannotFindTargetApplicationId1;

	private static ULSEvent_ss _eventAccSrvSSSForApplicationLoginsUnableToSetSSCredentials;

	private static ULSEvent_ss _eventAccSrvSSSForApplicationLoginsCannotFindTargetApplicationId2;

	private static ULSEvent_ss _eventAccSrvSSSForApplicationLoginsCannotFindSSCredentials;

	private static ULSEvent_ss _eventAccSrvSSSForApplicationLoginsUnableToGetSSCredentials;

	private static ULSEvent_ss _eventAccSrvSSSForServerLoginsCannotFindTargetApplicationId1;

	private static ULSEvent_ss _eventAccSrvSSSForServerLoginsUnableToSetSSCredentials;

	private static ULSEvent_ss _eventAccSrvSSSForServerLoginsCannotFindTargetApplicationId2;

	private static ULSEvent_ss _eventAccSrvSSSForServerLoginsCannotFindSSCredentials;

	private static ULSEvent_ss _eventAccSrvSSSForServerLoginsUnableToGetSSCredentials;

	private static ULSEvent_ss _eventAccSrvSqlAzurePingFailed;

	private static ULSEvent_sss _eventAccSrvSqlAzurePingFailedWithException;

	private static ULSEvent_ss _eventAccSrvSqlAzurePingCouldNotBePerformed;

	private static ULSEvent_ssss _eventAccSrvSqlAzureContinuousCopyFailedToStart;

	private static ULSEvent_LLLLLL _eventAccSrvSqlAzureGeoDRVerifierTimerFinished;

	private static ULSEvent_ss _eventAccSrvCannotConnectToSecureStore;

	private static ULSEvent_sss _eventAccSrvSecureStoreOperationFailed;

	private static ULSEvent_sss _eventAccSrvFailedToInsertAppForOffice;

	private static ULSEvent_ssss _eventAccSrvSqlAzureStartContinuousCopyException;

	private static ULSEvent_ssss _eventAccSrvSqlAzureResetContinuousCopyException;

	private static ULSEvent_ss _eventAccSrvFailedToRestoreAppDatabaseFromColdStorage;

	private static ULSEvent_ss _eventAccSrvFailedToArchiveAppDatabaseToColdStorage;

	private static ULSEvent_ _eventAccSrvSqlAzureGeoDRVerifierTimerStarted;

	private static ULSEvent_ssss _eventAccSrvSqlAzureSyncPasswordException;

	private static ULSEvent_Lss _eventAccSrvSqlAzureGeoDRTimerJobContentDBException;

	private static ULSEvent_ss _eventAccSrvSqlAzureGetDatabaseCopyStatusException;

	private static ULSEvent_Ls _eventAccSrvSqlAzureGeoDRTimerJobReadDatabaseConfigurationException;

	private static ULSEvent_L _eventAccSrvLbNoHealthyAdsServers;

	private static ULSEvent_LL _eventAccSrvLbNotEnoughHealthyAdsServers;

	private static ULSEvent_LLLs _eventAccSrvSqlAzureCapacityLow;

	private static ULSEvent_s _eventAccSrvSqlAzureCapacityAddFailed;

	private static ULSEvent_ssss _eventAccSrvSQLAzureMissingDatabaseForApplication;

	private static ULSEvent_ _eventAccSrvLbNoAdsServersInConfigDb;

	private static ULSEvent_L _eventAccSrvLbNoAvailableAdsServers;

	private static ULSEvent_LL _eventAccSrvLbNotEnoughAvailableAdsServers;

	private static ULSEvent_ss _eventAccSrvSqlAzurePingSucceeded;

	private static ULSEvent_s _eventAccSrvOrphanAppDetected;

	private static ULSEvent_ssss _eventAccSrvAnalyzeInExcelFileGenerateIsSlow;

	private static ULSEvent_s _eventAccSrvTestNotification;

	private static ULSEvent_ _eventAccSrvOrphanAppDetectionUnsuccessful;

	private static ULSEvent_ _eventAccSrvRCChicagoBuildNumberNOTFound;

	private static ULSEvent_ _eventAccSrvFailedToAutohealRCChicagoBuildNumber;

	private static ULSEvent_ _eventAccSrvRCChicagoBuildNumberFound;

	private static ULSEvent_sss _eventAccSrv14ConfigDbAccessFailed_sss;

	private static ULSEvent_sssss _eventAccSrv14ConfigDbPropertySet_sssss;

	private static ULSEvent_ss _eventAccSrv14UnexpectedError_ss;

	private static ULSEvent_ss _eventAccSrv14TemplateFileMissing_ss;

	private static ULSEvent_ss _eventAccSrv14InvalidTemplateFile_ss;

	private static ULSEvent_sss _eventAccSrv14CannotAlterMSysASO_sss;

	private static ULSEvent_sss _eventAccSrv14CannotCreateSessionCache_sss;

	private static ULSEvent_ss _eventAccSrv14OutOfMemoryOnADS_ss;

	private static ULSEvent_L _eventAccSrv14FailedToLoadCalcLibrary_u;

	private static ULSEvent_ss _eventAccSrv14ApplicationCreationSucceeded_ss;

	private static ULSEvent_sss _eventAccSrv14ApplicationCreationFailed_sss;

	private static ULSEvent_ss _eventAccSrv14TemplateIOException_ss;

	private static ULSEvent_ss _eventAccSrv14QPInvalidExecutionState_ss;

	private static ULSEvent_ss _eventAccSrv14AdsInvalidOrTimedOutSession_ss;

	private static ULSEvent_ssss _eventAccSrv14WfeWebException_ssss;

	private static ULSEvent_ssss _eventAccSrv14WfeSoapException_ssss;

	private static ULSEvent_ssss _eventAccSrv14WfeUnableToReachAds_ssss;

	private static ULSEvent_s _eventAccSrv14WfeInvalidSessionID_s;

	private static ULSEvent_sss _eventAccSrv14WfeAdsNotAvailable_sss;

	private static ULSEvent_s _eventAccSrv14WfeNoAdsAvailable_s;

	private static ULSEvent_ss _eventAccSrv14WfeAdsAdded_ss;

	private static ULSEvent_ss _eventAccSrv14WfeAdsRemoved_ss;

	private static ULSEvent_ _eventAccSrv14AdsUnableToObtainSPServiceOrInstances;

	private static ULSEvent_ _eventAccSrv14AdsUnableToObtainAccessWebServiceInstance;

	private static ULSEvent_s _eventAccSrv14WfeNoAccessWebServiceApplicationInProxy_s;

	private static ULSEvent_ _eventAccSrv14WfeNoServiceContext;

	private static ULSEvent_ _eventAccSrv14WfeNoDefaultAccessWebServiceApplicationProxy;

	private static ULSEvent_s _eventAccSrv14WfeAccessWebServiceApplicationNotOnline_s;

	private static ULSEvent_s _eventAccSrv14SessionMemoryExceeded_s;

	private static ULSEvent_ssss _eventAccSrv14UnauthorizedAttemptToAccessSession_ssss;

	private static ULSEvent_s _eventAccSrv14WorkbookRefreshLockFailed_s;

	private static ULSEvent_sss _eventAccSrv14WorkbookLoadFailed_sss;

	private static ULSEvent_ss _eventAccSrv14MaxPrivateBytesExceeded_ss;

	private static ULSEvent_ss _eventAccSrv14MemoryAllocationFailed_ss;

	private static ULSEvent_s _eventAccSrv14WfeUnableToDelegate_s;

	private static ULSEvent_ssss _eventAccSrv14ConfigDbListEntryAdded_ssss;

	private static ULSEvent_ssssss _eventAccSrv14ConfigDbListEntryAdded_ssssss;

	private static ULSEvent_ssss _eventAccSrv14ConfigDbListEntryModified_ssss;

	private static ULSEvent_ssssss _eventAccSrv14ConfigDbListEntryModified_ssssss;

	private static ULSEvent_ssss _eventAccSrv14ConfigDbListEntryRemoved_ssss;

	private static ULSEvent_ssssss _eventAccSrv14ConfigDbListEntryRemoved_ssssss;

	private static ULSEvent_s _eventAccSrv14ProcessIdentityCantRetrieveFile_s;

	private static ULSEvent_ _eventAccSrv14WfeLocalAdsNotRunning;

	private static ULSEvent_s _eventAccSrv14WfeInternalError_s;

	private static ULSEvent_s _eventAccSrv14EncryptionTooLowWfe_s;

	private static ULSEvent_sss _eventAccSrv14WfeInternalErrorWithException_sss;

	private static ULSEvent_ssss _eventAccSrv14UnsupportedDataCulture_ssss;

	private static ULSEvent_ssss _eventAccSrv14UnsupportedUICulture_ssss;

	private static ULSEvent_s _eventAccSrv14PartiallySupportedDataCulture_s;

	private static ULSEvent_ssss _eventAccSrv14FailedToLoadWorkbook_WorkbookTooLarge_ssss;

	private static ULSEvent_ssss _eventAccSrv14FailedToLoadWorkbook_WorkbookCacheFull_ssss;

	private static ULSEvent_sss _eventAccSrv14FailedToLoadWorkbook_DiskFull_sss;

	private static ULSEvent_sss _eventAccSrv14FailedToLoadWorkbook_LocationNotTrusted_sss;

	private static ULSEvent_sss _eventAccSrv14FailedToLoadWorkbook_AccessDenied_sss;

	private static ULSEvent_sss _eventAccSrv14FailedToLoadWorkbook_WorkbookLockedRead_sss;

	private static ULSEvent_sss _eventAccSrv14FailedToLoadWorkbook_PathNotFound_sss;

	private static ULSEvent_sss _eventAccSrv14FailedToLoadWorkbook_WorkbookCorrupt_sss;

	private static ULSEvent_ssss _eventAccSrv14FailedToLoadWorkbook_Generic_ssss;

	private static ULSEvent_ssss _eventAccSrv14FailedToLoadWorkbook_WorkbookNotSupported_ssss;

	private static ULSEvent_sss _eventAccSrv14FailedToLoadWorkbook_WorkbookInternalLimit_sss;

	private static ULSEvent_ss _eventAccSrv14IRMedWorkbook_ss;

	private static ULSEvent_ss _eventAccSrv14UserExitedEditSession_ss;

	private static ULSEvent_ _eventAccSrv14ServiceStarting;

	private static ULSEvent_ _eventAccSrv14ServiceStopped;

	private static ULSEvent_s _eventAccSrv14AccessDeniedToNonDomainAccount_s;

	private static ULSEvent_ss _eventAccSrv14EncryptionTooLowEcs_ss;

	private static ULSEvent_sss _eventAccSrv14TemplateFileMissing_sss;

	private static ULSEvent_ssssss _eventAccSrv14TemplateFileLocaleNotFound_ssssss;

	private static ULSEvent_s _eventAccSrv14CompilationStatusMissingFromMSysAso;

	private static ULSEvent_s _eventCmsSpecificXmlFileNotFound_s;

	private static ULSEvent_s _eventCmsCDJobFailed_s;

	private static ULSEvent_ss _eventCmsCDDeleteTempFilesFailed_ss;

	private static ULSEvent_ss _eventCmsCDDeleteQuickDeployItemFailed_ss;

	private static ULSEvent_ss _eventCmsCDDeleteTimerJobFailed_ss;

	private static ULSEvent_ss _eventCmsCDDeleteReportFailed_ss;

	private static ULSEvent_ss _eventCmsCDDeleteJobFailed_ss;

	private static ULSEvent_ss _eventCmsCDDeleteCredFailed_ss;

	private static ULSEvent_ss _eventCmsProvisionError_ss;

	private static ULSEvent_sss _eventCmsRcaSendCompletionEmailFailed_sss;

	private static ULSEvent_s _eventCmsRcaExceptionWhileInjecting_s;

	private static ULSEvent_s _eventCmsRcaDlcError_s;

	private static ULSEvent_ _eventCmsRcaSyncConversionFailedForLackOfLaunchers;

	private static ULSEvent_ss _eventCmsRcaCannotSetRcaPropertiesOnSourceDocument_ss;

	private static ULSEvent_ss _eventCmsRcaFieldNotFoundInLayout_ss;

	private static ULSEvent_s _eventCmsRcaLayoutNotFound_s;

	private static ULSEvent_ss _eventCmsRcaUpdatePageCheckoutFailed_ss;

	private static ULSEvent_ss _eventCmsRcaUpdatePageCheckinFailed_ss;

	private static ULSEvent_ss _eventCmsRcaConversionWarnings_ss;

	private static ULSEvent_sss _eventCmsRcaErrorAddingPage_sss;

	private static ULSEvent_ss _eventCmsBlobCacheInvalidRegEx_ss;

	private static ULSEvent_s _eventCmsBlobCacheCantDeserializeMetadata_s;

	private static ULSEvent_s _eventCmsBlobCacheCantDeserializeChangeToken_s;

	private static ULSEvent_ _eventCmsBlobCacheCantDeserializeChangeToken;

	private static ULSEvent_s _eventCmsBlobCacheFlushingCache_s;

	private static ULSEvent_s _eventCmsBlobCacheTrimmingCache_s;

	private static ULSEvent_s _eventCmsHtmlEditorCouldNotProcessHtml_s;

	private static ULSEvent_sss _eventCmsHtmlEditorCouldNotLoadOsafe_sss;

	private static ULSEvent_ssss _eventCmsSpellCheckerCouldNotLoadObject_ssss;

	private static ULSEvent_s _eventCmsToCRootElementNotFound_s;

	private static ULSEvent_ _eventCmsToCLevelElementDataNull;

	private static ULSEvent_ _eventCmsToCLevelSiteMapNodeNull;

	private static ULSEvent_ _eventCmsToCRootLevelElementDataNull;

	private static ULSEvent_ _eventCmsToCRootSiteMapNodeNull;

	private static ULSEvent_ss _eventCmsCDRemoteConnectionFailed_ss;

	private static ULSEvent_ss _eventCmsCDTransferFailed_s;

	private static ULSEvent_ss _eventCmsCDImportFailed_ss;

	private static ULSEvent_ss _eventCmsCDExportFailed_ss;

	private static ULSEvent_s _eventCmsBlobCacheError_s;

	private static ULSEvent_s _eventCmsSchedulingApprovalFailedUnexpectedly_s;

	private static ULSEvent_s _eventCmsSchedulingApprovalSkippedBadStartDate_s;

	private static ULSEvent_s _eventCmsSchedulingApprovalSkippedHistoricalEndDate_s;

	private static ULSEvent_s _eventCmsSchedulingApprovalSkippedInvalidState_s;

	private static ULSEvent_s _eventCmsSchedulingApprovalSkippedUnknownFile_s;

	private static ULSEvent_s _eventCmsSchedulingUnpublishFailedUnexpectedly_s;

	private static ULSEvent_s _eventCmsSchedulingUnpublishSkippedInvalidState_s;

	private static ULSEvent_s _eventCmsSchedulingUnpublishSkippedUnknownFile_s;

	private static ULSEvent_s _eventCmsReusableContentMalformedHeader_s;

	private static ULSEvent_s _eventCmsSmtMoveUnderSiteFailed_s;

	private static ULSEvent_s _eventCmsSmtCopyUnderSiteFailed_s;

	private static ULSEvent_s _eventCmsSmtDeleteSiteFailed_s;

	private static ULSEvent_s _eventCmsCDImportJobTimedOut_s;

	private static ULSEvent_ _eventCmsBlobCacheInvalidSettings;

	private static ULSEvent_ss _eventCmsCantBlobCache_ss;

	private static ULSEvent_ss _eventCmsCantBlobCacheWebConfigProblem_ss;

	private static ULSEvent_ssssssssssssss _eventCmsBlobCacheStarted_ssssssssssssss;

	private static ULSEvent_sss _eventCmsUnpublishedResourcesIdnUriFormatError_sss;

	private static ULSEvent_sss _eventCmsUnpublishedResourcesIdnFileNotFoundError_sss;

	private static ULSEvent_sss _eventCmsUnpublishedResourcesIdnGenericError_sss;

	private static ULSEvent_s _eventCmsFlushingObjectCache_s;

	private static ULSEvent_ssss _eventCmsCBQCouldNotIssueQuery_ssss;

	private static ULSEvent_ss _eventCmsBlobCacheCantSerializeCacheLocation_ss;

	private static ULSEvent_ss _eventCmsBlobCacheCantDeserializeCacheLocation_ss;

	private static ULSEvent_s _eventCmsBlobCacheCreatingNewCache_s;

	private static ULSEvent_sss _eventCmsBlobCacheFailedGeneratingNewCacheLocation_sss;

	private static ULSEvent_s _eventCmsObjectCacheSuperUserMisconfigured_s;

	private static ULSEvent_s _eventCmsObjectCacheSuperReaderMisconfigured_s;

	private static ULSEvent_ss _eventExceptionInWorkflowBulkTaskCompletion;

	private static ULSEvent_ss _eventDlcDBError_ss;

	private static ULSEvent_xs _eventDlcGenericProblem_xs;

	private static ULSEvent_ss _eventDlcReportingCantRemoveTempFile_ss;

	private static ULSEvent_s _eventDropOffZoneJobDropOffZoneCantBeFound_s;

	private static ULSEvent_s _eventDropOffZoneJobRoutingNotEnabled_s;

	private static ULSEvent_ _eventWSS_PdfProtector_HrPdfInitDiscoveryPayload_Fail;

	private static ULSEvent_ _eventWSS_PdfProtector_InitDiscoveryPayloadFilePath_Fail;

	private static ULSEvent_x _eventWSS_PdfProtector_HrRmsAddDiscoveryPayload_Fail;

	private static ULSEvent_s _eventWSS_PdfProtector_InitDiscoveryPayloadFilePath_GetLongPathName;

	private static ULSEvent_s _eventWSS_PdfProtector_InitDiscoveryPayloadFilePath_FileName;

	private static ULSEvent_s _eventWSS_PdfProtector_InitDiscoveryPayloadFilePath_LangId;

	private static ULSEvent_s _eventWSS_PdfProtector_InitDiscoveryPayloadFilePath_FileNotExist;

	private static ULSEvent_x _eventWSS_PdfProtector_InitDiscoveryPayloadFilePath_DefaultLangId;

	private static ULSEvent_ _eventWSS_PdfProtector_HrPdfIsProtected_Protected;

	private static ULSEvent_s _eventWSS_PdfProtector_Function_Start;

	private static ULSEvent_s _eventWSS_PdfProtector_Function_Stop;

	private static ULSEvent_sx _eventWSS_PdfProtector_Function_Threw;

	private static ULSEvent_x _eventWSS_PdfProtector_InputDataLength;

	private static ULSEvent_ _eventWSS_PdfProtector_HrPdfIsProtected_NotSupportedVersion;

	private static ULSEvent_ _eventWSS_PdfProtector_HrPdfIsProtected_DigitallySigned;

	private static ULSEvent_ _eventWSS_PdfProtector_HrPdfIsProtected_NotSpIrmEncrypted;

	private static ULSEvent_xxx _eventWSS_PdfProtector_SkipUnusedXrefEntry;

	private static ULSEvent_s _eventDlcHtmlTrViewerGenericError_s;

	private static ULSEvent_s _eventDlcHtmlTrViewerCantReadConfig_s;

	private static ULSEvent_s _eventDlcHtmlTrViewerIPAddressUnusable_s;

	private static ULSEvent_s _eventDlcHtmlTrViewerNotRemotable_s;

	private static ULSEvent_s _eventDlcHtmlTrViewerCantRegister_s;

	private static ULSEvent_ _eventDlcHtmlTrViewerCantRegisterLBRunning;

	private static ULSEvent_s _eventDlcHtmlTrViewerCantUnregister_s;

	private static ULSEvent_s _eventDlcHtmlTrViewerCantNotify_s;

	private static ULSEvent_s _eventDlcHtmlTrViewerCantStart_s;

	private static ULSEvent_s _eventDlcHtmlTrViewerCantStop_s;

	private static ULSEvent_s _eventDlcHtmlTrViewerCantCreateOutputDir_s;

	private static ULSEvent_s _eventDlcHtmlTrViewerCantDeleteOutputDirRO_s;

	private static ULSEvent_s _eventDlcHtmlTrViewerCantDeleteOutputDir_s;

	private static ULSEvent_ss _eventDlcHtmlTrViewerCantDeleteOutputFile_ss;

	private static ULSEvent_ss _eventDlcHtmlTrViewerCantDeleteOutputDir_ss;

	private static ULSEvent_s _eventDlcHtmlTrViewerCantWriteLocalCopy_s;

	private static ULSEvent_s _eventDlcHtmlTrViewerCantReadLogfile_s;

	private static ULSEvent_s _eventDlcHtmlTrViewerCantConvertFile_s;

	private static ULSEvent_s _eventDlcHtmlTrViewerCantCreateSharedMem_s;

	private static ULSEvent_ss _eventDlcHtmlTrViewerTransAppError_ss;

	private static ULSEvent_ss _eventDlcHtmlTrViewerTransAppKillError_ss;

	private static ULSEvent_s _eventDlcHtmlTrViewerCleanupFailed_s;

	private static ULSEvent_ _eventDlcHtmlTrViewerServiceUnstable;

	private static ULSEvent_s _eventDlcHtmlTrViewerCantReadRegistryConfig_s;

	private static ULSEvent_s _eventDlcHtmlTrLBGenericError_s;

	private static ULSEvent_s _eventDlcHtmlTrLBCantReadConfig_s;

	private static ULSEvent_s _eventDlcHtmlTrLBIPAddressUnusable_s;

	private static ULSEvent_s _eventDlcHtmlTrLBNotRemotable_s;

	private static ULSEvent_s _eventDlcHtmlTrLBCantStart_s;

	private static ULSEvent_s _eventDlcHtmlTrLBCantStop_s;

	private static ULSEvent_s _eventDlcHtmlTrLBCantGetLauncher_s;

	private static ULSEvent_ss _eventDlcHtmlTrLBCantRegister_ss;

	private static ULSEvent_ss _eventDlcHtmlTrLBCantUnregister_ss;

	private static ULSEvent_ss _eventDlcHtmlTrLBCantNotify_ss;

	private static ULSEvent_s _eventDlcHtmlTrLBCantReadRegistryConfig_s;

	private static ULSEvent_sss _eventDlcHtmlTrSvcUpdTimerJobError_sss;

	private static ULSEvent_ss _eventDlcPolRCProvFailed_ss;

	private static ULSEvent_ss _eventDlcPolCantCalExpDate_ss;

	private static ULSEvent_ss _eventDlcPolExpFmlaCorruptBadPeriod_ss;

	private static ULSEvent_s _eventDlcPolExpActCustomNA_s;

	private static ULSEvent_ss _eventDlcPolExpActCustomLoadFailed_ss;

	private static ULSEvent_ss _eventDlcPolExpActFailedItem_ss;

	private static ULSEvent_sss _eventDlcPolExpTimerJobFailedList_sss;

	private static ULSEvent_ss _eventDlcPolExpTimerJobFailedWeb_ss;

	private static ULSEvent_ss _eventDlcPolExpTimerJobFailedSite_ss;

	private static ULSEvent_ss _eventDlcPolUpdProcessingFailedWeb_ss;

	private static ULSEvent_ss _eventDlcPolUpdProcessingFailedSite_ss;

	private static ULSEvent_sss _eventDlcPolUpdProcessingFailedSiteDelPolicy_sss;

	private static ULSEvent_sss _eventDlcPolUpdProcessingFailedItem_sss;

	private static ULSEvent_ss _eventDlcPolFeatureClassNA_ss;

	private static ULSEvent_ss _eventDlcPolCantAddFeature_ss;

	private static ULSEvent_ss _eventDlcPolCantDelFeature_ss;

	private static ULSEvent_ _eventDlcPolCantGenPolicyRptChkLogs;

	private static ULSEvent_s _eventDlcPolCantGenPolicyRpt;

	private static ULSEvent_ _eventDlcPolUpdProcessingStarted;

	private static ULSEvent_ _eventDlcPolUpdProcessingStopped;

	private static ULSEvent_ _eventDlcPolExpTimerJobStarted;

	private static ULSEvent_ _eventDlcPolExpTimerJobStopped;

	private static ULSEvent_sss _eventDlcPolUpdProcessingFailedList_sss;

	private static ULSEvent_ssss _eventDlcPolUpdProcessingFailedItemList_ssss;

	private static ULSEvent_ss _eventDlcRtgInvalidMailNoAttachments_ss;

	private static ULSEvent_s _eventDlcRtgCantResolveMailbox_s;

	private static ULSEvent_s _eventDlcRtgCantSubmitAttachment_s;

	private static ULSEvent_s _eventDlcRtgCantSubmitEmail_s;

	private static ULSEvent_ _eventDlcRtgCantFindEmailSubmittedList;

	private static ULSEvent_ss _eventDlcRtgProcessingFailedWeb_ss;

	private static ULSEvent_ss _eventDlcRtgProcessingFailedSite_ss;

	private static ULSEvent_s _eventDlcRtgUserGroupGone_s;

	private static ULSEvent_ss _eventDlcHoldProcessingFailedSite_ss;

	private static ULSEvent_s _eventDlcHoldSrchProcFailed_s;

	private static ULSEvent_sss _eventDlcHoldCantGenerateReport_sss;

	private static ULSEvent_sss _eventDlcHoldCantSaveReport_sss;

	private static ULSEvent_ _eventDlcHoldTimerJobStarted;

	private static ULSEvent_ _eventDlcHoldTimerJobStopped;

	private static ULSEvent_s _eventDlcLblBarcodeUpdateFailed_s;

	private static ULSEvent_s _eventDlcTmplDiscSpotlightGenerationFailed_s;

	private static ULSEvent_ss _eventDlcWrkflSoapFailure_ss;

	private static ULSEvent_sss _eventDlcRptCantLoadDataSource_sss;

	private static ULSEvent_sss _eventDlcRptCantLoadGenerator_sss;

	private static ULSEvent_sss _eventDlcRptCantLoadTemplate_sss;

	private static ULSEvent_s _eventDlcRptReportIncomplete_s;

	private static ULSEvent_ss _eventDlcRptOutOfMemory_ss;

	private static ULSEvent_ss _eventDlcRptInvalidStgLoc_ss;

	private static ULSEvent_s _eventDlcPolCfgErr_s;

	private static ULSEvent_ss _eventDlcRtgProcessingFailedItem_ss;

	private static ULSEvent_ss _eventDlcPolRptGenSkippedLargeList_ss;

	private static ULSEvent_ss _eventDlcPolUserFieldResolveFailed_ss;

	private static ULSEvent_s _eventDlcLblPolicyLabelUpdateFailed_s;

	private static ULSEvent_ssssss _eventDlcPolicyUpdateFailed_ssssss;

	private static ULSEvent_s _eventDlcPolicySiteDeleteFailed_s;

	private static ULSEvent_sss _eventDlcCompliancePolSiteProcessFailed_sss;

	private static ULSEvent_s _eventDlcDarTaskDequeueFailed_s;

	private static ULSEvent_sss _eventDlcDarTaskProcessingFailed_sss;

	private static ULSEvent_sss _eventDlcUnifiedPolicySyncTimeExceededError_sss;

	private static ULSEvent_sss _eventDlcUnifiedPolicySyncPermanentError_sss;

	private static ULSEvent_sss _eventDlcUnifiedPolicySyncPermanentStatusPublishError_sss;

	private static ULSEvent_sssss _eventDlcCompliancePlaformProcessingError_sssss;

	private static ULSEvent_sss _eventDlcUnifiedDlpPolicyApplicationDlpGenericError_sss;

	private static ULSEvent_sss _eventDlcUnifiedDlpPolicyApplicationDlpPolicyLoadingError_sss;

	private static ULSEvent_sss _eventDlcUnifiedDlpPolicyApplicationDlpPagedReaderQueryError_sss;

	private static ULSEvent_sss _eventDlcUnifiedDlpPolicyApplicationDlpItemProcessingError_sss;

	private static ULSEvent_sss _eventDlcDarTaskMaintenanceFixWorkItem_sss;

	private static ULSEvent_s _eventDlcUnifiedPolicySyncNotificationEnqueueError_s;

	private static ULSEvent_sss _eventDlcUnifiedPolicyWorkItemEnqueueError_sss;

	private static ULSEvent_sss _eventDlcTaskGeneratorError_sss;

	private static ULSEvent_ssss _eventDlcUnifiedDlpPolicyPrerequisiteError_ssss;

	private static ULSEvent_ssss _eventDlcHoldValidationInconsistentHoldsError_ssss;

	private static ULSEvent_ssss _eventDlcHoldValidationFailedError_ssss;

	private static ULSEvent_s _eventEduServerProfileServiceError;

	private static ULSEvent_s _eventEduServerExchangeWebServiceCommunicationFailed;

	private static ULSEvent_s _eventEduServerLoadConfigurationSettingsFailed;

	private static ULSEvent_s _eventEduServerLyncServiceCommunicationFailed;

	private static ULSEvent_ss _eventEduServerSiteProvisioningFailed;

	private static ULSEvent_s _eventEduServerServicesMemoryAllocationFailed;

	private static ULSEvent_s _eventEduServerUnexpectedDataAccessLayerFailure;

	private static ULSEvent_s _eventEduServerEmailNotificationDeliveryFailed;

	private static ULSEvent_s _eventEduServerUnexpectedTimerJobProcessingFailure;

	private static ULSEvent_s _eventEduServerUserProfileLimitReached;

	private static ULSEvent_sssssss _eventIpfsRemovalFailed;

	private static ULSEvent_ssssss _eventIpfsConvertedDataVersionMismatch;

	private static ULSEvent_sssssss _eventIpfsBusinessLogicFailed;

	private static ULSEvent_sssss _eventIpfsCalculationsExceededStackDepth;

	private static ULSEvent_sssss _eventIpfsRulesExceededStackDepth;

	private static ULSEvent_sssss _eventIpfsBusinessLogicExceededReentrantCount;

	private static ULSEvent_sssssss _eventIpfsBusinessLogicExceededTimeout;

	private static ULSEvent_sssssss _eventIpfsBusinessLogicOutOfMemory;

	private static ULSEvent_sssssss _eventIpfsBusinessLogicLoadException;

	private static ULSEvent_ssss _eventIpfsSsoPTAttempted;

	private static ULSEvent_ssss _eventIpfsSsoLogonAttempted;

	private static ULSEvent_sssssss _eventIpfsExceptionAsError;

	private static ULSEvent_sssssss _eventIpfsExceptionAsWarning;

	private static ULSEvent_sssss _eventIpfsWebFilesListLoadFailed;

	private static ULSEvent_sssss _eventIpfsInvalidEventLog;

	private static ULSEvent_sssssss _eventIpfsPostbackFailure;

	private static ULSEvent_sssssssss _eventIpfsDataAdapterQueryFailure;

	private static ULSEvent_sssssss _eventIpfsDataAdapterSubmitFailure;

	private static ULSEvent_ssssssss _eventIpfsActivationFailed;

	private static ULSEvent_ssssssss _eventIpfsDeactivationFailed;

	private static ULSEvent_ssssss _eventIpfsConflictingAssemblyIdentitiesFound;

	private static ULSEvent_ssssss _eventIpfsNonSerializableBusinessLogic;

	private static ULSEvent_sssssss _eventIpfsDoSPostbacksPerSession;

	private static ULSEvent_sssssss _eventIpfsDoSActionsPerPostback;

	private static ULSEvent_sss _eventIpfsUnexpectedSessionStateVersion;

	private static ULSEvent_ssssssss _eventIpfsDataAdapterSecurityErrorSubmit;

	private static ULSEvent_ _eventIpfsSolutionCacheChurning;

	private static ULSEvent_sssssssss _eventIpfsDataAdapterSecurityErrorQuery;

	private static ULSEvent_sssssss _eventIpfsSolutionLoadFailure;

	private static ULSEvent_sssssss _eventIpfsDoSSessionStateSize;

	private static ULSEvent_s _eventLinkReplaceDigSigForm;

	private static ULSEvent_s _eventLinkReplaceIRMForm;

	private static ULSEvent_ssssss _eventIpfsDataConnectionTimeout;

	private static ULSEvent_ssssss _eventIpfsDataConnectionResponseSize;

	private static ULSEvent_ssssss _eventIpfsDataConnectionRoundTrip;

	private static ULSEvent_ssssss _eventIpfsFormLoadTimeExceedsMax;

	private static ULSEvent_ _eventIpfsStateServiceMisconfigured;

	private static ULSEvent_ssss _eventIpfsMissingAdminForm;

	private static ULSEvent_s _eventPpsUnmappedError_s;

	private static ULSEvent_s _eventPpsUnmappedWarning_s;

	private static ULSEvent_s _eventPpsUnmappedInformational_s;

	private static ULSEvent_is _eventPpsUnexpectedError_ds;

	private static ULSEvent_ _eventPpsSharedAccountMisconfigured;

	private static ULSEvent_ss _eventPpsDataSourceSharedAccountMisconfigured_ss;

	private static ULSEvent_ssss _eventPpsDataSourceUnsupportedSQL2000_ssss;

	private static ULSEvent_sssss _eventPpsDataSourceServerNotFoundUser_sssss;

	private static ULSEvent_ssssss _eventPpsDataSourceDatabaseNotFoundUser_ssssss;

	private static ULSEvent_sssssss _eventPpsDataSourceCubeNotFoundUser_sssssss;

	private static ULSEvent_sssss _eventPpsDataSourceServerNotFoundShared_sssss;

	private static ULSEvent_ssssss _eventPpsDataSourceDatabaseNotFoundShared_ssssss;

	private static ULSEvent_sssssss _eventPpsDataSourceCubeNotFoundShared_sssssss;

	private static ULSEvent_sss _eventPpsStoreCreateFailedListAccess_sss;

	private static ULSEvent_sss _eventPpsStoreReadFailedListAccess_sss;

	private static ULSEvent_sss _eventPpsStoreUpdateFailedListAccess_sss;

	private static ULSEvent_sss _eventPpsStoreDeleteFailedListAccess_sss;

	private static ULSEvent_sss _eventPpsStoreCreateFailed_sss;

	private static ULSEvent_sss _eventPpsStoreReadFailed_sss;

	private static ULSEvent_sss _eventPpsStoreUpdateFailed_sss;

	private static ULSEvent_sss _eventPpsStoreDeleteFailed_sss;

	private static ULSEvent_sss _eventPpsStoreReportFailedListType_sss;

	private static ULSEvent_sss _eventPpsStoreScorecardFailedListType_sss;

	private static ULSEvent_sss _eventPpsStoreKpiFailedListType_sss;

	private static ULSEvent_sss _eventPpsStoreFilterFailedListType_sss;

	private static ULSEvent_sss _eventPpsStoreDashboardFailedListType_sss;

	private static ULSEvent_sss _eventPpsStoreIndicatorFailedListType_sss;

	private static ULSEvent_sss _eventPpsStoreDataSourceFailedListType_sss;

	private static ULSEvent_sss _eventPpsStoreUnknownFailedListType_sss;

	private static ULSEvent_ssss _eventPpsStoreCreateFailedNameCollision_ssss;

	private static ULSEvent_ssss _eventPpsStoreUpdateFailedNameCollision_ssss;

	private static ULSEvent_ _eventPpsServiceApplicationNotConfiguredForWebApplication;

	private static ULSEvent_ _eventPpsStoreCannotConnectToDB;

	private static ULSEvent_ssssss _eventPpsTrustedLocationAdded_ssssss;

	private static ULSEvent_ssssss _eventPpsTrustedLocationDeleted_ssssss;

	private static ULSEvent_ssss _eventPpsDataSourceCannotGetWindowsIdentity_ssss;

	private static ULSEvent_sss _eventPpsDataSourceCannotGetWindowsIdentityForNonWindowsClaim_sss;

	private static ULSEvent_ _eventPpsServiceApplicationProxyThreadAborted;

	private static ULSEvent_s _eventPpsServiceApplicationUnavailable_s;

	private static ULSEvent_s _eventPpsServiceProcIdChanged_UpdateTargetAppFailed_s;

	private static ULSEvent_s _eventPpsServiceGetUSAPasswordFailed_s;

	private static ULSEvent_ss _eventPpsServiceSetUSAPasswordFailedDetails_ss;

	private static ULSEvent_s _eventPpsGetSecureStoreProxyFailed_s;

	private static ULSEvent_s _eventPpsServiceSetUSAPasswordFailed_s;

	private static ULSEvent_sss _eventPpsDataSourceUnsupportedSQL2000Cs_sss;

	private static ULSEvent_ssss _eventPpsDataSourceServerNotFoundUserCs_ssss;

	private static ULSEvent_ssss _eventPpsDataSourceDatabaseNotFoundUserCs_ssss;

	private static ULSEvent_ssss _eventPpsDataSourceCubeNotFoundUserCs_ssss;

	private static ULSEvent_ssss _eventPpsDataSourceServerNotFoundSharedCs_ssss;

	private static ULSEvent_ssss _eventPpsDataSourceDatabaseNotFoundSharedCs_ssss;

	private static ULSEvent_ssss _eventPpsDataSourceCubeNotFoundSharedCs_ssss;

	private static ULSEvent_sss _eventPpsStoreReportFailedListContentType_sss;

	private static ULSEvent_sss _eventPpsStoreScorecardFailedListContentType_sss;

	private static ULSEvent_sss _eventPpsStoreKpiFailedListContentType_sss;

	private static ULSEvent_sss _eventPpsStoreFilterFailedListContentType_sss;

	private static ULSEvent_sss _eventPpsStoreDashboardFailedListContentType_sss;

	private static ULSEvent_sss _eventPpsStoreIndicatorFailedListContentType_sss;

	private static ULSEvent_sss _eventPpsStoreDataSourceFailedListContentType_sss;

	private static ULSEvent_sss _eventPpsStoreUnknownFailedListContentType_sss;

	private static ULSEvent_ssss _eventPpsDataSourceTimeoutSharedCs_ssss;

	private static ULSEvent_ssss _eventPpsDataSourceTimeoutUserCs_ssss;

	private static ULSEvent_sssssss _eventPpsDataSourceTimeoutUser_sssssss;

	private static ULSEvent_sssssss _eventPpsDataSourceTimeoutShared_sssssss;

	private static ULSEvent_sss _eventPpsServiceSaveTemporaryReportInvalidPermissions_sss;

	private static ULSEvent_s _eventPpsMaintenanceJobFailure_s;

	private static ULSEvent_s _eventPpsServiceGetTargetAppCredentialsFailed_s;

	private static ULSEvent_sss _eventPpsDataSourceTargetAppMisconfigured_sss;

	private static ULSEvent_s _eventPpsServiceTargetAppCredentialsFailed_s;

	private static ULSEvent_s _eventPpsServiceTargetAppMissing_s;

	private static ULSEvent_s _eventPpsServiceGetWindowsTargetAppCredentialsFailed_s;

	private static ULSEvent_xss _eventTranslationServicesSqlExceptionEvent;

	private static ULSEvent_sss _eventTranslationServicesTimerJobFailed;

	private static ULSEvent_s _eventTranslationServicesMachineTranslationFailure;

	private static ULSEvent_sss _eventTranslationServicesServiceConnectionFailure;

	private static ULSEvent_ss _eventTranslationServicesContentConnectionFailure;

	private static ULSEvent_s _eventTranslationServicesUnexpectedWorkerFailure;

	private static ULSEvent_ss _eventTranslationServicesItemExceededMaxSyncConversion;

	private static ULSEvent_ss _eventTranslationSiteCollectionThrottled;

	private static ULSEvent_ss _eventTranslationTenantThrottled;

	private static ULSEvent_ss _eventTranslationJobThrottled;

	private static ULSEvent_sss _eventTranslationJobThrottledTenant;

	private static ULSEvent_sss _eventSpsCreateMySiteFailure;

	private static ULSEvent_ss _eventSpsCommitUserProfileFailure;

	private static ULSEvent_sss _eventSpsWSRP_Runtime_Error;

	private static ULSEvent_sss _eventSpsIView_Runtime_Error;

	private static ULSEvent_s _eventSpsFeaturePushdown_Failure;

	private static ULSEvent_ _eventSpsFeaturePushdown_PartialSuccess;

	private static ULSEvent_ _eventSpsFeaturePushdown_Success;

	private static ULSEvent_ss _eventSpsSiteSynchFailed;

	private static ULSEvent_ss _eventSpsSweepSynchFailed;

	private static ULSEvent_ss _eventSpsContentDBSynchFailed;

	private static ULSEvent_s _eventSpsSynchSchedulerFailed;

	private static ULSEvent_ss _eventSpsBdcMetadataException;

	private static ULSEvent_sss _eventSpsBdcDatabaseAdapterConnectionException;

	private static ULSEvent_ssss _eventSpsBdcDatabaseAdapterExecutionException;

	private static ULSEvent_ssss _eventSpsBdcWebServiceProxyGenerationException;

	private static ULSEvent_sssss _eventSpsBdcWebServiceAdapterExecutionException;

	private static ULSEvent_sssss _eventSpsBdcWebServiceAdapterWebException;

	private static ULSEvent_s _eventSpsSiteDirectoryScanJob_Failure;

	private static ULSEvent_s _eventSpsSyncCommandLine;

	private static ULSEvent_s _eventSpsWmaErrorWritingToCache;

	private static ULSEvent_sss _eventSpsWmaCreateFieldFailedWithConflict;

	private static ULSEvent_sss _eventSpsWmaCreateFieldFailed;

	private static ULSEvent_ss _eventSpsWmaCreatedFieldDoesNotExist;

	private static ULSEvent_ss _eventSpsWmaExpectedFieldDoesNotExist;

	private static ULSEvent_s _eventSpsWmaFailedBindingToList;

	private static ULSEvent_s _eventSpsWmaExceptionQueryingList;

	private static ULSEvent_s _eventSpsWmaExceptionExecutingAction;

	private static ULSEvent_s _eventSpsWmaErrorUpdatingExchangeSyncSetting;

	private static ULSEvent_s _eventSpsWmaErrorCreatingExchangeSyncUpdate;

	private static ULSEvent_ss _eventSpsWmaErrorWritingExchangeSyncBeginTime;

	private static ULSEvent_ss _eventSpsWmaErrorMarkingRowCompleted;

	private static ULSEvent_ss _eventSpsWmaExceptionStartingExchangeSyncLoopBack;

	private static ULSEvent_ss _eventSpsWmaExceptionSettingExchangeEwsUrl;

	private static ULSEvent_s _eventSpsWmaExchangeUserNotFound;

	private static ULSEvent_ss _eventSpsWmaFailedToDeserializeCredentials;

	private static ULSEvent_sis _eventSpsWmaExceptionCallingSearch;

	private static ULSEvent_ss _eventSpsWmaServerTooBusyException;

	private static ULSEvent_ssss _eventSpsWmaExceptionCallingProvider;

	private static ULSEvent_ss _eventSpsWmaProviderNotFound;

	private static ULSEvent_ss _eventSpsWmaExceptionExecutingSync;

	private static ULSEvent_s _eventSpsWmaFailedToReleaseLock;

	private static ULSEvent_s _eventSpsWmaFailedToNotifyRefreshComplete;

	private static ULSEvent_s _eventSpsWmaExceptionCreatingMultiFarmRefresh;

	private static ULSEvent_s _eventSpsWmaExceptionCreatingFarmLevelRefresh;

	private static ULSEvent_ss _eventSpsWmaExceptionCallinS2SForRemoteFarmRefresh;

	private static ULSEvent_ss _eventSpsWmaErrorSendingProviderUpdateToMySiteFarm;

	private static ULSEvent_s _eventSpsWmaExceptionMakingLocalOMCall;

	private static ULSEvent_s _eventSpsWmaLockTimedOut;

	private static ULSEvent_ _eventSpsWmaErrorWritingRefreshLogEntry;

	private static ULSEvent_s _eventSpsWmaExceptionLoadingUserProfileManager;

	private static ULSEvent_ss _eventSpsWmaExceptionLoadingMySiteHost;

	private static ULSEvent_ _eventSpsWmaEmptyMySiteHostUrl;

	private static ULSEvent_s _eventSpsWmaCannotConnectToMySiteHost;

	private static ULSEvent_s _eventSpsWmaFailedToLoadMySite;

	private static ULSEvent_s _eventSpsWmaMySiteNoLongerExists;

	private static ULSEvent_ss _eventSpsWmaExceptionCreatingPersonalSite;

	private static ULSEvent_s _eventSpsWmaCouldNotLoadUserProfile;

	private static ULSEvent_sss _eventSpsWmaFullLoadOfUserProfile;

	private static ULSEvent_s _eventSpsWmaExceptionLoadingUserProfile;

	private static ULSEvent_ _eventSpsWmaCouldNotLoadUserProfileService;

	private static ULSEvent_s _eventSpsWmaWorkManagementEndpointAddressNotFound;

	private static ULSEvent_ _eventSpsWmaAccessDeniedForBeginFarmLevelRefresh;

	private static ULSEvent_s _eventSpsWmaExceptionValidatingSiteSubscription;

	private static ULSEvent_s _eventSpsWmaExceptionActivatingExchangeSyncFeature;

	private static ULSEvent_sss _eventSpsWmaTaskCircularHierarchy;

	private static ULSEvent_s _eventSpsWmaSPWebApplicationDoesNotExist;

	private static ULSEvent_s _eventSpsWmaDuplicateLocation;

	private static ULSEvent_s _eventSpsWmaExceptionSyncingList;

	private static ULSEvent_ss _eventSpsWmaTaskNotFound;

	private static ULSEvent_ss _eventSpsWmaExceptionBuildingUri;

	private static ULSEvent_s _eventSpsWmaExceptionExecutingAsyncAction;

	private static ULSEvent_ss _eventSpsWmaErrorCallingSearch;

	private static ULSEvent_s _eventSpsWmaEmptyAccountName;

	private static ULSEvent_ss _eventSpsWmaCouldNotLoadItem;

	private static ULSEvent_s _eventSpsFeedCacheLMTRepopulationFailed;

	private static ULSEvent_ss _eventSpsFeedCacheEntityRepopulationFailed;

	private static ULSEvent_ss _eventSpsWmaFieldDoesNotExist;

	private static ULSEvent_siss _eventSpsWmaListQueryGotThrottled;

	private static ULSEvent_isss _eventSpsWmaIndexFieldFailedWithConflict;

	private static ULSEvent_isss _eventSpsWmaIndexFieldFailed;

	private static ULSEvent_iss _eventSpsWmaExpectedIndexIncorrect;

	private static ULSEvent_ss _eventSpxGenericEvent;

	private static ULSEvent_ss _eventSECURESTORE_GET_CREDENTIALS_FAILED;

	private static ULSEvent_ss _eventSECURESTORE_SET_CREDENTIALS_FAILED;

	private static ULSEvent_ss _eventSECURESTORE_LOAD_MASTER_SECRET_FAILED;

	private static ULSEvent_ss _eventSECURESTORE_EXCEPTION;

	private static ULSEvent_ss _eventSECURESTORE_CREATE_MASTER_SECRET_FAILED;

	private static ULSEvent_ss _eventSECURESTORE_AUDIT_FAILED;

	private static ULSEvent_ss _eventSECURESTORE_REENCRYPT_CREDENTIAL_FAILED;

	private static ULSEvent_s _eventSECURESTORE_REENCRYPT_CREDENTIAL_STARTED;

	private static ULSEvent_s _eventSECURESTORE_REENCRYPT_CREDENTIAL_FINISHED;

	private static ULSEvent_ss _eventSECURESTORE_RESTORE_MASTER_SECRET_FAILED;

	private static ULSEvent_ss _eventSECURESTORE_GET_APPLICATIONS_FAILED;

	private static ULSEvent_ss _eventSECURESTORE_GET_APPLICATION_FIELDS_FAILED;

	private static ULSEvent_ss _eventSECURESTORE_GET_MASTER_SECRET_FAILED;

	private static ULSEvent_ss _eventSECURESTORE_GET_CREDENTIALS_USING_TICKET_FAILED;

	private static ULSEvent_ss _eventSECURESTORE_GET_APPLICATION_FAILED;

	private static ULSEvent_sss _eventSECURESTORE_SQLEXCEPTION;

	private static ULSEvent_ss _eventSECURESTORE_PURGE_AUDIT_RECORDS_FAILED;

	private static ULSEvent_s _eventSECURESTORE_PURGE_AUDIT_RECORDS_RESULTS_SUCCESS;

	private static ULSEvent_ss _eventSECURESTORE_PROXY_UNEXPECTED_EXCEPTION;

	private static ULSEvent_ss _eventSECURESTORE_PURGE_TICKETS_FAILED;

	private static ULSEvent_s _eventSECURESTORE_PURGE_TICKET_RESULTS_SUCCESS;

	private static ULSEvent_ss _eventSECURESTORE_ISSUE_TICKET_FAILED;

	private static ULSEvent_ss _eventSECURESTORE_GET_MASTER_SECRET_FAILED_SPO;

	private static ULSEvent_s _eventSECURESTORE_VERIFY_MASTER_SECRET_FAILED;

	private static ULSEvent_ss _eventSECURESTORE_APP_IN_DISABLED_STATUS;

	private static ULSEvent_s _eventVsrvRasterizationFailed;

	private static ULSEvent_ss _eventVsrvFileNotFound;

	private static ULSEvent_s _eventVsrvPrimaryKeyColumnDeleted;

	private static ULSEvent_ss _eventVsrvInvalidDataTypeInODCCache;

	private static ULSEvent_ss _eventVsrvInvalidDataTypeInPublishedCache;

	private static ULSEvent_ss _eventVsrvInvalidDataTypeInRenderedCache;

	private static ULSEvent_s _eventVsrvConfigurationManagerNotFound;

	private static ULSEvent_si _eventVsrvTrustedDataProviderError;

	private static ULSEvent_ss _eventVsrvRasterDiagramGenerationFailed;

	private static ULSEvent_ss _eventVsrvVectorDiagramGenerationFailed;

	private static ULSEvent_sss _eventVsrvFailedToGetRasterDiagram;

	private static ULSEvent_sss _eventVsrvFailedToGetVectorDiagram;

	private static ULSEvent_ss _eventVsrvApplicationProxyInvalidEndpoint;

	private static ULSEvent_ss _eventVsrvDataProviderConnectionFailed;

	private static ULSEvent_ss _eventVsrvFileParseFailed;

	private static ULSEvent_s _eventVsrvRasterizerInitializationFailed;

	private static ULSEvent_ss _eventVsrvVSDXFileParseError;

	private static ULSEvent_sss _eventVsrvVSDXFailedToGetDiagram;

	private static ULSEvent_sss _eventVsrvVSDXDiagramGenerationFailed;

	private static ULSEvent_ss _eventVsrvFailedToGetXMLFromStateService;

	private static ULSEvent_ss _eventVsrvFailedToSaveComment;

	private static ULSEvent_s _eventVsrvServiceUnavailable;

	private static ULSEvent_s _eventVsrvSecureStoreNotConfigured;

	private static ULSEvent_ _eventVsrvCacheNotFound;

	private static ULSEvent_s _eventVsrvPermissionDenied;

	private static ULSEvent_sss _eventVsrvConnectionPermissionDenied;

	private static ULSEvent_ _eventVsrvTimeoutExceeded;

	private static ULSEvent_s _eventWacPptConversionDllLoadErrorEvent;

	private static ULSEvent_ _eventWacPptViewingItemRetrievalErrorEvent;

	private static ULSEvent_ _eventWacPptEditingRequestProcessErrorEvent;

	private static ULSEvent_s _eventWacWordThirdPartyPDFConverterFailed;

	private static ULSEvent_s _eventWacWordThirdPartyXPSConverterFailed;

	private static ULSEvent_s _eventWacWordMobileWacFilterNotFound;

	private static ULSEvent_s _eventWacPptBroadcastServiceUserErrorEvent;

	private static ULSEvent_ _eventWacAppManagerConversionProgressStalled;

	private static ULSEvent_ _eventWacMissingAppServerHostProcesses;

	private static ULSEvent_ _eventWacWordNewerVersion;

	private static ULSEvent_s _eventWacBackendNotReachable;

	private static ULSEvent_ _eventWacWordIntlLoadFailure;

	private static ULSEvent_sll _eventWacSharepointFileTooBigForCache;

	private static ULSEvent_sss _eventWacSharepointCacheCreationError;

	private static ULSEvent_xss _eventWordServicesSqlExceptionEvent;

	private static ULSEvent_ss _eventWordServicesTimerJobInactive;

	private static ULSEvent_ss _eventWordServicesItemExceededMaxSyncConversion;

	private static ULSEvent_lss _eventESMaxRequestDurationExceeded_d;

	private static ULSEvent_s _eventESInvalidOrTimedOutSession;

	private static ULSEvent_ssss _eventESUnauthorizedAttemptToAccessSession_ss;

	private static ULSEvent_ssss _eventESFailedToLoadWorkbook_WorkbookTooLarge_ss;

	private static ULSEvent_ssss _eventESFailedToLoadWorkbook_WorkbookCacheFull_ss;

	private static ULSEvent_sss _eventESFailedToLoadWorkbook_DiskFull_s;

	private static ULSEvent_sss _eventESFailedToLoadWorkbook_LocationNotTrusted_s;

	private static ULSEvent_sss _eventESFailedToLoadWorkbook_AccessDenied_s;

	private static ULSEvent_sss _eventESFailedToLoadWorkbook_WorkbookLockedRead_s;

	private static ULSEvent_sss _eventESFailedToLoadWorkbook_PathNotFound_s;

	private static ULSEvent_sss _eventESFailedToLoadWorkbook_WorkbookCorrupt_s;

	private static ULSEvent_ssss _eventESFailedToLoadWorkbook_Generic_ss;

	private static ULSEvent_s _eventESExcelServerInternalError_s;

	private static ULSEvent_ssss _eventESDataRefreshFailed_ss;

	private static ULSEvent_sss _eventESFailedToLoadWorkbook_NotSupportedFileFormat_s;

	private static ULSEvent_ssss _eventESUnsupportedDataProvider_ss;

	private static ULSEvent_ssss _eventESUnsupportedDataCulture_ssss;

	private static ULSEvent_ssss _eventESUnsupportedUICulture_ssss;

	private static ULSEvent_ss _eventESIntegratedFailed_ss;

	private static ULSEvent_ss _eventESNoneFailed_ss;

	private static ULSEvent_ss _eventESStoredFailed_ss;

	private static ULSEvent_sss _eventESNoSSOUsername_sss;

	private static ULSEvent_s _eventESEncryptionTooLowWfe_s;

	private static ULSEvent_ss _eventESEncryptionTooLowEcs_ss;

	private static ULSEvent_ _eventESWfeInvalidSessionID;

	private static ULSEvent_sss _eventESSaveFailed_s;

	private static ULSEvent_sss _eventESChartGreaterThanMaxChartSize_s;

	private static ULSEvent_sss _eventESChartImageGenFailed_s;

	private static ULSEvent_s _eventESFileNotDeletedDuringPurgeOfWorkbookCache_s;

	private static ULSEvent_ssss _eventESAbortedOpenOnRefreshFailure_ss;

	private static ULSEvent_sss _eventESInternalSSOFailure_sss;

	private static ULSEvent_s _eventESUnexpectedWorkbookFailure_s;

	private static ULSEvent_s _eventESWorkbookCacheCannotBeCreated_s;

	private static ULSEvent_ _eventESServiceStarting;

	private static ULSEvent_ _eventESServiceStopped;

	private static ULSEvent_sss _eventESWfeUnableToReachEcs_s;

	private static ULSEvent_ss _eventESWfeEcsNotAvailable_ss;

	private static ULSEvent_ _eventESWfeNoEcsAvailable;

	private static ULSEvent_s _eventESWfeInternalError_s;

	private static ULSEvent_sss _eventESWfeInternalErrorWithException_sss;

	private static ULSEvent_s _eventESWfeEcsAdded_s;

	private static ULSEvent_s _eventESWfeEcsRemoved_s;

	private static ULSEvent_ssss _eventESWfeWebException_ss;

	private static ULSEvent_ssss _eventESWfeSoapException_ss;

	private static ULSEvent_ _eventESWfeUnableToDelegate;

	private static ULSEvent_s _eventESConfigDbAccessFailed_s;

	private static ULSEvent_ss _eventESNoIntegratedConnectionsAllowed;

	private static ULSEvent_s _eventESAccessDeniedToNonDomainAccount;

	private static ULSEvent_ss _eventESIRMedWorkbook;

	private static ULSEvent_ss _eventESMaxPrivateBytesExceeded;

	private static ULSEvent_ss _eventESMemoryAllocationFailed;

	private static ULSEvent_ _eventESWfeLocalEcsNotRunning;

	private static ULSEvent_sss _eventESUdfInitFailure;

	private static ULSEvent_ss _eventESUdfLoadFailure;

	private static ULSEvent_s _eventESUdfNoUdfs;

	private static ULSEvent_sssss _eventESUdfAmbiguityFound;

	private static ULSEvent_ssss _eventESFailedToLoadWorkbook_WorkbookNotSupported_ss;

	private static ULSEvent_ss _eventESUdfUnsupportedClassAbstract;

	private static ULSEvent_ss _eventESUdfUnsupportedClassNoDefCtor;

	private static ULSEvent_ssss _eventESUdfUnsupportedMethodBadArgumentModifier;

	private static ULSEvent_ssss _eventESUdfUnsupportedMethodBadArgumentType;

	private static ULSEvent_ssss _eventESUdfUnsupportedMethodBadReturnType;

	private static ULSEvent_sss _eventESUdfUnsupportedMethodNoReturnValueType;

	private static ULSEvent_s _eventESDclNotTrusted_s;

	private static ULSEvent_sssss _eventESAllowExternalDataDisabled_sss;

	private static ULSEvent_sslss _eventESQueryTimeout_ssdss;

	private static ULSEvent_sss _eventESInvalidODCFile_s;

	private static ULSEvent_ssss _eventESUdfException;

	private static ULSEvent_sss _eventESConfigDbPropertySet_sss;

	private static ULSEvent_ssss _eventESConfigDbListEntryAdded_ssss;

	private static ULSEvent_ssssss _eventESConfigDbListEntryAdded_ssssss;

	private static ULSEvent_ssss _eventESConfigDbListEntryModified_ssss;

	private static ULSEvent_ssssss _eventESConfigDbListEntryModified_sssss;

	private static ULSEvent_ssss _eventESConfigDbListEntryRemoved_sss;

	private static ULSEvent_ssssss _eventESConfigDbListEntryRemoved_sssss;

	private static ULSEvent_lss _eventESQueryQueued_dss;

	private static ULSEvent_sss _eventESFailedToLoadWorkbook_WorkbookInternalLimit_s;

	private static ULSEvent_s _eventESProcessIdentityCantRetrieveFile_s;

	private static ULSEvent_sss _eventESPartiallySupportedDataCulture_ss;

	private static ULSEvent_ss _eventESUserEnteredEditSession;

	private static ULSEvent_ss _eventESUserExitedEditSession;

	private static ULSEvent_ssssss _eventESTemplateFileLocaleNotFound_ssssss;

	private static ULSEvent_sss _eventESTemplateFileMissing_sss;

	private static ULSEvent_lssss _eventESNullAccessViolation_dss;

	private static ULSEvent_lssss _eventESNonNullAccessViolation_dss;

	private static ULSEvent_ssss _eventESArrayOutOfBounds_ss;

	private static ULSEvent_s _eventESSessionMemoryExceeded_s;

	private static ULSEvent_s _eventESSiteCollectionMemoryExceeded_s;

	private static ULSEvent_s _eventESSiteCollectionCPUUsageExceeded_s;

	private static ULSEvent_s _eventESSiteCollectionChartCPUUsageExceeded_s;

	private static ULSEvent_s _eventESXlsConversionFailed_s;

	private static ULSEvent_sss _eventESWorkbookLoadFailed_s;

	private static ULSEvent_s _eventESWorkbookSaveFailed_s;

	private static ULSEvent_s _eventESWorkbookRefreshLockFailed_s;

	private static ULSEvent_s _eventESSiteCollectionAggregateConversionTimeExceeded_s;

	private static ULSEvent_s _eventESSiteCollectionTooManyConversions_s;

	private static ULSEvent_sss _eventESExternalDataProviderMessage_sss;

	public static ULSEvent_s eventSearchServiceStarted
	{
		get
		{
			if (_eventSearchServiceStarted == null)
			{
				_eventSearchServiceStarted = new ULSEvent_s(29626368u);
			}
			return _eventSearchServiceStarted;
		}
	}

	public static ULSEvent_s eventSearchServiceStopped
	{
		get
		{
			if (_eventSearchServiceStopped == null)
			{
				_eventSearchServiceStopped = new ULSEvent_s(29626369u);
			}
			return _eventSearchServiceStopped;
		}
	}

	public static ULSEvent_s eventSearchGathererOutOfMemory
	{
		get
		{
			if (_eventSearchGathererOutOfMemory == null)
			{
				_eventSearchGathererOutOfMemory = new ULSEvent_s(29626370u);
			}
			return _eventSearchGathererOutOfMemory;
		}
	}

	public static ULSEvent_ss eventSearchSystemException
	{
		get
		{
			if (_eventSearchSystemException == null)
			{
				_eventSearchSystemException = new ULSEvent_ss(29626371u);
			}
			return _eventSearchSystemException;
		}
	}

	public static ULSEvent_s eventSearchGathererConfigError
	{
		get
		{
			if (_eventSearchGathererConfigError == null)
			{
				_eventSearchGathererConfigError = new ULSEvent_s(29626372u);
			}
			return _eventSearchGathererConfigError;
		}
	}

	public static ULSEvent_s eventSearchGathererTransactionCreateError
	{
		get
		{
			if (_eventSearchGathererTransactionCreateError == null)
			{
				_eventSearchGathererTransactionCreateError = new ULSEvent_s(29626373u);
			}
			return _eventSearchGathererTransactionCreateError;
		}
	}

	public static ULSEvent_ss eventSearchGathererCrawlNotStarted
	{
		get
		{
			if (_eventSearchGathererCrawlNotStarted == null)
			{
				_eventSearchGathererCrawlNotStarted = new ULSEvent_ss(29626374u);
			}
			return _eventSearchGathererCrawlNotStarted;
		}
	}

	public static ULSEvent_ss eventSearchGathererAdviseFailed
	{
		get
		{
			if (_eventSearchGathererAdviseFailed == null)
			{
				_eventSearchGathererAdviseFailed = new ULSEvent_ss(29626375u);
			}
			return _eventSearchGathererAdviseFailed;
		}
	}

	public static ULSEvent_ss eventSearchGathererTransactionFailed
	{
		get
		{
			if (_eventSearchGathererTransactionFailed == null)
			{
				_eventSearchGathererTransactionFailed = new ULSEvent_ss(29626376u);
			}
			return _eventSearchGathererTransactionFailed;
		}
	}

	public static ULSEvent_s eventSearchGathererObjectInitFailed
	{
		get
		{
			if (_eventSearchGathererObjectInitFailed == null)
			{
				_eventSearchGathererObjectInitFailed = new ULSEvent_s(29626377u);
			}
			return _eventSearchGathererObjectInitFailed;
		}
	}

	public static ULSEvent_ss eventSearchGathererPluginInitFailed
	{
		get
		{
			if (_eventSearchGathererPluginInitFailed == null)
			{
				_eventSearchGathererPluginInitFailed = new ULSEvent_ss(29626378u);
			}
			return _eventSearchGathererPluginInitFailed;
		}
	}

	public static ULSEvent_s eventSearchGathererServiceInitFailed
	{
		get
		{
			if (_eventSearchGathererServiceInitFailed == null)
			{
				_eventSearchGathererServiceInitFailed = new ULSEvent_s(29626379u);
			}
			return _eventSearchGathererServiceInitFailed;
		}
	}

	public static ULSEvent_ss eventSearchGathererCrawlSeedFailed
	{
		get
		{
			if (_eventSearchGathererCrawlSeedFailed == null)
			{
				_eventSearchGathererCrawlSeedFailed = new ULSEvent_ss(29626380u);
			}
			return _eventSearchGathererCrawlSeedFailed;
		}
	}

	public static ULSEvent_ss eventSearchGathererRegistryValueMissing
	{
		get
		{
			if (_eventSearchGathererRegistryValueMissing == null)
			{
				_eventSearchGathererRegistryValueMissing = new ULSEvent_ss(29626381u);
			}
			return _eventSearchGathererRegistryValueMissing;
		}
	}

	public static ULSEvent_ss eventSearchGathererStatusChangeFailed
	{
		get
		{
			if (_eventSearchGathererStatusChangeFailed == null)
			{
				_eventSearchGathererStatusChangeFailed = new ULSEvent_ss(29626382u);
			}
			return _eventSearchGathererStatusChangeFailed;
		}
	}

	public static ULSEvent_s eventSearchGathererResetStart
	{
		get
		{
			if (_eventSearchGathererResetStart == null)
			{
				_eventSearchGathererResetStart = new ULSEvent_s(29626383u);
			}
			return _eventSearchGathererResetStart;
		}
	}

	public static ULSEvent_s eventSearchGathererPauseStart
	{
		get
		{
			if (_eventSearchGathererPauseStart == null)
			{
				_eventSearchGathererPauseStart = new ULSEvent_s(29626384u);
			}
			return _eventSearchGathererPauseStart;
		}
	}

	public static ULSEvent_s eventSearchGathererResumed
	{
		get
		{
			if (_eventSearchGathererResumed == null)
			{
				_eventSearchGathererResumed = new ULSEvent_s(29626385u);
			}
			return _eventSearchGathererResumed;
		}
	}

	public static ULSEvent_ss eventSearchGathererNoCrawlSeeds
	{
		get
		{
			if (_eventSearchGathererNoCrawlSeeds == null)
			{
				_eventSearchGathererNoCrawlSeeds = new ULSEvent_ss(29626386u);
			}
			return _eventSearchGathererNoCrawlSeeds;
		}
	}

	public static ULSEvent_s eventSearchGathererFromNotSet
	{
		get
		{
			if (_eventSearchGathererFromNotSet == null)
			{
				_eventSearchGathererFromNotSet = new ULSEvent_s(29626387u);
			}
			return _eventSearchGathererFromNotSet;
		}
	}

	public static ULSEvent_s eventSearchGathererStopStart
	{
		get
		{
			if (_eventSearchGathererStopStart == null)
			{
				_eventSearchGathererStopStart = new ULSEvent_s(29626388u);
			}
			return _eventSearchGathererStopStart;
		}
	}

	public static ULSEvent_s eventSearchGathererDiskFull
	{
		get
		{
			if (_eventSearchGathererDiskFull == null)
			{
				_eventSearchGathererDiskFull = new ULSEvent_s(29626389u);
			}
			return _eventSearchGathererDiskFull;
		}
	}

	public static ULSEvent_ss eventSearchGathererPluginManagerInitFailed
	{
		get
		{
			if (_eventSearchGathererPluginManagerInitFailed == null)
			{
				_eventSearchGathererPluginManagerInitFailed = new ULSEvent_ss(29626390u);
			}
			return _eventSearchGathererPluginManagerInitFailed;
		}
	}

	public static ULSEvent_s eventSearchGathererAppInitFailed
	{
		get
		{
			if (_eventSearchGathererAppInitFailed == null)
			{
				_eventSearchGathererAppInitFailed = new ULSEvent_s(29626391u);
			}
			return _eventSearchGathererAppInitFailed;
		}
	}

	public static ULSEvent_s eventSearchGathererDaemonTerminated
	{
		get
		{
			if (_eventSearchGathererDaemonTerminated == null)
			{
				_eventSearchGathererDaemonTerminated = new ULSEvent_s(29626392u);
			}
			return _eventSearchGathererDaemonTerminated;
		}
	}

	public static ULSEvent_sss eventSearchGathererProtocolHandlerLoadFailed
	{
		get
		{
			if (_eventSearchGathererProtocolHandlerLoadFailed == null)
			{
				_eventSearchGathererProtocolHandlerLoadFailed = new ULSEvent_sss(29626393u);
			}
			return _eventSearchGathererProtocolHandlerLoadFailed;
		}
	}

	public static ULSEvent_sss eventSearchGathererProtocolHandlerInitFailed
	{
		get
		{
			if (_eventSearchGathererProtocolHandlerInitFailed == null)
			{
				_eventSearchGathererProtocolHandlerInitFailed = new ULSEvent_sss(29626394u);
			}
			return _eventSearchGathererProtocolHandlerInitFailed;
		}
	}

	public static ULSEvent_s eventSearchGathererInvalidNetworkAccessAccount
	{
		get
		{
			if (_eventSearchGathererInvalidNetworkAccessAccount == null)
			{
				_eventSearchGathererInvalidNetworkAccessAccount = new ULSEvent_s(29626395u);
			}
			return _eventSearchGathererInvalidNetworkAccessAccount;
		}
	}

	public static ULSEvent_sssss eventSearchGathererLocalGroupNotExpanded
	{
		get
		{
			if (_eventSearchGathererLocalGroupNotExpanded == null)
			{
				_eventSearchGathererLocalGroupNotExpanded = new ULSEvent_sssss(29626396u);
			}
			return _eventSearchGathererLocalGroupNotExpanded;
		}
	}

	public static ULSEvent_ss eventSearchGathererLocalGroupsCacheFlushed
	{
		get
		{
			if (_eventSearchGathererLocalGroupsCacheFlushed == null)
			{
				_eventSearchGathererLocalGroupsCacheFlushed = new ULSEvent_ss(29626397u);
			}
			return _eventSearchGathererLocalGroupsCacheFlushed;
		}
	}

	public static ULSEvent_ss eventSearchGathererPausedForDiskFull
	{
		get
		{
			if (_eventSearchGathererPausedForDiskFull == null)
			{
				_eventSearchGathererPausedForDiskFull = new ULSEvent_ss(29626398u);
			}
			return _eventSearchGathererPausedForDiskFull;
		}
	}

	public static ULSEvent_s eventSearchIndexerLoadFail
	{
		get
		{
			if (_eventSearchIndexerLoadFail == null)
			{
				_eventSearchIndexerLoadFail = new ULSEvent_s(29626399u);
			}
			return _eventSearchIndexerLoadFail;
		}
	}

	public static ULSEvent_ss eventSearchPluginException
	{
		get
		{
			if (_eventSearchPluginException == null)
			{
				_eventSearchPluginException = new ULSEvent_ss(29626400u);
			}
			return _eventSearchPluginException;
		}
	}

	public static ULSEvent_s eventSearchPluginDatasourceError
	{
		get
		{
			if (_eventSearchPluginDatasourceError == null)
			{
				_eventSearchPluginDatasourceError = new ULSEvent_s(29626401u);
			}
			return _eventSearchPluginDatasourceError;
		}
	}

	public static ULSEvent_s eventSearchPluginDatabaseError
	{
		get
		{
			if (_eventSearchPluginDatabaseError == null)
			{
				_eventSearchPluginDatabaseError = new ULSEvent_s(29626402u);
			}
			return _eventSearchPluginDatabaseError;
		}
	}

	public static ULSEvent_ssss eventSearchPerfCountersNotLoaded
	{
		get
		{
			if (_eventSearchPerfCountersNotLoaded == null)
			{
				_eventSearchPerfCountersNotLoaded = new ULSEvent_ssss(29626403u);
			}
			return _eventSearchPerfCountersNotLoaded;
		}
	}

	public static ULSEvent_ssss eventSearchPerfCountersRegistryFailure
	{
		get
		{
			if (_eventSearchPerfCountersRegistryFailure == null)
			{
				_eventSearchPerfCountersRegistryFailure = new ULSEvent_ssss(29626404u);
			}
			return _eventSearchPerfCountersRegistryFailure;
		}
	}

	public static ULSEvent_sss eventSearchPerfCountersAlreadyExist
	{
		get
		{
			if (_eventSearchPerfCountersAlreadyExist == null)
			{
				_eventSearchPerfCountersAlreadyExist = new ULSEvent_sss(29626405u);
			}
			return _eventSearchPerfCountersAlreadyExist;
		}
	}

	public static ULSEvent_s eventSearchSqlDumperError
	{
		get
		{
			if (_eventSearchSqlDumperError == null)
			{
				_eventSearchSqlDumperError = new ULSEvent_s(29626406u);
			}
			return _eventSearchSqlDumperError;
		}
	}

	public static ULSEvent_sssss eventSearchDatabaseOutOfSpace
	{
		get
		{
			if (_eventSearchDatabaseOutOfSpace == null)
			{
				_eventSearchDatabaseOutOfSpace = new ULSEvent_sssss(29626407u);
			}
			return _eventSearchDatabaseOutOfSpace;
		}
	}

	public static ULSEvent_s eventSearchDatabaseSessionError
	{
		get
		{
			if (_eventSearchDatabaseSessionError == null)
			{
				_eventSearchDatabaseSessionError = new ULSEvent_s(29626408u);
			}
			return _eventSearchDatabaseSessionError;
		}
	}

	public static ULSEvent_sssss eventSearchDatabaseError
	{
		get
		{
			if (_eventSearchDatabaseError == null)
			{
				_eventSearchDatabaseError = new ULSEvent_sssss(29626409u);
			}
			return _eventSearchDatabaseError;
		}
	}

	public static ULSEvent_sss eventRelegateQueryComponent
	{
		get
		{
			if (_eventRelegateQueryComponent == null)
			{
				_eventRelegateQueryComponent = new ULSEvent_sss(29626410u);
			}
			return _eventRelegateQueryComponent;
		}
	}

	public static ULSEvent_sss eventQueryRetryFailed
	{
		get
		{
			if (_eventQueryRetryFailed == null)
			{
				_eventQueryRetryFailed = new ULSEvent_sss(29626411u);
			}
			return _eventQueryRetryFailed;
		}
	}

	public static ULSEvent_s eventCannotRelegateLastQueryComponent
	{
		get
		{
			if (_eventCannotRelegateLastQueryComponent == null)
			{
				_eventCannotRelegateLastQueryComponent = new ULSEvent_s(29626412u);
			}
			return _eventCannotRelegateLastQueryComponent;
		}
	}

	public static ULSEvent_ss eventRestoreQueryComponent
	{
		get
		{
			if (_eventRestoreQueryComponent == null)
			{
				_eventRestoreQueryComponent = new ULSEvent_ss(29626413u);
			}
			return _eventRestoreQueryComponent;
		}
	}

	public static ULSEvent_s eventSearchGathererDatabaseConnectionStringNotAvailable
	{
		get
		{
			if (_eventSearchGathererDatabaseConnectionStringNotAvailable == null)
			{
				_eventSearchGathererDatabaseConnectionStringNotAvailable = new ULSEvent_s(29626414u);
			}
			return _eventSearchGathererDatabaseConnectionStringNotAvailable;
		}
	}

	public static ULSEvent_s eventSearchGathererMetadataDBSchemaVersionError
	{
		get
		{
			if (_eventSearchGathererMetadataDBSchemaVersionError == null)
			{
				_eventSearchGathererMetadataDBSchemaVersionError = new ULSEvent_s(29626415u);
			}
			return _eventSearchGathererMetadataDBSchemaVersionError;
		}
	}

	public static ULSEvent_s eventSearchGathererMetadataDBAccessError
	{
		get
		{
			if (_eventSearchGathererMetadataDBAccessError == null)
			{
				_eventSearchGathererMetadataDBAccessError = new ULSEvent_s(29626416u);
			}
			return _eventSearchGathererMetadataDBAccessError;
		}
	}

	public static ULSEvent_s eventSearchGathererDBSchemaVersionError
	{
		get
		{
			if (_eventSearchGathererDBSchemaVersionError == null)
			{
				_eventSearchGathererDBSchemaVersionError = new ULSEvent_s(29626417u);
			}
			return _eventSearchGathererDBSchemaVersionError;
		}
	}

	public static ULSEvent_s eventSearchGathererAdminDBSchemaVersionError
	{
		get
		{
			if (_eventSearchGathererAdminDBSchemaVersionError == null)
			{
				_eventSearchGathererAdminDBSchemaVersionError = new ULSEvent_s(29626418u);
			}
			return _eventSearchGathererAdminDBSchemaVersionError;
		}
	}

	public static ULSEvent_sss eventSearchIndexerInitIndexDownlevelFailed
	{
		get
		{
			if (_eventSearchIndexerInitIndexDownlevelFailed == null)
			{
				_eventSearchIndexerInitIndexDownlevelFailed = new ULSEvent_sss(29626419u);
			}
			return _eventSearchIndexerInitIndexDownlevelFailed;
		}
	}

	public static ULSEvent_ss eventSearchIndexerForceMergeFailedForRankingInfo
	{
		get
		{
			if (_eventSearchIndexerForceMergeFailedForRankingInfo == null)
			{
				_eventSearchIndexerForceMergeFailedForRankingInfo = new ULSEvent_ss(29626420u);
			}
			return _eventSearchIndexerForceMergeFailedForRankingInfo;
		}
	}

	public static ULSEvent_ss eventSearchIndexerLocalPropagationFailedForRankingInfo
	{
		get
		{
			if (_eventSearchIndexerLocalPropagationFailedForRankingInfo == null)
			{
				_eventSearchIndexerLocalPropagationFailedForRankingInfo = new ULSEvent_ss(29626421u);
			}
			return _eventSearchIndexerLocalPropagationFailedForRankingInfo;
		}
	}

	public static ULSEvent_ssss eventSearchIndexerCorruptIndexComponent
	{
		get
		{
			if (_eventSearchIndexerCorruptIndexComponent == null)
			{
				_eventSearchIndexerCorruptIndexComponent = new ULSEvent_ssss(29626422u);
			}
			return _eventSearchIndexerCorruptIndexComponent;
		}
	}

	public static ULSEvent_ss eventSearchIndexerMasterMergeReasonExternal
	{
		get
		{
			if (_eventSearchIndexerMasterMergeReasonExternal == null)
			{
				_eventSearchIndexerMasterMergeReasonExternal = new ULSEvent_ss(29626423u);
			}
			return _eventSearchIndexerMasterMergeReasonExternal;
		}
	}

	public static ULSEvent_sss eventSearchIndexerMasterMergeReasonIndexLimit
	{
		get
		{
			if (_eventSearchIndexerMasterMergeReasonIndexLimit == null)
			{
				_eventSearchIndexerMasterMergeReasonIndexLimit = new ULSEvent_sss(29626424u);
			}
			return _eventSearchIndexerMasterMergeReasonIndexLimit;
		}
	}

	public static ULSEvent_sss eventSearchIndexerMasterMergeReasonExpectedDocs
	{
		get
		{
			if (_eventSearchIndexerMasterMergeReasonExpectedDocs == null)
			{
				_eventSearchIndexerMasterMergeReasonExpectedDocs = new ULSEvent_sss(29626425u);
			}
			return _eventSearchIndexerMasterMergeReasonExpectedDocs;
		}
	}

	public static ULSEvent_sss eventSearchIndexerMasterMergeReasonNumber
	{
		get
		{
			if (_eventSearchIndexerMasterMergeReasonNumber == null)
			{
				_eventSearchIndexerMasterMergeReasonNumber = new ULSEvent_sss(29626426u);
			}
			return _eventSearchIndexerMasterMergeReasonNumber;
		}
	}

	public static ULSEvent_ss eventSearchIndexerMasterMergeRestarted
	{
		get
		{
			if (_eventSearchIndexerMasterMergeRestarted == null)
			{
				_eventSearchIndexerMasterMergeRestarted = new ULSEvent_ss(29626427u);
			}
			return _eventSearchIndexerMasterMergeRestarted;
		}
	}

	public static ULSEvent_ss eventSearchIndexerLowDiskSpace
	{
		get
		{
			if (_eventSearchIndexerLowDiskSpace == null)
			{
				_eventSearchIndexerLowDiskSpace = new ULSEvent_ss(29626428u);
			}
			return _eventSearchIndexerLowDiskSpace;
		}
	}

	public static ULSEvent_sss eventSearchIndexerMasterMergeCantRestart
	{
		get
		{
			if (_eventSearchIndexerMasterMergeCantRestart == null)
			{
				_eventSearchIndexerMasterMergeCantRestart = new ULSEvent_sss(29626429u);
			}
			return _eventSearchIndexerMasterMergeCantRestart;
		}
	}

	public static ULSEvent_sss eventSearchIndexerMasterMergeCantStart
	{
		get
		{
			if (_eventSearchIndexerMasterMergeCantStart == null)
			{
				_eventSearchIndexerMasterMergeCantStart = new ULSEvent_sss(29626430u);
			}
			return _eventSearchIndexerMasterMergeCantStart;
		}
	}

	public static ULSEvent_ss eventSearchIndexerMasterMergeAbortedLowDisk
	{
		get
		{
			if (_eventSearchIndexerMasterMergeAbortedLowDisk == null)
			{
				_eventSearchIndexerMasterMergeAbortedLowDisk = new ULSEvent_ss(29626431u);
			}
			return _eventSearchIndexerMasterMergeAbortedLowDisk;
		}
	}

	public static ULSEvent_sss eventSearchIndexerMasterMergeAborted
	{
		get
		{
			if (_eventSearchIndexerMasterMergeAborted == null)
			{
				_eventSearchIndexerMasterMergeAborted = new ULSEvent_sss(29626432u);
			}
			return _eventSearchIndexerMasterMergeAborted;
		}
	}

	public static ULSEvent_ss eventSearchIndexerMasterMergeCompleted
	{
		get
		{
			if (_eventSearchIndexerMasterMergeCompleted == null)
			{
				_eventSearchIndexerMasterMergeCompleted = new ULSEvent_ss(29626433u);
			}
			return _eventSearchIndexerMasterMergeCompleted;
		}
	}

	public static ULSEvent_sss eventSearchIndexerUnableToLoadThesaurus
	{
		get
		{
			if (_eventSearchIndexerUnableToLoadThesaurus == null)
			{
				_eventSearchIndexerUnableToLoadThesaurus = new ULSEvent_sss(29626434u);
			}
			return _eventSearchIndexerUnableToLoadThesaurus;
		}
	}

	public static ULSEvent_ss eventSearchIndexerThesaurusBOMMissing
	{
		get
		{
			if (_eventSearchIndexerThesaurusBOMMissing == null)
			{
				_eventSearchIndexerThesaurusBOMMissing = new ULSEvent_ss(29626435u);
			}
			return _eventSearchIndexerThesaurusBOMMissing;
		}
	}

	public static ULSEvent_sss eventSearchIndexerThesaurusBadFileFormat
	{
		get
		{
			if (_eventSearchIndexerThesaurusBadFileFormat == null)
			{
				_eventSearchIndexerThesaurusBadFileFormat = new ULSEvent_sss(29626436u);
			}
			return _eventSearchIndexerThesaurusBadFileFormat;
		}
	}

	public static ULSEvent_ss eventSearchIndexerThesaurusBadFileFormatGlobal
	{
		get
		{
			if (_eventSearchIndexerThesaurusBadFileFormatGlobal == null)
			{
				_eventSearchIndexerThesaurusBadFileFormatGlobal = new ULSEvent_ss(29626437u);
			}
			return _eventSearchIndexerThesaurusBadFileFormatGlobal;
		}
	}

	public static ULSEvent_ss eventSearchIndexerThesaurusUnableToLoadGlobal
	{
		get
		{
			if (_eventSearchIndexerThesaurusUnableToLoadGlobal == null)
			{
				_eventSearchIndexerThesaurusUnableToLoadGlobal = new ULSEvent_ss(29626438u);
			}
			return _eventSearchIndexerThesaurusUnableToLoadGlobal;
		}
	}

	public static ULSEvent_ss eventSearchQueryUnableToCreateItem
	{
		get
		{
			if (_eventSearchQueryUnableToCreateItem == null)
			{
				_eventSearchQueryUnableToCreateItem = new ULSEvent_ss(29626439u);
			}
			return _eventSearchQueryUnableToCreateItem;
		}
	}

	public static ULSEvent_sss eventSearchPropagationCommunicatonError
	{
		get
		{
			if (_eventSearchPropagationCommunicatonError == null)
			{
				_eventSearchPropagationCommunicatonError = new ULSEvent_sss(29626440u);
			}
			return _eventSearchPropagationCommunicatonError;
		}
	}

	public static ULSEvent_s eventSearchIndexerIndexCorruptionAfterRestart
	{
		get
		{
			if (_eventSearchIndexerIndexCorruptionAfterRestart == null)
			{
				_eventSearchIndexerIndexCorruptionAfterRestart = new ULSEvent_s(29626441u);
			}
			return _eventSearchIndexerIndexCorruptionAfterRestart;
		}
	}

	public static ULSEvent_ss eventAdminAudit_FullCrawlStarted
	{
		get
		{
			if (_eventAdminAudit_FullCrawlStarted == null)
			{
				_eventAdminAudit_FullCrawlStarted = new ULSEvent_ss(29626442u);
			}
			return _eventAdminAudit_FullCrawlStarted;
		}
	}

	public static ULSEvent_ss eventAdminAudit_IncCrawlStarted
	{
		get
		{
			if (_eventAdminAudit_IncCrawlStarted == null)
			{
				_eventAdminAudit_IncCrawlStarted = new ULSEvent_ss(29626443u);
			}
			return _eventAdminAudit_IncCrawlStarted;
		}
	}

	public static ULSEvent_ss eventAdminAudit_CrawlPaused
	{
		get
		{
			if (_eventAdminAudit_CrawlPaused == null)
			{
				_eventAdminAudit_CrawlPaused = new ULSEvent_ss(29626444u);
			}
			return _eventAdminAudit_CrawlPaused;
		}
	}

	public static ULSEvent_ss eventAdminAudit_CrawlStopped
	{
		get
		{
			if (_eventAdminAudit_CrawlStopped == null)
			{
				_eventAdminAudit_CrawlStopped = new ULSEvent_ss(29626445u);
			}
			return _eventAdminAudit_CrawlStopped;
		}
	}

	public static ULSEvent_ss eventAdminAudit_CrawlResumed
	{
		get
		{
			if (_eventAdminAudit_CrawlResumed == null)
			{
				_eventAdminAudit_CrawlResumed = new ULSEvent_ss(29626446u);
			}
			return _eventAdminAudit_CrawlResumed;
		}
	}

	public static ULSEvent_ss eventAdminAudit_StartAddressAdded
	{
		get
		{
			if (_eventAdminAudit_StartAddressAdded == null)
			{
				_eventAdminAudit_StartAddressAdded = new ULSEvent_ss(29626447u);
			}
			return _eventAdminAudit_StartAddressAdded;
		}
	}

	public static ULSEvent_ss eventAdminAudit_StartAddressRemoved
	{
		get
		{
			if (_eventAdminAudit_StartAddressRemoved == null)
			{
				_eventAdminAudit_StartAddressRemoved = new ULSEvent_ss(29626448u);
			}
			return _eventAdminAudit_StartAddressRemoved;
		}
	}

	public static ULSEvent_ss eventAdminAudit_ScheduleModified
	{
		get
		{
			if (_eventAdminAudit_ScheduleModified == null)
			{
				_eventAdminAudit_ScheduleModified = new ULSEvent_ss(29626449u);
			}
			return _eventAdminAudit_ScheduleModified;
		}
	}

	public static ULSEvent_ss eventAdminAudit_ContentSourceSettingsModified
	{
		get
		{
			if (_eventAdminAudit_ContentSourceSettingsModified == null)
			{
				_eventAdminAudit_ContentSourceSettingsModified = new ULSEvent_ss(29626450u);
			}
			return _eventAdminAudit_ContentSourceSettingsModified;
		}
	}

	public static ULSEvent_ss eventAdminAudit_ContentSourceAdded
	{
		get
		{
			if (_eventAdminAudit_ContentSourceAdded == null)
			{
				_eventAdminAudit_ContentSourceAdded = new ULSEvent_ss(29626451u);
			}
			return _eventAdminAudit_ContentSourceAdded;
		}
	}

	public static ULSEvent_ss eventAdminAudit_ContentSourceRemoved
	{
		get
		{
			if (_eventAdminAudit_ContentSourceRemoved == null)
			{
				_eventAdminAudit_ContentSourceRemoved = new ULSEvent_ss(29626452u);
			}
			return _eventAdminAudit_ContentSourceRemoved;
		}
	}

	public static ULSEvent_ss eventAdminAudit_RuleAdded
	{
		get
		{
			if (_eventAdminAudit_RuleAdded == null)
			{
				_eventAdminAudit_RuleAdded = new ULSEvent_ss(29626453u);
			}
			return _eventAdminAudit_RuleAdded;
		}
	}

	public static ULSEvent_ss eventAdminAudit_RuleRemoved
	{
		get
		{
			if (_eventAdminAudit_RuleRemoved == null)
			{
				_eventAdminAudit_RuleRemoved = new ULSEvent_ss(29626454u);
			}
			return _eventAdminAudit_RuleRemoved;
		}
	}

	public static ULSEvent_ss eventAdminAudit_RuleModified
	{
		get
		{
			if (_eventAdminAudit_RuleModified == null)
			{
				_eventAdminAudit_RuleModified = new ULSEvent_ss(29626455u);
			}
			return _eventAdminAudit_RuleModified;
		}
	}

	public static ULSEvent_siis eventAdminAudit_RuleOrderChanged
	{
		get
		{
			if (_eventAdminAudit_RuleOrderChanged == null)
			{
				_eventAdminAudit_RuleOrderChanged = new ULSEvent_siis(29626456u);
			}
			return _eventAdminAudit_RuleOrderChanged;
		}
	}

	public static ULSEvent_ssss eventSearchGathererHostUnavailable
	{
		get
		{
			if (_eventSearchGathererHostUnavailable == null)
			{
				_eventSearchGathererHostUnavailable = new ULSEvent_ssss(29626457u);
			}
			return _eventSearchGathererHostUnavailable;
		}
	}

	public static ULSEvent_ss eventQueryComponentAbandoned
	{
		get
		{
			if (_eventQueryComponentAbandoned == null)
			{
				_eventQueryComponentAbandoned = new ULSEvent_ss(29626458u);
			}
			return _eventQueryComponentAbandoned;
		}
	}

	public static ULSEvent_s eventSearchDefaultIndexLocationNotFound
	{
		get
		{
			if (_eventSearchDefaultIndexLocationNotFound == null)
			{
				_eventSearchDefaultIndexLocationNotFound = new ULSEvent_s(29626459u);
			}
			return _eventSearchDefaultIndexLocationNotFound;
		}
	}

	public static ULSEvent_ssss eventSearchGathererDeletesPending
	{
		get
		{
			if (_eventSearchGathererDeletesPending == null)
			{
				_eventSearchGathererDeletesPending = new ULSEvent_ssss(29626460u);
			}
			return _eventSearchGathererDeletesPending;
		}
	}

	public static ULSEvent_sss eventSearchIndexerMasterMergeTooManyRetries
	{
		get
		{
			if (_eventSearchIndexerMasterMergeTooManyRetries == null)
			{
				_eventSearchIndexerMasterMergeTooManyRetries = new ULSEvent_sss(29626461u);
			}
			return _eventSearchIndexerMasterMergeTooManyRetries;
		}
	}

	public static ULSEvent_ssss eventSearchGathererRecrawlsPending
	{
		get
		{
			if (_eventSearchGathererRecrawlsPending == null)
			{
				_eventSearchGathererRecrawlsPending = new ULSEvent_ssss(29626462u);
			}
			return _eventSearchGathererRecrawlsPending;
		}
	}

	public static ULSEvent_ss eventSearchAdminComponentFailed
	{
		get
		{
			if (_eventSearchAdminComponentFailed == null)
			{
				_eventSearchAdminComponentFailed = new ULSEvent_ss(29626463u);
			}
			return _eventSearchAdminComponentFailed;
		}
	}

	public static ULSEvent_s eventGathererCSSConnector_FailedToConnectToCSS
	{
		get
		{
			if (_eventGathererCSSConnector_FailedToConnectToCSS == null)
			{
				_eventGathererCSSConnector_FailedToConnectToCSS = new ULSEvent_s(29626464u);
			}
			return _eventGathererCSSConnector_FailedToConnectToCSS;
		}
	}

	public static ULSEvent_s eventGathererCSSConnector_ConnectedToCSS
	{
		get
		{
			if (_eventGathererCSSConnector_ConnectedToCSS == null)
			{
				_eventGathererCSSConnector_ConnectedToCSS = new ULSEvent_s(29626465u);
			}
			return _eventGathererCSSConnector_ConnectedToCSS;
		}
	}

	public static ULSEvent_s eventQueryStart
	{
		get
		{
			if (_eventQueryStart == null)
			{
				_eventQueryStart = new ULSEvent_s(29626466u);
			}
			return _eventQueryStart;
		}
	}

	public static ULSEvent_ssiiiiiiiiiiiiiis eventQueryStop
	{
		get
		{
			if (_eventQueryStop == null)
			{
				_eventQueryStop = new ULSEvent_ssiiiiiiiiiiiiiis(29626467u);
			}
			return _eventQueryStop;
		}
	}

	public static ULSEvent_ eventTripoliQueryStart
	{
		get
		{
			if (_eventTripoliQueryStart == null)
			{
				_eventTripoliQueryStart = new ULSEvent_(29626468u);
			}
			return _eventTripoliQueryStart;
		}
	}

	public static ULSEvent_ eventTripoliQueryStop
	{
		get
		{
			if (_eventTripoliQueryStop == null)
			{
				_eventTripoliQueryStop = new ULSEvent_(29626469u);
			}
			return _eventTripoliQueryStop;
		}
	}

	public static ULSEvent_ eventPropertyStoreQueryStart
	{
		get
		{
			if (_eventPropertyStoreQueryStart == null)
			{
				_eventPropertyStoreQueryStart = new ULSEvent_(29626470u);
			}
			return _eventPropertyStoreQueryStart;
		}
	}

	public static ULSEvent_ eventPropertyStoreQueryStop
	{
		get
		{
			if (_eventPropertyStoreQueryStop == null)
			{
				_eventPropertyStoreQueryStop = new ULSEvent_(29626471u);
			}
			return _eventPropertyStoreQueryStop;
		}
	}

	public static ULSEvent_ eventDuplicatesRemovalStart
	{
		get
		{
			if (_eventDuplicatesRemovalStart == null)
			{
				_eventDuplicatesRemovalStart = new ULSEvent_(29626472u);
			}
			return _eventDuplicatesRemovalStart;
		}
	}

	public static ULSEvent_ eventDuplicatesRemovalStop
	{
		get
		{
			if (_eventDuplicatesRemovalStop == null)
			{
				_eventDuplicatesRemovalStop = new ULSEvent_(29626473u);
			}
			return _eventDuplicatesRemovalStop;
		}
	}

	public static ULSEvent_ eventSecurityTrimmingStart
	{
		get
		{
			if (_eventSecurityTrimmingStart == null)
			{
				_eventSecurityTrimmingStart = new ULSEvent_(29626474u);
			}
			return _eventSecurityTrimmingStart;
		}
	}

	public static ULSEvent_ eventSecurityTrimmingStop
	{
		get
		{
			if (_eventSecurityTrimmingStop == null)
			{
				_eventSecurityTrimmingStop = new ULSEvent_(29626475u);
			}
			return _eventSecurityTrimmingStop;
		}
	}

	public static ULSEvent_ssiiiiii eventCrawlProgress
	{
		get
		{
			if (_eventCrawlProgress == null)
			{
				_eventCrawlProgress = new ULSEvent_ssiiiiii(29626476u);
			}
			return _eventCrawlProgress;
		}
	}

	public static ULSEvent_siiiiiiiiiiiiiiisiiii eventCrawledDocumentStats
	{
		get
		{
			if (_eventCrawledDocumentStats == null)
			{
				_eventCrawledDocumentStats = new ULSEvent_siiiiiiiiiiiiiiisiiii(29626477u);
			}
			return _eventCrawledDocumentStats;
		}
	}

	public static ULSEvent_siiiii eventCrawlerPing
	{
		get
		{
			if (_eventCrawlerPing == null)
			{
				_eventCrawlerPing = new ULSEvent_siiiii(29626478u);
			}
			return _eventCrawlerPing;
		}
	}

	public static ULSEvent_s eventQueryComponentRelegated
	{
		get
		{
			if (_eventQueryComponentRelegated == null)
			{
				_eventQueryComponentRelegated = new ULSEvent_s(29626479u);
			}
			return _eventQueryComponentRelegated;
		}
	}

	public static ULSEvent_s eventQueryComponentUnrelegated
	{
		get
		{
			if (_eventQueryComponentUnrelegated == null)
			{
				_eventQueryComponentUnrelegated = new ULSEvent_s(29626480u);
			}
			return _eventQueryComponentUnrelegated;
		}
	}

	public static ULSEvent_si eventQueryComponentError
	{
		get
		{
			if (_eventQueryComponentError == null)
			{
				_eventQueryComponentError = new ULSEvent_si(29626481u);
			}
			return _eventQueryComponentError;
		}
	}

	public static ULSEvent_s eventQueryComponentSuccess
	{
		get
		{
			if (_eventQueryComponentSuccess == null)
			{
				_eventQueryComponentSuccess = new ULSEvent_s(29626482u);
			}
			return _eventQueryComponentSuccess;
		}
	}

	public static ULSEvent_s eventQueryComponentUnrelegationRetry
	{
		get
		{
			if (_eventQueryComponentUnrelegationRetry == null)
			{
				_eventQueryComponentUnrelegationRetry = new ULSEvent_s(29626483u);
			}
			return _eventQueryComponentUnrelegationRetry;
		}
	}

	public static ULSEvent_s eventQueryProcessorTopologyViewTrace
	{
		get
		{
			if (_eventQueryProcessorTopologyViewTrace == null)
			{
				_eventQueryProcessorTopologyViewTrace = new ULSEvent_s(29626484u);
			}
			return _eventQueryProcessorTopologyViewTrace;
		}
	}

	public static ULSEvent_sssiiiiiiiiiiiiiiiiiiiiiiiiiii eventFTQueryDone
	{
		get
		{
			if (_eventFTQueryDone == null)
			{
				_eventFTQueryDone = new ULSEvent_sssiiiiiiiiiiiiiiiiiiiiiiiiiii(29626485u);
			}
			return _eventFTQueryDone;
		}
	}

	public static ULSEvent_s eventSearchContentPluginInit_CSSAddressesNotSet
	{
		get
		{
			if (_eventSearchContentPluginInit_CSSAddressesNotSet == null)
			{
				_eventSearchContentPluginInit_CSSAddressesNotSet = new ULSEvent_s(29626486u);
			}
			return _eventSearchContentPluginInit_CSSAddressesNotSet;
		}
	}

	public static ULSEvent_s eventSearchContentPluginInit_DefaultFlowNotSet
	{
		get
		{
			if (_eventSearchContentPluginInit_DefaultFlowNotSet == null)
			{
				_eventSearchContentPluginInit_DefaultFlowNotSet = new ULSEvent_s(29626487u);
			}
			return _eventSearchContentPluginInit_DefaultFlowNotSet;
		}
	}

	public static ULSEvent_s eventSearchContentPluginInit_TempDataLocationNotSet
	{
		get
		{
			if (_eventSearchContentPluginInit_TempDataLocationNotSet == null)
			{
				_eventSearchContentPluginInit_TempDataLocationNotSet = new ULSEvent_s(29626488u);
			}
			return _eventSearchContentPluginInit_TempDataLocationNotSet;
		}
	}

	public static ULSEvent_ssssiii eventUIQueryDone
	{
		get
		{
			if (_eventUIQueryDone == null)
			{
				_eventUIQueryDone = new ULSEvent_ssssiii(29626489u);
			}
			return _eventUIQueryDone;
		}
	}

	public static ULSEvent_Dssiiiisssss eventUIQueryTimingsReceived
	{
		get
		{
			if (_eventUIQueryTimingsReceived == null)
			{
				_eventUIQueryTimingsReceived = new ULSEvent_Dssiiiisssss(29626490u);
			}
			return _eventUIQueryTimingsReceived;
		}
	}

	public static ULSEvent_Dsssssiii eventUIQueryVerboseTimingsReceived
	{
		get
		{
			if (_eventUIQueryVerboseTimingsReceived == null)
			{
				_eventUIQueryVerboseTimingsReceived = new ULSEvent_Dsssssiii(29626491u);
			}
			return _eventUIQueryVerboseTimingsReceived;
		}
	}

	public static ULSEvent_ssssii eventWebPartQueryDone
	{
		get
		{
			if (_eventWebPartQueryDone == null)
			{
				_eventWebPartQueryDone = new ULSEvent_ssssii(29626492u);
			}
			return _eventWebPartQueryDone;
		}
	}

	public static ULSEvent_Dsssssii eventWebPartQueryTimingsReceived
	{
		get
		{
			if (_eventWebPartQueryTimingsReceived == null)
			{
				_eventWebPartQueryTimingsReceived = new ULSEvent_Dsssssii(29626493u);
			}
			return _eventWebPartQueryTimingsReceived;
		}
	}

	public static ULSEvent_sssiiisis eventOMQueryDone
	{
		get
		{
			if (_eventOMQueryDone == null)
			{
				_eventOMQueryDone = new ULSEvent_sssiiisis(29626494u);
			}
			return _eventOMQueryDone;
		}
	}

	public static ULSEvent_Dssiiiissssss eventOMQueryTimingsReceived
	{
		get
		{
			if (_eventOMQueryTimingsReceived == null)
			{
				_eventOMQueryTimingsReceived = new ULSEvent_Dssiiiissssss(29626495u);
			}
			return _eventOMQueryTimingsReceived;
		}
	}

	public static ULSEvent_Dssssiiisis eventOMQueryVerboseTimingsReceived
	{
		get
		{
			if (_eventOMQueryVerboseTimingsReceived == null)
			{
				_eventOMQueryVerboseTimingsReceived = new ULSEvent_Dssssiiisis(29626496u);
			}
			return _eventOMQueryVerboseTimingsReceived;
		}
	}

	public static ULSEvent_ssss eventQueryError
	{
		get
		{
			if (_eventQueryError == null)
			{
				_eventQueryError = new ULSEvent_ssss(29626497u);
			}
			return _eventQueryError;
		}
	}

	public static ULSEvent_Dsssss eventQueryErrorReceived
	{
		get
		{
			if (_eventQueryErrorReceived == null)
			{
				_eventQueryErrorReceived = new ULSEvent_Dsssss(29626498u);
			}
			return _eventQueryErrorReceived;
		}
	}

	public static ULSEvent_si eventSearchPluginInternalError
	{
		get
		{
			if (_eventSearchPluginInternalError == null)
			{
				_eventSearchPluginInternalError = new ULSEvent_si(29626499u);
			}
			return _eventSearchPluginInternalError;
		}
	}

	public static ULSEvent_s eventSearchPluginConfigReadError
	{
		get
		{
			if (_eventSearchPluginConfigReadError == null)
			{
				_eventSearchPluginConfigReadError = new ULSEvent_s(29626500u);
			}
			return _eventSearchPluginConfigReadError;
		}
	}

	public static ULSEvent_ss eventSearchPluginConnectError
	{
		get
		{
			if (_eventSearchPluginConnectError == null)
			{
				_eventSearchPluginConnectError = new ULSEvent_ss(29626501u);
			}
			return _eventSearchPluginConnectError;
		}
	}

	public static ULSEvent_s eventSearchPluginWorkerThreadError
	{
		get
		{
			if (_eventSearchPluginWorkerThreadError == null)
			{
				_eventSearchPluginWorkerThreadError = new ULSEvent_s(29626502u);
			}
			return _eventSearchPluginWorkerThreadError;
		}
	}

	public static ULSEvent_s eventSearchPluginPerfMonError
	{
		get
		{
			if (_eventSearchPluginPerfMonError == null)
			{
				_eventSearchPluginPerfMonError = new ULSEvent_s(29626503u);
			}
			return _eventSearchPluginPerfMonError;
		}
	}

	public static ULSEvent_sss eventSearchWordBreakerFailedToLoad
	{
		get
		{
			if (_eventSearchWordBreakerFailedToLoad == null)
			{
				_eventSearchWordBreakerFailedToLoad = new ULSEvent_sss(29626504u);
			}
			return _eventSearchWordBreakerFailedToLoad;
		}
	}

	public static ULSEvent_sss eventSearchStemmerFailedToLoad
	{
		get
		{
			if (_eventSearchStemmerFailedToLoad == null)
			{
				_eventSearchStemmerFailedToLoad = new ULSEvent_sss(29626505u);
			}
			return _eventSearchStemmerFailedToLoad;
		}
	}

	public static ULSEvent_sss eventSearchDYMSuggestedFailedToLoad
	{
		get
		{
			if (_eventSearchDYMSuggestedFailedToLoad == null)
			{
				_eventSearchDYMSuggestedFailedToLoad = new ULSEvent_sss(29626506u);
			}
			return _eventSearchDYMSuggestedFailedToLoad;
		}
	}

	public static ULSEvent_sss eventSearchSpellingAlterationStemmerFailedToLoad
	{
		get
		{
			if (_eventSearchSpellingAlterationStemmerFailedToLoad == null)
			{
				_eventSearchSpellingAlterationStemmerFailedToLoad = new ULSEvent_sss(29626507u);
			}
			return _eventSearchSpellingAlterationStemmerFailedToLoad;
		}
	}

	public static ULSEvent_sss eventSearchSpeechRecognizerFailedToLoad
	{
		get
		{
			if (_eventSearchSpeechRecognizerFailedToLoad == null)
			{
				_eventSearchSpeechRecognizerFailedToLoad = new ULSEvent_sss(29626508u);
			}
			return _eventSearchSpeechRecognizerFailedToLoad;
		}
	}

	public static ULSEvent_sss eventSearchComponentTransitionBegun
	{
		get
		{
			if (_eventSearchComponentTransitionBegun == null)
			{
				_eventSearchComponentTransitionBegun = new ULSEvent_sss(29626509u);
			}
			return _eventSearchComponentTransitionBegun;
		}
	}

	public static ULSEvent_ssss eventSearchComponentTransitionCompleted
	{
		get
		{
			if (_eventSearchComponentTransitionCompleted == null)
			{
				_eventSearchComponentTransitionCompleted = new ULSEvent_ssss(29626510u);
			}
			return _eventSearchComponentTransitionCompleted;
		}
	}

	public static ULSEvent_ssss eventSearchComponentTransitionCancelled
	{
		get
		{
			if (_eventSearchComponentTransitionCancelled == null)
			{
				_eventSearchComponentTransitionCancelled = new ULSEvent_ssss(29626511u);
			}
			return _eventSearchComponentTransitionCancelled;
		}
	}

	public static ULSEvent_sssss eventSearchComponentTransitionWarning
	{
		get
		{
			if (_eventSearchComponentTransitionWarning == null)
			{
				_eventSearchComponentTransitionWarning = new ULSEvent_sssss(29626512u);
			}
			return _eventSearchComponentTransitionWarning;
		}
	}

	public static ULSEvent_sssss eventSearchComponentTransitionFailed
	{
		get
		{
			if (_eventSearchComponentTransitionFailed == null)
			{
				_eventSearchComponentTransitionFailed = new ULSEvent_sssss(29626513u);
			}
			return _eventSearchComponentTransitionFailed;
		}
	}

	public static ULSEvent_s eventSearchInternalDeadlockDetected
	{
		get
		{
			if (_eventSearchInternalDeadlockDetected == null)
			{
				_eventSearchInternalDeadlockDetected = new ULSEvent_s(29626514u);
			}
			return _eventSearchInternalDeadlockDetected;
		}
	}

	public static ULSEvent_s eventSearchApplicationNeedsRemount
	{
		get
		{
			if (_eventSearchApplicationNeedsRemount == null)
			{
				_eventSearchApplicationNeedsRemount = new ULSEvent_s(29626515u);
			}
			return _eventSearchApplicationNeedsRemount;
		}
	}

	public static ULSEvent_sssss eventLowDownTimeOSSUpgradeFailed
	{
		get
		{
			if (_eventLowDownTimeOSSUpgradeFailed == null)
			{
				_eventLowDownTimeOSSUpgradeFailed = new ULSEvent_sssss(29626516u);
			}
			return _eventLowDownTimeOSSUpgradeFailed;
		}
	}

	public static ULSEvent_ssssss eventLowDownTimeOSSSynchronizationFailed
	{
		get
		{
			if (_eventLowDownTimeOSSSynchronizationFailed == null)
			{
				_eventLowDownTimeOSSSynchronizationFailed = new ULSEvent_ssssss(29626517u);
			}
			return _eventLowDownTimeOSSSynchronizationFailed;
		}
	}

	public static ULSEvent_s eventSearchGathererAdminDBSchemaVersionPatchError
	{
		get
		{
			if (_eventSearchGathererAdminDBSchemaVersionPatchError == null)
			{
				_eventSearchGathererAdminDBSchemaVersionPatchError = new ULSEvent_s(29626518u);
			}
			return _eventSearchGathererAdminDBSchemaVersionPatchError;
		}
	}

	public static ULSEvent_s eventSearchGathererMetadataDBSchemaVersionPatchError
	{
		get
		{
			if (_eventSearchGathererMetadataDBSchemaVersionPatchError == null)
			{
				_eventSearchGathererMetadataDBSchemaVersionPatchError = new ULSEvent_s(29626519u);
			}
			return _eventSearchGathererMetadataDBSchemaVersionPatchError;
		}
	}

	public static ULSEvent_s eventSearchGathererDBSchemaVersionPatchError
	{
		get
		{
			if (_eventSearchGathererDBSchemaVersionPatchError == null)
			{
				_eventSearchGathererDBSchemaVersionPatchError = new ULSEvent_s(29626520u);
			}
			return _eventSearchGathererDBSchemaVersionPatchError;
		}
	}

	public static ULSEvent_ss eventSearchServerPropagationWarningReport
	{
		get
		{
			if (_eventSearchServerPropagationWarningReport == null)
			{
				_eventSearchServerPropagationWarningReport = new ULSEvent_ss(29626521u);
			}
			return _eventSearchServerPropagationWarningReport;
		}
	}

	public static ULSEvent_sss eventSearchComponentInvalidIndexPath
	{
		get
		{
			if (_eventSearchComponentInvalidIndexPath == null)
			{
				_eventSearchComponentInvalidIndexPath = new ULSEvent_sss(29626522u);
			}
			return _eventSearchComponentInvalidIndexPath;
		}
	}

	public static ULSEvent_sss eventSearchComponentIndexPathUnauthorized
	{
		get
		{
			if (_eventSearchComponentIndexPathUnauthorized == null)
			{
				_eventSearchComponentIndexPathUnauthorized = new ULSEvent_sss(29626523u);
			}
			return _eventSearchComponentIndexPathUnauthorized;
		}
	}

	public static ULSEvent_s eventSearchDBSizeCloseToLimit
	{
		get
		{
			if (_eventSearchDBSizeCloseToLimit == null)
			{
				_eventSearchDBSizeCloseToLimit = new ULSEvent_s(29626524u);
			}
			return _eventSearchDBSizeCloseToLimit;
		}
	}

	public static ULSEvent_ss eventAdminAudit_SiteHitRuleAdded
	{
		get
		{
			if (_eventAdminAudit_SiteHitRuleAdded == null)
			{
				_eventAdminAudit_SiteHitRuleAdded = new ULSEvent_ss(29626525u);
			}
			return _eventAdminAudit_SiteHitRuleAdded;
		}
	}

	public static ULSEvent_ss eventAdminAudit_SiteHitRuleModified
	{
		get
		{
			if (_eventAdminAudit_SiteHitRuleModified == null)
			{
				_eventAdminAudit_SiteHitRuleModified = new ULSEvent_ss(29626526u);
			}
			return _eventAdminAudit_SiteHitRuleModified;
		}
	}

	public static ULSEvent_ss eventAdminAudit_SiteHitRuleRemoved
	{
		get
		{
			if (_eventAdminAudit_SiteHitRuleRemoved == null)
			{
				_eventAdminAudit_SiteHitRuleRemoved = new ULSEvent_ss(29626527u);
			}
			return _eventAdminAudit_SiteHitRuleRemoved;
		}
	}

	public static ULSEvent_siis eventAdminAudit_SiteHitRulePriorityModified
	{
		get
		{
			if (_eventAdminAudit_SiteHitRulePriorityModified == null)
			{
				_eventAdminAudit_SiteHitRulePriorityModified = new ULSEvent_siis(29626528u);
			}
			return _eventAdminAudit_SiteHitRulePriorityModified;
		}
	}

	public static ULSEvent_ss eventAdminAudit_FederatedLocationAdded
	{
		get
		{
			if (_eventAdminAudit_FederatedLocationAdded == null)
			{
				_eventAdminAudit_FederatedLocationAdded = new ULSEvent_ss(29626529u);
			}
			return _eventAdminAudit_FederatedLocationAdded;
		}
	}

	public static ULSEvent_ss eventAdminAudit_FederatedLocationModified
	{
		get
		{
			if (_eventAdminAudit_FederatedLocationModified == null)
			{
				_eventAdminAudit_FederatedLocationModified = new ULSEvent_ss(29626530u);
			}
			return _eventAdminAudit_FederatedLocationModified;
		}
	}

	public static ULSEvent_ss eventAdminAudit_FederatedLocationRemoved
	{
		get
		{
			if (_eventAdminAudit_FederatedLocationRemoved == null)
			{
				_eventAdminAudit_FederatedLocationRemoved = new ULSEvent_ss(29626531u);
			}
			return _eventAdminAudit_FederatedLocationRemoved;
		}
	}

	public static ULSEvent_sss eventAdminAudit_ServerNameMappingAdded
	{
		get
		{
			if (_eventAdminAudit_ServerNameMappingAdded == null)
			{
				_eventAdminAudit_ServerNameMappingAdded = new ULSEvent_sss(29626532u);
			}
			return _eventAdminAudit_ServerNameMappingAdded;
		}
	}

	public static ULSEvent_ss eventAdminAudit_ServerNameMappingRemoved
	{
		get
		{
			if (_eventAdminAudit_ServerNameMappingRemoved == null)
			{
				_eventAdminAudit_ServerNameMappingRemoved = new ULSEvent_ss(29626533u);
			}
			return _eventAdminAudit_ServerNameMappingRemoved;
		}
	}

	public static ULSEvent_ss eventAdminAudit_FileTypeAdded
	{
		get
		{
			if (_eventAdminAudit_FileTypeAdded == null)
			{
				_eventAdminAudit_FileTypeAdded = new ULSEvent_ss(29626534u);
			}
			return _eventAdminAudit_FileTypeAdded;
		}
	}

	public static ULSEvent_ss eventAdminAudit_FileTypeRemoved
	{
		get
		{
			if (_eventAdminAudit_FileTypeRemoved == null)
			{
				_eventAdminAudit_FileTypeRemoved = new ULSEvent_ss(29626535u);
			}
			return _eventAdminAudit_FileTypeRemoved;
		}
	}

	public static ULSEvent_s eventAdminAudit_FileTypeAllRemoved
	{
		get
		{
			if (_eventAdminAudit_FileTypeAllRemoved == null)
			{
				_eventAdminAudit_FileTypeAllRemoved = new ULSEvent_s(29626536u);
			}
			return _eventAdminAudit_FileTypeAllRemoved;
		}
	}

	public static ULSEvent_sss eventSearchGathererChangeLogError
	{
		get
		{
			if (_eventSearchGathererChangeLogError == null)
			{
				_eventSearchGathererChangeLogError = new ULSEvent_sss(29626537u);
			}
			return _eventSearchGathererChangeLogError;
		}
	}

	public static ULSEvent_iiii eventCrawlerHit
	{
		get
		{
			if (_eventCrawlerHit == null)
			{
				_eventCrawlerHit = new ULSEvent_iiii(29626538u);
			}
			return _eventCrawlerHit;
		}
	}

	public static ULSEvent_sssis eventSearchFlowDone
	{
		get
		{
			if (_eventSearchFlowDone == null)
			{
				_eventSearchFlowDone = new ULSEvent_sssis(29626539u);
			}
			return _eventSearchFlowDone;
		}
	}

	public static ULSEvent_ssssis eventSearchOperatorDone
	{
		get
		{
			if (_eventSearchOperatorDone == null)
			{
				_eventSearchOperatorDone = new ULSEvent_ssssis(29626540u);
			}
			return _eventSearchOperatorDone;
		}
	}

	public static ULSEvent_ssis eventIndexLookupDone
	{
		get
		{
			if (_eventIndexLookupDone == null)
			{
				_eventIndexLookupDone = new ULSEvent_ssis(29626541u);
			}
			return _eventIndexLookupDone;
		}
	}

	public static ULSEvent_s eventSearchFoundationQueryProcessingComponentStarted
	{
		get
		{
			if (_eventSearchFoundationQueryProcessingComponentStarted == null)
			{
				_eventSearchFoundationQueryProcessingComponentStarted = new ULSEvent_s(29626542u);
			}
			return _eventSearchFoundationQueryProcessingComponentStarted;
		}
	}

	public static ULSEvent_s eventSearchFoundationQueryProcessingComponentStopped
	{
		get
		{
			if (_eventSearchFoundationQueryProcessingComponentStopped == null)
			{
				_eventSearchFoundationQueryProcessingComponentStopped = new ULSEvent_s(29626543u);
			}
			return _eventSearchFoundationQueryProcessingComponentStopped;
		}
	}

	public static ULSEvent_sssssssssssss eventQueryTags
	{
		get
		{
			if (_eventQueryTags == null)
			{
				_eventQueryTags = new ULSEvent_sssssssssssss(29626544u);
			}
			return _eventQueryTags;
		}
	}

	public static ULSEvent_sss eventQueryTagCustom
	{
		get
		{
			if (_eventQueryTagCustom == null)
			{
				_eventQueryTagCustom = new ULSEvent_sss(29626545u);
			}
			return _eventQueryTagCustom;
		}
	}

	public static ULSEvent_Dssiiiissssss eventOMQueryBucketTimingsReceived
	{
		get
		{
			if (_eventOMQueryBucketTimingsReceived == null)
			{
				_eventOMQueryBucketTimingsReceived = new ULSEvent_Dssiiiissssss(29626546u);
			}
			return _eventOMQueryBucketTimingsReceived;
		}
	}

	public static ULSEvent_siiiiiiii eventCrawlMonitoring
	{
		get
		{
			if (_eventCrawlMonitoring == null)
			{
				_eventCrawlMonitoring = new ULSEvent_siiiiiiii(29626547u);
			}
			return _eventCrawlMonitoring;
		}
	}

	public static ULSEvent_ssiiiii eventCrawlCurrentLoad
	{
		get
		{
			if (_eventCrawlCurrentLoad == null)
			{
				_eventCrawlCurrentLoad = new ULSEvent_ssiiiii(29626548u);
			}
			return _eventCrawlCurrentLoad;
		}
	}

	public static ULSEvent_GsGGs eventQPQueryStarted
	{
		get
		{
			if (_eventQPQueryStarted == null)
			{
				_eventQPQueryStarted = new ULSEvent_GsGGs(29626549u);
			}
			return _eventQPQueryStarted;
		}
	}

	public static ULSEvent_GsGGsi eventQPQueryDone
	{
		get
		{
			if (_eventQPQueryDone == null)
			{
				_eventQPQueryDone = new ULSEvent_GsGGsi(29626550u);
			}
			return _eventQPQueryDone;
		}
	}

	public static ULSEvent_Gsssssi eventQPPerformanceCounter
	{
		get
		{
			if (_eventQPPerformanceCounter == null)
			{
				_eventQPPerformanceCounter = new ULSEvent_Gsssssi(29626551u);
			}
			return _eventQPPerformanceCounter;
		}
	}

	public static ULSEvent_ssss eventQueryThrottled
	{
		get
		{
			if (_eventQueryThrottled == null)
			{
				_eventQueryThrottled = new ULSEvent_ssss(29626552u);
			}
			return _eventQueryThrottled;
		}
	}

	public static ULSEvent_sssi eventDiagnosticsCounter
	{
		get
		{
			if (_eventDiagnosticsCounter == null)
			{
				_eventDiagnosticsCounter = new ULSEvent_sssi(29626553u);
			}
			return _eventDiagnosticsCounter;
		}
	}

	public static ULSEvent_ssssss eventFlowTimeout
	{
		get
		{
			if (_eventFlowTimeout == null)
			{
				_eventFlowTimeout = new ULSEvent_ssssss(29626554u);
			}
			return _eventFlowTimeout;
		}
	}

	public static ULSEvent_s eventOverDocCountLimit
	{
		get
		{
			if (_eventOverDocCountLimit == null)
			{
				_eventOverDocCountLimit = new ULSEvent_s(29626555u);
			}
			return _eventOverDocCountLimit;
		}
	}

	public static ULSEvent_s eventNearDocCountLimit
	{
		get
		{
			if (_eventNearDocCountLimit == null)
			{
				_eventNearDocCountLimit = new ULSEvent_s(29626556u);
			}
			return _eventNearDocCountLimit;
		}
	}

	public static ULSEvent_sss eventSearchGathererCrawlTargetUnavailable
	{
		get
		{
			if (_eventSearchGathererCrawlTargetUnavailable == null)
			{
				_eventSearchGathererCrawlTargetUnavailable = new ULSEvent_sss(29626557u);
			}
			return _eventSearchGathererCrawlTargetUnavailable;
		}
	}

	public static ULSEvent_s eventOSrvSharedResourceProviderProvisioningSuccess_s
	{
		get
		{
			if (_eventOSrvSharedResourceProviderProvisioningSuccess_s == null)
			{
				_eventOSrvSharedResourceProviderProvisioningSuccess_s = new ULSEvent_s(204713984u);
			}
			return _eventOSrvSharedResourceProviderProvisioningSuccess_s;
		}
	}

	public static ULSEvent_sss eventOSrvParentFarmConnectionFailure_sss
	{
		get
		{
			if (_eventOSrvParentFarmConnectionFailure_sss == null)
			{
				_eventOSrvParentFarmConnectionFailure_sss = new ULSEvent_sss(204713985u);
			}
			return _eventOSrvParentFarmConnectionFailure_sss;
		}
	}

	public static ULSEvent_s eventSpsAudienceCompilationFailed
	{
		get
		{
			if (_eventSpsAudienceCompilationFailed == null)
			{
				_eventSpsAudienceCompilationFailed = new ULSEvent_s(204713986u);
			}
			return _eventSpsAudienceCompilationFailed;
		}
	}

	public static ULSEvent_s eventOSrvSharedResourceProviderRegistered_s
	{
		get
		{
			if (_eventOSrvSharedResourceProviderRegistered_s == null)
			{
				_eventOSrvSharedResourceProviderRegistered_s = new ULSEvent_s(204713987u);
			}
			return _eventOSrvSharedResourceProviderRegistered_s;
		}
	}

	public static ULSEvent_ssss eventOSrvApplicationServerJobFailure_ssss
	{
		get
		{
			if (_eventOSrvApplicationServerJobFailure_ssss == null)
			{
				_eventOSrvApplicationServerJobFailure_ssss = new ULSEvent_ssss(204713988u);
			}
			return _eventOSrvApplicationServerJobFailure_ssss;
		}
	}

	public static ULSEvent_ssss eventOSrvApplicationServerAdministrationServiceJobFailure_ssss
	{
		get
		{
			if (_eventOSrvApplicationServerAdministrationServiceJobFailure_ssss == null)
			{
				_eventOSrvApplicationServerAdministrationServiceJobFailure_ssss = new ULSEvent_ssss(204713989u);
			}
			return _eventOSrvApplicationServerAdministrationServiceJobFailure_ssss;
		}
	}

	public static ULSEvent_sss eventOSrvSharedResourceProviderTimerServiceJobFailed_sss
	{
		get
		{
			if (_eventOSrvSharedResourceProviderTimerServiceJobFailed_sss == null)
			{
				_eventOSrvSharedResourceProviderTimerServiceJobFailed_sss = new ULSEvent_sss(204713990u);
			}
			return _eventOSrvSharedResourceProviderTimerServiceJobFailed_sss;
		}
	}

	public static ULSEvent_ss eventOSrvStaticSqmDataCollectionError_ss
	{
		get
		{
			if (_eventOSrvStaticSqmDataCollectionError_ss == null)
			{
				_eventOSrvStaticSqmDataCollectionError_ss = new ULSEvent_ss(204713991u);
			}
			return _eventOSrvStaticSqmDataCollectionError_ss;
		}
	}

	public static ULSEvent_ss eventOsrvFeaturePushdownMissingSiteTemplate
	{
		get
		{
			if (_eventOsrvFeaturePushdownMissingSiteTemplate == null)
			{
				_eventOsrvFeaturePushdownMissingSiteTemplate = new ULSEvent_ss(204713992u);
			}
			return _eventOsrvFeaturePushdownMissingSiteTemplate;
		}
	}

	public static ULSEvent_ss eventOSrvApplicationServerJobFailure_ss
	{
		get
		{
			if (_eventOSrvApplicationServerJobFailure_ss == null)
			{
				_eventOSrvApplicationServerJobFailure_ss = new ULSEvent_ss(204713993u);
			}
			return _eventOSrvApplicationServerJobFailure_ss;
		}
	}

	public static ULSEvent_ss eventOSrvApplicationServerAdministrationServiceJobFailure_ss
	{
		get
		{
			if (_eventOSrvApplicationServerAdministrationServiceJobFailure_ss == null)
			{
				_eventOSrvApplicationServerAdministrationServiceJobFailure_ss = new ULSEvent_ss(204713994u);
			}
			return _eventOSrvApplicationServerAdministrationServiceJobFailure_ss;
		}
	}

	public static ULSEvent_ss eventOSrvSqmSessionHandlerRegistrationFailed_ss
	{
		get
		{
			if (_eventOSrvSqmSessionHandlerRegistrationFailed_ss == null)
			{
				_eventOSrvSqmSessionHandlerRegistrationFailed_ss = new ULSEvent_ss(204713995u);
			}
			return _eventOSrvSqmSessionHandlerRegistrationFailed_ss;
		}
	}

	public static ULSEvent_siss eventOSrvJobHandlerFailedWillRetry_sdss
	{
		get
		{
			if (_eventOSrvJobHandlerFailedWillRetry_sdss == null)
			{
				_eventOSrvJobHandlerFailedWillRetry_sdss = new ULSEvent_siss(204713996u);
			}
			return _eventOSrvJobHandlerFailedWillRetry_sdss;
		}
	}

	public static ULSEvent_sii eventOSrvJobHandlerFailedWontRetry_sdd
	{
		get
		{
			if (_eventOSrvJobHandlerFailedWontRetry_sdd == null)
			{
				_eventOSrvJobHandlerFailedWontRetry_sdd = new ULSEvent_sii(204713997u);
			}
			return _eventOSrvJobHandlerFailedWontRetry_sdd;
		}
	}

	public static ULSEvent_ss eventOSrvJobSchedulerFailed_ss
	{
		get
		{
			if (_eventOSrvJobSchedulerFailed_ss == null)
			{
				_eventOSrvJobSchedulerFailed_ss = new ULSEvent_ss(204713998u);
			}
			return _eventOSrvJobSchedulerFailed_ss;
		}
	}

	public static ULSEvent_ eventSpsAudienceCompilationStarted
	{
		get
		{
			if (_eventSpsAudienceCompilationStarted == null)
			{
				_eventSpsAudienceCompilationStarted = new ULSEvent_(204713999u);
			}
			return _eventSpsAudienceCompilationStarted;
		}
	}

	public static ULSEvent_ eventSpsAudienceCompilationFinished
	{
		get
		{
			if (_eventSpsAudienceCompilationFinished == null)
			{
				_eventSpsAudienceCompilationFinished = new ULSEvent_(204714000u);
			}
			return _eventSpsAudienceCompilationFinished;
		}
	}

	public static ULSEvent_ eventSpsAudienceCompilationError
	{
		get
		{
			if (_eventSpsAudienceCompilationError == null)
			{
				_eventSpsAudienceCompilationError = new ULSEvent_(204714001u);
			}
			return _eventSpsAudienceCompilationError;
		}
	}

	public static ULSEvent_ss eventSpsSingleAudienceCompilationError
	{
		get
		{
			if (_eventSpsSingleAudienceCompilationError == null)
			{
				_eventSpsSingleAudienceCompilationError = new ULSEvent_ss(204714002u);
			}
			return _eventSpsSingleAudienceCompilationError;
		}
	}

	public static ULSEvent_ss eventOSrvSPAdminStopCauseServiceProvisioningFailure_ss
	{
		get
		{
			if (_eventOSrvSPAdminStopCauseServiceProvisioningFailure_ss == null)
			{
				_eventOSrvSPAdminStopCauseServiceProvisioningFailure_ss = new ULSEvent_ss(204714003u);
			}
			return _eventOSrvSPAdminStopCauseServiceProvisioningFailure_ss;
		}
	}

	public static ULSEvent_sss eventOSrvADImportNeedToUpdateCredentials_sss
	{
		get
		{
			if (_eventOSrvADImportNeedToUpdateCredentials_sss == null)
			{
				_eventOSrvADImportNeedToUpdateCredentials_sss = new ULSEvent_sss(204714004u);
			}
			return _eventOSrvADImportNeedToUpdateCredentials_sss;
		}
	}

	public static ULSEvent_ssss eventOSrvADImportImportDCFailed_ssss
	{
		get
		{
			if (_eventOSrvADImportImportDCFailed_ssss == null)
			{
				_eventOSrvADImportImportDCFailed_ssss = new ULSEvent_ssss(204714005u);
			}
			return _eventOSrvADImportImportDCFailed_ssss;
		}
	}

	public static ULSEvent_s eventOSrvADImportDirSyncFailed_s
	{
		get
		{
			if (_eventOSrvADImportDirSyncFailed_s == null)
			{
				_eventOSrvADImportDirSyncFailed_s = new ULSEvent_s(204714006u);
			}
			return _eventOSrvADImportDirSyncFailed_s;
		}
	}

	public static ULSEvent_sss eventOSrvADImportInvalidCredentials_sss
	{
		get
		{
			if (_eventOSrvADImportInvalidCredentials_sss == null)
			{
				_eventOSrvADImportInvalidCredentials_sss = new ULSEvent_sss(204714007u);
			}
			return _eventOSrvADImportInvalidCredentials_sss;
		}
	}

	public static ULSEvent_ss eventOSrvGeneralSuppressedException_ss
	{
		get
		{
			if (_eventOSrvGeneralSuppressedException_ss == null)
			{
				_eventOSrvGeneralSuppressedException_ss = new ULSEvent_ss(204714008u);
			}
			return _eventOSrvGeneralSuppressedException_ss;
		}
	}

	public static ULSEvent_s eventStateServiceProxyNotFound_s
	{
		get
		{
			if (_eventStateServiceProxyNotFound_s == null)
			{
				_eventStateServiceProxyNotFound_s = new ULSEvent_s(204714009u);
			}
			return _eventStateServiceProxyNotFound_s;
		}
	}

	public static ULSEvent_ss eventStateServiceApplicationNotFound_ss
	{
		get
		{
			if (_eventStateServiceApplicationNotFound_ss == null)
			{
				_eventStateServiceApplicationNotFound_ss = new ULSEvent_ss(204714010u);
			}
			return _eventStateServiceApplicationNotFound_ss;
		}
	}

	public static ULSEvent_s eventStateServiceDatabaseNotFound_s
	{
		get
		{
			if (_eventStateServiceDatabaseNotFound_s == null)
			{
				_eventStateServiceDatabaseNotFound_s = new ULSEvent_s(204714011u);
			}
			return _eventStateServiceDatabaseNotFound_s;
		}
	}

	public static ULSEvent_ss eventStateServiceDataNotFound_ss
	{
		get
		{
			if (_eventStateServiceDataNotFound_ss == null)
			{
				_eventStateServiceDataNotFound_ss = new ULSEvent_ss(204714012u);
			}
			return _eventStateServiceDataNotFound_ss;
		}
	}

	public static ULSEvent_ss eventStateServiceExceptionThrown_ss
	{
		get
		{
			if (_eventStateServiceExceptionThrown_ss == null)
			{
				_eventStateServiceExceptionThrown_ss = new ULSEvent_ss(204714013u);
			}
			return _eventStateServiceExceptionThrown_ss;
		}
	}

	public static ULSEvent_s eventEcmMetadataServiceOfflineFailure_s
	{
		get
		{
			if (_eventEcmMetadataServiceOfflineFailure_s == null)
			{
				_eventEcmMetadataServiceOfflineFailure_s = new ULSEvent_s(204714014u);
			}
			return _eventEcmMetadataServiceOfflineFailure_s;
		}
	}

	public static ULSEvent_s eventEcmMetadataServiceAccessDenied_s
	{
		get
		{
			if (_eventEcmMetadataServiceAccessDenied_s == null)
			{
				_eventEcmMetadataServiceAccessDenied_s = new ULSEvent_s(204714015u);
			}
			return _eventEcmMetadataServiceAccessDenied_s;
		}
	}

	public static ULSEvent_s eventEcmMetadataServiceConnected_s
	{
		get
		{
			if (_eventEcmMetadataServiceConnected_s == null)
			{
				_eventEcmMetadataServiceConnected_s = new ULSEvent_s(204714016u);
			}
			return _eventEcmMetadataServiceConnected_s;
		}
	}

	public static ULSEvent_s eventOSrvSPCacheException
	{
		get
		{
			if (_eventOSrvSPCacheException == null)
			{
				_eventOSrvSPCacheException = new ULSEvent_s(204714017u);
			}
			return _eventOSrvSPCacheException;
		}
	}

	public static ULSEvent_s eventOSrvSPCacheConfigException
	{
		get
		{
			if (_eventOSrvSPCacheConfigException == null)
			{
				_eventOSrvSPCacheConfigException = new ULSEvent_s(204714018u);
			}
			return _eventOSrvSPCacheConfigException;
		}
	}

	public static ULSEvent_ss eventOSrvSqlServerFailoverDetected
	{
		get
		{
			if (_eventOSrvSqlServerFailoverDetected == null)
			{
				_eventOSrvSqlServerFailoverDetected = new ULSEvent_ss(204714019u);
			}
			return _eventOSrvSqlServerFailoverDetected;
		}
	}

	public static ULSEvent_ss eventOSrvSqlServerFailbackDetected
	{
		get
		{
			if (_eventOSrvSqlServerFailbackDetected == null)
			{
				_eventOSrvSqlServerFailbackDetected = new ULSEvent_ss(204714020u);
			}
			return _eventOSrvSqlServerFailbackDetected;
		}
	}

	public static ULSEvent_s eventOSrvFederatedDirectoryCreateFailed
	{
		get
		{
			if (_eventOSrvFederatedDirectoryCreateFailed == null)
			{
				_eventOSrvFederatedDirectoryCreateFailed = new ULSEvent_s(204714021u);
			}
			return _eventOSrvFederatedDirectoryCreateFailed;
		}
	}

	public static ULSEvent_s eventOSrvFederatedDirectoryGetFailed
	{
		get
		{
			if (_eventOSrvFederatedDirectoryGetFailed == null)
			{
				_eventOSrvFederatedDirectoryGetFailed = new ULSEvent_s(204714022u);
			}
			return _eventOSrvFederatedDirectoryGetFailed;
		}
	}

	public static ULSEvent_s eventOSrvFederatedDirectoryCommitFailed
	{
		get
		{
			if (_eventOSrvFederatedDirectoryCommitFailed == null)
			{
				_eventOSrvFederatedDirectoryCommitFailed = new ULSEvent_s(204714023u);
			}
			return _eventOSrvFederatedDirectoryCommitFailed;
		}
	}

	public static ULSEvent_s eventOSrvFederatedDirectoryLoadFailed
	{
		get
		{
			if (_eventOSrvFederatedDirectoryLoadFailed == null)
			{
				_eventOSrvFederatedDirectoryLoadFailed = new ULSEvent_s(204714024u);
			}
			return _eventOSrvFederatedDirectoryLoadFailed;
		}
	}

	public static ULSEvent_s eventOSrvFederatedDirectoryObjectExistsFailed
	{
		get
		{
			if (_eventOSrvFederatedDirectoryObjectExistsFailed == null)
			{
				_eventOSrvFederatedDirectoryObjectExistsFailed = new ULSEvent_s(204714025u);
			}
			return _eventOSrvFederatedDirectoryObjectExistsFailed;
		}
	}

	public static ULSEvent_sssss eventMySiteProvisioningAllFailures
	{
		get
		{
			if (_eventMySiteProvisioningAllFailures == null)
			{
				_eventMySiteProvisioningAllFailures = new ULSEvent_sssss(204714026u);
			}
			return _eventMySiteProvisioningAllFailures;
		}
	}

	public static ULSEvent_ssss eventMySiteEnqueueAllFailures
	{
		get
		{
			if (_eventMySiteEnqueueAllFailures == null)
			{
				_eventMySiteEnqueueAllFailures = new ULSEvent_ssss(204714027u);
			}
			return _eventMySiteEnqueueAllFailures;
		}
	}

	public static ULSEvent_sss eventMySiteEnqueueUserNotFound
	{
		get
		{
			if (_eventMySiteEnqueueUserNotFound == null)
			{
				_eventMySiteEnqueueUserNotFound = new ULSEvent_sss(204714028u);
			}
			return _eventMySiteEnqueueUserNotFound;
		}
	}

	public static ULSEvent_sss eventOSrvADImportCreateProfileImportExportIdFailed
	{
		get
		{
			if (_eventOSrvADImportCreateProfileImportExportIdFailed == null)
			{
				_eventOSrvADImportCreateProfileImportExportIdFailed = new ULSEvent_sss(204714029u);
			}
			return _eventOSrvADImportCreateProfileImportExportIdFailed;
		}
	}

	public static ULSEvent_s eventOSrvADImportProcessChangesFailed
	{
		get
		{
			if (_eventOSrvADImportProcessChangesFailed == null)
			{
				_eventOSrvADImportProcessChangesFailed = new ULSEvent_s(204714030u);
			}
			return _eventOSrvADImportProcessChangesFailed;
		}
	}

	public static ULSEvent_s eventOSrvADImportScanDirSyncChangesFailed
	{
		get
		{
			if (_eventOSrvADImportScanDirSyncChangesFailed == null)
			{
				_eventOSrvADImportScanDirSyncChangesFailed = new ULSEvent_s(204714031u);
			}
			return _eventOSrvADImportScanDirSyncChangesFailed;
		}
	}

	public static ULSEvent_sss eventOsrvSiteProvisioningFailure
	{
		get
		{
			if (_eventOsrvSiteProvisioningFailure == null)
			{
				_eventOsrvSiteProvisioningFailure = new ULSEvent_sss(204714032u);
			}
			return _eventOsrvSiteProvisioningFailure;
		}
	}

	public static ULSEvent_isi eventULSFloodedEventSuppressedCritical
	{
		get
		{
			if (_eventULSFloodedEventSuppressedCritical == null)
			{
				_eventULSFloodedEventSuppressedCritical = new ULSEvent_isi(71729152u);
			}
			return _eventULSFloodedEventSuppressedCritical;
		}
	}

	public static ULSEvent_isi eventULSFloodedEventSuppressedError
	{
		get
		{
			if (_eventULSFloodedEventSuppressedError == null)
			{
				_eventULSFloodedEventSuppressedError = new ULSEvent_isi(71729153u);
			}
			return _eventULSFloodedEventSuppressedError;
		}
	}

	public static ULSEvent_isi eventULSFloodedEventSuppressedWarning
	{
		get
		{
			if (_eventULSFloodedEventSuppressedWarning == null)
			{
				_eventULSFloodedEventSuppressedWarning = new ULSEvent_isi(71729154u);
			}
			return _eventULSFloodedEventSuppressedWarning;
		}
	}

	public static ULSEvent_isi eventULSFloodedEventSuppressedInformational
	{
		get
		{
			if (_eventULSFloodedEventSuppressedInformational == null)
			{
				_eventULSFloodedEventSuppressedInformational = new ULSEvent_isi(71729155u);
			}
			return _eventULSFloodedEventSuppressedInformational;
		}
	}

	public static ULSEvent_isi eventULSFloodedEventSuppressedVerbose
	{
		get
		{
			if (_eventULSFloodedEventSuppressedVerbose == null)
			{
				_eventULSFloodedEventSuppressedVerbose = new ULSEvent_isi(71729156u);
			}
			return _eventULSFloodedEventSuppressedVerbose;
		}
	}

	public static ULSEvent_sxss eventULSFailedToGetLogPath
	{
		get
		{
			if (_eventULSFailedToGetLogPath == null)
			{
				_eventULSFailedToGetLogPath = new ULSEvent_sxss(71729157u);
			}
			return _eventULSFailedToGetLogPath;
		}
	}

	public static ULSEvent_sss eventAccSrvConfigDbAccessFailed_sss
	{
		get
		{
			if (_eventAccSrvConfigDbAccessFailed_sss == null)
			{
				_eventAccSrvConfigDbAccessFailed_sss = new ULSEvent_sss(87101440u);
			}
			return _eventAccSrvConfigDbAccessFailed_sss;
		}
	}

	public static ULSEvent_sssss eventAccSrvConfigDbPropertySet_sssss
	{
		get
		{
			if (_eventAccSrvConfigDbPropertySet_sssss == null)
			{
				_eventAccSrvConfigDbPropertySet_sssss = new ULSEvent_sssss(87101441u);
			}
			return _eventAccSrvConfigDbPropertySet_sssss;
		}
	}

	public static ULSEvent_ss eventAccSrvUnexpectedError_ss
	{
		get
		{
			if (_eventAccSrvUnexpectedError_ss == null)
			{
				_eventAccSrvUnexpectedError_ss = new ULSEvent_ss(87101442u);
			}
			return _eventAccSrvUnexpectedError_ss;
		}
	}

	public static ULSEvent_ss eventAccSrvTemplateFileMissing_ss
	{
		get
		{
			if (_eventAccSrvTemplateFileMissing_ss == null)
			{
				_eventAccSrvTemplateFileMissing_ss = new ULSEvent_ss(87101443u);
			}
			return _eventAccSrvTemplateFileMissing_ss;
		}
	}

	public static ULSEvent_ss eventAccSrvInvalidTemplateFile_ss
	{
		get
		{
			if (_eventAccSrvInvalidTemplateFile_ss == null)
			{
				_eventAccSrvInvalidTemplateFile_ss = new ULSEvent_ss(87101444u);
			}
			return _eventAccSrvInvalidTemplateFile_ss;
		}
	}

	public static ULSEvent_sss eventAccSrvCannotAlterMSysASO_sss
	{
		get
		{
			if (_eventAccSrvCannotAlterMSysASO_sss == null)
			{
				_eventAccSrvCannotAlterMSysASO_sss = new ULSEvent_sss(87101445u);
			}
			return _eventAccSrvCannotAlterMSysASO_sss;
		}
	}

	public static ULSEvent_sss eventAccSrvCannotCreateSessionCache_sss
	{
		get
		{
			if (_eventAccSrvCannotCreateSessionCache_sss == null)
			{
				_eventAccSrvCannotCreateSessionCache_sss = new ULSEvent_sss(87101446u);
			}
			return _eventAccSrvCannotCreateSessionCache_sss;
		}
	}

	public static ULSEvent_ss eventAccSrvOutOfMemoryOnADS_ss
	{
		get
		{
			if (_eventAccSrvOutOfMemoryOnADS_ss == null)
			{
				_eventAccSrvOutOfMemoryOnADS_ss = new ULSEvent_ss(87101447u);
			}
			return _eventAccSrvOutOfMemoryOnADS_ss;
		}
	}

	public static ULSEvent_L eventAccSrvFailedToLoadCalcLibrary_u
	{
		get
		{
			if (_eventAccSrvFailedToLoadCalcLibrary_u == null)
			{
				_eventAccSrvFailedToLoadCalcLibrary_u = new ULSEvent_L(87101448u);
			}
			return _eventAccSrvFailedToLoadCalcLibrary_u;
		}
	}

	public static ULSEvent_ss eventAccSrvApplicationCreationSucceeded_ss
	{
		get
		{
			if (_eventAccSrvApplicationCreationSucceeded_ss == null)
			{
				_eventAccSrvApplicationCreationSucceeded_ss = new ULSEvent_ss(87101449u);
			}
			return _eventAccSrvApplicationCreationSucceeded_ss;
		}
	}

	public static ULSEvent_sss eventAccSrvApplicationCreationFailed_sss
	{
		get
		{
			if (_eventAccSrvApplicationCreationFailed_sss == null)
			{
				_eventAccSrvApplicationCreationFailed_sss = new ULSEvent_sss(87101450u);
			}
			return _eventAccSrvApplicationCreationFailed_sss;
		}
	}

	public static ULSEvent_ss eventAccSrvTemplateIOException_ss
	{
		get
		{
			if (_eventAccSrvTemplateIOException_ss == null)
			{
				_eventAccSrvTemplateIOException_ss = new ULSEvent_ss(87101451u);
			}
			return _eventAccSrvTemplateIOException_ss;
		}
	}

	public static ULSEvent_ss eventAccSrvQPInvalidExecutionState_ss
	{
		get
		{
			if (_eventAccSrvQPInvalidExecutionState_ss == null)
			{
				_eventAccSrvQPInvalidExecutionState_ss = new ULSEvent_ss(87101452u);
			}
			return _eventAccSrvQPInvalidExecutionState_ss;
		}
	}

	public static ULSEvent_ssss eventAccSrvWfeWebException_ssss
	{
		get
		{
			if (_eventAccSrvWfeWebException_ssss == null)
			{
				_eventAccSrvWfeWebException_ssss = new ULSEvent_ssss(87101453u);
			}
			return _eventAccSrvWfeWebException_ssss;
		}
	}

	public static ULSEvent_ssss eventAccSrvWfeSoapException_ssss
	{
		get
		{
			if (_eventAccSrvWfeSoapException_ssss == null)
			{
				_eventAccSrvWfeSoapException_ssss = new ULSEvent_ssss(87101454u);
			}
			return _eventAccSrvWfeSoapException_ssss;
		}
	}

	public static ULSEvent_ssss eventAccSrvWfeUnableToReachAds_ssss
	{
		get
		{
			if (_eventAccSrvWfeUnableToReachAds_ssss == null)
			{
				_eventAccSrvWfeUnableToReachAds_ssss = new ULSEvent_ssss(87101455u);
			}
			return _eventAccSrvWfeUnableToReachAds_ssss;
		}
	}

	public static ULSEvent_s eventAccSrvWfeInvalidSessionID_s
	{
		get
		{
			if (_eventAccSrvWfeInvalidSessionID_s == null)
			{
				_eventAccSrvWfeInvalidSessionID_s = new ULSEvent_s(87101456u);
			}
			return _eventAccSrvWfeInvalidSessionID_s;
		}
	}

	public static ULSEvent_sss eventAccSrvWfeAdsNotAvailable_sss
	{
		get
		{
			if (_eventAccSrvWfeAdsNotAvailable_sss == null)
			{
				_eventAccSrvWfeAdsNotAvailable_sss = new ULSEvent_sss(87101457u);
			}
			return _eventAccSrvWfeAdsNotAvailable_sss;
		}
	}

	public static ULSEvent_ eventAccSrvLbNoAdsServers
	{
		get
		{
			if (_eventAccSrvLbNoAdsServers == null)
			{
				_eventAccSrvLbNoAdsServers = new ULSEvent_(87101458u);
			}
			return _eventAccSrvLbNoAdsServers;
		}
	}

	public static ULSEvent_ss eventAccSrvWfeAdsAdded_ss
	{
		get
		{
			if (_eventAccSrvWfeAdsAdded_ss == null)
			{
				_eventAccSrvWfeAdsAdded_ss = new ULSEvent_ss(87101459u);
			}
			return _eventAccSrvWfeAdsAdded_ss;
		}
	}

	public static ULSEvent_ss eventAccSrvWfeAdsRemoved_ss
	{
		get
		{
			if (_eventAccSrvWfeAdsRemoved_ss == null)
			{
				_eventAccSrvWfeAdsRemoved_ss = new ULSEvent_ss(87101460u);
			}
			return _eventAccSrvWfeAdsRemoved_ss;
		}
	}

	public static ULSEvent_ eventAccSrvAdsUnableToObtainSPServiceOrInstances
	{
		get
		{
			if (_eventAccSrvAdsUnableToObtainSPServiceOrInstances == null)
			{
				_eventAccSrvAdsUnableToObtainSPServiceOrInstances = new ULSEvent_(87101461u);
			}
			return _eventAccSrvAdsUnableToObtainSPServiceOrInstances;
		}
	}

	public static ULSEvent_ eventAccSrvAdsUnableToObtainAccessWebServiceInstance
	{
		get
		{
			if (_eventAccSrvAdsUnableToObtainAccessWebServiceInstance == null)
			{
				_eventAccSrvAdsUnableToObtainAccessWebServiceInstance = new ULSEvent_(87101462u);
			}
			return _eventAccSrvAdsUnableToObtainAccessWebServiceInstance;
		}
	}

	public static ULSEvent_s eventAccSrvWfeNoAccessWebServiceApplicationInProxy_s
	{
		get
		{
			if (_eventAccSrvWfeNoAccessWebServiceApplicationInProxy_s == null)
			{
				_eventAccSrvWfeNoAccessWebServiceApplicationInProxy_s = new ULSEvent_s(87101463u);
			}
			return _eventAccSrvWfeNoAccessWebServiceApplicationInProxy_s;
		}
	}

	public static ULSEvent_ eventAccSrvWfeNoServiceContext
	{
		get
		{
			if (_eventAccSrvWfeNoServiceContext == null)
			{
				_eventAccSrvWfeNoServiceContext = new ULSEvent_(87101464u);
			}
			return _eventAccSrvWfeNoServiceContext;
		}
	}

	public static ULSEvent_ eventAccSrvWfeNoDefaultAccessWebServiceApplicationProxy
	{
		get
		{
			if (_eventAccSrvWfeNoDefaultAccessWebServiceApplicationProxy == null)
			{
				_eventAccSrvWfeNoDefaultAccessWebServiceApplicationProxy = new ULSEvent_(87101465u);
			}
			return _eventAccSrvWfeNoDefaultAccessWebServiceApplicationProxy;
		}
	}

	public static ULSEvent_s eventAccSrvWfeAccessWebServiceApplicationNotOnline_s
	{
		get
		{
			if (_eventAccSrvWfeAccessWebServiceApplicationNotOnline_s == null)
			{
				_eventAccSrvWfeAccessWebServiceApplicationNotOnline_s = new ULSEvent_s(87101466u);
			}
			return _eventAccSrvWfeAccessWebServiceApplicationNotOnline_s;
		}
	}

	public static ULSEvent_ss eventAccSrvCannotConnectToSecureStoreServicesForApplicationLogins
	{
		get
		{
			if (_eventAccSrvCannotConnectToSecureStoreServicesForApplicationLogins == null)
			{
				_eventAccSrvCannotConnectToSecureStoreServicesForApplicationLogins = new ULSEvent_ss(87101467u);
			}
			return _eventAccSrvCannotConnectToSecureStoreServicesForApplicationLogins;
		}
	}

	public static ULSEvent_ss eventAccSrvCannotConnectToSecureStoreServicesForServerLogins
	{
		get
		{
			if (_eventAccSrvCannotConnectToSecureStoreServicesForServerLogins == null)
			{
				_eventAccSrvCannotConnectToSecureStoreServicesForServerLogins = new ULSEvent_ss(87101468u);
			}
			return _eventAccSrvCannotConnectToSecureStoreServicesForServerLogins;
		}
	}

	public static ULSEvent_s eventAccSrvSqlSystemExceptionMappedToError_s
	{
		get
		{
			if (_eventAccSrvSqlSystemExceptionMappedToError_s == null)
			{
				_eventAccSrvSqlSystemExceptionMappedToError_s = new ULSEvent_s(87101469u);
			}
			return _eventAccSrvSqlSystemExceptionMappedToError_s;
		}
	}

	public static ULSEvent_s eventAccSrvSqlSystemExceptionMappedToWarning_s
	{
		get
		{
			if (_eventAccSrvSqlSystemExceptionMappedToWarning_s == null)
			{
				_eventAccSrvSqlSystemExceptionMappedToWarning_s = new ULSEvent_s(87101470u);
			}
			return _eventAccSrvSqlSystemExceptionMappedToWarning_s;
		}
	}

	public static ULSEvent_ eventAccSrvNoAvailableDatabaseServer
	{
		get
		{
			if (_eventAccSrvNoAvailableDatabaseServer == null)
			{
				_eventAccSrvNoAvailableDatabaseServer = new ULSEvent_(87101471u);
			}
			return _eventAccSrvNoAvailableDatabaseServer;
		}
	}

	public static ULSEvent_s eventAccSrvInconsistentDatabaseServerConfiguration_s
	{
		get
		{
			if (_eventAccSrvInconsistentDatabaseServerConfiguration_s == null)
			{
				_eventAccSrvInconsistentDatabaseServerConfiguration_s = new ULSEvent_s(87101472u);
			}
			return _eventAccSrvInconsistentDatabaseServerConfiguration_s;
		}
	}

	public static ULSEvent_s eventAccSrvNoApplicationInfoForApp_s
	{
		get
		{
			if (_eventAccSrvNoApplicationInfoForApp_s == null)
			{
				_eventAccSrvNoApplicationInfoForApp_s = new ULSEvent_s(87101473u);
			}
			return _eventAccSrvNoApplicationInfoForApp_s;
		}
	}

	public static ULSEvent_sss eventAccSrvSqlUnableToConnect_sss
	{
		get
		{
			if (_eventAccSrvSqlUnableToConnect_sss == null)
			{
				_eventAccSrvSqlUnableToConnect_sss = new ULSEvent_sss(87101474u);
			}
			return _eventAccSrvSqlUnableToConnect_sss;
		}
	}

	public static ULSEvent_ss eventAccSrvFailedToRegisterDatabaseServer_ss
	{
		get
		{
			if (_eventAccSrvFailedToRegisterDatabaseServer_ss == null)
			{
				_eventAccSrvFailedToRegisterDatabaseServer_ss = new ULSEvent_ss(87101475u);
			}
			return _eventAccSrvFailedToRegisterDatabaseServer_ss;
		}
	}

	public static ULSEvent_s eventAccSrvLocalDbCommunicationFailure_s
	{
		get
		{
			if (_eventAccSrvLocalDbCommunicationFailure_s == null)
			{
				_eventAccSrvLocalDbCommunicationFailure_s = new ULSEvent_s(87101476u);
			}
			return _eventAccSrvLocalDbCommunicationFailure_s;
		}
	}

	public static ULSEvent_s eventAccSrvPackageManagerOperationException_s
	{
		get
		{
			if (_eventAccSrvPackageManagerOperationException_s == null)
			{
				_eventAccSrvPackageManagerOperationException_s = new ULSEvent_s(87101477u);
			}
			return _eventAccSrvPackageManagerOperationException_s;
		}
	}

	public static ULSEvent_s eventAccSrvSessionMemoryExceeded_s
	{
		get
		{
			if (_eventAccSrvSessionMemoryExceeded_s == null)
			{
				_eventAccSrvSessionMemoryExceeded_s = new ULSEvent_s(87101478u);
			}
			return _eventAccSrvSessionMemoryExceeded_s;
		}
	}

	public static ULSEvent_ssss eventAccSrvUnauthorizedAttemptToAccessSession_ssss
	{
		get
		{
			if (_eventAccSrvUnauthorizedAttemptToAccessSession_ssss == null)
			{
				_eventAccSrvUnauthorizedAttemptToAccessSession_ssss = new ULSEvent_ssss(87101479u);
			}
			return _eventAccSrvUnauthorizedAttemptToAccessSession_ssss;
		}
	}

	public static ULSEvent_s eventAccSrvWorkbookRefreshLockFailed_s
	{
		get
		{
			if (_eventAccSrvWorkbookRefreshLockFailed_s == null)
			{
				_eventAccSrvWorkbookRefreshLockFailed_s = new ULSEvent_s(87101480u);
			}
			return _eventAccSrvWorkbookRefreshLockFailed_s;
		}
	}

	public static ULSEvent_sss eventAccSrvWorkbookLoadFailed_sss
	{
		get
		{
			if (_eventAccSrvWorkbookLoadFailed_sss == null)
			{
				_eventAccSrvWorkbookLoadFailed_sss = new ULSEvent_sss(87101481u);
			}
			return _eventAccSrvWorkbookLoadFailed_sss;
		}
	}

	public static ULSEvent_ss eventAccSrvMaxPrivateBytesExceeded_ss
	{
		get
		{
			if (_eventAccSrvMaxPrivateBytesExceeded_ss == null)
			{
				_eventAccSrvMaxPrivateBytesExceeded_ss = new ULSEvent_ss(87101482u);
			}
			return _eventAccSrvMaxPrivateBytesExceeded_ss;
		}
	}

	public static ULSEvent_ss eventAccSrvMemoryAllocationFailed_ss
	{
		get
		{
			if (_eventAccSrvMemoryAllocationFailed_ss == null)
			{
				_eventAccSrvMemoryAllocationFailed_ss = new ULSEvent_ss(87101483u);
			}
			return _eventAccSrvMemoryAllocationFailed_ss;
		}
	}

	public static ULSEvent_ eventAccSrvWfeUnableToDelegate
	{
		get
		{
			if (_eventAccSrvWfeUnableToDelegate == null)
			{
				_eventAccSrvWfeUnableToDelegate = new ULSEvent_(87101484u);
			}
			return _eventAccSrvWfeUnableToDelegate;
		}
	}

	public static ULSEvent_ssss eventAccSrvConfigDbListEntryAdded_ssss
	{
		get
		{
			if (_eventAccSrvConfigDbListEntryAdded_ssss == null)
			{
				_eventAccSrvConfigDbListEntryAdded_ssss = new ULSEvent_ssss(87101485u);
			}
			return _eventAccSrvConfigDbListEntryAdded_ssss;
		}
	}

	public static ULSEvent_ssssss eventAccSrvConfigDbListEntryAdded_ssssss
	{
		get
		{
			if (_eventAccSrvConfigDbListEntryAdded_ssssss == null)
			{
				_eventAccSrvConfigDbListEntryAdded_ssssss = new ULSEvent_ssssss(87101486u);
			}
			return _eventAccSrvConfigDbListEntryAdded_ssssss;
		}
	}

	public static ULSEvent_ssss eventAccSrvConfigDbListEntryModified_ssss
	{
		get
		{
			if (_eventAccSrvConfigDbListEntryModified_ssss == null)
			{
				_eventAccSrvConfigDbListEntryModified_ssss = new ULSEvent_ssss(87101487u);
			}
			return _eventAccSrvConfigDbListEntryModified_ssss;
		}
	}

	public static ULSEvent_ssssss eventAccSrvConfigDbListEntryModified_ssssss
	{
		get
		{
			if (_eventAccSrvConfigDbListEntryModified_ssssss == null)
			{
				_eventAccSrvConfigDbListEntryModified_ssssss = new ULSEvent_ssssss(87101488u);
			}
			return _eventAccSrvConfigDbListEntryModified_ssssss;
		}
	}

	public static ULSEvent_ssss eventAccSrvConfigDbListEntryRemoved_ssss
	{
		get
		{
			if (_eventAccSrvConfigDbListEntryRemoved_ssss == null)
			{
				_eventAccSrvConfigDbListEntryRemoved_ssss = new ULSEvent_ssss(87101489u);
			}
			return _eventAccSrvConfigDbListEntryRemoved_ssss;
		}
	}

	public static ULSEvent_ssssss eventAccSrvConfigDbListEntryRemoved_ssssss
	{
		get
		{
			if (_eventAccSrvConfigDbListEntryRemoved_ssssss == null)
			{
				_eventAccSrvConfigDbListEntryRemoved_ssssss = new ULSEvent_ssssss(87101490u);
			}
			return _eventAccSrvConfigDbListEntryRemoved_ssssss;
		}
	}

	public static ULSEvent_s eventAccSrvProcessIdentityCantRetrieveFile_s
	{
		get
		{
			if (_eventAccSrvProcessIdentityCantRetrieveFile_s == null)
			{
				_eventAccSrvProcessIdentityCantRetrieveFile_s = new ULSEvent_s(87101491u);
			}
			return _eventAccSrvProcessIdentityCantRetrieveFile_s;
		}
	}

	public static ULSEvent_ eventAccSrvWfeLocalAdsNotRunning
	{
		get
		{
			if (_eventAccSrvWfeLocalAdsNotRunning == null)
			{
				_eventAccSrvWfeLocalAdsNotRunning = new ULSEvent_(87101492u);
			}
			return _eventAccSrvWfeLocalAdsNotRunning;
		}
	}

	public static ULSEvent_s eventAccSrvWfeInternalError_s
	{
		get
		{
			if (_eventAccSrvWfeInternalError_s == null)
			{
				_eventAccSrvWfeInternalError_s = new ULSEvent_s(87101493u);
			}
			return _eventAccSrvWfeInternalError_s;
		}
	}

	public static ULSEvent_s eventAccSrvEncryptionTooLowWfe_s
	{
		get
		{
			if (_eventAccSrvEncryptionTooLowWfe_s == null)
			{
				_eventAccSrvEncryptionTooLowWfe_s = new ULSEvent_s(87101494u);
			}
			return _eventAccSrvEncryptionTooLowWfe_s;
		}
	}

	public static ULSEvent_sss eventAccSrvWfeInternalErrorWithException_sss
	{
		get
		{
			if (_eventAccSrvWfeInternalErrorWithException_sss == null)
			{
				_eventAccSrvWfeInternalErrorWithException_sss = new ULSEvent_sss(87101495u);
			}
			return _eventAccSrvWfeInternalErrorWithException_sss;
		}
	}

	public static ULSEvent_ssss eventAccSrvUnsupportedDataCulture_ssss
	{
		get
		{
			if (_eventAccSrvUnsupportedDataCulture_ssss == null)
			{
				_eventAccSrvUnsupportedDataCulture_ssss = new ULSEvent_ssss(87101496u);
			}
			return _eventAccSrvUnsupportedDataCulture_ssss;
		}
	}

	public static ULSEvent_ssss eventAccSrvUnsupportedUICulture_ssss
	{
		get
		{
			if (_eventAccSrvUnsupportedUICulture_ssss == null)
			{
				_eventAccSrvUnsupportedUICulture_ssss = new ULSEvent_ssss(87101497u);
			}
			return _eventAccSrvUnsupportedUICulture_ssss;
		}
	}

	public static ULSEvent_s eventAccSrvPartiallySupportedDataCulture_s
	{
		get
		{
			if (_eventAccSrvPartiallySupportedDataCulture_s == null)
			{
				_eventAccSrvPartiallySupportedDataCulture_s = new ULSEvent_s(87101498u);
			}
			return _eventAccSrvPartiallySupportedDataCulture_s;
		}
	}

	public static ULSEvent_ssss eventAccSrvFailedToLoadWorkbook_WorkbookTooLarge_ssss
	{
		get
		{
			if (_eventAccSrvFailedToLoadWorkbook_WorkbookTooLarge_ssss == null)
			{
				_eventAccSrvFailedToLoadWorkbook_WorkbookTooLarge_ssss = new ULSEvent_ssss(87101499u);
			}
			return _eventAccSrvFailedToLoadWorkbook_WorkbookTooLarge_ssss;
		}
	}

	public static ULSEvent_ssss eventAccSrvFailedToLoadWorkbook_WorkbookCacheFull_ssss
	{
		get
		{
			if (_eventAccSrvFailedToLoadWorkbook_WorkbookCacheFull_ssss == null)
			{
				_eventAccSrvFailedToLoadWorkbook_WorkbookCacheFull_ssss = new ULSEvent_ssss(87101500u);
			}
			return _eventAccSrvFailedToLoadWorkbook_WorkbookCacheFull_ssss;
		}
	}

	public static ULSEvent_sss eventAccSrvFailedToLoadWorkbook_DiskFull_sss
	{
		get
		{
			if (_eventAccSrvFailedToLoadWorkbook_DiskFull_sss == null)
			{
				_eventAccSrvFailedToLoadWorkbook_DiskFull_sss = new ULSEvent_sss(87101501u);
			}
			return _eventAccSrvFailedToLoadWorkbook_DiskFull_sss;
		}
	}

	public static ULSEvent_sss eventAccSrvFailedToLoadWorkbook_LocationNotTrusted_sss
	{
		get
		{
			if (_eventAccSrvFailedToLoadWorkbook_LocationNotTrusted_sss == null)
			{
				_eventAccSrvFailedToLoadWorkbook_LocationNotTrusted_sss = new ULSEvent_sss(87101502u);
			}
			return _eventAccSrvFailedToLoadWorkbook_LocationNotTrusted_sss;
		}
	}

	public static ULSEvent_sss eventAccSrvFailedToLoadWorkbook_AccessDenied_sss
	{
		get
		{
			if (_eventAccSrvFailedToLoadWorkbook_AccessDenied_sss == null)
			{
				_eventAccSrvFailedToLoadWorkbook_AccessDenied_sss = new ULSEvent_sss(87101503u);
			}
			return _eventAccSrvFailedToLoadWorkbook_AccessDenied_sss;
		}
	}

	public static ULSEvent_sss eventAccSrvFailedToLoadWorkbook_WorkbookLockedRead_sss
	{
		get
		{
			if (_eventAccSrvFailedToLoadWorkbook_WorkbookLockedRead_sss == null)
			{
				_eventAccSrvFailedToLoadWorkbook_WorkbookLockedRead_sss = new ULSEvent_sss(87101504u);
			}
			return _eventAccSrvFailedToLoadWorkbook_WorkbookLockedRead_sss;
		}
	}

	public static ULSEvent_sss eventAccSrvFailedToLoadWorkbook_PathNotFound_sss
	{
		get
		{
			if (_eventAccSrvFailedToLoadWorkbook_PathNotFound_sss == null)
			{
				_eventAccSrvFailedToLoadWorkbook_PathNotFound_sss = new ULSEvent_sss(87101505u);
			}
			return _eventAccSrvFailedToLoadWorkbook_PathNotFound_sss;
		}
	}

	public static ULSEvent_sss eventAccSrvFailedToLoadWorkbook_WorkbookCorrupt_sss
	{
		get
		{
			if (_eventAccSrvFailedToLoadWorkbook_WorkbookCorrupt_sss == null)
			{
				_eventAccSrvFailedToLoadWorkbook_WorkbookCorrupt_sss = new ULSEvent_sss(87101506u);
			}
			return _eventAccSrvFailedToLoadWorkbook_WorkbookCorrupt_sss;
		}
	}

	public static ULSEvent_ssss eventAccSrvFailedToLoadWorkbook_Generic_ssss
	{
		get
		{
			if (_eventAccSrvFailedToLoadWorkbook_Generic_ssss == null)
			{
				_eventAccSrvFailedToLoadWorkbook_Generic_ssss = new ULSEvent_ssss(87101507u);
			}
			return _eventAccSrvFailedToLoadWorkbook_Generic_ssss;
		}
	}

	public static ULSEvent_ssss eventAccSrvFailedToLoadWorkbook_WorkbookNotSupported_ssss
	{
		get
		{
			if (_eventAccSrvFailedToLoadWorkbook_WorkbookNotSupported_ssss == null)
			{
				_eventAccSrvFailedToLoadWorkbook_WorkbookNotSupported_ssss = new ULSEvent_ssss(87101508u);
			}
			return _eventAccSrvFailedToLoadWorkbook_WorkbookNotSupported_ssss;
		}
	}

	public static ULSEvent_sss eventAccSrvFailedToLoadWorkbook_WorkbookInternalLimit_sss
	{
		get
		{
			if (_eventAccSrvFailedToLoadWorkbook_WorkbookInternalLimit_sss == null)
			{
				_eventAccSrvFailedToLoadWorkbook_WorkbookInternalLimit_sss = new ULSEvent_sss(87101509u);
			}
			return _eventAccSrvFailedToLoadWorkbook_WorkbookInternalLimit_sss;
		}
	}

	public static ULSEvent_ss eventAccSrvIRMedWorkbook_ss
	{
		get
		{
			if (_eventAccSrvIRMedWorkbook_ss == null)
			{
				_eventAccSrvIRMedWorkbook_ss = new ULSEvent_ss(87101510u);
			}
			return _eventAccSrvIRMedWorkbook_ss;
		}
	}

	public static ULSEvent_ss eventAccSrvUserExitedEditSession_ss
	{
		get
		{
			if (_eventAccSrvUserExitedEditSession_ss == null)
			{
				_eventAccSrvUserExitedEditSession_ss = new ULSEvent_ss(87101511u);
			}
			return _eventAccSrvUserExitedEditSession_ss;
		}
	}

	public static ULSEvent_ eventAccSrvServiceStarting
	{
		get
		{
			if (_eventAccSrvServiceStarting == null)
			{
				_eventAccSrvServiceStarting = new ULSEvent_(87101512u);
			}
			return _eventAccSrvServiceStarting;
		}
	}

	public static ULSEvent_ eventAccSrvServiceStopped
	{
		get
		{
			if (_eventAccSrvServiceStopped == null)
			{
				_eventAccSrvServiceStopped = new ULSEvent_(87101513u);
			}
			return _eventAccSrvServiceStopped;
		}
	}

	public static ULSEvent_s eventAccSrvAccessDeniedToNonDomainAccount_s
	{
		get
		{
			if (_eventAccSrvAccessDeniedToNonDomainAccount_s == null)
			{
				_eventAccSrvAccessDeniedToNonDomainAccount_s = new ULSEvent_s(87101514u);
			}
			return _eventAccSrvAccessDeniedToNonDomainAccount_s;
		}
	}

	public static ULSEvent_ss eventAccSrvEncryptionTooLowEcs_ss
	{
		get
		{
			if (_eventAccSrvEncryptionTooLowEcs_ss == null)
			{
				_eventAccSrvEncryptionTooLowEcs_ss = new ULSEvent_ss(87101515u);
			}
			return _eventAccSrvEncryptionTooLowEcs_ss;
		}
	}

	public static ULSEvent_ss eventAccSrvInvalidDatabaseServerFirewallRules
	{
		get
		{
			if (_eventAccSrvInvalidDatabaseServerFirewallRules == null)
			{
				_eventAccSrvInvalidDatabaseServerFirewallRules = new ULSEvent_ss(87101516u);
			}
			return _eventAccSrvInvalidDatabaseServerFirewallRules;
		}
	}

	public static ULSEvent_sss eventAccSrvApplicationUpgradeFailed
	{
		get
		{
			if (_eventAccSrvApplicationUpgradeFailed == null)
			{
				_eventAccSrvApplicationUpgradeFailed = new ULSEvent_sss(87101517u);
			}
			return _eventAccSrvApplicationUpgradeFailed;
		}
	}

	public static ULSEvent_s eventAccSrvSqlLoginFailed
	{
		get
		{
			if (_eventAccSrvSqlLoginFailed == null)
			{
				_eventAccSrvSqlLoginFailed = new ULSEvent_s(87101518u);
			}
			return _eventAccSrvSqlLoginFailed;
		}
	}

	public static ULSEvent_ss eventAccSrvSSSForApplicationLoginsCannotFindTargetApplicationId1
	{
		get
		{
			if (_eventAccSrvSSSForApplicationLoginsCannotFindTargetApplicationId1 == null)
			{
				_eventAccSrvSSSForApplicationLoginsCannotFindTargetApplicationId1 = new ULSEvent_ss(87101519u);
			}
			return _eventAccSrvSSSForApplicationLoginsCannotFindTargetApplicationId1;
		}
	}

	public static ULSEvent_ss eventAccSrvSSSForApplicationLoginsUnableToSetSSCredentials
	{
		get
		{
			if (_eventAccSrvSSSForApplicationLoginsUnableToSetSSCredentials == null)
			{
				_eventAccSrvSSSForApplicationLoginsUnableToSetSSCredentials = new ULSEvent_ss(87101520u);
			}
			return _eventAccSrvSSSForApplicationLoginsUnableToSetSSCredentials;
		}
	}

	public static ULSEvent_ss eventAccSrvSSSForApplicationLoginsCannotFindTargetApplicationId2
	{
		get
		{
			if (_eventAccSrvSSSForApplicationLoginsCannotFindTargetApplicationId2 == null)
			{
				_eventAccSrvSSSForApplicationLoginsCannotFindTargetApplicationId2 = new ULSEvent_ss(87101521u);
			}
			return _eventAccSrvSSSForApplicationLoginsCannotFindTargetApplicationId2;
		}
	}

	public static ULSEvent_ss eventAccSrvSSSForApplicationLoginsCannotFindSSCredentials
	{
		get
		{
			if (_eventAccSrvSSSForApplicationLoginsCannotFindSSCredentials == null)
			{
				_eventAccSrvSSSForApplicationLoginsCannotFindSSCredentials = new ULSEvent_ss(87101522u);
			}
			return _eventAccSrvSSSForApplicationLoginsCannotFindSSCredentials;
		}
	}

	public static ULSEvent_ss eventAccSrvSSSForApplicationLoginsUnableToGetSSCredentials
	{
		get
		{
			if (_eventAccSrvSSSForApplicationLoginsUnableToGetSSCredentials == null)
			{
				_eventAccSrvSSSForApplicationLoginsUnableToGetSSCredentials = new ULSEvent_ss(87101523u);
			}
			return _eventAccSrvSSSForApplicationLoginsUnableToGetSSCredentials;
		}
	}

	public static ULSEvent_ss eventAccSrvSSSForServerLoginsCannotFindTargetApplicationId1
	{
		get
		{
			if (_eventAccSrvSSSForServerLoginsCannotFindTargetApplicationId1 == null)
			{
				_eventAccSrvSSSForServerLoginsCannotFindTargetApplicationId1 = new ULSEvent_ss(87101524u);
			}
			return _eventAccSrvSSSForServerLoginsCannotFindTargetApplicationId1;
		}
	}

	public static ULSEvent_ss eventAccSrvSSSForServerLoginsUnableToSetSSCredentials
	{
		get
		{
			if (_eventAccSrvSSSForServerLoginsUnableToSetSSCredentials == null)
			{
				_eventAccSrvSSSForServerLoginsUnableToSetSSCredentials = new ULSEvent_ss(87101525u);
			}
			return _eventAccSrvSSSForServerLoginsUnableToSetSSCredentials;
		}
	}

	public static ULSEvent_ss eventAccSrvSSSForServerLoginsCannotFindTargetApplicationId2
	{
		get
		{
			if (_eventAccSrvSSSForServerLoginsCannotFindTargetApplicationId2 == null)
			{
				_eventAccSrvSSSForServerLoginsCannotFindTargetApplicationId2 = new ULSEvent_ss(87101526u);
			}
			return _eventAccSrvSSSForServerLoginsCannotFindTargetApplicationId2;
		}
	}

	public static ULSEvent_ss eventAccSrvSSSForServerLoginsCannotFindSSCredentials
	{
		get
		{
			if (_eventAccSrvSSSForServerLoginsCannotFindSSCredentials == null)
			{
				_eventAccSrvSSSForServerLoginsCannotFindSSCredentials = new ULSEvent_ss(87101527u);
			}
			return _eventAccSrvSSSForServerLoginsCannotFindSSCredentials;
		}
	}

	public static ULSEvent_ss eventAccSrvSSSForServerLoginsUnableToGetSSCredentials
	{
		get
		{
			if (_eventAccSrvSSSForServerLoginsUnableToGetSSCredentials == null)
			{
				_eventAccSrvSSSForServerLoginsUnableToGetSSCredentials = new ULSEvent_ss(87101528u);
			}
			return _eventAccSrvSSSForServerLoginsUnableToGetSSCredentials;
		}
	}

	public static ULSEvent_ss eventAccSrvSqlAzurePingFailed
	{
		get
		{
			if (_eventAccSrvSqlAzurePingFailed == null)
			{
				_eventAccSrvSqlAzurePingFailed = new ULSEvent_ss(87101529u);
			}
			return _eventAccSrvSqlAzurePingFailed;
		}
	}

	public static ULSEvent_sss eventAccSrvSqlAzurePingFailedWithException
	{
		get
		{
			if (_eventAccSrvSqlAzurePingFailedWithException == null)
			{
				_eventAccSrvSqlAzurePingFailedWithException = new ULSEvent_sss(87101530u);
			}
			return _eventAccSrvSqlAzurePingFailedWithException;
		}
	}

	public static ULSEvent_ss eventAccSrvSqlAzurePingCouldNotBePerformed
	{
		get
		{
			if (_eventAccSrvSqlAzurePingCouldNotBePerformed == null)
			{
				_eventAccSrvSqlAzurePingCouldNotBePerformed = new ULSEvent_ss(87101531u);
			}
			return _eventAccSrvSqlAzurePingCouldNotBePerformed;
		}
	}

	public static ULSEvent_ssss eventAccSrvSqlAzureContinuousCopyFailedToStart
	{
		get
		{
			if (_eventAccSrvSqlAzureContinuousCopyFailedToStart == null)
			{
				_eventAccSrvSqlAzureContinuousCopyFailedToStart = new ULSEvent_ssss(87101532u);
			}
			return _eventAccSrvSqlAzureContinuousCopyFailedToStart;
		}
	}

	public static ULSEvent_LLLLLL eventAccSrvSqlAzureGeoDRVerifierTimerFinished
	{
		get
		{
			if (_eventAccSrvSqlAzureGeoDRVerifierTimerFinished == null)
			{
				_eventAccSrvSqlAzureGeoDRVerifierTimerFinished = new ULSEvent_LLLLLL(87101533u);
			}
			return _eventAccSrvSqlAzureGeoDRVerifierTimerFinished;
		}
	}

	public static ULSEvent_ss eventAccSrvCannotConnectToSecureStore
	{
		get
		{
			if (_eventAccSrvCannotConnectToSecureStore == null)
			{
				_eventAccSrvCannotConnectToSecureStore = new ULSEvent_ss(87101534u);
			}
			return _eventAccSrvCannotConnectToSecureStore;
		}
	}

	public static ULSEvent_sss eventAccSrvSecureStoreOperationFailed
	{
		get
		{
			if (_eventAccSrvSecureStoreOperationFailed == null)
			{
				_eventAccSrvSecureStoreOperationFailed = new ULSEvent_sss(87101535u);
			}
			return _eventAccSrvSecureStoreOperationFailed;
		}
	}

	public static ULSEvent_sss eventAccSrvFailedToInsertAppForOffice
	{
		get
		{
			if (_eventAccSrvFailedToInsertAppForOffice == null)
			{
				_eventAccSrvFailedToInsertAppForOffice = new ULSEvent_sss(87101536u);
			}
			return _eventAccSrvFailedToInsertAppForOffice;
		}
	}

	public static ULSEvent_ssss eventAccSrvSqlAzureStartContinuousCopyException
	{
		get
		{
			if (_eventAccSrvSqlAzureStartContinuousCopyException == null)
			{
				_eventAccSrvSqlAzureStartContinuousCopyException = new ULSEvent_ssss(87101537u);
			}
			return _eventAccSrvSqlAzureStartContinuousCopyException;
		}
	}

	public static ULSEvent_ssss eventAccSrvSqlAzureResetContinuousCopyException
	{
		get
		{
			if (_eventAccSrvSqlAzureResetContinuousCopyException == null)
			{
				_eventAccSrvSqlAzureResetContinuousCopyException = new ULSEvent_ssss(87101538u);
			}
			return _eventAccSrvSqlAzureResetContinuousCopyException;
		}
	}

	public static ULSEvent_ss eventAccSrvFailedToRestoreAppDatabaseFromColdStorage
	{
		get
		{
			if (_eventAccSrvFailedToRestoreAppDatabaseFromColdStorage == null)
			{
				_eventAccSrvFailedToRestoreAppDatabaseFromColdStorage = new ULSEvent_ss(87101539u);
			}
			return _eventAccSrvFailedToRestoreAppDatabaseFromColdStorage;
		}
	}

	public static ULSEvent_ss eventAccSrvFailedToArchiveAppDatabaseToColdStorage
	{
		get
		{
			if (_eventAccSrvFailedToArchiveAppDatabaseToColdStorage == null)
			{
				_eventAccSrvFailedToArchiveAppDatabaseToColdStorage = new ULSEvent_ss(87101540u);
			}
			return _eventAccSrvFailedToArchiveAppDatabaseToColdStorage;
		}
	}

	public static ULSEvent_ eventAccSrvSqlAzureGeoDRVerifierTimerStarted
	{
		get
		{
			if (_eventAccSrvSqlAzureGeoDRVerifierTimerStarted == null)
			{
				_eventAccSrvSqlAzureGeoDRVerifierTimerStarted = new ULSEvent_(87101541u);
			}
			return _eventAccSrvSqlAzureGeoDRVerifierTimerStarted;
		}
	}

	public static ULSEvent_ssss eventAccSrvSqlAzureSyncPasswordException
	{
		get
		{
			if (_eventAccSrvSqlAzureSyncPasswordException == null)
			{
				_eventAccSrvSqlAzureSyncPasswordException = new ULSEvent_ssss(87101542u);
			}
			return _eventAccSrvSqlAzureSyncPasswordException;
		}
	}

	public static ULSEvent_Lss eventAccSrvSqlAzureGeoDRTimerJobContentDBException
	{
		get
		{
			if (_eventAccSrvSqlAzureGeoDRTimerJobContentDBException == null)
			{
				_eventAccSrvSqlAzureGeoDRTimerJobContentDBException = new ULSEvent_Lss(87101543u);
			}
			return _eventAccSrvSqlAzureGeoDRTimerJobContentDBException;
		}
	}

	public static ULSEvent_ss eventAccSrvSqlAzureGetDatabaseCopyStatusException
	{
		get
		{
			if (_eventAccSrvSqlAzureGetDatabaseCopyStatusException == null)
			{
				_eventAccSrvSqlAzureGetDatabaseCopyStatusException = new ULSEvent_ss(87101544u);
			}
			return _eventAccSrvSqlAzureGetDatabaseCopyStatusException;
		}
	}

	public static ULSEvent_Ls eventAccSrvSqlAzureGeoDRTimerJobReadDatabaseConfigurationException
	{
		get
		{
			if (_eventAccSrvSqlAzureGeoDRTimerJobReadDatabaseConfigurationException == null)
			{
				_eventAccSrvSqlAzureGeoDRTimerJobReadDatabaseConfigurationException = new ULSEvent_Ls(87101545u);
			}
			return _eventAccSrvSqlAzureGeoDRTimerJobReadDatabaseConfigurationException;
		}
	}

	public static ULSEvent_L eventAccSrvLbNoHealthyAdsServers
	{
		get
		{
			if (_eventAccSrvLbNoHealthyAdsServers == null)
			{
				_eventAccSrvLbNoHealthyAdsServers = new ULSEvent_L(87101546u);
			}
			return _eventAccSrvLbNoHealthyAdsServers;
		}
	}

	public static ULSEvent_LL eventAccSrvLbNotEnoughHealthyAdsServers
	{
		get
		{
			if (_eventAccSrvLbNotEnoughHealthyAdsServers == null)
			{
				_eventAccSrvLbNotEnoughHealthyAdsServers = new ULSEvent_LL(87101547u);
			}
			return _eventAccSrvLbNotEnoughHealthyAdsServers;
		}
	}

	public static ULSEvent_LLLs eventAccSrvSqlAzureCapacityLow
	{
		get
		{
			if (_eventAccSrvSqlAzureCapacityLow == null)
			{
				_eventAccSrvSqlAzureCapacityLow = new ULSEvent_LLLs(87101548u);
			}
			return _eventAccSrvSqlAzureCapacityLow;
		}
	}

	public static ULSEvent_s eventAccSrvSqlAzureCapacityAddFailed
	{
		get
		{
			if (_eventAccSrvSqlAzureCapacityAddFailed == null)
			{
				_eventAccSrvSqlAzureCapacityAddFailed = new ULSEvent_s(87101549u);
			}
			return _eventAccSrvSqlAzureCapacityAddFailed;
		}
	}

	public static ULSEvent_ssss eventAccSrvSQLAzureMissingDatabaseForApplication
	{
		get
		{
			if (_eventAccSrvSQLAzureMissingDatabaseForApplication == null)
			{
				_eventAccSrvSQLAzureMissingDatabaseForApplication = new ULSEvent_ssss(87101550u);
			}
			return _eventAccSrvSQLAzureMissingDatabaseForApplication;
		}
	}

	public static ULSEvent_ eventAccSrvLbNoAdsServersInConfigDb
	{
		get
		{
			if (_eventAccSrvLbNoAdsServersInConfigDb == null)
			{
				_eventAccSrvLbNoAdsServersInConfigDb = new ULSEvent_(87101551u);
			}
			return _eventAccSrvLbNoAdsServersInConfigDb;
		}
	}

	public static ULSEvent_L eventAccSrvLbNoAvailableAdsServers
	{
		get
		{
			if (_eventAccSrvLbNoAvailableAdsServers == null)
			{
				_eventAccSrvLbNoAvailableAdsServers = new ULSEvent_L(87101552u);
			}
			return _eventAccSrvLbNoAvailableAdsServers;
		}
	}

	public static ULSEvent_LL eventAccSrvLbNotEnoughAvailableAdsServers
	{
		get
		{
			if (_eventAccSrvLbNotEnoughAvailableAdsServers == null)
			{
				_eventAccSrvLbNotEnoughAvailableAdsServers = new ULSEvent_LL(87101553u);
			}
			return _eventAccSrvLbNotEnoughAvailableAdsServers;
		}
	}

	public static ULSEvent_ss eventAccSrvSqlAzurePingSucceeded
	{
		get
		{
			if (_eventAccSrvSqlAzurePingSucceeded == null)
			{
				_eventAccSrvSqlAzurePingSucceeded = new ULSEvent_ss(87101554u);
			}
			return _eventAccSrvSqlAzurePingSucceeded;
		}
	}

	public static ULSEvent_s eventAccSrvOrphanAppDetected
	{
		get
		{
			if (_eventAccSrvOrphanAppDetected == null)
			{
				_eventAccSrvOrphanAppDetected = new ULSEvent_s(87101555u);
			}
			return _eventAccSrvOrphanAppDetected;
		}
	}

	public static ULSEvent_ssss eventAccSrvAnalyzeInExcelFileGenerateIsSlow
	{
		get
		{
			if (_eventAccSrvAnalyzeInExcelFileGenerateIsSlow == null)
			{
				_eventAccSrvAnalyzeInExcelFileGenerateIsSlow = new ULSEvent_ssss(87101556u);
			}
			return _eventAccSrvAnalyzeInExcelFileGenerateIsSlow;
		}
	}

	public static ULSEvent_s eventAccSrvTestNotification
	{
		get
		{
			if (_eventAccSrvTestNotification == null)
			{
				_eventAccSrvTestNotification = new ULSEvent_s(87101557u);
			}
			return _eventAccSrvTestNotification;
		}
	}

	public static ULSEvent_ eventAccSrvOrphanAppDetectionUnsuccessful
	{
		get
		{
			if (_eventAccSrvOrphanAppDetectionUnsuccessful == null)
			{
				_eventAccSrvOrphanAppDetectionUnsuccessful = new ULSEvent_(87101558u);
			}
			return _eventAccSrvOrphanAppDetectionUnsuccessful;
		}
	}

	public static ULSEvent_ eventAccSrvRCChicagoBuildNumberNOTFound
	{
		get
		{
			if (_eventAccSrvRCChicagoBuildNumberNOTFound == null)
			{
				_eventAccSrvRCChicagoBuildNumberNOTFound = new ULSEvent_(87101559u);
			}
			return _eventAccSrvRCChicagoBuildNumberNOTFound;
		}
	}

	public static ULSEvent_ eventAccSrvFailedToAutohealRCChicagoBuildNumber
	{
		get
		{
			if (_eventAccSrvFailedToAutohealRCChicagoBuildNumber == null)
			{
				_eventAccSrvFailedToAutohealRCChicagoBuildNumber = new ULSEvent_(87101560u);
			}
			return _eventAccSrvFailedToAutohealRCChicagoBuildNumber;
		}
	}

	public static ULSEvent_ eventAccSrvRCChicagoBuildNumberFound
	{
		get
		{
			if (_eventAccSrvRCChicagoBuildNumberFound == null)
			{
				_eventAccSrvRCChicagoBuildNumberFound = new ULSEvent_(87101561u);
			}
			return _eventAccSrvRCChicagoBuildNumberFound;
		}
	}

	public static ULSEvent_sss eventAccSrv14ConfigDbAccessFailed_sss
	{
		get
		{
			if (_eventAccSrv14ConfigDbAccessFailed_sss == null)
			{
				_eventAccSrv14ConfigDbAccessFailed_sss = new ULSEvent_sss(80412672u);
			}
			return _eventAccSrv14ConfigDbAccessFailed_sss;
		}
	}

	public static ULSEvent_sssss eventAccSrv14ConfigDbPropertySet_sssss
	{
		get
		{
			if (_eventAccSrv14ConfigDbPropertySet_sssss == null)
			{
				_eventAccSrv14ConfigDbPropertySet_sssss = new ULSEvent_sssss(80412673u);
			}
			return _eventAccSrv14ConfigDbPropertySet_sssss;
		}
	}

	public static ULSEvent_ss eventAccSrv14UnexpectedError_ss
	{
		get
		{
			if (_eventAccSrv14UnexpectedError_ss == null)
			{
				_eventAccSrv14UnexpectedError_ss = new ULSEvent_ss(80412674u);
			}
			return _eventAccSrv14UnexpectedError_ss;
		}
	}

	public static ULSEvent_ss eventAccSrv14TemplateFileMissing_ss
	{
		get
		{
			if (_eventAccSrv14TemplateFileMissing_ss == null)
			{
				_eventAccSrv14TemplateFileMissing_ss = new ULSEvent_ss(80412675u);
			}
			return _eventAccSrv14TemplateFileMissing_ss;
		}
	}

	public static ULSEvent_ss eventAccSrv14InvalidTemplateFile_ss
	{
		get
		{
			if (_eventAccSrv14InvalidTemplateFile_ss == null)
			{
				_eventAccSrv14InvalidTemplateFile_ss = new ULSEvent_ss(80412676u);
			}
			return _eventAccSrv14InvalidTemplateFile_ss;
		}
	}

	public static ULSEvent_sss eventAccSrv14CannotAlterMSysASO_sss
	{
		get
		{
			if (_eventAccSrv14CannotAlterMSysASO_sss == null)
			{
				_eventAccSrv14CannotAlterMSysASO_sss = new ULSEvent_sss(80412677u);
			}
			return _eventAccSrv14CannotAlterMSysASO_sss;
		}
	}

	public static ULSEvent_sss eventAccSrv14CannotCreateSessionCache_sss
	{
		get
		{
			if (_eventAccSrv14CannotCreateSessionCache_sss == null)
			{
				_eventAccSrv14CannotCreateSessionCache_sss = new ULSEvent_sss(80412678u);
			}
			return _eventAccSrv14CannotCreateSessionCache_sss;
		}
	}

	public static ULSEvent_ss eventAccSrv14OutOfMemoryOnADS_ss
	{
		get
		{
			if (_eventAccSrv14OutOfMemoryOnADS_ss == null)
			{
				_eventAccSrv14OutOfMemoryOnADS_ss = new ULSEvent_ss(80412679u);
			}
			return _eventAccSrv14OutOfMemoryOnADS_ss;
		}
	}

	public static ULSEvent_L eventAccSrv14FailedToLoadCalcLibrary_u
	{
		get
		{
			if (_eventAccSrv14FailedToLoadCalcLibrary_u == null)
			{
				_eventAccSrv14FailedToLoadCalcLibrary_u = new ULSEvent_L(80412680u);
			}
			return _eventAccSrv14FailedToLoadCalcLibrary_u;
		}
	}

	public static ULSEvent_ss eventAccSrv14ApplicationCreationSucceeded_ss
	{
		get
		{
			if (_eventAccSrv14ApplicationCreationSucceeded_ss == null)
			{
				_eventAccSrv14ApplicationCreationSucceeded_ss = new ULSEvent_ss(80412681u);
			}
			return _eventAccSrv14ApplicationCreationSucceeded_ss;
		}
	}

	public static ULSEvent_sss eventAccSrv14ApplicationCreationFailed_sss
	{
		get
		{
			if (_eventAccSrv14ApplicationCreationFailed_sss == null)
			{
				_eventAccSrv14ApplicationCreationFailed_sss = new ULSEvent_sss(80412682u);
			}
			return _eventAccSrv14ApplicationCreationFailed_sss;
		}
	}

	public static ULSEvent_ss eventAccSrv14TemplateIOException_ss
	{
		get
		{
			if (_eventAccSrv14TemplateIOException_ss == null)
			{
				_eventAccSrv14TemplateIOException_ss = new ULSEvent_ss(80412683u);
			}
			return _eventAccSrv14TemplateIOException_ss;
		}
	}

	public static ULSEvent_ss eventAccSrv14QPInvalidExecutionState_ss
	{
		get
		{
			if (_eventAccSrv14QPInvalidExecutionState_ss == null)
			{
				_eventAccSrv14QPInvalidExecutionState_ss = new ULSEvent_ss(80412684u);
			}
			return _eventAccSrv14QPInvalidExecutionState_ss;
		}
	}

	public static ULSEvent_ss eventAccSrv14AdsInvalidOrTimedOutSession_ss
	{
		get
		{
			if (_eventAccSrv14AdsInvalidOrTimedOutSession_ss == null)
			{
				_eventAccSrv14AdsInvalidOrTimedOutSession_ss = new ULSEvent_ss(80412685u);
			}
			return _eventAccSrv14AdsInvalidOrTimedOutSession_ss;
		}
	}

	public static ULSEvent_ssss eventAccSrv14WfeWebException_ssss
	{
		get
		{
			if (_eventAccSrv14WfeWebException_ssss == null)
			{
				_eventAccSrv14WfeWebException_ssss = new ULSEvent_ssss(80412686u);
			}
			return _eventAccSrv14WfeWebException_ssss;
		}
	}

	public static ULSEvent_ssss eventAccSrv14WfeSoapException_ssss
	{
		get
		{
			if (_eventAccSrv14WfeSoapException_ssss == null)
			{
				_eventAccSrv14WfeSoapException_ssss = new ULSEvent_ssss(80412687u);
			}
			return _eventAccSrv14WfeSoapException_ssss;
		}
	}

	public static ULSEvent_ssss eventAccSrv14WfeUnableToReachAds_ssss
	{
		get
		{
			if (_eventAccSrv14WfeUnableToReachAds_ssss == null)
			{
				_eventAccSrv14WfeUnableToReachAds_ssss = new ULSEvent_ssss(80412688u);
			}
			return _eventAccSrv14WfeUnableToReachAds_ssss;
		}
	}

	public static ULSEvent_s eventAccSrv14WfeInvalidSessionID_s
	{
		get
		{
			if (_eventAccSrv14WfeInvalidSessionID_s == null)
			{
				_eventAccSrv14WfeInvalidSessionID_s = new ULSEvent_s(80412689u);
			}
			return _eventAccSrv14WfeInvalidSessionID_s;
		}
	}

	public static ULSEvent_sss eventAccSrv14WfeAdsNotAvailable_sss
	{
		get
		{
			if (_eventAccSrv14WfeAdsNotAvailable_sss == null)
			{
				_eventAccSrv14WfeAdsNotAvailable_sss = new ULSEvent_sss(80412690u);
			}
			return _eventAccSrv14WfeAdsNotAvailable_sss;
		}
	}

	public static ULSEvent_s eventAccSrv14WfeNoAdsAvailable_s
	{
		get
		{
			if (_eventAccSrv14WfeNoAdsAvailable_s == null)
			{
				_eventAccSrv14WfeNoAdsAvailable_s = new ULSEvent_s(80412691u);
			}
			return _eventAccSrv14WfeNoAdsAvailable_s;
		}
	}

	public static ULSEvent_ss eventAccSrv14WfeAdsAdded_ss
	{
		get
		{
			if (_eventAccSrv14WfeAdsAdded_ss == null)
			{
				_eventAccSrv14WfeAdsAdded_ss = new ULSEvent_ss(80412692u);
			}
			return _eventAccSrv14WfeAdsAdded_ss;
		}
	}

	public static ULSEvent_ss eventAccSrv14WfeAdsRemoved_ss
	{
		get
		{
			if (_eventAccSrv14WfeAdsRemoved_ss == null)
			{
				_eventAccSrv14WfeAdsRemoved_ss = new ULSEvent_ss(80412693u);
			}
			return _eventAccSrv14WfeAdsRemoved_ss;
		}
	}

	public static ULSEvent_ eventAccSrv14AdsUnableToObtainSPServiceOrInstances
	{
		get
		{
			if (_eventAccSrv14AdsUnableToObtainSPServiceOrInstances == null)
			{
				_eventAccSrv14AdsUnableToObtainSPServiceOrInstances = new ULSEvent_(80412694u);
			}
			return _eventAccSrv14AdsUnableToObtainSPServiceOrInstances;
		}
	}

	public static ULSEvent_ eventAccSrv14AdsUnableToObtainAccessWebServiceInstance
	{
		get
		{
			if (_eventAccSrv14AdsUnableToObtainAccessWebServiceInstance == null)
			{
				_eventAccSrv14AdsUnableToObtainAccessWebServiceInstance = new ULSEvent_(80412695u);
			}
			return _eventAccSrv14AdsUnableToObtainAccessWebServiceInstance;
		}
	}

	public static ULSEvent_s eventAccSrv14WfeNoAccessWebServiceApplicationInProxy_s
	{
		get
		{
			if (_eventAccSrv14WfeNoAccessWebServiceApplicationInProxy_s == null)
			{
				_eventAccSrv14WfeNoAccessWebServiceApplicationInProxy_s = new ULSEvent_s(80412696u);
			}
			return _eventAccSrv14WfeNoAccessWebServiceApplicationInProxy_s;
		}
	}

	public static ULSEvent_ eventAccSrv14WfeNoServiceContext
	{
		get
		{
			if (_eventAccSrv14WfeNoServiceContext == null)
			{
				_eventAccSrv14WfeNoServiceContext = new ULSEvent_(80412697u);
			}
			return _eventAccSrv14WfeNoServiceContext;
		}
	}

	public static ULSEvent_ eventAccSrv14WfeNoDefaultAccessWebServiceApplicationProxy
	{
		get
		{
			if (_eventAccSrv14WfeNoDefaultAccessWebServiceApplicationProxy == null)
			{
				_eventAccSrv14WfeNoDefaultAccessWebServiceApplicationProxy = new ULSEvent_(80412698u);
			}
			return _eventAccSrv14WfeNoDefaultAccessWebServiceApplicationProxy;
		}
	}

	public static ULSEvent_s eventAccSrv14WfeAccessWebServiceApplicationNotOnline_s
	{
		get
		{
			if (_eventAccSrv14WfeAccessWebServiceApplicationNotOnline_s == null)
			{
				_eventAccSrv14WfeAccessWebServiceApplicationNotOnline_s = new ULSEvent_s(80412699u);
			}
			return _eventAccSrv14WfeAccessWebServiceApplicationNotOnline_s;
		}
	}

	public static ULSEvent_s eventAccSrv14SessionMemoryExceeded_s
	{
		get
		{
			if (_eventAccSrv14SessionMemoryExceeded_s == null)
			{
				_eventAccSrv14SessionMemoryExceeded_s = new ULSEvent_s(80412700u);
			}
			return _eventAccSrv14SessionMemoryExceeded_s;
		}
	}

	public static ULSEvent_ssss eventAccSrv14UnauthorizedAttemptToAccessSession_ssss
	{
		get
		{
			if (_eventAccSrv14UnauthorizedAttemptToAccessSession_ssss == null)
			{
				_eventAccSrv14UnauthorizedAttemptToAccessSession_ssss = new ULSEvent_ssss(80412701u);
			}
			return _eventAccSrv14UnauthorizedAttemptToAccessSession_ssss;
		}
	}

	public static ULSEvent_s eventAccSrv14WorkbookRefreshLockFailed_s
	{
		get
		{
			if (_eventAccSrv14WorkbookRefreshLockFailed_s == null)
			{
				_eventAccSrv14WorkbookRefreshLockFailed_s = new ULSEvent_s(80412702u);
			}
			return _eventAccSrv14WorkbookRefreshLockFailed_s;
		}
	}

	public static ULSEvent_sss eventAccSrv14WorkbookLoadFailed_sss
	{
		get
		{
			if (_eventAccSrv14WorkbookLoadFailed_sss == null)
			{
				_eventAccSrv14WorkbookLoadFailed_sss = new ULSEvent_sss(80412703u);
			}
			return _eventAccSrv14WorkbookLoadFailed_sss;
		}
	}

	public static ULSEvent_ss eventAccSrv14MaxPrivateBytesExceeded_ss
	{
		get
		{
			if (_eventAccSrv14MaxPrivateBytesExceeded_ss == null)
			{
				_eventAccSrv14MaxPrivateBytesExceeded_ss = new ULSEvent_ss(80412704u);
			}
			return _eventAccSrv14MaxPrivateBytesExceeded_ss;
		}
	}

	public static ULSEvent_ss eventAccSrv14MemoryAllocationFailed_ss
	{
		get
		{
			if (_eventAccSrv14MemoryAllocationFailed_ss == null)
			{
				_eventAccSrv14MemoryAllocationFailed_ss = new ULSEvent_ss(80412705u);
			}
			return _eventAccSrv14MemoryAllocationFailed_ss;
		}
	}

	public static ULSEvent_s eventAccSrv14WfeUnableToDelegate_s
	{
		get
		{
			if (_eventAccSrv14WfeUnableToDelegate_s == null)
			{
				_eventAccSrv14WfeUnableToDelegate_s = new ULSEvent_s(80412706u);
			}
			return _eventAccSrv14WfeUnableToDelegate_s;
		}
	}

	public static ULSEvent_ssss eventAccSrv14ConfigDbListEntryAdded_ssss
	{
		get
		{
			if (_eventAccSrv14ConfigDbListEntryAdded_ssss == null)
			{
				_eventAccSrv14ConfigDbListEntryAdded_ssss = new ULSEvent_ssss(80412707u);
			}
			return _eventAccSrv14ConfigDbListEntryAdded_ssss;
		}
	}

	public static ULSEvent_ssssss eventAccSrv14ConfigDbListEntryAdded_ssssss
	{
		get
		{
			if (_eventAccSrv14ConfigDbListEntryAdded_ssssss == null)
			{
				_eventAccSrv14ConfigDbListEntryAdded_ssssss = new ULSEvent_ssssss(80412708u);
			}
			return _eventAccSrv14ConfigDbListEntryAdded_ssssss;
		}
	}

	public static ULSEvent_ssss eventAccSrv14ConfigDbListEntryModified_ssss
	{
		get
		{
			if (_eventAccSrv14ConfigDbListEntryModified_ssss == null)
			{
				_eventAccSrv14ConfigDbListEntryModified_ssss = new ULSEvent_ssss(80412709u);
			}
			return _eventAccSrv14ConfigDbListEntryModified_ssss;
		}
	}

	public static ULSEvent_ssssss eventAccSrv14ConfigDbListEntryModified_ssssss
	{
		get
		{
			if (_eventAccSrv14ConfigDbListEntryModified_ssssss == null)
			{
				_eventAccSrv14ConfigDbListEntryModified_ssssss = new ULSEvent_ssssss(80412710u);
			}
			return _eventAccSrv14ConfigDbListEntryModified_ssssss;
		}
	}

	public static ULSEvent_ssss eventAccSrv14ConfigDbListEntryRemoved_ssss
	{
		get
		{
			if (_eventAccSrv14ConfigDbListEntryRemoved_ssss == null)
			{
				_eventAccSrv14ConfigDbListEntryRemoved_ssss = new ULSEvent_ssss(80412711u);
			}
			return _eventAccSrv14ConfigDbListEntryRemoved_ssss;
		}
	}

	public static ULSEvent_ssssss eventAccSrv14ConfigDbListEntryRemoved_ssssss
	{
		get
		{
			if (_eventAccSrv14ConfigDbListEntryRemoved_ssssss == null)
			{
				_eventAccSrv14ConfigDbListEntryRemoved_ssssss = new ULSEvent_ssssss(80412712u);
			}
			return _eventAccSrv14ConfigDbListEntryRemoved_ssssss;
		}
	}

	public static ULSEvent_s eventAccSrv14ProcessIdentityCantRetrieveFile_s
	{
		get
		{
			if (_eventAccSrv14ProcessIdentityCantRetrieveFile_s == null)
			{
				_eventAccSrv14ProcessIdentityCantRetrieveFile_s = new ULSEvent_s(80412713u);
			}
			return _eventAccSrv14ProcessIdentityCantRetrieveFile_s;
		}
	}

	public static ULSEvent_ eventAccSrv14WfeLocalAdsNotRunning
	{
		get
		{
			if (_eventAccSrv14WfeLocalAdsNotRunning == null)
			{
				_eventAccSrv14WfeLocalAdsNotRunning = new ULSEvent_(80412714u);
			}
			return _eventAccSrv14WfeLocalAdsNotRunning;
		}
	}

	public static ULSEvent_s eventAccSrv14WfeInternalError_s
	{
		get
		{
			if (_eventAccSrv14WfeInternalError_s == null)
			{
				_eventAccSrv14WfeInternalError_s = new ULSEvent_s(80412715u);
			}
			return _eventAccSrv14WfeInternalError_s;
		}
	}

	public static ULSEvent_s eventAccSrv14EncryptionTooLowWfe_s
	{
		get
		{
			if (_eventAccSrv14EncryptionTooLowWfe_s == null)
			{
				_eventAccSrv14EncryptionTooLowWfe_s = new ULSEvent_s(80412716u);
			}
			return _eventAccSrv14EncryptionTooLowWfe_s;
		}
	}

	public static ULSEvent_sss eventAccSrv14WfeInternalErrorWithException_sss
	{
		get
		{
			if (_eventAccSrv14WfeInternalErrorWithException_sss == null)
			{
				_eventAccSrv14WfeInternalErrorWithException_sss = new ULSEvent_sss(80412717u);
			}
			return _eventAccSrv14WfeInternalErrorWithException_sss;
		}
	}

	public static ULSEvent_ssss eventAccSrv14UnsupportedDataCulture_ssss
	{
		get
		{
			if (_eventAccSrv14UnsupportedDataCulture_ssss == null)
			{
				_eventAccSrv14UnsupportedDataCulture_ssss = new ULSEvent_ssss(80412718u);
			}
			return _eventAccSrv14UnsupportedDataCulture_ssss;
		}
	}

	public static ULSEvent_ssss eventAccSrv14UnsupportedUICulture_ssss
	{
		get
		{
			if (_eventAccSrv14UnsupportedUICulture_ssss == null)
			{
				_eventAccSrv14UnsupportedUICulture_ssss = new ULSEvent_ssss(80412719u);
			}
			return _eventAccSrv14UnsupportedUICulture_ssss;
		}
	}

	public static ULSEvent_s eventAccSrv14PartiallySupportedDataCulture_s
	{
		get
		{
			if (_eventAccSrv14PartiallySupportedDataCulture_s == null)
			{
				_eventAccSrv14PartiallySupportedDataCulture_s = new ULSEvent_s(80412720u);
			}
			return _eventAccSrv14PartiallySupportedDataCulture_s;
		}
	}

	public static ULSEvent_ssss eventAccSrv14FailedToLoadWorkbook_WorkbookTooLarge_ssss
	{
		get
		{
			if (_eventAccSrv14FailedToLoadWorkbook_WorkbookTooLarge_ssss == null)
			{
				_eventAccSrv14FailedToLoadWorkbook_WorkbookTooLarge_ssss = new ULSEvent_ssss(80412721u);
			}
			return _eventAccSrv14FailedToLoadWorkbook_WorkbookTooLarge_ssss;
		}
	}

	public static ULSEvent_ssss eventAccSrv14FailedToLoadWorkbook_WorkbookCacheFull_ssss
	{
		get
		{
			if (_eventAccSrv14FailedToLoadWorkbook_WorkbookCacheFull_ssss == null)
			{
				_eventAccSrv14FailedToLoadWorkbook_WorkbookCacheFull_ssss = new ULSEvent_ssss(80412722u);
			}
			return _eventAccSrv14FailedToLoadWorkbook_WorkbookCacheFull_ssss;
		}
	}

	public static ULSEvent_sss eventAccSrv14FailedToLoadWorkbook_DiskFull_sss
	{
		get
		{
			if (_eventAccSrv14FailedToLoadWorkbook_DiskFull_sss == null)
			{
				_eventAccSrv14FailedToLoadWorkbook_DiskFull_sss = new ULSEvent_sss(80412723u);
			}
			return _eventAccSrv14FailedToLoadWorkbook_DiskFull_sss;
		}
	}

	public static ULSEvent_sss eventAccSrv14FailedToLoadWorkbook_LocationNotTrusted_sss
	{
		get
		{
			if (_eventAccSrv14FailedToLoadWorkbook_LocationNotTrusted_sss == null)
			{
				_eventAccSrv14FailedToLoadWorkbook_LocationNotTrusted_sss = new ULSEvent_sss(80412724u);
			}
			return _eventAccSrv14FailedToLoadWorkbook_LocationNotTrusted_sss;
		}
	}

	public static ULSEvent_sss eventAccSrv14FailedToLoadWorkbook_AccessDenied_sss
	{
		get
		{
			if (_eventAccSrv14FailedToLoadWorkbook_AccessDenied_sss == null)
			{
				_eventAccSrv14FailedToLoadWorkbook_AccessDenied_sss = new ULSEvent_sss(80412725u);
			}
			return _eventAccSrv14FailedToLoadWorkbook_AccessDenied_sss;
		}
	}

	public static ULSEvent_sss eventAccSrv14FailedToLoadWorkbook_WorkbookLockedRead_sss
	{
		get
		{
			if (_eventAccSrv14FailedToLoadWorkbook_WorkbookLockedRead_sss == null)
			{
				_eventAccSrv14FailedToLoadWorkbook_WorkbookLockedRead_sss = new ULSEvent_sss(80412726u);
			}
			return _eventAccSrv14FailedToLoadWorkbook_WorkbookLockedRead_sss;
		}
	}

	public static ULSEvent_sss eventAccSrv14FailedToLoadWorkbook_PathNotFound_sss
	{
		get
		{
			if (_eventAccSrv14FailedToLoadWorkbook_PathNotFound_sss == null)
			{
				_eventAccSrv14FailedToLoadWorkbook_PathNotFound_sss = new ULSEvent_sss(80412727u);
			}
			return _eventAccSrv14FailedToLoadWorkbook_PathNotFound_sss;
		}
	}

	public static ULSEvent_sss eventAccSrv14FailedToLoadWorkbook_WorkbookCorrupt_sss
	{
		get
		{
			if (_eventAccSrv14FailedToLoadWorkbook_WorkbookCorrupt_sss == null)
			{
				_eventAccSrv14FailedToLoadWorkbook_WorkbookCorrupt_sss = new ULSEvent_sss(80412728u);
			}
			return _eventAccSrv14FailedToLoadWorkbook_WorkbookCorrupt_sss;
		}
	}

	public static ULSEvent_ssss eventAccSrv14FailedToLoadWorkbook_Generic_ssss
	{
		get
		{
			if (_eventAccSrv14FailedToLoadWorkbook_Generic_ssss == null)
			{
				_eventAccSrv14FailedToLoadWorkbook_Generic_ssss = new ULSEvent_ssss(80412729u);
			}
			return _eventAccSrv14FailedToLoadWorkbook_Generic_ssss;
		}
	}

	public static ULSEvent_ssss eventAccSrv14FailedToLoadWorkbook_WorkbookNotSupported_ssss
	{
		get
		{
			if (_eventAccSrv14FailedToLoadWorkbook_WorkbookNotSupported_ssss == null)
			{
				_eventAccSrv14FailedToLoadWorkbook_WorkbookNotSupported_ssss = new ULSEvent_ssss(80412730u);
			}
			return _eventAccSrv14FailedToLoadWorkbook_WorkbookNotSupported_ssss;
		}
	}

	public static ULSEvent_sss eventAccSrv14FailedToLoadWorkbook_WorkbookInternalLimit_sss
	{
		get
		{
			if (_eventAccSrv14FailedToLoadWorkbook_WorkbookInternalLimit_sss == null)
			{
				_eventAccSrv14FailedToLoadWorkbook_WorkbookInternalLimit_sss = new ULSEvent_sss(80412731u);
			}
			return _eventAccSrv14FailedToLoadWorkbook_WorkbookInternalLimit_sss;
		}
	}

	public static ULSEvent_ss eventAccSrv14IRMedWorkbook_ss
	{
		get
		{
			if (_eventAccSrv14IRMedWorkbook_ss == null)
			{
				_eventAccSrv14IRMedWorkbook_ss = new ULSEvent_ss(80412732u);
			}
			return _eventAccSrv14IRMedWorkbook_ss;
		}
	}

	public static ULSEvent_ss eventAccSrv14UserExitedEditSession_ss
	{
		get
		{
			if (_eventAccSrv14UserExitedEditSession_ss == null)
			{
				_eventAccSrv14UserExitedEditSession_ss = new ULSEvent_ss(80412733u);
			}
			return _eventAccSrv14UserExitedEditSession_ss;
		}
	}

	public static ULSEvent_ eventAccSrv14ServiceStarting
	{
		get
		{
			if (_eventAccSrv14ServiceStarting == null)
			{
				_eventAccSrv14ServiceStarting = new ULSEvent_(80412734u);
			}
			return _eventAccSrv14ServiceStarting;
		}
	}

	public static ULSEvent_ eventAccSrv14ServiceStopped
	{
		get
		{
			if (_eventAccSrv14ServiceStopped == null)
			{
				_eventAccSrv14ServiceStopped = new ULSEvent_(80412735u);
			}
			return _eventAccSrv14ServiceStopped;
		}
	}

	public static ULSEvent_s eventAccSrv14AccessDeniedToNonDomainAccount_s
	{
		get
		{
			if (_eventAccSrv14AccessDeniedToNonDomainAccount_s == null)
			{
				_eventAccSrv14AccessDeniedToNonDomainAccount_s = new ULSEvent_s(80412736u);
			}
			return _eventAccSrv14AccessDeniedToNonDomainAccount_s;
		}
	}

	public static ULSEvent_ss eventAccSrv14EncryptionTooLowEcs_ss
	{
		get
		{
			if (_eventAccSrv14EncryptionTooLowEcs_ss == null)
			{
				_eventAccSrv14EncryptionTooLowEcs_ss = new ULSEvent_ss(80412737u);
			}
			return _eventAccSrv14EncryptionTooLowEcs_ss;
		}
	}

	public static ULSEvent_sss eventAccSrv14TemplateFileMissing_sss
	{
		get
		{
			if (_eventAccSrv14TemplateFileMissing_sss == null)
			{
				_eventAccSrv14TemplateFileMissing_sss = new ULSEvent_sss(80412738u);
			}
			return _eventAccSrv14TemplateFileMissing_sss;
		}
	}

	public static ULSEvent_ssssss eventAccSrv14TemplateFileLocaleNotFound_ssssss
	{
		get
		{
			if (_eventAccSrv14TemplateFileLocaleNotFound_ssssss == null)
			{
				_eventAccSrv14TemplateFileLocaleNotFound_ssssss = new ULSEvent_ssssss(80412739u);
			}
			return _eventAccSrv14TemplateFileLocaleNotFound_ssssss;
		}
	}

	public static ULSEvent_s eventAccSrv14CompilationStatusMissingFromMSysAso
	{
		get
		{
			if (_eventAccSrv14CompilationStatusMissingFromMSysAso == null)
			{
				_eventAccSrv14CompilationStatusMissingFromMSysAso = new ULSEvent_s(80412740u);
			}
			return _eventAccSrv14CompilationStatusMissingFromMSysAso;
		}
	}

	public static ULSEvent_s eventCmsSpecificXmlFileNotFound_s
	{
		get
		{
			if (_eventCmsSpecificXmlFileNotFound_s == null)
			{
				_eventCmsSpecificXmlFileNotFound_s = new ULSEvent_s(1150976u);
			}
			return _eventCmsSpecificXmlFileNotFound_s;
		}
	}

	public static ULSEvent_s eventCmsCDJobFailed_s
	{
		get
		{
			if (_eventCmsCDJobFailed_s == null)
			{
				_eventCmsCDJobFailed_s = new ULSEvent_s(1150977u);
			}
			return _eventCmsCDJobFailed_s;
		}
	}

	public static ULSEvent_ss eventCmsCDDeleteTempFilesFailed_ss
	{
		get
		{
			if (_eventCmsCDDeleteTempFilesFailed_ss == null)
			{
				_eventCmsCDDeleteTempFilesFailed_ss = new ULSEvent_ss(1150978u);
			}
			return _eventCmsCDDeleteTempFilesFailed_ss;
		}
	}

	public static ULSEvent_ss eventCmsCDDeleteQuickDeployItemFailed_ss
	{
		get
		{
			if (_eventCmsCDDeleteQuickDeployItemFailed_ss == null)
			{
				_eventCmsCDDeleteQuickDeployItemFailed_ss = new ULSEvent_ss(1150979u);
			}
			return _eventCmsCDDeleteQuickDeployItemFailed_ss;
		}
	}

	public static ULSEvent_ss eventCmsCDDeleteTimerJobFailed_ss
	{
		get
		{
			if (_eventCmsCDDeleteTimerJobFailed_ss == null)
			{
				_eventCmsCDDeleteTimerJobFailed_ss = new ULSEvent_ss(1150980u);
			}
			return _eventCmsCDDeleteTimerJobFailed_ss;
		}
	}

	public static ULSEvent_ss eventCmsCDDeleteReportFailed_ss
	{
		get
		{
			if (_eventCmsCDDeleteReportFailed_ss == null)
			{
				_eventCmsCDDeleteReportFailed_ss = new ULSEvent_ss(1150981u);
			}
			return _eventCmsCDDeleteReportFailed_ss;
		}
	}

	public static ULSEvent_ss eventCmsCDDeleteJobFailed_ss
	{
		get
		{
			if (_eventCmsCDDeleteJobFailed_ss == null)
			{
				_eventCmsCDDeleteJobFailed_ss = new ULSEvent_ss(1150982u);
			}
			return _eventCmsCDDeleteJobFailed_ss;
		}
	}

	public static ULSEvent_ss eventCmsCDDeleteCredFailed_ss
	{
		get
		{
			if (_eventCmsCDDeleteCredFailed_ss == null)
			{
				_eventCmsCDDeleteCredFailed_ss = new ULSEvent_ss(1150983u);
			}
			return _eventCmsCDDeleteCredFailed_ss;
		}
	}

	public static ULSEvent_ss eventCmsProvisionError_ss
	{
		get
		{
			if (_eventCmsProvisionError_ss == null)
			{
				_eventCmsProvisionError_ss = new ULSEvent_ss(1150984u);
			}
			return _eventCmsProvisionError_ss;
		}
	}

	public static ULSEvent_sss eventCmsRcaSendCompletionEmailFailed_sss
	{
		get
		{
			if (_eventCmsRcaSendCompletionEmailFailed_sss == null)
			{
				_eventCmsRcaSendCompletionEmailFailed_sss = new ULSEvent_sss(1150985u);
			}
			return _eventCmsRcaSendCompletionEmailFailed_sss;
		}
	}

	public static ULSEvent_s eventCmsRcaExceptionWhileInjecting_s
	{
		get
		{
			if (_eventCmsRcaExceptionWhileInjecting_s == null)
			{
				_eventCmsRcaExceptionWhileInjecting_s = new ULSEvent_s(1150986u);
			}
			return _eventCmsRcaExceptionWhileInjecting_s;
		}
	}

	public static ULSEvent_s eventCmsRcaDlcError_s
	{
		get
		{
			if (_eventCmsRcaDlcError_s == null)
			{
				_eventCmsRcaDlcError_s = new ULSEvent_s(1150987u);
			}
			return _eventCmsRcaDlcError_s;
		}
	}

	public static ULSEvent_ eventCmsRcaSyncConversionFailedForLackOfLaunchers
	{
		get
		{
			if (_eventCmsRcaSyncConversionFailedForLackOfLaunchers == null)
			{
				_eventCmsRcaSyncConversionFailedForLackOfLaunchers = new ULSEvent_(1150988u);
			}
			return _eventCmsRcaSyncConversionFailedForLackOfLaunchers;
		}
	}

	public static ULSEvent_ss eventCmsRcaCannotSetRcaPropertiesOnSourceDocument_ss
	{
		get
		{
			if (_eventCmsRcaCannotSetRcaPropertiesOnSourceDocument_ss == null)
			{
				_eventCmsRcaCannotSetRcaPropertiesOnSourceDocument_ss = new ULSEvent_ss(1150989u);
			}
			return _eventCmsRcaCannotSetRcaPropertiesOnSourceDocument_ss;
		}
	}

	public static ULSEvent_ss eventCmsRcaFieldNotFoundInLayout_ss
	{
		get
		{
			if (_eventCmsRcaFieldNotFoundInLayout_ss == null)
			{
				_eventCmsRcaFieldNotFoundInLayout_ss = new ULSEvent_ss(1150990u);
			}
			return _eventCmsRcaFieldNotFoundInLayout_ss;
		}
	}

	public static ULSEvent_s eventCmsRcaLayoutNotFound_s
	{
		get
		{
			if (_eventCmsRcaLayoutNotFound_s == null)
			{
				_eventCmsRcaLayoutNotFound_s = new ULSEvent_s(1150991u);
			}
			return _eventCmsRcaLayoutNotFound_s;
		}
	}

	public static ULSEvent_ss eventCmsRcaUpdatePageCheckoutFailed_ss
	{
		get
		{
			if (_eventCmsRcaUpdatePageCheckoutFailed_ss == null)
			{
				_eventCmsRcaUpdatePageCheckoutFailed_ss = new ULSEvent_ss(1150992u);
			}
			return _eventCmsRcaUpdatePageCheckoutFailed_ss;
		}
	}

	public static ULSEvent_ss eventCmsRcaUpdatePageCheckinFailed_ss
	{
		get
		{
			if (_eventCmsRcaUpdatePageCheckinFailed_ss == null)
			{
				_eventCmsRcaUpdatePageCheckinFailed_ss = new ULSEvent_ss(1150993u);
			}
			return _eventCmsRcaUpdatePageCheckinFailed_ss;
		}
	}

	public static ULSEvent_ss eventCmsRcaConversionWarnings_ss
	{
		get
		{
			if (_eventCmsRcaConversionWarnings_ss == null)
			{
				_eventCmsRcaConversionWarnings_ss = new ULSEvent_ss(1150994u);
			}
			return _eventCmsRcaConversionWarnings_ss;
		}
	}

	public static ULSEvent_sss eventCmsRcaErrorAddingPage_sss
	{
		get
		{
			if (_eventCmsRcaErrorAddingPage_sss == null)
			{
				_eventCmsRcaErrorAddingPage_sss = new ULSEvent_sss(1150995u);
			}
			return _eventCmsRcaErrorAddingPage_sss;
		}
	}

	public static ULSEvent_ss eventCmsBlobCacheInvalidRegEx_ss
	{
		get
		{
			if (_eventCmsBlobCacheInvalidRegEx_ss == null)
			{
				_eventCmsBlobCacheInvalidRegEx_ss = new ULSEvent_ss(1150996u);
			}
			return _eventCmsBlobCacheInvalidRegEx_ss;
		}
	}

	public static ULSEvent_s eventCmsBlobCacheCantDeserializeMetadata_s
	{
		get
		{
			if (_eventCmsBlobCacheCantDeserializeMetadata_s == null)
			{
				_eventCmsBlobCacheCantDeserializeMetadata_s = new ULSEvent_s(1150997u);
			}
			return _eventCmsBlobCacheCantDeserializeMetadata_s;
		}
	}

	public static ULSEvent_s eventCmsBlobCacheCantDeserializeChangeToken_s
	{
		get
		{
			if (_eventCmsBlobCacheCantDeserializeChangeToken_s == null)
			{
				_eventCmsBlobCacheCantDeserializeChangeToken_s = new ULSEvent_s(1150998u);
			}
			return _eventCmsBlobCacheCantDeserializeChangeToken_s;
		}
	}

	public static ULSEvent_ eventCmsBlobCacheCantDeserializeChangeToken
	{
		get
		{
			if (_eventCmsBlobCacheCantDeserializeChangeToken == null)
			{
				_eventCmsBlobCacheCantDeserializeChangeToken = new ULSEvent_(1150999u);
			}
			return _eventCmsBlobCacheCantDeserializeChangeToken;
		}
	}

	public static ULSEvent_s eventCmsBlobCacheFlushingCache_s
	{
		get
		{
			if (_eventCmsBlobCacheFlushingCache_s == null)
			{
				_eventCmsBlobCacheFlushingCache_s = new ULSEvent_s(1151000u);
			}
			return _eventCmsBlobCacheFlushingCache_s;
		}
	}

	public static ULSEvent_s eventCmsBlobCacheTrimmingCache_s
	{
		get
		{
			if (_eventCmsBlobCacheTrimmingCache_s == null)
			{
				_eventCmsBlobCacheTrimmingCache_s = new ULSEvent_s(1151001u);
			}
			return _eventCmsBlobCacheTrimmingCache_s;
		}
	}

	public static ULSEvent_s eventCmsHtmlEditorCouldNotProcessHtml_s
	{
		get
		{
			if (_eventCmsHtmlEditorCouldNotProcessHtml_s == null)
			{
				_eventCmsHtmlEditorCouldNotProcessHtml_s = new ULSEvent_s(1151002u);
			}
			return _eventCmsHtmlEditorCouldNotProcessHtml_s;
		}
	}

	public static ULSEvent_sss eventCmsHtmlEditorCouldNotLoadOsafe_sss
	{
		get
		{
			if (_eventCmsHtmlEditorCouldNotLoadOsafe_sss == null)
			{
				_eventCmsHtmlEditorCouldNotLoadOsafe_sss = new ULSEvent_sss(1151003u);
			}
			return _eventCmsHtmlEditorCouldNotLoadOsafe_sss;
		}
	}

	public static ULSEvent_ssss eventCmsSpellCheckerCouldNotLoadObject_ssss
	{
		get
		{
			if (_eventCmsSpellCheckerCouldNotLoadObject_ssss == null)
			{
				_eventCmsSpellCheckerCouldNotLoadObject_ssss = new ULSEvent_ssss(1151004u);
			}
			return _eventCmsSpellCheckerCouldNotLoadObject_ssss;
		}
	}

	public static ULSEvent_s eventCmsToCRootElementNotFound_s
	{
		get
		{
			if (_eventCmsToCRootElementNotFound_s == null)
			{
				_eventCmsToCRootElementNotFound_s = new ULSEvent_s(1151005u);
			}
			return _eventCmsToCRootElementNotFound_s;
		}
	}

	public static ULSEvent_ eventCmsToCLevelElementDataNull
	{
		get
		{
			if (_eventCmsToCLevelElementDataNull == null)
			{
				_eventCmsToCLevelElementDataNull = new ULSEvent_(1151006u);
			}
			return _eventCmsToCLevelElementDataNull;
		}
	}

	public static ULSEvent_ eventCmsToCLevelSiteMapNodeNull
	{
		get
		{
			if (_eventCmsToCLevelSiteMapNodeNull == null)
			{
				_eventCmsToCLevelSiteMapNodeNull = new ULSEvent_(1151007u);
			}
			return _eventCmsToCLevelSiteMapNodeNull;
		}
	}

	public static ULSEvent_ eventCmsToCRootLevelElementDataNull
	{
		get
		{
			if (_eventCmsToCRootLevelElementDataNull == null)
			{
				_eventCmsToCRootLevelElementDataNull = new ULSEvent_(1151008u);
			}
			return _eventCmsToCRootLevelElementDataNull;
		}
	}

	public static ULSEvent_ eventCmsToCRootSiteMapNodeNull
	{
		get
		{
			if (_eventCmsToCRootSiteMapNodeNull == null)
			{
				_eventCmsToCRootSiteMapNodeNull = new ULSEvent_(1151009u);
			}
			return _eventCmsToCRootSiteMapNodeNull;
		}
	}

	public static ULSEvent_ss eventCmsCDRemoteConnectionFailed_ss
	{
		get
		{
			if (_eventCmsCDRemoteConnectionFailed_ss == null)
			{
				_eventCmsCDRemoteConnectionFailed_ss = new ULSEvent_ss(1151010u);
			}
			return _eventCmsCDRemoteConnectionFailed_ss;
		}
	}

	public static ULSEvent_ss eventCmsCDTransferFailed_s
	{
		get
		{
			if (_eventCmsCDTransferFailed_s == null)
			{
				_eventCmsCDTransferFailed_s = new ULSEvent_ss(1151011u);
			}
			return _eventCmsCDTransferFailed_s;
		}
	}

	public static ULSEvent_ss eventCmsCDImportFailed_ss
	{
		get
		{
			if (_eventCmsCDImportFailed_ss == null)
			{
				_eventCmsCDImportFailed_ss = new ULSEvent_ss(1151012u);
			}
			return _eventCmsCDImportFailed_ss;
		}
	}

	public static ULSEvent_ss eventCmsCDExportFailed_ss
	{
		get
		{
			if (_eventCmsCDExportFailed_ss == null)
			{
				_eventCmsCDExportFailed_ss = new ULSEvent_ss(1151013u);
			}
			return _eventCmsCDExportFailed_ss;
		}
	}

	public static ULSEvent_s eventCmsBlobCacheError_s
	{
		get
		{
			if (_eventCmsBlobCacheError_s == null)
			{
				_eventCmsBlobCacheError_s = new ULSEvent_s(1151014u);
			}
			return _eventCmsBlobCacheError_s;
		}
	}

	public static ULSEvent_s eventCmsSchedulingApprovalFailedUnexpectedly_s
	{
		get
		{
			if (_eventCmsSchedulingApprovalFailedUnexpectedly_s == null)
			{
				_eventCmsSchedulingApprovalFailedUnexpectedly_s = new ULSEvent_s(1151015u);
			}
			return _eventCmsSchedulingApprovalFailedUnexpectedly_s;
		}
	}

	public static ULSEvent_s eventCmsSchedulingApprovalSkippedBadStartDate_s
	{
		get
		{
			if (_eventCmsSchedulingApprovalSkippedBadStartDate_s == null)
			{
				_eventCmsSchedulingApprovalSkippedBadStartDate_s = new ULSEvent_s(1151016u);
			}
			return _eventCmsSchedulingApprovalSkippedBadStartDate_s;
		}
	}

	public static ULSEvent_s eventCmsSchedulingApprovalSkippedHistoricalEndDate_s
	{
		get
		{
			if (_eventCmsSchedulingApprovalSkippedHistoricalEndDate_s == null)
			{
				_eventCmsSchedulingApprovalSkippedHistoricalEndDate_s = new ULSEvent_s(1151017u);
			}
			return _eventCmsSchedulingApprovalSkippedHistoricalEndDate_s;
		}
	}

	public static ULSEvent_s eventCmsSchedulingApprovalSkippedInvalidState_s
	{
		get
		{
			if (_eventCmsSchedulingApprovalSkippedInvalidState_s == null)
			{
				_eventCmsSchedulingApprovalSkippedInvalidState_s = new ULSEvent_s(1151018u);
			}
			return _eventCmsSchedulingApprovalSkippedInvalidState_s;
		}
	}

	public static ULSEvent_s eventCmsSchedulingApprovalSkippedUnknownFile_s
	{
		get
		{
			if (_eventCmsSchedulingApprovalSkippedUnknownFile_s == null)
			{
				_eventCmsSchedulingApprovalSkippedUnknownFile_s = new ULSEvent_s(1151019u);
			}
			return _eventCmsSchedulingApprovalSkippedUnknownFile_s;
		}
	}

	public static ULSEvent_s eventCmsSchedulingUnpublishFailedUnexpectedly_s
	{
		get
		{
			if (_eventCmsSchedulingUnpublishFailedUnexpectedly_s == null)
			{
				_eventCmsSchedulingUnpublishFailedUnexpectedly_s = new ULSEvent_s(1151020u);
			}
			return _eventCmsSchedulingUnpublishFailedUnexpectedly_s;
		}
	}

	public static ULSEvent_s eventCmsSchedulingUnpublishSkippedInvalidState_s
	{
		get
		{
			if (_eventCmsSchedulingUnpublishSkippedInvalidState_s == null)
			{
				_eventCmsSchedulingUnpublishSkippedInvalidState_s = new ULSEvent_s(1151021u);
			}
			return _eventCmsSchedulingUnpublishSkippedInvalidState_s;
		}
	}

	public static ULSEvent_s eventCmsSchedulingUnpublishSkippedUnknownFile_s
	{
		get
		{
			if (_eventCmsSchedulingUnpublishSkippedUnknownFile_s == null)
			{
				_eventCmsSchedulingUnpublishSkippedUnknownFile_s = new ULSEvent_s(1151022u);
			}
			return _eventCmsSchedulingUnpublishSkippedUnknownFile_s;
		}
	}

	public static ULSEvent_s eventCmsReusableContentMalformedHeader_s
	{
		get
		{
			if (_eventCmsReusableContentMalformedHeader_s == null)
			{
				_eventCmsReusableContentMalformedHeader_s = new ULSEvent_s(1151023u);
			}
			return _eventCmsReusableContentMalformedHeader_s;
		}
	}

	public static ULSEvent_s eventCmsSmtMoveUnderSiteFailed_s
	{
		get
		{
			if (_eventCmsSmtMoveUnderSiteFailed_s == null)
			{
				_eventCmsSmtMoveUnderSiteFailed_s = new ULSEvent_s(1151024u);
			}
			return _eventCmsSmtMoveUnderSiteFailed_s;
		}
	}

	public static ULSEvent_s eventCmsSmtCopyUnderSiteFailed_s
	{
		get
		{
			if (_eventCmsSmtCopyUnderSiteFailed_s == null)
			{
				_eventCmsSmtCopyUnderSiteFailed_s = new ULSEvent_s(1151025u);
			}
			return _eventCmsSmtCopyUnderSiteFailed_s;
		}
	}

	public static ULSEvent_s eventCmsSmtDeleteSiteFailed_s
	{
		get
		{
			if (_eventCmsSmtDeleteSiteFailed_s == null)
			{
				_eventCmsSmtDeleteSiteFailed_s = new ULSEvent_s(1151026u);
			}
			return _eventCmsSmtDeleteSiteFailed_s;
		}
	}

	public static ULSEvent_s eventCmsCDImportJobTimedOut_s
	{
		get
		{
			if (_eventCmsCDImportJobTimedOut_s == null)
			{
				_eventCmsCDImportJobTimedOut_s = new ULSEvent_s(1151027u);
			}
			return _eventCmsCDImportJobTimedOut_s;
		}
	}

	public static ULSEvent_ eventCmsBlobCacheInvalidSettings
	{
		get
		{
			if (_eventCmsBlobCacheInvalidSettings == null)
			{
				_eventCmsBlobCacheInvalidSettings = new ULSEvent_(1151028u);
			}
			return _eventCmsBlobCacheInvalidSettings;
		}
	}

	public static ULSEvent_ss eventCmsCantBlobCache_ss
	{
		get
		{
			if (_eventCmsCantBlobCache_ss == null)
			{
				_eventCmsCantBlobCache_ss = new ULSEvent_ss(1151029u);
			}
			return _eventCmsCantBlobCache_ss;
		}
	}

	public static ULSEvent_ss eventCmsCantBlobCacheWebConfigProblem_ss
	{
		get
		{
			if (_eventCmsCantBlobCacheWebConfigProblem_ss == null)
			{
				_eventCmsCantBlobCacheWebConfigProblem_ss = new ULSEvent_ss(1151030u);
			}
			return _eventCmsCantBlobCacheWebConfigProblem_ss;
		}
	}

	public static ULSEvent_ssssssssssssss eventCmsBlobCacheStarted_ssssssssssssss
	{
		get
		{
			if (_eventCmsBlobCacheStarted_ssssssssssssss == null)
			{
				_eventCmsBlobCacheStarted_ssssssssssssss = new ULSEvent_ssssssssssssss(1151031u);
			}
			return _eventCmsBlobCacheStarted_ssssssssssssss;
		}
	}

	public static ULSEvent_sss eventCmsUnpublishedResourcesIdnUriFormatError_sss
	{
		get
		{
			if (_eventCmsUnpublishedResourcesIdnUriFormatError_sss == null)
			{
				_eventCmsUnpublishedResourcesIdnUriFormatError_sss = new ULSEvent_sss(1151032u);
			}
			return _eventCmsUnpublishedResourcesIdnUriFormatError_sss;
		}
	}

	public static ULSEvent_sss eventCmsUnpublishedResourcesIdnFileNotFoundError_sss
	{
		get
		{
			if (_eventCmsUnpublishedResourcesIdnFileNotFoundError_sss == null)
			{
				_eventCmsUnpublishedResourcesIdnFileNotFoundError_sss = new ULSEvent_sss(1151033u);
			}
			return _eventCmsUnpublishedResourcesIdnFileNotFoundError_sss;
		}
	}

	public static ULSEvent_sss eventCmsUnpublishedResourcesIdnGenericError_sss
	{
		get
		{
			if (_eventCmsUnpublishedResourcesIdnGenericError_sss == null)
			{
				_eventCmsUnpublishedResourcesIdnGenericError_sss = new ULSEvent_sss(1151034u);
			}
			return _eventCmsUnpublishedResourcesIdnGenericError_sss;
		}
	}

	public static ULSEvent_s eventCmsFlushingObjectCache_s
	{
		get
		{
			if (_eventCmsFlushingObjectCache_s == null)
			{
				_eventCmsFlushingObjectCache_s = new ULSEvent_s(1151035u);
			}
			return _eventCmsFlushingObjectCache_s;
		}
	}

	public static ULSEvent_ssss eventCmsCBQCouldNotIssueQuery_ssss
	{
		get
		{
			if (_eventCmsCBQCouldNotIssueQuery_ssss == null)
			{
				_eventCmsCBQCouldNotIssueQuery_ssss = new ULSEvent_ssss(1151036u);
			}
			return _eventCmsCBQCouldNotIssueQuery_ssss;
		}
	}

	public static ULSEvent_ss eventCmsBlobCacheCantSerializeCacheLocation_ss
	{
		get
		{
			if (_eventCmsBlobCacheCantSerializeCacheLocation_ss == null)
			{
				_eventCmsBlobCacheCantSerializeCacheLocation_ss = new ULSEvent_ss(1151037u);
			}
			return _eventCmsBlobCacheCantSerializeCacheLocation_ss;
		}
	}

	public static ULSEvent_ss eventCmsBlobCacheCantDeserializeCacheLocation_ss
	{
		get
		{
			if (_eventCmsBlobCacheCantDeserializeCacheLocation_ss == null)
			{
				_eventCmsBlobCacheCantDeserializeCacheLocation_ss = new ULSEvent_ss(1151038u);
			}
			return _eventCmsBlobCacheCantDeserializeCacheLocation_ss;
		}
	}

	public static ULSEvent_s eventCmsBlobCacheCreatingNewCache_s
	{
		get
		{
			if (_eventCmsBlobCacheCreatingNewCache_s == null)
			{
				_eventCmsBlobCacheCreatingNewCache_s = new ULSEvent_s(1151039u);
			}
			return _eventCmsBlobCacheCreatingNewCache_s;
		}
	}

	public static ULSEvent_sss eventCmsBlobCacheFailedGeneratingNewCacheLocation_sss
	{
		get
		{
			if (_eventCmsBlobCacheFailedGeneratingNewCacheLocation_sss == null)
			{
				_eventCmsBlobCacheFailedGeneratingNewCacheLocation_sss = new ULSEvent_sss(1151040u);
			}
			return _eventCmsBlobCacheFailedGeneratingNewCacheLocation_sss;
		}
	}

	public static ULSEvent_s eventCmsObjectCacheSuperUserMisconfigured_s
	{
		get
		{
			if (_eventCmsObjectCacheSuperUserMisconfigured_s == null)
			{
				_eventCmsObjectCacheSuperUserMisconfigured_s = new ULSEvent_s(1151041u);
			}
			return _eventCmsObjectCacheSuperUserMisconfigured_s;
		}
	}

	public static ULSEvent_s eventCmsObjectCacheSuperReaderMisconfigured_s
	{
		get
		{
			if (_eventCmsObjectCacheSuperReaderMisconfigured_s == null)
			{
				_eventCmsObjectCacheSuperReaderMisconfigured_s = new ULSEvent_s(1151042u);
			}
			return _eventCmsObjectCacheSuperReaderMisconfigured_s;
		}
	}

	public static ULSEvent_ss eventExceptionInWorkflowBulkTaskCompletion
	{
		get
		{
			if (_eventExceptionInWorkflowBulkTaskCompletion == null)
			{
				_eventExceptionInWorkflowBulkTaskCompletion = new ULSEvent_ss(259575808u);
			}
			return _eventExceptionInWorkflowBulkTaskCompletion;
		}
	}

	public static ULSEvent_ss eventDlcDBError_ss
	{
		get
		{
			if (_eventDlcDBError_ss == null)
			{
				_eventDlcDBError_ss = new ULSEvent_ss(259575809u);
			}
			return _eventDlcDBError_ss;
		}
	}

	public static ULSEvent_xs eventDlcGenericProblem_xs
	{
		get
		{
			if (_eventDlcGenericProblem_xs == null)
			{
				_eventDlcGenericProblem_xs = new ULSEvent_xs(259575810u);
			}
			return _eventDlcGenericProblem_xs;
		}
	}

	public static ULSEvent_ss eventDlcReportingCantRemoveTempFile_ss
	{
		get
		{
			if (_eventDlcReportingCantRemoveTempFile_ss == null)
			{
				_eventDlcReportingCantRemoveTempFile_ss = new ULSEvent_ss(259575811u);
			}
			return _eventDlcReportingCantRemoveTempFile_ss;
		}
	}

	public static ULSEvent_s eventDropOffZoneJobDropOffZoneCantBeFound_s
	{
		get
		{
			if (_eventDropOffZoneJobDropOffZoneCantBeFound_s == null)
			{
				_eventDropOffZoneJobDropOffZoneCantBeFound_s = new ULSEvent_s(259575812u);
			}
			return _eventDropOffZoneJobDropOffZoneCantBeFound_s;
		}
	}

	public static ULSEvent_s eventDropOffZoneJobRoutingNotEnabled_s
	{
		get
		{
			if (_eventDropOffZoneJobRoutingNotEnabled_s == null)
			{
				_eventDropOffZoneJobRoutingNotEnabled_s = new ULSEvent_s(259575813u);
			}
			return _eventDropOffZoneJobRoutingNotEnabled_s;
		}
	}

	public static ULSEvent_ eventWSS_PdfProtector_HrPdfInitDiscoveryPayload_Fail
	{
		get
		{
			if (_eventWSS_PdfProtector_HrPdfInitDiscoveryPayload_Fail == null)
			{
				_eventWSS_PdfProtector_HrPdfInitDiscoveryPayload_Fail = new ULSEvent_(259575814u);
			}
			return _eventWSS_PdfProtector_HrPdfInitDiscoveryPayload_Fail;
		}
	}

	public static ULSEvent_ eventWSS_PdfProtector_InitDiscoveryPayloadFilePath_Fail
	{
		get
		{
			if (_eventWSS_PdfProtector_InitDiscoveryPayloadFilePath_Fail == null)
			{
				_eventWSS_PdfProtector_InitDiscoveryPayloadFilePath_Fail = new ULSEvent_(259575815u);
			}
			return _eventWSS_PdfProtector_InitDiscoveryPayloadFilePath_Fail;
		}
	}

	public static ULSEvent_x eventWSS_PdfProtector_HrRmsAddDiscoveryPayload_Fail
	{
		get
		{
			if (_eventWSS_PdfProtector_HrRmsAddDiscoveryPayload_Fail == null)
			{
				_eventWSS_PdfProtector_HrRmsAddDiscoveryPayload_Fail = new ULSEvent_x(259575816u);
			}
			return _eventWSS_PdfProtector_HrRmsAddDiscoveryPayload_Fail;
		}
	}

	public static ULSEvent_s eventWSS_PdfProtector_InitDiscoveryPayloadFilePath_GetLongPathName
	{
		get
		{
			if (_eventWSS_PdfProtector_InitDiscoveryPayloadFilePath_GetLongPathName == null)
			{
				_eventWSS_PdfProtector_InitDiscoveryPayloadFilePath_GetLongPathName = new ULSEvent_s(259575817u);
			}
			return _eventWSS_PdfProtector_InitDiscoveryPayloadFilePath_GetLongPathName;
		}
	}

	public static ULSEvent_s eventWSS_PdfProtector_InitDiscoveryPayloadFilePath_FileName
	{
		get
		{
			if (_eventWSS_PdfProtector_InitDiscoveryPayloadFilePath_FileName == null)
			{
				_eventWSS_PdfProtector_InitDiscoveryPayloadFilePath_FileName = new ULSEvent_s(259575818u);
			}
			return _eventWSS_PdfProtector_InitDiscoveryPayloadFilePath_FileName;
		}
	}

	public static ULSEvent_s eventWSS_PdfProtector_InitDiscoveryPayloadFilePath_LangId
	{
		get
		{
			if (_eventWSS_PdfProtector_InitDiscoveryPayloadFilePath_LangId == null)
			{
				_eventWSS_PdfProtector_InitDiscoveryPayloadFilePath_LangId = new ULSEvent_s(259575819u);
			}
			return _eventWSS_PdfProtector_InitDiscoveryPayloadFilePath_LangId;
		}
	}

	public static ULSEvent_s eventWSS_PdfProtector_InitDiscoveryPayloadFilePath_FileNotExist
	{
		get
		{
			if (_eventWSS_PdfProtector_InitDiscoveryPayloadFilePath_FileNotExist == null)
			{
				_eventWSS_PdfProtector_InitDiscoveryPayloadFilePath_FileNotExist = new ULSEvent_s(259575820u);
			}
			return _eventWSS_PdfProtector_InitDiscoveryPayloadFilePath_FileNotExist;
		}
	}

	public static ULSEvent_x eventWSS_PdfProtector_InitDiscoveryPayloadFilePath_DefaultLangId
	{
		get
		{
			if (_eventWSS_PdfProtector_InitDiscoveryPayloadFilePath_DefaultLangId == null)
			{
				_eventWSS_PdfProtector_InitDiscoveryPayloadFilePath_DefaultLangId = new ULSEvent_x(259575821u);
			}
			return _eventWSS_PdfProtector_InitDiscoveryPayloadFilePath_DefaultLangId;
		}
	}

	public static ULSEvent_ eventWSS_PdfProtector_HrPdfIsProtected_Protected
	{
		get
		{
			if (_eventWSS_PdfProtector_HrPdfIsProtected_Protected == null)
			{
				_eventWSS_PdfProtector_HrPdfIsProtected_Protected = new ULSEvent_(259575822u);
			}
			return _eventWSS_PdfProtector_HrPdfIsProtected_Protected;
		}
	}

	public static ULSEvent_s eventWSS_PdfProtector_Function_Start
	{
		get
		{
			if (_eventWSS_PdfProtector_Function_Start == null)
			{
				_eventWSS_PdfProtector_Function_Start = new ULSEvent_s(259575823u);
			}
			return _eventWSS_PdfProtector_Function_Start;
		}
	}

	public static ULSEvent_s eventWSS_PdfProtector_Function_Stop
	{
		get
		{
			if (_eventWSS_PdfProtector_Function_Stop == null)
			{
				_eventWSS_PdfProtector_Function_Stop = new ULSEvent_s(259575824u);
			}
			return _eventWSS_PdfProtector_Function_Stop;
		}
	}

	public static ULSEvent_sx eventWSS_PdfProtector_Function_Threw
	{
		get
		{
			if (_eventWSS_PdfProtector_Function_Threw == null)
			{
				_eventWSS_PdfProtector_Function_Threw = new ULSEvent_sx(259575825u);
			}
			return _eventWSS_PdfProtector_Function_Threw;
		}
	}

	public static ULSEvent_x eventWSS_PdfProtector_InputDataLength
	{
		get
		{
			if (_eventWSS_PdfProtector_InputDataLength == null)
			{
				_eventWSS_PdfProtector_InputDataLength = new ULSEvent_x(259575826u);
			}
			return _eventWSS_PdfProtector_InputDataLength;
		}
	}

	public static ULSEvent_ eventWSS_PdfProtector_HrPdfIsProtected_NotSupportedVersion
	{
		get
		{
			if (_eventWSS_PdfProtector_HrPdfIsProtected_NotSupportedVersion == null)
			{
				_eventWSS_PdfProtector_HrPdfIsProtected_NotSupportedVersion = new ULSEvent_(259575827u);
			}
			return _eventWSS_PdfProtector_HrPdfIsProtected_NotSupportedVersion;
		}
	}

	public static ULSEvent_ eventWSS_PdfProtector_HrPdfIsProtected_DigitallySigned
	{
		get
		{
			if (_eventWSS_PdfProtector_HrPdfIsProtected_DigitallySigned == null)
			{
				_eventWSS_PdfProtector_HrPdfIsProtected_DigitallySigned = new ULSEvent_(259575828u);
			}
			return _eventWSS_PdfProtector_HrPdfIsProtected_DigitallySigned;
		}
	}

	public static ULSEvent_ eventWSS_PdfProtector_HrPdfIsProtected_NotSpIrmEncrypted
	{
		get
		{
			if (_eventWSS_PdfProtector_HrPdfIsProtected_NotSpIrmEncrypted == null)
			{
				_eventWSS_PdfProtector_HrPdfIsProtected_NotSpIrmEncrypted = new ULSEvent_(259575829u);
			}
			return _eventWSS_PdfProtector_HrPdfIsProtected_NotSpIrmEncrypted;
		}
	}

	public static ULSEvent_xxx eventWSS_PdfProtector_SkipUnusedXrefEntry
	{
		get
		{
			if (_eventWSS_PdfProtector_SkipUnusedXrefEntry == null)
			{
				_eventWSS_PdfProtector_SkipUnusedXrefEntry = new ULSEvent_xxx(259575830u);
			}
			return _eventWSS_PdfProtector_SkipUnusedXrefEntry;
		}
	}

	public static ULSEvent_s eventDlcHtmlTrViewerGenericError_s
	{
		get
		{
			if (_eventDlcHtmlTrViewerGenericError_s == null)
			{
				_eventDlcHtmlTrViewerGenericError_s = new ULSEvent_s(259575831u);
			}
			return _eventDlcHtmlTrViewerGenericError_s;
		}
	}

	public static ULSEvent_s eventDlcHtmlTrViewerCantReadConfig_s
	{
		get
		{
			if (_eventDlcHtmlTrViewerCantReadConfig_s == null)
			{
				_eventDlcHtmlTrViewerCantReadConfig_s = new ULSEvent_s(259575832u);
			}
			return _eventDlcHtmlTrViewerCantReadConfig_s;
		}
	}

	public static ULSEvent_s eventDlcHtmlTrViewerIPAddressUnusable_s
	{
		get
		{
			if (_eventDlcHtmlTrViewerIPAddressUnusable_s == null)
			{
				_eventDlcHtmlTrViewerIPAddressUnusable_s = new ULSEvent_s(259575833u);
			}
			return _eventDlcHtmlTrViewerIPAddressUnusable_s;
		}
	}

	public static ULSEvent_s eventDlcHtmlTrViewerNotRemotable_s
	{
		get
		{
			if (_eventDlcHtmlTrViewerNotRemotable_s == null)
			{
				_eventDlcHtmlTrViewerNotRemotable_s = new ULSEvent_s(259575834u);
			}
			return _eventDlcHtmlTrViewerNotRemotable_s;
		}
	}

	public static ULSEvent_s eventDlcHtmlTrViewerCantRegister_s
	{
		get
		{
			if (_eventDlcHtmlTrViewerCantRegister_s == null)
			{
				_eventDlcHtmlTrViewerCantRegister_s = new ULSEvent_s(259575835u);
			}
			return _eventDlcHtmlTrViewerCantRegister_s;
		}
	}

	public static ULSEvent_ eventDlcHtmlTrViewerCantRegisterLBRunning
	{
		get
		{
			if (_eventDlcHtmlTrViewerCantRegisterLBRunning == null)
			{
				_eventDlcHtmlTrViewerCantRegisterLBRunning = new ULSEvent_(259575836u);
			}
			return _eventDlcHtmlTrViewerCantRegisterLBRunning;
		}
	}

	public static ULSEvent_s eventDlcHtmlTrViewerCantUnregister_s
	{
		get
		{
			if (_eventDlcHtmlTrViewerCantUnregister_s == null)
			{
				_eventDlcHtmlTrViewerCantUnregister_s = new ULSEvent_s(259575837u);
			}
			return _eventDlcHtmlTrViewerCantUnregister_s;
		}
	}

	public static ULSEvent_s eventDlcHtmlTrViewerCantNotify_s
	{
		get
		{
			if (_eventDlcHtmlTrViewerCantNotify_s == null)
			{
				_eventDlcHtmlTrViewerCantNotify_s = new ULSEvent_s(259575838u);
			}
			return _eventDlcHtmlTrViewerCantNotify_s;
		}
	}

	public static ULSEvent_s eventDlcHtmlTrViewerCantStart_s
	{
		get
		{
			if (_eventDlcHtmlTrViewerCantStart_s == null)
			{
				_eventDlcHtmlTrViewerCantStart_s = new ULSEvent_s(259575839u);
			}
			return _eventDlcHtmlTrViewerCantStart_s;
		}
	}

	public static ULSEvent_s eventDlcHtmlTrViewerCantStop_s
	{
		get
		{
			if (_eventDlcHtmlTrViewerCantStop_s == null)
			{
				_eventDlcHtmlTrViewerCantStop_s = new ULSEvent_s(259575840u);
			}
			return _eventDlcHtmlTrViewerCantStop_s;
		}
	}

	public static ULSEvent_s eventDlcHtmlTrViewerCantCreateOutputDir_s
	{
		get
		{
			if (_eventDlcHtmlTrViewerCantCreateOutputDir_s == null)
			{
				_eventDlcHtmlTrViewerCantCreateOutputDir_s = new ULSEvent_s(259575841u);
			}
			return _eventDlcHtmlTrViewerCantCreateOutputDir_s;
		}
	}

	public static ULSEvent_s eventDlcHtmlTrViewerCantDeleteOutputDirRO_s
	{
		get
		{
			if (_eventDlcHtmlTrViewerCantDeleteOutputDirRO_s == null)
			{
				_eventDlcHtmlTrViewerCantDeleteOutputDirRO_s = new ULSEvent_s(259575842u);
			}
			return _eventDlcHtmlTrViewerCantDeleteOutputDirRO_s;
		}
	}

	public static ULSEvent_s eventDlcHtmlTrViewerCantDeleteOutputDir_s
	{
		get
		{
			if (_eventDlcHtmlTrViewerCantDeleteOutputDir_s == null)
			{
				_eventDlcHtmlTrViewerCantDeleteOutputDir_s = new ULSEvent_s(259575843u);
			}
			return _eventDlcHtmlTrViewerCantDeleteOutputDir_s;
		}
	}

	public static ULSEvent_ss eventDlcHtmlTrViewerCantDeleteOutputFile_ss
	{
		get
		{
			if (_eventDlcHtmlTrViewerCantDeleteOutputFile_ss == null)
			{
				_eventDlcHtmlTrViewerCantDeleteOutputFile_ss = new ULSEvent_ss(259575844u);
			}
			return _eventDlcHtmlTrViewerCantDeleteOutputFile_ss;
		}
	}

	public static ULSEvent_ss eventDlcHtmlTrViewerCantDeleteOutputDir_ss
	{
		get
		{
			if (_eventDlcHtmlTrViewerCantDeleteOutputDir_ss == null)
			{
				_eventDlcHtmlTrViewerCantDeleteOutputDir_ss = new ULSEvent_ss(259575845u);
			}
			return _eventDlcHtmlTrViewerCantDeleteOutputDir_ss;
		}
	}

	public static ULSEvent_s eventDlcHtmlTrViewerCantWriteLocalCopy_s
	{
		get
		{
			if (_eventDlcHtmlTrViewerCantWriteLocalCopy_s == null)
			{
				_eventDlcHtmlTrViewerCantWriteLocalCopy_s = new ULSEvent_s(259575846u);
			}
			return _eventDlcHtmlTrViewerCantWriteLocalCopy_s;
		}
	}

	public static ULSEvent_s eventDlcHtmlTrViewerCantReadLogfile_s
	{
		get
		{
			if (_eventDlcHtmlTrViewerCantReadLogfile_s == null)
			{
				_eventDlcHtmlTrViewerCantReadLogfile_s = new ULSEvent_s(259575847u);
			}
			return _eventDlcHtmlTrViewerCantReadLogfile_s;
		}
	}

	public static ULSEvent_s eventDlcHtmlTrViewerCantConvertFile_s
	{
		get
		{
			if (_eventDlcHtmlTrViewerCantConvertFile_s == null)
			{
				_eventDlcHtmlTrViewerCantConvertFile_s = new ULSEvent_s(259575848u);
			}
			return _eventDlcHtmlTrViewerCantConvertFile_s;
		}
	}

	public static ULSEvent_s eventDlcHtmlTrViewerCantCreateSharedMem_s
	{
		get
		{
			if (_eventDlcHtmlTrViewerCantCreateSharedMem_s == null)
			{
				_eventDlcHtmlTrViewerCantCreateSharedMem_s = new ULSEvent_s(259575849u);
			}
			return _eventDlcHtmlTrViewerCantCreateSharedMem_s;
		}
	}

	public static ULSEvent_ss eventDlcHtmlTrViewerTransAppError_ss
	{
		get
		{
			if (_eventDlcHtmlTrViewerTransAppError_ss == null)
			{
				_eventDlcHtmlTrViewerTransAppError_ss = new ULSEvent_ss(259575850u);
			}
			return _eventDlcHtmlTrViewerTransAppError_ss;
		}
	}

	public static ULSEvent_ss eventDlcHtmlTrViewerTransAppKillError_ss
	{
		get
		{
			if (_eventDlcHtmlTrViewerTransAppKillError_ss == null)
			{
				_eventDlcHtmlTrViewerTransAppKillError_ss = new ULSEvent_ss(259575851u);
			}
			return _eventDlcHtmlTrViewerTransAppKillError_ss;
		}
	}

	public static ULSEvent_s eventDlcHtmlTrViewerCleanupFailed_s
	{
		get
		{
			if (_eventDlcHtmlTrViewerCleanupFailed_s == null)
			{
				_eventDlcHtmlTrViewerCleanupFailed_s = new ULSEvent_s(259575852u);
			}
			return _eventDlcHtmlTrViewerCleanupFailed_s;
		}
	}

	public static ULSEvent_ eventDlcHtmlTrViewerServiceUnstable
	{
		get
		{
			if (_eventDlcHtmlTrViewerServiceUnstable == null)
			{
				_eventDlcHtmlTrViewerServiceUnstable = new ULSEvent_(259575853u);
			}
			return _eventDlcHtmlTrViewerServiceUnstable;
		}
	}

	public static ULSEvent_s eventDlcHtmlTrViewerCantReadRegistryConfig_s
	{
		get
		{
			if (_eventDlcHtmlTrViewerCantReadRegistryConfig_s == null)
			{
				_eventDlcHtmlTrViewerCantReadRegistryConfig_s = new ULSEvent_s(259575854u);
			}
			return _eventDlcHtmlTrViewerCantReadRegistryConfig_s;
		}
	}

	public static ULSEvent_s eventDlcHtmlTrLBGenericError_s
	{
		get
		{
			if (_eventDlcHtmlTrLBGenericError_s == null)
			{
				_eventDlcHtmlTrLBGenericError_s = new ULSEvent_s(259575855u);
			}
			return _eventDlcHtmlTrLBGenericError_s;
		}
	}

	public static ULSEvent_s eventDlcHtmlTrLBCantReadConfig_s
	{
		get
		{
			if (_eventDlcHtmlTrLBCantReadConfig_s == null)
			{
				_eventDlcHtmlTrLBCantReadConfig_s = new ULSEvent_s(259575856u);
			}
			return _eventDlcHtmlTrLBCantReadConfig_s;
		}
	}

	public static ULSEvent_s eventDlcHtmlTrLBIPAddressUnusable_s
	{
		get
		{
			if (_eventDlcHtmlTrLBIPAddressUnusable_s == null)
			{
				_eventDlcHtmlTrLBIPAddressUnusable_s = new ULSEvent_s(259575857u);
			}
			return _eventDlcHtmlTrLBIPAddressUnusable_s;
		}
	}

	public static ULSEvent_s eventDlcHtmlTrLBNotRemotable_s
	{
		get
		{
			if (_eventDlcHtmlTrLBNotRemotable_s == null)
			{
				_eventDlcHtmlTrLBNotRemotable_s = new ULSEvent_s(259575858u);
			}
			return _eventDlcHtmlTrLBNotRemotable_s;
		}
	}

	public static ULSEvent_s eventDlcHtmlTrLBCantStart_s
	{
		get
		{
			if (_eventDlcHtmlTrLBCantStart_s == null)
			{
				_eventDlcHtmlTrLBCantStart_s = new ULSEvent_s(259575859u);
			}
			return _eventDlcHtmlTrLBCantStart_s;
		}
	}

	public static ULSEvent_s eventDlcHtmlTrLBCantStop_s
	{
		get
		{
			if (_eventDlcHtmlTrLBCantStop_s == null)
			{
				_eventDlcHtmlTrLBCantStop_s = new ULSEvent_s(259575860u);
			}
			return _eventDlcHtmlTrLBCantStop_s;
		}
	}

	public static ULSEvent_s eventDlcHtmlTrLBCantGetLauncher_s
	{
		get
		{
			if (_eventDlcHtmlTrLBCantGetLauncher_s == null)
			{
				_eventDlcHtmlTrLBCantGetLauncher_s = new ULSEvent_s(259575861u);
			}
			return _eventDlcHtmlTrLBCantGetLauncher_s;
		}
	}

	public static ULSEvent_ss eventDlcHtmlTrLBCantRegister_ss
	{
		get
		{
			if (_eventDlcHtmlTrLBCantRegister_ss == null)
			{
				_eventDlcHtmlTrLBCantRegister_ss = new ULSEvent_ss(259575862u);
			}
			return _eventDlcHtmlTrLBCantRegister_ss;
		}
	}

	public static ULSEvent_ss eventDlcHtmlTrLBCantUnregister_ss
	{
		get
		{
			if (_eventDlcHtmlTrLBCantUnregister_ss == null)
			{
				_eventDlcHtmlTrLBCantUnregister_ss = new ULSEvent_ss(259575863u);
			}
			return _eventDlcHtmlTrLBCantUnregister_ss;
		}
	}

	public static ULSEvent_ss eventDlcHtmlTrLBCantNotify_ss
	{
		get
		{
			if (_eventDlcHtmlTrLBCantNotify_ss == null)
			{
				_eventDlcHtmlTrLBCantNotify_ss = new ULSEvent_ss(259575864u);
			}
			return _eventDlcHtmlTrLBCantNotify_ss;
		}
	}

	public static ULSEvent_s eventDlcHtmlTrLBCantReadRegistryConfig_s
	{
		get
		{
			if (_eventDlcHtmlTrLBCantReadRegistryConfig_s == null)
			{
				_eventDlcHtmlTrLBCantReadRegistryConfig_s = new ULSEvent_s(259575865u);
			}
			return _eventDlcHtmlTrLBCantReadRegistryConfig_s;
		}
	}

	public static ULSEvent_sss eventDlcHtmlTrSvcUpdTimerJobError_sss
	{
		get
		{
			if (_eventDlcHtmlTrSvcUpdTimerJobError_sss == null)
			{
				_eventDlcHtmlTrSvcUpdTimerJobError_sss = new ULSEvent_sss(259575866u);
			}
			return _eventDlcHtmlTrSvcUpdTimerJobError_sss;
		}
	}

	public static ULSEvent_ss eventDlcPolRCProvFailed_ss
	{
		get
		{
			if (_eventDlcPolRCProvFailed_ss == null)
			{
				_eventDlcPolRCProvFailed_ss = new ULSEvent_ss(259575867u);
			}
			return _eventDlcPolRCProvFailed_ss;
		}
	}

	public static ULSEvent_ss eventDlcPolCantCalExpDate_ss
	{
		get
		{
			if (_eventDlcPolCantCalExpDate_ss == null)
			{
				_eventDlcPolCantCalExpDate_ss = new ULSEvent_ss(259575868u);
			}
			return _eventDlcPolCantCalExpDate_ss;
		}
	}

	public static ULSEvent_ss eventDlcPolExpFmlaCorruptBadPeriod_ss
	{
		get
		{
			if (_eventDlcPolExpFmlaCorruptBadPeriod_ss == null)
			{
				_eventDlcPolExpFmlaCorruptBadPeriod_ss = new ULSEvent_ss(259575869u);
			}
			return _eventDlcPolExpFmlaCorruptBadPeriod_ss;
		}
	}

	public static ULSEvent_s eventDlcPolExpActCustomNA_s
	{
		get
		{
			if (_eventDlcPolExpActCustomNA_s == null)
			{
				_eventDlcPolExpActCustomNA_s = new ULSEvent_s(259575870u);
			}
			return _eventDlcPolExpActCustomNA_s;
		}
	}

	public static ULSEvent_ss eventDlcPolExpActCustomLoadFailed_ss
	{
		get
		{
			if (_eventDlcPolExpActCustomLoadFailed_ss == null)
			{
				_eventDlcPolExpActCustomLoadFailed_ss = new ULSEvent_ss(259575871u);
			}
			return _eventDlcPolExpActCustomLoadFailed_ss;
		}
	}

	public static ULSEvent_ss eventDlcPolExpActFailedItem_ss
	{
		get
		{
			if (_eventDlcPolExpActFailedItem_ss == null)
			{
				_eventDlcPolExpActFailedItem_ss = new ULSEvent_ss(259575872u);
			}
			return _eventDlcPolExpActFailedItem_ss;
		}
	}

	public static ULSEvent_sss eventDlcPolExpTimerJobFailedList_sss
	{
		get
		{
			if (_eventDlcPolExpTimerJobFailedList_sss == null)
			{
				_eventDlcPolExpTimerJobFailedList_sss = new ULSEvent_sss(259575873u);
			}
			return _eventDlcPolExpTimerJobFailedList_sss;
		}
	}

	public static ULSEvent_ss eventDlcPolExpTimerJobFailedWeb_ss
	{
		get
		{
			if (_eventDlcPolExpTimerJobFailedWeb_ss == null)
			{
				_eventDlcPolExpTimerJobFailedWeb_ss = new ULSEvent_ss(259575874u);
			}
			return _eventDlcPolExpTimerJobFailedWeb_ss;
		}
	}

	public static ULSEvent_ss eventDlcPolExpTimerJobFailedSite_ss
	{
		get
		{
			if (_eventDlcPolExpTimerJobFailedSite_ss == null)
			{
				_eventDlcPolExpTimerJobFailedSite_ss = new ULSEvent_ss(259575875u);
			}
			return _eventDlcPolExpTimerJobFailedSite_ss;
		}
	}

	public static ULSEvent_ss eventDlcPolUpdProcessingFailedWeb_ss
	{
		get
		{
			if (_eventDlcPolUpdProcessingFailedWeb_ss == null)
			{
				_eventDlcPolUpdProcessingFailedWeb_ss = new ULSEvent_ss(259575876u);
			}
			return _eventDlcPolUpdProcessingFailedWeb_ss;
		}
	}

	public static ULSEvent_ss eventDlcPolUpdProcessingFailedSite_ss
	{
		get
		{
			if (_eventDlcPolUpdProcessingFailedSite_ss == null)
			{
				_eventDlcPolUpdProcessingFailedSite_ss = new ULSEvent_ss(259575877u);
			}
			return _eventDlcPolUpdProcessingFailedSite_ss;
		}
	}

	public static ULSEvent_sss eventDlcPolUpdProcessingFailedSiteDelPolicy_sss
	{
		get
		{
			if (_eventDlcPolUpdProcessingFailedSiteDelPolicy_sss == null)
			{
				_eventDlcPolUpdProcessingFailedSiteDelPolicy_sss = new ULSEvent_sss(259575878u);
			}
			return _eventDlcPolUpdProcessingFailedSiteDelPolicy_sss;
		}
	}

	public static ULSEvent_sss eventDlcPolUpdProcessingFailedItem_sss
	{
		get
		{
			if (_eventDlcPolUpdProcessingFailedItem_sss == null)
			{
				_eventDlcPolUpdProcessingFailedItem_sss = new ULSEvent_sss(259575879u);
			}
			return _eventDlcPolUpdProcessingFailedItem_sss;
		}
	}

	public static ULSEvent_ss eventDlcPolFeatureClassNA_ss
	{
		get
		{
			if (_eventDlcPolFeatureClassNA_ss == null)
			{
				_eventDlcPolFeatureClassNA_ss = new ULSEvent_ss(259575880u);
			}
			return _eventDlcPolFeatureClassNA_ss;
		}
	}

	public static ULSEvent_ss eventDlcPolCantAddFeature_ss
	{
		get
		{
			if (_eventDlcPolCantAddFeature_ss == null)
			{
				_eventDlcPolCantAddFeature_ss = new ULSEvent_ss(259575881u);
			}
			return _eventDlcPolCantAddFeature_ss;
		}
	}

	public static ULSEvent_ss eventDlcPolCantDelFeature_ss
	{
		get
		{
			if (_eventDlcPolCantDelFeature_ss == null)
			{
				_eventDlcPolCantDelFeature_ss = new ULSEvent_ss(259575882u);
			}
			return _eventDlcPolCantDelFeature_ss;
		}
	}

	public static ULSEvent_ eventDlcPolCantGenPolicyRptChkLogs
	{
		get
		{
			if (_eventDlcPolCantGenPolicyRptChkLogs == null)
			{
				_eventDlcPolCantGenPolicyRptChkLogs = new ULSEvent_(259575883u);
			}
			return _eventDlcPolCantGenPolicyRptChkLogs;
		}
	}

	public static ULSEvent_s eventDlcPolCantGenPolicyRpt
	{
		get
		{
			if (_eventDlcPolCantGenPolicyRpt == null)
			{
				_eventDlcPolCantGenPolicyRpt = new ULSEvent_s(259575884u);
			}
			return _eventDlcPolCantGenPolicyRpt;
		}
	}

	public static ULSEvent_ eventDlcPolUpdProcessingStarted
	{
		get
		{
			if (_eventDlcPolUpdProcessingStarted == null)
			{
				_eventDlcPolUpdProcessingStarted = new ULSEvent_(259575885u);
			}
			return _eventDlcPolUpdProcessingStarted;
		}
	}

	public static ULSEvent_ eventDlcPolUpdProcessingStopped
	{
		get
		{
			if (_eventDlcPolUpdProcessingStopped == null)
			{
				_eventDlcPolUpdProcessingStopped = new ULSEvent_(259575886u);
			}
			return _eventDlcPolUpdProcessingStopped;
		}
	}

	public static ULSEvent_ eventDlcPolExpTimerJobStarted
	{
		get
		{
			if (_eventDlcPolExpTimerJobStarted == null)
			{
				_eventDlcPolExpTimerJobStarted = new ULSEvent_(259575887u);
			}
			return _eventDlcPolExpTimerJobStarted;
		}
	}

	public static ULSEvent_ eventDlcPolExpTimerJobStopped
	{
		get
		{
			if (_eventDlcPolExpTimerJobStopped == null)
			{
				_eventDlcPolExpTimerJobStopped = new ULSEvent_(259575888u);
			}
			return _eventDlcPolExpTimerJobStopped;
		}
	}

	public static ULSEvent_sss eventDlcPolUpdProcessingFailedList_sss
	{
		get
		{
			if (_eventDlcPolUpdProcessingFailedList_sss == null)
			{
				_eventDlcPolUpdProcessingFailedList_sss = new ULSEvent_sss(259575889u);
			}
			return _eventDlcPolUpdProcessingFailedList_sss;
		}
	}

	public static ULSEvent_ssss eventDlcPolUpdProcessingFailedItemList_ssss
	{
		get
		{
			if (_eventDlcPolUpdProcessingFailedItemList_ssss == null)
			{
				_eventDlcPolUpdProcessingFailedItemList_ssss = new ULSEvent_ssss(259575890u);
			}
			return _eventDlcPolUpdProcessingFailedItemList_ssss;
		}
	}

	public static ULSEvent_ss eventDlcRtgInvalidMailNoAttachments_ss
	{
		get
		{
			if (_eventDlcRtgInvalidMailNoAttachments_ss == null)
			{
				_eventDlcRtgInvalidMailNoAttachments_ss = new ULSEvent_ss(259575891u);
			}
			return _eventDlcRtgInvalidMailNoAttachments_ss;
		}
	}

	public static ULSEvent_s eventDlcRtgCantResolveMailbox_s
	{
		get
		{
			if (_eventDlcRtgCantResolveMailbox_s == null)
			{
				_eventDlcRtgCantResolveMailbox_s = new ULSEvent_s(259575892u);
			}
			return _eventDlcRtgCantResolveMailbox_s;
		}
	}

	public static ULSEvent_s eventDlcRtgCantSubmitAttachment_s
	{
		get
		{
			if (_eventDlcRtgCantSubmitAttachment_s == null)
			{
				_eventDlcRtgCantSubmitAttachment_s = new ULSEvent_s(259575893u);
			}
			return _eventDlcRtgCantSubmitAttachment_s;
		}
	}

	public static ULSEvent_s eventDlcRtgCantSubmitEmail_s
	{
		get
		{
			if (_eventDlcRtgCantSubmitEmail_s == null)
			{
				_eventDlcRtgCantSubmitEmail_s = new ULSEvent_s(259575894u);
			}
			return _eventDlcRtgCantSubmitEmail_s;
		}
	}

	public static ULSEvent_ eventDlcRtgCantFindEmailSubmittedList
	{
		get
		{
			if (_eventDlcRtgCantFindEmailSubmittedList == null)
			{
				_eventDlcRtgCantFindEmailSubmittedList = new ULSEvent_(259575895u);
			}
			return _eventDlcRtgCantFindEmailSubmittedList;
		}
	}

	public static ULSEvent_ss eventDlcRtgProcessingFailedWeb_ss
	{
		get
		{
			if (_eventDlcRtgProcessingFailedWeb_ss == null)
			{
				_eventDlcRtgProcessingFailedWeb_ss = new ULSEvent_ss(259575896u);
			}
			return _eventDlcRtgProcessingFailedWeb_ss;
		}
	}

	public static ULSEvent_ss eventDlcRtgProcessingFailedSite_ss
	{
		get
		{
			if (_eventDlcRtgProcessingFailedSite_ss == null)
			{
				_eventDlcRtgProcessingFailedSite_ss = new ULSEvent_ss(259575897u);
			}
			return _eventDlcRtgProcessingFailedSite_ss;
		}
	}

	public static ULSEvent_s eventDlcRtgUserGroupGone_s
	{
		get
		{
			if (_eventDlcRtgUserGroupGone_s == null)
			{
				_eventDlcRtgUserGroupGone_s = new ULSEvent_s(259575898u);
			}
			return _eventDlcRtgUserGroupGone_s;
		}
	}

	public static ULSEvent_ss eventDlcHoldProcessingFailedSite_ss
	{
		get
		{
			if (_eventDlcHoldProcessingFailedSite_ss == null)
			{
				_eventDlcHoldProcessingFailedSite_ss = new ULSEvent_ss(259575899u);
			}
			return _eventDlcHoldProcessingFailedSite_ss;
		}
	}

	public static ULSEvent_s eventDlcHoldSrchProcFailed_s
	{
		get
		{
			if (_eventDlcHoldSrchProcFailed_s == null)
			{
				_eventDlcHoldSrchProcFailed_s = new ULSEvent_s(259575900u);
			}
			return _eventDlcHoldSrchProcFailed_s;
		}
	}

	public static ULSEvent_sss eventDlcHoldCantGenerateReport_sss
	{
		get
		{
			if (_eventDlcHoldCantGenerateReport_sss == null)
			{
				_eventDlcHoldCantGenerateReport_sss = new ULSEvent_sss(259575901u);
			}
			return _eventDlcHoldCantGenerateReport_sss;
		}
	}

	public static ULSEvent_sss eventDlcHoldCantSaveReport_sss
	{
		get
		{
			if (_eventDlcHoldCantSaveReport_sss == null)
			{
				_eventDlcHoldCantSaveReport_sss = new ULSEvent_sss(259575902u);
			}
			return _eventDlcHoldCantSaveReport_sss;
		}
	}

	public static ULSEvent_ eventDlcHoldTimerJobStarted
	{
		get
		{
			if (_eventDlcHoldTimerJobStarted == null)
			{
				_eventDlcHoldTimerJobStarted = new ULSEvent_(259575903u);
			}
			return _eventDlcHoldTimerJobStarted;
		}
	}

	public static ULSEvent_ eventDlcHoldTimerJobStopped
	{
		get
		{
			if (_eventDlcHoldTimerJobStopped == null)
			{
				_eventDlcHoldTimerJobStopped = new ULSEvent_(259575904u);
			}
			return _eventDlcHoldTimerJobStopped;
		}
	}

	public static ULSEvent_s eventDlcLblBarcodeUpdateFailed_s
	{
		get
		{
			if (_eventDlcLblBarcodeUpdateFailed_s == null)
			{
				_eventDlcLblBarcodeUpdateFailed_s = new ULSEvent_s(259575905u);
			}
			return _eventDlcLblBarcodeUpdateFailed_s;
		}
	}

	public static ULSEvent_s eventDlcTmplDiscSpotlightGenerationFailed_s
	{
		get
		{
			if (_eventDlcTmplDiscSpotlightGenerationFailed_s == null)
			{
				_eventDlcTmplDiscSpotlightGenerationFailed_s = new ULSEvent_s(259575906u);
			}
			return _eventDlcTmplDiscSpotlightGenerationFailed_s;
		}
	}

	public static ULSEvent_ss eventDlcWrkflSoapFailure_ss
	{
		get
		{
			if (_eventDlcWrkflSoapFailure_ss == null)
			{
				_eventDlcWrkflSoapFailure_ss = new ULSEvent_ss(259575907u);
			}
			return _eventDlcWrkflSoapFailure_ss;
		}
	}

	public static ULSEvent_sss eventDlcRptCantLoadDataSource_sss
	{
		get
		{
			if (_eventDlcRptCantLoadDataSource_sss == null)
			{
				_eventDlcRptCantLoadDataSource_sss = new ULSEvent_sss(259575908u);
			}
			return _eventDlcRptCantLoadDataSource_sss;
		}
	}

	public static ULSEvent_sss eventDlcRptCantLoadGenerator_sss
	{
		get
		{
			if (_eventDlcRptCantLoadGenerator_sss == null)
			{
				_eventDlcRptCantLoadGenerator_sss = new ULSEvent_sss(259575909u);
			}
			return _eventDlcRptCantLoadGenerator_sss;
		}
	}

	public static ULSEvent_sss eventDlcRptCantLoadTemplate_sss
	{
		get
		{
			if (_eventDlcRptCantLoadTemplate_sss == null)
			{
				_eventDlcRptCantLoadTemplate_sss = new ULSEvent_sss(259575910u);
			}
			return _eventDlcRptCantLoadTemplate_sss;
		}
	}

	public static ULSEvent_s eventDlcRptReportIncomplete_s
	{
		get
		{
			if (_eventDlcRptReportIncomplete_s == null)
			{
				_eventDlcRptReportIncomplete_s = new ULSEvent_s(259575911u);
			}
			return _eventDlcRptReportIncomplete_s;
		}
	}

	public static ULSEvent_ss eventDlcRptOutOfMemory_ss
	{
		get
		{
			if (_eventDlcRptOutOfMemory_ss == null)
			{
				_eventDlcRptOutOfMemory_ss = new ULSEvent_ss(259575912u);
			}
			return _eventDlcRptOutOfMemory_ss;
		}
	}

	public static ULSEvent_ss eventDlcRptInvalidStgLoc_ss
	{
		get
		{
			if (_eventDlcRptInvalidStgLoc_ss == null)
			{
				_eventDlcRptInvalidStgLoc_ss = new ULSEvent_ss(259575913u);
			}
			return _eventDlcRptInvalidStgLoc_ss;
		}
	}

	public static ULSEvent_s eventDlcPolCfgErr_s
	{
		get
		{
			if (_eventDlcPolCfgErr_s == null)
			{
				_eventDlcPolCfgErr_s = new ULSEvent_s(259575914u);
			}
			return _eventDlcPolCfgErr_s;
		}
	}

	public static ULSEvent_ss eventDlcRtgProcessingFailedItem_ss
	{
		get
		{
			if (_eventDlcRtgProcessingFailedItem_ss == null)
			{
				_eventDlcRtgProcessingFailedItem_ss = new ULSEvent_ss(259575915u);
			}
			return _eventDlcRtgProcessingFailedItem_ss;
		}
	}

	public static ULSEvent_ss eventDlcPolRptGenSkippedLargeList_ss
	{
		get
		{
			if (_eventDlcPolRptGenSkippedLargeList_ss == null)
			{
				_eventDlcPolRptGenSkippedLargeList_ss = new ULSEvent_ss(259575916u);
			}
			return _eventDlcPolRptGenSkippedLargeList_ss;
		}
	}

	public static ULSEvent_ss eventDlcPolUserFieldResolveFailed_ss
	{
		get
		{
			if (_eventDlcPolUserFieldResolveFailed_ss == null)
			{
				_eventDlcPolUserFieldResolveFailed_ss = new ULSEvent_ss(259575917u);
			}
			return _eventDlcPolUserFieldResolveFailed_ss;
		}
	}

	public static ULSEvent_s eventDlcLblPolicyLabelUpdateFailed_s
	{
		get
		{
			if (_eventDlcLblPolicyLabelUpdateFailed_s == null)
			{
				_eventDlcLblPolicyLabelUpdateFailed_s = new ULSEvent_s(259575918u);
			}
			return _eventDlcLblPolicyLabelUpdateFailed_s;
		}
	}

	public static ULSEvent_ssssss eventDlcPolicyUpdateFailed_ssssss
	{
		get
		{
			if (_eventDlcPolicyUpdateFailed_ssssss == null)
			{
				_eventDlcPolicyUpdateFailed_ssssss = new ULSEvent_ssssss(259575919u);
			}
			return _eventDlcPolicyUpdateFailed_ssssss;
		}
	}

	public static ULSEvent_s eventDlcPolicySiteDeleteFailed_s
	{
		get
		{
			if (_eventDlcPolicySiteDeleteFailed_s == null)
			{
				_eventDlcPolicySiteDeleteFailed_s = new ULSEvent_s(259575920u);
			}
			return _eventDlcPolicySiteDeleteFailed_s;
		}
	}

	public static ULSEvent_sss eventDlcCompliancePolSiteProcessFailed_sss
	{
		get
		{
			if (_eventDlcCompliancePolSiteProcessFailed_sss == null)
			{
				_eventDlcCompliancePolSiteProcessFailed_sss = new ULSEvent_sss(259575921u);
			}
			return _eventDlcCompliancePolSiteProcessFailed_sss;
		}
	}

	public static ULSEvent_s eventDlcDarTaskDequeueFailed_s
	{
		get
		{
			if (_eventDlcDarTaskDequeueFailed_s == null)
			{
				_eventDlcDarTaskDequeueFailed_s = new ULSEvent_s(259575922u);
			}
			return _eventDlcDarTaskDequeueFailed_s;
		}
	}

	public static ULSEvent_sss eventDlcDarTaskProcessingFailed_sss
	{
		get
		{
			if (_eventDlcDarTaskProcessingFailed_sss == null)
			{
				_eventDlcDarTaskProcessingFailed_sss = new ULSEvent_sss(259575923u);
			}
			return _eventDlcDarTaskProcessingFailed_sss;
		}
	}

	public static ULSEvent_sss eventDlcUnifiedPolicySyncTimeExceededError_sss
	{
		get
		{
			if (_eventDlcUnifiedPolicySyncTimeExceededError_sss == null)
			{
				_eventDlcUnifiedPolicySyncTimeExceededError_sss = new ULSEvent_sss(259575924u);
			}
			return _eventDlcUnifiedPolicySyncTimeExceededError_sss;
		}
	}

	public static ULSEvent_sss eventDlcUnifiedPolicySyncPermanentError_sss
	{
		get
		{
			if (_eventDlcUnifiedPolicySyncPermanentError_sss == null)
			{
				_eventDlcUnifiedPolicySyncPermanentError_sss = new ULSEvent_sss(259575925u);
			}
			return _eventDlcUnifiedPolicySyncPermanentError_sss;
		}
	}

	public static ULSEvent_sss eventDlcUnifiedPolicySyncPermanentStatusPublishError_sss
	{
		get
		{
			if (_eventDlcUnifiedPolicySyncPermanentStatusPublishError_sss == null)
			{
				_eventDlcUnifiedPolicySyncPermanentStatusPublishError_sss = new ULSEvent_sss(259575926u);
			}
			return _eventDlcUnifiedPolicySyncPermanentStatusPublishError_sss;
		}
	}

	public static ULSEvent_sssss eventDlcCompliancePlaformProcessingError_sssss
	{
		get
		{
			if (_eventDlcCompliancePlaformProcessingError_sssss == null)
			{
				_eventDlcCompliancePlaformProcessingError_sssss = new ULSEvent_sssss(259575927u);
			}
			return _eventDlcCompliancePlaformProcessingError_sssss;
		}
	}

	public static ULSEvent_sss eventDlcUnifiedDlpPolicyApplicationDlpGenericError_sss
	{
		get
		{
			if (_eventDlcUnifiedDlpPolicyApplicationDlpGenericError_sss == null)
			{
				_eventDlcUnifiedDlpPolicyApplicationDlpGenericError_sss = new ULSEvent_sss(259575928u);
			}
			return _eventDlcUnifiedDlpPolicyApplicationDlpGenericError_sss;
		}
	}

	public static ULSEvent_sss eventDlcUnifiedDlpPolicyApplicationDlpPolicyLoadingError_sss
	{
		get
		{
			if (_eventDlcUnifiedDlpPolicyApplicationDlpPolicyLoadingError_sss == null)
			{
				_eventDlcUnifiedDlpPolicyApplicationDlpPolicyLoadingError_sss = new ULSEvent_sss(259575929u);
			}
			return _eventDlcUnifiedDlpPolicyApplicationDlpPolicyLoadingError_sss;
		}
	}

	public static ULSEvent_sss eventDlcUnifiedDlpPolicyApplicationDlpPagedReaderQueryError_sss
	{
		get
		{
			if (_eventDlcUnifiedDlpPolicyApplicationDlpPagedReaderQueryError_sss == null)
			{
				_eventDlcUnifiedDlpPolicyApplicationDlpPagedReaderQueryError_sss = new ULSEvent_sss(259575930u);
			}
			return _eventDlcUnifiedDlpPolicyApplicationDlpPagedReaderQueryError_sss;
		}
	}

	public static ULSEvent_sss eventDlcUnifiedDlpPolicyApplicationDlpItemProcessingError_sss
	{
		get
		{
			if (_eventDlcUnifiedDlpPolicyApplicationDlpItemProcessingError_sss == null)
			{
				_eventDlcUnifiedDlpPolicyApplicationDlpItemProcessingError_sss = new ULSEvent_sss(259575931u);
			}
			return _eventDlcUnifiedDlpPolicyApplicationDlpItemProcessingError_sss;
		}
	}

	public static ULSEvent_sss eventDlcDarTaskMaintenanceFixWorkItem_sss
	{
		get
		{
			if (_eventDlcDarTaskMaintenanceFixWorkItem_sss == null)
			{
				_eventDlcDarTaskMaintenanceFixWorkItem_sss = new ULSEvent_sss(259575932u);
			}
			return _eventDlcDarTaskMaintenanceFixWorkItem_sss;
		}
	}

	public static ULSEvent_s eventDlcUnifiedPolicySyncNotificationEnqueueError_s
	{
		get
		{
			if (_eventDlcUnifiedPolicySyncNotificationEnqueueError_s == null)
			{
				_eventDlcUnifiedPolicySyncNotificationEnqueueError_s = new ULSEvent_s(259575933u);
			}
			return _eventDlcUnifiedPolicySyncNotificationEnqueueError_s;
		}
	}

	public static ULSEvent_sss eventDlcUnifiedPolicyWorkItemEnqueueError_sss
	{
		get
		{
			if (_eventDlcUnifiedPolicyWorkItemEnqueueError_sss == null)
			{
				_eventDlcUnifiedPolicyWorkItemEnqueueError_sss = new ULSEvent_sss(259575934u);
			}
			return _eventDlcUnifiedPolicyWorkItemEnqueueError_sss;
		}
	}

	public static ULSEvent_sss eventDlcTaskGeneratorError_sss
	{
		get
		{
			if (_eventDlcTaskGeneratorError_sss == null)
			{
				_eventDlcTaskGeneratorError_sss = new ULSEvent_sss(259575935u);
			}
			return _eventDlcTaskGeneratorError_sss;
		}
	}

	public static ULSEvent_ssss eventDlcUnifiedDlpPolicyPrerequisiteError_ssss
	{
		get
		{
			if (_eventDlcUnifiedDlpPolicyPrerequisiteError_ssss == null)
			{
				_eventDlcUnifiedDlpPolicyPrerequisiteError_ssss = new ULSEvent_ssss(259575936u);
			}
			return _eventDlcUnifiedDlpPolicyPrerequisiteError_ssss;
		}
	}

	public static ULSEvent_ssss eventDlcHoldValidationInconsistentHoldsError_ssss
	{
		get
		{
			if (_eventDlcHoldValidationInconsistentHoldsError_ssss == null)
			{
				_eventDlcHoldValidationInconsistentHoldsError_ssss = new ULSEvent_ssss(259575937u);
			}
			return _eventDlcHoldValidationInconsistentHoldsError_ssss;
		}
	}

	public static ULSEvent_ssss eventDlcHoldValidationFailedError_ssss
	{
		get
		{
			if (_eventDlcHoldValidationFailedError_ssss == null)
			{
				_eventDlcHoldValidationFailedError_ssss = new ULSEvent_ssss(259575938u);
			}
			return _eventDlcHoldValidationFailedError_ssss;
		}
	}

	public static ULSEvent_s eventEduServerProfileServiceError
	{
		get
		{
			if (_eventEduServerProfileServiceError == null)
			{
				_eventEduServerProfileServiceError = new ULSEvent_s(194285568u);
			}
			return _eventEduServerProfileServiceError;
		}
	}

	public static ULSEvent_s eventEduServerExchangeWebServiceCommunicationFailed
	{
		get
		{
			if (_eventEduServerExchangeWebServiceCommunicationFailed == null)
			{
				_eventEduServerExchangeWebServiceCommunicationFailed = new ULSEvent_s(194285569u);
			}
			return _eventEduServerExchangeWebServiceCommunicationFailed;
		}
	}

	public static ULSEvent_s eventEduServerLoadConfigurationSettingsFailed
	{
		get
		{
			if (_eventEduServerLoadConfigurationSettingsFailed == null)
			{
				_eventEduServerLoadConfigurationSettingsFailed = new ULSEvent_s(194285570u);
			}
			return _eventEduServerLoadConfigurationSettingsFailed;
		}
	}

	public static ULSEvent_s eventEduServerLyncServiceCommunicationFailed
	{
		get
		{
			if (_eventEduServerLyncServiceCommunicationFailed == null)
			{
				_eventEduServerLyncServiceCommunicationFailed = new ULSEvent_s(194285571u);
			}
			return _eventEduServerLyncServiceCommunicationFailed;
		}
	}

	public static ULSEvent_ss eventEduServerSiteProvisioningFailed
	{
		get
		{
			if (_eventEduServerSiteProvisioningFailed == null)
			{
				_eventEduServerSiteProvisioningFailed = new ULSEvent_ss(194285572u);
			}
			return _eventEduServerSiteProvisioningFailed;
		}
	}

	public static ULSEvent_s eventEduServerServicesMemoryAllocationFailed
	{
		get
		{
			if (_eventEduServerServicesMemoryAllocationFailed == null)
			{
				_eventEduServerServicesMemoryAllocationFailed = new ULSEvent_s(194285573u);
			}
			return _eventEduServerServicesMemoryAllocationFailed;
		}
	}

	public static ULSEvent_s eventEduServerUnexpectedDataAccessLayerFailure
	{
		get
		{
			if (_eventEduServerUnexpectedDataAccessLayerFailure == null)
			{
				_eventEduServerUnexpectedDataAccessLayerFailure = new ULSEvent_s(194285574u);
			}
			return _eventEduServerUnexpectedDataAccessLayerFailure;
		}
	}

	public static ULSEvent_s eventEduServerEmailNotificationDeliveryFailed
	{
		get
		{
			if (_eventEduServerEmailNotificationDeliveryFailed == null)
			{
				_eventEduServerEmailNotificationDeliveryFailed = new ULSEvent_s(194285575u);
			}
			return _eventEduServerEmailNotificationDeliveryFailed;
		}
	}

	public static ULSEvent_s eventEduServerUnexpectedTimerJobProcessingFailure
	{
		get
		{
			if (_eventEduServerUnexpectedTimerJobProcessingFailure == null)
			{
				_eventEduServerUnexpectedTimerJobProcessingFailure = new ULSEvent_s(194285576u);
			}
			return _eventEduServerUnexpectedTimerJobProcessingFailure;
		}
	}

	public static ULSEvent_s eventEduServerUserProfileLimitReached
	{
		get
		{
			if (_eventEduServerUserProfileLimitReached == null)
			{
				_eventEduServerUserProfileLimitReached = new ULSEvent_s(194285577u);
			}
			return _eventEduServerUserProfileLimitReached;
		}
	}

	public static ULSEvent_sssssss eventIpfsRemovalFailed
	{
		get
		{
			if (_eventIpfsRemovalFailed == null)
			{
				_eventIpfsRemovalFailed = new ULSEvent_sssssss(171216896u);
			}
			return _eventIpfsRemovalFailed;
		}
	}

	public static ULSEvent_ssssss eventIpfsConvertedDataVersionMismatch
	{
		get
		{
			if (_eventIpfsConvertedDataVersionMismatch == null)
			{
				_eventIpfsConvertedDataVersionMismatch = new ULSEvent_ssssss(171216897u);
			}
			return _eventIpfsConvertedDataVersionMismatch;
		}
	}

	public static ULSEvent_sssssss eventIpfsBusinessLogicFailed
	{
		get
		{
			if (_eventIpfsBusinessLogicFailed == null)
			{
				_eventIpfsBusinessLogicFailed = new ULSEvent_sssssss(171216898u);
			}
			return _eventIpfsBusinessLogicFailed;
		}
	}

	public static ULSEvent_sssss eventIpfsCalculationsExceededStackDepth
	{
		get
		{
			if (_eventIpfsCalculationsExceededStackDepth == null)
			{
				_eventIpfsCalculationsExceededStackDepth = new ULSEvent_sssss(171216899u);
			}
			return _eventIpfsCalculationsExceededStackDepth;
		}
	}

	public static ULSEvent_sssss eventIpfsRulesExceededStackDepth
	{
		get
		{
			if (_eventIpfsRulesExceededStackDepth == null)
			{
				_eventIpfsRulesExceededStackDepth = new ULSEvent_sssss(171216900u);
			}
			return _eventIpfsRulesExceededStackDepth;
		}
	}

	public static ULSEvent_sssss eventIpfsBusinessLogicExceededReentrantCount
	{
		get
		{
			if (_eventIpfsBusinessLogicExceededReentrantCount == null)
			{
				_eventIpfsBusinessLogicExceededReentrantCount = new ULSEvent_sssss(171216901u);
			}
			return _eventIpfsBusinessLogicExceededReentrantCount;
		}
	}

	public static ULSEvent_sssssss eventIpfsBusinessLogicExceededTimeout
	{
		get
		{
			if (_eventIpfsBusinessLogicExceededTimeout == null)
			{
				_eventIpfsBusinessLogicExceededTimeout = new ULSEvent_sssssss(171216902u);
			}
			return _eventIpfsBusinessLogicExceededTimeout;
		}
	}

	public static ULSEvent_sssssss eventIpfsBusinessLogicOutOfMemory
	{
		get
		{
			if (_eventIpfsBusinessLogicOutOfMemory == null)
			{
				_eventIpfsBusinessLogicOutOfMemory = new ULSEvent_sssssss(171216903u);
			}
			return _eventIpfsBusinessLogicOutOfMemory;
		}
	}

	public static ULSEvent_sssssss eventIpfsBusinessLogicLoadException
	{
		get
		{
			if (_eventIpfsBusinessLogicLoadException == null)
			{
				_eventIpfsBusinessLogicLoadException = new ULSEvent_sssssss(171216904u);
			}
			return _eventIpfsBusinessLogicLoadException;
		}
	}

	public static ULSEvent_ssss eventIpfsSsoPTAttempted
	{
		get
		{
			if (_eventIpfsSsoPTAttempted == null)
			{
				_eventIpfsSsoPTAttempted = new ULSEvent_ssss(171216905u);
			}
			return _eventIpfsSsoPTAttempted;
		}
	}

	public static ULSEvent_ssss eventIpfsSsoLogonAttempted
	{
		get
		{
			if (_eventIpfsSsoLogonAttempted == null)
			{
				_eventIpfsSsoLogonAttempted = new ULSEvent_ssss(171216906u);
			}
			return _eventIpfsSsoLogonAttempted;
		}
	}

	public static ULSEvent_sssssss eventIpfsExceptionAsError
	{
		get
		{
			if (_eventIpfsExceptionAsError == null)
			{
				_eventIpfsExceptionAsError = new ULSEvent_sssssss(171216907u);
			}
			return _eventIpfsExceptionAsError;
		}
	}

	public static ULSEvent_sssssss eventIpfsExceptionAsWarning
	{
		get
		{
			if (_eventIpfsExceptionAsWarning == null)
			{
				_eventIpfsExceptionAsWarning = new ULSEvent_sssssss(171216908u);
			}
			return _eventIpfsExceptionAsWarning;
		}
	}

	public static ULSEvent_sssss eventIpfsWebFilesListLoadFailed
	{
		get
		{
			if (_eventIpfsWebFilesListLoadFailed == null)
			{
				_eventIpfsWebFilesListLoadFailed = new ULSEvent_sssss(171216909u);
			}
			return _eventIpfsWebFilesListLoadFailed;
		}
	}

	public static ULSEvent_sssss eventIpfsInvalidEventLog
	{
		get
		{
			if (_eventIpfsInvalidEventLog == null)
			{
				_eventIpfsInvalidEventLog = new ULSEvent_sssss(171216910u);
			}
			return _eventIpfsInvalidEventLog;
		}
	}

	public static ULSEvent_sssssss eventIpfsPostbackFailure
	{
		get
		{
			if (_eventIpfsPostbackFailure == null)
			{
				_eventIpfsPostbackFailure = new ULSEvent_sssssss(171216911u);
			}
			return _eventIpfsPostbackFailure;
		}
	}

	public static ULSEvent_sssssssss eventIpfsDataAdapterQueryFailure
	{
		get
		{
			if (_eventIpfsDataAdapterQueryFailure == null)
			{
				_eventIpfsDataAdapterQueryFailure = new ULSEvent_sssssssss(171216912u);
			}
			return _eventIpfsDataAdapterQueryFailure;
		}
	}

	public static ULSEvent_sssssss eventIpfsDataAdapterSubmitFailure
	{
		get
		{
			if (_eventIpfsDataAdapterSubmitFailure == null)
			{
				_eventIpfsDataAdapterSubmitFailure = new ULSEvent_sssssss(171216913u);
			}
			return _eventIpfsDataAdapterSubmitFailure;
		}
	}

	public static ULSEvent_ssssssss eventIpfsActivationFailed
	{
		get
		{
			if (_eventIpfsActivationFailed == null)
			{
				_eventIpfsActivationFailed = new ULSEvent_ssssssss(171216914u);
			}
			return _eventIpfsActivationFailed;
		}
	}

	public static ULSEvent_ssssssss eventIpfsDeactivationFailed
	{
		get
		{
			if (_eventIpfsDeactivationFailed == null)
			{
				_eventIpfsDeactivationFailed = new ULSEvent_ssssssss(171216915u);
			}
			return _eventIpfsDeactivationFailed;
		}
	}

	public static ULSEvent_ssssss eventIpfsConflictingAssemblyIdentitiesFound
	{
		get
		{
			if (_eventIpfsConflictingAssemblyIdentitiesFound == null)
			{
				_eventIpfsConflictingAssemblyIdentitiesFound = new ULSEvent_ssssss(171216916u);
			}
			return _eventIpfsConflictingAssemblyIdentitiesFound;
		}
	}

	public static ULSEvent_ssssss eventIpfsNonSerializableBusinessLogic
	{
		get
		{
			if (_eventIpfsNonSerializableBusinessLogic == null)
			{
				_eventIpfsNonSerializableBusinessLogic = new ULSEvent_ssssss(171216917u);
			}
			return _eventIpfsNonSerializableBusinessLogic;
		}
	}

	public static ULSEvent_sssssss eventIpfsDoSPostbacksPerSession
	{
		get
		{
			if (_eventIpfsDoSPostbacksPerSession == null)
			{
				_eventIpfsDoSPostbacksPerSession = new ULSEvent_sssssss(171216918u);
			}
			return _eventIpfsDoSPostbacksPerSession;
		}
	}

	public static ULSEvent_sssssss eventIpfsDoSActionsPerPostback
	{
		get
		{
			if (_eventIpfsDoSActionsPerPostback == null)
			{
				_eventIpfsDoSActionsPerPostback = new ULSEvent_sssssss(171216919u);
			}
			return _eventIpfsDoSActionsPerPostback;
		}
	}

	public static ULSEvent_sss eventIpfsUnexpectedSessionStateVersion
	{
		get
		{
			if (_eventIpfsUnexpectedSessionStateVersion == null)
			{
				_eventIpfsUnexpectedSessionStateVersion = new ULSEvent_sss(171216920u);
			}
			return _eventIpfsUnexpectedSessionStateVersion;
		}
	}

	public static ULSEvent_ssssssss eventIpfsDataAdapterSecurityErrorSubmit
	{
		get
		{
			if (_eventIpfsDataAdapterSecurityErrorSubmit == null)
			{
				_eventIpfsDataAdapterSecurityErrorSubmit = new ULSEvent_ssssssss(171216921u);
			}
			return _eventIpfsDataAdapterSecurityErrorSubmit;
		}
	}

	public static ULSEvent_ eventIpfsSolutionCacheChurning
	{
		get
		{
			if (_eventIpfsSolutionCacheChurning == null)
			{
				_eventIpfsSolutionCacheChurning = new ULSEvent_(171216922u);
			}
			return _eventIpfsSolutionCacheChurning;
		}
	}

	public static ULSEvent_sssssssss eventIpfsDataAdapterSecurityErrorQuery
	{
		get
		{
			if (_eventIpfsDataAdapterSecurityErrorQuery == null)
			{
				_eventIpfsDataAdapterSecurityErrorQuery = new ULSEvent_sssssssss(171216923u);
			}
			return _eventIpfsDataAdapterSecurityErrorQuery;
		}
	}

	public static ULSEvent_sssssss eventIpfsSolutionLoadFailure
	{
		get
		{
			if (_eventIpfsSolutionLoadFailure == null)
			{
				_eventIpfsSolutionLoadFailure = new ULSEvent_sssssss(171216924u);
			}
			return _eventIpfsSolutionLoadFailure;
		}
	}

	public static ULSEvent_sssssss eventIpfsDoSSessionStateSize
	{
		get
		{
			if (_eventIpfsDoSSessionStateSize == null)
			{
				_eventIpfsDoSSessionStateSize = new ULSEvent_sssssss(171216925u);
			}
			return _eventIpfsDoSSessionStateSize;
		}
	}

	public static ULSEvent_s eventLinkReplaceDigSigForm
	{
		get
		{
			if (_eventLinkReplaceDigSigForm == null)
			{
				_eventLinkReplaceDigSigForm = new ULSEvent_s(171216926u);
			}
			return _eventLinkReplaceDigSigForm;
		}
	}

	public static ULSEvent_s eventLinkReplaceIRMForm
	{
		get
		{
			if (_eventLinkReplaceIRMForm == null)
			{
				_eventLinkReplaceIRMForm = new ULSEvent_s(171216927u);
			}
			return _eventLinkReplaceIRMForm;
		}
	}

	public static ULSEvent_ssssss eventIpfsDataConnectionTimeout
	{
		get
		{
			if (_eventIpfsDataConnectionTimeout == null)
			{
				_eventIpfsDataConnectionTimeout = new ULSEvent_ssssss(171216928u);
			}
			return _eventIpfsDataConnectionTimeout;
		}
	}

	public static ULSEvent_ssssss eventIpfsDataConnectionResponseSize
	{
		get
		{
			if (_eventIpfsDataConnectionResponseSize == null)
			{
				_eventIpfsDataConnectionResponseSize = new ULSEvent_ssssss(171216929u);
			}
			return _eventIpfsDataConnectionResponseSize;
		}
	}

	public static ULSEvent_ssssss eventIpfsDataConnectionRoundTrip
	{
		get
		{
			if (_eventIpfsDataConnectionRoundTrip == null)
			{
				_eventIpfsDataConnectionRoundTrip = new ULSEvent_ssssss(171216930u);
			}
			return _eventIpfsDataConnectionRoundTrip;
		}
	}

	public static ULSEvent_ssssss eventIpfsFormLoadTimeExceedsMax
	{
		get
		{
			if (_eventIpfsFormLoadTimeExceedsMax == null)
			{
				_eventIpfsFormLoadTimeExceedsMax = new ULSEvent_ssssss(171216931u);
			}
			return _eventIpfsFormLoadTimeExceedsMax;
		}
	}

	public static ULSEvent_ eventIpfsStateServiceMisconfigured
	{
		get
		{
			if (_eventIpfsStateServiceMisconfigured == null)
			{
				_eventIpfsStateServiceMisconfigured = new ULSEvent_(171216932u);
			}
			return _eventIpfsStateServiceMisconfigured;
		}
	}

	public static ULSEvent_ssss eventIpfsMissingAdminForm
	{
		get
		{
			if (_eventIpfsMissingAdminForm == null)
			{
				_eventIpfsMissingAdminForm = new ULSEvent_ssss(171216933u);
			}
			return _eventIpfsMissingAdminForm;
		}
	}

	public static ULSEvent_s eventPpsUnmappedError_s
	{
		get
		{
			if (_eventPpsUnmappedError_s == null)
			{
				_eventPpsUnmappedError_s = new ULSEvent_s(175951872u);
			}
			return _eventPpsUnmappedError_s;
		}
	}

	public static ULSEvent_s eventPpsUnmappedWarning_s
	{
		get
		{
			if (_eventPpsUnmappedWarning_s == null)
			{
				_eventPpsUnmappedWarning_s = new ULSEvent_s(175951873u);
			}
			return _eventPpsUnmappedWarning_s;
		}
	}

	public static ULSEvent_s eventPpsUnmappedInformational_s
	{
		get
		{
			if (_eventPpsUnmappedInformational_s == null)
			{
				_eventPpsUnmappedInformational_s = new ULSEvent_s(175951874u);
			}
			return _eventPpsUnmappedInformational_s;
		}
	}

	public static ULSEvent_is eventPpsUnexpectedError_ds
	{
		get
		{
			if (_eventPpsUnexpectedError_ds == null)
			{
				_eventPpsUnexpectedError_ds = new ULSEvent_is(175951875u);
			}
			return _eventPpsUnexpectedError_ds;
		}
	}

	public static ULSEvent_ eventPpsSharedAccountMisconfigured
	{
		get
		{
			if (_eventPpsSharedAccountMisconfigured == null)
			{
				_eventPpsSharedAccountMisconfigured = new ULSEvent_(175951876u);
			}
			return _eventPpsSharedAccountMisconfigured;
		}
	}

	public static ULSEvent_ss eventPpsDataSourceSharedAccountMisconfigured_ss
	{
		get
		{
			if (_eventPpsDataSourceSharedAccountMisconfigured_ss == null)
			{
				_eventPpsDataSourceSharedAccountMisconfigured_ss = new ULSEvent_ss(175951877u);
			}
			return _eventPpsDataSourceSharedAccountMisconfigured_ss;
		}
	}

	public static ULSEvent_ssss eventPpsDataSourceUnsupportedSQL2000_ssss
	{
		get
		{
			if (_eventPpsDataSourceUnsupportedSQL2000_ssss == null)
			{
				_eventPpsDataSourceUnsupportedSQL2000_ssss = new ULSEvent_ssss(175951878u);
			}
			return _eventPpsDataSourceUnsupportedSQL2000_ssss;
		}
	}

	public static ULSEvent_sssss eventPpsDataSourceServerNotFoundUser_sssss
	{
		get
		{
			if (_eventPpsDataSourceServerNotFoundUser_sssss == null)
			{
				_eventPpsDataSourceServerNotFoundUser_sssss = new ULSEvent_sssss(175951879u);
			}
			return _eventPpsDataSourceServerNotFoundUser_sssss;
		}
	}

	public static ULSEvent_ssssss eventPpsDataSourceDatabaseNotFoundUser_ssssss
	{
		get
		{
			if (_eventPpsDataSourceDatabaseNotFoundUser_ssssss == null)
			{
				_eventPpsDataSourceDatabaseNotFoundUser_ssssss = new ULSEvent_ssssss(175951880u);
			}
			return _eventPpsDataSourceDatabaseNotFoundUser_ssssss;
		}
	}

	public static ULSEvent_sssssss eventPpsDataSourceCubeNotFoundUser_sssssss
	{
		get
		{
			if (_eventPpsDataSourceCubeNotFoundUser_sssssss == null)
			{
				_eventPpsDataSourceCubeNotFoundUser_sssssss = new ULSEvent_sssssss(175951881u);
			}
			return _eventPpsDataSourceCubeNotFoundUser_sssssss;
		}
	}

	public static ULSEvent_sssss eventPpsDataSourceServerNotFoundShared_sssss
	{
		get
		{
			if (_eventPpsDataSourceServerNotFoundShared_sssss == null)
			{
				_eventPpsDataSourceServerNotFoundShared_sssss = new ULSEvent_sssss(175951882u);
			}
			return _eventPpsDataSourceServerNotFoundShared_sssss;
		}
	}

	public static ULSEvent_ssssss eventPpsDataSourceDatabaseNotFoundShared_ssssss
	{
		get
		{
			if (_eventPpsDataSourceDatabaseNotFoundShared_ssssss == null)
			{
				_eventPpsDataSourceDatabaseNotFoundShared_ssssss = new ULSEvent_ssssss(175951883u);
			}
			return _eventPpsDataSourceDatabaseNotFoundShared_ssssss;
		}
	}

	public static ULSEvent_sssssss eventPpsDataSourceCubeNotFoundShared_sssssss
	{
		get
		{
			if (_eventPpsDataSourceCubeNotFoundShared_sssssss == null)
			{
				_eventPpsDataSourceCubeNotFoundShared_sssssss = new ULSEvent_sssssss(175951884u);
			}
			return _eventPpsDataSourceCubeNotFoundShared_sssssss;
		}
	}

	public static ULSEvent_sss eventPpsStoreCreateFailedListAccess_sss
	{
		get
		{
			if (_eventPpsStoreCreateFailedListAccess_sss == null)
			{
				_eventPpsStoreCreateFailedListAccess_sss = new ULSEvent_sss(175951885u);
			}
			return _eventPpsStoreCreateFailedListAccess_sss;
		}
	}

	public static ULSEvent_sss eventPpsStoreReadFailedListAccess_sss
	{
		get
		{
			if (_eventPpsStoreReadFailedListAccess_sss == null)
			{
				_eventPpsStoreReadFailedListAccess_sss = new ULSEvent_sss(175951886u);
			}
			return _eventPpsStoreReadFailedListAccess_sss;
		}
	}

	public static ULSEvent_sss eventPpsStoreUpdateFailedListAccess_sss
	{
		get
		{
			if (_eventPpsStoreUpdateFailedListAccess_sss == null)
			{
				_eventPpsStoreUpdateFailedListAccess_sss = new ULSEvent_sss(175951887u);
			}
			return _eventPpsStoreUpdateFailedListAccess_sss;
		}
	}

	public static ULSEvent_sss eventPpsStoreDeleteFailedListAccess_sss
	{
		get
		{
			if (_eventPpsStoreDeleteFailedListAccess_sss == null)
			{
				_eventPpsStoreDeleteFailedListAccess_sss = new ULSEvent_sss(175951888u);
			}
			return _eventPpsStoreDeleteFailedListAccess_sss;
		}
	}

	public static ULSEvent_sss eventPpsStoreCreateFailed_sss
	{
		get
		{
			if (_eventPpsStoreCreateFailed_sss == null)
			{
				_eventPpsStoreCreateFailed_sss = new ULSEvent_sss(175951889u);
			}
			return _eventPpsStoreCreateFailed_sss;
		}
	}

	public static ULSEvent_sss eventPpsStoreReadFailed_sss
	{
		get
		{
			if (_eventPpsStoreReadFailed_sss == null)
			{
				_eventPpsStoreReadFailed_sss = new ULSEvent_sss(175951890u);
			}
			return _eventPpsStoreReadFailed_sss;
		}
	}

	public static ULSEvent_sss eventPpsStoreUpdateFailed_sss
	{
		get
		{
			if (_eventPpsStoreUpdateFailed_sss == null)
			{
				_eventPpsStoreUpdateFailed_sss = new ULSEvent_sss(175951891u);
			}
			return _eventPpsStoreUpdateFailed_sss;
		}
	}

	public static ULSEvent_sss eventPpsStoreDeleteFailed_sss
	{
		get
		{
			if (_eventPpsStoreDeleteFailed_sss == null)
			{
				_eventPpsStoreDeleteFailed_sss = new ULSEvent_sss(175951892u);
			}
			return _eventPpsStoreDeleteFailed_sss;
		}
	}

	public static ULSEvent_sss eventPpsStoreReportFailedListType_sss
	{
		get
		{
			if (_eventPpsStoreReportFailedListType_sss == null)
			{
				_eventPpsStoreReportFailedListType_sss = new ULSEvent_sss(175951893u);
			}
			return _eventPpsStoreReportFailedListType_sss;
		}
	}

	public static ULSEvent_sss eventPpsStoreScorecardFailedListType_sss
	{
		get
		{
			if (_eventPpsStoreScorecardFailedListType_sss == null)
			{
				_eventPpsStoreScorecardFailedListType_sss = new ULSEvent_sss(175951894u);
			}
			return _eventPpsStoreScorecardFailedListType_sss;
		}
	}

	public static ULSEvent_sss eventPpsStoreKpiFailedListType_sss
	{
		get
		{
			if (_eventPpsStoreKpiFailedListType_sss == null)
			{
				_eventPpsStoreKpiFailedListType_sss = new ULSEvent_sss(175951895u);
			}
			return _eventPpsStoreKpiFailedListType_sss;
		}
	}

	public static ULSEvent_sss eventPpsStoreFilterFailedListType_sss
	{
		get
		{
			if (_eventPpsStoreFilterFailedListType_sss == null)
			{
				_eventPpsStoreFilterFailedListType_sss = new ULSEvent_sss(175951896u);
			}
			return _eventPpsStoreFilterFailedListType_sss;
		}
	}

	public static ULSEvent_sss eventPpsStoreDashboardFailedListType_sss
	{
		get
		{
			if (_eventPpsStoreDashboardFailedListType_sss == null)
			{
				_eventPpsStoreDashboardFailedListType_sss = new ULSEvent_sss(175951897u);
			}
			return _eventPpsStoreDashboardFailedListType_sss;
		}
	}

	public static ULSEvent_sss eventPpsStoreIndicatorFailedListType_sss
	{
		get
		{
			if (_eventPpsStoreIndicatorFailedListType_sss == null)
			{
				_eventPpsStoreIndicatorFailedListType_sss = new ULSEvent_sss(175951898u);
			}
			return _eventPpsStoreIndicatorFailedListType_sss;
		}
	}

	public static ULSEvent_sss eventPpsStoreDataSourceFailedListType_sss
	{
		get
		{
			if (_eventPpsStoreDataSourceFailedListType_sss == null)
			{
				_eventPpsStoreDataSourceFailedListType_sss = new ULSEvent_sss(175951899u);
			}
			return _eventPpsStoreDataSourceFailedListType_sss;
		}
	}

	public static ULSEvent_sss eventPpsStoreUnknownFailedListType_sss
	{
		get
		{
			if (_eventPpsStoreUnknownFailedListType_sss == null)
			{
				_eventPpsStoreUnknownFailedListType_sss = new ULSEvent_sss(175951900u);
			}
			return _eventPpsStoreUnknownFailedListType_sss;
		}
	}

	public static ULSEvent_ssss eventPpsStoreCreateFailedNameCollision_ssss
	{
		get
		{
			if (_eventPpsStoreCreateFailedNameCollision_ssss == null)
			{
				_eventPpsStoreCreateFailedNameCollision_ssss = new ULSEvent_ssss(175951901u);
			}
			return _eventPpsStoreCreateFailedNameCollision_ssss;
		}
	}

	public static ULSEvent_ssss eventPpsStoreUpdateFailedNameCollision_ssss
	{
		get
		{
			if (_eventPpsStoreUpdateFailedNameCollision_ssss == null)
			{
				_eventPpsStoreUpdateFailedNameCollision_ssss = new ULSEvent_ssss(175951902u);
			}
			return _eventPpsStoreUpdateFailedNameCollision_ssss;
		}
	}

	public static ULSEvent_ eventPpsServiceApplicationNotConfiguredForWebApplication
	{
		get
		{
			if (_eventPpsServiceApplicationNotConfiguredForWebApplication == null)
			{
				_eventPpsServiceApplicationNotConfiguredForWebApplication = new ULSEvent_(175951903u);
			}
			return _eventPpsServiceApplicationNotConfiguredForWebApplication;
		}
	}

	public static ULSEvent_ eventPpsStoreCannotConnectToDB
	{
		get
		{
			if (_eventPpsStoreCannotConnectToDB == null)
			{
				_eventPpsStoreCannotConnectToDB = new ULSEvent_(175951904u);
			}
			return _eventPpsStoreCannotConnectToDB;
		}
	}

	public static ULSEvent_ssssss eventPpsTrustedLocationAdded_ssssss
	{
		get
		{
			if (_eventPpsTrustedLocationAdded_ssssss == null)
			{
				_eventPpsTrustedLocationAdded_ssssss = new ULSEvent_ssssss(175951905u);
			}
			return _eventPpsTrustedLocationAdded_ssssss;
		}
	}

	public static ULSEvent_ssssss eventPpsTrustedLocationDeleted_ssssss
	{
		get
		{
			if (_eventPpsTrustedLocationDeleted_ssssss == null)
			{
				_eventPpsTrustedLocationDeleted_ssssss = new ULSEvent_ssssss(175951906u);
			}
			return _eventPpsTrustedLocationDeleted_ssssss;
		}
	}

	public static ULSEvent_ssss eventPpsDataSourceCannotGetWindowsIdentity_ssss
	{
		get
		{
			if (_eventPpsDataSourceCannotGetWindowsIdentity_ssss == null)
			{
				_eventPpsDataSourceCannotGetWindowsIdentity_ssss = new ULSEvent_ssss(175951907u);
			}
			return _eventPpsDataSourceCannotGetWindowsIdentity_ssss;
		}
	}

	public static ULSEvent_sss eventPpsDataSourceCannotGetWindowsIdentityForNonWindowsClaim_sss
	{
		get
		{
			if (_eventPpsDataSourceCannotGetWindowsIdentityForNonWindowsClaim_sss == null)
			{
				_eventPpsDataSourceCannotGetWindowsIdentityForNonWindowsClaim_sss = new ULSEvent_sss(175951908u);
			}
			return _eventPpsDataSourceCannotGetWindowsIdentityForNonWindowsClaim_sss;
		}
	}

	public static ULSEvent_ eventPpsServiceApplicationProxyThreadAborted
	{
		get
		{
			if (_eventPpsServiceApplicationProxyThreadAborted == null)
			{
				_eventPpsServiceApplicationProxyThreadAborted = new ULSEvent_(175951909u);
			}
			return _eventPpsServiceApplicationProxyThreadAborted;
		}
	}

	public static ULSEvent_s eventPpsServiceApplicationUnavailable_s
	{
		get
		{
			if (_eventPpsServiceApplicationUnavailable_s == null)
			{
				_eventPpsServiceApplicationUnavailable_s = new ULSEvent_s(175951910u);
			}
			return _eventPpsServiceApplicationUnavailable_s;
		}
	}

	public static ULSEvent_s eventPpsServiceProcIdChanged_UpdateTargetAppFailed_s
	{
		get
		{
			if (_eventPpsServiceProcIdChanged_UpdateTargetAppFailed_s == null)
			{
				_eventPpsServiceProcIdChanged_UpdateTargetAppFailed_s = new ULSEvent_s(175951911u);
			}
			return _eventPpsServiceProcIdChanged_UpdateTargetAppFailed_s;
		}
	}

	public static ULSEvent_s eventPpsServiceGetUSAPasswordFailed_s
	{
		get
		{
			if (_eventPpsServiceGetUSAPasswordFailed_s == null)
			{
				_eventPpsServiceGetUSAPasswordFailed_s = new ULSEvent_s(175951912u);
			}
			return _eventPpsServiceGetUSAPasswordFailed_s;
		}
	}

	public static ULSEvent_ss eventPpsServiceSetUSAPasswordFailedDetails_ss
	{
		get
		{
			if (_eventPpsServiceSetUSAPasswordFailedDetails_ss == null)
			{
				_eventPpsServiceSetUSAPasswordFailedDetails_ss = new ULSEvent_ss(175951913u);
			}
			return _eventPpsServiceSetUSAPasswordFailedDetails_ss;
		}
	}

	public static ULSEvent_s eventPpsGetSecureStoreProxyFailed_s
	{
		get
		{
			if (_eventPpsGetSecureStoreProxyFailed_s == null)
			{
				_eventPpsGetSecureStoreProxyFailed_s = new ULSEvent_s(175951914u);
			}
			return _eventPpsGetSecureStoreProxyFailed_s;
		}
	}

	public static ULSEvent_s eventPpsServiceSetUSAPasswordFailed_s
	{
		get
		{
			if (_eventPpsServiceSetUSAPasswordFailed_s == null)
			{
				_eventPpsServiceSetUSAPasswordFailed_s = new ULSEvent_s(175951915u);
			}
			return _eventPpsServiceSetUSAPasswordFailed_s;
		}
	}

	public static ULSEvent_sss eventPpsDataSourceUnsupportedSQL2000Cs_sss
	{
		get
		{
			if (_eventPpsDataSourceUnsupportedSQL2000Cs_sss == null)
			{
				_eventPpsDataSourceUnsupportedSQL2000Cs_sss = new ULSEvent_sss(175951916u);
			}
			return _eventPpsDataSourceUnsupportedSQL2000Cs_sss;
		}
	}

	public static ULSEvent_ssss eventPpsDataSourceServerNotFoundUserCs_ssss
	{
		get
		{
			if (_eventPpsDataSourceServerNotFoundUserCs_ssss == null)
			{
				_eventPpsDataSourceServerNotFoundUserCs_ssss = new ULSEvent_ssss(175951917u);
			}
			return _eventPpsDataSourceServerNotFoundUserCs_ssss;
		}
	}

	public static ULSEvent_ssss eventPpsDataSourceDatabaseNotFoundUserCs_ssss
	{
		get
		{
			if (_eventPpsDataSourceDatabaseNotFoundUserCs_ssss == null)
			{
				_eventPpsDataSourceDatabaseNotFoundUserCs_ssss = new ULSEvent_ssss(175951918u);
			}
			return _eventPpsDataSourceDatabaseNotFoundUserCs_ssss;
		}
	}

	public static ULSEvent_ssss eventPpsDataSourceCubeNotFoundUserCs_ssss
	{
		get
		{
			if (_eventPpsDataSourceCubeNotFoundUserCs_ssss == null)
			{
				_eventPpsDataSourceCubeNotFoundUserCs_ssss = new ULSEvent_ssss(175951919u);
			}
			return _eventPpsDataSourceCubeNotFoundUserCs_ssss;
		}
	}

	public static ULSEvent_ssss eventPpsDataSourceServerNotFoundSharedCs_ssss
	{
		get
		{
			if (_eventPpsDataSourceServerNotFoundSharedCs_ssss == null)
			{
				_eventPpsDataSourceServerNotFoundSharedCs_ssss = new ULSEvent_ssss(175951920u);
			}
			return _eventPpsDataSourceServerNotFoundSharedCs_ssss;
		}
	}

	public static ULSEvent_ssss eventPpsDataSourceDatabaseNotFoundSharedCs_ssss
	{
		get
		{
			if (_eventPpsDataSourceDatabaseNotFoundSharedCs_ssss == null)
			{
				_eventPpsDataSourceDatabaseNotFoundSharedCs_ssss = new ULSEvent_ssss(175951921u);
			}
			return _eventPpsDataSourceDatabaseNotFoundSharedCs_ssss;
		}
	}

	public static ULSEvent_ssss eventPpsDataSourceCubeNotFoundSharedCs_ssss
	{
		get
		{
			if (_eventPpsDataSourceCubeNotFoundSharedCs_ssss == null)
			{
				_eventPpsDataSourceCubeNotFoundSharedCs_ssss = new ULSEvent_ssss(175951922u);
			}
			return _eventPpsDataSourceCubeNotFoundSharedCs_ssss;
		}
	}

	public static ULSEvent_sss eventPpsStoreReportFailedListContentType_sss
	{
		get
		{
			if (_eventPpsStoreReportFailedListContentType_sss == null)
			{
				_eventPpsStoreReportFailedListContentType_sss = new ULSEvent_sss(175951923u);
			}
			return _eventPpsStoreReportFailedListContentType_sss;
		}
	}

	public static ULSEvent_sss eventPpsStoreScorecardFailedListContentType_sss
	{
		get
		{
			if (_eventPpsStoreScorecardFailedListContentType_sss == null)
			{
				_eventPpsStoreScorecardFailedListContentType_sss = new ULSEvent_sss(175951924u);
			}
			return _eventPpsStoreScorecardFailedListContentType_sss;
		}
	}

	public static ULSEvent_sss eventPpsStoreKpiFailedListContentType_sss
	{
		get
		{
			if (_eventPpsStoreKpiFailedListContentType_sss == null)
			{
				_eventPpsStoreKpiFailedListContentType_sss = new ULSEvent_sss(175951925u);
			}
			return _eventPpsStoreKpiFailedListContentType_sss;
		}
	}

	public static ULSEvent_sss eventPpsStoreFilterFailedListContentType_sss
	{
		get
		{
			if (_eventPpsStoreFilterFailedListContentType_sss == null)
			{
				_eventPpsStoreFilterFailedListContentType_sss = new ULSEvent_sss(175951926u);
			}
			return _eventPpsStoreFilterFailedListContentType_sss;
		}
	}

	public static ULSEvent_sss eventPpsStoreDashboardFailedListContentType_sss
	{
		get
		{
			if (_eventPpsStoreDashboardFailedListContentType_sss == null)
			{
				_eventPpsStoreDashboardFailedListContentType_sss = new ULSEvent_sss(175951927u);
			}
			return _eventPpsStoreDashboardFailedListContentType_sss;
		}
	}

	public static ULSEvent_sss eventPpsStoreIndicatorFailedListContentType_sss
	{
		get
		{
			if (_eventPpsStoreIndicatorFailedListContentType_sss == null)
			{
				_eventPpsStoreIndicatorFailedListContentType_sss = new ULSEvent_sss(175951928u);
			}
			return _eventPpsStoreIndicatorFailedListContentType_sss;
		}
	}

	public static ULSEvent_sss eventPpsStoreDataSourceFailedListContentType_sss
	{
		get
		{
			if (_eventPpsStoreDataSourceFailedListContentType_sss == null)
			{
				_eventPpsStoreDataSourceFailedListContentType_sss = new ULSEvent_sss(175951929u);
			}
			return _eventPpsStoreDataSourceFailedListContentType_sss;
		}
	}

	public static ULSEvent_sss eventPpsStoreUnknownFailedListContentType_sss
	{
		get
		{
			if (_eventPpsStoreUnknownFailedListContentType_sss == null)
			{
				_eventPpsStoreUnknownFailedListContentType_sss = new ULSEvent_sss(175951930u);
			}
			return _eventPpsStoreUnknownFailedListContentType_sss;
		}
	}

	public static ULSEvent_ssss eventPpsDataSourceTimeoutSharedCs_ssss
	{
		get
		{
			if (_eventPpsDataSourceTimeoutSharedCs_ssss == null)
			{
				_eventPpsDataSourceTimeoutSharedCs_ssss = new ULSEvent_ssss(175951931u);
			}
			return _eventPpsDataSourceTimeoutSharedCs_ssss;
		}
	}

	public static ULSEvent_ssss eventPpsDataSourceTimeoutUserCs_ssss
	{
		get
		{
			if (_eventPpsDataSourceTimeoutUserCs_ssss == null)
			{
				_eventPpsDataSourceTimeoutUserCs_ssss = new ULSEvent_ssss(175951932u);
			}
			return _eventPpsDataSourceTimeoutUserCs_ssss;
		}
	}

	public static ULSEvent_sssssss eventPpsDataSourceTimeoutUser_sssssss
	{
		get
		{
			if (_eventPpsDataSourceTimeoutUser_sssssss == null)
			{
				_eventPpsDataSourceTimeoutUser_sssssss = new ULSEvent_sssssss(175951933u);
			}
			return _eventPpsDataSourceTimeoutUser_sssssss;
		}
	}

	public static ULSEvent_sssssss eventPpsDataSourceTimeoutShared_sssssss
	{
		get
		{
			if (_eventPpsDataSourceTimeoutShared_sssssss == null)
			{
				_eventPpsDataSourceTimeoutShared_sssssss = new ULSEvent_sssssss(175951934u);
			}
			return _eventPpsDataSourceTimeoutShared_sssssss;
		}
	}

	public static ULSEvent_sss eventPpsServiceSaveTemporaryReportInvalidPermissions_sss
	{
		get
		{
			if (_eventPpsServiceSaveTemporaryReportInvalidPermissions_sss == null)
			{
				_eventPpsServiceSaveTemporaryReportInvalidPermissions_sss = new ULSEvent_sss(175951935u);
			}
			return _eventPpsServiceSaveTemporaryReportInvalidPermissions_sss;
		}
	}

	public static ULSEvent_s eventPpsMaintenanceJobFailure_s
	{
		get
		{
			if (_eventPpsMaintenanceJobFailure_s == null)
			{
				_eventPpsMaintenanceJobFailure_s = new ULSEvent_s(175951936u);
			}
			return _eventPpsMaintenanceJobFailure_s;
		}
	}

	public static ULSEvent_s eventPpsServiceGetTargetAppCredentialsFailed_s
	{
		get
		{
			if (_eventPpsServiceGetTargetAppCredentialsFailed_s == null)
			{
				_eventPpsServiceGetTargetAppCredentialsFailed_s = new ULSEvent_s(175951937u);
			}
			return _eventPpsServiceGetTargetAppCredentialsFailed_s;
		}
	}

	public static ULSEvent_sss eventPpsDataSourceTargetAppMisconfigured_sss
	{
		get
		{
			if (_eventPpsDataSourceTargetAppMisconfigured_sss == null)
			{
				_eventPpsDataSourceTargetAppMisconfigured_sss = new ULSEvent_sss(175951938u);
			}
			return _eventPpsDataSourceTargetAppMisconfigured_sss;
		}
	}

	public static ULSEvent_s eventPpsServiceTargetAppCredentialsFailed_s
	{
		get
		{
			if (_eventPpsServiceTargetAppCredentialsFailed_s == null)
			{
				_eventPpsServiceTargetAppCredentialsFailed_s = new ULSEvent_s(175951939u);
			}
			return _eventPpsServiceTargetAppCredentialsFailed_s;
		}
	}

	public static ULSEvent_s eventPpsServiceTargetAppMissing_s
	{
		get
		{
			if (_eventPpsServiceTargetAppMissing_s == null)
			{
				_eventPpsServiceTargetAppMissing_s = new ULSEvent_s(175951940u);
			}
			return _eventPpsServiceTargetAppMissing_s;
		}
	}

	public static ULSEvent_s eventPpsServiceGetWindowsTargetAppCredentialsFailed_s
	{
		get
		{
			if (_eventPpsServiceGetWindowsTargetAppCredentialsFailed_s == null)
			{
				_eventPpsServiceGetWindowsTargetAppCredentialsFailed_s = new ULSEvent_s(175951941u);
			}
			return _eventPpsServiceGetWindowsTargetAppCredentialsFailed_s;
		}
	}

	public static ULSEvent_xss eventTranslationServicesSqlExceptionEvent
	{
		get
		{
			if (_eventTranslationServicesSqlExceptionEvent == null)
			{
				_eventTranslationServicesSqlExceptionEvent = new ULSEvent_xss(210407424u);
			}
			return _eventTranslationServicesSqlExceptionEvent;
		}
	}

	public static ULSEvent_sss eventTranslationServicesTimerJobFailed
	{
		get
		{
			if (_eventTranslationServicesTimerJobFailed == null)
			{
				_eventTranslationServicesTimerJobFailed = new ULSEvent_sss(210407425u);
			}
			return _eventTranslationServicesTimerJobFailed;
		}
	}

	public static ULSEvent_s eventTranslationServicesMachineTranslationFailure
	{
		get
		{
			if (_eventTranslationServicesMachineTranslationFailure == null)
			{
				_eventTranslationServicesMachineTranslationFailure = new ULSEvent_s(210407426u);
			}
			return _eventTranslationServicesMachineTranslationFailure;
		}
	}

	public static ULSEvent_sss eventTranslationServicesServiceConnectionFailure
	{
		get
		{
			if (_eventTranslationServicesServiceConnectionFailure == null)
			{
				_eventTranslationServicesServiceConnectionFailure = new ULSEvent_sss(210407427u);
			}
			return _eventTranslationServicesServiceConnectionFailure;
		}
	}

	public static ULSEvent_ss eventTranslationServicesContentConnectionFailure
	{
		get
		{
			if (_eventTranslationServicesContentConnectionFailure == null)
			{
				_eventTranslationServicesContentConnectionFailure = new ULSEvent_ss(210407428u);
			}
			return _eventTranslationServicesContentConnectionFailure;
		}
	}

	public static ULSEvent_s eventTranslationServicesUnexpectedWorkerFailure
	{
		get
		{
			if (_eventTranslationServicesUnexpectedWorkerFailure == null)
			{
				_eventTranslationServicesUnexpectedWorkerFailure = new ULSEvent_s(210407429u);
			}
			return _eventTranslationServicesUnexpectedWorkerFailure;
		}
	}

	public static ULSEvent_ss eventTranslationServicesItemExceededMaxSyncConversion
	{
		get
		{
			if (_eventTranslationServicesItemExceededMaxSyncConversion == null)
			{
				_eventTranslationServicesItemExceededMaxSyncConversion = new ULSEvent_ss(210407430u);
			}
			return _eventTranslationServicesItemExceededMaxSyncConversion;
		}
	}

	public static ULSEvent_ss eventTranslationSiteCollectionThrottled
	{
		get
		{
			if (_eventTranslationSiteCollectionThrottled == null)
			{
				_eventTranslationSiteCollectionThrottled = new ULSEvent_ss(210407431u);
			}
			return _eventTranslationSiteCollectionThrottled;
		}
	}

	public static ULSEvent_ss eventTranslationTenantThrottled
	{
		get
		{
			if (_eventTranslationTenantThrottled == null)
			{
				_eventTranslationTenantThrottled = new ULSEvent_ss(210407432u);
			}
			return _eventTranslationTenantThrottled;
		}
	}

	public static ULSEvent_ss eventTranslationJobThrottled
	{
		get
		{
			if (_eventTranslationJobThrottled == null)
			{
				_eventTranslationJobThrottled = new ULSEvent_ss(210407433u);
			}
			return _eventTranslationJobThrottled;
		}
	}

	public static ULSEvent_sss eventTranslationJobThrottledTenant
	{
		get
		{
			if (_eventTranslationJobThrottledTenant == null)
			{
				_eventTranslationJobThrottledTenant = new ULSEvent_sss(210407434u);
			}
			return _eventTranslationJobThrottledTenant;
		}
	}

	public static ULSEvent_sss eventSpsCreateMySiteFailure
	{
		get
		{
			if (_eventSpsCreateMySiteFailure == null)
			{
				_eventSpsCreateMySiteFailure = new ULSEvent_sss(146001920u);
			}
			return _eventSpsCreateMySiteFailure;
		}
	}

	public static ULSEvent_ss eventSpsCommitUserProfileFailure
	{
		get
		{
			if (_eventSpsCommitUserProfileFailure == null)
			{
				_eventSpsCommitUserProfileFailure = new ULSEvent_ss(146001921u);
			}
			return _eventSpsCommitUserProfileFailure;
		}
	}

	public static ULSEvent_sss eventSpsWSRP_Runtime_Error
	{
		get
		{
			if (_eventSpsWSRP_Runtime_Error == null)
			{
				_eventSpsWSRP_Runtime_Error = new ULSEvent_sss(146001922u);
			}
			return _eventSpsWSRP_Runtime_Error;
		}
	}

	public static ULSEvent_sss eventSpsIView_Runtime_Error
	{
		get
		{
			if (_eventSpsIView_Runtime_Error == null)
			{
				_eventSpsIView_Runtime_Error = new ULSEvent_sss(146001923u);
			}
			return _eventSpsIView_Runtime_Error;
		}
	}

	public static ULSEvent_s eventSpsFeaturePushdown_Failure
	{
		get
		{
			if (_eventSpsFeaturePushdown_Failure == null)
			{
				_eventSpsFeaturePushdown_Failure = new ULSEvent_s(146001924u);
			}
			return _eventSpsFeaturePushdown_Failure;
		}
	}

	public static ULSEvent_ eventSpsFeaturePushdown_PartialSuccess
	{
		get
		{
			if (_eventSpsFeaturePushdown_PartialSuccess == null)
			{
				_eventSpsFeaturePushdown_PartialSuccess = new ULSEvent_(146001925u);
			}
			return _eventSpsFeaturePushdown_PartialSuccess;
		}
	}

	public static ULSEvent_ eventSpsFeaturePushdown_Success
	{
		get
		{
			if (_eventSpsFeaturePushdown_Success == null)
			{
				_eventSpsFeaturePushdown_Success = new ULSEvent_(146001926u);
			}
			return _eventSpsFeaturePushdown_Success;
		}
	}

	public static ULSEvent_ss eventSpsSiteSynchFailed
	{
		get
		{
			if (_eventSpsSiteSynchFailed == null)
			{
				_eventSpsSiteSynchFailed = new ULSEvent_ss(146001927u);
			}
			return _eventSpsSiteSynchFailed;
		}
	}

	public static ULSEvent_ss eventSpsSweepSynchFailed
	{
		get
		{
			if (_eventSpsSweepSynchFailed == null)
			{
				_eventSpsSweepSynchFailed = new ULSEvent_ss(146001928u);
			}
			return _eventSpsSweepSynchFailed;
		}
	}

	public static ULSEvent_ss eventSpsContentDBSynchFailed
	{
		get
		{
			if (_eventSpsContentDBSynchFailed == null)
			{
				_eventSpsContentDBSynchFailed = new ULSEvent_ss(146001929u);
			}
			return _eventSpsContentDBSynchFailed;
		}
	}

	public static ULSEvent_s eventSpsSynchSchedulerFailed
	{
		get
		{
			if (_eventSpsSynchSchedulerFailed == null)
			{
				_eventSpsSynchSchedulerFailed = new ULSEvent_s(146001930u);
			}
			return _eventSpsSynchSchedulerFailed;
		}
	}

	public static ULSEvent_ss eventSpsBdcMetadataException
	{
		get
		{
			if (_eventSpsBdcMetadataException == null)
			{
				_eventSpsBdcMetadataException = new ULSEvent_ss(146001931u);
			}
			return _eventSpsBdcMetadataException;
		}
	}

	public static ULSEvent_sss eventSpsBdcDatabaseAdapterConnectionException
	{
		get
		{
			if (_eventSpsBdcDatabaseAdapterConnectionException == null)
			{
				_eventSpsBdcDatabaseAdapterConnectionException = new ULSEvent_sss(146001932u);
			}
			return _eventSpsBdcDatabaseAdapterConnectionException;
		}
	}

	public static ULSEvent_ssss eventSpsBdcDatabaseAdapterExecutionException
	{
		get
		{
			if (_eventSpsBdcDatabaseAdapterExecutionException == null)
			{
				_eventSpsBdcDatabaseAdapterExecutionException = new ULSEvent_ssss(146001933u);
			}
			return _eventSpsBdcDatabaseAdapterExecutionException;
		}
	}

	public static ULSEvent_ssss eventSpsBdcWebServiceProxyGenerationException
	{
		get
		{
			if (_eventSpsBdcWebServiceProxyGenerationException == null)
			{
				_eventSpsBdcWebServiceProxyGenerationException = new ULSEvent_ssss(146001934u);
			}
			return _eventSpsBdcWebServiceProxyGenerationException;
		}
	}

	public static ULSEvent_sssss eventSpsBdcWebServiceAdapterExecutionException
	{
		get
		{
			if (_eventSpsBdcWebServiceAdapterExecutionException == null)
			{
				_eventSpsBdcWebServiceAdapterExecutionException = new ULSEvent_sssss(146001935u);
			}
			return _eventSpsBdcWebServiceAdapterExecutionException;
		}
	}

	public static ULSEvent_sssss eventSpsBdcWebServiceAdapterWebException
	{
		get
		{
			if (_eventSpsBdcWebServiceAdapterWebException == null)
			{
				_eventSpsBdcWebServiceAdapterWebException = new ULSEvent_sssss(146001936u);
			}
			return _eventSpsBdcWebServiceAdapterWebException;
		}
	}

	public static ULSEvent_s eventSpsSiteDirectoryScanJob_Failure
	{
		get
		{
			if (_eventSpsSiteDirectoryScanJob_Failure == null)
			{
				_eventSpsSiteDirectoryScanJob_Failure = new ULSEvent_s(146001937u);
			}
			return _eventSpsSiteDirectoryScanJob_Failure;
		}
	}

	public static ULSEvent_s eventSpsSyncCommandLine
	{
		get
		{
			if (_eventSpsSyncCommandLine == null)
			{
				_eventSpsSyncCommandLine = new ULSEvent_s(146001938u);
			}
			return _eventSpsSyncCommandLine;
		}
	}

	public static ULSEvent_s eventSpsWmaErrorWritingToCache
	{
		get
		{
			if (_eventSpsWmaErrorWritingToCache == null)
			{
				_eventSpsWmaErrorWritingToCache = new ULSEvent_s(146001939u);
			}
			return _eventSpsWmaErrorWritingToCache;
		}
	}

	public static ULSEvent_sss eventSpsWmaCreateFieldFailedWithConflict
	{
		get
		{
			if (_eventSpsWmaCreateFieldFailedWithConflict == null)
			{
				_eventSpsWmaCreateFieldFailedWithConflict = new ULSEvent_sss(146001940u);
			}
			return _eventSpsWmaCreateFieldFailedWithConflict;
		}
	}

	public static ULSEvent_sss eventSpsWmaCreateFieldFailed
	{
		get
		{
			if (_eventSpsWmaCreateFieldFailed == null)
			{
				_eventSpsWmaCreateFieldFailed = new ULSEvent_sss(146001941u);
			}
			return _eventSpsWmaCreateFieldFailed;
		}
	}

	public static ULSEvent_ss eventSpsWmaCreatedFieldDoesNotExist
	{
		get
		{
			if (_eventSpsWmaCreatedFieldDoesNotExist == null)
			{
				_eventSpsWmaCreatedFieldDoesNotExist = new ULSEvent_ss(146001942u);
			}
			return _eventSpsWmaCreatedFieldDoesNotExist;
		}
	}

	public static ULSEvent_ss eventSpsWmaExpectedFieldDoesNotExist
	{
		get
		{
			if (_eventSpsWmaExpectedFieldDoesNotExist == null)
			{
				_eventSpsWmaExpectedFieldDoesNotExist = new ULSEvent_ss(146001943u);
			}
			return _eventSpsWmaExpectedFieldDoesNotExist;
		}
	}

	public static ULSEvent_s eventSpsWmaFailedBindingToList
	{
		get
		{
			if (_eventSpsWmaFailedBindingToList == null)
			{
				_eventSpsWmaFailedBindingToList = new ULSEvent_s(146001944u);
			}
			return _eventSpsWmaFailedBindingToList;
		}
	}

	public static ULSEvent_s eventSpsWmaExceptionQueryingList
	{
		get
		{
			if (_eventSpsWmaExceptionQueryingList == null)
			{
				_eventSpsWmaExceptionQueryingList = new ULSEvent_s(146001945u);
			}
			return _eventSpsWmaExceptionQueryingList;
		}
	}

	public static ULSEvent_s eventSpsWmaExceptionExecutingAction
	{
		get
		{
			if (_eventSpsWmaExceptionExecutingAction == null)
			{
				_eventSpsWmaExceptionExecutingAction = new ULSEvent_s(146001946u);
			}
			return _eventSpsWmaExceptionExecutingAction;
		}
	}

	public static ULSEvent_s eventSpsWmaErrorUpdatingExchangeSyncSetting
	{
		get
		{
			if (_eventSpsWmaErrorUpdatingExchangeSyncSetting == null)
			{
				_eventSpsWmaErrorUpdatingExchangeSyncSetting = new ULSEvent_s(146001947u);
			}
			return _eventSpsWmaErrorUpdatingExchangeSyncSetting;
		}
	}

	public static ULSEvent_s eventSpsWmaErrorCreatingExchangeSyncUpdate
	{
		get
		{
			if (_eventSpsWmaErrorCreatingExchangeSyncUpdate == null)
			{
				_eventSpsWmaErrorCreatingExchangeSyncUpdate = new ULSEvent_s(146001948u);
			}
			return _eventSpsWmaErrorCreatingExchangeSyncUpdate;
		}
	}

	public static ULSEvent_ss eventSpsWmaErrorWritingExchangeSyncBeginTime
	{
		get
		{
			if (_eventSpsWmaErrorWritingExchangeSyncBeginTime == null)
			{
				_eventSpsWmaErrorWritingExchangeSyncBeginTime = new ULSEvent_ss(146001949u);
			}
			return _eventSpsWmaErrorWritingExchangeSyncBeginTime;
		}
	}

	public static ULSEvent_ss eventSpsWmaErrorMarkingRowCompleted
	{
		get
		{
			if (_eventSpsWmaErrorMarkingRowCompleted == null)
			{
				_eventSpsWmaErrorMarkingRowCompleted = new ULSEvent_ss(146001950u);
			}
			return _eventSpsWmaErrorMarkingRowCompleted;
		}
	}

	public static ULSEvent_ss eventSpsWmaExceptionStartingExchangeSyncLoopBack
	{
		get
		{
			if (_eventSpsWmaExceptionStartingExchangeSyncLoopBack == null)
			{
				_eventSpsWmaExceptionStartingExchangeSyncLoopBack = new ULSEvent_ss(146001951u);
			}
			return _eventSpsWmaExceptionStartingExchangeSyncLoopBack;
		}
	}

	public static ULSEvent_ss eventSpsWmaExceptionSettingExchangeEwsUrl
	{
		get
		{
			if (_eventSpsWmaExceptionSettingExchangeEwsUrl == null)
			{
				_eventSpsWmaExceptionSettingExchangeEwsUrl = new ULSEvent_ss(146001952u);
			}
			return _eventSpsWmaExceptionSettingExchangeEwsUrl;
		}
	}

	public static ULSEvent_s eventSpsWmaExchangeUserNotFound
	{
		get
		{
			if (_eventSpsWmaExchangeUserNotFound == null)
			{
				_eventSpsWmaExchangeUserNotFound = new ULSEvent_s(146001953u);
			}
			return _eventSpsWmaExchangeUserNotFound;
		}
	}

	public static ULSEvent_ss eventSpsWmaFailedToDeserializeCredentials
	{
		get
		{
			if (_eventSpsWmaFailedToDeserializeCredentials == null)
			{
				_eventSpsWmaFailedToDeserializeCredentials = new ULSEvent_ss(146001954u);
			}
			return _eventSpsWmaFailedToDeserializeCredentials;
		}
	}

	public static ULSEvent_sis eventSpsWmaExceptionCallingSearch
	{
		get
		{
			if (_eventSpsWmaExceptionCallingSearch == null)
			{
				_eventSpsWmaExceptionCallingSearch = new ULSEvent_sis(146001955u);
			}
			return _eventSpsWmaExceptionCallingSearch;
		}
	}

	public static ULSEvent_ss eventSpsWmaServerTooBusyException
	{
		get
		{
			if (_eventSpsWmaServerTooBusyException == null)
			{
				_eventSpsWmaServerTooBusyException = new ULSEvent_ss(146001956u);
			}
			return _eventSpsWmaServerTooBusyException;
		}
	}

	public static ULSEvent_ssss eventSpsWmaExceptionCallingProvider
	{
		get
		{
			if (_eventSpsWmaExceptionCallingProvider == null)
			{
				_eventSpsWmaExceptionCallingProvider = new ULSEvent_ssss(146001957u);
			}
			return _eventSpsWmaExceptionCallingProvider;
		}
	}

	public static ULSEvent_ss eventSpsWmaProviderNotFound
	{
		get
		{
			if (_eventSpsWmaProviderNotFound == null)
			{
				_eventSpsWmaProviderNotFound = new ULSEvent_ss(146001958u);
			}
			return _eventSpsWmaProviderNotFound;
		}
	}

	public static ULSEvent_ss eventSpsWmaExceptionExecutingSync
	{
		get
		{
			if (_eventSpsWmaExceptionExecutingSync == null)
			{
				_eventSpsWmaExceptionExecutingSync = new ULSEvent_ss(146001959u);
			}
			return _eventSpsWmaExceptionExecutingSync;
		}
	}

	public static ULSEvent_s eventSpsWmaFailedToReleaseLock
	{
		get
		{
			if (_eventSpsWmaFailedToReleaseLock == null)
			{
				_eventSpsWmaFailedToReleaseLock = new ULSEvent_s(146001960u);
			}
			return _eventSpsWmaFailedToReleaseLock;
		}
	}

	public static ULSEvent_s eventSpsWmaFailedToNotifyRefreshComplete
	{
		get
		{
			if (_eventSpsWmaFailedToNotifyRefreshComplete == null)
			{
				_eventSpsWmaFailedToNotifyRefreshComplete = new ULSEvent_s(146001961u);
			}
			return _eventSpsWmaFailedToNotifyRefreshComplete;
		}
	}

	public static ULSEvent_s eventSpsWmaExceptionCreatingMultiFarmRefresh
	{
		get
		{
			if (_eventSpsWmaExceptionCreatingMultiFarmRefresh == null)
			{
				_eventSpsWmaExceptionCreatingMultiFarmRefresh = new ULSEvent_s(146001962u);
			}
			return _eventSpsWmaExceptionCreatingMultiFarmRefresh;
		}
	}

	public static ULSEvent_s eventSpsWmaExceptionCreatingFarmLevelRefresh
	{
		get
		{
			if (_eventSpsWmaExceptionCreatingFarmLevelRefresh == null)
			{
				_eventSpsWmaExceptionCreatingFarmLevelRefresh = new ULSEvent_s(146001963u);
			}
			return _eventSpsWmaExceptionCreatingFarmLevelRefresh;
		}
	}

	public static ULSEvent_ss eventSpsWmaExceptionCallinS2SForRemoteFarmRefresh
	{
		get
		{
			if (_eventSpsWmaExceptionCallinS2SForRemoteFarmRefresh == null)
			{
				_eventSpsWmaExceptionCallinS2SForRemoteFarmRefresh = new ULSEvent_ss(146001964u);
			}
			return _eventSpsWmaExceptionCallinS2SForRemoteFarmRefresh;
		}
	}

	public static ULSEvent_ss eventSpsWmaErrorSendingProviderUpdateToMySiteFarm
	{
		get
		{
			if (_eventSpsWmaErrorSendingProviderUpdateToMySiteFarm == null)
			{
				_eventSpsWmaErrorSendingProviderUpdateToMySiteFarm = new ULSEvent_ss(146001965u);
			}
			return _eventSpsWmaErrorSendingProviderUpdateToMySiteFarm;
		}
	}

	public static ULSEvent_s eventSpsWmaExceptionMakingLocalOMCall
	{
		get
		{
			if (_eventSpsWmaExceptionMakingLocalOMCall == null)
			{
				_eventSpsWmaExceptionMakingLocalOMCall = new ULSEvent_s(146001966u);
			}
			return _eventSpsWmaExceptionMakingLocalOMCall;
		}
	}

	public static ULSEvent_s eventSpsWmaLockTimedOut
	{
		get
		{
			if (_eventSpsWmaLockTimedOut == null)
			{
				_eventSpsWmaLockTimedOut = new ULSEvent_s(146001967u);
			}
			return _eventSpsWmaLockTimedOut;
		}
	}

	public static ULSEvent_ eventSpsWmaErrorWritingRefreshLogEntry
	{
		get
		{
			if (_eventSpsWmaErrorWritingRefreshLogEntry == null)
			{
				_eventSpsWmaErrorWritingRefreshLogEntry = new ULSEvent_(146001968u);
			}
			return _eventSpsWmaErrorWritingRefreshLogEntry;
		}
	}

	public static ULSEvent_s eventSpsWmaExceptionLoadingUserProfileManager
	{
		get
		{
			if (_eventSpsWmaExceptionLoadingUserProfileManager == null)
			{
				_eventSpsWmaExceptionLoadingUserProfileManager = new ULSEvent_s(146001969u);
			}
			return _eventSpsWmaExceptionLoadingUserProfileManager;
		}
	}

	public static ULSEvent_ss eventSpsWmaExceptionLoadingMySiteHost
	{
		get
		{
			if (_eventSpsWmaExceptionLoadingMySiteHost == null)
			{
				_eventSpsWmaExceptionLoadingMySiteHost = new ULSEvent_ss(146001970u);
			}
			return _eventSpsWmaExceptionLoadingMySiteHost;
		}
	}

	public static ULSEvent_ eventSpsWmaEmptyMySiteHostUrl
	{
		get
		{
			if (_eventSpsWmaEmptyMySiteHostUrl == null)
			{
				_eventSpsWmaEmptyMySiteHostUrl = new ULSEvent_(146001971u);
			}
			return _eventSpsWmaEmptyMySiteHostUrl;
		}
	}

	public static ULSEvent_s eventSpsWmaCannotConnectToMySiteHost
	{
		get
		{
			if (_eventSpsWmaCannotConnectToMySiteHost == null)
			{
				_eventSpsWmaCannotConnectToMySiteHost = new ULSEvent_s(146001972u);
			}
			return _eventSpsWmaCannotConnectToMySiteHost;
		}
	}

	public static ULSEvent_s eventSpsWmaFailedToLoadMySite
	{
		get
		{
			if (_eventSpsWmaFailedToLoadMySite == null)
			{
				_eventSpsWmaFailedToLoadMySite = new ULSEvent_s(146001973u);
			}
			return _eventSpsWmaFailedToLoadMySite;
		}
	}

	public static ULSEvent_s eventSpsWmaMySiteNoLongerExists
	{
		get
		{
			if (_eventSpsWmaMySiteNoLongerExists == null)
			{
				_eventSpsWmaMySiteNoLongerExists = new ULSEvent_s(146001974u);
			}
			return _eventSpsWmaMySiteNoLongerExists;
		}
	}

	public static ULSEvent_ss eventSpsWmaExceptionCreatingPersonalSite
	{
		get
		{
			if (_eventSpsWmaExceptionCreatingPersonalSite == null)
			{
				_eventSpsWmaExceptionCreatingPersonalSite = new ULSEvent_ss(146001975u);
			}
			return _eventSpsWmaExceptionCreatingPersonalSite;
		}
	}

	public static ULSEvent_s eventSpsWmaCouldNotLoadUserProfile
	{
		get
		{
			if (_eventSpsWmaCouldNotLoadUserProfile == null)
			{
				_eventSpsWmaCouldNotLoadUserProfile = new ULSEvent_s(146001976u);
			}
			return _eventSpsWmaCouldNotLoadUserProfile;
		}
	}

	public static ULSEvent_sss eventSpsWmaFullLoadOfUserProfile
	{
		get
		{
			if (_eventSpsWmaFullLoadOfUserProfile == null)
			{
				_eventSpsWmaFullLoadOfUserProfile = new ULSEvent_sss(146001977u);
			}
			return _eventSpsWmaFullLoadOfUserProfile;
		}
	}

	public static ULSEvent_s eventSpsWmaExceptionLoadingUserProfile
	{
		get
		{
			if (_eventSpsWmaExceptionLoadingUserProfile == null)
			{
				_eventSpsWmaExceptionLoadingUserProfile = new ULSEvent_s(146001978u);
			}
			return _eventSpsWmaExceptionLoadingUserProfile;
		}
	}

	public static ULSEvent_ eventSpsWmaCouldNotLoadUserProfileService
	{
		get
		{
			if (_eventSpsWmaCouldNotLoadUserProfileService == null)
			{
				_eventSpsWmaCouldNotLoadUserProfileService = new ULSEvent_(146001979u);
			}
			return _eventSpsWmaCouldNotLoadUserProfileService;
		}
	}

	public static ULSEvent_s eventSpsWmaWorkManagementEndpointAddressNotFound
	{
		get
		{
			if (_eventSpsWmaWorkManagementEndpointAddressNotFound == null)
			{
				_eventSpsWmaWorkManagementEndpointAddressNotFound = new ULSEvent_s(146001980u);
			}
			return _eventSpsWmaWorkManagementEndpointAddressNotFound;
		}
	}

	public static ULSEvent_ eventSpsWmaAccessDeniedForBeginFarmLevelRefresh
	{
		get
		{
			if (_eventSpsWmaAccessDeniedForBeginFarmLevelRefresh == null)
			{
				_eventSpsWmaAccessDeniedForBeginFarmLevelRefresh = new ULSEvent_(146001981u);
			}
			return _eventSpsWmaAccessDeniedForBeginFarmLevelRefresh;
		}
	}

	public static ULSEvent_s eventSpsWmaExceptionValidatingSiteSubscription
	{
		get
		{
			if (_eventSpsWmaExceptionValidatingSiteSubscription == null)
			{
				_eventSpsWmaExceptionValidatingSiteSubscription = new ULSEvent_s(146001982u);
			}
			return _eventSpsWmaExceptionValidatingSiteSubscription;
		}
	}

	public static ULSEvent_s eventSpsWmaExceptionActivatingExchangeSyncFeature
	{
		get
		{
			if (_eventSpsWmaExceptionActivatingExchangeSyncFeature == null)
			{
				_eventSpsWmaExceptionActivatingExchangeSyncFeature = new ULSEvent_s(146001983u);
			}
			return _eventSpsWmaExceptionActivatingExchangeSyncFeature;
		}
	}

	public static ULSEvent_sss eventSpsWmaTaskCircularHierarchy
	{
		get
		{
			if (_eventSpsWmaTaskCircularHierarchy == null)
			{
				_eventSpsWmaTaskCircularHierarchy = new ULSEvent_sss(146001984u);
			}
			return _eventSpsWmaTaskCircularHierarchy;
		}
	}

	public static ULSEvent_s eventSpsWmaSPWebApplicationDoesNotExist
	{
		get
		{
			if (_eventSpsWmaSPWebApplicationDoesNotExist == null)
			{
				_eventSpsWmaSPWebApplicationDoesNotExist = new ULSEvent_s(146001985u);
			}
			return _eventSpsWmaSPWebApplicationDoesNotExist;
		}
	}

	public static ULSEvent_s eventSpsWmaDuplicateLocation
	{
		get
		{
			if (_eventSpsWmaDuplicateLocation == null)
			{
				_eventSpsWmaDuplicateLocation = new ULSEvent_s(146001986u);
			}
			return _eventSpsWmaDuplicateLocation;
		}
	}

	public static ULSEvent_s eventSpsWmaExceptionSyncingList
	{
		get
		{
			if (_eventSpsWmaExceptionSyncingList == null)
			{
				_eventSpsWmaExceptionSyncingList = new ULSEvent_s(146001987u);
			}
			return _eventSpsWmaExceptionSyncingList;
		}
	}

	public static ULSEvent_ss eventSpsWmaTaskNotFound
	{
		get
		{
			if (_eventSpsWmaTaskNotFound == null)
			{
				_eventSpsWmaTaskNotFound = new ULSEvent_ss(146001988u);
			}
			return _eventSpsWmaTaskNotFound;
		}
	}

	public static ULSEvent_ss eventSpsWmaExceptionBuildingUri
	{
		get
		{
			if (_eventSpsWmaExceptionBuildingUri == null)
			{
				_eventSpsWmaExceptionBuildingUri = new ULSEvent_ss(146001989u);
			}
			return _eventSpsWmaExceptionBuildingUri;
		}
	}

	public static ULSEvent_s eventSpsWmaExceptionExecutingAsyncAction
	{
		get
		{
			if (_eventSpsWmaExceptionExecutingAsyncAction == null)
			{
				_eventSpsWmaExceptionExecutingAsyncAction = new ULSEvent_s(146001990u);
			}
			return _eventSpsWmaExceptionExecutingAsyncAction;
		}
	}

	public static ULSEvent_ss eventSpsWmaErrorCallingSearch
	{
		get
		{
			if (_eventSpsWmaErrorCallingSearch == null)
			{
				_eventSpsWmaErrorCallingSearch = new ULSEvent_ss(146001991u);
			}
			return _eventSpsWmaErrorCallingSearch;
		}
	}

	public static ULSEvent_s eventSpsWmaEmptyAccountName
	{
		get
		{
			if (_eventSpsWmaEmptyAccountName == null)
			{
				_eventSpsWmaEmptyAccountName = new ULSEvent_s(146001992u);
			}
			return _eventSpsWmaEmptyAccountName;
		}
	}

	public static ULSEvent_ss eventSpsWmaCouldNotLoadItem
	{
		get
		{
			if (_eventSpsWmaCouldNotLoadItem == null)
			{
				_eventSpsWmaCouldNotLoadItem = new ULSEvent_ss(146001993u);
			}
			return _eventSpsWmaCouldNotLoadItem;
		}
	}

	public static ULSEvent_s eventSpsFeedCacheLMTRepopulationFailed
	{
		get
		{
			if (_eventSpsFeedCacheLMTRepopulationFailed == null)
			{
				_eventSpsFeedCacheLMTRepopulationFailed = new ULSEvent_s(146001994u);
			}
			return _eventSpsFeedCacheLMTRepopulationFailed;
		}
	}

	public static ULSEvent_ss eventSpsFeedCacheEntityRepopulationFailed
	{
		get
		{
			if (_eventSpsFeedCacheEntityRepopulationFailed == null)
			{
				_eventSpsFeedCacheEntityRepopulationFailed = new ULSEvent_ss(146001995u);
			}
			return _eventSpsFeedCacheEntityRepopulationFailed;
		}
	}

	public static ULSEvent_ss eventSpsWmaFieldDoesNotExist
	{
		get
		{
			if (_eventSpsWmaFieldDoesNotExist == null)
			{
				_eventSpsWmaFieldDoesNotExist = new ULSEvent_ss(146001996u);
			}
			return _eventSpsWmaFieldDoesNotExist;
		}
	}

	public static ULSEvent_siss eventSpsWmaListQueryGotThrottled
	{
		get
		{
			if (_eventSpsWmaListQueryGotThrottled == null)
			{
				_eventSpsWmaListQueryGotThrottled = new ULSEvent_siss(146001997u);
			}
			return _eventSpsWmaListQueryGotThrottled;
		}
	}

	public static ULSEvent_isss eventSpsWmaIndexFieldFailedWithConflict
	{
		get
		{
			if (_eventSpsWmaIndexFieldFailedWithConflict == null)
			{
				_eventSpsWmaIndexFieldFailedWithConflict = new ULSEvent_isss(146001998u);
			}
			return _eventSpsWmaIndexFieldFailedWithConflict;
		}
	}

	public static ULSEvent_isss eventSpsWmaIndexFieldFailed
	{
		get
		{
			if (_eventSpsWmaIndexFieldFailed == null)
			{
				_eventSpsWmaIndexFieldFailed = new ULSEvent_isss(146001999u);
			}
			return _eventSpsWmaIndexFieldFailed;
		}
	}

	public static ULSEvent_iss eventSpsWmaExpectedIndexIncorrect
	{
		get
		{
			if (_eventSpsWmaExpectedIndexIncorrect == null)
			{
				_eventSpsWmaExpectedIndexIncorrect = new ULSEvent_iss(146002000u);
			}
			return _eventSpsWmaExpectedIndexIncorrect;
		}
	}

	public static ULSEvent_ss eventSpxGenericEvent
	{
		get
		{
			if (_eventSpxGenericEvent == null)
			{
				_eventSpxGenericEvent = new ULSEvent_ss(219746304u);
			}
			return _eventSpxGenericEvent;
		}
	}

	public static ULSEvent_ss eventSECURESTORE_GET_CREDENTIALS_FAILED
	{
		get
		{
			if (_eventSECURESTORE_GET_CREDENTIALS_FAILED == null)
			{
				_eventSECURESTORE_GET_CREDENTIALS_FAILED = new ULSEvent_ss(120930304u);
			}
			return _eventSECURESTORE_GET_CREDENTIALS_FAILED;
		}
	}

	public static ULSEvent_ss eventSECURESTORE_SET_CREDENTIALS_FAILED
	{
		get
		{
			if (_eventSECURESTORE_SET_CREDENTIALS_FAILED == null)
			{
				_eventSECURESTORE_SET_CREDENTIALS_FAILED = new ULSEvent_ss(120930305u);
			}
			return _eventSECURESTORE_SET_CREDENTIALS_FAILED;
		}
	}

	public static ULSEvent_ss eventSECURESTORE_LOAD_MASTER_SECRET_FAILED
	{
		get
		{
			if (_eventSECURESTORE_LOAD_MASTER_SECRET_FAILED == null)
			{
				_eventSECURESTORE_LOAD_MASTER_SECRET_FAILED = new ULSEvent_ss(120930306u);
			}
			return _eventSECURESTORE_LOAD_MASTER_SECRET_FAILED;
		}
	}

	public static ULSEvent_ss eventSECURESTORE_EXCEPTION
	{
		get
		{
			if (_eventSECURESTORE_EXCEPTION == null)
			{
				_eventSECURESTORE_EXCEPTION = new ULSEvent_ss(120930307u);
			}
			return _eventSECURESTORE_EXCEPTION;
		}
	}

	public static ULSEvent_ss eventSECURESTORE_CREATE_MASTER_SECRET_FAILED
	{
		get
		{
			if (_eventSECURESTORE_CREATE_MASTER_SECRET_FAILED == null)
			{
				_eventSECURESTORE_CREATE_MASTER_SECRET_FAILED = new ULSEvent_ss(120930308u);
			}
			return _eventSECURESTORE_CREATE_MASTER_SECRET_FAILED;
		}
	}

	public static ULSEvent_ss eventSECURESTORE_AUDIT_FAILED
	{
		get
		{
			if (_eventSECURESTORE_AUDIT_FAILED == null)
			{
				_eventSECURESTORE_AUDIT_FAILED = new ULSEvent_ss(120930309u);
			}
			return _eventSECURESTORE_AUDIT_FAILED;
		}
	}

	public static ULSEvent_ss eventSECURESTORE_REENCRYPT_CREDENTIAL_FAILED
	{
		get
		{
			if (_eventSECURESTORE_REENCRYPT_CREDENTIAL_FAILED == null)
			{
				_eventSECURESTORE_REENCRYPT_CREDENTIAL_FAILED = new ULSEvent_ss(120930310u);
			}
			return _eventSECURESTORE_REENCRYPT_CREDENTIAL_FAILED;
		}
	}

	public static ULSEvent_s eventSECURESTORE_REENCRYPT_CREDENTIAL_STARTED
	{
		get
		{
			if (_eventSECURESTORE_REENCRYPT_CREDENTIAL_STARTED == null)
			{
				_eventSECURESTORE_REENCRYPT_CREDENTIAL_STARTED = new ULSEvent_s(120930311u);
			}
			return _eventSECURESTORE_REENCRYPT_CREDENTIAL_STARTED;
		}
	}

	public static ULSEvent_s eventSECURESTORE_REENCRYPT_CREDENTIAL_FINISHED
	{
		get
		{
			if (_eventSECURESTORE_REENCRYPT_CREDENTIAL_FINISHED == null)
			{
				_eventSECURESTORE_REENCRYPT_CREDENTIAL_FINISHED = new ULSEvent_s(120930312u);
			}
			return _eventSECURESTORE_REENCRYPT_CREDENTIAL_FINISHED;
		}
	}

	public static ULSEvent_ss eventSECURESTORE_RESTORE_MASTER_SECRET_FAILED
	{
		get
		{
			if (_eventSECURESTORE_RESTORE_MASTER_SECRET_FAILED == null)
			{
				_eventSECURESTORE_RESTORE_MASTER_SECRET_FAILED = new ULSEvent_ss(120930313u);
			}
			return _eventSECURESTORE_RESTORE_MASTER_SECRET_FAILED;
		}
	}

	public static ULSEvent_ss eventSECURESTORE_GET_APPLICATIONS_FAILED
	{
		get
		{
			if (_eventSECURESTORE_GET_APPLICATIONS_FAILED == null)
			{
				_eventSECURESTORE_GET_APPLICATIONS_FAILED = new ULSEvent_ss(120930314u);
			}
			return _eventSECURESTORE_GET_APPLICATIONS_FAILED;
		}
	}

	public static ULSEvent_ss eventSECURESTORE_GET_APPLICATION_FIELDS_FAILED
	{
		get
		{
			if (_eventSECURESTORE_GET_APPLICATION_FIELDS_FAILED == null)
			{
				_eventSECURESTORE_GET_APPLICATION_FIELDS_FAILED = new ULSEvent_ss(120930315u);
			}
			return _eventSECURESTORE_GET_APPLICATION_FIELDS_FAILED;
		}
	}

	public static ULSEvent_ss eventSECURESTORE_GET_MASTER_SECRET_FAILED
	{
		get
		{
			if (_eventSECURESTORE_GET_MASTER_SECRET_FAILED == null)
			{
				_eventSECURESTORE_GET_MASTER_SECRET_FAILED = new ULSEvent_ss(120930316u);
			}
			return _eventSECURESTORE_GET_MASTER_SECRET_FAILED;
		}
	}

	public static ULSEvent_ss eventSECURESTORE_GET_CREDENTIALS_USING_TICKET_FAILED
	{
		get
		{
			if (_eventSECURESTORE_GET_CREDENTIALS_USING_TICKET_FAILED == null)
			{
				_eventSECURESTORE_GET_CREDENTIALS_USING_TICKET_FAILED = new ULSEvent_ss(120930317u);
			}
			return _eventSECURESTORE_GET_CREDENTIALS_USING_TICKET_FAILED;
		}
	}

	public static ULSEvent_ss eventSECURESTORE_GET_APPLICATION_FAILED
	{
		get
		{
			if (_eventSECURESTORE_GET_APPLICATION_FAILED == null)
			{
				_eventSECURESTORE_GET_APPLICATION_FAILED = new ULSEvent_ss(120930318u);
			}
			return _eventSECURESTORE_GET_APPLICATION_FAILED;
		}
	}

	public static ULSEvent_sss eventSECURESTORE_SQLEXCEPTION
	{
		get
		{
			if (_eventSECURESTORE_SQLEXCEPTION == null)
			{
				_eventSECURESTORE_SQLEXCEPTION = new ULSEvent_sss(120930319u);
			}
			return _eventSECURESTORE_SQLEXCEPTION;
		}
	}

	public static ULSEvent_ss eventSECURESTORE_PURGE_AUDIT_RECORDS_FAILED
	{
		get
		{
			if (_eventSECURESTORE_PURGE_AUDIT_RECORDS_FAILED == null)
			{
				_eventSECURESTORE_PURGE_AUDIT_RECORDS_FAILED = new ULSEvent_ss(120930320u);
			}
			return _eventSECURESTORE_PURGE_AUDIT_RECORDS_FAILED;
		}
	}

	public static ULSEvent_s eventSECURESTORE_PURGE_AUDIT_RECORDS_RESULTS_SUCCESS
	{
		get
		{
			if (_eventSECURESTORE_PURGE_AUDIT_RECORDS_RESULTS_SUCCESS == null)
			{
				_eventSECURESTORE_PURGE_AUDIT_RECORDS_RESULTS_SUCCESS = new ULSEvent_s(120930321u);
			}
			return _eventSECURESTORE_PURGE_AUDIT_RECORDS_RESULTS_SUCCESS;
		}
	}

	public static ULSEvent_ss eventSECURESTORE_PROXY_UNEXPECTED_EXCEPTION
	{
		get
		{
			if (_eventSECURESTORE_PROXY_UNEXPECTED_EXCEPTION == null)
			{
				_eventSECURESTORE_PROXY_UNEXPECTED_EXCEPTION = new ULSEvent_ss(120930322u);
			}
			return _eventSECURESTORE_PROXY_UNEXPECTED_EXCEPTION;
		}
	}

	public static ULSEvent_ss eventSECURESTORE_PURGE_TICKETS_FAILED
	{
		get
		{
			if (_eventSECURESTORE_PURGE_TICKETS_FAILED == null)
			{
				_eventSECURESTORE_PURGE_TICKETS_FAILED = new ULSEvent_ss(120930323u);
			}
			return _eventSECURESTORE_PURGE_TICKETS_FAILED;
		}
	}

	public static ULSEvent_s eventSECURESTORE_PURGE_TICKET_RESULTS_SUCCESS
	{
		get
		{
			if (_eventSECURESTORE_PURGE_TICKET_RESULTS_SUCCESS == null)
			{
				_eventSECURESTORE_PURGE_TICKET_RESULTS_SUCCESS = new ULSEvent_s(120930324u);
			}
			return _eventSECURESTORE_PURGE_TICKET_RESULTS_SUCCESS;
		}
	}

	public static ULSEvent_ss eventSECURESTORE_ISSUE_TICKET_FAILED
	{
		get
		{
			if (_eventSECURESTORE_ISSUE_TICKET_FAILED == null)
			{
				_eventSECURESTORE_ISSUE_TICKET_FAILED = new ULSEvent_ss(120930325u);
			}
			return _eventSECURESTORE_ISSUE_TICKET_FAILED;
		}
	}

	public static ULSEvent_ss eventSECURESTORE_GET_MASTER_SECRET_FAILED_SPO
	{
		get
		{
			if (_eventSECURESTORE_GET_MASTER_SECRET_FAILED_SPO == null)
			{
				_eventSECURESTORE_GET_MASTER_SECRET_FAILED_SPO = new ULSEvent_ss(120930326u);
			}
			return _eventSECURESTORE_GET_MASTER_SECRET_FAILED_SPO;
		}
	}

	public static ULSEvent_s eventSECURESTORE_VERIFY_MASTER_SECRET_FAILED
	{
		get
		{
			if (_eventSECURESTORE_VERIFY_MASTER_SECRET_FAILED == null)
			{
				_eventSECURESTORE_VERIFY_MASTER_SECRET_FAILED = new ULSEvent_s(120930327u);
			}
			return _eventSECURESTORE_VERIFY_MASTER_SECRET_FAILED;
		}
	}

	public static ULSEvent_ss eventSECURESTORE_APP_IN_DISABLED_STATUS
	{
		get
		{
			if (_eventSECURESTORE_APP_IN_DISABLED_STATUS == null)
			{
				_eventSECURESTORE_APP_IN_DISABLED_STATUS = new ULSEvent_ss(120930328u);
			}
			return _eventSECURESTORE_APP_IN_DISABLED_STATUS;
		}
	}

	public static ULSEvent_s eventVsrvRasterizationFailed
	{
		get
		{
			if (_eventVsrvRasterizationFailed == null)
			{
				_eventVsrvRasterizationFailed = new ULSEvent_s(59486208u);
			}
			return _eventVsrvRasterizationFailed;
		}
	}

	public static ULSEvent_ss eventVsrvFileNotFound
	{
		get
		{
			if (_eventVsrvFileNotFound == null)
			{
				_eventVsrvFileNotFound = new ULSEvent_ss(59486209u);
			}
			return _eventVsrvFileNotFound;
		}
	}

	public static ULSEvent_s eventVsrvPrimaryKeyColumnDeleted
	{
		get
		{
			if (_eventVsrvPrimaryKeyColumnDeleted == null)
			{
				_eventVsrvPrimaryKeyColumnDeleted = new ULSEvent_s(59486210u);
			}
			return _eventVsrvPrimaryKeyColumnDeleted;
		}
	}

	public static ULSEvent_ss eventVsrvInvalidDataTypeInODCCache
	{
		get
		{
			if (_eventVsrvInvalidDataTypeInODCCache == null)
			{
				_eventVsrvInvalidDataTypeInODCCache = new ULSEvent_ss(59486211u);
			}
			return _eventVsrvInvalidDataTypeInODCCache;
		}
	}

	public static ULSEvent_ss eventVsrvInvalidDataTypeInPublishedCache
	{
		get
		{
			if (_eventVsrvInvalidDataTypeInPublishedCache == null)
			{
				_eventVsrvInvalidDataTypeInPublishedCache = new ULSEvent_ss(59486212u);
			}
			return _eventVsrvInvalidDataTypeInPublishedCache;
		}
	}

	public static ULSEvent_ss eventVsrvInvalidDataTypeInRenderedCache
	{
		get
		{
			if (_eventVsrvInvalidDataTypeInRenderedCache == null)
			{
				_eventVsrvInvalidDataTypeInRenderedCache = new ULSEvent_ss(59486213u);
			}
			return _eventVsrvInvalidDataTypeInRenderedCache;
		}
	}

	public static ULSEvent_s eventVsrvConfigurationManagerNotFound
	{
		get
		{
			if (_eventVsrvConfigurationManagerNotFound == null)
			{
				_eventVsrvConfigurationManagerNotFound = new ULSEvent_s(59486214u);
			}
			return _eventVsrvConfigurationManagerNotFound;
		}
	}

	public static ULSEvent_si eventVsrvTrustedDataProviderError
	{
		get
		{
			if (_eventVsrvTrustedDataProviderError == null)
			{
				_eventVsrvTrustedDataProviderError = new ULSEvent_si(59486215u);
			}
			return _eventVsrvTrustedDataProviderError;
		}
	}

	public static ULSEvent_ss eventVsrvRasterDiagramGenerationFailed
	{
		get
		{
			if (_eventVsrvRasterDiagramGenerationFailed == null)
			{
				_eventVsrvRasterDiagramGenerationFailed = new ULSEvent_ss(59486216u);
			}
			return _eventVsrvRasterDiagramGenerationFailed;
		}
	}

	public static ULSEvent_ss eventVsrvVectorDiagramGenerationFailed
	{
		get
		{
			if (_eventVsrvVectorDiagramGenerationFailed == null)
			{
				_eventVsrvVectorDiagramGenerationFailed = new ULSEvent_ss(59486217u);
			}
			return _eventVsrvVectorDiagramGenerationFailed;
		}
	}

	public static ULSEvent_sss eventVsrvFailedToGetRasterDiagram
	{
		get
		{
			if (_eventVsrvFailedToGetRasterDiagram == null)
			{
				_eventVsrvFailedToGetRasterDiagram = new ULSEvent_sss(59486218u);
			}
			return _eventVsrvFailedToGetRasterDiagram;
		}
	}

	public static ULSEvent_sss eventVsrvFailedToGetVectorDiagram
	{
		get
		{
			if (_eventVsrvFailedToGetVectorDiagram == null)
			{
				_eventVsrvFailedToGetVectorDiagram = new ULSEvent_sss(59486219u);
			}
			return _eventVsrvFailedToGetVectorDiagram;
		}
	}

	public static ULSEvent_ss eventVsrvApplicationProxyInvalidEndpoint
	{
		get
		{
			if (_eventVsrvApplicationProxyInvalidEndpoint == null)
			{
				_eventVsrvApplicationProxyInvalidEndpoint = new ULSEvent_ss(59486220u);
			}
			return _eventVsrvApplicationProxyInvalidEndpoint;
		}
	}

	public static ULSEvent_ss eventVsrvDataProviderConnectionFailed
	{
		get
		{
			if (_eventVsrvDataProviderConnectionFailed == null)
			{
				_eventVsrvDataProviderConnectionFailed = new ULSEvent_ss(59486221u);
			}
			return _eventVsrvDataProviderConnectionFailed;
		}
	}

	public static ULSEvent_ss eventVsrvFileParseFailed
	{
		get
		{
			if (_eventVsrvFileParseFailed == null)
			{
				_eventVsrvFileParseFailed = new ULSEvent_ss(59486222u);
			}
			return _eventVsrvFileParseFailed;
		}
	}

	public static ULSEvent_s eventVsrvRasterizerInitializationFailed
	{
		get
		{
			if (_eventVsrvRasterizerInitializationFailed == null)
			{
				_eventVsrvRasterizerInitializationFailed = new ULSEvent_s(59486223u);
			}
			return _eventVsrvRasterizerInitializationFailed;
		}
	}

	public static ULSEvent_ss eventVsrvVSDXFileParseError
	{
		get
		{
			if (_eventVsrvVSDXFileParseError == null)
			{
				_eventVsrvVSDXFileParseError = new ULSEvent_ss(59486224u);
			}
			return _eventVsrvVSDXFileParseError;
		}
	}

	public static ULSEvent_sss eventVsrvVSDXFailedToGetDiagram
	{
		get
		{
			if (_eventVsrvVSDXFailedToGetDiagram == null)
			{
				_eventVsrvVSDXFailedToGetDiagram = new ULSEvent_sss(59486225u);
			}
			return _eventVsrvVSDXFailedToGetDiagram;
		}
	}

	public static ULSEvent_sss eventVsrvVSDXDiagramGenerationFailed
	{
		get
		{
			if (_eventVsrvVSDXDiagramGenerationFailed == null)
			{
				_eventVsrvVSDXDiagramGenerationFailed = new ULSEvent_sss(59486226u);
			}
			return _eventVsrvVSDXDiagramGenerationFailed;
		}
	}

	public static ULSEvent_ss eventVsrvFailedToGetXMLFromStateService
	{
		get
		{
			if (_eventVsrvFailedToGetXMLFromStateService == null)
			{
				_eventVsrvFailedToGetXMLFromStateService = new ULSEvent_ss(59486227u);
			}
			return _eventVsrvFailedToGetXMLFromStateService;
		}
	}

	public static ULSEvent_ss eventVsrvFailedToSaveComment
	{
		get
		{
			if (_eventVsrvFailedToSaveComment == null)
			{
				_eventVsrvFailedToSaveComment = new ULSEvent_ss(59486228u);
			}
			return _eventVsrvFailedToSaveComment;
		}
	}

	public static ULSEvent_s eventVsrvServiceUnavailable
	{
		get
		{
			if (_eventVsrvServiceUnavailable == null)
			{
				_eventVsrvServiceUnavailable = new ULSEvent_s(59486229u);
			}
			return _eventVsrvServiceUnavailable;
		}
	}

	public static ULSEvent_s eventVsrvSecureStoreNotConfigured
	{
		get
		{
			if (_eventVsrvSecureStoreNotConfigured == null)
			{
				_eventVsrvSecureStoreNotConfigured = new ULSEvent_s(59486230u);
			}
			return _eventVsrvSecureStoreNotConfigured;
		}
	}

	public static ULSEvent_ eventVsrvCacheNotFound
	{
		get
		{
			if (_eventVsrvCacheNotFound == null)
			{
				_eventVsrvCacheNotFound = new ULSEvent_(59486231u);
			}
			return _eventVsrvCacheNotFound;
		}
	}

	public static ULSEvent_s eventVsrvPermissionDenied
	{
		get
		{
			if (_eventVsrvPermissionDenied == null)
			{
				_eventVsrvPermissionDenied = new ULSEvent_s(59486232u);
			}
			return _eventVsrvPermissionDenied;
		}
	}

	public static ULSEvent_sss eventVsrvConnectionPermissionDenied
	{
		get
		{
			if (_eventVsrvConnectionPermissionDenied == null)
			{
				_eventVsrvConnectionPermissionDenied = new ULSEvent_sss(59486233u);
			}
			return _eventVsrvConnectionPermissionDenied;
		}
	}

	public static ULSEvent_ eventVsrvTimeoutExceeded
	{
		get
		{
			if (_eventVsrvTimeoutExceeded == null)
			{
				_eventVsrvTimeoutExceeded = new ULSEvent_(59486234u);
			}
			return _eventVsrvTimeoutExceeded;
		}
	}

	public static ULSEvent_s eventWacPptConversionDllLoadErrorEvent
	{
		get
		{
			if (_eventWacPptConversionDllLoadErrorEvent == null)
			{
				_eventWacPptConversionDllLoadErrorEvent = new ULSEvent_s(20434944u);
			}
			return _eventWacPptConversionDllLoadErrorEvent;
		}
	}

	public static ULSEvent_ eventWacPptViewingItemRetrievalErrorEvent
	{
		get
		{
			if (_eventWacPptViewingItemRetrievalErrorEvent == null)
			{
				_eventWacPptViewingItemRetrievalErrorEvent = new ULSEvent_(20434945u);
			}
			return _eventWacPptViewingItemRetrievalErrorEvent;
		}
	}

	public static ULSEvent_ eventWacPptEditingRequestProcessErrorEvent
	{
		get
		{
			if (_eventWacPptEditingRequestProcessErrorEvent == null)
			{
				_eventWacPptEditingRequestProcessErrorEvent = new ULSEvent_(20434946u);
			}
			return _eventWacPptEditingRequestProcessErrorEvent;
		}
	}

	public static ULSEvent_s eventWacWordThirdPartyPDFConverterFailed
	{
		get
		{
			if (_eventWacWordThirdPartyPDFConverterFailed == null)
			{
				_eventWacWordThirdPartyPDFConverterFailed = new ULSEvent_s(20434947u);
			}
			return _eventWacWordThirdPartyPDFConverterFailed;
		}
	}

	public static ULSEvent_s eventWacWordThirdPartyXPSConverterFailed
	{
		get
		{
			if (_eventWacWordThirdPartyXPSConverterFailed == null)
			{
				_eventWacWordThirdPartyXPSConverterFailed = new ULSEvent_s(20434948u);
			}
			return _eventWacWordThirdPartyXPSConverterFailed;
		}
	}

	public static ULSEvent_s eventWacWordMobileWacFilterNotFound
	{
		get
		{
			if (_eventWacWordMobileWacFilterNotFound == null)
			{
				_eventWacWordMobileWacFilterNotFound = new ULSEvent_s(20434949u);
			}
			return _eventWacWordMobileWacFilterNotFound;
		}
	}

	public static ULSEvent_s eventWacPptBroadcastServiceUserErrorEvent
	{
		get
		{
			if (_eventWacPptBroadcastServiceUserErrorEvent == null)
			{
				_eventWacPptBroadcastServiceUserErrorEvent = new ULSEvent_s(20434950u);
			}
			return _eventWacPptBroadcastServiceUserErrorEvent;
		}
	}

	public static ULSEvent_ eventWacAppManagerConversionProgressStalled
	{
		get
		{
			if (_eventWacAppManagerConversionProgressStalled == null)
			{
				_eventWacAppManagerConversionProgressStalled = new ULSEvent_(20434951u);
			}
			return _eventWacAppManagerConversionProgressStalled;
		}
	}

	public static ULSEvent_ eventWacMissingAppServerHostProcesses
	{
		get
		{
			if (_eventWacMissingAppServerHostProcesses == null)
			{
				_eventWacMissingAppServerHostProcesses = new ULSEvent_(20434952u);
			}
			return _eventWacMissingAppServerHostProcesses;
		}
	}

	public static ULSEvent_ eventWacWordNewerVersion
	{
		get
		{
			if (_eventWacWordNewerVersion == null)
			{
				_eventWacWordNewerVersion = new ULSEvent_(20434953u);
			}
			return _eventWacWordNewerVersion;
		}
	}

	public static ULSEvent_s eventWacBackendNotReachable
	{
		get
		{
			if (_eventWacBackendNotReachable == null)
			{
				_eventWacBackendNotReachable = new ULSEvent_s(20434954u);
			}
			return _eventWacBackendNotReachable;
		}
	}

	public static ULSEvent_ eventWacWordIntlLoadFailure
	{
		get
		{
			if (_eventWacWordIntlLoadFailure == null)
			{
				_eventWacWordIntlLoadFailure = new ULSEvent_(20434955u);
			}
			return _eventWacWordIntlLoadFailure;
		}
	}

	public static ULSEvent_sll eventWacSharepointFileTooBigForCache
	{
		get
		{
			if (_eventWacSharepointFileTooBigForCache == null)
			{
				_eventWacSharepointFileTooBigForCache = new ULSEvent_sll(20434956u);
			}
			return _eventWacSharepointFileTooBigForCache;
		}
	}

	public static ULSEvent_sss eventWacSharepointCacheCreationError
	{
		get
		{
			if (_eventWacSharepointCacheCreationError == null)
			{
				_eventWacSharepointCacheCreationError = new ULSEvent_sss(20434957u);
			}
			return _eventWacSharepointCacheCreationError;
		}
	}

	public static ULSEvent_xss eventWordServicesSqlExceptionEvent
	{
		get
		{
			if (_eventWordServicesSqlExceptionEvent == null)
			{
				_eventWordServicesSqlExceptionEvent = new ULSEvent_xss(206848000u);
			}
			return _eventWordServicesSqlExceptionEvent;
		}
	}

	public static ULSEvent_ss eventWordServicesTimerJobInactive
	{
		get
		{
			if (_eventWordServicesTimerJobInactive == null)
			{
				_eventWordServicesTimerJobInactive = new ULSEvent_ss(206848001u);
			}
			return _eventWordServicesTimerJobInactive;
		}
	}

	public static ULSEvent_ss eventWordServicesItemExceededMaxSyncConversion
	{
		get
		{
			if (_eventWordServicesItemExceededMaxSyncConversion == null)
			{
				_eventWordServicesItemExceededMaxSyncConversion = new ULSEvent_ss(206848002u);
			}
			return _eventWordServicesItemExceededMaxSyncConversion;
		}
	}

	public static ULSEvent_lss eventESMaxRequestDurationExceeded_d
	{
		get
		{
			if (_eventESMaxRequestDurationExceeded_d == null)
			{
				_eventESMaxRequestDurationExceeded_d = new ULSEvent_lss(41476096u);
			}
			return _eventESMaxRequestDurationExceeded_d;
		}
	}

	public static ULSEvent_s eventESInvalidOrTimedOutSession
	{
		get
		{
			if (_eventESInvalidOrTimedOutSession == null)
			{
				_eventESInvalidOrTimedOutSession = new ULSEvent_s(41476097u);
			}
			return _eventESInvalidOrTimedOutSession;
		}
	}

	public static ULSEvent_ssss eventESUnauthorizedAttemptToAccessSession_ss
	{
		get
		{
			if (_eventESUnauthorizedAttemptToAccessSession_ss == null)
			{
				_eventESUnauthorizedAttemptToAccessSession_ss = new ULSEvent_ssss(41476098u);
			}
			return _eventESUnauthorizedAttemptToAccessSession_ss;
		}
	}

	public static ULSEvent_ssss eventESFailedToLoadWorkbook_WorkbookTooLarge_ss
	{
		get
		{
			if (_eventESFailedToLoadWorkbook_WorkbookTooLarge_ss == null)
			{
				_eventESFailedToLoadWorkbook_WorkbookTooLarge_ss = new ULSEvent_ssss(41476099u);
			}
			return _eventESFailedToLoadWorkbook_WorkbookTooLarge_ss;
		}
	}

	public static ULSEvent_ssss eventESFailedToLoadWorkbook_WorkbookCacheFull_ss
	{
		get
		{
			if (_eventESFailedToLoadWorkbook_WorkbookCacheFull_ss == null)
			{
				_eventESFailedToLoadWorkbook_WorkbookCacheFull_ss = new ULSEvent_ssss(41476100u);
			}
			return _eventESFailedToLoadWorkbook_WorkbookCacheFull_ss;
		}
	}

	public static ULSEvent_sss eventESFailedToLoadWorkbook_DiskFull_s
	{
		get
		{
			if (_eventESFailedToLoadWorkbook_DiskFull_s == null)
			{
				_eventESFailedToLoadWorkbook_DiskFull_s = new ULSEvent_sss(41476101u);
			}
			return _eventESFailedToLoadWorkbook_DiskFull_s;
		}
	}

	public static ULSEvent_sss eventESFailedToLoadWorkbook_LocationNotTrusted_s
	{
		get
		{
			if (_eventESFailedToLoadWorkbook_LocationNotTrusted_s == null)
			{
				_eventESFailedToLoadWorkbook_LocationNotTrusted_s = new ULSEvent_sss(41476102u);
			}
			return _eventESFailedToLoadWorkbook_LocationNotTrusted_s;
		}
	}

	public static ULSEvent_sss eventESFailedToLoadWorkbook_AccessDenied_s
	{
		get
		{
			if (_eventESFailedToLoadWorkbook_AccessDenied_s == null)
			{
				_eventESFailedToLoadWorkbook_AccessDenied_s = new ULSEvent_sss(41476103u);
			}
			return _eventESFailedToLoadWorkbook_AccessDenied_s;
		}
	}

	public static ULSEvent_sss eventESFailedToLoadWorkbook_WorkbookLockedRead_s
	{
		get
		{
			if (_eventESFailedToLoadWorkbook_WorkbookLockedRead_s == null)
			{
				_eventESFailedToLoadWorkbook_WorkbookLockedRead_s = new ULSEvent_sss(41476104u);
			}
			return _eventESFailedToLoadWorkbook_WorkbookLockedRead_s;
		}
	}

	public static ULSEvent_sss eventESFailedToLoadWorkbook_PathNotFound_s
	{
		get
		{
			if (_eventESFailedToLoadWorkbook_PathNotFound_s == null)
			{
				_eventESFailedToLoadWorkbook_PathNotFound_s = new ULSEvent_sss(41476105u);
			}
			return _eventESFailedToLoadWorkbook_PathNotFound_s;
		}
	}

	public static ULSEvent_sss eventESFailedToLoadWorkbook_WorkbookCorrupt_s
	{
		get
		{
			if (_eventESFailedToLoadWorkbook_WorkbookCorrupt_s == null)
			{
				_eventESFailedToLoadWorkbook_WorkbookCorrupt_s = new ULSEvent_sss(41476106u);
			}
			return _eventESFailedToLoadWorkbook_WorkbookCorrupt_s;
		}
	}

	public static ULSEvent_ssss eventESFailedToLoadWorkbook_Generic_ss
	{
		get
		{
			if (_eventESFailedToLoadWorkbook_Generic_ss == null)
			{
				_eventESFailedToLoadWorkbook_Generic_ss = new ULSEvent_ssss(41476107u);
			}
			return _eventESFailedToLoadWorkbook_Generic_ss;
		}
	}

	public static ULSEvent_s eventESExcelServerInternalError_s
	{
		get
		{
			if (_eventESExcelServerInternalError_s == null)
			{
				_eventESExcelServerInternalError_s = new ULSEvent_s(41476108u);
			}
			return _eventESExcelServerInternalError_s;
		}
	}

	public static ULSEvent_ssss eventESDataRefreshFailed_ss
	{
		get
		{
			if (_eventESDataRefreshFailed_ss == null)
			{
				_eventESDataRefreshFailed_ss = new ULSEvent_ssss(41476109u);
			}
			return _eventESDataRefreshFailed_ss;
		}
	}

	public static ULSEvent_sss eventESFailedToLoadWorkbook_NotSupportedFileFormat_s
	{
		get
		{
			if (_eventESFailedToLoadWorkbook_NotSupportedFileFormat_s == null)
			{
				_eventESFailedToLoadWorkbook_NotSupportedFileFormat_s = new ULSEvent_sss(41476110u);
			}
			return _eventESFailedToLoadWorkbook_NotSupportedFileFormat_s;
		}
	}

	public static ULSEvent_ssss eventESUnsupportedDataProvider_ss
	{
		get
		{
			if (_eventESUnsupportedDataProvider_ss == null)
			{
				_eventESUnsupportedDataProvider_ss = new ULSEvent_ssss(41476111u);
			}
			return _eventESUnsupportedDataProvider_ss;
		}
	}

	public static ULSEvent_ssss eventESUnsupportedDataCulture_ssss
	{
		get
		{
			if (_eventESUnsupportedDataCulture_ssss == null)
			{
				_eventESUnsupportedDataCulture_ssss = new ULSEvent_ssss(41476112u);
			}
			return _eventESUnsupportedDataCulture_ssss;
		}
	}

	public static ULSEvent_ssss eventESUnsupportedUICulture_ssss
	{
		get
		{
			if (_eventESUnsupportedUICulture_ssss == null)
			{
				_eventESUnsupportedUICulture_ssss = new ULSEvent_ssss(41476113u);
			}
			return _eventESUnsupportedUICulture_ssss;
		}
	}

	public static ULSEvent_ss eventESIntegratedFailed_ss
	{
		get
		{
			if (_eventESIntegratedFailed_ss == null)
			{
				_eventESIntegratedFailed_ss = new ULSEvent_ss(41476114u);
			}
			return _eventESIntegratedFailed_ss;
		}
	}

	public static ULSEvent_ss eventESNoneFailed_ss
	{
		get
		{
			if (_eventESNoneFailed_ss == null)
			{
				_eventESNoneFailed_ss = new ULSEvent_ss(41476115u);
			}
			return _eventESNoneFailed_ss;
		}
	}

	public static ULSEvent_ss eventESStoredFailed_ss
	{
		get
		{
			if (_eventESStoredFailed_ss == null)
			{
				_eventESStoredFailed_ss = new ULSEvent_ss(41476116u);
			}
			return _eventESStoredFailed_ss;
		}
	}

	public static ULSEvent_sss eventESNoSSOUsername_sss
	{
		get
		{
			if (_eventESNoSSOUsername_sss == null)
			{
				_eventESNoSSOUsername_sss = new ULSEvent_sss(41476117u);
			}
			return _eventESNoSSOUsername_sss;
		}
	}

	public static ULSEvent_s eventESEncryptionTooLowWfe_s
	{
		get
		{
			if (_eventESEncryptionTooLowWfe_s == null)
			{
				_eventESEncryptionTooLowWfe_s = new ULSEvent_s(41476118u);
			}
			return _eventESEncryptionTooLowWfe_s;
		}
	}

	public static ULSEvent_ss eventESEncryptionTooLowEcs_ss
	{
		get
		{
			if (_eventESEncryptionTooLowEcs_ss == null)
			{
				_eventESEncryptionTooLowEcs_ss = new ULSEvent_ss(41476119u);
			}
			return _eventESEncryptionTooLowEcs_ss;
		}
	}

	public static ULSEvent_ eventESWfeInvalidSessionID
	{
		get
		{
			if (_eventESWfeInvalidSessionID == null)
			{
				_eventESWfeInvalidSessionID = new ULSEvent_(41476120u);
			}
			return _eventESWfeInvalidSessionID;
		}
	}

	public static ULSEvent_sss eventESSaveFailed_s
	{
		get
		{
			if (_eventESSaveFailed_s == null)
			{
				_eventESSaveFailed_s = new ULSEvent_sss(41476121u);
			}
			return _eventESSaveFailed_s;
		}
	}

	public static ULSEvent_sss eventESChartGreaterThanMaxChartSize_s
	{
		get
		{
			if (_eventESChartGreaterThanMaxChartSize_s == null)
			{
				_eventESChartGreaterThanMaxChartSize_s = new ULSEvent_sss(41476122u);
			}
			return _eventESChartGreaterThanMaxChartSize_s;
		}
	}

	public static ULSEvent_sss eventESChartImageGenFailed_s
	{
		get
		{
			if (_eventESChartImageGenFailed_s == null)
			{
				_eventESChartImageGenFailed_s = new ULSEvent_sss(41476123u);
			}
			return _eventESChartImageGenFailed_s;
		}
	}

	public static ULSEvent_s eventESFileNotDeletedDuringPurgeOfWorkbookCache_s
	{
		get
		{
			if (_eventESFileNotDeletedDuringPurgeOfWorkbookCache_s == null)
			{
				_eventESFileNotDeletedDuringPurgeOfWorkbookCache_s = new ULSEvent_s(41476124u);
			}
			return _eventESFileNotDeletedDuringPurgeOfWorkbookCache_s;
		}
	}

	public static ULSEvent_ssss eventESAbortedOpenOnRefreshFailure_ss
	{
		get
		{
			if (_eventESAbortedOpenOnRefreshFailure_ss == null)
			{
				_eventESAbortedOpenOnRefreshFailure_ss = new ULSEvent_ssss(41476125u);
			}
			return _eventESAbortedOpenOnRefreshFailure_ss;
		}
	}

	public static ULSEvent_sss eventESInternalSSOFailure_sss
	{
		get
		{
			if (_eventESInternalSSOFailure_sss == null)
			{
				_eventESInternalSSOFailure_sss = new ULSEvent_sss(41476126u);
			}
			return _eventESInternalSSOFailure_sss;
		}
	}

	public static ULSEvent_s eventESUnexpectedWorkbookFailure_s
	{
		get
		{
			if (_eventESUnexpectedWorkbookFailure_s == null)
			{
				_eventESUnexpectedWorkbookFailure_s = new ULSEvent_s(41476127u);
			}
			return _eventESUnexpectedWorkbookFailure_s;
		}
	}

	public static ULSEvent_s eventESWorkbookCacheCannotBeCreated_s
	{
		get
		{
			if (_eventESWorkbookCacheCannotBeCreated_s == null)
			{
				_eventESWorkbookCacheCannotBeCreated_s = new ULSEvent_s(41476128u);
			}
			return _eventESWorkbookCacheCannotBeCreated_s;
		}
	}

	public static ULSEvent_ eventESServiceStarting
	{
		get
		{
			if (_eventESServiceStarting == null)
			{
				_eventESServiceStarting = new ULSEvent_(41476129u);
			}
			return _eventESServiceStarting;
		}
	}

	public static ULSEvent_ eventESServiceStopped
	{
		get
		{
			if (_eventESServiceStopped == null)
			{
				_eventESServiceStopped = new ULSEvent_(41476130u);
			}
			return _eventESServiceStopped;
		}
	}

	public static ULSEvent_sss eventESWfeUnableToReachEcs_s
	{
		get
		{
			if (_eventESWfeUnableToReachEcs_s == null)
			{
				_eventESWfeUnableToReachEcs_s = new ULSEvent_sss(41476131u);
			}
			return _eventESWfeUnableToReachEcs_s;
		}
	}

	public static ULSEvent_ss eventESWfeEcsNotAvailable_ss
	{
		get
		{
			if (_eventESWfeEcsNotAvailable_ss == null)
			{
				_eventESWfeEcsNotAvailable_ss = new ULSEvent_ss(41476132u);
			}
			return _eventESWfeEcsNotAvailable_ss;
		}
	}

	public static ULSEvent_ eventESWfeNoEcsAvailable
	{
		get
		{
			if (_eventESWfeNoEcsAvailable == null)
			{
				_eventESWfeNoEcsAvailable = new ULSEvent_(41476133u);
			}
			return _eventESWfeNoEcsAvailable;
		}
	}

	public static ULSEvent_s eventESWfeInternalError_s
	{
		get
		{
			if (_eventESWfeInternalError_s == null)
			{
				_eventESWfeInternalError_s = new ULSEvent_s(41476134u);
			}
			return _eventESWfeInternalError_s;
		}
	}

	public static ULSEvent_sss eventESWfeInternalErrorWithException_sss
	{
		get
		{
			if (_eventESWfeInternalErrorWithException_sss == null)
			{
				_eventESWfeInternalErrorWithException_sss = new ULSEvent_sss(41476135u);
			}
			return _eventESWfeInternalErrorWithException_sss;
		}
	}

	public static ULSEvent_s eventESWfeEcsAdded_s
	{
		get
		{
			if (_eventESWfeEcsAdded_s == null)
			{
				_eventESWfeEcsAdded_s = new ULSEvent_s(41476136u);
			}
			return _eventESWfeEcsAdded_s;
		}
	}

	public static ULSEvent_s eventESWfeEcsRemoved_s
	{
		get
		{
			if (_eventESWfeEcsRemoved_s == null)
			{
				_eventESWfeEcsRemoved_s = new ULSEvent_s(41476137u);
			}
			return _eventESWfeEcsRemoved_s;
		}
	}

	public static ULSEvent_ssss eventESWfeWebException_ss
	{
		get
		{
			if (_eventESWfeWebException_ss == null)
			{
				_eventESWfeWebException_ss = new ULSEvent_ssss(41476138u);
			}
			return _eventESWfeWebException_ss;
		}
	}

	public static ULSEvent_ssss eventESWfeSoapException_ss
	{
		get
		{
			if (_eventESWfeSoapException_ss == null)
			{
				_eventESWfeSoapException_ss = new ULSEvent_ssss(41476139u);
			}
			return _eventESWfeSoapException_ss;
		}
	}

	public static ULSEvent_ eventESWfeUnableToDelegate
	{
		get
		{
			if (_eventESWfeUnableToDelegate == null)
			{
				_eventESWfeUnableToDelegate = new ULSEvent_(41476140u);
			}
			return _eventESWfeUnableToDelegate;
		}
	}

	public static ULSEvent_s eventESConfigDbAccessFailed_s
	{
		get
		{
			if (_eventESConfigDbAccessFailed_s == null)
			{
				_eventESConfigDbAccessFailed_s = new ULSEvent_s(41476141u);
			}
			return _eventESConfigDbAccessFailed_s;
		}
	}

	public static ULSEvent_ss eventESNoIntegratedConnectionsAllowed
	{
		get
		{
			if (_eventESNoIntegratedConnectionsAllowed == null)
			{
				_eventESNoIntegratedConnectionsAllowed = new ULSEvent_ss(41476142u);
			}
			return _eventESNoIntegratedConnectionsAllowed;
		}
	}

	public static ULSEvent_s eventESAccessDeniedToNonDomainAccount
	{
		get
		{
			if (_eventESAccessDeniedToNonDomainAccount == null)
			{
				_eventESAccessDeniedToNonDomainAccount = new ULSEvent_s(41476143u);
			}
			return _eventESAccessDeniedToNonDomainAccount;
		}
	}

	public static ULSEvent_ss eventESIRMedWorkbook
	{
		get
		{
			if (_eventESIRMedWorkbook == null)
			{
				_eventESIRMedWorkbook = new ULSEvent_ss(41476144u);
			}
			return _eventESIRMedWorkbook;
		}
	}

	public static ULSEvent_ss eventESMaxPrivateBytesExceeded
	{
		get
		{
			if (_eventESMaxPrivateBytesExceeded == null)
			{
				_eventESMaxPrivateBytesExceeded = new ULSEvent_ss(41476145u);
			}
			return _eventESMaxPrivateBytesExceeded;
		}
	}

	public static ULSEvent_ss eventESMemoryAllocationFailed
	{
		get
		{
			if (_eventESMemoryAllocationFailed == null)
			{
				_eventESMemoryAllocationFailed = new ULSEvent_ss(41476146u);
			}
			return _eventESMemoryAllocationFailed;
		}
	}

	public static ULSEvent_ eventESWfeLocalEcsNotRunning
	{
		get
		{
			if (_eventESWfeLocalEcsNotRunning == null)
			{
				_eventESWfeLocalEcsNotRunning = new ULSEvent_(41476147u);
			}
			return _eventESWfeLocalEcsNotRunning;
		}
	}

	public static ULSEvent_sss eventESUdfInitFailure
	{
		get
		{
			if (_eventESUdfInitFailure == null)
			{
				_eventESUdfInitFailure = new ULSEvent_sss(41476148u);
			}
			return _eventESUdfInitFailure;
		}
	}

	public static ULSEvent_ss eventESUdfLoadFailure
	{
		get
		{
			if (_eventESUdfLoadFailure == null)
			{
				_eventESUdfLoadFailure = new ULSEvent_ss(41476149u);
			}
			return _eventESUdfLoadFailure;
		}
	}

	public static ULSEvent_s eventESUdfNoUdfs
	{
		get
		{
			if (_eventESUdfNoUdfs == null)
			{
				_eventESUdfNoUdfs = new ULSEvent_s(41476150u);
			}
			return _eventESUdfNoUdfs;
		}
	}

	public static ULSEvent_sssss eventESUdfAmbiguityFound
	{
		get
		{
			if (_eventESUdfAmbiguityFound == null)
			{
				_eventESUdfAmbiguityFound = new ULSEvent_sssss(41476151u);
			}
			return _eventESUdfAmbiguityFound;
		}
	}

	public static ULSEvent_ssss eventESFailedToLoadWorkbook_WorkbookNotSupported_ss
	{
		get
		{
			if (_eventESFailedToLoadWorkbook_WorkbookNotSupported_ss == null)
			{
				_eventESFailedToLoadWorkbook_WorkbookNotSupported_ss = new ULSEvent_ssss(41476152u);
			}
			return _eventESFailedToLoadWorkbook_WorkbookNotSupported_ss;
		}
	}

	public static ULSEvent_ss eventESUdfUnsupportedClassAbstract
	{
		get
		{
			if (_eventESUdfUnsupportedClassAbstract == null)
			{
				_eventESUdfUnsupportedClassAbstract = new ULSEvent_ss(41476153u);
			}
			return _eventESUdfUnsupportedClassAbstract;
		}
	}

	public static ULSEvent_ss eventESUdfUnsupportedClassNoDefCtor
	{
		get
		{
			if (_eventESUdfUnsupportedClassNoDefCtor == null)
			{
				_eventESUdfUnsupportedClassNoDefCtor = new ULSEvent_ss(41476154u);
			}
			return _eventESUdfUnsupportedClassNoDefCtor;
		}
	}

	public static ULSEvent_ssss eventESUdfUnsupportedMethodBadArgumentModifier
	{
		get
		{
			if (_eventESUdfUnsupportedMethodBadArgumentModifier == null)
			{
				_eventESUdfUnsupportedMethodBadArgumentModifier = new ULSEvent_ssss(41476155u);
			}
			return _eventESUdfUnsupportedMethodBadArgumentModifier;
		}
	}

	public static ULSEvent_ssss eventESUdfUnsupportedMethodBadArgumentType
	{
		get
		{
			if (_eventESUdfUnsupportedMethodBadArgumentType == null)
			{
				_eventESUdfUnsupportedMethodBadArgumentType = new ULSEvent_ssss(41476156u);
			}
			return _eventESUdfUnsupportedMethodBadArgumentType;
		}
	}

	public static ULSEvent_ssss eventESUdfUnsupportedMethodBadReturnType
	{
		get
		{
			if (_eventESUdfUnsupportedMethodBadReturnType == null)
			{
				_eventESUdfUnsupportedMethodBadReturnType = new ULSEvent_ssss(41476157u);
			}
			return _eventESUdfUnsupportedMethodBadReturnType;
		}
	}

	public static ULSEvent_sss eventESUdfUnsupportedMethodNoReturnValueType
	{
		get
		{
			if (_eventESUdfUnsupportedMethodNoReturnValueType == null)
			{
				_eventESUdfUnsupportedMethodNoReturnValueType = new ULSEvent_sss(41476158u);
			}
			return _eventESUdfUnsupportedMethodNoReturnValueType;
		}
	}

	public static ULSEvent_s eventESDclNotTrusted_s
	{
		get
		{
			if (_eventESDclNotTrusted_s == null)
			{
				_eventESDclNotTrusted_s = new ULSEvent_s(41476159u);
			}
			return _eventESDclNotTrusted_s;
		}
	}

	public static ULSEvent_sssss eventESAllowExternalDataDisabled_sss
	{
		get
		{
			if (_eventESAllowExternalDataDisabled_sss == null)
			{
				_eventESAllowExternalDataDisabled_sss = new ULSEvent_sssss(41476160u);
			}
			return _eventESAllowExternalDataDisabled_sss;
		}
	}

	public static ULSEvent_sslss eventESQueryTimeout_ssdss
	{
		get
		{
			if (_eventESQueryTimeout_ssdss == null)
			{
				_eventESQueryTimeout_ssdss = new ULSEvent_sslss(41476161u);
			}
			return _eventESQueryTimeout_ssdss;
		}
	}

	public static ULSEvent_sss eventESInvalidODCFile_s
	{
		get
		{
			if (_eventESInvalidODCFile_s == null)
			{
				_eventESInvalidODCFile_s = new ULSEvent_sss(41476162u);
			}
			return _eventESInvalidODCFile_s;
		}
	}

	public static ULSEvent_ssss eventESUdfException
	{
		get
		{
			if (_eventESUdfException == null)
			{
				_eventESUdfException = new ULSEvent_ssss(41476163u);
			}
			return _eventESUdfException;
		}
	}

	public static ULSEvent_sss eventESConfigDbPropertySet_sss
	{
		get
		{
			if (_eventESConfigDbPropertySet_sss == null)
			{
				_eventESConfigDbPropertySet_sss = new ULSEvent_sss(41476164u);
			}
			return _eventESConfigDbPropertySet_sss;
		}
	}

	public static ULSEvent_ssss eventESConfigDbListEntryAdded_ssss
	{
		get
		{
			if (_eventESConfigDbListEntryAdded_ssss == null)
			{
				_eventESConfigDbListEntryAdded_ssss = new ULSEvent_ssss(41476165u);
			}
			return _eventESConfigDbListEntryAdded_ssss;
		}
	}

	public static ULSEvent_ssssss eventESConfigDbListEntryAdded_ssssss
	{
		get
		{
			if (_eventESConfigDbListEntryAdded_ssssss == null)
			{
				_eventESConfigDbListEntryAdded_ssssss = new ULSEvent_ssssss(41476166u);
			}
			return _eventESConfigDbListEntryAdded_ssssss;
		}
	}

	public static ULSEvent_ssss eventESConfigDbListEntryModified_ssss
	{
		get
		{
			if (_eventESConfigDbListEntryModified_ssss == null)
			{
				_eventESConfigDbListEntryModified_ssss = new ULSEvent_ssss(41476167u);
			}
			return _eventESConfigDbListEntryModified_ssss;
		}
	}

	public static ULSEvent_ssssss eventESConfigDbListEntryModified_sssss
	{
		get
		{
			if (_eventESConfigDbListEntryModified_sssss == null)
			{
				_eventESConfigDbListEntryModified_sssss = new ULSEvent_ssssss(41476168u);
			}
			return _eventESConfigDbListEntryModified_sssss;
		}
	}

	public static ULSEvent_ssss eventESConfigDbListEntryRemoved_sss
	{
		get
		{
			if (_eventESConfigDbListEntryRemoved_sss == null)
			{
				_eventESConfigDbListEntryRemoved_sss = new ULSEvent_ssss(41476169u);
			}
			return _eventESConfigDbListEntryRemoved_sss;
		}
	}

	public static ULSEvent_ssssss eventESConfigDbListEntryRemoved_sssss
	{
		get
		{
			if (_eventESConfigDbListEntryRemoved_sssss == null)
			{
				_eventESConfigDbListEntryRemoved_sssss = new ULSEvent_ssssss(41476170u);
			}
			return _eventESConfigDbListEntryRemoved_sssss;
		}
	}

	public static ULSEvent_lss eventESQueryQueued_dss
	{
		get
		{
			if (_eventESQueryQueued_dss == null)
			{
				_eventESQueryQueued_dss = new ULSEvent_lss(41476171u);
			}
			return _eventESQueryQueued_dss;
		}
	}

	public static ULSEvent_sss eventESFailedToLoadWorkbook_WorkbookInternalLimit_s
	{
		get
		{
			if (_eventESFailedToLoadWorkbook_WorkbookInternalLimit_s == null)
			{
				_eventESFailedToLoadWorkbook_WorkbookInternalLimit_s = new ULSEvent_sss(41476172u);
			}
			return _eventESFailedToLoadWorkbook_WorkbookInternalLimit_s;
		}
	}

	public static ULSEvent_s eventESProcessIdentityCantRetrieveFile_s
	{
		get
		{
			if (_eventESProcessIdentityCantRetrieveFile_s == null)
			{
				_eventESProcessIdentityCantRetrieveFile_s = new ULSEvent_s(41476173u);
			}
			return _eventESProcessIdentityCantRetrieveFile_s;
		}
	}

	public static ULSEvent_sss eventESPartiallySupportedDataCulture_ss
	{
		get
		{
			if (_eventESPartiallySupportedDataCulture_ss == null)
			{
				_eventESPartiallySupportedDataCulture_ss = new ULSEvent_sss(41476174u);
			}
			return _eventESPartiallySupportedDataCulture_ss;
		}
	}

	public static ULSEvent_ss eventESUserEnteredEditSession
	{
		get
		{
			if (_eventESUserEnteredEditSession == null)
			{
				_eventESUserEnteredEditSession = new ULSEvent_ss(41476175u);
			}
			return _eventESUserEnteredEditSession;
		}
	}

	public static ULSEvent_ss eventESUserExitedEditSession
	{
		get
		{
			if (_eventESUserExitedEditSession == null)
			{
				_eventESUserExitedEditSession = new ULSEvent_ss(41476176u);
			}
			return _eventESUserExitedEditSession;
		}
	}

	public static ULSEvent_ssssss eventESTemplateFileLocaleNotFound_ssssss
	{
		get
		{
			if (_eventESTemplateFileLocaleNotFound_ssssss == null)
			{
				_eventESTemplateFileLocaleNotFound_ssssss = new ULSEvent_ssssss(41476177u);
			}
			return _eventESTemplateFileLocaleNotFound_ssssss;
		}
	}

	public static ULSEvent_sss eventESTemplateFileMissing_sss
	{
		get
		{
			if (_eventESTemplateFileMissing_sss == null)
			{
				_eventESTemplateFileMissing_sss = new ULSEvent_sss(41476178u);
			}
			return _eventESTemplateFileMissing_sss;
		}
	}

	public static ULSEvent_lssss eventESNullAccessViolation_dss
	{
		get
		{
			if (_eventESNullAccessViolation_dss == null)
			{
				_eventESNullAccessViolation_dss = new ULSEvent_lssss(41476179u);
			}
			return _eventESNullAccessViolation_dss;
		}
	}

	public static ULSEvent_lssss eventESNonNullAccessViolation_dss
	{
		get
		{
			if (_eventESNonNullAccessViolation_dss == null)
			{
				_eventESNonNullAccessViolation_dss = new ULSEvent_lssss(41476180u);
			}
			return _eventESNonNullAccessViolation_dss;
		}
	}

	public static ULSEvent_ssss eventESArrayOutOfBounds_ss
	{
		get
		{
			if (_eventESArrayOutOfBounds_ss == null)
			{
				_eventESArrayOutOfBounds_ss = new ULSEvent_ssss(41476181u);
			}
			return _eventESArrayOutOfBounds_ss;
		}
	}

	public static ULSEvent_s eventESSessionMemoryExceeded_s
	{
		get
		{
			if (_eventESSessionMemoryExceeded_s == null)
			{
				_eventESSessionMemoryExceeded_s = new ULSEvent_s(41476182u);
			}
			return _eventESSessionMemoryExceeded_s;
		}
	}

	public static ULSEvent_s eventESSiteCollectionMemoryExceeded_s
	{
		get
		{
			if (_eventESSiteCollectionMemoryExceeded_s == null)
			{
				_eventESSiteCollectionMemoryExceeded_s = new ULSEvent_s(41476183u);
			}
			return _eventESSiteCollectionMemoryExceeded_s;
		}
	}

	public static ULSEvent_s eventESSiteCollectionCPUUsageExceeded_s
	{
		get
		{
			if (_eventESSiteCollectionCPUUsageExceeded_s == null)
			{
				_eventESSiteCollectionCPUUsageExceeded_s = new ULSEvent_s(41476184u);
			}
			return _eventESSiteCollectionCPUUsageExceeded_s;
		}
	}

	public static ULSEvent_s eventESSiteCollectionChartCPUUsageExceeded_s
	{
		get
		{
			if (_eventESSiteCollectionChartCPUUsageExceeded_s == null)
			{
				_eventESSiteCollectionChartCPUUsageExceeded_s = new ULSEvent_s(41476185u);
			}
			return _eventESSiteCollectionChartCPUUsageExceeded_s;
		}
	}

	public static ULSEvent_s eventESXlsConversionFailed_s
	{
		get
		{
			if (_eventESXlsConversionFailed_s == null)
			{
				_eventESXlsConversionFailed_s = new ULSEvent_s(41476186u);
			}
			return _eventESXlsConversionFailed_s;
		}
	}

	public static ULSEvent_sss eventESWorkbookLoadFailed_s
	{
		get
		{
			if (_eventESWorkbookLoadFailed_s == null)
			{
				_eventESWorkbookLoadFailed_s = new ULSEvent_sss(41476187u);
			}
			return _eventESWorkbookLoadFailed_s;
		}
	}

	public static ULSEvent_s eventESWorkbookSaveFailed_s
	{
		get
		{
			if (_eventESWorkbookSaveFailed_s == null)
			{
				_eventESWorkbookSaveFailed_s = new ULSEvent_s(41476188u);
			}
			return _eventESWorkbookSaveFailed_s;
		}
	}

	public static ULSEvent_s eventESWorkbookRefreshLockFailed_s
	{
		get
		{
			if (_eventESWorkbookRefreshLockFailed_s == null)
			{
				_eventESWorkbookRefreshLockFailed_s = new ULSEvent_s(41476189u);
			}
			return _eventESWorkbookRefreshLockFailed_s;
		}
	}

	public static ULSEvent_s eventESSiteCollectionAggregateConversionTimeExceeded_s
	{
		get
		{
			if (_eventESSiteCollectionAggregateConversionTimeExceeded_s == null)
			{
				_eventESSiteCollectionAggregateConversionTimeExceeded_s = new ULSEvent_s(41476190u);
			}
			return _eventESSiteCollectionAggregateConversionTimeExceeded_s;
		}
	}

	public static ULSEvent_s eventESSiteCollectionTooManyConversions_s
	{
		get
		{
			if (_eventESSiteCollectionTooManyConversions_s == null)
			{
				_eventESSiteCollectionTooManyConversions_s = new ULSEvent_s(41476191u);
			}
			return _eventESSiteCollectionTooManyConversions_s;
		}
	}

	public static ULSEvent_sss eventESExternalDataProviderMessage_sss
	{
		get
		{
			if (_eventESExternalDataProviderMessage_sss == null)
			{
				_eventESExternalDataProviderMessage_sss = new ULSEvent_sss(41476192u);
			}
			return _eventESExternalDataProviderMessage_sss;
		}
	}

	protected ULSEvent(uint value)
		: base(value)
	{
	}
}
