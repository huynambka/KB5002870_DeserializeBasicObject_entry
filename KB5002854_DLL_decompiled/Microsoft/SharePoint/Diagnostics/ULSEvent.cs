using Microsoft.SharePoint.Diagnostics.ULSEventTemplates;

namespace Microsoft.SharePoint.Diagnostics;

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

	private static ULSEvent_is _eventWSSDebugError;

	private static ULSEvent_is _eventWSSDebugWarning;

	private static ULSEvent_is _eventWSSDebugInformation;

	private static ULSEvent_s _eventULS2120;

	private static ULSEvent_s _eventULS2121;

	private static ULSEvent_s _eventULS2122;

	private static ULSEvent_s _eventWSSHealthAnalyzerError_s;

	private static ULSEvent_s _eventWSSHealthAnalyzerWarning_s;

	private static ULSEvent_s _eventWSSHealthAnalyzerInformation_s;

	private static ULSEvent_sss _eventWSSLoginFailed;

	private static ULSEvent_s _eventWSSBackupPermFailure;

	private static ULSEvent_ss _eventWSSServerNotFound;

	private static ULSEvent_s _eventWSSNetworkProtocolFailure;

	private static ULSEvent_ _eventWSSNoADPerm;

	private static ULSEvent_s _eventWSSNoADOU;

	private static ULSEvent_s _eventWSSUnsupportedSQLVersion;

	private static ULSEvent_sss _eventWSSDatabaseFull;

	private static ULSEvent_ss _eventWSSUncleanDatabase;

	private static ULSEvent_sss _eventWSSDatabaseNotFound;

	private static ULSEvent_s _eventULS3861;

	private static ULSEvent_s _eventULS3863;

	private static ULSEvent_s _eventULS3899;

	private static ULSEvent_ss _eventWSSDatabaseReadOnly;

	private static ULSEvent_ss _eventWSSWrongCollation;

	private static ULSEvent_s _eventULS5006;

	private static ULSEvent_s _eventULS5007;

	private static ULSEvent_s _eventULS5008;

	private static ULSEvent_s _eventULS5009;

	private static ULSEvent_s _eventULS5010;

	private static ULSEvent_s _eventULS5011;

	private static ULSEvent_s _eventULS5012;

	private static ULSEvent_ssss _eventWSS_Irm_HrEncryptDecrypt_HrIsProtected_Threw;

	private static ULSEvent_ssss _eventWSS_Irm_HrEncryptDecrypt_HrInit_Threw;

	private static ULSEvent_ssss _eventWSS_Irm_HrEncryptDecrypt_HrProtect_Threw;

	private static ULSEvent_ssss _eventWSS_Irm_HrEncryptDecrypt_HrUnprotect_Threw;

	private static ULSEvent_sssssx _eventWSS_Irm_HrEncryptDecrypt_HrProtect_Failed;

	private static ULSEvent_sssssx _eventWSS_Irm_HrEncryptDecrypt_HrUnprotect_Failed;

	private static ULSEvent_ss _eventWSS_Irm_HrInitProtector_HrInit_Start;

	private static ULSEvent_ss _eventWSS_Irm_HrInitProtector_HrInit_Threw;

	private static ULSEvent_ssx _eventWSS_Irm_HrInitProtector_HrInit_Failed;

	private static ULSEvent_ss _eventWSS_Irm_HrInitProtector_HrInit_Stop;

	private static ULSEvent_ss _eventWSS_Irm_HrInitProtectors_Protector_Start;

	private static ULSEvent_s _eventWSS_Irm_HrInitProtectors_Protector_InvalidCLSID;

	private static ULSEvent_ssx _eventWSS_Irm_HrInitProtectors_Protector_CoCreate1_Failed;

	private static ULSEvent_ssx _eventWSS_Irm_HrInitProtectors_Protector_CoCreate2_Failed;

	private static ULSEvent_ssx _eventWSS_Irm_HrInitProtectors_Protector_QI_Failed;

	private static ULSEvent_ss _eventWSS_Irm_HrInitProtectors_Protector_Stop;

	private static ULSEvent_sx _eventWSS_Irm_HrInitProtectors_Protector_GetExt_Failed;

	private static ULSEvent_s _eventWSS_Irm_HrEncryptDecrypt_Protector_InitFailed;

	private static ULSEvent_ix _eventWSS_Irm_Client_DrmGetServLoc_ELSE;

	private static ULSEvent_ssx _eventWSS_Irm_Client_HrSetSignedIL;

	private static ULSEvent_ssx _eventWSS_Irm_Client_HrSetServerEUL;

	private static ULSEvent_ssx _eventWSS_Irm_Client_HrInitSignedIL;

	private static ULSEvent_ssx _eventWSS_Irm_Client_HrInitEULCert_ELSE;

	private static ULSEvent_ssx _eventWSS_Irm_Client_HrInitEncryptors;

	private static ULSEvent_ssssssx _eventWSS_Irm_Client_HrAddRight_DRMAddRightWithUser;

	private static ULSEvent_ssx _eventWSS_Irm_Client_HrInitSignedIL_DRMSetAppSpecData;

	private static ULSEvent_sssx _eventWSS_Irm_Client_HrInitSignedIL_DRMSetNameAndDescription;

	private static ULSEvent_sssx _eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_ELSE;

	private static ULSEvent_sssx _eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_SrNF;

	private static ULSEvent_sssx _eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_SvNF;

	private static ULSEvent_sssx _eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_AF;

	private static ULSEvent_sssx _eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_CLC;

	private static ULSEvent_ssx _eventWSS_Irm_Client_HrInitEULCert_DRMAcquireLicense_OOM;

	private static ULSEvent_ssx _eventWSS_Irm_Client_HrInitEULCert_DRMAcquireLicense_NMA;

	private static ULSEvent_ssx _eventWSS_Irm_Client_HrInitEULCert_DRMAcquireLicense_NGA;

	private static ULSEvent_ssx _eventWSS_Irm_Client_HrInitEULCert_DRMAcquireLicense_SNF;

	private static ULSEvent_ssx _eventWSS_Irm_Client_HrInitEULCert_DRMAcquireLicense_LAF;

	private static ULSEvent_ssx _eventWSS_Irm_Client_HrInitEncryptors_HrGuidListFromIL;

	private static ULSEvent_x _eventWSS_Irm_Client_HrInit_HrInitPublishingUser;

	private static ULSEvent_x _eventWSS_Irm_Client_HrInit_HrInitServiceLoc;

	private static ULSEvent_x _eventWSS_Irm_Client_HrInit_HrInitILTemplate;

	private static ULSEvent_x _eventWSS_Irm_Client_HrInit_RetryFail;

	private static ULSEvent_ _eventWSS_Irm_Client_SetRequestingUser_UserEmailIsEmpty;

	private static ULSEvent_ssss _eventWSSNotEnoughPermission;

	private static ULSEvent_s _eventULS5215;

	private static ULSEvent_s _eventULS5218;

	private static ULSEvent_s _eventULS5219;

	private static ULSEvent_s _eventULS5220;

	private static ULSEvent_s _eventULS5399;

	private static ULSEvent_s _eventULS5428;

	private static ULSEvent_s _eventULS5435;

	private static ULSEvent_s _eventULS5446;

	private static ULSEvent_s _eventULS5447;

	private static ULSEvent_s _eventULS5448;

	private static ULSEvent_s _eventULS5449;

	private static ULSEvent_s _eventULS5450;

	private static ULSEvent_s _eventULS5451;

	private static ULSEvent_s _eventULS5452;

	private static ULSEvent_s _eventULS5453;

	private static ULSEvent_s _eventULS5474;

	private static ULSEvent_s _eventULS5475;

	private static ULSEvent_s _eventULS5476;

	private static ULSEvent_s _eventULS5477;

	private static ULSEvent_s _eventULS5478;

	private static ULSEvent_s _eventULS5479;

	private static ULSEvent_s _eventULS5480;

	private static ULSEvent_s _eventULS5481;

	private static ULSEvent_s _eventULS5499;

	private static ULSEvent_s _eventULS5501;

	private static ULSEvent_s _eventULS5502;

	private static ULSEvent_s _eventULS5503;

	private static ULSEvent_s _eventULS5504;

	private static ULSEvent_s _eventULS5505;

	private static ULSEvent_s _eventULS5506;

	private static ULSEvent_s _eventULS5508;

	private static ULSEvent_s _eventULS5509;

	private static ULSEvent_s _eventULS5512;

	private static ULSEvent_s _eventULS5513;

	private static ULSEvent_s _eventULS5514;

	private static ULSEvent_s _eventULS5515;

	private static ULSEvent_is _eventULS5586;

	private static ULSEvent_s _eventULS5588;

	private static ULSEvent_s _eventULS5589;

	private static ULSEvent_ss _eventULS5592;

	private static ULSEvent_s _eventULS5617;

	private static ULSEvent_s _eventULS5629;

	private static ULSEvent_s _eventULS5635;

	private static ULSEvent_s _eventULS5636;

	private static ULSEvent_is _eventULS5644;

	private static ULSEvent_is _eventULS5645;

	private static ULSEvent_s _eventULS5711;

	private static ULSEvent_s _eventULS5712;

	private static ULSEvent_s _eventULS5719;

	private static ULSEvent_sss _eventWSSDuplicateUniqueIndex;

	private static ULSEvent_sss _eventWSSPrimaryKeyViolation;

	private static ULSEvent_s _eventULS5764;

	private static ULSEvent_s _eventULS5765;

	private static ULSEvent_s _eventULS5766;

	private static ULSEvent_s _eventULS5767;

	private static ULSEvent_ss _eventULS5770;

	private static ULSEvent_sssx _eventWSS_Irm_Client_HrInitSignedIL_IpcCreateLicenseFromScratch;

	private static ULSEvent_ssx _eventWSS_Irm_Client_HrInitEULCert_IpcCreateLicense;

	private static ULSEvent_ssx _eventWSS_Irm_Client_HrInitEULCert_IpcSerializeLicense;

	private static ULSEvent_ssx _eventWSS_Irm_Client_HrInitEncryptors_IpcGetKey;

	private static ULSEvent_x _eventWSS_Irm_Client_HrGuidListFromIL_IpcGetLicenseProperty;

	private static ULSEvent_ _eventWSS_Irm_Client_HrIpcAddRight_EmptyUserEmail;

	private static ULSEvent_x _eventWSS_Irm_Client_HrIpcAddRight_IpcGetLicenseProperty;

	private static ULSEvent_x _eventWSS_Irm_IpcClient_HrInit_Stop;

	private static ULSEvent_x _eventWSS_Irm_IpcClient_HrInitILTemplate_Stop;

	private static ULSEvent_x _eventWSS_Irm_IpcClient_HrInitILTemplate_GetTemplateIssuerList;

	private static ULSEvent_x _eventWSS_Irm_IpcClient_HrInitILTemplate_TemplateIssuerCount;

	private static ULSEvent_x _eventWSS_Irm_IpcClient_HrInitILTemplate_CreateLicenseFromScratch;

	private static ULSEvent_sx _eventWSS_Irm_IpcClient_HrInitSignedIL_SetLicenseRefUrl;

	private static ULSEvent_x _eventWSS_Irm_IpcClient_HrInitEULCert_AddAdminRight;

	private static ULSEvent_s _eventWSS_Irm_IpcClient_HrInitILTemplate_RmsConnectionInfo;

	private static ULSEvent_x _eventWSS_Irm_HrEncryptDecrypt_GetSubscriptionCertServerUrl;

	private static ULSEvent_ _eventWSS_Irm_HrEncryptDecrypt_SubscriptionCertServerUrlEmpty;

	private static ULSEvent_s _eventWSS_Irm_HrEncryptDecrypt_EnsureClientForSubscription;

	private static ULSEvent_ix _eventWSS_Irm_HrEncryptDecrypt_EnsureClientFail;

	private static ULSEvent_ix _eventWSS_Irm_HrEncryptDecrypt_IrmDocumentInitFail;

	private static ULSEvent_x _eventWSS_Irm_Client_HrInit_HrInitIpcDll;

	private static ULSEvent_x _eventWSS_Irm_IpcClient_HrInitILTemplate_GetTemplateIssuerList_Online;

	private static ULSEvent_ _eventWSS_Irm_IpcClient_HrInitILTemplate_SetCertificateContext;

	private static ULSEvent_ _eventWSS_Irm_IpcClient_HrInitILTemplate_GetTemplatesNeedsOnlineAccess;

	private static ULSEvent_x _eventWSS_Irm_IpcClient_HrInitClientAuthCert_CertOpenStore_Fail;

	private static ULSEvent_sx _eventWSS_Irm_IpcClient_HrInitClientAuthCert_CertFindCertificateInStore_Fail;

	private static ULSEvent_x _eventWSS_Irm_IpcClient_HrInitClientAuthCert_Fail;

	private static ULSEvent_s _eventWSS_Irm_IpcClient_HrInitClientAuthCert_CertFindCertificateInStore_Success;

	private static ULSEvent_ss _eventWSSCreateSiteFailed;

	private static ULSEvent_ss _eventWSSCannotReadADObject;

	private static ULSEvent_s _eventULS6143;

	private static ULSEvent_s _eventWSSCannotWriteConfigCache;

	private static ULSEvent_sss _eventWSSAAMUpdateFailed;

	private static ULSEvent_sss _eventWSSJobExecutionFailed;

	private static ULSEvent_sssx _eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_SE;

	private static ULSEvent_sssx _eventWSS_Irm_Client_HrInitSignedIL2_DRMGetSignedIL_SE;

	private static ULSEvent_ss _eventULS6463;

	private static ULSEvent_ss _eventULS6464;

	private static ULSEvent_s _eventULS6465;

	private static ULSEvent_ _eventULS6478;

	private static ULSEvent_ssss _eventWSSCannotWriteRegistry;

	private static ULSEvent_ssss _eventWSSCannotWriteFile;

	private static ULSEvent_s _eventWSSAppPoolUsingKerberos;

	private static ULSEvent_s _eventULS6592;

	private static ULSEvent_s _eventULS6593;

	private static ULSEvent_s _eventULS6594;

	private static ULSEvent_s _eventULS6595;

	private static ULSEvent_s _eventULS6599;

	private static ULSEvent_ss _eventULS6606;

	private static ULSEvent_ss _eventULS6607;

	private static ULSEvent_ss _eventULS6608;

	private static ULSEvent_ss _eventULS6609;

	private static ULSEvent_s _eventULS6610;

	private static ULSEvent_s _eventULS6614;

	private static ULSEvent_s _eventULS6615;

	private static ULSEvent_s _eventULS6616;

	private static ULSEvent_s _eventULS6617;

	private static ULSEvent_s _eventULS6620;

	private static ULSEvent_s _eventULS6621;

	private static ULSEvent_s _eventULS6622;

	private static ULSEvent_s _eventULS6623;

	private static ULSEvent_s _eventULS6624;

	private static ULSEvent_s _eventULS6625;

	private static ULSEvent_s _eventULS6626;

	private static ULSEvent_s _eventULS6629;

	private static ULSEvent_ss _eventULS6630;

	private static ULSEvent_s _eventULS6631;

	private static ULSEvent_s _eventULS6633;

	private static ULSEvent_ss _eventULS6634;

	private static ULSEvent_s _eventULS6635;

	private static ULSEvent_s _eventULS6636;

	private static ULSEvent_s _eventWSSEventManagerError;

	private static ULSEvent_ss _eventULS6753;

	private static ULSEvent_ss _eventULS6754;

	private static ULSEvent_ss _eventULS6755;

	private static ULSEvent_ss _eventULS6756;

	private static ULSEvent_ss _eventULS6757;

	private static ULSEvent_ss _eventULS6758;

	private static ULSEvent_ss _eventULS6759;

	private static ULSEvent_s _eventULS6768;

	private static ULSEvent_s _eventULS6769;

	private static ULSEvent_s _eventULS6772;

	private static ULSEvent_s _eventWSS_EMail_Bad_Host;

	private static ULSEvent_s _eventWSS_EMail_Cannot_Connect;

	private static ULSEvent_s _eventWSS_EMail_SMTP_Error;

	private static ULSEvent_ss _eventULS6870;

	private static ULSEvent_s _eventULS6871;

	private static ULSEvent_s _eventULS6872;

	private static ULSEvent_s _eventULS6873;

	private static ULSEvent_s _eventULS6874;

	private static ULSEvent_sss _eventULS6875;

	private static ULSEvent_s _eventULS7022;

	private static ULSEvent_ssss _eventWSSServiceProvisionFailed;

	private static ULSEvent_ _eventWSSBackupTimerCreationFailure;

	private static ULSEvent_ss _eventULS7037;

	private static ULSEvent_ss _eventULS7038;

	private static ULSEvent_s _eventULS7039;

	private static ULSEvent_ss _eventULS7040;

	private static ULSEvent_s _eventULS7041;

	private static ULSEvent_ssss _eventULS7042;

	private static ULSEvent_s _eventULS7043;

	private static ULSEvent_si _eventULS7045;

	private static ULSEvent_s _eventULS7047;

	private static ULSEvent_ss _eventULS7049;

	private static ULSEvent_s _eventULS7050;

	private static ULSEvent_s _eventWSSSecondStageRecycleFull;

	private static ULSEvent_s _eventULS7399;

	private static ULSEvent_s _eventULS7883;

	private static ULSEvent_s _eventULS7884;

	private static ULSEvent_s _eventULS7885;

	private static ULSEvent_s _eventULS7886;

	private static ULSEvent_s _eventULS7935;

	private static ULSEvent_s _eventULS7936;

	private static ULSEvent_s _eventULS7937;

	private static ULSEvent_s _eventULS7942;

	private static ULSEvent_s _eventULS7943;

	private static ULSEvent_s _eventULS7944;

	private static ULSEvent_s _eventULS7945;

	private static ULSEvent_s _eventULS7946;

	private static ULSEvent_ _eventULS7947;

	private static ULSEvent_ _eventULS7948;

	private static ULSEvent_ _eventULS7949;

	private static ULSEvent_ _eventULS7950;

	private static ULSEvent_ _eventULS7951;

	private static ULSEvent_s _eventULS8018;

	private static ULSEvent_s _eventWSS_CannotFindAspClrVersion;

	private static ULSEvent_s _eventWSS_IisInstanceIdInUse;

	private static ULSEvent_s _eventWSS_ErrorRestartingTimerService;

	private static ULSEvent_ss _eventWSSFailedTrimAuditLog_ss;

	private static ULSEvent_ss _eventWSSAuditLogTrimInformation_ss;

	private static ULSEvent_ss _eventWSSAuditLogTooBig_ss;

	private static ULSEvent_sss _eventWSS_PasswordManagement_WillSoonChange;

	private static ULSEvent_ssss _eventWSS_PasswordManagement_WillSoonExpire;

	private static ULSEvent_ss _eventWSSAuditLogTrimmingCancelled_ss;

	private static ULSEvent_s _eventWSS_PasswordManagement_MissingSmtpServer;

	private static ULSEvent_s _eventWSS_SubmitFileMoveFailed_s;

	private static ULSEvent_s _eventULS2152;

	private static ULSEvent_ss _eventWSSFailedConnectedApplicationAddressRefreshJob;

	private static ULSEvent_ss _eventWSS_ThrottlingStart;

	private static ULSEvent_ss _eventWSS_PerformanceCounterUpdateFailure;

	private static ULSEvent_ _eventULS2155;

	private static ULSEvent_s _eventWSSFarmUpgradeLockReleaseFailed;

	private static ULSEvent_s _eventWSSFarmUpgradeLockAcquireFailed;

	private static ULSEvent_s _eventULS8055;

	private static ULSEvent_ss _eventWSSAuditLogTrimmedWithoutRecord_ss;

	private static ULSEvent_sss _eventWSSAuditLogTrimmedTooBig_sss;

	private static ULSEvent_ssss _eventWSS_PasswordManagement_HasExpired;

	private static ULSEvent_sss _eventAAMNotConfigured;

	private static ULSEvent_s _eventWSS_ServerUnhealthy;

	private static ULSEvent_ss _eventWSS_DiskQuotaWarning;

	private static ULSEvent_sss _eventWSS_ThrottlingStop;

	private static ULSEvent_ _eventBSqmDispatcherStarted;

	private static ULSEvent_sss _eventWSSFarmBackupRestoreInformation;

	private static ULSEvent_ssss _eventWSSSiteCollectionBackupRestoreInformation;

	private static ULSEvent_s _eventULS8066;

	private static ULSEvent_ss _eventWSSUpgradeWorkItemFailed_ss;

	private static ULSEvent_ss _eventWSSLocalAccountInFarmWarning;

	private static ULSEvent_sss _eventWSSAddedDelegatedAdmin;

	private static ULSEvent_s _eventWSS_TopologyService_GetEndpoints_Error;

	private static ULSEvent_s _eventWSS_TopologyService_EnumerateSharedServiceApplications_Error;

	private static ULSEvent_s _eventWSSUsageError_ss;

	private static ULSEvent_s _eventWSSUsageWarning_ss;

	private static ULSEvent_s _eventWSS_CertificateValidationPolicyRefreshFailure;

	private static ULSEvent_s _eventSharedServices_NoOnlineServiceInstancesInLocalFarm;

	private static ULSEvent_ss _eventSharedServices_NoOnlineServiceInstancesInRemoteFarm;

	private static ULSEvent_ss _eventBdcMetadataException;

	private static ULSEvent_sss _eventBdcDatabaseAdapterConnectionException;

	private static ULSEvent_ssss _eventBdcDatabaseAdapterExecutionException;

	private static ULSEvent_ssss _eventBdcWebServiceProxyGenerationException;

	private static ULSEvent_sssss _eventBdcWebServiceAdapterExecutionException;

	private static ULSEvent_sssss _eventBdcWebServiceAdapterWebException;

	private static ULSEvent_ss _eventBdcServiceApplicationProxyUnexpectedException;

	private static ULSEvent_ss _eventBdcServiceSqlException;

	private static ULSEvent_sss _eventWSSAddedFarmAdmin;

	private static ULSEvent_ss _eventWSS_OnProcessIdentityChangedEventFailure;

	private static ULSEvent_ss _eventWSS_OnDependentProcessIdentityChangedEventFailure;

	private static ULSEvent_ _eventSharedServices_Claim_NoLocalSigningCertificate;

	private static ULSEvent_s _eventSharedServices_Claim_CantCreateSigningCredential;

	private static ULSEvent_s _eventSharedServices_Claim_CantEstablishEndPointForContext;

	private static ULSEvent_s _eventSharedServices_Claim_CantIssueSecurityToken;

	private static ULSEvent_sss _eventSharedServices_Claim_ClaimProviderError;

	private static ULSEvent_s _eventWSS_PasswordManagement_AdminServiceDown;

	private static ULSEvent_ss _eventSharedServices_NoDefaultServiceEndpoint;

	private static ULSEvent_ssss _eventWSS_UsageProviderChange;

	private static ULSEvent_ssss _eventWSS_CertificateValidationErrorsEncountered;

	private static ULSEvent_ssisisiis _eventSharedServices_RoundRobinServiceLoadBalancerFailureEvent;

	private static ULSEvent_ss _eventRequestManagement_PingValidationFailedLow;

	private static ULSEvent_ss _eventRequestManagement_PingValidationFailedMedium;

	private static ULSEvent_ss _eventRequestManagement_PingValidationFailedHigh;

	private static ULSEvent_sss _eventRequestManagement_PingValidationPassed;

	private static ULSEvent_s _eventWSS_UsageTableExceededMaxBytes;

	private static ULSEvent_ss _eventWSS_ThrottlingSecondStage;

	private static ULSEvent_s _eventWSS_CertificateValidationExceededThreshold;

	private static ULSEvent_ss _eventWSSSqlServerFailoverDetected;

	private static ULSEvent_ss _eventWSSSqlServerFailbackDetected;

	private static ULSEvent_s _eventWSS_AuditSiteCollectionAdminAdded;

	private static ULSEvent_s _eventWSS_AuditSiteCollectionAdminRemoved;

	private static ULSEvent_s _eventWSS_AuditSiteCollectionCreated;

	private static ULSEvent_s _eventWSS_AuditSiteCollectionAdminChangeRequested;

	private static ULSEvent_s _eventWSS_AuditSiteCollectionCreationRequested;

	private static ULSEvent_s _eventWSS_FailedToLoadAssemblyWithDifferentGrantSet;

	private static ULSEvent_ss _eventWSS_AntivirusFailure;

	private static ULSEvent_ssss _eventWSS_LicenseRenewalTimerJobExecutionFailed;

	private static ULSEvent_sss _eventWSS_AppStateSyncTimerJobExecutionFailed;

	private static ULSEvent_sss _eventWSS_FastRevocationTimerJobExecutionFailed;

	private static ULSEvent_sss _eventWSS_InternalAppStateSyncTimerJobExecutionFailed;

	private static ULSEvent_s _eventWSS_DistributedCacheHostIsDown;

	private static ULSEvent_s _eventWSS_DistributedCacheItemsEviction;

	private static ULSEvent_s _eventWSS_DistributedCacheItemsWillSoonEvict;

	private static ULSEvent_sss _eventAppLifecycle_SecretRollFailed;

	private static ULSEvent_s _eventWSS_ContextTokenRequestFailed;

	private static ULSEvent_ss _eventSPSQLLatencyProvider_Failures;

	private static ULSEvent_ss _eventSPSQLLatencyProvider_Latency;

	private static ULSEvent_s _eventWSSSiteCreationResult;

	private static ULSEvent_ _eventWSS_WnsNotificationFailure;

	private static ULSEvent_sss _eventWSS_ScanFailureOnFile;

	private static ULSEvent_s _eventAuthentication_TokenRefreshFailed_EventId_8347;

	private static ULSEvent_sis _eventSiteVersionUpgradedWithErrors;

	private static ULSEvent_sis _eventSiteVersionUpgradedWithSuccess;

	private static ULSEvent_ss _eventAuthentication_CookieSignatureValidationFailed;

	private static ULSEvent_s _eventAuthentication_FederatedDirectoryOperationFailed;

	private static ULSEvent_s _eventAuthorization_DynamicClaimsCheckTimeout;

	private static ULSEvent_s _eventAuthorization_DynamicClaimsCheckFailure;

	private static ULSEvent_s _eventAuthorization_ClaimMapCacheInitFailure;

	private static ULSEvent_ssx _eventAuthorization_DynamicClaimsInitFailure;

	private static ULSEvent_ssxsis _eventProcessBoot;

	private static ULSEvent_DD _eventCPUSpike;

	private static ULSEvent_s _eventAuth_Assert;

	private static ULSEvent_s _eventAuthentication_SecurityTokenServiceTimedOut;

	private static ULSEvent_ss _eventWSS_ScanAllZeroFile;

	private static ULSEvent_sxs _eventSPFarmUpdate;

	private static ULSEvent_sxs _eventSPConfigurationDatabaseUpdate;

	private static ULSEvent_sxs _eventSPWebApplicationUpdate;

	private static ULSEvent_sxs _eventSPContentDatabaseUpdate;

	private static ULSEvent_s _eventABSBlobContainerMismatch;

	private static ULSEvent_sss _eventWSSAzureLoginFailed;

	private static ULSEvent_s _eventAlwaysOnFeatureOff;

	private static ULSEvent_s _eventAlwaysOffFeatureOn;

	private static ULSEvent_s _eventBlockSyncClient_NullObject;

	private static ULSEvent_s _eventBlockSyncClient_NoDomainGuid;

	private static ULSEvent_sxss _eventGCFullApproaching;

	private static ULSEvent_sxsss _eventGCFullPrepCompleted;

	private static ULSEvent_sxss _eventGCFullStarting;

	private static ULSEvent_sxssss _eventGCFullCompleted;

	private static ULSEvent_sxss _eventGCFullTriggeredPrematurely;

	private static ULSEvent_s _eventWSS_Irm_IpcClient_HrInitTemplateList_RmsConnectionInfo;

	private static ULSEvent_ _eventWSS_Irm_IpcClient_HrInitTemplateList_SetCertificateContext;

	private static ULSEvent_x _eventWSS_Irm_IpcClient_HrInitTemplateList_GetTemplateList_Online;

	private static ULSEvent_x _eventWSS_Irm_IpcClient_HrInitTemplateList_Stop;

	private static ULSEvent_sssx _eventWSS_Irm_Client_HrInitSignedIL_IpcCreateLicenseFromTemplateID;

	private static ULSEvent_s _eventSPFD_AADError;

	private static ULSEvent_s _eventSPFD_AADAuthorizationError;

	private static ULSEvent_s _eventSPFD_AADAuthenticationError;

	private static ULSEvent_s _eventSPFD_FDError;

	private static ULSEvent_s _eventSPFD_Timeout_ReadApi;

	private static ULSEvent_s _eventSPFD_Throttled_ReadApi;

	private static ULSEvent_s _eventSPFD_Timeout_LinkCheck;

	private static ULSEvent_s _eventSPFD_Throttled_LinkCheck;

	private static ULSEvent_ssss _eventWSS_SpUxGetPolicyTipError;

	private static ULSEvent_ssss _eventWSS_SpUxOverridePolicyTipError;

	private static ULSEvent_x _eventWSS_Irm_HrGetRmsTemplates_GetSubscriptionCertServerUrl;

	private static ULSEvent_ _eventWSS_Irm_HrGetRmsTemplates_SubscriptionCertServerUrlEmpty;

	private static ULSEvent_s _eventWSS_Irm_HrGetRmsTemplates_EnsureClientForSubscription;

	private static ULSEvent_x _eventWSS_Irm_HrGetRmsTemplates_GetIrmIpcClientFailed;

	private static ULSEvent_x _eventWSS_Irm_HrGetRmsTemplates_InitTemplateListFailed;

	private static ULSEvent_ _eventWSS_Irm_HrGetRmsTemplates_RmsTemplateListEmpty;

	private static ULSEvent_ss _eventWSS_DistributedCacheCustomProviderError;

	private static ULSEvent_s _eventWSS_WNS_Send_Notification_Failed;

	private static ULSEvent_sss _eventWSS_AsyncFeatureActivationFailure;

	private static ULSEvent_s _eventKillSwitch_Error;

	private static ULSEvent_s _eventKillSwitch_Info;

	private static ULSEvent_sss _eventWSS_EndOfSupportNotification;

	private static ULSEvent_isi _eventULSFloodedEventSuppressedCritical;

	private static ULSEvent_isi _eventULSFloodedEventSuppressedError;

	private static ULSEvent_isi _eventULSFloodedEventSuppressedWarning;

	private static ULSEvent_isi _eventULSFloodedEventSuppressedInformational;

	private static ULSEvent_isi _eventULSFloodedEventSuppressedVerbose;

	private static ULSEvent_sxss _eventULSFailedToGetLogPath;

	private static ULSEvent_sxss _eventULSInvalidUsageLogDirectory;

	private static ULSEvent_ _eventULSUsageRetentionLimitReached;

	private static ULSEvent_I _eventULSNotEnoughStorageForLogDirectory;

	private static ULSEvent_ _eventULSTraceServiceStarted;

	private static ULSEvent_ _eventULSTraceServiceStopped;

	private static ULSEvent_sxs _eventULSFailedToCreateTraceLog;

	private static ULSEvent_sxs _eventULSFailedToCreateUsageLog;

	private static ULSEvent_i _eventULSNotEnoughFreeSpace;

	private static ULSEvent_ _eventULSTraceServiceResumed;

	private static ULSEvent_xs _eventULSUnableToStopUsageLogging;

	private static ULSEvent_xs _eventULSUnableToStopLogging;

	private static ULSEvent_ _eventULSUsageLogResumed;

	private static ULSEvent_i _eventULSTraceLogReachingMaxStorage;

	private static ULSEvent_i _eventULSUsageLogReachingMaxStorage;

	private static ULSEvent_ _eventULSTraceRetentionLimitReached;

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

	public static ULSEvent_is eventWSSDebugError
	{
		get
		{
			if (_eventWSSDebugError == null)
			{
				_eventWSSDebugError = new ULSEvent_is(117141504u);
			}
			return _eventWSSDebugError;
		}
	}

	public static ULSEvent_is eventWSSDebugWarning
	{
		get
		{
			if (_eventWSSDebugWarning == null)
			{
				_eventWSSDebugWarning = new ULSEvent_is(117141505u);
			}
			return _eventWSSDebugWarning;
		}
	}

	public static ULSEvent_is eventWSSDebugInformation
	{
		get
		{
			if (_eventWSSDebugInformation == null)
			{
				_eventWSSDebugInformation = new ULSEvent_is(117141506u);
			}
			return _eventWSSDebugInformation;
		}
	}

	public static ULSEvent_s eventULS2120
	{
		get
		{
			if (_eventULS2120 == null)
			{
				_eventULS2120 = new ULSEvent_s(117141507u);
			}
			return _eventULS2120;
		}
	}

	public static ULSEvent_s eventULS2121
	{
		get
		{
			if (_eventULS2121 == null)
			{
				_eventULS2121 = new ULSEvent_s(117141508u);
			}
			return _eventULS2121;
		}
	}

	public static ULSEvent_s eventULS2122
	{
		get
		{
			if (_eventULS2122 == null)
			{
				_eventULS2122 = new ULSEvent_s(117141509u);
			}
			return _eventULS2122;
		}
	}

	public static ULSEvent_s eventWSSHealthAnalyzerError_s
	{
		get
		{
			if (_eventWSSHealthAnalyzerError_s == null)
			{
				_eventWSSHealthAnalyzerError_s = new ULSEvent_s(117141510u);
			}
			return _eventWSSHealthAnalyzerError_s;
		}
	}

	public static ULSEvent_s eventWSSHealthAnalyzerWarning_s
	{
		get
		{
			if (_eventWSSHealthAnalyzerWarning_s == null)
			{
				_eventWSSHealthAnalyzerWarning_s = new ULSEvent_s(117141511u);
			}
			return _eventWSSHealthAnalyzerWarning_s;
		}
	}

	public static ULSEvent_s eventWSSHealthAnalyzerInformation_s
	{
		get
		{
			if (_eventWSSHealthAnalyzerInformation_s == null)
			{
				_eventWSSHealthAnalyzerInformation_s = new ULSEvent_s(117141512u);
			}
			return _eventWSSHealthAnalyzerInformation_s;
		}
	}

	public static ULSEvent_sss eventWSSLoginFailed
	{
		get
		{
			if (_eventWSSLoginFailed == null)
			{
				_eventWSSLoginFailed = new ULSEvent_sss(117141513u);
			}
			return _eventWSSLoginFailed;
		}
	}

	public static ULSEvent_s eventWSSBackupPermFailure
	{
		get
		{
			if (_eventWSSBackupPermFailure == null)
			{
				_eventWSSBackupPermFailure = new ULSEvent_s(117141514u);
			}
			return _eventWSSBackupPermFailure;
		}
	}

	public static ULSEvent_ss eventWSSServerNotFound
	{
		get
		{
			if (_eventWSSServerNotFound == null)
			{
				_eventWSSServerNotFound = new ULSEvent_ss(117141515u);
			}
			return _eventWSSServerNotFound;
		}
	}

	public static ULSEvent_s eventWSSNetworkProtocolFailure
	{
		get
		{
			if (_eventWSSNetworkProtocolFailure == null)
			{
				_eventWSSNetworkProtocolFailure = new ULSEvent_s(117141516u);
			}
			return _eventWSSNetworkProtocolFailure;
		}
	}

	public static ULSEvent_ eventWSSNoADPerm
	{
		get
		{
			if (_eventWSSNoADPerm == null)
			{
				_eventWSSNoADPerm = new ULSEvent_(117141517u);
			}
			return _eventWSSNoADPerm;
		}
	}

	public static ULSEvent_s eventWSSNoADOU
	{
		get
		{
			if (_eventWSSNoADOU == null)
			{
				_eventWSSNoADOU = new ULSEvent_s(117141518u);
			}
			return _eventWSSNoADOU;
		}
	}

	public static ULSEvent_s eventWSSUnsupportedSQLVersion
	{
		get
		{
			if (_eventWSSUnsupportedSQLVersion == null)
			{
				_eventWSSUnsupportedSQLVersion = new ULSEvent_s(117141519u);
			}
			return _eventWSSUnsupportedSQLVersion;
		}
	}

	public static ULSEvent_sss eventWSSDatabaseFull
	{
		get
		{
			if (_eventWSSDatabaseFull == null)
			{
				_eventWSSDatabaseFull = new ULSEvent_sss(117141520u);
			}
			return _eventWSSDatabaseFull;
		}
	}

	public static ULSEvent_ss eventWSSUncleanDatabase
	{
		get
		{
			if (_eventWSSUncleanDatabase == null)
			{
				_eventWSSUncleanDatabase = new ULSEvent_ss(117141521u);
			}
			return _eventWSSUncleanDatabase;
		}
	}

	public static ULSEvent_sss eventWSSDatabaseNotFound
	{
		get
		{
			if (_eventWSSDatabaseNotFound == null)
			{
				_eventWSSDatabaseNotFound = new ULSEvent_sss(117141522u);
			}
			return _eventWSSDatabaseNotFound;
		}
	}

	public static ULSEvent_s eventULS3861
	{
		get
		{
			if (_eventULS3861 == null)
			{
				_eventULS3861 = new ULSEvent_s(117141523u);
			}
			return _eventULS3861;
		}
	}

	public static ULSEvent_s eventULS3863
	{
		get
		{
			if (_eventULS3863 == null)
			{
				_eventULS3863 = new ULSEvent_s(117141524u);
			}
			return _eventULS3863;
		}
	}

	public static ULSEvent_s eventULS3899
	{
		get
		{
			if (_eventULS3899 == null)
			{
				_eventULS3899 = new ULSEvent_s(117141525u);
			}
			return _eventULS3899;
		}
	}

	public static ULSEvent_ss eventWSSDatabaseReadOnly
	{
		get
		{
			if (_eventWSSDatabaseReadOnly == null)
			{
				_eventWSSDatabaseReadOnly = new ULSEvent_ss(117141526u);
			}
			return _eventWSSDatabaseReadOnly;
		}
	}

	public static ULSEvent_ss eventWSSWrongCollation
	{
		get
		{
			if (_eventWSSWrongCollation == null)
			{
				_eventWSSWrongCollation = new ULSEvent_ss(117141527u);
			}
			return _eventWSSWrongCollation;
		}
	}

	public static ULSEvent_s eventULS5006
	{
		get
		{
			if (_eventULS5006 == null)
			{
				_eventULS5006 = new ULSEvent_s(117141528u);
			}
			return _eventULS5006;
		}
	}

	public static ULSEvent_s eventULS5007
	{
		get
		{
			if (_eventULS5007 == null)
			{
				_eventULS5007 = new ULSEvent_s(117141529u);
			}
			return _eventULS5007;
		}
	}

	public static ULSEvent_s eventULS5008
	{
		get
		{
			if (_eventULS5008 == null)
			{
				_eventULS5008 = new ULSEvent_s(117141530u);
			}
			return _eventULS5008;
		}
	}

	public static ULSEvent_s eventULS5009
	{
		get
		{
			if (_eventULS5009 == null)
			{
				_eventULS5009 = new ULSEvent_s(117141531u);
			}
			return _eventULS5009;
		}
	}

	public static ULSEvent_s eventULS5010
	{
		get
		{
			if (_eventULS5010 == null)
			{
				_eventULS5010 = new ULSEvent_s(117141532u);
			}
			return _eventULS5010;
		}
	}

	public static ULSEvent_s eventULS5011
	{
		get
		{
			if (_eventULS5011 == null)
			{
				_eventULS5011 = new ULSEvent_s(117141533u);
			}
			return _eventULS5011;
		}
	}

	public static ULSEvent_s eventULS5012
	{
		get
		{
			if (_eventULS5012 == null)
			{
				_eventULS5012 = new ULSEvent_s(117141534u);
			}
			return _eventULS5012;
		}
	}

	public static ULSEvent_ssss eventWSS_Irm_HrEncryptDecrypt_HrIsProtected_Threw
	{
		get
		{
			if (_eventWSS_Irm_HrEncryptDecrypt_HrIsProtected_Threw == null)
			{
				_eventWSS_Irm_HrEncryptDecrypt_HrIsProtected_Threw = new ULSEvent_ssss(117141535u);
			}
			return _eventWSS_Irm_HrEncryptDecrypt_HrIsProtected_Threw;
		}
	}

	public static ULSEvent_ssss eventWSS_Irm_HrEncryptDecrypt_HrInit_Threw
	{
		get
		{
			if (_eventWSS_Irm_HrEncryptDecrypt_HrInit_Threw == null)
			{
				_eventWSS_Irm_HrEncryptDecrypt_HrInit_Threw = new ULSEvent_ssss(117141536u);
			}
			return _eventWSS_Irm_HrEncryptDecrypt_HrInit_Threw;
		}
	}

	public static ULSEvent_ssss eventWSS_Irm_HrEncryptDecrypt_HrProtect_Threw
	{
		get
		{
			if (_eventWSS_Irm_HrEncryptDecrypt_HrProtect_Threw == null)
			{
				_eventWSS_Irm_HrEncryptDecrypt_HrProtect_Threw = new ULSEvent_ssss(117141537u);
			}
			return _eventWSS_Irm_HrEncryptDecrypt_HrProtect_Threw;
		}
	}

	public static ULSEvent_ssss eventWSS_Irm_HrEncryptDecrypt_HrUnprotect_Threw
	{
		get
		{
			if (_eventWSS_Irm_HrEncryptDecrypt_HrUnprotect_Threw == null)
			{
				_eventWSS_Irm_HrEncryptDecrypt_HrUnprotect_Threw = new ULSEvent_ssss(117141538u);
			}
			return _eventWSS_Irm_HrEncryptDecrypt_HrUnprotect_Threw;
		}
	}

	public static ULSEvent_sssssx eventWSS_Irm_HrEncryptDecrypt_HrProtect_Failed
	{
		get
		{
			if (_eventWSS_Irm_HrEncryptDecrypt_HrProtect_Failed == null)
			{
				_eventWSS_Irm_HrEncryptDecrypt_HrProtect_Failed = new ULSEvent_sssssx(117141539u);
			}
			return _eventWSS_Irm_HrEncryptDecrypt_HrProtect_Failed;
		}
	}

	public static ULSEvent_sssssx eventWSS_Irm_HrEncryptDecrypt_HrUnprotect_Failed
	{
		get
		{
			if (_eventWSS_Irm_HrEncryptDecrypt_HrUnprotect_Failed == null)
			{
				_eventWSS_Irm_HrEncryptDecrypt_HrUnprotect_Failed = new ULSEvent_sssssx(117141540u);
			}
			return _eventWSS_Irm_HrEncryptDecrypt_HrUnprotect_Failed;
		}
	}

	public static ULSEvent_ss eventWSS_Irm_HrInitProtector_HrInit_Start
	{
		get
		{
			if (_eventWSS_Irm_HrInitProtector_HrInit_Start == null)
			{
				_eventWSS_Irm_HrInitProtector_HrInit_Start = new ULSEvent_ss(117141541u);
			}
			return _eventWSS_Irm_HrInitProtector_HrInit_Start;
		}
	}

	public static ULSEvent_ss eventWSS_Irm_HrInitProtector_HrInit_Threw
	{
		get
		{
			if (_eventWSS_Irm_HrInitProtector_HrInit_Threw == null)
			{
				_eventWSS_Irm_HrInitProtector_HrInit_Threw = new ULSEvent_ss(117141542u);
			}
			return _eventWSS_Irm_HrInitProtector_HrInit_Threw;
		}
	}

	public static ULSEvent_ssx eventWSS_Irm_HrInitProtector_HrInit_Failed
	{
		get
		{
			if (_eventWSS_Irm_HrInitProtector_HrInit_Failed == null)
			{
				_eventWSS_Irm_HrInitProtector_HrInit_Failed = new ULSEvent_ssx(117141543u);
			}
			return _eventWSS_Irm_HrInitProtector_HrInit_Failed;
		}
	}

	public static ULSEvent_ss eventWSS_Irm_HrInitProtector_HrInit_Stop
	{
		get
		{
			if (_eventWSS_Irm_HrInitProtector_HrInit_Stop == null)
			{
				_eventWSS_Irm_HrInitProtector_HrInit_Stop = new ULSEvent_ss(117141544u);
			}
			return _eventWSS_Irm_HrInitProtector_HrInit_Stop;
		}
	}

	public static ULSEvent_ss eventWSS_Irm_HrInitProtectors_Protector_Start
	{
		get
		{
			if (_eventWSS_Irm_HrInitProtectors_Protector_Start == null)
			{
				_eventWSS_Irm_HrInitProtectors_Protector_Start = new ULSEvent_ss(117141545u);
			}
			return _eventWSS_Irm_HrInitProtectors_Protector_Start;
		}
	}

	public static ULSEvent_s eventWSS_Irm_HrInitProtectors_Protector_InvalidCLSID
	{
		get
		{
			if (_eventWSS_Irm_HrInitProtectors_Protector_InvalidCLSID == null)
			{
				_eventWSS_Irm_HrInitProtectors_Protector_InvalidCLSID = new ULSEvent_s(117141546u);
			}
			return _eventWSS_Irm_HrInitProtectors_Protector_InvalidCLSID;
		}
	}

	public static ULSEvent_ssx eventWSS_Irm_HrInitProtectors_Protector_CoCreate1_Failed
	{
		get
		{
			if (_eventWSS_Irm_HrInitProtectors_Protector_CoCreate1_Failed == null)
			{
				_eventWSS_Irm_HrInitProtectors_Protector_CoCreate1_Failed = new ULSEvent_ssx(117141547u);
			}
			return _eventWSS_Irm_HrInitProtectors_Protector_CoCreate1_Failed;
		}
	}

	public static ULSEvent_ssx eventWSS_Irm_HrInitProtectors_Protector_CoCreate2_Failed
	{
		get
		{
			if (_eventWSS_Irm_HrInitProtectors_Protector_CoCreate2_Failed == null)
			{
				_eventWSS_Irm_HrInitProtectors_Protector_CoCreate2_Failed = new ULSEvent_ssx(117141548u);
			}
			return _eventWSS_Irm_HrInitProtectors_Protector_CoCreate2_Failed;
		}
	}

	public static ULSEvent_ssx eventWSS_Irm_HrInitProtectors_Protector_QI_Failed
	{
		get
		{
			if (_eventWSS_Irm_HrInitProtectors_Protector_QI_Failed == null)
			{
				_eventWSS_Irm_HrInitProtectors_Protector_QI_Failed = new ULSEvent_ssx(117141549u);
			}
			return _eventWSS_Irm_HrInitProtectors_Protector_QI_Failed;
		}
	}

	public static ULSEvent_ss eventWSS_Irm_HrInitProtectors_Protector_Stop
	{
		get
		{
			if (_eventWSS_Irm_HrInitProtectors_Protector_Stop == null)
			{
				_eventWSS_Irm_HrInitProtectors_Protector_Stop = new ULSEvent_ss(117141550u);
			}
			return _eventWSS_Irm_HrInitProtectors_Protector_Stop;
		}
	}

	public static ULSEvent_sx eventWSS_Irm_HrInitProtectors_Protector_GetExt_Failed
	{
		get
		{
			if (_eventWSS_Irm_HrInitProtectors_Protector_GetExt_Failed == null)
			{
				_eventWSS_Irm_HrInitProtectors_Protector_GetExt_Failed = new ULSEvent_sx(117141551u);
			}
			return _eventWSS_Irm_HrInitProtectors_Protector_GetExt_Failed;
		}
	}

	public static ULSEvent_s eventWSS_Irm_HrEncryptDecrypt_Protector_InitFailed
	{
		get
		{
			if (_eventWSS_Irm_HrEncryptDecrypt_Protector_InitFailed == null)
			{
				_eventWSS_Irm_HrEncryptDecrypt_Protector_InitFailed = new ULSEvent_s(117141552u);
			}
			return _eventWSS_Irm_HrEncryptDecrypt_Protector_InitFailed;
		}
	}

	public static ULSEvent_ix eventWSS_Irm_Client_DrmGetServLoc_ELSE
	{
		get
		{
			if (_eventWSS_Irm_Client_DrmGetServLoc_ELSE == null)
			{
				_eventWSS_Irm_Client_DrmGetServLoc_ELSE = new ULSEvent_ix(117141553u);
			}
			return _eventWSS_Irm_Client_DrmGetServLoc_ELSE;
		}
	}

	public static ULSEvent_ssx eventWSS_Irm_Client_HrSetSignedIL
	{
		get
		{
			if (_eventWSS_Irm_Client_HrSetSignedIL == null)
			{
				_eventWSS_Irm_Client_HrSetSignedIL = new ULSEvent_ssx(117141554u);
			}
			return _eventWSS_Irm_Client_HrSetSignedIL;
		}
	}

	public static ULSEvent_ssx eventWSS_Irm_Client_HrSetServerEUL
	{
		get
		{
			if (_eventWSS_Irm_Client_HrSetServerEUL == null)
			{
				_eventWSS_Irm_Client_HrSetServerEUL = new ULSEvent_ssx(117141555u);
			}
			return _eventWSS_Irm_Client_HrSetServerEUL;
		}
	}

	public static ULSEvent_ssx eventWSS_Irm_Client_HrInitSignedIL
	{
		get
		{
			if (_eventWSS_Irm_Client_HrInitSignedIL == null)
			{
				_eventWSS_Irm_Client_HrInitSignedIL = new ULSEvent_ssx(117141556u);
			}
			return _eventWSS_Irm_Client_HrInitSignedIL;
		}
	}

	public static ULSEvent_ssx eventWSS_Irm_Client_HrInitEULCert_ELSE
	{
		get
		{
			if (_eventWSS_Irm_Client_HrInitEULCert_ELSE == null)
			{
				_eventWSS_Irm_Client_HrInitEULCert_ELSE = new ULSEvent_ssx(117141557u);
			}
			return _eventWSS_Irm_Client_HrInitEULCert_ELSE;
		}
	}

	public static ULSEvent_ssx eventWSS_Irm_Client_HrInitEncryptors
	{
		get
		{
			if (_eventWSS_Irm_Client_HrInitEncryptors == null)
			{
				_eventWSS_Irm_Client_HrInitEncryptors = new ULSEvent_ssx(117141558u);
			}
			return _eventWSS_Irm_Client_HrInitEncryptors;
		}
	}

	public static ULSEvent_ssssssx eventWSS_Irm_Client_HrAddRight_DRMAddRightWithUser
	{
		get
		{
			if (_eventWSS_Irm_Client_HrAddRight_DRMAddRightWithUser == null)
			{
				_eventWSS_Irm_Client_HrAddRight_DRMAddRightWithUser = new ULSEvent_ssssssx(117141559u);
			}
			return _eventWSS_Irm_Client_HrAddRight_DRMAddRightWithUser;
		}
	}

	public static ULSEvent_ssx eventWSS_Irm_Client_HrInitSignedIL_DRMSetAppSpecData
	{
		get
		{
			if (_eventWSS_Irm_Client_HrInitSignedIL_DRMSetAppSpecData == null)
			{
				_eventWSS_Irm_Client_HrInitSignedIL_DRMSetAppSpecData = new ULSEvent_ssx(117141560u);
			}
			return _eventWSS_Irm_Client_HrInitSignedIL_DRMSetAppSpecData;
		}
	}

	public static ULSEvent_sssx eventWSS_Irm_Client_HrInitSignedIL_DRMSetNameAndDescription
	{
		get
		{
			if (_eventWSS_Irm_Client_HrInitSignedIL_DRMSetNameAndDescription == null)
			{
				_eventWSS_Irm_Client_HrInitSignedIL_DRMSetNameAndDescription = new ULSEvent_sssx(117141561u);
			}
			return _eventWSS_Irm_Client_HrInitSignedIL_DRMSetNameAndDescription;
		}
	}

	public static ULSEvent_sssx eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_ELSE
	{
		get
		{
			if (_eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_ELSE == null)
			{
				_eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_ELSE = new ULSEvent_sssx(117141562u);
			}
			return _eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_ELSE;
		}
	}

	public static ULSEvent_sssx eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_SrNF
	{
		get
		{
			if (_eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_SrNF == null)
			{
				_eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_SrNF = new ULSEvent_sssx(117141563u);
			}
			return _eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_SrNF;
		}
	}

	public static ULSEvent_sssx eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_SvNF
	{
		get
		{
			if (_eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_SvNF == null)
			{
				_eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_SvNF = new ULSEvent_sssx(117141564u);
			}
			return _eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_SvNF;
		}
	}

	public static ULSEvent_sssx eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_AF
	{
		get
		{
			if (_eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_AF == null)
			{
				_eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_AF = new ULSEvent_sssx(117141565u);
			}
			return _eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_AF;
		}
	}

	public static ULSEvent_sssx eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_CLC
	{
		get
		{
			if (_eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_CLC == null)
			{
				_eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_CLC = new ULSEvent_sssx(117141566u);
			}
			return _eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_CLC;
		}
	}

	public static ULSEvent_ssx eventWSS_Irm_Client_HrInitEULCert_DRMAcquireLicense_OOM
	{
		get
		{
			if (_eventWSS_Irm_Client_HrInitEULCert_DRMAcquireLicense_OOM == null)
			{
				_eventWSS_Irm_Client_HrInitEULCert_DRMAcquireLicense_OOM = new ULSEvent_ssx(117141567u);
			}
			return _eventWSS_Irm_Client_HrInitEULCert_DRMAcquireLicense_OOM;
		}
	}

	public static ULSEvent_ssx eventWSS_Irm_Client_HrInitEULCert_DRMAcquireLicense_NMA
	{
		get
		{
			if (_eventWSS_Irm_Client_HrInitEULCert_DRMAcquireLicense_NMA == null)
			{
				_eventWSS_Irm_Client_HrInitEULCert_DRMAcquireLicense_NMA = new ULSEvent_ssx(117141568u);
			}
			return _eventWSS_Irm_Client_HrInitEULCert_DRMAcquireLicense_NMA;
		}
	}

	public static ULSEvent_ssx eventWSS_Irm_Client_HrInitEULCert_DRMAcquireLicense_NGA
	{
		get
		{
			if (_eventWSS_Irm_Client_HrInitEULCert_DRMAcquireLicense_NGA == null)
			{
				_eventWSS_Irm_Client_HrInitEULCert_DRMAcquireLicense_NGA = new ULSEvent_ssx(117141569u);
			}
			return _eventWSS_Irm_Client_HrInitEULCert_DRMAcquireLicense_NGA;
		}
	}

	public static ULSEvent_ssx eventWSS_Irm_Client_HrInitEULCert_DRMAcquireLicense_SNF
	{
		get
		{
			if (_eventWSS_Irm_Client_HrInitEULCert_DRMAcquireLicense_SNF == null)
			{
				_eventWSS_Irm_Client_HrInitEULCert_DRMAcquireLicense_SNF = new ULSEvent_ssx(117141570u);
			}
			return _eventWSS_Irm_Client_HrInitEULCert_DRMAcquireLicense_SNF;
		}
	}

	public static ULSEvent_ssx eventWSS_Irm_Client_HrInitEULCert_DRMAcquireLicense_LAF
	{
		get
		{
			if (_eventWSS_Irm_Client_HrInitEULCert_DRMAcquireLicense_LAF == null)
			{
				_eventWSS_Irm_Client_HrInitEULCert_DRMAcquireLicense_LAF = new ULSEvent_ssx(117141571u);
			}
			return _eventWSS_Irm_Client_HrInitEULCert_DRMAcquireLicense_LAF;
		}
	}

	public static ULSEvent_ssx eventWSS_Irm_Client_HrInitEncryptors_HrGuidListFromIL
	{
		get
		{
			if (_eventWSS_Irm_Client_HrInitEncryptors_HrGuidListFromIL == null)
			{
				_eventWSS_Irm_Client_HrInitEncryptors_HrGuidListFromIL = new ULSEvent_ssx(117141572u);
			}
			return _eventWSS_Irm_Client_HrInitEncryptors_HrGuidListFromIL;
		}
	}

	public static ULSEvent_x eventWSS_Irm_Client_HrInit_HrInitPublishingUser
	{
		get
		{
			if (_eventWSS_Irm_Client_HrInit_HrInitPublishingUser == null)
			{
				_eventWSS_Irm_Client_HrInit_HrInitPublishingUser = new ULSEvent_x(117141573u);
			}
			return _eventWSS_Irm_Client_HrInit_HrInitPublishingUser;
		}
	}

	public static ULSEvent_x eventWSS_Irm_Client_HrInit_HrInitServiceLoc
	{
		get
		{
			if (_eventWSS_Irm_Client_HrInit_HrInitServiceLoc == null)
			{
				_eventWSS_Irm_Client_HrInit_HrInitServiceLoc = new ULSEvent_x(117141574u);
			}
			return _eventWSS_Irm_Client_HrInit_HrInitServiceLoc;
		}
	}

	public static ULSEvent_x eventWSS_Irm_Client_HrInit_HrInitILTemplate
	{
		get
		{
			if (_eventWSS_Irm_Client_HrInit_HrInitILTemplate == null)
			{
				_eventWSS_Irm_Client_HrInit_HrInitILTemplate = new ULSEvent_x(117141575u);
			}
			return _eventWSS_Irm_Client_HrInit_HrInitILTemplate;
		}
	}

	public static ULSEvent_x eventWSS_Irm_Client_HrInit_RetryFail
	{
		get
		{
			if (_eventWSS_Irm_Client_HrInit_RetryFail == null)
			{
				_eventWSS_Irm_Client_HrInit_RetryFail = new ULSEvent_x(117141576u);
			}
			return _eventWSS_Irm_Client_HrInit_RetryFail;
		}
	}

	public static ULSEvent_ eventWSS_Irm_Client_SetRequestingUser_UserEmailIsEmpty
	{
		get
		{
			if (_eventWSS_Irm_Client_SetRequestingUser_UserEmailIsEmpty == null)
			{
				_eventWSS_Irm_Client_SetRequestingUser_UserEmailIsEmpty = new ULSEvent_(117141577u);
			}
			return _eventWSS_Irm_Client_SetRequestingUser_UserEmailIsEmpty;
		}
	}

	public static ULSEvent_ssss eventWSSNotEnoughPermission
	{
		get
		{
			if (_eventWSSNotEnoughPermission == null)
			{
				_eventWSSNotEnoughPermission = new ULSEvent_ssss(117141578u);
			}
			return _eventWSSNotEnoughPermission;
		}
	}

	public static ULSEvent_s eventULS5215
	{
		get
		{
			if (_eventULS5215 == null)
			{
				_eventULS5215 = new ULSEvent_s(117141579u);
			}
			return _eventULS5215;
		}
	}

	public static ULSEvent_s eventULS5218
	{
		get
		{
			if (_eventULS5218 == null)
			{
				_eventULS5218 = new ULSEvent_s(117141580u);
			}
			return _eventULS5218;
		}
	}

	public static ULSEvent_s eventULS5219
	{
		get
		{
			if (_eventULS5219 == null)
			{
				_eventULS5219 = new ULSEvent_s(117141581u);
			}
			return _eventULS5219;
		}
	}

	public static ULSEvent_s eventULS5220
	{
		get
		{
			if (_eventULS5220 == null)
			{
				_eventULS5220 = new ULSEvent_s(117141582u);
			}
			return _eventULS5220;
		}
	}

	public static ULSEvent_s eventULS5399
	{
		get
		{
			if (_eventULS5399 == null)
			{
				_eventULS5399 = new ULSEvent_s(117141583u);
			}
			return _eventULS5399;
		}
	}

	public static ULSEvent_s eventULS5428
	{
		get
		{
			if (_eventULS5428 == null)
			{
				_eventULS5428 = new ULSEvent_s(117141584u);
			}
			return _eventULS5428;
		}
	}

	public static ULSEvent_s eventULS5435
	{
		get
		{
			if (_eventULS5435 == null)
			{
				_eventULS5435 = new ULSEvent_s(117141585u);
			}
			return _eventULS5435;
		}
	}

	public static ULSEvent_s eventULS5446
	{
		get
		{
			if (_eventULS5446 == null)
			{
				_eventULS5446 = new ULSEvent_s(117141586u);
			}
			return _eventULS5446;
		}
	}

	public static ULSEvent_s eventULS5447
	{
		get
		{
			if (_eventULS5447 == null)
			{
				_eventULS5447 = new ULSEvent_s(117141587u);
			}
			return _eventULS5447;
		}
	}

	public static ULSEvent_s eventULS5448
	{
		get
		{
			if (_eventULS5448 == null)
			{
				_eventULS5448 = new ULSEvent_s(117141588u);
			}
			return _eventULS5448;
		}
	}

	public static ULSEvent_s eventULS5449
	{
		get
		{
			if (_eventULS5449 == null)
			{
				_eventULS5449 = new ULSEvent_s(117141589u);
			}
			return _eventULS5449;
		}
	}

	public static ULSEvent_s eventULS5450
	{
		get
		{
			if (_eventULS5450 == null)
			{
				_eventULS5450 = new ULSEvent_s(117141590u);
			}
			return _eventULS5450;
		}
	}

	public static ULSEvent_s eventULS5451
	{
		get
		{
			if (_eventULS5451 == null)
			{
				_eventULS5451 = new ULSEvent_s(117141591u);
			}
			return _eventULS5451;
		}
	}

	public static ULSEvent_s eventULS5452
	{
		get
		{
			if (_eventULS5452 == null)
			{
				_eventULS5452 = new ULSEvent_s(117141592u);
			}
			return _eventULS5452;
		}
	}

	public static ULSEvent_s eventULS5453
	{
		get
		{
			if (_eventULS5453 == null)
			{
				_eventULS5453 = new ULSEvent_s(117141593u);
			}
			return _eventULS5453;
		}
	}

	public static ULSEvent_s eventULS5474
	{
		get
		{
			if (_eventULS5474 == null)
			{
				_eventULS5474 = new ULSEvent_s(117141594u);
			}
			return _eventULS5474;
		}
	}

	public static ULSEvent_s eventULS5475
	{
		get
		{
			if (_eventULS5475 == null)
			{
				_eventULS5475 = new ULSEvent_s(117141595u);
			}
			return _eventULS5475;
		}
	}

	public static ULSEvent_s eventULS5476
	{
		get
		{
			if (_eventULS5476 == null)
			{
				_eventULS5476 = new ULSEvent_s(117141596u);
			}
			return _eventULS5476;
		}
	}

	public static ULSEvent_s eventULS5477
	{
		get
		{
			if (_eventULS5477 == null)
			{
				_eventULS5477 = new ULSEvent_s(117141597u);
			}
			return _eventULS5477;
		}
	}

	public static ULSEvent_s eventULS5478
	{
		get
		{
			if (_eventULS5478 == null)
			{
				_eventULS5478 = new ULSEvent_s(117141598u);
			}
			return _eventULS5478;
		}
	}

	public static ULSEvent_s eventULS5479
	{
		get
		{
			if (_eventULS5479 == null)
			{
				_eventULS5479 = new ULSEvent_s(117141599u);
			}
			return _eventULS5479;
		}
	}

	public static ULSEvent_s eventULS5480
	{
		get
		{
			if (_eventULS5480 == null)
			{
				_eventULS5480 = new ULSEvent_s(117141600u);
			}
			return _eventULS5480;
		}
	}

	public static ULSEvent_s eventULS5481
	{
		get
		{
			if (_eventULS5481 == null)
			{
				_eventULS5481 = new ULSEvent_s(117141601u);
			}
			return _eventULS5481;
		}
	}

	public static ULSEvent_s eventULS5499
	{
		get
		{
			if (_eventULS5499 == null)
			{
				_eventULS5499 = new ULSEvent_s(117141602u);
			}
			return _eventULS5499;
		}
	}

	public static ULSEvent_s eventULS5501
	{
		get
		{
			if (_eventULS5501 == null)
			{
				_eventULS5501 = new ULSEvent_s(117141603u);
			}
			return _eventULS5501;
		}
	}

	public static ULSEvent_s eventULS5502
	{
		get
		{
			if (_eventULS5502 == null)
			{
				_eventULS5502 = new ULSEvent_s(117141604u);
			}
			return _eventULS5502;
		}
	}

	public static ULSEvent_s eventULS5503
	{
		get
		{
			if (_eventULS5503 == null)
			{
				_eventULS5503 = new ULSEvent_s(117141605u);
			}
			return _eventULS5503;
		}
	}

	public static ULSEvent_s eventULS5504
	{
		get
		{
			if (_eventULS5504 == null)
			{
				_eventULS5504 = new ULSEvent_s(117141606u);
			}
			return _eventULS5504;
		}
	}

	public static ULSEvent_s eventULS5505
	{
		get
		{
			if (_eventULS5505 == null)
			{
				_eventULS5505 = new ULSEvent_s(117141607u);
			}
			return _eventULS5505;
		}
	}

	public static ULSEvent_s eventULS5506
	{
		get
		{
			if (_eventULS5506 == null)
			{
				_eventULS5506 = new ULSEvent_s(117141608u);
			}
			return _eventULS5506;
		}
	}

	public static ULSEvent_s eventULS5508
	{
		get
		{
			if (_eventULS5508 == null)
			{
				_eventULS5508 = new ULSEvent_s(117141609u);
			}
			return _eventULS5508;
		}
	}

	public static ULSEvent_s eventULS5509
	{
		get
		{
			if (_eventULS5509 == null)
			{
				_eventULS5509 = new ULSEvent_s(117141610u);
			}
			return _eventULS5509;
		}
	}

	public static ULSEvent_s eventULS5512
	{
		get
		{
			if (_eventULS5512 == null)
			{
				_eventULS5512 = new ULSEvent_s(117141611u);
			}
			return _eventULS5512;
		}
	}

	public static ULSEvent_s eventULS5513
	{
		get
		{
			if (_eventULS5513 == null)
			{
				_eventULS5513 = new ULSEvent_s(117141612u);
			}
			return _eventULS5513;
		}
	}

	public static ULSEvent_s eventULS5514
	{
		get
		{
			if (_eventULS5514 == null)
			{
				_eventULS5514 = new ULSEvent_s(117141613u);
			}
			return _eventULS5514;
		}
	}

	public static ULSEvent_s eventULS5515
	{
		get
		{
			if (_eventULS5515 == null)
			{
				_eventULS5515 = new ULSEvent_s(117141614u);
			}
			return _eventULS5515;
		}
	}

	public static ULSEvent_is eventULS5586
	{
		get
		{
			if (_eventULS5586 == null)
			{
				_eventULS5586 = new ULSEvent_is(117141615u);
			}
			return _eventULS5586;
		}
	}

	public static ULSEvent_s eventULS5588
	{
		get
		{
			if (_eventULS5588 == null)
			{
				_eventULS5588 = new ULSEvent_s(117141616u);
			}
			return _eventULS5588;
		}
	}

	public static ULSEvent_s eventULS5589
	{
		get
		{
			if (_eventULS5589 == null)
			{
				_eventULS5589 = new ULSEvent_s(117141617u);
			}
			return _eventULS5589;
		}
	}

	public static ULSEvent_ss eventULS5592
	{
		get
		{
			if (_eventULS5592 == null)
			{
				_eventULS5592 = new ULSEvent_ss(117141618u);
			}
			return _eventULS5592;
		}
	}

	public static ULSEvent_s eventULS5617
	{
		get
		{
			if (_eventULS5617 == null)
			{
				_eventULS5617 = new ULSEvent_s(117141619u);
			}
			return _eventULS5617;
		}
	}

	public static ULSEvent_s eventULS5629
	{
		get
		{
			if (_eventULS5629 == null)
			{
				_eventULS5629 = new ULSEvent_s(117141620u);
			}
			return _eventULS5629;
		}
	}

	public static ULSEvent_s eventULS5635
	{
		get
		{
			if (_eventULS5635 == null)
			{
				_eventULS5635 = new ULSEvent_s(117141621u);
			}
			return _eventULS5635;
		}
	}

	public static ULSEvent_s eventULS5636
	{
		get
		{
			if (_eventULS5636 == null)
			{
				_eventULS5636 = new ULSEvent_s(117141622u);
			}
			return _eventULS5636;
		}
	}

	public static ULSEvent_is eventULS5644
	{
		get
		{
			if (_eventULS5644 == null)
			{
				_eventULS5644 = new ULSEvent_is(117141623u);
			}
			return _eventULS5644;
		}
	}

	public static ULSEvent_is eventULS5645
	{
		get
		{
			if (_eventULS5645 == null)
			{
				_eventULS5645 = new ULSEvent_is(117141624u);
			}
			return _eventULS5645;
		}
	}

	public static ULSEvent_s eventULS5711
	{
		get
		{
			if (_eventULS5711 == null)
			{
				_eventULS5711 = new ULSEvent_s(117141625u);
			}
			return _eventULS5711;
		}
	}

	public static ULSEvent_s eventULS5712
	{
		get
		{
			if (_eventULS5712 == null)
			{
				_eventULS5712 = new ULSEvent_s(117141626u);
			}
			return _eventULS5712;
		}
	}

	public static ULSEvent_s eventULS5719
	{
		get
		{
			if (_eventULS5719 == null)
			{
				_eventULS5719 = new ULSEvent_s(117141627u);
			}
			return _eventULS5719;
		}
	}

	public static ULSEvent_sss eventWSSDuplicateUniqueIndex
	{
		get
		{
			if (_eventWSSDuplicateUniqueIndex == null)
			{
				_eventWSSDuplicateUniqueIndex = new ULSEvent_sss(117141628u);
			}
			return _eventWSSDuplicateUniqueIndex;
		}
	}

	public static ULSEvent_sss eventWSSPrimaryKeyViolation
	{
		get
		{
			if (_eventWSSPrimaryKeyViolation == null)
			{
				_eventWSSPrimaryKeyViolation = new ULSEvent_sss(117141629u);
			}
			return _eventWSSPrimaryKeyViolation;
		}
	}

	public static ULSEvent_s eventULS5764
	{
		get
		{
			if (_eventULS5764 == null)
			{
				_eventULS5764 = new ULSEvent_s(117141630u);
			}
			return _eventULS5764;
		}
	}

	public static ULSEvent_s eventULS5765
	{
		get
		{
			if (_eventULS5765 == null)
			{
				_eventULS5765 = new ULSEvent_s(117141631u);
			}
			return _eventULS5765;
		}
	}

	public static ULSEvent_s eventULS5766
	{
		get
		{
			if (_eventULS5766 == null)
			{
				_eventULS5766 = new ULSEvent_s(117141632u);
			}
			return _eventULS5766;
		}
	}

	public static ULSEvent_s eventULS5767
	{
		get
		{
			if (_eventULS5767 == null)
			{
				_eventULS5767 = new ULSEvent_s(117141633u);
			}
			return _eventULS5767;
		}
	}

	public static ULSEvent_ss eventULS5770
	{
		get
		{
			if (_eventULS5770 == null)
			{
				_eventULS5770 = new ULSEvent_ss(117141634u);
			}
			return _eventULS5770;
		}
	}

	public static ULSEvent_sssx eventWSS_Irm_Client_HrInitSignedIL_IpcCreateLicenseFromScratch
	{
		get
		{
			if (_eventWSS_Irm_Client_HrInitSignedIL_IpcCreateLicenseFromScratch == null)
			{
				_eventWSS_Irm_Client_HrInitSignedIL_IpcCreateLicenseFromScratch = new ULSEvent_sssx(117141635u);
			}
			return _eventWSS_Irm_Client_HrInitSignedIL_IpcCreateLicenseFromScratch;
		}
	}

	public static ULSEvent_ssx eventWSS_Irm_Client_HrInitEULCert_IpcCreateLicense
	{
		get
		{
			if (_eventWSS_Irm_Client_HrInitEULCert_IpcCreateLicense == null)
			{
				_eventWSS_Irm_Client_HrInitEULCert_IpcCreateLicense = new ULSEvent_ssx(117141636u);
			}
			return _eventWSS_Irm_Client_HrInitEULCert_IpcCreateLicense;
		}
	}

	public static ULSEvent_ssx eventWSS_Irm_Client_HrInitEULCert_IpcSerializeLicense
	{
		get
		{
			if (_eventWSS_Irm_Client_HrInitEULCert_IpcSerializeLicense == null)
			{
				_eventWSS_Irm_Client_HrInitEULCert_IpcSerializeLicense = new ULSEvent_ssx(117141637u);
			}
			return _eventWSS_Irm_Client_HrInitEULCert_IpcSerializeLicense;
		}
	}

	public static ULSEvent_ssx eventWSS_Irm_Client_HrInitEncryptors_IpcGetKey
	{
		get
		{
			if (_eventWSS_Irm_Client_HrInitEncryptors_IpcGetKey == null)
			{
				_eventWSS_Irm_Client_HrInitEncryptors_IpcGetKey = new ULSEvent_ssx(117141638u);
			}
			return _eventWSS_Irm_Client_HrInitEncryptors_IpcGetKey;
		}
	}

	public static ULSEvent_x eventWSS_Irm_Client_HrGuidListFromIL_IpcGetLicenseProperty
	{
		get
		{
			if (_eventWSS_Irm_Client_HrGuidListFromIL_IpcGetLicenseProperty == null)
			{
				_eventWSS_Irm_Client_HrGuidListFromIL_IpcGetLicenseProperty = new ULSEvent_x(117141639u);
			}
			return _eventWSS_Irm_Client_HrGuidListFromIL_IpcGetLicenseProperty;
		}
	}

	public static ULSEvent_ eventWSS_Irm_Client_HrIpcAddRight_EmptyUserEmail
	{
		get
		{
			if (_eventWSS_Irm_Client_HrIpcAddRight_EmptyUserEmail == null)
			{
				_eventWSS_Irm_Client_HrIpcAddRight_EmptyUserEmail = new ULSEvent_(117141640u);
			}
			return _eventWSS_Irm_Client_HrIpcAddRight_EmptyUserEmail;
		}
	}

	public static ULSEvent_x eventWSS_Irm_Client_HrIpcAddRight_IpcGetLicenseProperty
	{
		get
		{
			if (_eventWSS_Irm_Client_HrIpcAddRight_IpcGetLicenseProperty == null)
			{
				_eventWSS_Irm_Client_HrIpcAddRight_IpcGetLicenseProperty = new ULSEvent_x(117141641u);
			}
			return _eventWSS_Irm_Client_HrIpcAddRight_IpcGetLicenseProperty;
		}
	}

	public static ULSEvent_x eventWSS_Irm_IpcClient_HrInit_Stop
	{
		get
		{
			if (_eventWSS_Irm_IpcClient_HrInit_Stop == null)
			{
				_eventWSS_Irm_IpcClient_HrInit_Stop = new ULSEvent_x(117141642u);
			}
			return _eventWSS_Irm_IpcClient_HrInit_Stop;
		}
	}

	public static ULSEvent_x eventWSS_Irm_IpcClient_HrInitILTemplate_Stop
	{
		get
		{
			if (_eventWSS_Irm_IpcClient_HrInitILTemplate_Stop == null)
			{
				_eventWSS_Irm_IpcClient_HrInitILTemplate_Stop = new ULSEvent_x(117141643u);
			}
			return _eventWSS_Irm_IpcClient_HrInitILTemplate_Stop;
		}
	}

	public static ULSEvent_x eventWSS_Irm_IpcClient_HrInitILTemplate_GetTemplateIssuerList
	{
		get
		{
			if (_eventWSS_Irm_IpcClient_HrInitILTemplate_GetTemplateIssuerList == null)
			{
				_eventWSS_Irm_IpcClient_HrInitILTemplate_GetTemplateIssuerList = new ULSEvent_x(117141644u);
			}
			return _eventWSS_Irm_IpcClient_HrInitILTemplate_GetTemplateIssuerList;
		}
	}

	public static ULSEvent_x eventWSS_Irm_IpcClient_HrInitILTemplate_TemplateIssuerCount
	{
		get
		{
			if (_eventWSS_Irm_IpcClient_HrInitILTemplate_TemplateIssuerCount == null)
			{
				_eventWSS_Irm_IpcClient_HrInitILTemplate_TemplateIssuerCount = new ULSEvent_x(117141645u);
			}
			return _eventWSS_Irm_IpcClient_HrInitILTemplate_TemplateIssuerCount;
		}
	}

	public static ULSEvent_x eventWSS_Irm_IpcClient_HrInitILTemplate_CreateLicenseFromScratch
	{
		get
		{
			if (_eventWSS_Irm_IpcClient_HrInitILTemplate_CreateLicenseFromScratch == null)
			{
				_eventWSS_Irm_IpcClient_HrInitILTemplate_CreateLicenseFromScratch = new ULSEvent_x(117141646u);
			}
			return _eventWSS_Irm_IpcClient_HrInitILTemplate_CreateLicenseFromScratch;
		}
	}

	public static ULSEvent_sx eventWSS_Irm_IpcClient_HrInitSignedIL_SetLicenseRefUrl
	{
		get
		{
			if (_eventWSS_Irm_IpcClient_HrInitSignedIL_SetLicenseRefUrl == null)
			{
				_eventWSS_Irm_IpcClient_HrInitSignedIL_SetLicenseRefUrl = new ULSEvent_sx(117141647u);
			}
			return _eventWSS_Irm_IpcClient_HrInitSignedIL_SetLicenseRefUrl;
		}
	}

	public static ULSEvent_x eventWSS_Irm_IpcClient_HrInitEULCert_AddAdminRight
	{
		get
		{
			if (_eventWSS_Irm_IpcClient_HrInitEULCert_AddAdminRight == null)
			{
				_eventWSS_Irm_IpcClient_HrInitEULCert_AddAdminRight = new ULSEvent_x(117141648u);
			}
			return _eventWSS_Irm_IpcClient_HrInitEULCert_AddAdminRight;
		}
	}

	public static ULSEvent_s eventWSS_Irm_IpcClient_HrInitILTemplate_RmsConnectionInfo
	{
		get
		{
			if (_eventWSS_Irm_IpcClient_HrInitILTemplate_RmsConnectionInfo == null)
			{
				_eventWSS_Irm_IpcClient_HrInitILTemplate_RmsConnectionInfo = new ULSEvent_s(117141649u);
			}
			return _eventWSS_Irm_IpcClient_HrInitILTemplate_RmsConnectionInfo;
		}
	}

	public static ULSEvent_x eventWSS_Irm_HrEncryptDecrypt_GetSubscriptionCertServerUrl
	{
		get
		{
			if (_eventWSS_Irm_HrEncryptDecrypt_GetSubscriptionCertServerUrl == null)
			{
				_eventWSS_Irm_HrEncryptDecrypt_GetSubscriptionCertServerUrl = new ULSEvent_x(117141650u);
			}
			return _eventWSS_Irm_HrEncryptDecrypt_GetSubscriptionCertServerUrl;
		}
	}

	public static ULSEvent_ eventWSS_Irm_HrEncryptDecrypt_SubscriptionCertServerUrlEmpty
	{
		get
		{
			if (_eventWSS_Irm_HrEncryptDecrypt_SubscriptionCertServerUrlEmpty == null)
			{
				_eventWSS_Irm_HrEncryptDecrypt_SubscriptionCertServerUrlEmpty = new ULSEvent_(117141651u);
			}
			return _eventWSS_Irm_HrEncryptDecrypt_SubscriptionCertServerUrlEmpty;
		}
	}

	public static ULSEvent_s eventWSS_Irm_HrEncryptDecrypt_EnsureClientForSubscription
	{
		get
		{
			if (_eventWSS_Irm_HrEncryptDecrypt_EnsureClientForSubscription == null)
			{
				_eventWSS_Irm_HrEncryptDecrypt_EnsureClientForSubscription = new ULSEvent_s(117141652u);
			}
			return _eventWSS_Irm_HrEncryptDecrypt_EnsureClientForSubscription;
		}
	}

	public static ULSEvent_ix eventWSS_Irm_HrEncryptDecrypt_EnsureClientFail
	{
		get
		{
			if (_eventWSS_Irm_HrEncryptDecrypt_EnsureClientFail == null)
			{
				_eventWSS_Irm_HrEncryptDecrypt_EnsureClientFail = new ULSEvent_ix(117141653u);
			}
			return _eventWSS_Irm_HrEncryptDecrypt_EnsureClientFail;
		}
	}

	public static ULSEvent_ix eventWSS_Irm_HrEncryptDecrypt_IrmDocumentInitFail
	{
		get
		{
			if (_eventWSS_Irm_HrEncryptDecrypt_IrmDocumentInitFail == null)
			{
				_eventWSS_Irm_HrEncryptDecrypt_IrmDocumentInitFail = new ULSEvent_ix(117141654u);
			}
			return _eventWSS_Irm_HrEncryptDecrypt_IrmDocumentInitFail;
		}
	}

	public static ULSEvent_x eventWSS_Irm_Client_HrInit_HrInitIpcDll
	{
		get
		{
			if (_eventWSS_Irm_Client_HrInit_HrInitIpcDll == null)
			{
				_eventWSS_Irm_Client_HrInit_HrInitIpcDll = new ULSEvent_x(117141655u);
			}
			return _eventWSS_Irm_Client_HrInit_HrInitIpcDll;
		}
	}

	public static ULSEvent_x eventWSS_Irm_IpcClient_HrInitILTemplate_GetTemplateIssuerList_Online
	{
		get
		{
			if (_eventWSS_Irm_IpcClient_HrInitILTemplate_GetTemplateIssuerList_Online == null)
			{
				_eventWSS_Irm_IpcClient_HrInitILTemplate_GetTemplateIssuerList_Online = new ULSEvent_x(117141656u);
			}
			return _eventWSS_Irm_IpcClient_HrInitILTemplate_GetTemplateIssuerList_Online;
		}
	}

	public static ULSEvent_ eventWSS_Irm_IpcClient_HrInitILTemplate_SetCertificateContext
	{
		get
		{
			if (_eventWSS_Irm_IpcClient_HrInitILTemplate_SetCertificateContext == null)
			{
				_eventWSS_Irm_IpcClient_HrInitILTemplate_SetCertificateContext = new ULSEvent_(117141657u);
			}
			return _eventWSS_Irm_IpcClient_HrInitILTemplate_SetCertificateContext;
		}
	}

	public static ULSEvent_ eventWSS_Irm_IpcClient_HrInitILTemplate_GetTemplatesNeedsOnlineAccess
	{
		get
		{
			if (_eventWSS_Irm_IpcClient_HrInitILTemplate_GetTemplatesNeedsOnlineAccess == null)
			{
				_eventWSS_Irm_IpcClient_HrInitILTemplate_GetTemplatesNeedsOnlineAccess = new ULSEvent_(117141658u);
			}
			return _eventWSS_Irm_IpcClient_HrInitILTemplate_GetTemplatesNeedsOnlineAccess;
		}
	}

	public static ULSEvent_x eventWSS_Irm_IpcClient_HrInitClientAuthCert_CertOpenStore_Fail
	{
		get
		{
			if (_eventWSS_Irm_IpcClient_HrInitClientAuthCert_CertOpenStore_Fail == null)
			{
				_eventWSS_Irm_IpcClient_HrInitClientAuthCert_CertOpenStore_Fail = new ULSEvent_x(117141659u);
			}
			return _eventWSS_Irm_IpcClient_HrInitClientAuthCert_CertOpenStore_Fail;
		}
	}

	public static ULSEvent_sx eventWSS_Irm_IpcClient_HrInitClientAuthCert_CertFindCertificateInStore_Fail
	{
		get
		{
			if (_eventWSS_Irm_IpcClient_HrInitClientAuthCert_CertFindCertificateInStore_Fail == null)
			{
				_eventWSS_Irm_IpcClient_HrInitClientAuthCert_CertFindCertificateInStore_Fail = new ULSEvent_sx(117141660u);
			}
			return _eventWSS_Irm_IpcClient_HrInitClientAuthCert_CertFindCertificateInStore_Fail;
		}
	}

	public static ULSEvent_x eventWSS_Irm_IpcClient_HrInitClientAuthCert_Fail
	{
		get
		{
			if (_eventWSS_Irm_IpcClient_HrInitClientAuthCert_Fail == null)
			{
				_eventWSS_Irm_IpcClient_HrInitClientAuthCert_Fail = new ULSEvent_x(117141661u);
			}
			return _eventWSS_Irm_IpcClient_HrInitClientAuthCert_Fail;
		}
	}

	public static ULSEvent_s eventWSS_Irm_IpcClient_HrInitClientAuthCert_CertFindCertificateInStore_Success
	{
		get
		{
			if (_eventWSS_Irm_IpcClient_HrInitClientAuthCert_CertFindCertificateInStore_Success == null)
			{
				_eventWSS_Irm_IpcClient_HrInitClientAuthCert_CertFindCertificateInStore_Success = new ULSEvent_s(117141662u);
			}
			return _eventWSS_Irm_IpcClient_HrInitClientAuthCert_CertFindCertificateInStore_Success;
		}
	}

	public static ULSEvent_ss eventWSSCreateSiteFailed
	{
		get
		{
			if (_eventWSSCreateSiteFailed == null)
			{
				_eventWSSCreateSiteFailed = new ULSEvent_ss(117141663u);
			}
			return _eventWSSCreateSiteFailed;
		}
	}

	public static ULSEvent_ss eventWSSCannotReadADObject
	{
		get
		{
			if (_eventWSSCannotReadADObject == null)
			{
				_eventWSSCannotReadADObject = new ULSEvent_ss(117141664u);
			}
			return _eventWSSCannotReadADObject;
		}
	}

	public static ULSEvent_s eventULS6143
	{
		get
		{
			if (_eventULS6143 == null)
			{
				_eventULS6143 = new ULSEvent_s(117141665u);
			}
			return _eventULS6143;
		}
	}

	public static ULSEvent_s eventWSSCannotWriteConfigCache
	{
		get
		{
			if (_eventWSSCannotWriteConfigCache == null)
			{
				_eventWSSCannotWriteConfigCache = new ULSEvent_s(117141666u);
			}
			return _eventWSSCannotWriteConfigCache;
		}
	}

	public static ULSEvent_sss eventWSSAAMUpdateFailed
	{
		get
		{
			if (_eventWSSAAMUpdateFailed == null)
			{
				_eventWSSAAMUpdateFailed = new ULSEvent_sss(117141667u);
			}
			return _eventWSSAAMUpdateFailed;
		}
	}

	public static ULSEvent_sss eventWSSJobExecutionFailed
	{
		get
		{
			if (_eventWSSJobExecutionFailed == null)
			{
				_eventWSSJobExecutionFailed = new ULSEvent_sss(117141668u);
			}
			return _eventWSSJobExecutionFailed;
		}
	}

	public static ULSEvent_sssx eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_SE
	{
		get
		{
			if (_eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_SE == null)
			{
				_eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_SE = new ULSEvent_sssx(117141669u);
			}
			return _eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_SE;
		}
	}

	public static ULSEvent_sssx eventWSS_Irm_Client_HrInitSignedIL2_DRMGetSignedIL_SE
	{
		get
		{
			if (_eventWSS_Irm_Client_HrInitSignedIL2_DRMGetSignedIL_SE == null)
			{
				_eventWSS_Irm_Client_HrInitSignedIL2_DRMGetSignedIL_SE = new ULSEvent_sssx(117141670u);
			}
			return _eventWSS_Irm_Client_HrInitSignedIL2_DRMGetSignedIL_SE;
		}
	}

	public static ULSEvent_ss eventULS6463
	{
		get
		{
			if (_eventULS6463 == null)
			{
				_eventULS6463 = new ULSEvent_ss(117141671u);
			}
			return _eventULS6463;
		}
	}

	public static ULSEvent_ss eventULS6464
	{
		get
		{
			if (_eventULS6464 == null)
			{
				_eventULS6464 = new ULSEvent_ss(117141672u);
			}
			return _eventULS6464;
		}
	}

	public static ULSEvent_s eventULS6465
	{
		get
		{
			if (_eventULS6465 == null)
			{
				_eventULS6465 = new ULSEvent_s(117141673u);
			}
			return _eventULS6465;
		}
	}

	public static ULSEvent_ eventULS6478
	{
		get
		{
			if (_eventULS6478 == null)
			{
				_eventULS6478 = new ULSEvent_(117141674u);
			}
			return _eventULS6478;
		}
	}

	public static ULSEvent_ssss eventWSSCannotWriteRegistry
	{
		get
		{
			if (_eventWSSCannotWriteRegistry == null)
			{
				_eventWSSCannotWriteRegistry = new ULSEvent_ssss(117141675u);
			}
			return _eventWSSCannotWriteRegistry;
		}
	}

	public static ULSEvent_ssss eventWSSCannotWriteFile
	{
		get
		{
			if (_eventWSSCannotWriteFile == null)
			{
				_eventWSSCannotWriteFile = new ULSEvent_ssss(117141676u);
			}
			return _eventWSSCannotWriteFile;
		}
	}

	public static ULSEvent_s eventWSSAppPoolUsingKerberos
	{
		get
		{
			if (_eventWSSAppPoolUsingKerberos == null)
			{
				_eventWSSAppPoolUsingKerberos = new ULSEvent_s(117141677u);
			}
			return _eventWSSAppPoolUsingKerberos;
		}
	}

	public static ULSEvent_s eventULS6592
	{
		get
		{
			if (_eventULS6592 == null)
			{
				_eventULS6592 = new ULSEvent_s(117141678u);
			}
			return _eventULS6592;
		}
	}

	public static ULSEvent_s eventULS6593
	{
		get
		{
			if (_eventULS6593 == null)
			{
				_eventULS6593 = new ULSEvent_s(117141679u);
			}
			return _eventULS6593;
		}
	}

	public static ULSEvent_s eventULS6594
	{
		get
		{
			if (_eventULS6594 == null)
			{
				_eventULS6594 = new ULSEvent_s(117141680u);
			}
			return _eventULS6594;
		}
	}

	public static ULSEvent_s eventULS6595
	{
		get
		{
			if (_eventULS6595 == null)
			{
				_eventULS6595 = new ULSEvent_s(117141681u);
			}
			return _eventULS6595;
		}
	}

	public static ULSEvent_s eventULS6599
	{
		get
		{
			if (_eventULS6599 == null)
			{
				_eventULS6599 = new ULSEvent_s(117141682u);
			}
			return _eventULS6599;
		}
	}

	public static ULSEvent_ss eventULS6606
	{
		get
		{
			if (_eventULS6606 == null)
			{
				_eventULS6606 = new ULSEvent_ss(117141683u);
			}
			return _eventULS6606;
		}
	}

	public static ULSEvent_ss eventULS6607
	{
		get
		{
			if (_eventULS6607 == null)
			{
				_eventULS6607 = new ULSEvent_ss(117141684u);
			}
			return _eventULS6607;
		}
	}

	public static ULSEvent_ss eventULS6608
	{
		get
		{
			if (_eventULS6608 == null)
			{
				_eventULS6608 = new ULSEvent_ss(117141685u);
			}
			return _eventULS6608;
		}
	}

	public static ULSEvent_ss eventULS6609
	{
		get
		{
			if (_eventULS6609 == null)
			{
				_eventULS6609 = new ULSEvent_ss(117141686u);
			}
			return _eventULS6609;
		}
	}

	public static ULSEvent_s eventULS6610
	{
		get
		{
			if (_eventULS6610 == null)
			{
				_eventULS6610 = new ULSEvent_s(117141687u);
			}
			return _eventULS6610;
		}
	}

	public static ULSEvent_s eventULS6614
	{
		get
		{
			if (_eventULS6614 == null)
			{
				_eventULS6614 = new ULSEvent_s(117141688u);
			}
			return _eventULS6614;
		}
	}

	public static ULSEvent_s eventULS6615
	{
		get
		{
			if (_eventULS6615 == null)
			{
				_eventULS6615 = new ULSEvent_s(117141689u);
			}
			return _eventULS6615;
		}
	}

	public static ULSEvent_s eventULS6616
	{
		get
		{
			if (_eventULS6616 == null)
			{
				_eventULS6616 = new ULSEvent_s(117141690u);
			}
			return _eventULS6616;
		}
	}

	public static ULSEvent_s eventULS6617
	{
		get
		{
			if (_eventULS6617 == null)
			{
				_eventULS6617 = new ULSEvent_s(117141691u);
			}
			return _eventULS6617;
		}
	}

	public static ULSEvent_s eventULS6620
	{
		get
		{
			if (_eventULS6620 == null)
			{
				_eventULS6620 = new ULSEvent_s(117141692u);
			}
			return _eventULS6620;
		}
	}

	public static ULSEvent_s eventULS6621
	{
		get
		{
			if (_eventULS6621 == null)
			{
				_eventULS6621 = new ULSEvent_s(117141693u);
			}
			return _eventULS6621;
		}
	}

	public static ULSEvent_s eventULS6622
	{
		get
		{
			if (_eventULS6622 == null)
			{
				_eventULS6622 = new ULSEvent_s(117141694u);
			}
			return _eventULS6622;
		}
	}

	public static ULSEvent_s eventULS6623
	{
		get
		{
			if (_eventULS6623 == null)
			{
				_eventULS6623 = new ULSEvent_s(117141695u);
			}
			return _eventULS6623;
		}
	}

	public static ULSEvent_s eventULS6624
	{
		get
		{
			if (_eventULS6624 == null)
			{
				_eventULS6624 = new ULSEvent_s(117141696u);
			}
			return _eventULS6624;
		}
	}

	public static ULSEvent_s eventULS6625
	{
		get
		{
			if (_eventULS6625 == null)
			{
				_eventULS6625 = new ULSEvent_s(117141697u);
			}
			return _eventULS6625;
		}
	}

	public static ULSEvent_s eventULS6626
	{
		get
		{
			if (_eventULS6626 == null)
			{
				_eventULS6626 = new ULSEvent_s(117141698u);
			}
			return _eventULS6626;
		}
	}

	public static ULSEvent_s eventULS6629
	{
		get
		{
			if (_eventULS6629 == null)
			{
				_eventULS6629 = new ULSEvent_s(117141699u);
			}
			return _eventULS6629;
		}
	}

	public static ULSEvent_ss eventULS6630
	{
		get
		{
			if (_eventULS6630 == null)
			{
				_eventULS6630 = new ULSEvent_ss(117141700u);
			}
			return _eventULS6630;
		}
	}

	public static ULSEvent_s eventULS6631
	{
		get
		{
			if (_eventULS6631 == null)
			{
				_eventULS6631 = new ULSEvent_s(117141701u);
			}
			return _eventULS6631;
		}
	}

	public static ULSEvent_s eventULS6633
	{
		get
		{
			if (_eventULS6633 == null)
			{
				_eventULS6633 = new ULSEvent_s(117141702u);
			}
			return _eventULS6633;
		}
	}

	public static ULSEvent_ss eventULS6634
	{
		get
		{
			if (_eventULS6634 == null)
			{
				_eventULS6634 = new ULSEvent_ss(117141703u);
			}
			return _eventULS6634;
		}
	}

	public static ULSEvent_s eventULS6635
	{
		get
		{
			if (_eventULS6635 == null)
			{
				_eventULS6635 = new ULSEvent_s(117141704u);
			}
			return _eventULS6635;
		}
	}

	public static ULSEvent_s eventULS6636
	{
		get
		{
			if (_eventULS6636 == null)
			{
				_eventULS6636 = new ULSEvent_s(117141705u);
			}
			return _eventULS6636;
		}
	}

	public static ULSEvent_s eventWSSEventManagerError
	{
		get
		{
			if (_eventWSSEventManagerError == null)
			{
				_eventWSSEventManagerError = new ULSEvent_s(117141706u);
			}
			return _eventWSSEventManagerError;
		}
	}

	public static ULSEvent_ss eventULS6753
	{
		get
		{
			if (_eventULS6753 == null)
			{
				_eventULS6753 = new ULSEvent_ss(117141707u);
			}
			return _eventULS6753;
		}
	}

	public static ULSEvent_ss eventULS6754
	{
		get
		{
			if (_eventULS6754 == null)
			{
				_eventULS6754 = new ULSEvent_ss(117141708u);
			}
			return _eventULS6754;
		}
	}

	public static ULSEvent_ss eventULS6755
	{
		get
		{
			if (_eventULS6755 == null)
			{
				_eventULS6755 = new ULSEvent_ss(117141709u);
			}
			return _eventULS6755;
		}
	}

	public static ULSEvent_ss eventULS6756
	{
		get
		{
			if (_eventULS6756 == null)
			{
				_eventULS6756 = new ULSEvent_ss(117141710u);
			}
			return _eventULS6756;
		}
	}

	public static ULSEvent_ss eventULS6757
	{
		get
		{
			if (_eventULS6757 == null)
			{
				_eventULS6757 = new ULSEvent_ss(117141711u);
			}
			return _eventULS6757;
		}
	}

	public static ULSEvent_ss eventULS6758
	{
		get
		{
			if (_eventULS6758 == null)
			{
				_eventULS6758 = new ULSEvent_ss(117141712u);
			}
			return _eventULS6758;
		}
	}

	public static ULSEvent_ss eventULS6759
	{
		get
		{
			if (_eventULS6759 == null)
			{
				_eventULS6759 = new ULSEvent_ss(117141713u);
			}
			return _eventULS6759;
		}
	}

	public static ULSEvent_s eventULS6768
	{
		get
		{
			if (_eventULS6768 == null)
			{
				_eventULS6768 = new ULSEvent_s(117141714u);
			}
			return _eventULS6768;
		}
	}

	public static ULSEvent_s eventULS6769
	{
		get
		{
			if (_eventULS6769 == null)
			{
				_eventULS6769 = new ULSEvent_s(117141715u);
			}
			return _eventULS6769;
		}
	}

	public static ULSEvent_s eventULS6772
	{
		get
		{
			if (_eventULS6772 == null)
			{
				_eventULS6772 = new ULSEvent_s(117141716u);
			}
			return _eventULS6772;
		}
	}

	public static ULSEvent_s eventWSS_EMail_Bad_Host
	{
		get
		{
			if (_eventWSS_EMail_Bad_Host == null)
			{
				_eventWSS_EMail_Bad_Host = new ULSEvent_s(117141717u);
			}
			return _eventWSS_EMail_Bad_Host;
		}
	}

	public static ULSEvent_s eventWSS_EMail_Cannot_Connect
	{
		get
		{
			if (_eventWSS_EMail_Cannot_Connect == null)
			{
				_eventWSS_EMail_Cannot_Connect = new ULSEvent_s(117141718u);
			}
			return _eventWSS_EMail_Cannot_Connect;
		}
	}

	public static ULSEvent_s eventWSS_EMail_SMTP_Error
	{
		get
		{
			if (_eventWSS_EMail_SMTP_Error == null)
			{
				_eventWSS_EMail_SMTP_Error = new ULSEvent_s(117141719u);
			}
			return _eventWSS_EMail_SMTP_Error;
		}
	}

	public static ULSEvent_ss eventULS6870
	{
		get
		{
			if (_eventULS6870 == null)
			{
				_eventULS6870 = new ULSEvent_ss(117141720u);
			}
			return _eventULS6870;
		}
	}

	public static ULSEvent_s eventULS6871
	{
		get
		{
			if (_eventULS6871 == null)
			{
				_eventULS6871 = new ULSEvent_s(117141721u);
			}
			return _eventULS6871;
		}
	}

	public static ULSEvent_s eventULS6872
	{
		get
		{
			if (_eventULS6872 == null)
			{
				_eventULS6872 = new ULSEvent_s(117141722u);
			}
			return _eventULS6872;
		}
	}

	public static ULSEvent_s eventULS6873
	{
		get
		{
			if (_eventULS6873 == null)
			{
				_eventULS6873 = new ULSEvent_s(117141723u);
			}
			return _eventULS6873;
		}
	}

	public static ULSEvent_s eventULS6874
	{
		get
		{
			if (_eventULS6874 == null)
			{
				_eventULS6874 = new ULSEvent_s(117141724u);
			}
			return _eventULS6874;
		}
	}

	public static ULSEvent_sss eventULS6875
	{
		get
		{
			if (_eventULS6875 == null)
			{
				_eventULS6875 = new ULSEvent_sss(117141725u);
			}
			return _eventULS6875;
		}
	}

	public static ULSEvent_s eventULS7022
	{
		get
		{
			if (_eventULS7022 == null)
			{
				_eventULS7022 = new ULSEvent_s(117141726u);
			}
			return _eventULS7022;
		}
	}

	public static ULSEvent_ssss eventWSSServiceProvisionFailed
	{
		get
		{
			if (_eventWSSServiceProvisionFailed == null)
			{
				_eventWSSServiceProvisionFailed = new ULSEvent_ssss(117141727u);
			}
			return _eventWSSServiceProvisionFailed;
		}
	}

	public static ULSEvent_ eventWSSBackupTimerCreationFailure
	{
		get
		{
			if (_eventWSSBackupTimerCreationFailure == null)
			{
				_eventWSSBackupTimerCreationFailure = new ULSEvent_(117141728u);
			}
			return _eventWSSBackupTimerCreationFailure;
		}
	}

	public static ULSEvent_ss eventULS7037
	{
		get
		{
			if (_eventULS7037 == null)
			{
				_eventULS7037 = new ULSEvent_ss(117141729u);
			}
			return _eventULS7037;
		}
	}

	public static ULSEvent_ss eventULS7038
	{
		get
		{
			if (_eventULS7038 == null)
			{
				_eventULS7038 = new ULSEvent_ss(117141730u);
			}
			return _eventULS7038;
		}
	}

	public static ULSEvent_s eventULS7039
	{
		get
		{
			if (_eventULS7039 == null)
			{
				_eventULS7039 = new ULSEvent_s(117141731u);
			}
			return _eventULS7039;
		}
	}

	public static ULSEvent_ss eventULS7040
	{
		get
		{
			if (_eventULS7040 == null)
			{
				_eventULS7040 = new ULSEvent_ss(117141732u);
			}
			return _eventULS7040;
		}
	}

	public static ULSEvent_s eventULS7041
	{
		get
		{
			if (_eventULS7041 == null)
			{
				_eventULS7041 = new ULSEvent_s(117141733u);
			}
			return _eventULS7041;
		}
	}

	public static ULSEvent_ssss eventULS7042
	{
		get
		{
			if (_eventULS7042 == null)
			{
				_eventULS7042 = new ULSEvent_ssss(117141734u);
			}
			return _eventULS7042;
		}
	}

	public static ULSEvent_s eventULS7043
	{
		get
		{
			if (_eventULS7043 == null)
			{
				_eventULS7043 = new ULSEvent_s(117141735u);
			}
			return _eventULS7043;
		}
	}

	public static ULSEvent_si eventULS7045
	{
		get
		{
			if (_eventULS7045 == null)
			{
				_eventULS7045 = new ULSEvent_si(117141736u);
			}
			return _eventULS7045;
		}
	}

	public static ULSEvent_s eventULS7047
	{
		get
		{
			if (_eventULS7047 == null)
			{
				_eventULS7047 = new ULSEvent_s(117141737u);
			}
			return _eventULS7047;
		}
	}

	public static ULSEvent_ss eventULS7049
	{
		get
		{
			if (_eventULS7049 == null)
			{
				_eventULS7049 = new ULSEvent_ss(117141738u);
			}
			return _eventULS7049;
		}
	}

	public static ULSEvent_s eventULS7050
	{
		get
		{
			if (_eventULS7050 == null)
			{
				_eventULS7050 = new ULSEvent_s(117141739u);
			}
			return _eventULS7050;
		}
	}

	public static ULSEvent_s eventWSSSecondStageRecycleFull
	{
		get
		{
			if (_eventWSSSecondStageRecycleFull == null)
			{
				_eventWSSSecondStageRecycleFull = new ULSEvent_s(117141740u);
			}
			return _eventWSSSecondStageRecycleFull;
		}
	}

	public static ULSEvent_s eventULS7399
	{
		get
		{
			if (_eventULS7399 == null)
			{
				_eventULS7399 = new ULSEvent_s(117141741u);
			}
			return _eventULS7399;
		}
	}

	public static ULSEvent_s eventULS7883
	{
		get
		{
			if (_eventULS7883 == null)
			{
				_eventULS7883 = new ULSEvent_s(117141742u);
			}
			return _eventULS7883;
		}
	}

	public static ULSEvent_s eventULS7884
	{
		get
		{
			if (_eventULS7884 == null)
			{
				_eventULS7884 = new ULSEvent_s(117141743u);
			}
			return _eventULS7884;
		}
	}

	public static ULSEvent_s eventULS7885
	{
		get
		{
			if (_eventULS7885 == null)
			{
				_eventULS7885 = new ULSEvent_s(117141744u);
			}
			return _eventULS7885;
		}
	}

	public static ULSEvent_s eventULS7886
	{
		get
		{
			if (_eventULS7886 == null)
			{
				_eventULS7886 = new ULSEvent_s(117141745u);
			}
			return _eventULS7886;
		}
	}

	public static ULSEvent_s eventULS7935
	{
		get
		{
			if (_eventULS7935 == null)
			{
				_eventULS7935 = new ULSEvent_s(117141746u);
			}
			return _eventULS7935;
		}
	}

	public static ULSEvent_s eventULS7936
	{
		get
		{
			if (_eventULS7936 == null)
			{
				_eventULS7936 = new ULSEvent_s(117141747u);
			}
			return _eventULS7936;
		}
	}

	public static ULSEvent_s eventULS7937
	{
		get
		{
			if (_eventULS7937 == null)
			{
				_eventULS7937 = new ULSEvent_s(117141748u);
			}
			return _eventULS7937;
		}
	}

	public static ULSEvent_s eventULS7942
	{
		get
		{
			if (_eventULS7942 == null)
			{
				_eventULS7942 = new ULSEvent_s(117141749u);
			}
			return _eventULS7942;
		}
	}

	public static ULSEvent_s eventULS7943
	{
		get
		{
			if (_eventULS7943 == null)
			{
				_eventULS7943 = new ULSEvent_s(117141750u);
			}
			return _eventULS7943;
		}
	}

	public static ULSEvent_s eventULS7944
	{
		get
		{
			if (_eventULS7944 == null)
			{
				_eventULS7944 = new ULSEvent_s(117141751u);
			}
			return _eventULS7944;
		}
	}

	public static ULSEvent_s eventULS7945
	{
		get
		{
			if (_eventULS7945 == null)
			{
				_eventULS7945 = new ULSEvent_s(117141752u);
			}
			return _eventULS7945;
		}
	}

	public static ULSEvent_s eventULS7946
	{
		get
		{
			if (_eventULS7946 == null)
			{
				_eventULS7946 = new ULSEvent_s(117141753u);
			}
			return _eventULS7946;
		}
	}

	public static ULSEvent_ eventULS7947
	{
		get
		{
			if (_eventULS7947 == null)
			{
				_eventULS7947 = new ULSEvent_(117141754u);
			}
			return _eventULS7947;
		}
	}

	public static ULSEvent_ eventULS7948
	{
		get
		{
			if (_eventULS7948 == null)
			{
				_eventULS7948 = new ULSEvent_(117141755u);
			}
			return _eventULS7948;
		}
	}

	public static ULSEvent_ eventULS7949
	{
		get
		{
			if (_eventULS7949 == null)
			{
				_eventULS7949 = new ULSEvent_(117141756u);
			}
			return _eventULS7949;
		}
	}

	public static ULSEvent_ eventULS7950
	{
		get
		{
			if (_eventULS7950 == null)
			{
				_eventULS7950 = new ULSEvent_(117141757u);
			}
			return _eventULS7950;
		}
	}

	public static ULSEvent_ eventULS7951
	{
		get
		{
			if (_eventULS7951 == null)
			{
				_eventULS7951 = new ULSEvent_(117141758u);
			}
			return _eventULS7951;
		}
	}

	public static ULSEvent_s eventULS8018
	{
		get
		{
			if (_eventULS8018 == null)
			{
				_eventULS8018 = new ULSEvent_s(117141759u);
			}
			return _eventULS8018;
		}
	}

	public static ULSEvent_s eventWSS_CannotFindAspClrVersion
	{
		get
		{
			if (_eventWSS_CannotFindAspClrVersion == null)
			{
				_eventWSS_CannotFindAspClrVersion = new ULSEvent_s(117141760u);
			}
			return _eventWSS_CannotFindAspClrVersion;
		}
	}

	public static ULSEvent_s eventWSS_IisInstanceIdInUse
	{
		get
		{
			if (_eventWSS_IisInstanceIdInUse == null)
			{
				_eventWSS_IisInstanceIdInUse = new ULSEvent_s(117141761u);
			}
			return _eventWSS_IisInstanceIdInUse;
		}
	}

	public static ULSEvent_s eventWSS_ErrorRestartingTimerService
	{
		get
		{
			if (_eventWSS_ErrorRestartingTimerService == null)
			{
				_eventWSS_ErrorRestartingTimerService = new ULSEvent_s(117141762u);
			}
			return _eventWSS_ErrorRestartingTimerService;
		}
	}

	public static ULSEvent_ss eventWSSFailedTrimAuditLog_ss
	{
		get
		{
			if (_eventWSSFailedTrimAuditLog_ss == null)
			{
				_eventWSSFailedTrimAuditLog_ss = new ULSEvent_ss(117141763u);
			}
			return _eventWSSFailedTrimAuditLog_ss;
		}
	}

	public static ULSEvent_ss eventWSSAuditLogTrimInformation_ss
	{
		get
		{
			if (_eventWSSAuditLogTrimInformation_ss == null)
			{
				_eventWSSAuditLogTrimInformation_ss = new ULSEvent_ss(117141764u);
			}
			return _eventWSSAuditLogTrimInformation_ss;
		}
	}

	public static ULSEvent_ss eventWSSAuditLogTooBig_ss
	{
		get
		{
			if (_eventWSSAuditLogTooBig_ss == null)
			{
				_eventWSSAuditLogTooBig_ss = new ULSEvent_ss(117141765u);
			}
			return _eventWSSAuditLogTooBig_ss;
		}
	}

	public static ULSEvent_sss eventWSS_PasswordManagement_WillSoonChange
	{
		get
		{
			if (_eventWSS_PasswordManagement_WillSoonChange == null)
			{
				_eventWSS_PasswordManagement_WillSoonChange = new ULSEvent_sss(117141766u);
			}
			return _eventWSS_PasswordManagement_WillSoonChange;
		}
	}

	public static ULSEvent_ssss eventWSS_PasswordManagement_WillSoonExpire
	{
		get
		{
			if (_eventWSS_PasswordManagement_WillSoonExpire == null)
			{
				_eventWSS_PasswordManagement_WillSoonExpire = new ULSEvent_ssss(117141767u);
			}
			return _eventWSS_PasswordManagement_WillSoonExpire;
		}
	}

	public static ULSEvent_ss eventWSSAuditLogTrimmingCancelled_ss
	{
		get
		{
			if (_eventWSSAuditLogTrimmingCancelled_ss == null)
			{
				_eventWSSAuditLogTrimmingCancelled_ss = new ULSEvent_ss(117141768u);
			}
			return _eventWSSAuditLogTrimmingCancelled_ss;
		}
	}

	public static ULSEvent_s eventWSS_PasswordManagement_MissingSmtpServer
	{
		get
		{
			if (_eventWSS_PasswordManagement_MissingSmtpServer == null)
			{
				_eventWSS_PasswordManagement_MissingSmtpServer = new ULSEvent_s(117141769u);
			}
			return _eventWSS_PasswordManagement_MissingSmtpServer;
		}
	}

	public static ULSEvent_s eventWSS_SubmitFileMoveFailed_s
	{
		get
		{
			if (_eventWSS_SubmitFileMoveFailed_s == null)
			{
				_eventWSS_SubmitFileMoveFailed_s = new ULSEvent_s(117141770u);
			}
			return _eventWSS_SubmitFileMoveFailed_s;
		}
	}

	public static ULSEvent_s eventULS2152
	{
		get
		{
			if (_eventULS2152 == null)
			{
				_eventULS2152 = new ULSEvent_s(117141771u);
			}
			return _eventULS2152;
		}
	}

	public static ULSEvent_ss eventWSSFailedConnectedApplicationAddressRefreshJob
	{
		get
		{
			if (_eventWSSFailedConnectedApplicationAddressRefreshJob == null)
			{
				_eventWSSFailedConnectedApplicationAddressRefreshJob = new ULSEvent_ss(117141772u);
			}
			return _eventWSSFailedConnectedApplicationAddressRefreshJob;
		}
	}

	public static ULSEvent_ss eventWSS_ThrottlingStart
	{
		get
		{
			if (_eventWSS_ThrottlingStart == null)
			{
				_eventWSS_ThrottlingStart = new ULSEvent_ss(117141773u);
			}
			return _eventWSS_ThrottlingStart;
		}
	}

	public static ULSEvent_ss eventWSS_PerformanceCounterUpdateFailure
	{
		get
		{
			if (_eventWSS_PerformanceCounterUpdateFailure == null)
			{
				_eventWSS_PerformanceCounterUpdateFailure = new ULSEvent_ss(117141774u);
			}
			return _eventWSS_PerformanceCounterUpdateFailure;
		}
	}

	public static ULSEvent_ eventULS2155
	{
		get
		{
			if (_eventULS2155 == null)
			{
				_eventULS2155 = new ULSEvent_(117141775u);
			}
			return _eventULS2155;
		}
	}

	public static ULSEvent_s eventWSSFarmUpgradeLockReleaseFailed
	{
		get
		{
			if (_eventWSSFarmUpgradeLockReleaseFailed == null)
			{
				_eventWSSFarmUpgradeLockReleaseFailed = new ULSEvent_s(117141776u);
			}
			return _eventWSSFarmUpgradeLockReleaseFailed;
		}
	}

	public static ULSEvent_s eventWSSFarmUpgradeLockAcquireFailed
	{
		get
		{
			if (_eventWSSFarmUpgradeLockAcquireFailed == null)
			{
				_eventWSSFarmUpgradeLockAcquireFailed = new ULSEvent_s(117141777u);
			}
			return _eventWSSFarmUpgradeLockAcquireFailed;
		}
	}

	public static ULSEvent_s eventULS8055
	{
		get
		{
			if (_eventULS8055 == null)
			{
				_eventULS8055 = new ULSEvent_s(117141778u);
			}
			return _eventULS8055;
		}
	}

	public static ULSEvent_ss eventWSSAuditLogTrimmedWithoutRecord_ss
	{
		get
		{
			if (_eventWSSAuditLogTrimmedWithoutRecord_ss == null)
			{
				_eventWSSAuditLogTrimmedWithoutRecord_ss = new ULSEvent_ss(117141779u);
			}
			return _eventWSSAuditLogTrimmedWithoutRecord_ss;
		}
	}

	public static ULSEvent_sss eventWSSAuditLogTrimmedTooBig_sss
	{
		get
		{
			if (_eventWSSAuditLogTrimmedTooBig_sss == null)
			{
				_eventWSSAuditLogTrimmedTooBig_sss = new ULSEvent_sss(117141780u);
			}
			return _eventWSSAuditLogTrimmedTooBig_sss;
		}
	}

	public static ULSEvent_ssss eventWSS_PasswordManagement_HasExpired
	{
		get
		{
			if (_eventWSS_PasswordManagement_HasExpired == null)
			{
				_eventWSS_PasswordManagement_HasExpired = new ULSEvent_ssss(117141781u);
			}
			return _eventWSS_PasswordManagement_HasExpired;
		}
	}

	public static ULSEvent_sss eventAAMNotConfigured
	{
		get
		{
			if (_eventAAMNotConfigured == null)
			{
				_eventAAMNotConfigured = new ULSEvent_sss(117141782u);
			}
			return _eventAAMNotConfigured;
		}
	}

	public static ULSEvent_s eventWSS_ServerUnhealthy
	{
		get
		{
			if (_eventWSS_ServerUnhealthy == null)
			{
				_eventWSS_ServerUnhealthy = new ULSEvent_s(117141783u);
			}
			return _eventWSS_ServerUnhealthy;
		}
	}

	public static ULSEvent_ss eventWSS_DiskQuotaWarning
	{
		get
		{
			if (_eventWSS_DiskQuotaWarning == null)
			{
				_eventWSS_DiskQuotaWarning = new ULSEvent_ss(117141784u);
			}
			return _eventWSS_DiskQuotaWarning;
		}
	}

	public static ULSEvent_sss eventWSS_ThrottlingStop
	{
		get
		{
			if (_eventWSS_ThrottlingStop == null)
			{
				_eventWSS_ThrottlingStop = new ULSEvent_sss(117141785u);
			}
			return _eventWSS_ThrottlingStop;
		}
	}

	public static ULSEvent_ eventBSqmDispatcherStarted
	{
		get
		{
			if (_eventBSqmDispatcherStarted == null)
			{
				_eventBSqmDispatcherStarted = new ULSEvent_(117141786u);
			}
			return _eventBSqmDispatcherStarted;
		}
	}

	public static ULSEvent_sss eventWSSFarmBackupRestoreInformation
	{
		get
		{
			if (_eventWSSFarmBackupRestoreInformation == null)
			{
				_eventWSSFarmBackupRestoreInformation = new ULSEvent_sss(117141787u);
			}
			return _eventWSSFarmBackupRestoreInformation;
		}
	}

	public static ULSEvent_ssss eventWSSSiteCollectionBackupRestoreInformation
	{
		get
		{
			if (_eventWSSSiteCollectionBackupRestoreInformation == null)
			{
				_eventWSSSiteCollectionBackupRestoreInformation = new ULSEvent_ssss(117141788u);
			}
			return _eventWSSSiteCollectionBackupRestoreInformation;
		}
	}

	public static ULSEvent_s eventULS8066
	{
		get
		{
			if (_eventULS8066 == null)
			{
				_eventULS8066 = new ULSEvent_s(117141789u);
			}
			return _eventULS8066;
		}
	}

	public static ULSEvent_ss eventWSSUpgradeWorkItemFailed_ss
	{
		get
		{
			if (_eventWSSUpgradeWorkItemFailed_ss == null)
			{
				_eventWSSUpgradeWorkItemFailed_ss = new ULSEvent_ss(117141790u);
			}
			return _eventWSSUpgradeWorkItemFailed_ss;
		}
	}

	public static ULSEvent_ss eventWSSLocalAccountInFarmWarning
	{
		get
		{
			if (_eventWSSLocalAccountInFarmWarning == null)
			{
				_eventWSSLocalAccountInFarmWarning = new ULSEvent_ss(117141791u);
			}
			return _eventWSSLocalAccountInFarmWarning;
		}
	}

	public static ULSEvent_sss eventWSSAddedDelegatedAdmin
	{
		get
		{
			if (_eventWSSAddedDelegatedAdmin == null)
			{
				_eventWSSAddedDelegatedAdmin = new ULSEvent_sss(117141792u);
			}
			return _eventWSSAddedDelegatedAdmin;
		}
	}

	public static ULSEvent_s eventWSS_TopologyService_GetEndpoints_Error
	{
		get
		{
			if (_eventWSS_TopologyService_GetEndpoints_Error == null)
			{
				_eventWSS_TopologyService_GetEndpoints_Error = new ULSEvent_s(117141793u);
			}
			return _eventWSS_TopologyService_GetEndpoints_Error;
		}
	}

	public static ULSEvent_s eventWSS_TopologyService_EnumerateSharedServiceApplications_Error
	{
		get
		{
			if (_eventWSS_TopologyService_EnumerateSharedServiceApplications_Error == null)
			{
				_eventWSS_TopologyService_EnumerateSharedServiceApplications_Error = new ULSEvent_s(117141794u);
			}
			return _eventWSS_TopologyService_EnumerateSharedServiceApplications_Error;
		}
	}

	public static ULSEvent_s eventWSSUsageError_ss
	{
		get
		{
			if (_eventWSSUsageError_ss == null)
			{
				_eventWSSUsageError_ss = new ULSEvent_s(117141795u);
			}
			return _eventWSSUsageError_ss;
		}
	}

	public static ULSEvent_s eventWSSUsageWarning_ss
	{
		get
		{
			if (_eventWSSUsageWarning_ss == null)
			{
				_eventWSSUsageWarning_ss = new ULSEvent_s(117141796u);
			}
			return _eventWSSUsageWarning_ss;
		}
	}

	public static ULSEvent_s eventWSS_CertificateValidationPolicyRefreshFailure
	{
		get
		{
			if (_eventWSS_CertificateValidationPolicyRefreshFailure == null)
			{
				_eventWSS_CertificateValidationPolicyRefreshFailure = new ULSEvent_s(117141797u);
			}
			return _eventWSS_CertificateValidationPolicyRefreshFailure;
		}
	}

	public static ULSEvent_s eventSharedServices_NoOnlineServiceInstancesInLocalFarm
	{
		get
		{
			if (_eventSharedServices_NoOnlineServiceInstancesInLocalFarm == null)
			{
				_eventSharedServices_NoOnlineServiceInstancesInLocalFarm = new ULSEvent_s(117141798u);
			}
			return _eventSharedServices_NoOnlineServiceInstancesInLocalFarm;
		}
	}

	public static ULSEvent_ss eventSharedServices_NoOnlineServiceInstancesInRemoteFarm
	{
		get
		{
			if (_eventSharedServices_NoOnlineServiceInstancesInRemoteFarm == null)
			{
				_eventSharedServices_NoOnlineServiceInstancesInRemoteFarm = new ULSEvent_ss(117141799u);
			}
			return _eventSharedServices_NoOnlineServiceInstancesInRemoteFarm;
		}
	}

	public static ULSEvent_ss eventBdcMetadataException
	{
		get
		{
			if (_eventBdcMetadataException == null)
			{
				_eventBdcMetadataException = new ULSEvent_ss(117141800u);
			}
			return _eventBdcMetadataException;
		}
	}

	public static ULSEvent_sss eventBdcDatabaseAdapterConnectionException
	{
		get
		{
			if (_eventBdcDatabaseAdapterConnectionException == null)
			{
				_eventBdcDatabaseAdapterConnectionException = new ULSEvent_sss(117141801u);
			}
			return _eventBdcDatabaseAdapterConnectionException;
		}
	}

	public static ULSEvent_ssss eventBdcDatabaseAdapterExecutionException
	{
		get
		{
			if (_eventBdcDatabaseAdapterExecutionException == null)
			{
				_eventBdcDatabaseAdapterExecutionException = new ULSEvent_ssss(117141802u);
			}
			return _eventBdcDatabaseAdapterExecutionException;
		}
	}

	public static ULSEvent_ssss eventBdcWebServiceProxyGenerationException
	{
		get
		{
			if (_eventBdcWebServiceProxyGenerationException == null)
			{
				_eventBdcWebServiceProxyGenerationException = new ULSEvent_ssss(117141803u);
			}
			return _eventBdcWebServiceProxyGenerationException;
		}
	}

	public static ULSEvent_sssss eventBdcWebServiceAdapterExecutionException
	{
		get
		{
			if (_eventBdcWebServiceAdapterExecutionException == null)
			{
				_eventBdcWebServiceAdapterExecutionException = new ULSEvent_sssss(117141804u);
			}
			return _eventBdcWebServiceAdapterExecutionException;
		}
	}

	public static ULSEvent_sssss eventBdcWebServiceAdapterWebException
	{
		get
		{
			if (_eventBdcWebServiceAdapterWebException == null)
			{
				_eventBdcWebServiceAdapterWebException = new ULSEvent_sssss(117141805u);
			}
			return _eventBdcWebServiceAdapterWebException;
		}
	}

	public static ULSEvent_ss eventBdcServiceApplicationProxyUnexpectedException
	{
		get
		{
			if (_eventBdcServiceApplicationProxyUnexpectedException == null)
			{
				_eventBdcServiceApplicationProxyUnexpectedException = new ULSEvent_ss(117141806u);
			}
			return _eventBdcServiceApplicationProxyUnexpectedException;
		}
	}

	public static ULSEvent_ss eventBdcServiceSqlException
	{
		get
		{
			if (_eventBdcServiceSqlException == null)
			{
				_eventBdcServiceSqlException = new ULSEvent_ss(117141807u);
			}
			return _eventBdcServiceSqlException;
		}
	}

	public static ULSEvent_sss eventWSSAddedFarmAdmin
	{
		get
		{
			if (_eventWSSAddedFarmAdmin == null)
			{
				_eventWSSAddedFarmAdmin = new ULSEvent_sss(117141808u);
			}
			return _eventWSSAddedFarmAdmin;
		}
	}

	public static ULSEvent_ss eventWSS_OnProcessIdentityChangedEventFailure
	{
		get
		{
			if (_eventWSS_OnProcessIdentityChangedEventFailure == null)
			{
				_eventWSS_OnProcessIdentityChangedEventFailure = new ULSEvent_ss(117141809u);
			}
			return _eventWSS_OnProcessIdentityChangedEventFailure;
		}
	}

	public static ULSEvent_ss eventWSS_OnDependentProcessIdentityChangedEventFailure
	{
		get
		{
			if (_eventWSS_OnDependentProcessIdentityChangedEventFailure == null)
			{
				_eventWSS_OnDependentProcessIdentityChangedEventFailure = new ULSEvent_ss(117141810u);
			}
			return _eventWSS_OnDependentProcessIdentityChangedEventFailure;
		}
	}

	public static ULSEvent_ eventSharedServices_Claim_NoLocalSigningCertificate
	{
		get
		{
			if (_eventSharedServices_Claim_NoLocalSigningCertificate == null)
			{
				_eventSharedServices_Claim_NoLocalSigningCertificate = new ULSEvent_(117141811u);
			}
			return _eventSharedServices_Claim_NoLocalSigningCertificate;
		}
	}

	public static ULSEvent_s eventSharedServices_Claim_CantCreateSigningCredential
	{
		get
		{
			if (_eventSharedServices_Claim_CantCreateSigningCredential == null)
			{
				_eventSharedServices_Claim_CantCreateSigningCredential = new ULSEvent_s(117141812u);
			}
			return _eventSharedServices_Claim_CantCreateSigningCredential;
		}
	}

	public static ULSEvent_s eventSharedServices_Claim_CantEstablishEndPointForContext
	{
		get
		{
			if (_eventSharedServices_Claim_CantEstablishEndPointForContext == null)
			{
				_eventSharedServices_Claim_CantEstablishEndPointForContext = new ULSEvent_s(117141813u);
			}
			return _eventSharedServices_Claim_CantEstablishEndPointForContext;
		}
	}

	public static ULSEvent_s eventSharedServices_Claim_CantIssueSecurityToken
	{
		get
		{
			if (_eventSharedServices_Claim_CantIssueSecurityToken == null)
			{
				_eventSharedServices_Claim_CantIssueSecurityToken = new ULSEvent_s(117141814u);
			}
			return _eventSharedServices_Claim_CantIssueSecurityToken;
		}
	}

	public static ULSEvent_sss eventSharedServices_Claim_ClaimProviderError
	{
		get
		{
			if (_eventSharedServices_Claim_ClaimProviderError == null)
			{
				_eventSharedServices_Claim_ClaimProviderError = new ULSEvent_sss(117141815u);
			}
			return _eventSharedServices_Claim_ClaimProviderError;
		}
	}

	public static ULSEvent_s eventWSS_PasswordManagement_AdminServiceDown
	{
		get
		{
			if (_eventWSS_PasswordManagement_AdminServiceDown == null)
			{
				_eventWSS_PasswordManagement_AdminServiceDown = new ULSEvent_s(117141816u);
			}
			return _eventWSS_PasswordManagement_AdminServiceDown;
		}
	}

	public static ULSEvent_ss eventSharedServices_NoDefaultServiceEndpoint
	{
		get
		{
			if (_eventSharedServices_NoDefaultServiceEndpoint == null)
			{
				_eventSharedServices_NoDefaultServiceEndpoint = new ULSEvent_ss(117141817u);
			}
			return _eventSharedServices_NoDefaultServiceEndpoint;
		}
	}

	public static ULSEvent_ssss eventWSS_UsageProviderChange
	{
		get
		{
			if (_eventWSS_UsageProviderChange == null)
			{
				_eventWSS_UsageProviderChange = new ULSEvent_ssss(117141818u);
			}
			return _eventWSS_UsageProviderChange;
		}
	}

	public static ULSEvent_ssss eventWSS_CertificateValidationErrorsEncountered
	{
		get
		{
			if (_eventWSS_CertificateValidationErrorsEncountered == null)
			{
				_eventWSS_CertificateValidationErrorsEncountered = new ULSEvent_ssss(117141819u);
			}
			return _eventWSS_CertificateValidationErrorsEncountered;
		}
	}

	public static ULSEvent_ssisisiis eventSharedServices_RoundRobinServiceLoadBalancerFailureEvent
	{
		get
		{
			if (_eventSharedServices_RoundRobinServiceLoadBalancerFailureEvent == null)
			{
				_eventSharedServices_RoundRobinServiceLoadBalancerFailureEvent = new ULSEvent_ssisisiis(117141820u);
			}
			return _eventSharedServices_RoundRobinServiceLoadBalancerFailureEvent;
		}
	}

	public static ULSEvent_ss eventRequestManagement_PingValidationFailedLow
	{
		get
		{
			if (_eventRequestManagement_PingValidationFailedLow == null)
			{
				_eventRequestManagement_PingValidationFailedLow = new ULSEvent_ss(117141821u);
			}
			return _eventRequestManagement_PingValidationFailedLow;
		}
	}

	public static ULSEvent_ss eventRequestManagement_PingValidationFailedMedium
	{
		get
		{
			if (_eventRequestManagement_PingValidationFailedMedium == null)
			{
				_eventRequestManagement_PingValidationFailedMedium = new ULSEvent_ss(117141822u);
			}
			return _eventRequestManagement_PingValidationFailedMedium;
		}
	}

	public static ULSEvent_ss eventRequestManagement_PingValidationFailedHigh
	{
		get
		{
			if (_eventRequestManagement_PingValidationFailedHigh == null)
			{
				_eventRequestManagement_PingValidationFailedHigh = new ULSEvent_ss(117141823u);
			}
			return _eventRequestManagement_PingValidationFailedHigh;
		}
	}

	public static ULSEvent_sss eventRequestManagement_PingValidationPassed
	{
		get
		{
			if (_eventRequestManagement_PingValidationPassed == null)
			{
				_eventRequestManagement_PingValidationPassed = new ULSEvent_sss(117141824u);
			}
			return _eventRequestManagement_PingValidationPassed;
		}
	}

	public static ULSEvent_s eventWSS_UsageTableExceededMaxBytes
	{
		get
		{
			if (_eventWSS_UsageTableExceededMaxBytes == null)
			{
				_eventWSS_UsageTableExceededMaxBytes = new ULSEvent_s(117141825u);
			}
			return _eventWSS_UsageTableExceededMaxBytes;
		}
	}

	public static ULSEvent_ss eventWSS_ThrottlingSecondStage
	{
		get
		{
			if (_eventWSS_ThrottlingSecondStage == null)
			{
				_eventWSS_ThrottlingSecondStage = new ULSEvent_ss(117141826u);
			}
			return _eventWSS_ThrottlingSecondStage;
		}
	}

	public static ULSEvent_s eventWSS_CertificateValidationExceededThreshold
	{
		get
		{
			if (_eventWSS_CertificateValidationExceededThreshold == null)
			{
				_eventWSS_CertificateValidationExceededThreshold = new ULSEvent_s(117141827u);
			}
			return _eventWSS_CertificateValidationExceededThreshold;
		}
	}

	public static ULSEvent_ss eventWSSSqlServerFailoverDetected
	{
		get
		{
			if (_eventWSSSqlServerFailoverDetected == null)
			{
				_eventWSSSqlServerFailoverDetected = new ULSEvent_ss(117141828u);
			}
			return _eventWSSSqlServerFailoverDetected;
		}
	}

	public static ULSEvent_ss eventWSSSqlServerFailbackDetected
	{
		get
		{
			if (_eventWSSSqlServerFailbackDetected == null)
			{
				_eventWSSSqlServerFailbackDetected = new ULSEvent_ss(117141829u);
			}
			return _eventWSSSqlServerFailbackDetected;
		}
	}

	public static ULSEvent_s eventWSS_AuditSiteCollectionAdminAdded
	{
		get
		{
			if (_eventWSS_AuditSiteCollectionAdminAdded == null)
			{
				_eventWSS_AuditSiteCollectionAdminAdded = new ULSEvent_s(117141830u);
			}
			return _eventWSS_AuditSiteCollectionAdminAdded;
		}
	}

	public static ULSEvent_s eventWSS_AuditSiteCollectionAdminRemoved
	{
		get
		{
			if (_eventWSS_AuditSiteCollectionAdminRemoved == null)
			{
				_eventWSS_AuditSiteCollectionAdminRemoved = new ULSEvent_s(117141831u);
			}
			return _eventWSS_AuditSiteCollectionAdminRemoved;
		}
	}

	public static ULSEvent_s eventWSS_AuditSiteCollectionCreated
	{
		get
		{
			if (_eventWSS_AuditSiteCollectionCreated == null)
			{
				_eventWSS_AuditSiteCollectionCreated = new ULSEvent_s(117141832u);
			}
			return _eventWSS_AuditSiteCollectionCreated;
		}
	}

	public static ULSEvent_s eventWSS_AuditSiteCollectionAdminChangeRequested
	{
		get
		{
			if (_eventWSS_AuditSiteCollectionAdminChangeRequested == null)
			{
				_eventWSS_AuditSiteCollectionAdminChangeRequested = new ULSEvent_s(117141833u);
			}
			return _eventWSS_AuditSiteCollectionAdminChangeRequested;
		}
	}

	public static ULSEvent_s eventWSS_AuditSiteCollectionCreationRequested
	{
		get
		{
			if (_eventWSS_AuditSiteCollectionCreationRequested == null)
			{
				_eventWSS_AuditSiteCollectionCreationRequested = new ULSEvent_s(117141834u);
			}
			return _eventWSS_AuditSiteCollectionCreationRequested;
		}
	}

	public static ULSEvent_s eventWSS_FailedToLoadAssemblyWithDifferentGrantSet
	{
		get
		{
			if (_eventWSS_FailedToLoadAssemblyWithDifferentGrantSet == null)
			{
				_eventWSS_FailedToLoadAssemblyWithDifferentGrantSet = new ULSEvent_s(117141835u);
			}
			return _eventWSS_FailedToLoadAssemblyWithDifferentGrantSet;
		}
	}

	public static ULSEvent_ss eventWSS_AntivirusFailure
	{
		get
		{
			if (_eventWSS_AntivirusFailure == null)
			{
				_eventWSS_AntivirusFailure = new ULSEvent_ss(117141836u);
			}
			return _eventWSS_AntivirusFailure;
		}
	}

	public static ULSEvent_ssss eventWSS_LicenseRenewalTimerJobExecutionFailed
	{
		get
		{
			if (_eventWSS_LicenseRenewalTimerJobExecutionFailed == null)
			{
				_eventWSS_LicenseRenewalTimerJobExecutionFailed = new ULSEvent_ssss(117141837u);
			}
			return _eventWSS_LicenseRenewalTimerJobExecutionFailed;
		}
	}

	public static ULSEvent_sss eventWSS_AppStateSyncTimerJobExecutionFailed
	{
		get
		{
			if (_eventWSS_AppStateSyncTimerJobExecutionFailed == null)
			{
				_eventWSS_AppStateSyncTimerJobExecutionFailed = new ULSEvent_sss(117141838u);
			}
			return _eventWSS_AppStateSyncTimerJobExecutionFailed;
		}
	}

	public static ULSEvent_sss eventWSS_FastRevocationTimerJobExecutionFailed
	{
		get
		{
			if (_eventWSS_FastRevocationTimerJobExecutionFailed == null)
			{
				_eventWSS_FastRevocationTimerJobExecutionFailed = new ULSEvent_sss(117141839u);
			}
			return _eventWSS_FastRevocationTimerJobExecutionFailed;
		}
	}

	public static ULSEvent_sss eventWSS_InternalAppStateSyncTimerJobExecutionFailed
	{
		get
		{
			if (_eventWSS_InternalAppStateSyncTimerJobExecutionFailed == null)
			{
				_eventWSS_InternalAppStateSyncTimerJobExecutionFailed = new ULSEvent_sss(117141840u);
			}
			return _eventWSS_InternalAppStateSyncTimerJobExecutionFailed;
		}
	}

	public static ULSEvent_s eventWSS_DistributedCacheHostIsDown
	{
		get
		{
			if (_eventWSS_DistributedCacheHostIsDown == null)
			{
				_eventWSS_DistributedCacheHostIsDown = new ULSEvent_s(117141841u);
			}
			return _eventWSS_DistributedCacheHostIsDown;
		}
	}

	public static ULSEvent_s eventWSS_DistributedCacheItemsEviction
	{
		get
		{
			if (_eventWSS_DistributedCacheItemsEviction == null)
			{
				_eventWSS_DistributedCacheItemsEviction = new ULSEvent_s(117141842u);
			}
			return _eventWSS_DistributedCacheItemsEviction;
		}
	}

	public static ULSEvent_s eventWSS_DistributedCacheItemsWillSoonEvict
	{
		get
		{
			if (_eventWSS_DistributedCacheItemsWillSoonEvict == null)
			{
				_eventWSS_DistributedCacheItemsWillSoonEvict = new ULSEvent_s(117141843u);
			}
			return _eventWSS_DistributedCacheItemsWillSoonEvict;
		}
	}

	public static ULSEvent_sss eventAppLifecycle_SecretRollFailed
	{
		get
		{
			if (_eventAppLifecycle_SecretRollFailed == null)
			{
				_eventAppLifecycle_SecretRollFailed = new ULSEvent_sss(117141844u);
			}
			return _eventAppLifecycle_SecretRollFailed;
		}
	}

	public static ULSEvent_s eventWSS_ContextTokenRequestFailed
	{
		get
		{
			if (_eventWSS_ContextTokenRequestFailed == null)
			{
				_eventWSS_ContextTokenRequestFailed = new ULSEvent_s(117141845u);
			}
			return _eventWSS_ContextTokenRequestFailed;
		}
	}

	public static ULSEvent_ss eventSPSQLLatencyProvider_Failures
	{
		get
		{
			if (_eventSPSQLLatencyProvider_Failures == null)
			{
				_eventSPSQLLatencyProvider_Failures = new ULSEvent_ss(117141846u);
			}
			return _eventSPSQLLatencyProvider_Failures;
		}
	}

	public static ULSEvent_ss eventSPSQLLatencyProvider_Latency
	{
		get
		{
			if (_eventSPSQLLatencyProvider_Latency == null)
			{
				_eventSPSQLLatencyProvider_Latency = new ULSEvent_ss(117141847u);
			}
			return _eventSPSQLLatencyProvider_Latency;
		}
	}

	public static ULSEvent_s eventWSSSiteCreationResult
	{
		get
		{
			if (_eventWSSSiteCreationResult == null)
			{
				_eventWSSSiteCreationResult = new ULSEvent_s(117141848u);
			}
			return _eventWSSSiteCreationResult;
		}
	}

	public static ULSEvent_ eventWSS_WnsNotificationFailure
	{
		get
		{
			if (_eventWSS_WnsNotificationFailure == null)
			{
				_eventWSS_WnsNotificationFailure = new ULSEvent_(117141849u);
			}
			return _eventWSS_WnsNotificationFailure;
		}
	}

	public static ULSEvent_sss eventWSS_ScanFailureOnFile
	{
		get
		{
			if (_eventWSS_ScanFailureOnFile == null)
			{
				_eventWSS_ScanFailureOnFile = new ULSEvent_sss(117141850u);
			}
			return _eventWSS_ScanFailureOnFile;
		}
	}

	public static ULSEvent_s eventAuthentication_TokenRefreshFailed_EventId_8347
	{
		get
		{
			if (_eventAuthentication_TokenRefreshFailed_EventId_8347 == null)
			{
				_eventAuthentication_TokenRefreshFailed_EventId_8347 = new ULSEvent_s(117141851u);
			}
			return _eventAuthentication_TokenRefreshFailed_EventId_8347;
		}
	}

	public static ULSEvent_sis eventSiteVersionUpgradedWithErrors
	{
		get
		{
			if (_eventSiteVersionUpgradedWithErrors == null)
			{
				_eventSiteVersionUpgradedWithErrors = new ULSEvent_sis(117141852u);
			}
			return _eventSiteVersionUpgradedWithErrors;
		}
	}

	public static ULSEvent_sis eventSiteVersionUpgradedWithSuccess
	{
		get
		{
			if (_eventSiteVersionUpgradedWithSuccess == null)
			{
				_eventSiteVersionUpgradedWithSuccess = new ULSEvent_sis(117141853u);
			}
			return _eventSiteVersionUpgradedWithSuccess;
		}
	}

	public static ULSEvent_ss eventAuthentication_CookieSignatureValidationFailed
	{
		get
		{
			if (_eventAuthentication_CookieSignatureValidationFailed == null)
			{
				_eventAuthentication_CookieSignatureValidationFailed = new ULSEvent_ss(117141854u);
			}
			return _eventAuthentication_CookieSignatureValidationFailed;
		}
	}

	public static ULSEvent_s eventAuthentication_FederatedDirectoryOperationFailed
	{
		get
		{
			if (_eventAuthentication_FederatedDirectoryOperationFailed == null)
			{
				_eventAuthentication_FederatedDirectoryOperationFailed = new ULSEvent_s(117141855u);
			}
			return _eventAuthentication_FederatedDirectoryOperationFailed;
		}
	}

	public static ULSEvent_s eventAuthorization_DynamicClaimsCheckTimeout
	{
		get
		{
			if (_eventAuthorization_DynamicClaimsCheckTimeout == null)
			{
				_eventAuthorization_DynamicClaimsCheckTimeout = new ULSEvent_s(117141856u);
			}
			return _eventAuthorization_DynamicClaimsCheckTimeout;
		}
	}

	public static ULSEvent_s eventAuthorization_DynamicClaimsCheckFailure
	{
		get
		{
			if (_eventAuthorization_DynamicClaimsCheckFailure == null)
			{
				_eventAuthorization_DynamicClaimsCheckFailure = new ULSEvent_s(117141857u);
			}
			return _eventAuthorization_DynamicClaimsCheckFailure;
		}
	}

	public static ULSEvent_s eventAuthorization_ClaimMapCacheInitFailure
	{
		get
		{
			if (_eventAuthorization_ClaimMapCacheInitFailure == null)
			{
				_eventAuthorization_ClaimMapCacheInitFailure = new ULSEvent_s(117141858u);
			}
			return _eventAuthorization_ClaimMapCacheInitFailure;
		}
	}

	public static ULSEvent_ssx eventAuthorization_DynamicClaimsInitFailure
	{
		get
		{
			if (_eventAuthorization_DynamicClaimsInitFailure == null)
			{
				_eventAuthorization_DynamicClaimsInitFailure = new ULSEvent_ssx(117141859u);
			}
			return _eventAuthorization_DynamicClaimsInitFailure;
		}
	}

	public static ULSEvent_ssxsis eventProcessBoot
	{
		get
		{
			if (_eventProcessBoot == null)
			{
				_eventProcessBoot = new ULSEvent_ssxsis(117141860u);
			}
			return _eventProcessBoot;
		}
	}

	public static ULSEvent_DD eventCPUSpike
	{
		get
		{
			if (_eventCPUSpike == null)
			{
				_eventCPUSpike = new ULSEvent_DD(117141861u);
			}
			return _eventCPUSpike;
		}
	}

	public static ULSEvent_s eventAuth_Assert
	{
		get
		{
			if (_eventAuth_Assert == null)
			{
				_eventAuth_Assert = new ULSEvent_s(117141862u);
			}
			return _eventAuth_Assert;
		}
	}

	public static ULSEvent_s eventAuthentication_SecurityTokenServiceTimedOut
	{
		get
		{
			if (_eventAuthentication_SecurityTokenServiceTimedOut == null)
			{
				_eventAuthentication_SecurityTokenServiceTimedOut = new ULSEvent_s(117141863u);
			}
			return _eventAuthentication_SecurityTokenServiceTimedOut;
		}
	}

	public static ULSEvent_ss eventWSS_ScanAllZeroFile
	{
		get
		{
			if (_eventWSS_ScanAllZeroFile == null)
			{
				_eventWSS_ScanAllZeroFile = new ULSEvent_ss(117141864u);
			}
			return _eventWSS_ScanAllZeroFile;
		}
	}

	public static ULSEvent_sxs eventSPFarmUpdate
	{
		get
		{
			if (_eventSPFarmUpdate == null)
			{
				_eventSPFarmUpdate = new ULSEvent_sxs(117141865u);
			}
			return _eventSPFarmUpdate;
		}
	}

	public static ULSEvent_sxs eventSPConfigurationDatabaseUpdate
	{
		get
		{
			if (_eventSPConfigurationDatabaseUpdate == null)
			{
				_eventSPConfigurationDatabaseUpdate = new ULSEvent_sxs(117141866u);
			}
			return _eventSPConfigurationDatabaseUpdate;
		}
	}

	public static ULSEvent_sxs eventSPWebApplicationUpdate
	{
		get
		{
			if (_eventSPWebApplicationUpdate == null)
			{
				_eventSPWebApplicationUpdate = new ULSEvent_sxs(117141867u);
			}
			return _eventSPWebApplicationUpdate;
		}
	}

	public static ULSEvent_sxs eventSPContentDatabaseUpdate
	{
		get
		{
			if (_eventSPContentDatabaseUpdate == null)
			{
				_eventSPContentDatabaseUpdate = new ULSEvent_sxs(117141868u);
			}
			return _eventSPContentDatabaseUpdate;
		}
	}

	public static ULSEvent_s eventABSBlobContainerMismatch
	{
		get
		{
			if (_eventABSBlobContainerMismatch == null)
			{
				_eventABSBlobContainerMismatch = new ULSEvent_s(117141869u);
			}
			return _eventABSBlobContainerMismatch;
		}
	}

	public static ULSEvent_sss eventWSSAzureLoginFailed
	{
		get
		{
			if (_eventWSSAzureLoginFailed == null)
			{
				_eventWSSAzureLoginFailed = new ULSEvent_sss(117141870u);
			}
			return _eventWSSAzureLoginFailed;
		}
	}

	public static ULSEvent_s eventAlwaysOnFeatureOff
	{
		get
		{
			if (_eventAlwaysOnFeatureOff == null)
			{
				_eventAlwaysOnFeatureOff = new ULSEvent_s(117141871u);
			}
			return _eventAlwaysOnFeatureOff;
		}
	}

	public static ULSEvent_s eventAlwaysOffFeatureOn
	{
		get
		{
			if (_eventAlwaysOffFeatureOn == null)
			{
				_eventAlwaysOffFeatureOn = new ULSEvent_s(117141872u);
			}
			return _eventAlwaysOffFeatureOn;
		}
	}

	public static ULSEvent_s eventBlockSyncClient_NullObject
	{
		get
		{
			if (_eventBlockSyncClient_NullObject == null)
			{
				_eventBlockSyncClient_NullObject = new ULSEvent_s(117141873u);
			}
			return _eventBlockSyncClient_NullObject;
		}
	}

	public static ULSEvent_s eventBlockSyncClient_NoDomainGuid
	{
		get
		{
			if (_eventBlockSyncClient_NoDomainGuid == null)
			{
				_eventBlockSyncClient_NoDomainGuid = new ULSEvent_s(117141874u);
			}
			return _eventBlockSyncClient_NoDomainGuid;
		}
	}

	public static ULSEvent_sxss eventGCFullApproaching
	{
		get
		{
			if (_eventGCFullApproaching == null)
			{
				_eventGCFullApproaching = new ULSEvent_sxss(117141875u);
			}
			return _eventGCFullApproaching;
		}
	}

	public static ULSEvent_sxsss eventGCFullPrepCompleted
	{
		get
		{
			if (_eventGCFullPrepCompleted == null)
			{
				_eventGCFullPrepCompleted = new ULSEvent_sxsss(117141876u);
			}
			return _eventGCFullPrepCompleted;
		}
	}

	public static ULSEvent_sxss eventGCFullStarting
	{
		get
		{
			if (_eventGCFullStarting == null)
			{
				_eventGCFullStarting = new ULSEvent_sxss(117141877u);
			}
			return _eventGCFullStarting;
		}
	}

	public static ULSEvent_sxssss eventGCFullCompleted
	{
		get
		{
			if (_eventGCFullCompleted == null)
			{
				_eventGCFullCompleted = new ULSEvent_sxssss(117141878u);
			}
			return _eventGCFullCompleted;
		}
	}

	public static ULSEvent_sxss eventGCFullTriggeredPrematurely
	{
		get
		{
			if (_eventGCFullTriggeredPrematurely == null)
			{
				_eventGCFullTriggeredPrematurely = new ULSEvent_sxss(117141879u);
			}
			return _eventGCFullTriggeredPrematurely;
		}
	}

	public static ULSEvent_s eventWSS_Irm_IpcClient_HrInitTemplateList_RmsConnectionInfo
	{
		get
		{
			if (_eventWSS_Irm_IpcClient_HrInitTemplateList_RmsConnectionInfo == null)
			{
				_eventWSS_Irm_IpcClient_HrInitTemplateList_RmsConnectionInfo = new ULSEvent_s(117141880u);
			}
			return _eventWSS_Irm_IpcClient_HrInitTemplateList_RmsConnectionInfo;
		}
	}

	public static ULSEvent_ eventWSS_Irm_IpcClient_HrInitTemplateList_SetCertificateContext
	{
		get
		{
			if (_eventWSS_Irm_IpcClient_HrInitTemplateList_SetCertificateContext == null)
			{
				_eventWSS_Irm_IpcClient_HrInitTemplateList_SetCertificateContext = new ULSEvent_(117141881u);
			}
			return _eventWSS_Irm_IpcClient_HrInitTemplateList_SetCertificateContext;
		}
	}

	public static ULSEvent_x eventWSS_Irm_IpcClient_HrInitTemplateList_GetTemplateList_Online
	{
		get
		{
			if (_eventWSS_Irm_IpcClient_HrInitTemplateList_GetTemplateList_Online == null)
			{
				_eventWSS_Irm_IpcClient_HrInitTemplateList_GetTemplateList_Online = new ULSEvent_x(117141882u);
			}
			return _eventWSS_Irm_IpcClient_HrInitTemplateList_GetTemplateList_Online;
		}
	}

	public static ULSEvent_x eventWSS_Irm_IpcClient_HrInitTemplateList_Stop
	{
		get
		{
			if (_eventWSS_Irm_IpcClient_HrInitTemplateList_Stop == null)
			{
				_eventWSS_Irm_IpcClient_HrInitTemplateList_Stop = new ULSEvent_x(117141883u);
			}
			return _eventWSS_Irm_IpcClient_HrInitTemplateList_Stop;
		}
	}

	public static ULSEvent_sssx eventWSS_Irm_Client_HrInitSignedIL_IpcCreateLicenseFromTemplateID
	{
		get
		{
			if (_eventWSS_Irm_Client_HrInitSignedIL_IpcCreateLicenseFromTemplateID == null)
			{
				_eventWSS_Irm_Client_HrInitSignedIL_IpcCreateLicenseFromTemplateID = new ULSEvent_sssx(117141884u);
			}
			return _eventWSS_Irm_Client_HrInitSignedIL_IpcCreateLicenseFromTemplateID;
		}
	}

	public static ULSEvent_s eventSPFD_AADError
	{
		get
		{
			if (_eventSPFD_AADError == null)
			{
				_eventSPFD_AADError = new ULSEvent_s(117141885u);
			}
			return _eventSPFD_AADError;
		}
	}

	public static ULSEvent_s eventSPFD_AADAuthorizationError
	{
		get
		{
			if (_eventSPFD_AADAuthorizationError == null)
			{
				_eventSPFD_AADAuthorizationError = new ULSEvent_s(117141886u);
			}
			return _eventSPFD_AADAuthorizationError;
		}
	}

	public static ULSEvent_s eventSPFD_AADAuthenticationError
	{
		get
		{
			if (_eventSPFD_AADAuthenticationError == null)
			{
				_eventSPFD_AADAuthenticationError = new ULSEvent_s(117141887u);
			}
			return _eventSPFD_AADAuthenticationError;
		}
	}

	public static ULSEvent_s eventSPFD_FDError
	{
		get
		{
			if (_eventSPFD_FDError == null)
			{
				_eventSPFD_FDError = new ULSEvent_s(117141888u);
			}
			return _eventSPFD_FDError;
		}
	}

	public static ULSEvent_s eventSPFD_Timeout_ReadApi
	{
		get
		{
			if (_eventSPFD_Timeout_ReadApi == null)
			{
				_eventSPFD_Timeout_ReadApi = new ULSEvent_s(117141889u);
			}
			return _eventSPFD_Timeout_ReadApi;
		}
	}

	public static ULSEvent_s eventSPFD_Throttled_ReadApi
	{
		get
		{
			if (_eventSPFD_Throttled_ReadApi == null)
			{
				_eventSPFD_Throttled_ReadApi = new ULSEvent_s(117141890u);
			}
			return _eventSPFD_Throttled_ReadApi;
		}
	}

	public static ULSEvent_s eventSPFD_Timeout_LinkCheck
	{
		get
		{
			if (_eventSPFD_Timeout_LinkCheck == null)
			{
				_eventSPFD_Timeout_LinkCheck = new ULSEvent_s(117141891u);
			}
			return _eventSPFD_Timeout_LinkCheck;
		}
	}

	public static ULSEvent_s eventSPFD_Throttled_LinkCheck
	{
		get
		{
			if (_eventSPFD_Throttled_LinkCheck == null)
			{
				_eventSPFD_Throttled_LinkCheck = new ULSEvent_s(117141892u);
			}
			return _eventSPFD_Throttled_LinkCheck;
		}
	}

	public static ULSEvent_ssss eventWSS_SpUxGetPolicyTipError
	{
		get
		{
			if (_eventWSS_SpUxGetPolicyTipError == null)
			{
				_eventWSS_SpUxGetPolicyTipError = new ULSEvent_ssss(117141893u);
			}
			return _eventWSS_SpUxGetPolicyTipError;
		}
	}

	public static ULSEvent_ssss eventWSS_SpUxOverridePolicyTipError
	{
		get
		{
			if (_eventWSS_SpUxOverridePolicyTipError == null)
			{
				_eventWSS_SpUxOverridePolicyTipError = new ULSEvent_ssss(117141894u);
			}
			return _eventWSS_SpUxOverridePolicyTipError;
		}
	}

	public static ULSEvent_x eventWSS_Irm_HrGetRmsTemplates_GetSubscriptionCertServerUrl
	{
		get
		{
			if (_eventWSS_Irm_HrGetRmsTemplates_GetSubscriptionCertServerUrl == null)
			{
				_eventWSS_Irm_HrGetRmsTemplates_GetSubscriptionCertServerUrl = new ULSEvent_x(117141895u);
			}
			return _eventWSS_Irm_HrGetRmsTemplates_GetSubscriptionCertServerUrl;
		}
	}

	public static ULSEvent_ eventWSS_Irm_HrGetRmsTemplates_SubscriptionCertServerUrlEmpty
	{
		get
		{
			if (_eventWSS_Irm_HrGetRmsTemplates_SubscriptionCertServerUrlEmpty == null)
			{
				_eventWSS_Irm_HrGetRmsTemplates_SubscriptionCertServerUrlEmpty = new ULSEvent_(117141896u);
			}
			return _eventWSS_Irm_HrGetRmsTemplates_SubscriptionCertServerUrlEmpty;
		}
	}

	public static ULSEvent_s eventWSS_Irm_HrGetRmsTemplates_EnsureClientForSubscription
	{
		get
		{
			if (_eventWSS_Irm_HrGetRmsTemplates_EnsureClientForSubscription == null)
			{
				_eventWSS_Irm_HrGetRmsTemplates_EnsureClientForSubscription = new ULSEvent_s(117141897u);
			}
			return _eventWSS_Irm_HrGetRmsTemplates_EnsureClientForSubscription;
		}
	}

	public static ULSEvent_x eventWSS_Irm_HrGetRmsTemplates_GetIrmIpcClientFailed
	{
		get
		{
			if (_eventWSS_Irm_HrGetRmsTemplates_GetIrmIpcClientFailed == null)
			{
				_eventWSS_Irm_HrGetRmsTemplates_GetIrmIpcClientFailed = new ULSEvent_x(117141898u);
			}
			return _eventWSS_Irm_HrGetRmsTemplates_GetIrmIpcClientFailed;
		}
	}

	public static ULSEvent_x eventWSS_Irm_HrGetRmsTemplates_InitTemplateListFailed
	{
		get
		{
			if (_eventWSS_Irm_HrGetRmsTemplates_InitTemplateListFailed == null)
			{
				_eventWSS_Irm_HrGetRmsTemplates_InitTemplateListFailed = new ULSEvent_x(117141899u);
			}
			return _eventWSS_Irm_HrGetRmsTemplates_InitTemplateListFailed;
		}
	}

	public static ULSEvent_ eventWSS_Irm_HrGetRmsTemplates_RmsTemplateListEmpty
	{
		get
		{
			if (_eventWSS_Irm_HrGetRmsTemplates_RmsTemplateListEmpty == null)
			{
				_eventWSS_Irm_HrGetRmsTemplates_RmsTemplateListEmpty = new ULSEvent_(117141900u);
			}
			return _eventWSS_Irm_HrGetRmsTemplates_RmsTemplateListEmpty;
		}
	}

	public static ULSEvent_ss eventWSS_DistributedCacheCustomProviderError
	{
		get
		{
			if (_eventWSS_DistributedCacheCustomProviderError == null)
			{
				_eventWSS_DistributedCacheCustomProviderError = new ULSEvent_ss(117141901u);
			}
			return _eventWSS_DistributedCacheCustomProviderError;
		}
	}

	public static ULSEvent_s eventWSS_WNS_Send_Notification_Failed
	{
		get
		{
			if (_eventWSS_WNS_Send_Notification_Failed == null)
			{
				_eventWSS_WNS_Send_Notification_Failed = new ULSEvent_s(117141902u);
			}
			return _eventWSS_WNS_Send_Notification_Failed;
		}
	}

	public static ULSEvent_sss eventWSS_AsyncFeatureActivationFailure
	{
		get
		{
			if (_eventWSS_AsyncFeatureActivationFailure == null)
			{
				_eventWSS_AsyncFeatureActivationFailure = new ULSEvent_sss(117141903u);
			}
			return _eventWSS_AsyncFeatureActivationFailure;
		}
	}

	public static ULSEvent_s eventKillSwitch_Error
	{
		get
		{
			if (_eventKillSwitch_Error == null)
			{
				_eventKillSwitch_Error = new ULSEvent_s(117141904u);
			}
			return _eventKillSwitch_Error;
		}
	}

	public static ULSEvent_s eventKillSwitch_Info
	{
		get
		{
			if (_eventKillSwitch_Info == null)
			{
				_eventKillSwitch_Info = new ULSEvent_s(117141905u);
			}
			return _eventKillSwitch_Info;
		}
	}

	public static ULSEvent_sss eventWSS_EndOfSupportNotification
	{
		get
		{
			if (_eventWSS_EndOfSupportNotification == null)
			{
				_eventWSS_EndOfSupportNotification = new ULSEvent_sss(117141906u);
			}
			return _eventWSS_EndOfSupportNotification;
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

	public static ULSEvent_sxss eventULSInvalidUsageLogDirectory
	{
		get
		{
			if (_eventULSInvalidUsageLogDirectory == null)
			{
				_eventULSInvalidUsageLogDirectory = new ULSEvent_sxss(71729158u);
			}
			return _eventULSInvalidUsageLogDirectory;
		}
	}

	public static ULSEvent_ eventULSUsageRetentionLimitReached
	{
		get
		{
			if (_eventULSUsageRetentionLimitReached == null)
			{
				_eventULSUsageRetentionLimitReached = new ULSEvent_(71729159u);
			}
			return _eventULSUsageRetentionLimitReached;
		}
	}

	public static ULSEvent_I eventULSNotEnoughStorageForLogDirectory
	{
		get
		{
			if (_eventULSNotEnoughStorageForLogDirectory == null)
			{
				_eventULSNotEnoughStorageForLogDirectory = new ULSEvent_I(71729160u);
			}
			return _eventULSNotEnoughStorageForLogDirectory;
		}
	}

	public static ULSEvent_ eventULSTraceServiceStarted
	{
		get
		{
			if (_eventULSTraceServiceStarted == null)
			{
				_eventULSTraceServiceStarted = new ULSEvent_(71729161u);
			}
			return _eventULSTraceServiceStarted;
		}
	}

	public static ULSEvent_ eventULSTraceServiceStopped
	{
		get
		{
			if (_eventULSTraceServiceStopped == null)
			{
				_eventULSTraceServiceStopped = new ULSEvent_(71729162u);
			}
			return _eventULSTraceServiceStopped;
		}
	}

	public static ULSEvent_sxs eventULSFailedToCreateTraceLog
	{
		get
		{
			if (_eventULSFailedToCreateTraceLog == null)
			{
				_eventULSFailedToCreateTraceLog = new ULSEvent_sxs(71729163u);
			}
			return _eventULSFailedToCreateTraceLog;
		}
	}

	public static ULSEvent_sxs eventULSFailedToCreateUsageLog
	{
		get
		{
			if (_eventULSFailedToCreateUsageLog == null)
			{
				_eventULSFailedToCreateUsageLog = new ULSEvent_sxs(71729164u);
			}
			return _eventULSFailedToCreateUsageLog;
		}
	}

	public static ULSEvent_i eventULSNotEnoughFreeSpace
	{
		get
		{
			if (_eventULSNotEnoughFreeSpace == null)
			{
				_eventULSNotEnoughFreeSpace = new ULSEvent_i(71729165u);
			}
			return _eventULSNotEnoughFreeSpace;
		}
	}

	public static ULSEvent_ eventULSTraceServiceResumed
	{
		get
		{
			if (_eventULSTraceServiceResumed == null)
			{
				_eventULSTraceServiceResumed = new ULSEvent_(71729166u);
			}
			return _eventULSTraceServiceResumed;
		}
	}

	public static ULSEvent_xs eventULSUnableToStopUsageLogging
	{
		get
		{
			if (_eventULSUnableToStopUsageLogging == null)
			{
				_eventULSUnableToStopUsageLogging = new ULSEvent_xs(71729167u);
			}
			return _eventULSUnableToStopUsageLogging;
		}
	}

	public static ULSEvent_xs eventULSUnableToStopLogging
	{
		get
		{
			if (_eventULSUnableToStopLogging == null)
			{
				_eventULSUnableToStopLogging = new ULSEvent_xs(71729168u);
			}
			return _eventULSUnableToStopLogging;
		}
	}

	public static ULSEvent_ eventULSUsageLogResumed
	{
		get
		{
			if (_eventULSUsageLogResumed == null)
			{
				_eventULSUsageLogResumed = new ULSEvent_(71729169u);
			}
			return _eventULSUsageLogResumed;
		}
	}

	public static ULSEvent_i eventULSTraceLogReachingMaxStorage
	{
		get
		{
			if (_eventULSTraceLogReachingMaxStorage == null)
			{
				_eventULSTraceLogReachingMaxStorage = new ULSEvent_i(71729170u);
			}
			return _eventULSTraceLogReachingMaxStorage;
		}
	}

	public static ULSEvent_i eventULSUsageLogReachingMaxStorage
	{
		get
		{
			if (_eventULSUsageLogReachingMaxStorage == null)
			{
				_eventULSUsageLogReachingMaxStorage = new ULSEvent_i(71729171u);
			}
			return _eventULSUsageLogReachingMaxStorage;
		}
	}

	public static ULSEvent_ eventULSTraceRetentionLimitReached
	{
		get
		{
			if (_eventULSTraceRetentionLimitReached == null)
			{
				_eventULSTraceRetentionLimitReached = new ULSEvent_(71729172u);
			}
			return _eventULSTraceRetentionLimitReached;
		}
	}

	protected ULSEvent(uint value)
		: base(value)
	{
	}
}
