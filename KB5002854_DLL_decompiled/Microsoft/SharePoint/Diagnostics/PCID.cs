namespace Microsoft.SharePoint.Diagnostics;

internal sealed class PCID : PCIDBase
{
	private static PCID _MssGathererStatusSuccess;

	private static PCID _MssGathererStatusSuccessPerSec;

	private static PCID _MssGathererStatusError;

	private static PCID _MssGathererStatusErrorPerSec;

	private static PCID _MssGathererTransactionsProcessed;

	private static PCID _MssGathererTransactionsProcessedPerSec;

	private static PCID _MssGathererDeletes;

	private static PCID _MssGathererNotModified;

	private static PCID _MssGathererSecurityOnly;

	private static PCID _MssGathererSecurityOnlyError;

	private static PCID _MssGathererDocumentsNoIndex;

	private static PCID _MssGathererInProgress;

	private static PCID _MssGathererDelayed;

	private static PCID _MssGathererQueueLength;

	private static PCID _MssGathererCompleteTransactions;

	private static PCID _MssGathererTransactionsStarted;

	private static PCID _MssGathererTransactionsBeingFiltered;

	private static PCID _MssGathererInLockedQueue;

	private static PCID _MssGathererChangesAddModify;

	private static PCID _MssGathererChangesDelete;

	private static PCID _MssGathererChangesMoveRename;

	private static PCID _MssGathererChangesSecurityOnly;

	private static PCID _MssGathererCrawlsInProgress;

	private static PCID _MssGathererIncrementalCrawls;

	private static PCID _MssGathererPaused;

	private static PCID _MssGathererRecoveryInProgress;

	private static PCID _MssGathererLocked;

	private static PCID _MssGathererMasterFlag;

	private static PCID _MssGathererRetries;

	private static PCID _MssGathererRetriesPerSec;

	private static PCID _MssGathererLinksIncoming;

	private static PCID _MssGathererLinksProcessed2;

	private static PCID _MssGathererLinksDiscovered;

	private static PCID _MssGathererDocumentsProcessed1;

	private static PCID _MssGathererDocumentsProcessed2;

	private static PCID _AdditionalCounter35;

	private static PCID _AdditionalCounter36;

	private static PCID _AdditionalCounter37;

	private static PCID _AdditionalCounter38;

	private static PCID _AdditionalCounter39;

	private static PCID _AdditionalCounter40;

	private static PCID _MssGathererServiceAdminSources;

	private static PCID _MssGathererServiceHeartBeats;

	private static PCID _MssGathererServicePerformanceLevel;

	private static PCID _MssGathererServiceFilterObjects;

	private static PCID _MssGathererServiceRobotThreads;

	private static PCID _MssGathererServiceIdleThreads;

	private static PCID _MssGathererServiceThreadsAccessingNetwork;

	private static PCID _MssGathererServiceThreadsInPluggins;

	private static PCID _MssGathererServiceThreadsCommit;

	private static PCID _MssGathererServiceThreadsFlush;

	private static PCID _MssGathererServiceThreadsLoadTransactions;

	private static PCID _MssGathererServiceTransactionsCached;

	private static PCID _MssGathererServiceTransactionsDelayed;

	private static PCID _MssGathererServiceFilterProcessesCreated;

	private static PCID _MssGathererServiceFilterProcessesCreatedPrimary;

	private static PCID _MssGathererServiceFilterProcessesCreatedSecondary;

	private static PCID _MssGathererServiceFilterProcessesCreatedDedicated;

	private static PCID _MssGathererServiceFilterProcessesCreatedDedicatedSecondary;

	private static PCID _MssGathererServiceFilterProcessesActive;

	private static PCID _MssGathererServiceFilterProcessesActivePrimary;

	private static PCID _MssGathererServiceFilterProcessesActiveSecondary;

	private static PCID _MssGathererServiceFilterProcessesActiveDedicated;

	private static PCID _MssGathererServiceFilterProcessesActiveDedicatedSecondary;

	private static PCID _MssGathererServiceFilterProcessesTerminated1;

	private static PCID _MssGathererServiceFilterProcessesTerminatedPrimary1;

	private static PCID _MssGathererServiceFilterProcessesTerminatedSecondary1;

	private static PCID _MssGathererServiceFilterProcessesTerminatedDedicated1;

	private static PCID _MssGathererServiceFilterProcessesTerminatedDedicatedSecondary1;

	private static PCID _MssGathererServiceFilterProcessesTerminated2;

	private static PCID _MssGathererServiceFilterProcessesTerminatedPrimary2;

	private static PCID _MssGathererServiceFilterProcessesTerminatedSecondary2;

	private static PCID _MssGathererServiceFilterProcessesTerminatedDedicated2;

	private static PCID _MssGathererServiceFilterProcessesTerminatedDedicatedSecondary2;

	private static PCID _MssGathererServiceServerObjects;

	private static PCID _MssGathererServiceServerObjectsCreated;

	private static PCID _MssGathererServiceDocumentsFiltered;

	private static PCID _MssGathererServiceDocumentsFilteredPerSec;

	private static PCID _MssGathererServiceFilteredSuccess;

	private static PCID _MssGathererServiceFilteredSuccessPerSec;

	private static PCID _MssGathererServiceTotalRobotsRequests;

	private static PCID _MssGathererServiceTimeouts;

	private static PCID _MssGathererServiceServersCurrentlyUnavailable;

	private static PCID _MssGathererServiceServersUnavailable;

	private static PCID _MssGathererServiceThreadsExecutingRequests;

	private static PCID _MssGathererServiceRequestsBytesGET;

	private static PCID _MssGathererServiceThreadsWaitingPipe;

	private static PCID _MssGathererServiceRequestsBytesPOST;

	private static PCID _MssGathererServiceRequestsBytesTotal;

	private static PCID _MssGathererServiceRequestsBytesTotalPerSec;

	private static PCID _MssGathererServiceRequestsGET;

	private static PCID _MssGathererServiceRequestsPOST;

	private static PCID _MssGathererServiceRequestsTotal;

	private static PCID _MssGathererServiceRequestsTotalPerSec;

	private static PCID _MssGathererServiceRequestsTimeGET;

	private static PCID _MssGathererServiceRequestsTimePOST;

	private static PCID _MssGathererServiceRequestsTimeTotal;

	private static PCID _MssGathererServiceRequestsTimeTotalAvg;

	private static PCID _AdditionalCounter53;

	private static PCID _AdditionalCounter54;

	private static PCID _AdditionalCounter55;

	private static PCID _MssGathererServiceGlobalCacheScopes;

	private static PCID _MssGathererServiceGlobalCacheSiteCollections;

	private static PCID _MssGathererServiceGlobalCacheSites;

	private static PCID _MssGathererServiceGlobalCacheLists;

	private static PCID _MssGathererServiceGlobalCacheObjects;

	private static PCID _MssGathererServiceGlobalCacheSize;

	private static PCID _MssGathererServiceGlobalCacheHits;

	private static PCID _MssGathererServiceGlobalCacheMisses;

	private static PCID _MssGathererServiceNumObjectCaches;

	private static PCID _MssGathererServiceOneNoteSectionsTotal;

	private static PCID _MssGathererServiceOneNotePagesTotal;

	private static PCID _MssGathererServiceOneNotePageListItemXMLHits;

	private static PCID _MssGathererServiceOneNotePageListItemXMLMisses;

	private static PCID _MssGathererServiceOneNotePageDataHits;

	private static PCID _MssGathererServiceOneNotePageDataMisses;

	private static PCID _MssGathererServiceOneNotePageDataMissesDouble;

	private static PCID _MssGathererLinksProcessed;

	private static PCID _MssGathererLinksWaiting;

	private static PCID _MssGathererDocumentsInCrawlQueue;

	private static PCID _MssGathererDocumentsInHistory;

	private static PCID _MssGathererDatabaseSize;

	private static PCID _MssGathererLinksTasks;

	private static PCID _AdditionalCounter68;

	private static PCID _AdditionalCounter69;

	private static PCID _AdditionalCounter70;

	private static PCID _AdditionalCounter71;

	private static PCID _AdditionalCounter72;

	private static PCID _AdditionalCounter73;

	private static PCID _AdditionalCounter74;

	private static PCID _AdditionalCounter75;

	private static PCID _MssContentPIAvgBatchDocumentCount;

	private static PCID _MssContentPIAvgBatchDocumentCount_recent;

	private static PCID _MssContentPIAvgBatchSize;

	private static PCID _MssContentPIAvgBatchSize_recent;

	private static PCID _MssContentPIAvgCallbackTime;

	private static PCID _MssContentPIAvgCallbackTime_recent;

	private static PCID _MssContentPIAvgSubmitTime;

	private static PCID _MssContentPIAvgSubmitTime_recent;

	private static PCID _MssContentPIBatchesReadyByDocumentCount;

	private static PCID _MssContentPIBatchesReadyBySize;

	private static PCID _MssContentPIBatchesReadyByTimeout;

	private static PCID _MssContentPIBatchesSingleDocument;

	private static PCID _MssContentPICSSReconnects;

	private static PCID _MssContentPICTSSessionRefresh;

	private static PCID _MssContentPICTSSessionCreated;

	private static PCID _MssContentPICTSSessionClosed;

	private static PCID _MssContentPICTSSessionLost;

	private static PCID _MssContentPICTSSessionDocumentLost;

	private static PCID _MssContentPICTSSessionNoCallbacks;

	private static PCID _MssContentPIDocumentsFailedCallback;

	private static PCID _MssContentPIDocumentsFailedInSubmit;

	private static PCID _MssContentPIDocumentsLost;

	private static PCID _MssContentPIRetriesLostDocuments;

	private static PCID _MssContentPIDocumentsRetriesAfterFailedSubmit;

	private static PCID _MssContentPIDocumentsRetriesAfterTransientError;

	private static PCID _MssContentPIItemsReady;

	private static PCID _MssContentPIItemsSubmitted;

	private static PCID _MssContentPIItemsDone;

	private static PCID _MssContentPIItemsInPlugin;

	private static PCID _MssContentPITimeoutExceptions;

	private static PCID _MssContentPIMetadataBytes;

	private static PCID _MssContentPIDocumentBytes;

	private static PCID _MssAzurePIItemsReady;

	private static PCID _MssAzurePIItemsSubmitted;

	private static PCID _MssAzurePIItemsDone;

	private static PCID _MssAzurePIItemsRetried;

	private static PCID _MssAzurePIBatchesReadySize;

	private static PCID _MssAzurePIBatchesReadyDocCount;

	private static PCID _MssAzurePIBatchesReadyTimeout;

	private static PCID _MssAzurePIBatchesRetried;

	private static PCID _MssAzurePIBytesSent;

	private static PCID _MssAzurePIItemsFailed;

	private static PCID _MssAzurePIThreadsSubmitInProgress;

	private static PCID _MssAzurePIBatchesDone;

	private static PCID _MssAzurePIAverageBatchSubmitTime;

	private static PCID _MssAzurePIAverageProcessingTime;

	private static PCID _MssAzurePIAverageCheckStatusTime;

	private static PCID _MssAzurePIThreadsStatusInProgress;

	private static PCID _MssAzurePIItemsRequestStatus;

	private static PCID _MssAzurePIItemsReadyCC1;

	private static PCID _MssAzurePIItemsSubmittedCC1;

	private static PCID _MssAzurePIItemsDoneCC1;

	private static PCID _MssAzurePIAverageBatchSize;

	private static PCID _MssAzurePIAverageBatchDocCount;

	private static PCID _AdditionalCounter85;

	private static PCID _AdditionalCounter86;

	private static PCID _AdditionalCounter87;

	private static PCID _AdditionalCounter88;

	private static PCID _AdditionalCounter89;

	private static PCID _AdditionalCounter90;

	private static PCID _AdditionalCounter91;

	private static PCID _AdditionalCounter92;

	private static PCID _AdditionalCounter93;

	private static PCID _AdditionalCounter94;

	private static PCID _AdditionalCounter95;

	private static PCID _QueryLoadBalancerSuccesses;

	private static PCID _QueryLoadBalancerErrors;

	private static PCID _QueryLoadBalancerTimeouts;

	private static PCID _QueryLoadBalancerRetries;

	private static PCID _QueryDirectProbeFailures;

	private static PCID _QueryDirectProbeTimeouts;

	private static PCID _QueryDirectProbeLongTimeouts;

	private static PCID _QueryDirectProbeAndExecuteFailures;

	private static PCID _QueryDirectProbeLongTimeoutAndExecuteFailures;

	private static PCID _QueryClientFailures;

	private static PCID _QueryNetworkFailures;

	private static PCID _QueryServerFailures;

	private static PCID _QueryConsecutiveFailures;

	private static PCID _QuerySlowChannelCreations;

	private static PCID _MssGathererDatabaseDocumentsDone;

	private static PCID _MssGathererDatabaseTransactionsInProgress;

	private static PCID _MssGathererDatabaseTransactionsCompleted;

	private static PCID _MssGathererDatabaseCountQueryCrawlDone;

	private static PCID _MssGathererDatabaseCountLoadTransactions;

	private static PCID _MssGathererDatabaseCountCommitTransactions;

	private static PCID _GlobalHeapSize_Count;

	private static PCID _NativeHeap_Count;

	private static PCID _ActiveHeap_Count;

	private static PCID _NativeHeapSize_Count;

	private static PCID _SPThread_Count;

	private static PCID _IncomingRate_Count;

	private static PCID _RejectRate_Count;

	private static PCID _CurrentRequest_Count;

	private static PCID _Response_Time;

	private static PCID _RespondedRate_Count;

	private static PCID _Execute_Sql_Count;

	private static PCID _Sql_Query_Time;

	private static PCID _ObjectCacheLive_Count;

	private static PCID _ObjectCacheLive_Size;

	private static PCID _ObjectCacheAlwaysLive_Count;

	private static PCID _ObjectCacheAlwaysLive_Size;

	private static PCID _ObjectCacheExpire_Count;

	private static PCID _ObjectCacheExpired_Size;

	private static PCID _ObjectCacheResurrected_Count;

	private static PCID _ObjectCacheHit_Count;

	private static PCID _ObjectCacheMiss_Count;

	private static PCID _ObjectCacheGC_Count;

	private static PCID _ObjectCacheGC_Size;

	private static PCID _ThrottledRequest_Count;

	private static PCID _Process_ID;

	private static PCID _TemplateCache_Size;

	private static PCID _TemplateCache_MaxSize;

	private static PCID _TemplateCacheXMLHit_Count;

	private static PCID _TemplateCacheXMLMiss_Count;

	private static PCID _TemplateCacheTotalHit_Count;

	private static PCID _TemplateCacheTotalMiss_Count;

	private static PCID _TemplateCacheScheduledTrim_Count;

	private static PCID _TemplateCacheLowMemoryTrim_Count;

	private static PCID _TemplateCacheRapidGrowthTrim_Count;

	private static PCID _TemplateCacheRecordsAdded_Count;

	private static PCID _TemplateCacheRecordsCurrent_Count;

	private static PCID _TemplateCacheRecordsEvicted_Count;

	private static PCID _TemplateCacheRecord_Age;

	private static PCID _HealthScore;

	private static PCID _RunningLocalEventReceivers_Count;

	private static PCID _RunningRemoteEventReceivers_Count;

	private static PCID _RequestUsage_Count;

	private static PCID _UserEngagementUsage_Count;

	private static PCID _AuditingEventRecord_Count;

	private static PCID _ConfigObjectFileCacheRead_Count;

	private static PCID _ConfigObjectMemoryCacheRead_Count;

	private static PCID _ConfigObjectDBRead_Count;

	private static PCID _ConfigCollectionFileCacheRead_Count;

	private static PCID _ConfigCollectionMemoryCacheRead_Count;

	private static PCID _ConfigCollectionDBRead_Count;

	private static PCID _ConfigNameFileCacheRead_Count;

	private static PCID _ConfigNameMemoryCacheRead_Count;

	private static PCID _ConfigNameDBRead_Count;

	private static PCID _ConfigObjectCacheClear_Count;

	private static PCID _ConfigCollectionCacheClear_Count;

	private static PCID _ConfigObjectMemoryUpdate_Count;

	private static PCID _ConfigObjectFileUpdate_Count;

	private static PCID _ConfigObjectDBUpdate_Count;

	private static PCID _ConfigCollectionMemoryUpdate_Count;

	private static PCID _ConfigCollectionFileUpdate_Count;

	private static PCID _ConfigNameMemoryUpdate_Count;

	private static PCID _ConfigTotalReadOperation_Count;

	private static PCID _ConfigTotalSLAReadOperation_Count;

	private static PCID _ConfigTotalWriteOperation_Count;

	private static PCID _ConfigTotalSLAWriteOperation_Count;

	private static PCID _ConfigObjectTotalDBRead_Count;

	private static PCID _ConfigCollectionTotalDBRead_Count;

	private static PCID _ConfigNameTotalDBRead_Count;

	private static PCID _ConfigObjectTotalDBUpdate_Count;

	private static PCID _ConfigDBAccess_Count;

	private static PCID _SPSiteCacheSiteIdLookupInMemCacheHit_Count;

	private static PCID _SPSiteCacheSiteIdLookupInMemCacheMiss_Count;

	private static PCID _SPSiteCacheSiteIdLookupFileSysCacheHit_Count;

	private static PCID _SPSiteCacheSiteIdLookupFileSysCacheMiss_Count;

	private static PCID _SPSiteCacheSiteIdLookupDatabaseHit_Count;

	private static PCID _SPSiteCacheSiteIdLookupDatabaseMiss_Count;

	private static PCID _SPSiteCacheWebAppIdLookupInMemCacheHit_Count;

	private static PCID _SPSiteCacheWebAppIdLookupInMemCacheMiss_Count;

	private static PCID _SPSiteCacheWebAppIdLookupFileSysCacheHit_Count;

	private static PCID _SPSiteCacheWebAppIdLookupFileSysCacheMiss_Count;

	private static PCID _SPSiteCacheWebAppIdLookupDatabaseHit_Count;

	private static PCID _SPSiteCacheWebAppIdLookupDatabaseMiss_Count;

	private static PCID _SPSiteCacheHNSCLookupInMemCacheHit_Count;

	private static PCID _SPSiteCacheHNSCLookupInMemCacheMiss_Count;

	private static PCID _SPSiteCacheHNSCLookupFileSysCacheHit_Count;

	private static PCID _SPSiteCacheHNSCLookupFileSysCacheMiss_Count;

	private static PCID _SPSiteCacheHNSCLookupDatabaseHit_Count;

	private static PCID _SPSiteCacheHNSCLookupDatabaseMiss_Count;

	private static PCID _SPSiteCacheSiteIdLookupInMemCacheHit_PerSec;

	private static PCID _SPSiteCacheSiteIdLookupInMemCacheMiss_PerSec;

	private static PCID _SPSiteCacheSiteIdLookupFileSysCacheHit_PerSec;

	private static PCID _SPSiteCacheSiteIdLookupFileSysCacheMiss_PerSec;

	private static PCID _SPSiteCacheSiteIdLookupDatabaseHit_PerSec;

	private static PCID _SPSiteCacheSiteIdLookupDatabaseMiss_PerSec;

	private static PCID _SPSiteCacheWebAppIdLookupInMemCacheHit_PerSec;

	private static PCID _SPSiteCacheWebAppIdLookupInMemCacheMiss_PerSec;

	private static PCID _SPSiteCacheWebAppIdLookupFileSysCacheHit_PerSec;

	private static PCID _SPSiteCacheWebAppIdLookupFileSysCacheMiss_PerSec;

	private static PCID _SPSiteCacheWebAppIdLookupDatabaseHit_PerSec;

	private static PCID _SPSiteCacheWebAppIdLookupDatabaseMiss_PerSec;

	private static PCID _SPSiteCacheHNSCLookupInMemCacheHit_PerSec;

	private static PCID _SPSiteCacheHNSCLookupInMemCacheMiss_PerSec;

	private static PCID _SPSiteCacheHNSCLookupFileSysCacheHit_PerSec;

	private static PCID _SPSiteCacheHNSCLookupFileSysCacheMiss_PerSec;

	private static PCID _SPSiteCacheHNSCLookupDatabaseHit_PerSec;

	private static PCID _SPSiteCacheHNSCLookupDatabaseMiss_PerSec;

	private static PCID _SPSiteCacheSiteIdLookupInMemCacheHit_RatioBase;

	private static PCID _SPSiteCacheSiteIdLookupFileSysCacheHit_RatioBase;

	private static PCID _SPSiteCacheSiteIdLookupDatabaseHit_RatioBase;

	private static PCID _SPSiteCacheWebAppIdLookupInMemCacheHit_RatioBase;

	private static PCID _SPSiteCacheWebAppIdLookupFileSysCacheHit_RatioBase;

	private static PCID _SPSiteCacheWebAppIdLookupDatabaseHit_RatioBase;

	private static PCID _SPSiteCacheHNSCLookupInMemCacheHit_RatioBase;

	private static PCID _SPSiteCacheHNSCLookupFileSysCacheHit_RatioBase;

	private static PCID _SPSiteCacheHNSCLookupDatabaseHit_RatioBase;

	private static PCID _SPSiteCacheSiteIdLookupInMemCacheHit_Ratio;

	private static PCID _SPSiteCacheSiteIdLookupFileSysCacheHit_Ratio;

	private static PCID _SPSiteCacheSiteIdLookupDatabaseHit_Ratio;

	private static PCID _SPSiteCacheWebAppIdLookupInMemCacheHit_Ratio;

	private static PCID _SPSiteCacheWebAppIdLookupFileSysCacheHit_Ratio;

	private static PCID _SPSiteCacheWebAppIdLookupDatabaseHit_Ratio;

	private static PCID _SPSiteCacheHNSCLookupInMemCacheHit_Ratio;

	private static PCID _SPSiteCacheHNSCLookupFileSysCacheHit_Ratio;

	private static PCID _SPSiteCacheHNSCLookupDatabaseHit_Ratio;

	private static PCID _PersistedAuditEventCounts;

	private static PCID _AuditEventCountsByOperation;

	private static PCID _ProcessPoolRequestsQueued_Count;

	private static PCID _ProcessPoolRequestsActive_Count;

	private static PCID _ProcessPoolRequestsTimedoutTotal_Count;

	private static PCID _ProcessPoolRequestsTotal_Count;

	private static PCID _ProcessPoolRequestsPerSec_Count;

	private static PCID _ProcessPoolProcessesAvailable_Count;

	private static PCID _ProcessPoolProcessesStarting_Count;

	private static PCID _ProcessPoolProcessesStopping_Count;

	private static PCID _ProcessPoolProcessesAbandoned_Count;

	private static PCID _ProcessesStartedTotal_Count;

	private static PCID _DocConvQueue_Count;

	private static PCID _IncomingEmail_Rate;

	private static PCID _BSqmDatafilesReceived;

	private static PCID _BSqmDatafilesDiscarded;

	private static PCID _BSqmDatafilesOverwritten;

	private static PCID _BSqmDatafilesReceivedRate;

	private static PCID _BSqmDatafilesDiscardedRate;

	private static PCID _BSqmDatafilesOverwrittenRate;

	private static PCID _Cache_Total_Read_Requests;

	private static PCID _Cache_Read_Requests_Per_Sec;

	private static PCID _Cache_Hit_Ratio_Raw_Base;

	private static PCID _Cache_Hit_Ratio;

	private static PCID _Cache_Total_Write_Requests;

	private static PCID _Cache_Write_Requests_Per_Sec;

	private static PCID _Cache_Data_Trnsfr_Per_Sec;

	private static PCID _Cache_Miss_Count;

	private static PCID _Cachel_Hit_Count;

	private static PCID _SiteFeatures;

	private static PCID _SiteCollectionFeatures;

	private static PCID _Lists;

	private static PCID _Modules;

	private static PCID _IssueOAuthS2SApplicationOnlyToken;

	private static PCID _IssueOAuthS2SApplicationOnlyTokenErrors;

	private static PCID _IssueOAuthS2SApplicationOnlyTokenLatency;

	private static PCID _IssueOAuthS2SUserDelegationToken;

	private static PCID _IssueOAuthS2SUserDelegationTokenErrors;

	private static PCID _IssueOAuthS2SUserDelegationTokenLatency;

	private static PCID _IssueLoopbackToken;

	private static PCID _IssueLoopbackTokenErrors;

	private static PCID _IssueLoopbackTokenLatency;

	private static PCID _GetAuthenticatorToken;

	private static PCID _GetAuthenticatorTokenErrors;

	private static PCID _GetAuthenticatorTokenLatency;

	private static PCID _RequestSelfIssuedToken;

	private static PCID _RequestSelfIssuedTokenErrors;

	private static PCID _RequestSelfIssuedTokenLatency;

	private static PCID _RequestExternalS2SToken;

	private static PCID _RequestExternalS2STokenErrors;

	private static PCID _RequestExternalS2STokenLatency;

	private static PCID _SerializeOAuthS2SCredentials;

	private static PCID _SerializeOAuthS2SCredentialsErrors;

	private static PCID _SerializeOAuthS2SCredentialsLatency;

	private static PCID _DeserializeOAuthS2SCredentials;

	private static PCID _DeserializeOAuthS2SCredentialsErrors;

	private static PCID _DeserializeOAuthS2SCredentialsLatency;

	private static PCID _Marketplace_Outgoing_Hit_Count;

	private static PCID _S2S_Incoming_Hit_Count;

	private static PCID _Marketplace_Outgoing_Exceeding_Hit_Count;

	private static PCID _S2S_Incoming_Exceeding_Hit_Count;

	private static PCID _Marketplace_Incoming_Hit_Count;

	private static PCID _Marketplace_Incoming_Exceeding_Hit_Count;

	private static PCID _Loopback_Incoming_Hit_Count;

	private static PCID _Loopback_Incoming_Exceeding_Hit_Count;

	private static PCID _S2S_Incoming_RPS;

	private static PCID _S2S_Incoming_Avg_Latency;

	private static PCID _Marketplace_Incoming_RPS;

	private static PCID _Marketplace_Incoming_Avg_Latency;

	private static PCID _Loopback_Incoming_RPS;

	private static PCID _Loopback_Incoming_Avg_Latency;

	private static PCID _Marketplace_Outgoing_RPS;

	private static PCID _Marketplace_Outgoing_Avg_Latency;

	private static PCID _OAuth2TokenIssueCount;

	private static PCID _OAuth2TokenIssueErrors;

	private static PCID _OAuth2TokenIssueLatency;

	private static PCID _Bootstrap_Offline_Count;

	private static PCID _Bootstrap_Offline_Duration;

	private static PCID _Bootstrap_Online_Count;

	private static PCID _Bootstrap_Online_Duration;

	private static PCID _Encryption_Count;

	private static PCID _Encryption_Duration;

	private static PCID _Decryption_Count;

	private static PCID _Decryption_Duration;

	private static PCID _GetTemplateList_Online_Count;

	private static PCID _GetTemplateList_Online_Duration;

	private static PCID _ConnectionsCurrent;

	private static PCID _ConnectionsReusedPerSec;

	private static PCID _RoutedRequestsPerSec;

	private static PCID _ThrottledRequestsPerSec;

	private static PCID _FailedRequestsPerSec;

	private static PCID _AverageProcessingTime;

	private static PCID _LastPingLatency;

	private static PCID _ConnectionEndpointsCurrent;

	private static PCID _RoutedRequestsCurrent;

	private static PCID _SPListItemUpdateStart;

	private static PCID _SPListItemUpdateSuccess;

	private static PCID _SPListUpdateStart;

	private static PCID _SPListUpdateSuccess;

	private static PCID _SingleFileUploadStart;

	private static PCID _SingleFileUploadSuccess;

	private static PCID _MultipleFileUploadStart;

	private static PCID _MultipleFileUploadSuccess;

	private static PCID _SPAppsIMFileUploadStart;

	private static PCID _SPAppsIMFileUploadSuccess;

	private static PCID _PutBlobsFail;

	private static PCID _PutBlobsSuccess;

	private static PCID _SPAppTaskUsercodeSolutionDeploymentSuccesses;

	private static PCID _SPAppTaskUsercodeSolutionDeploymentRollbackSuccesses;

	private static PCID _SPAppTaskUsercodeSolutionDeploymentFailures;

	private static PCID _SPAppTaskUsercodeSolutionDeploymentRollbackFailures;

	private static PCID _SPAppTaskRemoteWebSiteDeploymentSuccesses;

	private static PCID _SPAppTaskRemoteWebSiteDeploymentRollbackSuccesses;

	private static PCID _SPAppTaskRemoteWebSiteDeploymentFailures;

	private static PCID _SPAppTaskRemoteWebSiteDeploymentRollbackFailures;

	private static PCID _SPAppTaskDatabaseDeploymentSuccesses;

	private static PCID _SPAppTaskDatabaseDeploymentRollbackSuccesses;

	private static PCID _SPAppTaskDatabaseDeploymentFailures;

	private static PCID _SPAppTaskDatabaseDeploymentRollbackFailures;

	private static PCID _WOPIFrameLoadStart;

	private static PCID _WOPIFrameLoadSuccess;

	private static PCID _WOPIFrame2LoadStart;

	private static PCID _WOPIFrame2LoadSuccess;

	private static PCID _SendEmailStart;

	private static PCID _SendEmailSuccess;

	private static PCID _CobaltInvalidSerialization;

	private static PCID _CobaltStoreCorrupt;

	private static PCID _CobaltRequestsFailuresTotal;

	private static PCID _CobaltRequestsSuccessesTotal;

	private static PCID _GetBlobsByIdFail;

	private static PCID _GetBlobsByIdSuccess;

	private static PCID _GetBlobsAfterBSNFail;

	private static PCID _GetBlobsAfterBSNSuccess;

	private static PCID _ResourceQuotaCheckFailures;

	private static PCID _ResourceQuotaCheckWarnings;

	private static PCID _CobaltStorageFailure;

	private static PCID _CobaltInvalidImplementation;

	private static PCID _CobaltInvalidDataElementTopology;

	private static PCID _CobaltDataElementImmutabilityViolation;

	private static PCID _CobaltInternalImplementationFailure;

	private static PCID _CobaltInconsistentDataElementHash;

	private static PCID _SPFileSync_RootFolder_RootFolderInfo_Success;

	private static PCID _SPFileSync_RootFolder_RootFolderInfo_Fail;

	private static PCID _SPFileSync_RootFolder_FullSync_Success;

	private static PCID _SPFileSync_RootFolder_FullSync_Fail;

	private static PCID _SPFileSync_RootFolder_IncSync_Success;

	private static PCID _SPFileSync_RootFolder_IncSync_Fail;

	private static PCID _SPFileSync_RootFolder_ChangeBatch_Create_Success;

	private static PCID _SPFileSync_RootFolder_ChangeBatch_Create_Fail;

	private static PCID _SPFileSync_RootFolder_ChangeBatch_UpdateRename_Success;

	private static PCID _SPFileSync_RootFolder_ChangeBatch_UpdateRename_Fail;

	private static PCID _SPFileSync_RootFolder_ChangeBatch_UpdateMove_Success;

	private static PCID _SPFileSync_RootFolder_ChangeBatch_UpdateMove_Fail;

	private static PCID _SPFileSync_RootFolder_ChangeBatch_UpdateBitsCommit_Success;

	private static PCID _SPFileSync_RootFolder_ChangeBatch_UpdateBitsCommit_Fail;

	private static PCID _SPFileSync_RootFolder_ChangeBatch_UpdateLastModifiedTime_Success;

	private static PCID _SPFileSync_RootFolder_ChangeBatch_UpdateLastModifiedTime_Fail;

	private static PCID _SPFileSync_RootFolder_ChangeBatch_None_Success;

	private static PCID _SPFileSync_RootFolder_ChangeBatch_None_Fail;

	private static PCID _SPFileSync_RootFolder_ChangeBatch_Delete_Success;

	private static PCID _SPFileSync_RootFolder_ChangeBatch_Delete_Fail;

	private static PCID _SPFileSync_RootFolder_UnknownSync_Success;

	private static PCID _SPFileSync_RootFolder_UnknownSync_Fail;

	private static PCID _SPFileSync_NotSupported_NotSupported_Success;

	private static PCID _SPFileSync_NotSupported_NotSupported_Fail;

	private static PCID _SPFileSync_SPFileSync_SPFileSync_Success;

	private static PCID _SPFileSync_SPFileSync_SPFileSync_Fail;

	private static PCID _SPFileSync_SPFileSync_NotSupported_Success;

	private static PCID _SPFileSync_SPFileSync_NotSupported_Fail;

	private static PCID _SPFileSync_Sync_SyncScope_Success;

	private static PCID _SPFileSync_Sync_SyncScope_Fail;

	private static PCID _SPFileSync_Sync_NotSupported_Success;

	private static PCID _SPFileSync_Sync_NotSupported_Fail;

	private static PCID _SPFileSync_Policy_Policy_Success;

	private static PCID _SPFileSync_Policy_Policy_Fail;

	private static PCID _SPFileSync_Policy_NotSupported_Success;

	private static PCID _SPFileSync_Policy_NotSupported_Fail;

	private static PCID _SPFileSync_Items_BitsUpload_Success;

	private static PCID _SPFileSync_Items_BitsUpload_Fail;

	private static PCID _SPFileSync_Items_NotSupported_Success;

	private static PCID _SPFileSync_Items_NotSupported_Fail;

	private static PCID _SPFileSync_ItemResource_BitsUpload_Success;

	private static PCID _SPFileSync_ItemResource_BitsUpload_Fail;

	private static PCID _SPFileSync_ItemResource_NotSupported_Success;

	private static PCID _SPFileSync_ItemResource_NotSupported_Fail;

	private static PCID _SPFileSync_Subscription_None_Success;

	private static PCID _SPFileSync_Subscription_None_Fail;

	private static PCID _SPFileSync_Subscription_SubscriptionPost_Success;

	private static PCID _SPFileSync_Subscription_SubscriptionPost_Fail;

	private static PCID _SPFileSync_SubscriptionId_SubscriptionDelete_Success;

	private static PCID _SPFileSync_SubscriptionId_SubscriptionDelete_Fail;

	private static PCID _SPFileSync_Subscription_NotSupported_Success;

	private static PCID _SPFileSync_Subscription_NotSupported_Fail;

	private static PCID _SPFileSync_SubscriptionId_SubscriptionGet_Success;

	private static PCID _SPFileSync_SubscriptionId_SubscriptionGet_Fail;

	private static PCID _SPFileSync_SubscriptionId_NotSupported_Success;

	private static PCID _SPFileSync_SubscriptionId_NotSupported_Fail;

	private static PCID _SPFileSync_Stats_Stats_Success;

	private static PCID _SPFileSync_Stats_Stats_Fail;

	private static PCID _SPFileSync_Stats_NotSupported_Success;

	private static PCID _SPFileSync_Stats_NotSupported_Fail;

	private static PCID _SPFileSync_Telemetry_Telemetry_Success;

	private static PCID _SPFileSync_Telemetry_Telemetry_Fail;

	private static PCID _SPFileSync_Telemetry_NotSupported_Success;

	private static PCID _SPFileSync_Telemetry_NotSupported_Fail;

	private static PCID _SPFileSync_Success;

	private static PCID _SPFileSync_Fail;

	private static PCID _SPFileSync_Items_Items_Success;

	private static PCID _SPFileSync_Items_Items_Fail;

	private static PCID _SPFileSync_ItemResource_None_Success;

	private static PCID _SPFileSync_ItemResource_None_Fail;

	private static PCID _SPFileSync_RootFolder_ChangeBatch_Success;

	private static PCID _SPFileSync_RootFolder_ChangeBatch_Fail;

	private static PCID _SPFileSync_NotSupported_None_Success;

	private static PCID _SPFileSync_NotSupported_None_Fail;

	private static PCID _SPFileSync_RootFolder_NotSupported_Success;

	private static PCID _SPFileSync_RootFolder_NotSupported_Fail;

	private static PCID _SPFileSync_Items_ItemResource_Success;

	private static PCID _SPFileSync_Items_ItemResource_Fail;

	private static PCID _SPFileSync_RootFolder_ChangeBatch_DeleteIfEmpty_Success;

	private static PCID _SPFileSync_RootFolder_ChangeBatch_DeleteIfEmpty_Fail;

	private static PCID _SPFileSync_RootFolder_ChangeBatch_NotSet_Success;

	private static PCID _SPFileSync_RootFolder_ChangeBatch_NotSet_Fail;

	private static PCID _SPFileSync_RootFolder_ChangeBatch_Update_Success;

	private static PCID _SPFileSync_RootFolder_ChangeBatch_Update_Fail;

	private static PCID _SPFileSync_None_NotSupported_Success;

	private static PCID _SPFileSync_None_NotSupported_Fail;

	private static PCID _CobaltGuidIndexInvalid;

	private static PCID _CobaltACEOverall;

	private static PCID _SPFileCollectionAddFail;

	private static PCID _SPFileCollectionAddSuccess;

	private static PCID _SPFileOpenBinaryStreamFail;

	private static PCID _SPFileOpenBinaryStreamSuccess;

	private static PCID _SPDocumentChangeProcessingJob_NumScanOutOfSLA;

	private static PCID _ABSBlobReadSuccess;

	private static PCID _ABSBlobReadFailures;

	private static PCID _ABSBlobsReadBytesPerSecond;

	private static PCID _ABSBlobsWriteBytesPerSecond;

	private static PCID _CobaltHighLevelExceptionThrown;

	private static PCID _CobaltGetVersionListOverall;

	private static PCID _CobaltGetVersionListDisabled;

	private static PCID _SPAntivirusScanningChangeJob_ScanStartDelay;

	private static PCID _ABSBlobReadsOverPerfThreshold;

	private static PCID _ABSBlobWritesOverPerfThreshold;

	private static PCID _ABSBlobReadsUnderPerfThreshold;

	private static PCID _ABSBlobWritesUnderPerfThreshold;

	private static PCID _ABSBlobTimeUntilExpirationHours;

	private static PCID _WnsNotificationFailures;

	private static PCID _WnsNotificationSuccess;

	private static PCID _WnsNotificationTotal;

	private static PCID _ABSBlobNotFound;

	private static PCID _ABSBlobWriteFailures;

	private static PCID _ABSBlobWriteSuccess;

	private static PCID _ABSNearBlobRequestThrottle;

	private static PCID _ABSFarBlobRequestThrottle;

	private static PCID _ABSAzStorServiceError;

	private static PCID _ClaimMapCacheHit_Count;

	private static PCID _ClaimMapCacheMiss_Count;

	private static PCID _ClaimMapCacheRecalc_Count;

	private static PCID _ClaimMapCacheRecalc_AvgDuration;

	private static PCID _ClaimMapCacheRecalc_AvgDuration_Base;

	private static PCID _ClaimMapCacheDeserialize_Count;

	private static PCID _ClaimMapCacheDeserialize_AvgDuration;

	private static PCID _ClaimMapCacheDeserialize_AvgDuration_Base;

	private static PCID _ClaimMapCacheSerialize_Count;

	private static PCID _ClaimMapCacheSerialize_AvgDuration;

	private static PCID _ClaimMapCacheSerialize_AvgDuration_Base;

	private static PCID _SetUserClaims_AvgDuration;

	private static PCID _SetUserClaims_AvgDuration_Base;

	private static PCID _UserClaimCacheSuccess_Count;

	private static PCID _UserClaimCacheFail_Count;

	private static PCID _UserClaimCacheFallbackSuccess_Count;

	private static PCID _UserClaimCacheFallbackFail_Count;

	private static PCID _UserClaimCacheDeserialize_AvgDuration;

	private static PCID _UserClaimCacheDeserialize_AvgDuration_Base;

	private static PCID _UserClaimRecalcSuccess_Count;

	private static PCID _UserClaimCacheRecalcSuccess_AvgDuration;

	private static PCID _UserClaimCacheRecalcSuccess_AvgDuration_Base;

	private static PCID _UserClaimRecalcFail_Count;

	private static PCID _UserClaimCacheRecalcFail_AvgDuration;

	private static PCID _UserClaimCacheRecalcFail_AvgDuration_Base;

	private static PCID _ClaimMapCacheHitRatio_Count;

	private static PCID _ClaimMapCacheHitRatio_Base;

	private static PCID _UserClaimCacheHitRatio_Count;

	private static PCID _UserClaimCacheHitRatio_Base;

	private static PCID _ClaimMapRecordInsertion_Count;

	private static PCID _ClaimMapRecordDeletion_Count;

	private static PCID _ClaimMapRecordAverageSizeInBytes_Count;

	private static PCID _ClaimMapTotalSizeInBytes_Count;

	private static PCID _ClaimMapMaximumSizeInBytes_Count;

	private static PCID _ClaimMapRecord_Count;

	private static PCID _DynamicClaimFlightCheck_AvgDuration;

	private static PCID _DynamicClaimFlightCheck_AvgDuration_Base;

	private static PCID _ULSTotalCount;

	private static PCID _ULSVerboseAndVerbExCount;

	private static PCID _ULSEvents;

	private static PCID _InvitationEmailSendingSuccess;

	private static PCID _InvitationEmailSendingFailure;

	private static PCID _ExternalUserLoginFailure;

	private static PCID _ExternalUserLoginAttempt;

	private static PCID _InMemCacheHit_Rate;

	private static PCID _InMemCacheHitRatio_RawBase;

	private static PCID _InMemCacheHit_Ratio;

	private static PCID _InMemCacheMiss_Rate;

	private static PCID _FileSysCacheHit_Rate;

	private static PCID _FileSysCacheHitRatio_RawBase;

	private static PCID _FileSysCacheHit_Ratio;

	private static PCID _FileSysCacheMiss_Rate;

	private static PCID _FileSysCacheAverageReadTime_AverageBase;

	private static PCID _FileSysCacheAverageReadTime_AverageTimer;

	private static PCID _FileSysCacheAverageWriteTime_AverageBase;

	private static PCID _FileSysCacheWriteTime_AverageTimer;

	private static PCID _DBHit_Rate;

	private static PCID _DBHitRatio_RawBase;

	private static PCID _DBHit_Ratio;

	private static PCID _DBAverageReadTime_AverageBase;

	private static PCID _DBAverageReadTime_AverageTimer;

	private static PCID _CacheHitsPerSecond;

	private static PCID _CacheMissesPerSecond;

	private static PCID _FindersPerSecond;

	private static PCID _SpecificFindersPerSecond;

	private static PCID _GenericInvokersPerSecond;

	private static PCID _IdEnumeratorsPerSecond;

	private static PCID _ScalarsPerSecond;

	private static PCID _AccessCheckersPerSecond;

	private static PCID _CreatorsPerSecond;

	private static PCID _UpdatersPerSecond;

	private static PCID _DeletersPerSecond;

	private static PCID _ChangedIdEnumeratorsPerSecond;

	private static PCID _DeletedIdEnumeratorsPerSecond;

	private static PCID _AssociationNavigatorsPerSecond;

	private static PCID _AssociatorsPerSecond;

	private static PCID _DisassociatorsPerSecond;

	private static PCID _StreamAccessorsPerSecond;

	private static PCID _BinarySecurityDescriptorAccessorsPerSecond;

	private static PCID _BulkSpecificFindersPerSecond;

	private static PCID _BulkAssociatedIdEnumeratorsPerSecond;

	private static PCID _BulkAssociationNavigatorsPerSecond;

	private static PCID _BulkIdEnumeratorsPerSecond;

	private static PCID _TotalCallsPerSecond;

	private static PCID _OnlineFailures;

	public static PCID MssGathererStatusSuccess
	{
		get
		{
			if (_MssGathererStatusSuccess == null)
			{
				_MssGathererStatusSuccess = new PCID(1815902855u);
			}
			return _MssGathererStatusSuccess;
		}
	}

	public static PCID MssGathererStatusSuccessPerSec
	{
		get
		{
			if (_MssGathererStatusSuccessPerSec == null)
			{
				_MssGathererStatusSuccessPerSec = new PCID(1942006421u);
			}
			return _MssGathererStatusSuccessPerSec;
		}
	}

	public static PCID MssGathererStatusError
	{
		get
		{
			if (_MssGathererStatusError == null)
			{
				_MssGathererStatusError = new PCID(1132329939u);
			}
			return _MssGathererStatusError;
		}
	}

	public static PCID MssGathererStatusErrorPerSec
	{
		get
		{
			if (_MssGathererStatusErrorPerSec == null)
			{
				_MssGathererStatusErrorPerSec = new PCID(1948809981u);
			}
			return _MssGathererStatusErrorPerSec;
		}
	}

	public static PCID MssGathererTransactionsProcessed
	{
		get
		{
			if (_MssGathererTransactionsProcessed == null)
			{
				_MssGathererTransactionsProcessed = new PCID(550262369u);
			}
			return _MssGathererTransactionsProcessed;
		}
	}

	public static PCID MssGathererTransactionsProcessedPerSec
	{
		get
		{
			if (_MssGathererTransactionsProcessedPerSec == null)
			{
				_MssGathererTransactionsProcessedPerSec = new PCID(798747915u);
			}
			return _MssGathererTransactionsProcessedPerSec;
		}
	}

	public static PCID MssGathererDeletes
	{
		get
		{
			if (_MssGathererDeletes == null)
			{
				_MssGathererDeletes = new PCID(1240864075u);
			}
			return _MssGathererDeletes;
		}
	}

	public static PCID MssGathererNotModified
	{
		get
		{
			if (_MssGathererNotModified == null)
			{
				_MssGathererNotModified = new PCID(1753100048u);
			}
			return _MssGathererNotModified;
		}
	}

	public static PCID MssGathererSecurityOnly
	{
		get
		{
			if (_MssGathererSecurityOnly == null)
			{
				_MssGathererSecurityOnly = new PCID(1823117396u);
			}
			return _MssGathererSecurityOnly;
		}
	}

	public static PCID MssGathererSecurityOnlyError
	{
		get
		{
			if (_MssGathererSecurityOnlyError == null)
			{
				_MssGathererSecurityOnlyError = new PCID(1237574385u);
			}
			return _MssGathererSecurityOnlyError;
		}
	}

	public static PCID MssGathererDocumentsNoIndex
	{
		get
		{
			if (_MssGathererDocumentsNoIndex == null)
			{
				_MssGathererDocumentsNoIndex = new PCID(1400886952u);
			}
			return _MssGathererDocumentsNoIndex;
		}
	}

	public static PCID MssGathererInProgress
	{
		get
		{
			if (_MssGathererInProgress == null)
			{
				_MssGathererInProgress = new PCID(1240468385u);
			}
			return _MssGathererInProgress;
		}
	}

	public static PCID MssGathererDelayed
	{
		get
		{
			if (_MssGathererDelayed == null)
			{
				_MssGathererDelayed = new PCID(1591081460u);
			}
			return _MssGathererDelayed;
		}
	}

	public static PCID MssGathererQueueLength
	{
		get
		{
			if (_MssGathererQueueLength == null)
			{
				_MssGathererQueueLength = new PCID(1765361601u);
			}
			return _MssGathererQueueLength;
		}
	}

	public static PCID MssGathererCompleteTransactions
	{
		get
		{
			if (_MssGathererCompleteTransactions == null)
			{
				_MssGathererCompleteTransactions = new PCID(546386371u);
			}
			return _MssGathererCompleteTransactions;
		}
	}

	public static PCID MssGathererTransactionsStarted
	{
		get
		{
			if (_MssGathererTransactionsStarted == null)
			{
				_MssGathererTransactionsStarted = new PCID(2010821399u);
			}
			return _MssGathererTransactionsStarted;
		}
	}

	public static PCID MssGathererTransactionsBeingFiltered
	{
		get
		{
			if (_MssGathererTransactionsBeingFiltered == null)
			{
				_MssGathererTransactionsBeingFiltered = new PCID(430431477u);
			}
			return _MssGathererTransactionsBeingFiltered;
		}
	}

	public static PCID MssGathererInLockedQueue
	{
		get
		{
			if (_MssGathererInLockedQueue == null)
			{
				_MssGathererInLockedQueue = new PCID(1726687809u);
			}
			return _MssGathererInLockedQueue;
		}
	}

	public static PCID MssGathererChangesAddModify
	{
		get
		{
			if (_MssGathererChangesAddModify == null)
			{
				_MssGathererChangesAddModify = new PCID(707811954u);
			}
			return _MssGathererChangesAddModify;
		}
	}

	public static PCID MssGathererChangesDelete
	{
		get
		{
			if (_MssGathererChangesDelete == null)
			{
				_MssGathererChangesDelete = new PCID(527433696u);
			}
			return _MssGathererChangesDelete;
		}
	}

	public static PCID MssGathererChangesMoveRename
	{
		get
		{
			if (_MssGathererChangesMoveRename == null)
			{
				_MssGathererChangesMoveRename = new PCID(1246143169u);
			}
			return _MssGathererChangesMoveRename;
		}
	}

	public static PCID MssGathererChangesSecurityOnly
	{
		get
		{
			if (_MssGathererChangesSecurityOnly == null)
			{
				_MssGathererChangesSecurityOnly = new PCID(943762421u);
			}
			return _MssGathererChangesSecurityOnly;
		}
	}

	public static PCID MssGathererCrawlsInProgress
	{
		get
		{
			if (_MssGathererCrawlsInProgress == null)
			{
				_MssGathererCrawlsInProgress = new PCID(1556940231u);
			}
			return _MssGathererCrawlsInProgress;
		}
	}

	public static PCID MssGathererIncrementalCrawls
	{
		get
		{
			if (_MssGathererIncrementalCrawls == null)
			{
				_MssGathererIncrementalCrawls = new PCID(1070378227u);
			}
			return _MssGathererIncrementalCrawls;
		}
	}

	public static PCID MssGathererPaused
	{
		get
		{
			if (_MssGathererPaused == null)
			{
				_MssGathererPaused = new PCID(1382908171u);
			}
			return _MssGathererPaused;
		}
	}

	public static PCID MssGathererRecoveryInProgress
	{
		get
		{
			if (_MssGathererRecoveryInProgress == null)
			{
				_MssGathererRecoveryInProgress = new PCID(873293932u);
			}
			return _MssGathererRecoveryInProgress;
		}
	}

	public static PCID MssGathererLocked
	{
		get
		{
			if (_MssGathererLocked == null)
			{
				_MssGathererLocked = new PCID(723850387u);
			}
			return _MssGathererLocked;
		}
	}

	public static PCID MssGathererMasterFlag
	{
		get
		{
			if (_MssGathererMasterFlag == null)
			{
				_MssGathererMasterFlag = new PCID(681720821u);
			}
			return _MssGathererMasterFlag;
		}
	}

	public static PCID MssGathererRetries
	{
		get
		{
			if (_MssGathererRetries == null)
			{
				_MssGathererRetries = new PCID(1793242019u);
			}
			return _MssGathererRetries;
		}
	}

	public static PCID MssGathererRetriesPerSec
	{
		get
		{
			if (_MssGathererRetriesPerSec == null)
			{
				_MssGathererRetriesPerSec = new PCID(825711532u);
			}
			return _MssGathererRetriesPerSec;
		}
	}

	public static PCID MssGathererLinksIncoming
	{
		get
		{
			if (_MssGathererLinksIncoming == null)
			{
				_MssGathererLinksIncoming = new PCID(1080664724u);
			}
			return _MssGathererLinksIncoming;
		}
	}

	public static PCID MssGathererLinksProcessed2
	{
		get
		{
			if (_MssGathererLinksProcessed2 == null)
			{
				_MssGathererLinksProcessed2 = new PCID(487987882u);
			}
			return _MssGathererLinksProcessed2;
		}
	}

	public static PCID MssGathererLinksDiscovered
	{
		get
		{
			if (_MssGathererLinksDiscovered == null)
			{
				_MssGathererLinksDiscovered = new PCID(763280977u);
			}
			return _MssGathererLinksDiscovered;
		}
	}

	public static PCID MssGathererDocumentsProcessed1
	{
		get
		{
			if (_MssGathererDocumentsProcessed1 == null)
			{
				_MssGathererDocumentsProcessed1 = new PCID(996238227u);
			}
			return _MssGathererDocumentsProcessed1;
		}
	}

	public static PCID MssGathererDocumentsProcessed2
	{
		get
		{
			if (_MssGathererDocumentsProcessed2 == null)
			{
				_MssGathererDocumentsProcessed2 = new PCID(638025837u);
			}
			return _MssGathererDocumentsProcessed2;
		}
	}

	public static PCID AdditionalCounter35
	{
		get
		{
			if (_AdditionalCounter35 == null)
			{
				_AdditionalCounter35 = new PCID(744088679u);
			}
			return _AdditionalCounter35;
		}
	}

	public static PCID AdditionalCounter36
	{
		get
		{
			if (_AdditionalCounter36 == null)
			{
				_AdditionalCounter36 = new PCID(826214297u);
			}
			return _AdditionalCounter36;
		}
	}

	public static PCID AdditionalCounter37
	{
		get
		{
			if (_AdditionalCounter37 == null)
			{
				_AdditionalCounter37 = new PCID(975001907u);
			}
			return _AdditionalCounter37;
		}
	}

	public static PCID AdditionalCounter38
	{
		get
		{
			if (_AdditionalCounter38 == null)
			{
				_AdditionalCounter38 = new PCID(1390425397u);
			}
			return _AdditionalCounter38;
		}
	}

	public static PCID AdditionalCounter39
	{
		get
		{
			if (_AdditionalCounter39 == null)
			{
				_AdditionalCounter39 = new PCID(1505913759u);
			}
			return _AdditionalCounter39;
		}
	}

	public static PCID AdditionalCounter40
	{
		get
		{
			if (_AdditionalCounter40 == null)
			{
				_AdditionalCounter40 = new PCID(462714404u);
			}
			return _AdditionalCounter40;
		}
	}

	public static PCID MssGathererServiceAdminSources
	{
		get
		{
			if (_MssGathererServiceAdminSources == null)
			{
				_MssGathererServiceAdminSources = new PCID(130544434u);
			}
			return _MssGathererServiceAdminSources;
		}
	}

	public static PCID MssGathererServiceHeartBeats
	{
		get
		{
			if (_MssGathererServiceHeartBeats == null)
			{
				_MssGathererServiceHeartBeats = new PCID(1545455338u);
			}
			return _MssGathererServiceHeartBeats;
		}
	}

	public static PCID MssGathererServicePerformanceLevel
	{
		get
		{
			if (_MssGathererServicePerformanceLevel == null)
			{
				_MssGathererServicePerformanceLevel = new PCID(779050731u);
			}
			return _MssGathererServicePerformanceLevel;
		}
	}

	public static PCID MssGathererServiceFilterObjects
	{
		get
		{
			if (_MssGathererServiceFilterObjects == null)
			{
				_MssGathererServiceFilterObjects = new PCID(2002255146u);
			}
			return _MssGathererServiceFilterObjects;
		}
	}

	public static PCID MssGathererServiceRobotThreads
	{
		get
		{
			if (_MssGathererServiceRobotThreads == null)
			{
				_MssGathererServiceRobotThreads = new PCID(1753476103u);
			}
			return _MssGathererServiceRobotThreads;
		}
	}

	public static PCID MssGathererServiceIdleThreads
	{
		get
		{
			if (_MssGathererServiceIdleThreads == null)
			{
				_MssGathererServiceIdleThreads = new PCID(461050649u);
			}
			return _MssGathererServiceIdleThreads;
		}
	}

	public static PCID MssGathererServiceThreadsAccessingNetwork
	{
		get
		{
			if (_MssGathererServiceThreadsAccessingNetwork == null)
			{
				_MssGathererServiceThreadsAccessingNetwork = new PCID(1902799248u);
			}
			return _MssGathererServiceThreadsAccessingNetwork;
		}
	}

	public static PCID MssGathererServiceThreadsInPluggins
	{
		get
		{
			if (_MssGathererServiceThreadsInPluggins == null)
			{
				_MssGathererServiceThreadsInPluggins = new PCID(935728204u);
			}
			return _MssGathererServiceThreadsInPluggins;
		}
	}

	public static PCID MssGathererServiceThreadsCommit
	{
		get
		{
			if (_MssGathererServiceThreadsCommit == null)
			{
				_MssGathererServiceThreadsCommit = new PCID(1437198119u);
			}
			return _MssGathererServiceThreadsCommit;
		}
	}

	public static PCID MssGathererServiceThreadsFlush
	{
		get
		{
			if (_MssGathererServiceThreadsFlush == null)
			{
				_MssGathererServiceThreadsFlush = new PCID(679959485u);
			}
			return _MssGathererServiceThreadsFlush;
		}
	}

	public static PCID MssGathererServiceThreadsLoadTransactions
	{
		get
		{
			if (_MssGathererServiceThreadsLoadTransactions == null)
			{
				_MssGathererServiceThreadsLoadTransactions = new PCID(137882267u);
			}
			return _MssGathererServiceThreadsLoadTransactions;
		}
	}

	public static PCID MssGathererServiceTransactionsCached
	{
		get
		{
			if (_MssGathererServiceTransactionsCached == null)
			{
				_MssGathererServiceTransactionsCached = new PCID(55226058u);
			}
			return _MssGathererServiceTransactionsCached;
		}
	}

	public static PCID MssGathererServiceTransactionsDelayed
	{
		get
		{
			if (_MssGathererServiceTransactionsDelayed == null)
			{
				_MssGathererServiceTransactionsDelayed = new PCID(1514664276u);
			}
			return _MssGathererServiceTransactionsDelayed;
		}
	}

	public static PCID MssGathererServiceFilterProcessesCreated
	{
		get
		{
			if (_MssGathererServiceFilterProcessesCreated == null)
			{
				_MssGathererServiceFilterProcessesCreated = new PCID(1396038083u);
			}
			return _MssGathererServiceFilterProcessesCreated;
		}
	}

	public static PCID MssGathererServiceFilterProcessesCreatedPrimary
	{
		get
		{
			if (_MssGathererServiceFilterProcessesCreatedPrimary == null)
			{
				_MssGathererServiceFilterProcessesCreatedPrimary = new PCID(166497584u);
			}
			return _MssGathererServiceFilterProcessesCreatedPrimary;
		}
	}

	public static PCID MssGathererServiceFilterProcessesCreatedSecondary
	{
		get
		{
			if (_MssGathererServiceFilterProcessesCreatedSecondary == null)
			{
				_MssGathererServiceFilterProcessesCreatedSecondary = new PCID(642974834u);
			}
			return _MssGathererServiceFilterProcessesCreatedSecondary;
		}
	}

	public static PCID MssGathererServiceFilterProcessesCreatedDedicated
	{
		get
		{
			if (_MssGathererServiceFilterProcessesCreatedDedicated == null)
			{
				_MssGathererServiceFilterProcessesCreatedDedicated = new PCID(681339612u);
			}
			return _MssGathererServiceFilterProcessesCreatedDedicated;
		}
	}

	public static PCID MssGathererServiceFilterProcessesCreatedDedicatedSecondary
	{
		get
		{
			if (_MssGathererServiceFilterProcessesCreatedDedicatedSecondary == null)
			{
				_MssGathererServiceFilterProcessesCreatedDedicatedSecondary = new PCID(667444409u);
			}
			return _MssGathererServiceFilterProcessesCreatedDedicatedSecondary;
		}
	}

	public static PCID MssGathererServiceFilterProcessesActive
	{
		get
		{
			if (_MssGathererServiceFilterProcessesActive == null)
			{
				_MssGathererServiceFilterProcessesActive = new PCID(832831711u);
			}
			return _MssGathererServiceFilterProcessesActive;
		}
	}

	public static PCID MssGathererServiceFilterProcessesActivePrimary
	{
		get
		{
			if (_MssGathererServiceFilterProcessesActivePrimary == null)
			{
				_MssGathererServiceFilterProcessesActivePrimary = new PCID(213392399u);
			}
			return _MssGathererServiceFilterProcessesActivePrimary;
		}
	}

	public static PCID MssGathererServiceFilterProcessesActiveSecondary
	{
		get
		{
			if (_MssGathererServiceFilterProcessesActiveSecondary == null)
			{
				_MssGathererServiceFilterProcessesActiveSecondary = new PCID(1217383170u);
			}
			return _MssGathererServiceFilterProcessesActiveSecondary;
		}
	}

	public static PCID MssGathererServiceFilterProcessesActiveDedicated
	{
		get
		{
			if (_MssGathererServiceFilterProcessesActiveDedicated == null)
			{
				_MssGathererServiceFilterProcessesActiveDedicated = new PCID(1178641832u);
			}
			return _MssGathererServiceFilterProcessesActiveDedicated;
		}
	}

	public static PCID MssGathererServiceFilterProcessesActiveDedicatedSecondary
	{
		get
		{
			if (_MssGathererServiceFilterProcessesActiveDedicatedSecondary == null)
			{
				_MssGathererServiceFilterProcessesActiveDedicatedSecondary = new PCID(2143849522u);
			}
			return _MssGathererServiceFilterProcessesActiveDedicatedSecondary;
		}
	}

	public static PCID MssGathererServiceFilterProcessesTerminated1
	{
		get
		{
			if (_MssGathererServiceFilterProcessesTerminated1 == null)
			{
				_MssGathererServiceFilterProcessesTerminated1 = new PCID(1462524893u);
			}
			return _MssGathererServiceFilterProcessesTerminated1;
		}
	}

	public static PCID MssGathererServiceFilterProcessesTerminatedPrimary1
	{
		get
		{
			if (_MssGathererServiceFilterProcessesTerminatedPrimary1 == null)
			{
				_MssGathererServiceFilterProcessesTerminatedPrimary1 = new PCID(1813911472u);
			}
			return _MssGathererServiceFilterProcessesTerminatedPrimary1;
		}
	}

	public static PCID MssGathererServiceFilterProcessesTerminatedSecondary1
	{
		get
		{
			if (_MssGathererServiceFilterProcessesTerminatedSecondary1 == null)
			{
				_MssGathererServiceFilterProcessesTerminatedSecondary1 = new PCID(1036371848u);
			}
			return _MssGathererServiceFilterProcessesTerminatedSecondary1;
		}
	}

	public static PCID MssGathererServiceFilterProcessesTerminatedDedicated1
	{
		get
		{
			if (_MssGathererServiceFilterProcessesTerminatedDedicated1 == null)
			{
				_MssGathererServiceFilterProcessesTerminatedDedicated1 = new PCID(223670905u);
			}
			return _MssGathererServiceFilterProcessesTerminatedDedicated1;
		}
	}

	public static PCID MssGathererServiceFilterProcessesTerminatedDedicatedSecondary1
	{
		get
		{
			if (_MssGathererServiceFilterProcessesTerminatedDedicatedSecondary1 == null)
			{
				_MssGathererServiceFilterProcessesTerminatedDedicatedSecondary1 = new PCID(640812390u);
			}
			return _MssGathererServiceFilterProcessesTerminatedDedicatedSecondary1;
		}
	}

	public static PCID MssGathererServiceFilterProcessesTerminated2
	{
		get
		{
			if (_MssGathererServiceFilterProcessesTerminated2 == null)
			{
				_MssGathererServiceFilterProcessesTerminated2 = new PCID(1246410787u);
			}
			return _MssGathererServiceFilterProcessesTerminated2;
		}
	}

	public static PCID MssGathererServiceFilterProcessesTerminatedPrimary2
	{
		get
		{
			if (_MssGathererServiceFilterProcessesTerminatedPrimary2 == null)
			{
				_MssGathererServiceFilterProcessesTerminatedPrimary2 = new PCID(1903752270u);
			}
			return _MssGathererServiceFilterProcessesTerminatedPrimary2;
		}
	}

	public static PCID MssGathererServiceFilterProcessesTerminatedSecondary2
	{
		get
		{
			if (_MssGathererServiceFilterProcessesTerminatedSecondary2 == null)
			{
				_MssGathererServiceFilterProcessesTerminatedSecondary2 = new PCID(547562618u);
			}
			return _MssGathererServiceFilterProcessesTerminatedSecondary2;
		}
	}

	public static PCID MssGathererServiceFilterProcessesTerminatedDedicated2
	{
		get
		{
			if (_MssGathererServiceFilterProcessesTerminatedDedicated2 == null)
			{
				_MssGathererServiceFilterProcessesTerminatedDedicated2 = new PCID(271716743u);
			}
			return _MssGathererServiceFilterProcessesTerminatedDedicated2;
		}
	}

	public static PCID MssGathererServiceFilterProcessesTerminatedDedicatedSecondary2
	{
		get
		{
			if (_MssGathererServiceFilterProcessesTerminatedDedicatedSecondary2 == null)
			{
				_MssGathererServiceFilterProcessesTerminatedDedicatedSecondary2 = new PCID(995419800u);
			}
			return _MssGathererServiceFilterProcessesTerminatedDedicatedSecondary2;
		}
	}

	public static PCID MssGathererServiceServerObjects
	{
		get
		{
			if (_MssGathererServiceServerObjects == null)
			{
				_MssGathererServiceServerObjects = new PCID(591107900u);
			}
			return _MssGathererServiceServerObjects;
		}
	}

	public static PCID MssGathererServiceServerObjectsCreated
	{
		get
		{
			if (_MssGathererServiceServerObjectsCreated == null)
			{
				_MssGathererServiceServerObjectsCreated = new PCID(305230651u);
			}
			return _MssGathererServiceServerObjectsCreated;
		}
	}

	public static PCID MssGathererServiceDocumentsFiltered
	{
		get
		{
			if (_MssGathererServiceDocumentsFiltered == null)
			{
				_MssGathererServiceDocumentsFiltered = new PCID(1055384908u);
			}
			return _MssGathererServiceDocumentsFiltered;
		}
	}

	public static PCID MssGathererServiceDocumentsFilteredPerSec
	{
		get
		{
			if (_MssGathererServiceDocumentsFilteredPerSec == null)
			{
				_MssGathererServiceDocumentsFilteredPerSec = new PCID(1476829675u);
			}
			return _MssGathererServiceDocumentsFilteredPerSec;
		}
	}

	public static PCID MssGathererServiceFilteredSuccess
	{
		get
		{
			if (_MssGathererServiceFilteredSuccess == null)
			{
				_MssGathererServiceFilteredSuccess = new PCID(1153230495u);
			}
			return _MssGathererServiceFilteredSuccess;
		}
	}

	public static PCID MssGathererServiceFilteredSuccessPerSec
	{
		get
		{
			if (_MssGathererServiceFilteredSuccessPerSec == null)
			{
				_MssGathererServiceFilteredSuccessPerSec = new PCID(1027429117u);
			}
			return _MssGathererServiceFilteredSuccessPerSec;
		}
	}

	public static PCID MssGathererServiceTotalRobotsRequests
	{
		get
		{
			if (_MssGathererServiceTotalRobotsRequests == null)
			{
				_MssGathererServiceTotalRobotsRequests = new PCID(339455383u);
			}
			return _MssGathererServiceTotalRobotsRequests;
		}
	}

	public static PCID MssGathererServiceTimeouts
	{
		get
		{
			if (_MssGathererServiceTimeouts == null)
			{
				_MssGathererServiceTimeouts = new PCID(1893083002u);
			}
			return _MssGathererServiceTimeouts;
		}
	}

	public static PCID MssGathererServiceServersCurrentlyUnavailable
	{
		get
		{
			if (_MssGathererServiceServersCurrentlyUnavailable == null)
			{
				_MssGathererServiceServersCurrentlyUnavailable = new PCID(1712647570u);
			}
			return _MssGathererServiceServersCurrentlyUnavailable;
		}
	}

	public static PCID MssGathererServiceServersUnavailable
	{
		get
		{
			if (_MssGathererServiceServersUnavailable == null)
			{
				_MssGathererServiceServersUnavailable = new PCID(413113126u);
			}
			return _MssGathererServiceServersUnavailable;
		}
	}

	public static PCID MssGathererServiceThreadsExecutingRequests
	{
		get
		{
			if (_MssGathererServiceThreadsExecutingRequests == null)
			{
				_MssGathererServiceThreadsExecutingRequests = new PCID(1488728434u);
			}
			return _MssGathererServiceThreadsExecutingRequests;
		}
	}

	public static PCID MssGathererServiceRequestsBytesGET
	{
		get
		{
			if (_MssGathererServiceRequestsBytesGET == null)
			{
				_MssGathererServiceRequestsBytesGET = new PCID(1397042373u);
			}
			return _MssGathererServiceRequestsBytesGET;
		}
	}

	public static PCID MssGathererServiceThreadsWaitingPipe
	{
		get
		{
			if (_MssGathererServiceThreadsWaitingPipe == null)
			{
				_MssGathererServiceThreadsWaitingPipe = new PCID(1922940214u);
			}
			return _MssGathererServiceThreadsWaitingPipe;
		}
	}

	public static PCID MssGathererServiceRequestsBytesPOST
	{
		get
		{
			if (_MssGathererServiceRequestsBytesPOST == null)
			{
				_MssGathererServiceRequestsBytesPOST = new PCID(876394762u);
			}
			return _MssGathererServiceRequestsBytesPOST;
		}
	}

	public static PCID MssGathererServiceRequestsBytesTotal
	{
		get
		{
			if (_MssGathererServiceRequestsBytesTotal == null)
			{
				_MssGathererServiceRequestsBytesTotal = new PCID(382106110u);
			}
			return _MssGathererServiceRequestsBytesTotal;
		}
	}

	public static PCID MssGathererServiceRequestsBytesTotalPerSec
	{
		get
		{
			if (_MssGathererServiceRequestsBytesTotalPerSec == null)
			{
				_MssGathererServiceRequestsBytesTotalPerSec = new PCID(1378598392u);
			}
			return _MssGathererServiceRequestsBytesTotalPerSec;
		}
	}

	public static PCID MssGathererServiceRequestsGET
	{
		get
		{
			if (_MssGathererServiceRequestsGET == null)
			{
				_MssGathererServiceRequestsGET = new PCID(836869032u);
			}
			return _MssGathererServiceRequestsGET;
		}
	}

	public static PCID MssGathererServiceRequestsPOST
	{
		get
		{
			if (_MssGathererServiceRequestsPOST == null)
			{
				_MssGathererServiceRequestsPOST = new PCID(1869878412u);
			}
			return _MssGathererServiceRequestsPOST;
		}
	}

	public static PCID MssGathererServiceRequestsTotal
	{
		get
		{
			if (_MssGathererServiceRequestsTotal == null)
			{
				_MssGathererServiceRequestsTotal = new PCID(1584117982u);
			}
			return _MssGathererServiceRequestsTotal;
		}
	}

	public static PCID MssGathererServiceRequestsTotalPerSec
	{
		get
		{
			if (_MssGathererServiceRequestsTotalPerSec == null)
			{
				_MssGathererServiceRequestsTotalPerSec = new PCID(2039303829u);
			}
			return _MssGathererServiceRequestsTotalPerSec;
		}
	}

	public static PCID MssGathererServiceRequestsTimeGET
	{
		get
		{
			if (_MssGathererServiceRequestsTimeGET == null)
			{
				_MssGathererServiceRequestsTimeGET = new PCID(436676414u);
			}
			return _MssGathererServiceRequestsTimeGET;
		}
	}

	public static PCID MssGathererServiceRequestsTimePOST
	{
		get
		{
			if (_MssGathererServiceRequestsTimePOST == null)
			{
				_MssGathererServiceRequestsTimePOST = new PCID(1983318664u);
			}
			return _MssGathererServiceRequestsTimePOST;
		}
	}

	public static PCID MssGathererServiceRequestsTimeTotal
	{
		get
		{
			if (_MssGathererServiceRequestsTimeTotal == null)
			{
				_MssGathererServiceRequestsTimeTotal = new PCID(494255097u);
			}
			return _MssGathererServiceRequestsTimeTotal;
		}
	}

	public static PCID MssGathererServiceRequestsTimeTotalAvg
	{
		get
		{
			if (_MssGathererServiceRequestsTimeTotalAvg == null)
			{
				_MssGathererServiceRequestsTimeTotalAvg = new PCID(1330070722u);
			}
			return _MssGathererServiceRequestsTimeTotalAvg;
		}
	}

	public static PCID AdditionalCounter53
	{
		get
		{
			if (_AdditionalCounter53 == null)
			{
				_AdditionalCounter53 = new PCID(615267155u);
			}
			return _AdditionalCounter53;
		}
	}

	public static PCID AdditionalCounter54
	{
		get
		{
			if (_AdditionalCounter54 == null)
			{
				_AdditionalCounter54 = new PCID(356753925u);
			}
			return _AdditionalCounter54;
		}
	}

	public static PCID AdditionalCounter55
	{
		get
		{
			if (_AdditionalCounter55 == null)
			{
				_AdditionalCounter55 = new PCID(509738159u);
			}
			return _AdditionalCounter55;
		}
	}

	public static PCID MssGathererServiceGlobalCacheScopes
	{
		get
		{
			if (_MssGathererServiceGlobalCacheScopes == null)
			{
				_MssGathererServiceGlobalCacheScopes = new PCID(418116303u);
			}
			return _MssGathererServiceGlobalCacheScopes;
		}
	}

	public static PCID MssGathererServiceGlobalCacheSiteCollections
	{
		get
		{
			if (_MssGathererServiceGlobalCacheSiteCollections == null)
			{
				_MssGathererServiceGlobalCacheSiteCollections = new PCID(1187076143u);
			}
			return _MssGathererServiceGlobalCacheSiteCollections;
		}
	}

	public static PCID MssGathererServiceGlobalCacheSites
	{
		get
		{
			if (_MssGathererServiceGlobalCacheSites == null)
			{
				_MssGathererServiceGlobalCacheSites = new PCID(794535626u);
			}
			return _MssGathererServiceGlobalCacheSites;
		}
	}

	public static PCID MssGathererServiceGlobalCacheLists
	{
		get
		{
			if (_MssGathererServiceGlobalCacheLists == null)
			{
				_MssGathererServiceGlobalCacheLists = new PCID(1413097240u);
			}
			return _MssGathererServiceGlobalCacheLists;
		}
	}

	public static PCID MssGathererServiceGlobalCacheObjects
	{
		get
		{
			if (_MssGathererServiceGlobalCacheObjects == null)
			{
				_MssGathererServiceGlobalCacheObjects = new PCID(1243914333u);
			}
			return _MssGathererServiceGlobalCacheObjects;
		}
	}

	public static PCID MssGathererServiceGlobalCacheSize
	{
		get
		{
			if (_MssGathererServiceGlobalCacheSize == null)
			{
				_MssGathererServiceGlobalCacheSize = new PCID(1203845645u);
			}
			return _MssGathererServiceGlobalCacheSize;
		}
	}

	public static PCID MssGathererServiceGlobalCacheHits
	{
		get
		{
			if (_MssGathererServiceGlobalCacheHits == null)
			{
				_MssGathererServiceGlobalCacheHits = new PCID(2122874644u);
			}
			return _MssGathererServiceGlobalCacheHits;
		}
	}

	public static PCID MssGathererServiceGlobalCacheMisses
	{
		get
		{
			if (_MssGathererServiceGlobalCacheMisses == null)
			{
				_MssGathererServiceGlobalCacheMisses = new PCID(241110433u);
			}
			return _MssGathererServiceGlobalCacheMisses;
		}
	}

	public static PCID MssGathererServiceNumObjectCaches
	{
		get
		{
			if (_MssGathererServiceNumObjectCaches == null)
			{
				_MssGathererServiceNumObjectCaches = new PCID(981449945u);
			}
			return _MssGathererServiceNumObjectCaches;
		}
	}

	public static PCID MssGathererServiceOneNoteSectionsTotal
	{
		get
		{
			if (_MssGathererServiceOneNoteSectionsTotal == null)
			{
				_MssGathererServiceOneNoteSectionsTotal = new PCID(1486048788u);
			}
			return _MssGathererServiceOneNoteSectionsTotal;
		}
	}

	public static PCID MssGathererServiceOneNotePagesTotal
	{
		get
		{
			if (_MssGathererServiceOneNotePagesTotal == null)
			{
				_MssGathererServiceOneNotePagesTotal = new PCID(450781757u);
			}
			return _MssGathererServiceOneNotePagesTotal;
		}
	}

	public static PCID MssGathererServiceOneNotePageListItemXMLHits
	{
		get
		{
			if (_MssGathererServiceOneNotePageListItemXMLHits == null)
			{
				_MssGathererServiceOneNotePageListItemXMLHits = new PCID(1720697206u);
			}
			return _MssGathererServiceOneNotePageListItemXMLHits;
		}
	}

	public static PCID MssGathererServiceOneNotePageListItemXMLMisses
	{
		get
		{
			if (_MssGathererServiceOneNotePageListItemXMLMisses == null)
			{
				_MssGathererServiceOneNotePageListItemXMLMisses = new PCID(1338865940u);
			}
			return _MssGathererServiceOneNotePageListItemXMLMisses;
		}
	}

	public static PCID MssGathererServiceOneNotePageDataHits
	{
		get
		{
			if (_MssGathererServiceOneNotePageDataHits == null)
			{
				_MssGathererServiceOneNotePageDataHits = new PCID(1086535717u);
			}
			return _MssGathererServiceOneNotePageDataHits;
		}
	}

	public static PCID MssGathererServiceOneNotePageDataMisses
	{
		get
		{
			if (_MssGathererServiceOneNotePageDataMisses == null)
			{
				_MssGathererServiceOneNotePageDataMisses = new PCID(1232578792u);
			}
			return _MssGathererServiceOneNotePageDataMisses;
		}
	}

	public static PCID MssGathererServiceOneNotePageDataMissesDouble
	{
		get
		{
			if (_MssGathererServiceOneNotePageDataMissesDouble == null)
			{
				_MssGathererServiceOneNotePageDataMissesDouble = new PCID(1670460084u);
			}
			return _MssGathererServiceOneNotePageDataMissesDouble;
		}
	}

	public static PCID MssGathererLinksProcessed
	{
		get
		{
			if (_MssGathererLinksProcessed == null)
			{
				_MssGathererLinksProcessed = new PCID(469610074u);
			}
			return _MssGathererLinksProcessed;
		}
	}

	public static PCID MssGathererLinksWaiting
	{
		get
		{
			if (_MssGathererLinksWaiting == null)
			{
				_MssGathererLinksWaiting = new PCID(901433013u);
			}
			return _MssGathererLinksWaiting;
		}
	}

	public static PCID MssGathererDocumentsInCrawlQueue
	{
		get
		{
			if (_MssGathererDocumentsInCrawlQueue == null)
			{
				_MssGathererDocumentsInCrawlQueue = new PCID(961975766u);
			}
			return _MssGathererDocumentsInCrawlQueue;
		}
	}

	public static PCID MssGathererDocumentsInHistory
	{
		get
		{
			if (_MssGathererDocumentsInHistory == null)
			{
				_MssGathererDocumentsInHistory = new PCID(520876849u);
			}
			return _MssGathererDocumentsInHistory;
		}
	}

	public static PCID MssGathererDatabaseSize
	{
		get
		{
			if (_MssGathererDatabaseSize == null)
			{
				_MssGathererDatabaseSize = new PCID(2108191414u);
			}
			return _MssGathererDatabaseSize;
		}
	}

	public static PCID MssGathererLinksTasks
	{
		get
		{
			if (_MssGathererLinksTasks == null)
			{
				_MssGathererLinksTasks = new PCID(791129526u);
			}
			return _MssGathererLinksTasks;
		}
	}

	public static PCID AdditionalCounter68
	{
		get
		{
			if (_AdditionalCounter68 == null)
			{
				_AdditionalCounter68 = new PCID(104586854u);
			}
			return _AdditionalCounter68;
		}
	}

	public static PCID AdditionalCounter69
	{
		get
		{
			if (_AdditionalCounter69 == null)
			{
				_AdditionalCounter69 = new PCID(219775180u);
			}
			return _AdditionalCounter69;
		}
	}

	public static PCID AdditionalCounter70
	{
		get
		{
			if (_AdditionalCounter70 == null)
			{
				_AdditionalCounter70 = new PCID(2104985023u);
			}
			return _AdditionalCounter70;
		}
	}

	public static PCID AdditionalCounter71
	{
		get
		{
			if (_AdditionalCounter71 == null)
			{
				_AdditionalCounter71 = new PCID(1985338133u);
			}
			return _AdditionalCounter71;
		}
	}

	public static PCID AdditionalCounter72
	{
		get
		{
			if (_AdditionalCounter72 == null)
			{
				_AdditionalCounter72 = new PCID(1798519019u);
			}
			return _AdditionalCounter72;
		}
	}

	public static PCID AdditionalCounter73
	{
		get
		{
			if (_AdditionalCounter73 == null)
			{
				_AdditionalCounter73 = new PCID(1611753025u);
			}
			return _AdditionalCounter73;
		}
	}

	public static PCID AdditionalCounter74
	{
		get
		{
			if (_AdditionalCounter74 == null)
			{
				_AdditionalCounter74 = new PCID(1375665943u);
			}
			return _AdditionalCounter74;
		}
	}

	public static PCID AdditionalCounter75
	{
		get
		{
			if (_AdditionalCounter75 == null)
			{
				_AdditionalCounter75 = new PCID(1524408765u);
			}
			return _AdditionalCounter75;
		}
	}

	public static PCID MssContentPIAvgBatchDocumentCount
	{
		get
		{
			if (_MssContentPIAvgBatchDocumentCount == null)
			{
				_MssContentPIAvgBatchDocumentCount = new PCID(405310614u);
			}
			return _MssContentPIAvgBatchDocumentCount;
		}
	}

	public static PCID MssContentPIAvgBatchDocumentCount_recent
	{
		get
		{
			if (_MssContentPIAvgBatchDocumentCount_recent == null)
			{
				_MssContentPIAvgBatchDocumentCount_recent = new PCID(942575804u);
			}
			return _MssContentPIAvgBatchDocumentCount_recent;
		}
	}

	public static PCID MssContentPIAvgBatchSize
	{
		get
		{
			if (_MssContentPIAvgBatchSize == null)
			{
				_MssContentPIAvgBatchSize = new PCID(845193482u);
			}
			return _MssContentPIAvgBatchSize;
		}
	}

	public static PCID MssContentPIAvgBatchSize_recent
	{
		get
		{
			if (_MssContentPIAvgBatchSize_recent == null)
			{
				_MssContentPIAvgBatchSize_recent = new PCID(1078942587u);
			}
			return _MssContentPIAvgBatchSize_recent;
		}
	}

	public static PCID MssContentPIAvgCallbackTime
	{
		get
		{
			if (_MssContentPIAvgCallbackTime == null)
			{
				_MssContentPIAvgCallbackTime = new PCID(2026103772u);
			}
			return _MssContentPIAvgCallbackTime;
		}
	}

	public static PCID MssContentPIAvgCallbackTime_recent
	{
		get
		{
			if (_MssContentPIAvgCallbackTime_recent == null)
			{
				_MssContentPIAvgCallbackTime_recent = new PCID(544226346u);
			}
			return _MssContentPIAvgCallbackTime_recent;
		}
	}

	public static PCID MssContentPIAvgSubmitTime
	{
		get
		{
			if (_MssContentPIAvgSubmitTime == null)
			{
				_MssContentPIAvgSubmitTime = new PCID(604648076u);
			}
			return _MssContentPIAvgSubmitTime;
		}
	}

	public static PCID MssContentPIAvgSubmitTime_recent
	{
		get
		{
			if (_MssContentPIAvgSubmitTime_recent == null)
			{
				_MssContentPIAvgSubmitTime_recent = new PCID(1123165106u);
			}
			return _MssContentPIAvgSubmitTime_recent;
		}
	}

	public static PCID MssContentPIBatchesReadyByDocumentCount
	{
		get
		{
			if (_MssContentPIBatchesReadyByDocumentCount == null)
			{
				_MssContentPIBatchesReadyByDocumentCount = new PCID(892444089u);
			}
			return _MssContentPIBatchesReadyByDocumentCount;
		}
	}

	public static PCID MssContentPIBatchesReadyBySize
	{
		get
		{
			if (_MssContentPIBatchesReadyBySize == null)
			{
				_MssContentPIBatchesReadyBySize = new PCID(1742552034u);
			}
			return _MssContentPIBatchesReadyBySize;
		}
	}

	public static PCID MssContentPIBatchesReadyByTimeout
	{
		get
		{
			if (_MssContentPIBatchesReadyByTimeout == null)
			{
				_MssContentPIBatchesReadyByTimeout = new PCID(1394887527u);
			}
			return _MssContentPIBatchesReadyByTimeout;
		}
	}

	public static PCID MssContentPIBatchesSingleDocument
	{
		get
		{
			if (_MssContentPIBatchesSingleDocument == null)
			{
				_MssContentPIBatchesSingleDocument = new PCID(956152740u);
			}
			return _MssContentPIBatchesSingleDocument;
		}
	}

	public static PCID MssContentPICSSReconnects
	{
		get
		{
			if (_MssContentPICSSReconnects == null)
			{
				_MssContentPICSSReconnects = new PCID(103492992u);
			}
			return _MssContentPICSSReconnects;
		}
	}

	public static PCID MssContentPICTSSessionRefresh
	{
		get
		{
			if (_MssContentPICTSSessionRefresh == null)
			{
				_MssContentPICTSSessionRefresh = new PCID(319700049u);
			}
			return _MssContentPICTSSessionRefresh;
		}
	}

	public static PCID MssContentPICTSSessionCreated
	{
		get
		{
			if (_MssContentPICTSSessionCreated == null)
			{
				_MssContentPICTSSessionCreated = new PCID(772938512u);
			}
			return _MssContentPICTSSessionCreated;
		}
	}

	public static PCID MssContentPICTSSessionClosed
	{
		get
		{
			if (_MssContentPICTSSessionClosed == null)
			{
				_MssContentPICTSSessionClosed = new PCID(1031678689u);
			}
			return _MssContentPICTSSessionClosed;
		}
	}

	public static PCID MssContentPICTSSessionLost
	{
		get
		{
			if (_MssContentPICTSSessionLost == null)
			{
				_MssContentPICTSSessionLost = new PCID(1243112032u);
			}
			return _MssContentPICTSSessionLost;
		}
	}

	public static PCID MssContentPICTSSessionDocumentLost
	{
		get
		{
			if (_MssContentPICTSSessionDocumentLost == null)
			{
				_MssContentPICTSSessionDocumentLost = new PCID(486446905u);
			}
			return _MssContentPICTSSessionDocumentLost;
		}
	}

	public static PCID MssContentPICTSSessionNoCallbacks
	{
		get
		{
			if (_MssContentPICTSSessionNoCallbacks == null)
			{
				_MssContentPICTSSessionNoCallbacks = new PCID(1027532740u);
			}
			return _MssContentPICTSSessionNoCallbacks;
		}
	}

	public static PCID MssContentPIDocumentsFailedCallback
	{
		get
		{
			if (_MssContentPIDocumentsFailedCallback == null)
			{
				_MssContentPIDocumentsFailedCallback = new PCID(431804015u);
			}
			return _MssContentPIDocumentsFailedCallback;
		}
	}

	public static PCID MssContentPIDocumentsFailedInSubmit
	{
		get
		{
			if (_MssContentPIDocumentsFailedInSubmit == null)
			{
				_MssContentPIDocumentsFailedInSubmit = new PCID(1391270990u);
			}
			return _MssContentPIDocumentsFailedInSubmit;
		}
	}

	public static PCID MssContentPIDocumentsLost
	{
		get
		{
			if (_MssContentPIDocumentsLost == null)
			{
				_MssContentPIDocumentsLost = new PCID(1183308718u);
			}
			return _MssContentPIDocumentsLost;
		}
	}

	public static PCID MssContentPIRetriesLostDocuments
	{
		get
		{
			if (_MssContentPIRetriesLostDocuments == null)
			{
				_MssContentPIRetriesLostDocuments = new PCID(444916431u);
			}
			return _MssContentPIRetriesLostDocuments;
		}
	}

	public static PCID MssContentPIDocumentsRetriesAfterFailedSubmit
	{
		get
		{
			if (_MssContentPIDocumentsRetriesAfterFailedSubmit == null)
			{
				_MssContentPIDocumentsRetriesAfterFailedSubmit = new PCID(795018483u);
			}
			return _MssContentPIDocumentsRetriesAfterFailedSubmit;
		}
	}

	public static PCID MssContentPIDocumentsRetriesAfterTransientError
	{
		get
		{
			if (_MssContentPIDocumentsRetriesAfterTransientError == null)
			{
				_MssContentPIDocumentsRetriesAfterTransientError = new PCID(685119753u);
			}
			return _MssContentPIDocumentsRetriesAfterTransientError;
		}
	}

	public static PCID MssContentPIItemsReady
	{
		get
		{
			if (_MssContentPIItemsReady == null)
			{
				_MssContentPIItemsReady = new PCID(1920568888u);
			}
			return _MssContentPIItemsReady;
		}
	}

	public static PCID MssContentPIItemsSubmitted
	{
		get
		{
			if (_MssContentPIItemsSubmitted == null)
			{
				_MssContentPIItemsSubmitted = new PCID(651556192u);
			}
			return _MssContentPIItemsSubmitted;
		}
	}

	public static PCID MssContentPIItemsDone
	{
		get
		{
			if (_MssContentPIItemsDone == null)
			{
				_MssContentPIItemsDone = new PCID(1762829146u);
			}
			return _MssContentPIItemsDone;
		}
	}

	public static PCID MssContentPIItemsInPlugin
	{
		get
		{
			if (_MssContentPIItemsInPlugin == null)
			{
				_MssContentPIItemsInPlugin = new PCID(1772737632u);
			}
			return _MssContentPIItemsInPlugin;
		}
	}

	public static PCID MssContentPITimeoutExceptions
	{
		get
		{
			if (_MssContentPITimeoutExceptions == null)
			{
				_MssContentPITimeoutExceptions = new PCID(985645434u);
			}
			return _MssContentPITimeoutExceptions;
		}
	}

	public static PCID MssContentPIMetadataBytes
	{
		get
		{
			if (_MssContentPIMetadataBytes == null)
			{
				_MssContentPIMetadataBytes = new PCID(1051764099u);
			}
			return _MssContentPIMetadataBytes;
		}
	}

	public static PCID MssContentPIDocumentBytes
	{
		get
		{
			if (_MssContentPIDocumentBytes == null)
			{
				_MssContentPIDocumentBytes = new PCID(1164946902u);
			}
			return _MssContentPIDocumentBytes;
		}
	}

	public static PCID MssAzurePIItemsReady
	{
		get
		{
			if (_MssAzurePIItemsReady == null)
			{
				_MssAzurePIItemsReady = new PCID(1223878669u);
			}
			return _MssAzurePIItemsReady;
		}
	}

	public static PCID MssAzurePIItemsSubmitted
	{
		get
		{
			if (_MssAzurePIItemsSubmitted == null)
			{
				_MssAzurePIItemsSubmitted = new PCID(1138828314u);
			}
			return _MssAzurePIItemsSubmitted;
		}
	}

	public static PCID MssAzurePIItemsDone
	{
		get
		{
			if (_MssAzurePIItemsDone == null)
			{
				_MssAzurePIItemsDone = new PCID(1713907770u);
			}
			return _MssAzurePIItemsDone;
		}
	}

	public static PCID MssAzurePIItemsRetried
	{
		get
		{
			if (_MssAzurePIItemsRetried == null)
			{
				_MssAzurePIItemsRetried = new PCID(2064252268u);
			}
			return _MssAzurePIItemsRetried;
		}
	}

	public static PCID MssAzurePIBatchesReadySize
	{
		get
		{
			if (_MssAzurePIBatchesReadySize == null)
			{
				_MssAzurePIBatchesReadySize = new PCID(1992591185u);
			}
			return _MssAzurePIBatchesReadySize;
		}
	}

	public static PCID MssAzurePIBatchesReadyDocCount
	{
		get
		{
			if (_MssAzurePIBatchesReadyDocCount == null)
			{
				_MssAzurePIBatchesReadyDocCount = new PCID(333824121u);
			}
			return _MssAzurePIBatchesReadyDocCount;
		}
	}

	public static PCID MssAzurePIBatchesReadyTimeout
	{
		get
		{
			if (_MssAzurePIBatchesReadyTimeout == null)
			{
				_MssAzurePIBatchesReadyTimeout = new PCID(395041997u);
			}
			return _MssAzurePIBatchesReadyTimeout;
		}
	}

	public static PCID MssAzurePIBatchesRetried
	{
		get
		{
			if (_MssAzurePIBatchesRetried == null)
			{
				_MssAzurePIBatchesRetried = new PCID(1549091174u);
			}
			return _MssAzurePIBatchesRetried;
		}
	}

	public static PCID MssAzurePIBytesSent
	{
		get
		{
			if (_MssAzurePIBytesSent == null)
			{
				_MssAzurePIBytesSent = new PCID(93816153u);
			}
			return _MssAzurePIBytesSent;
		}
	}

	public static PCID MssAzurePIItemsFailed
	{
		get
		{
			if (_MssAzurePIItemsFailed == null)
			{
				_MssAzurePIItemsFailed = new PCID(488262029u);
			}
			return _MssAzurePIItemsFailed;
		}
	}

	public static PCID MssAzurePIThreadsSubmitInProgress
	{
		get
		{
			if (_MssAzurePIThreadsSubmitInProgress == null)
			{
				_MssAzurePIThreadsSubmitInProgress = new PCID(1029534631u);
			}
			return _MssAzurePIThreadsSubmitInProgress;
		}
	}

	public static PCID MssAzurePIBatchesDone
	{
		get
		{
			if (_MssAzurePIBatchesDone == null)
			{
				_MssAzurePIBatchesDone = new PCID(1938641642u);
			}
			return _MssAzurePIBatchesDone;
		}
	}

	public static PCID MssAzurePIAverageBatchSubmitTime
	{
		get
		{
			if (_MssAzurePIAverageBatchSubmitTime == null)
			{
				_MssAzurePIAverageBatchSubmitTime = new PCID(120734074u);
			}
			return _MssAzurePIAverageBatchSubmitTime;
		}
	}

	public static PCID MssAzurePIAverageProcessingTime
	{
		get
		{
			if (_MssAzurePIAverageProcessingTime == null)
			{
				_MssAzurePIAverageProcessingTime = new PCID(632141514u);
			}
			return _MssAzurePIAverageProcessingTime;
		}
	}

	public static PCID MssAzurePIAverageCheckStatusTime
	{
		get
		{
			if (_MssAzurePIAverageCheckStatusTime == null)
			{
				_MssAzurePIAverageCheckStatusTime = new PCID(1320280772u);
			}
			return _MssAzurePIAverageCheckStatusTime;
		}
	}

	public static PCID MssAzurePIThreadsStatusInProgress
	{
		get
		{
			if (_MssAzurePIThreadsStatusInProgress == null)
			{
				_MssAzurePIThreadsStatusInProgress = new PCID(1630054200u);
			}
			return _MssAzurePIThreadsStatusInProgress;
		}
	}

	public static PCID MssAzurePIItemsRequestStatus
	{
		get
		{
			if (_MssAzurePIItemsRequestStatus == null)
			{
				_MssAzurePIItemsRequestStatus = new PCID(457436748u);
			}
			return _MssAzurePIItemsRequestStatus;
		}
	}

	public static PCID MssAzurePIItemsReadyCC1
	{
		get
		{
			if (_MssAzurePIItemsReadyCC1 == null)
			{
				_MssAzurePIItemsReadyCC1 = new PCID(1610008062u);
			}
			return _MssAzurePIItemsReadyCC1;
		}
	}

	public static PCID MssAzurePIItemsSubmittedCC1
	{
		get
		{
			if (_MssAzurePIItemsSubmittedCC1 == null)
			{
				_MssAzurePIItemsSubmittedCC1 = new PCID(1282719610u);
			}
			return _MssAzurePIItemsSubmittedCC1;
		}
	}

	public static PCID MssAzurePIItemsDoneCC1
	{
		get
		{
			if (_MssAzurePIItemsDoneCC1 == null)
			{
				_MssAzurePIItemsDoneCC1 = new PCID(486658085u);
			}
			return _MssAzurePIItemsDoneCC1;
		}
	}

	public static PCID MssAzurePIAverageBatchSize
	{
		get
		{
			if (_MssAzurePIAverageBatchSize == null)
			{
				_MssAzurePIAverageBatchSize = new PCID(911069300u);
			}
			return _MssAzurePIAverageBatchSize;
		}
	}

	public static PCID MssAzurePIAverageBatchDocCount
	{
		get
		{
			if (_MssAzurePIAverageBatchDocCount == null)
			{
				_MssAzurePIAverageBatchDocCount = new PCID(2121234660u);
			}
			return _MssAzurePIAverageBatchDocCount;
		}
	}

	public static PCID AdditionalCounter85
	{
		get
		{
			if (_AdditionalCounter85 == null)
			{
				_AdditionalCounter85 = new PCID(1481597723u);
			}
			return _AdditionalCounter85;
		}
	}

	public static PCID AdditionalCounter86
	{
		get
		{
			if (_AdditionalCounter86 == null)
			{
				_AdditionalCounter86 = new PCID(1160347877u);
			}
			return _AdditionalCounter86;
		}
	}

	public static PCID AdditionalCounter87
	{
		get
		{
			if (_AdditionalCounter87 == null)
			{
				_AdditionalCounter87 = new PCID(1309400655u);
			}
			return _AdditionalCounter87;
		}
	}

	public static PCID AdditionalCounter88
	{
		get
		{
			if (_AdditionalCounter88 == null)
			{
				_AdditionalCounter88 = new PCID(653701705u);
			}
			return _AdditionalCounter88;
		}
	}

	public static PCID AdditionalCounter89
	{
		get
		{
			if (_AdditionalCounter89 == null)
			{
				_AdditionalCounter89 = new PCID(768928995u);
			}
			return _AdditionalCounter89;
		}
	}

	public static PCID AdditionalCounter90
	{
		get
		{
			if (_AdditionalCounter90 == null)
			{
				_AdditionalCounter90 = new PCID(1572530578u);
			}
			return _AdditionalCounter90;
		}
	}

	public static PCID AdditionalCounter91
	{
		get
		{
			if (_AdditionalCounter91 == null)
			{
				_AdditionalCounter91 = new PCID(1452848956u);
			}
			return _AdditionalCounter91;
		}
	}

	public static PCID AdditionalCounter92
	{
		get
		{
			if (_AdditionalCounter92 == null)
			{
				_AdditionalCounter92 = new PCID(1274959046u);
			}
			return _AdditionalCounter92;
		}
	}

	public static PCID AdditionalCounter93
	{
		get
		{
			if (_AdditionalCounter93 == null)
			{
				_AdditionalCounter93 = new PCID(1088162416u);
			}
			return _AdditionalCounter93;
		}
	}

	public static PCID AdditionalCounter94
	{
		get
		{
			if (_AdditionalCounter94 == null)
			{
				_AdditionalCounter94 = new PCID(1899205434u);
			}
			return _AdditionalCounter94;
		}
	}

	public static PCID AdditionalCounter95
	{
		get
		{
			if (_AdditionalCounter95 == null)
			{
				_AdditionalCounter95 = new PCID(2047987092u);
			}
			return _AdditionalCounter95;
		}
	}

	public static PCID QueryLoadBalancerSuccesses
	{
		get
		{
			if (_QueryLoadBalancerSuccesses == null)
			{
				_QueryLoadBalancerSuccesses = new PCID(397382539u);
			}
			return _QueryLoadBalancerSuccesses;
		}
	}

	public static PCID QueryLoadBalancerErrors
	{
		get
		{
			if (_QueryLoadBalancerErrors == null)
			{
				_QueryLoadBalancerErrors = new PCID(1073431809u);
			}
			return _QueryLoadBalancerErrors;
		}
	}

	public static PCID QueryLoadBalancerTimeouts
	{
		get
		{
			if (_QueryLoadBalancerTimeouts == null)
			{
				_QueryLoadBalancerTimeouts = new PCID(1988130943u);
			}
			return _QueryLoadBalancerTimeouts;
		}
	}

	public static PCID QueryLoadBalancerRetries
	{
		get
		{
			if (_QueryLoadBalancerRetries == null)
			{
				_QueryLoadBalancerRetries = new PCID(948397701u);
			}
			return _QueryLoadBalancerRetries;
		}
	}

	public static PCID QueryDirectProbeFailures
	{
		get
		{
			if (_QueryDirectProbeFailures == null)
			{
				_QueryDirectProbeFailures = new PCID(244581386u);
			}
			return _QueryDirectProbeFailures;
		}
	}

	public static PCID QueryDirectProbeTimeouts
	{
		get
		{
			if (_QueryDirectProbeTimeouts == null)
			{
				_QueryDirectProbeTimeouts = new PCID(1999823466u);
			}
			return _QueryDirectProbeTimeouts;
		}
	}

	public static PCID QueryDirectProbeLongTimeouts
	{
		get
		{
			if (_QueryDirectProbeLongTimeouts == null)
			{
				_QueryDirectProbeLongTimeouts = new PCID(97389763u);
			}
			return _QueryDirectProbeLongTimeouts;
		}
	}

	public static PCID QueryDirectProbeAndExecuteFailures
	{
		get
		{
			if (_QueryDirectProbeAndExecuteFailures == null)
			{
				_QueryDirectProbeAndExecuteFailures = new PCID(41695496u);
			}
			return _QueryDirectProbeAndExecuteFailures;
		}
	}

	public static PCID QueryDirectProbeLongTimeoutAndExecuteFailures
	{
		get
		{
			if (_QueryDirectProbeLongTimeoutAndExecuteFailures == null)
			{
				_QueryDirectProbeLongTimeoutAndExecuteFailures = new PCID(117276509u);
			}
			return _QueryDirectProbeLongTimeoutAndExecuteFailures;
		}
	}

	public static PCID QueryClientFailures
	{
		get
		{
			if (_QueryClientFailures == null)
			{
				_QueryClientFailures = new PCID(2039431434u);
			}
			return _QueryClientFailures;
		}
	}

	public static PCID QueryNetworkFailures
	{
		get
		{
			if (_QueryNetworkFailures == null)
			{
				_QueryNetworkFailures = new PCID(1388394263u);
			}
			return _QueryNetworkFailures;
		}
	}

	public static PCID QueryServerFailures
	{
		get
		{
			if (_QueryServerFailures == null)
			{
				_QueryServerFailures = new PCID(1580169252u);
			}
			return _QueryServerFailures;
		}
	}

	public static PCID QueryConsecutiveFailures
	{
		get
		{
			if (_QueryConsecutiveFailures == null)
			{
				_QueryConsecutiveFailures = new PCID(658072873u);
			}
			return _QueryConsecutiveFailures;
		}
	}

	public static PCID QuerySlowChannelCreations
	{
		get
		{
			if (_QuerySlowChannelCreations == null)
			{
				_QuerySlowChannelCreations = new PCID(881824811u);
			}
			return _QuerySlowChannelCreations;
		}
	}

	public static PCID MssGathererDatabaseDocumentsDone
	{
		get
		{
			if (_MssGathererDatabaseDocumentsDone == null)
			{
				_MssGathererDatabaseDocumentsDone = new PCID(571804721u);
			}
			return _MssGathererDatabaseDocumentsDone;
		}
	}

	public static PCID MssGathererDatabaseTransactionsInProgress
	{
		get
		{
			if (_MssGathererDatabaseTransactionsInProgress == null)
			{
				_MssGathererDatabaseTransactionsInProgress = new PCID(1071890638u);
			}
			return _MssGathererDatabaseTransactionsInProgress;
		}
	}

	public static PCID MssGathererDatabaseTransactionsCompleted
	{
		get
		{
			if (_MssGathererDatabaseTransactionsCompleted == null)
			{
				_MssGathererDatabaseTransactionsCompleted = new PCID(2117960194u);
			}
			return _MssGathererDatabaseTransactionsCompleted;
		}
	}

	public static PCID MssGathererDatabaseCountQueryCrawlDone
	{
		get
		{
			if (_MssGathererDatabaseCountQueryCrawlDone == null)
			{
				_MssGathererDatabaseCountQueryCrawlDone = new PCID(72491365u);
			}
			return _MssGathererDatabaseCountQueryCrawlDone;
		}
	}

	public static PCID MssGathererDatabaseCountLoadTransactions
	{
		get
		{
			if (_MssGathererDatabaseCountLoadTransactions == null)
			{
				_MssGathererDatabaseCountLoadTransactions = new PCID(1447997372u);
			}
			return _MssGathererDatabaseCountLoadTransactions;
		}
	}

	public static PCID MssGathererDatabaseCountCommitTransactions
	{
		get
		{
			if (_MssGathererDatabaseCountCommitTransactions == null)
			{
				_MssGathererDatabaseCountCommitTransactions = new PCID(1033859118u);
			}
			return _MssGathererDatabaseCountCommitTransactions;
		}
	}

	public static PCID GlobalHeapSize_Count
	{
		get
		{
			if (_GlobalHeapSize_Count == null)
			{
				_GlobalHeapSize_Count = new PCID(905667685u);
			}
			return _GlobalHeapSize_Count;
		}
	}

	public static PCID NativeHeap_Count
	{
		get
		{
			if (_NativeHeap_Count == null)
			{
				_NativeHeap_Count = new PCID(1761025647u);
			}
			return _NativeHeap_Count;
		}
	}

	public static PCID ActiveHeap_Count
	{
		get
		{
			if (_ActiveHeap_Count == null)
			{
				_ActiveHeap_Count = new PCID(1505424089u);
			}
			return _ActiveHeap_Count;
		}
	}

	public static PCID NativeHeapSize_Count
	{
		get
		{
			if (_NativeHeapSize_Count == null)
			{
				_NativeHeapSize_Count = new PCID(118540438u);
			}
			return _NativeHeapSize_Count;
		}
	}

	public static PCID SPThread_Count
	{
		get
		{
			if (_SPThread_Count == null)
			{
				_SPThread_Count = new PCID(891275685u);
			}
			return _SPThread_Count;
		}
	}

	public static PCID IncomingRate_Count
	{
		get
		{
			if (_IncomingRate_Count == null)
			{
				_IncomingRate_Count = new PCID(666955478u);
			}
			return _IncomingRate_Count;
		}
	}

	public static PCID RejectRate_Count
	{
		get
		{
			if (_RejectRate_Count == null)
			{
				_RejectRate_Count = new PCID(504660313u);
			}
			return _RejectRate_Count;
		}
	}

	public static PCID CurrentRequest_Count
	{
		get
		{
			if (_CurrentRequest_Count == null)
			{
				_CurrentRequest_Count = new PCID(117139445u);
			}
			return _CurrentRequest_Count;
		}
	}

	public static PCID Response_Time
	{
		get
		{
			if (_Response_Time == null)
			{
				_Response_Time = new PCID(1027293302u);
			}
			return _Response_Time;
		}
	}

	public static PCID RespondedRate_Count
	{
		get
		{
			if (_RespondedRate_Count == null)
			{
				_RespondedRate_Count = new PCID(346361626u);
			}
			return _RespondedRate_Count;
		}
	}

	public static PCID Execute_Sql_Count
	{
		get
		{
			if (_Execute_Sql_Count == null)
			{
				_Execute_Sql_Count = new PCID(1313468572u);
			}
			return _Execute_Sql_Count;
		}
	}

	public static PCID Sql_Query_Time
	{
		get
		{
			if (_Sql_Query_Time == null)
			{
				_Sql_Query_Time = new PCID(1834451460u);
			}
			return _Sql_Query_Time;
		}
	}

	public static PCID ObjectCacheLive_Count
	{
		get
		{
			if (_ObjectCacheLive_Count == null)
			{
				_ObjectCacheLive_Count = new PCID(591581806u);
			}
			return _ObjectCacheLive_Count;
		}
	}

	public static PCID ObjectCacheLive_Size
	{
		get
		{
			if (_ObjectCacheLive_Size == null)
			{
				_ObjectCacheLive_Size = new PCID(248225799u);
			}
			return _ObjectCacheLive_Size;
		}
	}

	public static PCID ObjectCacheAlwaysLive_Count
	{
		get
		{
			if (_ObjectCacheAlwaysLive_Count == null)
			{
				_ObjectCacheAlwaysLive_Count = new PCID(1496378964u);
			}
			return _ObjectCacheAlwaysLive_Count;
		}
	}

	public static PCID ObjectCacheAlwaysLive_Size
	{
		get
		{
			if (_ObjectCacheAlwaysLive_Size == null)
			{
				_ObjectCacheAlwaysLive_Size = new PCID(1749954041u);
			}
			return _ObjectCacheAlwaysLive_Size;
		}
	}

	public static PCID ObjectCacheExpire_Count
	{
		get
		{
			if (_ObjectCacheExpire_Count == null)
			{
				_ObjectCacheExpire_Count = new PCID(577140735u);
			}
			return _ObjectCacheExpire_Count;
		}
	}

	public static PCID ObjectCacheExpired_Size
	{
		get
		{
			if (_ObjectCacheExpired_Size == null)
			{
				_ObjectCacheExpired_Size = new PCID(594023370u);
			}
			return _ObjectCacheExpired_Size;
		}
	}

	public static PCID ObjectCacheResurrected_Count
	{
		get
		{
			if (_ObjectCacheResurrected_Count == null)
			{
				_ObjectCacheResurrected_Count = new PCID(785765285u);
			}
			return _ObjectCacheResurrected_Count;
		}
	}

	public static PCID ObjectCacheHit_Count
	{
		get
		{
			if (_ObjectCacheHit_Count == null)
			{
				_ObjectCacheHit_Count = new PCID(1145701093u);
			}
			return _ObjectCacheHit_Count;
		}
	}

	public static PCID ObjectCacheMiss_Count
	{
		get
		{
			if (_ObjectCacheMiss_Count == null)
			{
				_ObjectCacheMiss_Count = new PCID(1202963893u);
			}
			return _ObjectCacheMiss_Count;
		}
	}

	public static PCID ObjectCacheGC_Count
	{
		get
		{
			if (_ObjectCacheGC_Count == null)
			{
				_ObjectCacheGC_Count = new PCID(1546186002u);
			}
			return _ObjectCacheGC_Count;
		}
	}

	public static PCID ObjectCacheGC_Size
	{
		get
		{
			if (_ObjectCacheGC_Size == null)
			{
				_ObjectCacheGC_Size = new PCID(1907673712u);
			}
			return _ObjectCacheGC_Size;
		}
	}

	public static PCID ThrottledRequest_Count
	{
		get
		{
			if (_ThrottledRequest_Count == null)
			{
				_ThrottledRequest_Count = new PCID(1322413882u);
			}
			return _ThrottledRequest_Count;
		}
	}

	public static PCID Process_ID
	{
		get
		{
			if (_Process_ID == null)
			{
				_Process_ID = new PCID(1301653703u);
			}
			return _Process_ID;
		}
	}

	public static PCID TemplateCache_Size
	{
		get
		{
			if (_TemplateCache_Size == null)
			{
				_TemplateCache_Size = new PCID(842282794u);
			}
			return _TemplateCache_Size;
		}
	}

	public static PCID TemplateCache_MaxSize
	{
		get
		{
			if (_TemplateCache_MaxSize == null)
			{
				_TemplateCache_MaxSize = new PCID(1170834701u);
			}
			return _TemplateCache_MaxSize;
		}
	}

	public static PCID TemplateCacheXMLHit_Count
	{
		get
		{
			if (_TemplateCacheXMLHit_Count == null)
			{
				_TemplateCacheXMLHit_Count = new PCID(137991590u);
			}
			return _TemplateCacheXMLHit_Count;
		}
	}

	public static PCID TemplateCacheXMLMiss_Count
	{
		get
		{
			if (_TemplateCacheXMLMiss_Count == null)
			{
				_TemplateCacheXMLMiss_Count = new PCID(874826796u);
			}
			return _TemplateCacheXMLMiss_Count;
		}
	}

	public static PCID TemplateCacheTotalHit_Count
	{
		get
		{
			if (_TemplateCacheTotalHit_Count == null)
			{
				_TemplateCacheTotalHit_Count = new PCID(1980788579u);
			}
			return _TemplateCacheTotalHit_Count;
		}
	}

	public static PCID TemplateCacheTotalMiss_Count
	{
		get
		{
			if (_TemplateCacheTotalMiss_Count == null)
			{
				_TemplateCacheTotalMiss_Count = new PCID(501102946u);
			}
			return _TemplateCacheTotalMiss_Count;
		}
	}

	public static PCID TemplateCacheScheduledTrim_Count
	{
		get
		{
			if (_TemplateCacheScheduledTrim_Count == null)
			{
				_TemplateCacheScheduledTrim_Count = new PCID(1650910346u);
			}
			return _TemplateCacheScheduledTrim_Count;
		}
	}

	public static PCID TemplateCacheLowMemoryTrim_Count
	{
		get
		{
			if (_TemplateCacheLowMemoryTrim_Count == null)
			{
				_TemplateCacheLowMemoryTrim_Count = new PCID(921171061u);
			}
			return _TemplateCacheLowMemoryTrim_Count;
		}
	}

	public static PCID TemplateCacheRapidGrowthTrim_Count
	{
		get
		{
			if (_TemplateCacheRapidGrowthTrim_Count == null)
			{
				_TemplateCacheRapidGrowthTrim_Count = new PCID(450456269u);
			}
			return _TemplateCacheRapidGrowthTrim_Count;
		}
	}

	public static PCID TemplateCacheRecordsAdded_Count
	{
		get
		{
			if (_TemplateCacheRecordsAdded_Count == null)
			{
				_TemplateCacheRecordsAdded_Count = new PCID(1683641982u);
			}
			return _TemplateCacheRecordsAdded_Count;
		}
	}

	public static PCID TemplateCacheRecordsCurrent_Count
	{
		get
		{
			if (_TemplateCacheRecordsCurrent_Count == null)
			{
				_TemplateCacheRecordsCurrent_Count = new PCID(935528015u);
			}
			return _TemplateCacheRecordsCurrent_Count;
		}
	}

	public static PCID TemplateCacheRecordsEvicted_Count
	{
		get
		{
			if (_TemplateCacheRecordsEvicted_Count == null)
			{
				_TemplateCacheRecordsEvicted_Count = new PCID(1351933687u);
			}
			return _TemplateCacheRecordsEvicted_Count;
		}
	}

	public static PCID TemplateCacheRecord_Age
	{
		get
		{
			if (_TemplateCacheRecord_Age == null)
			{
				_TemplateCacheRecord_Age = new PCID(1907520343u);
			}
			return _TemplateCacheRecord_Age;
		}
	}

	public static PCID HealthScore
	{
		get
		{
			if (_HealthScore == null)
			{
				_HealthScore = new PCID(1501498834u);
			}
			return _HealthScore;
		}
	}

	public static PCID RunningLocalEventReceivers_Count
	{
		get
		{
			if (_RunningLocalEventReceivers_Count == null)
			{
				_RunningLocalEventReceivers_Count = new PCID(952528900u);
			}
			return _RunningLocalEventReceivers_Count;
		}
	}

	public static PCID RunningRemoteEventReceivers_Count
	{
		get
		{
			if (_RunningRemoteEventReceivers_Count == null)
			{
				_RunningRemoteEventReceivers_Count = new PCID(1322905578u);
			}
			return _RunningRemoteEventReceivers_Count;
		}
	}

	public static PCID RequestUsage_Count
	{
		get
		{
			if (_RequestUsage_Count == null)
			{
				_RequestUsage_Count = new PCID(658194473u);
			}
			return _RequestUsage_Count;
		}
	}

	public static PCID UserEngagementUsage_Count
	{
		get
		{
			if (_UserEngagementUsage_Count == null)
			{
				_UserEngagementUsage_Count = new PCID(2015711547u);
			}
			return _UserEngagementUsage_Count;
		}
	}

	public static PCID AuditingEventRecord_Count
	{
		get
		{
			if (_AuditingEventRecord_Count == null)
			{
				_AuditingEventRecord_Count = new PCID(544919990u);
			}
			return _AuditingEventRecord_Count;
		}
	}

	public static PCID ConfigObjectFileCacheRead_Count
	{
		get
		{
			if (_ConfigObjectFileCacheRead_Count == null)
			{
				_ConfigObjectFileCacheRead_Count = new PCID(43173705u);
			}
			return _ConfigObjectFileCacheRead_Count;
		}
	}

	public static PCID ConfigObjectMemoryCacheRead_Count
	{
		get
		{
			if (_ConfigObjectMemoryCacheRead_Count == null)
			{
				_ConfigObjectMemoryCacheRead_Count = new PCID(2054147553u);
			}
			return _ConfigObjectMemoryCacheRead_Count;
		}
	}

	public static PCID ConfigObjectDBRead_Count
	{
		get
		{
			if (_ConfigObjectDBRead_Count == null)
			{
				_ConfigObjectDBRead_Count = new PCID(1420547734u);
			}
			return _ConfigObjectDBRead_Count;
		}
	}

	public static PCID ConfigCollectionFileCacheRead_Count
	{
		get
		{
			if (_ConfigCollectionFileCacheRead_Count == null)
			{
				_ConfigCollectionFileCacheRead_Count = new PCID(1600393905u);
			}
			return _ConfigCollectionFileCacheRead_Count;
		}
	}

	public static PCID ConfigCollectionMemoryCacheRead_Count
	{
		get
		{
			if (_ConfigCollectionMemoryCacheRead_Count == null)
			{
				_ConfigCollectionMemoryCacheRead_Count = new PCID(1344992822u);
			}
			return _ConfigCollectionMemoryCacheRead_Count;
		}
	}

	public static PCID ConfigCollectionDBRead_Count
	{
		get
		{
			if (_ConfigCollectionDBRead_Count == null)
			{
				_ConfigCollectionDBRead_Count = new PCID(366542301u);
			}
			return _ConfigCollectionDBRead_Count;
		}
	}

	public static PCID ConfigNameFileCacheRead_Count
	{
		get
		{
			if (_ConfigNameFileCacheRead_Count == null)
			{
				_ConfigNameFileCacheRead_Count = new PCID(1333200109u);
			}
			return _ConfigNameFileCacheRead_Count;
		}
	}

	public static PCID ConfigNameMemoryCacheRead_Count
	{
		get
		{
			if (_ConfigNameMemoryCacheRead_Count == null)
			{
				_ConfigNameMemoryCacheRead_Count = new PCID(1176040110u);
			}
			return _ConfigNameMemoryCacheRead_Count;
		}
	}

	public static PCID ConfigNameDBRead_Count
	{
		get
		{
			if (_ConfigNameDBRead_Count == null)
			{
				_ConfigNameDBRead_Count = new PCID(585696222u);
			}
			return _ConfigNameDBRead_Count;
		}
	}

	public static PCID ConfigObjectCacheClear_Count
	{
		get
		{
			if (_ConfigObjectCacheClear_Count == null)
			{
				_ConfigObjectCacheClear_Count = new PCID(433801549u);
			}
			return _ConfigObjectCacheClear_Count;
		}
	}

	public static PCID ConfigCollectionCacheClear_Count
	{
		get
		{
			if (_ConfigCollectionCacheClear_Count == null)
			{
				_ConfigCollectionCacheClear_Count = new PCID(1139483594u);
			}
			return _ConfigCollectionCacheClear_Count;
		}
	}

	public static PCID ConfigObjectMemoryUpdate_Count
	{
		get
		{
			if (_ConfigObjectMemoryUpdate_Count == null)
			{
				_ConfigObjectMemoryUpdate_Count = new PCID(1285952416u);
			}
			return _ConfigObjectMemoryUpdate_Count;
		}
	}

	public static PCID ConfigObjectFileUpdate_Count
	{
		get
		{
			if (_ConfigObjectFileUpdate_Count == null)
			{
				_ConfigObjectFileUpdate_Count = new PCID(2002480067u);
			}
			return _ConfigObjectFileUpdate_Count;
		}
	}

	public static PCID ConfigObjectDBUpdate_Count
	{
		get
		{
			if (_ConfigObjectDBUpdate_Count == null)
			{
				_ConfigObjectDBUpdate_Count = new PCID(325192270u);
			}
			return _ConfigObjectDBUpdate_Count;
		}
	}

	public static PCID ConfigCollectionMemoryUpdate_Count
	{
		get
		{
			if (_ConfigCollectionMemoryUpdate_Count == null)
			{
				_ConfigCollectionMemoryUpdate_Count = new PCID(637803184u);
			}
			return _ConfigCollectionMemoryUpdate_Count;
		}
	}

	public static PCID ConfigCollectionFileUpdate_Count
	{
		get
		{
			if (_ConfigCollectionFileUpdate_Count == null)
			{
				_ConfigCollectionFileUpdate_Count = new PCID(761987396u);
			}
			return _ConfigCollectionFileUpdate_Count;
		}
	}

	public static PCID ConfigNameMemoryUpdate_Count
	{
		get
		{
			if (_ConfigNameMemoryUpdate_Count == null)
			{
				_ConfigNameMemoryUpdate_Count = new PCID(521406938u);
			}
			return _ConfigNameMemoryUpdate_Count;
		}
	}

	public static PCID ConfigTotalReadOperation_Count
	{
		get
		{
			if (_ConfigTotalReadOperation_Count == null)
			{
				_ConfigTotalReadOperation_Count = new PCID(622323193u);
			}
			return _ConfigTotalReadOperation_Count;
		}
	}

	public static PCID ConfigTotalSLAReadOperation_Count
	{
		get
		{
			if (_ConfigTotalSLAReadOperation_Count == null)
			{
				_ConfigTotalSLAReadOperation_Count = new PCID(1153323238u);
			}
			return _ConfigTotalSLAReadOperation_Count;
		}
	}

	public static PCID ConfigTotalWriteOperation_Count
	{
		get
		{
			if (_ConfigTotalWriteOperation_Count == null)
			{
				_ConfigTotalWriteOperation_Count = new PCID(1038834341u);
			}
			return _ConfigTotalWriteOperation_Count;
		}
	}

	public static PCID ConfigTotalSLAWriteOperation_Count
	{
		get
		{
			if (_ConfigTotalSLAWriteOperation_Count == null)
			{
				_ConfigTotalSLAWriteOperation_Count = new PCID(1805771343u);
			}
			return _ConfigTotalSLAWriteOperation_Count;
		}
	}

	public static PCID ConfigObjectTotalDBRead_Count
	{
		get
		{
			if (_ConfigObjectTotalDBRead_Count == null)
			{
				_ConfigObjectTotalDBRead_Count = new PCID(1301230108u);
			}
			return _ConfigObjectTotalDBRead_Count;
		}
	}

	public static PCID ConfigCollectionTotalDBRead_Count
	{
		get
		{
			if (_ConfigCollectionTotalDBRead_Count == null)
			{
				_ConfigCollectionTotalDBRead_Count = new PCID(2112196622u);
			}
			return _ConfigCollectionTotalDBRead_Count;
		}
	}

	public static PCID ConfigNameTotalDBRead_Count
	{
		get
		{
			if (_ConfigNameTotalDBRead_Count == null)
			{
				_ConfigNameTotalDBRead_Count = new PCID(1490845804u);
			}
			return _ConfigNameTotalDBRead_Count;
		}
	}

	public static PCID ConfigObjectTotalDBUpdate_Count
	{
		get
		{
			if (_ConfigObjectTotalDBUpdate_Count == null)
			{
				_ConfigObjectTotalDBUpdate_Count = new PCID(136103406u);
			}
			return _ConfigObjectTotalDBUpdate_Count;
		}
	}

	public static PCID ConfigDBAccess_Count
	{
		get
		{
			if (_ConfigDBAccess_Count == null)
			{
				_ConfigDBAccess_Count = new PCID(776176096u);
			}
			return _ConfigDBAccess_Count;
		}
	}

	public static PCID SPSiteCacheSiteIdLookupInMemCacheHit_Count
	{
		get
		{
			if (_SPSiteCacheSiteIdLookupInMemCacheHit_Count == null)
			{
				_SPSiteCacheSiteIdLookupInMemCacheHit_Count = new PCID(1610716325u);
			}
			return _SPSiteCacheSiteIdLookupInMemCacheHit_Count;
		}
	}

	public static PCID SPSiteCacheSiteIdLookupInMemCacheMiss_Count
	{
		get
		{
			if (_SPSiteCacheSiteIdLookupInMemCacheMiss_Count == null)
			{
				_SPSiteCacheSiteIdLookupInMemCacheMiss_Count = new PCID(203814516u);
			}
			return _SPSiteCacheSiteIdLookupInMemCacheMiss_Count;
		}
	}

	public static PCID SPSiteCacheSiteIdLookupFileSysCacheHit_Count
	{
		get
		{
			if (_SPSiteCacheSiteIdLookupFileSysCacheHit_Count == null)
			{
				_SPSiteCacheSiteIdLookupFileSysCacheHit_Count = new PCID(482098435u);
			}
			return _SPSiteCacheSiteIdLookupFileSysCacheHit_Count;
		}
	}

	public static PCID SPSiteCacheSiteIdLookupFileSysCacheMiss_Count
	{
		get
		{
			if (_SPSiteCacheSiteIdLookupFileSysCacheMiss_Count == null)
			{
				_SPSiteCacheSiteIdLookupFileSysCacheMiss_Count = new PCID(1316222979u);
			}
			return _SPSiteCacheSiteIdLookupFileSysCacheMiss_Count;
		}
	}

	public static PCID SPSiteCacheSiteIdLookupDatabaseHit_Count
	{
		get
		{
			if (_SPSiteCacheSiteIdLookupDatabaseHit_Count == null)
			{
				_SPSiteCacheSiteIdLookupDatabaseHit_Count = new PCID(62233534u);
			}
			return _SPSiteCacheSiteIdLookupDatabaseHit_Count;
		}
	}

	public static PCID SPSiteCacheSiteIdLookupDatabaseMiss_Count
	{
		get
		{
			if (_SPSiteCacheSiteIdLookupDatabaseMiss_Count == null)
			{
				_SPSiteCacheSiteIdLookupDatabaseMiss_Count = new PCID(1205153629u);
			}
			return _SPSiteCacheSiteIdLookupDatabaseMiss_Count;
		}
	}

	public static PCID SPSiteCacheWebAppIdLookupInMemCacheHit_Count
	{
		get
		{
			if (_SPSiteCacheWebAppIdLookupInMemCacheHit_Count == null)
			{
				_SPSiteCacheWebAppIdLookupInMemCacheHit_Count = new PCID(231519059u);
			}
			return _SPSiteCacheWebAppIdLookupInMemCacheHit_Count;
		}
	}

	public static PCID SPSiteCacheWebAppIdLookupInMemCacheMiss_Count
	{
		get
		{
			if (_SPSiteCacheWebAppIdLookupInMemCacheMiss_Count == null)
			{
				_SPSiteCacheWebAppIdLookupInMemCacheMiss_Count = new PCID(1056809566u);
			}
			return _SPSiteCacheWebAppIdLookupInMemCacheMiss_Count;
		}
	}

	public static PCID SPSiteCacheWebAppIdLookupFileSysCacheHit_Count
	{
		get
		{
			if (_SPSiteCacheWebAppIdLookupFileSysCacheHit_Count == null)
			{
				_SPSiteCacheWebAppIdLookupFileSysCacheHit_Count = new PCID(991425203u);
			}
			return _SPSiteCacheWebAppIdLookupFileSysCacheHit_Count;
		}
	}

	public static PCID SPSiteCacheWebAppIdLookupFileSysCacheMiss_Count
	{
		get
		{
			if (_SPSiteCacheWebAppIdLookupFileSysCacheMiss_Count == null)
			{
				_SPSiteCacheWebAppIdLookupFileSysCacheMiss_Count = new PCID(440649163u);
			}
			return _SPSiteCacheWebAppIdLookupFileSysCacheMiss_Count;
		}
	}

	public static PCID SPSiteCacheWebAppIdLookupDatabaseHit_Count
	{
		get
		{
			if (_SPSiteCacheWebAppIdLookupDatabaseHit_Count == null)
			{
				_SPSiteCacheWebAppIdLookupDatabaseHit_Count = new PCID(2094200359u);
			}
			return _SPSiteCacheWebAppIdLookupDatabaseHit_Count;
		}
	}

	public static PCID SPSiteCacheWebAppIdLookupDatabaseMiss_Count
	{
		get
		{
			if (_SPSiteCacheWebAppIdLookupDatabaseMiss_Count == null)
			{
				_SPSiteCacheWebAppIdLookupDatabaseMiss_Count = new PCID(548987427u);
			}
			return _SPSiteCacheWebAppIdLookupDatabaseMiss_Count;
		}
	}

	public static PCID SPSiteCacheHNSCLookupInMemCacheHit_Count
	{
		get
		{
			if (_SPSiteCacheHNSCLookupInMemCacheHit_Count == null)
			{
				_SPSiteCacheHNSCLookupInMemCacheHit_Count = new PCID(101707140u);
			}
			return _SPSiteCacheHNSCLookupInMemCacheHit_Count;
		}
	}

	public static PCID SPSiteCacheHNSCLookupInMemCacheMiss_Count
	{
		get
		{
			if (_SPSiteCacheHNSCLookupInMemCacheMiss_Count == null)
			{
				_SPSiteCacheHNSCLookupInMemCacheMiss_Count = new PCID(39620139u);
			}
			return _SPSiteCacheHNSCLookupInMemCacheMiss_Count;
		}
	}

	public static PCID SPSiteCacheHNSCLookupFileSysCacheHit_Count
	{
		get
		{
			if (_SPSiteCacheHNSCLookupFileSysCacheHit_Count == null)
			{
				_SPSiteCacheHNSCLookupFileSysCacheHit_Count = new PCID(1707345412u);
			}
			return _SPSiteCacheHNSCLookupFileSysCacheHit_Count;
		}
	}

	public static PCID SPSiteCacheHNSCLookupFileSysCacheMiss_Count
	{
		get
		{
			if (_SPSiteCacheHNSCLookupFileSysCacheMiss_Count == null)
			{
				_SPSiteCacheHNSCLookupFileSysCacheMiss_Count = new PCID(910732447u);
			}
			return _SPSiteCacheHNSCLookupFileSysCacheMiss_Count;
		}
	}

	public static PCID SPSiteCacheHNSCLookupDatabaseHit_Count
	{
		get
		{
			if (_SPSiteCacheHNSCLookupDatabaseHit_Count == null)
			{
				_SPSiteCacheHNSCLookupDatabaseHit_Count = new PCID(568065474u);
			}
			return _SPSiteCacheHNSCLookupDatabaseHit_Count;
		}
	}

	public static PCID SPSiteCacheHNSCLookupDatabaseMiss_Count
	{
		get
		{
			if (_SPSiteCacheHNSCLookupDatabaseMiss_Count == null)
			{
				_SPSiteCacheHNSCLookupDatabaseMiss_Count = new PCID(699605370u);
			}
			return _SPSiteCacheHNSCLookupDatabaseMiss_Count;
		}
	}

	public static PCID SPSiteCacheSiteIdLookupInMemCacheHit_PerSec
	{
		get
		{
			if (_SPSiteCacheSiteIdLookupInMemCacheHit_PerSec == null)
			{
				_SPSiteCacheSiteIdLookupInMemCacheHit_PerSec = new PCID(257945931u);
			}
			return _SPSiteCacheSiteIdLookupInMemCacheHit_PerSec;
		}
	}

	public static PCID SPSiteCacheSiteIdLookupInMemCacheMiss_PerSec
	{
		get
		{
			if (_SPSiteCacheSiteIdLookupInMemCacheMiss_PerSec == null)
			{
				_SPSiteCacheSiteIdLookupInMemCacheMiss_PerSec = new PCID(725426095u);
			}
			return _SPSiteCacheSiteIdLookupInMemCacheMiss_PerSec;
		}
	}

	public static PCID SPSiteCacheSiteIdLookupFileSysCacheHit_PerSec
	{
		get
		{
			if (_SPSiteCacheSiteIdLookupFileSysCacheHit_PerSec == null)
			{
				_SPSiteCacheSiteIdLookupFileSysCacheHit_PerSec = new PCID(1292500796u);
			}
			return _SPSiteCacheSiteIdLookupFileSysCacheHit_PerSec;
		}
	}

	public static PCID SPSiteCacheSiteIdLookupFileSysCacheMiss_PerSec
	{
		get
		{
			if (_SPSiteCacheSiteIdLookupFileSysCacheMiss_PerSec == null)
			{
				_SPSiteCacheSiteIdLookupFileSysCacheMiss_PerSec = new PCID(2100511793u);
			}
			return _SPSiteCacheSiteIdLookupFileSysCacheMiss_PerSec;
		}
	}

	public static PCID SPSiteCacheSiteIdLookupDatabaseHit_PerSec
	{
		get
		{
			if (_SPSiteCacheSiteIdLookupDatabaseHit_PerSec == null)
			{
				_SPSiteCacheSiteIdLookupDatabaseHit_PerSec = new PCID(1152329828u);
			}
			return _SPSiteCacheSiteIdLookupDatabaseHit_PerSec;
		}
	}

	public static PCID SPSiteCacheSiteIdLookupDatabaseMiss_PerSec
	{
		get
		{
			if (_SPSiteCacheSiteIdLookupDatabaseMiss_PerSec == null)
			{
				_SPSiteCacheSiteIdLookupDatabaseMiss_PerSec = new PCID(605783171u);
			}
			return _SPSiteCacheSiteIdLookupDatabaseMiss_PerSec;
		}
	}

	public static PCID SPSiteCacheWebAppIdLookupInMemCacheHit_PerSec
	{
		get
		{
			if (_SPSiteCacheWebAppIdLookupInMemCacheHit_PerSec == null)
			{
				_SPSiteCacheWebAppIdLookupInMemCacheHit_PerSec = new PCID(1032299877u);
			}
			return _SPSiteCacheWebAppIdLookupInMemCacheHit_PerSec;
		}
	}

	public static PCID SPSiteCacheWebAppIdLookupInMemCacheMiss_PerSec
	{
		get
		{
			if (_SPSiteCacheWebAppIdLookupInMemCacheMiss_PerSec == null)
			{
				_SPSiteCacheWebAppIdLookupInMemCacheMiss_PerSec = new PCID(211210271u);
			}
			return _SPSiteCacheWebAppIdLookupInMemCacheMiss_PerSec;
		}
	}

	public static PCID SPSiteCacheWebAppIdLookupFileSysCacheHit_PerSec
	{
		get
		{
			if (_SPSiteCacheWebAppIdLookupFileSysCacheHit_PerSec == null)
			{
				_SPSiteCacheWebAppIdLookupFileSysCacheHit_PerSec = new PCID(423215860u);
			}
			return _SPSiteCacheWebAppIdLookupFileSysCacheHit_PerSec;
		}
	}

	public static PCID SPSiteCacheWebAppIdLookupFileSysCacheMiss_PerSec
	{
		get
		{
			if (_SPSiteCacheWebAppIdLookupFileSysCacheMiss_PerSec == null)
			{
				_SPSiteCacheWebAppIdLookupFileSysCacheMiss_PerSec = new PCID(1292808125u);
			}
			return _SPSiteCacheWebAppIdLookupFileSysCacheMiss_PerSec;
		}
	}

	public static PCID SPSiteCacheWebAppIdLookupDatabaseHit_PerSec
	{
		get
		{
			if (_SPSiteCacheWebAppIdLookupDatabaseHit_PerSec == null)
			{
				_SPSiteCacheWebAppIdLookupDatabaseHit_PerSec = new PCID(599975196u);
			}
			return _SPSiteCacheWebAppIdLookupDatabaseHit_PerSec;
		}
	}

	public static PCID SPSiteCacheWebAppIdLookupDatabaseMiss_PerSec
	{
		get
		{
			if (_SPSiteCacheWebAppIdLookupDatabaseMiss_PerSec == null)
			{
				_SPSiteCacheWebAppIdLookupDatabaseMiss_PerSec = new PCID(1238803317u);
			}
			return _SPSiteCacheWebAppIdLookupDatabaseMiss_PerSec;
		}
	}

	public static PCID SPSiteCacheHNSCLookupInMemCacheHit_PerSec
	{
		get
		{
			if (_SPSiteCacheHNSCLookupInMemCacheHit_PerSec == null)
			{
				_SPSiteCacheHNSCLookupInMemCacheHit_PerSec = new PCID(19302674u);
			}
			return _SPSiteCacheHNSCLookupInMemCacheHit_PerSec;
		}
	}

	public static PCID SPSiteCacheHNSCLookupInMemCacheMiss_PerSec
	{
		get
		{
			if (_SPSiteCacheHNSCLookupInMemCacheMiss_PerSec == null)
			{
				_SPSiteCacheHNSCLookupInMemCacheMiss_PerSec = new PCID(1380263086u);
			}
			return _SPSiteCacheHNSCLookupInMemCacheMiss_PerSec;
		}
	}

	public static PCID SPSiteCacheHNSCLookupFileSysCacheHit_PerSec
	{
		get
		{
			if (_SPSiteCacheHNSCLookupFileSysCacheHit_PerSec == null)
			{
				_SPSiteCacheHNSCLookupFileSysCacheHit_PerSec = new PCID(892513190u);
			}
			return _SPSiteCacheHNSCLookupFileSysCacheHit_PerSec;
		}
	}

	public static PCID SPSiteCacheHNSCLookupFileSysCacheMiss_PerSec
	{
		get
		{
			if (_SPSiteCacheHNSCLookupFileSysCacheMiss_PerSec == null)
			{
				_SPSiteCacheHNSCLookupFileSysCacheMiss_PerSec = new PCID(1181191426u);
			}
			return _SPSiteCacheHNSCLookupFileSysCacheMiss_PerSec;
		}
	}

	public static PCID SPSiteCacheHNSCLookupDatabaseHit_PerSec
	{
		get
		{
			if (_SPSiteCacheHNSCLookupDatabaseHit_PerSec == null)
			{
				_SPSiteCacheHNSCLookupDatabaseHit_PerSec = new PCID(717825601u);
			}
			return _SPSiteCacheHNSCLookupDatabaseHit_PerSec;
		}
	}

	public static PCID SPSiteCacheHNSCLookupDatabaseMiss_PerSec
	{
		get
		{
			if (_SPSiteCacheHNSCLookupDatabaseMiss_PerSec == null)
			{
				_SPSiteCacheHNSCLookupDatabaseMiss_PerSec = new PCID(1108737442u);
			}
			return _SPSiteCacheHNSCLookupDatabaseMiss_PerSec;
		}
	}

	public static PCID SPSiteCacheSiteIdLookupInMemCacheHit_RatioBase
	{
		get
		{
			if (_SPSiteCacheSiteIdLookupInMemCacheHit_RatioBase == null)
			{
				_SPSiteCacheSiteIdLookupInMemCacheHit_RatioBase = new PCID(1168560190u);
			}
			return _SPSiteCacheSiteIdLookupInMemCacheHit_RatioBase;
		}
	}

	public static PCID SPSiteCacheSiteIdLookupFileSysCacheHit_RatioBase
	{
		get
		{
			if (_SPSiteCacheSiteIdLookupFileSysCacheHit_RatioBase == null)
			{
				_SPSiteCacheSiteIdLookupFileSysCacheHit_RatioBase = new PCID(2086086827u);
			}
			return _SPSiteCacheSiteIdLookupFileSysCacheHit_RatioBase;
		}
	}

	public static PCID SPSiteCacheSiteIdLookupDatabaseHit_RatioBase
	{
		get
		{
			if (_SPSiteCacheSiteIdLookupDatabaseHit_RatioBase == null)
			{
				_SPSiteCacheSiteIdLookupDatabaseHit_RatioBase = new PCID(1128145101u);
			}
			return _SPSiteCacheSiteIdLookupDatabaseHit_RatioBase;
		}
	}

	public static PCID SPSiteCacheWebAppIdLookupInMemCacheHit_RatioBase
	{
		get
		{
			if (_SPSiteCacheWebAppIdLookupInMemCacheHit_RatioBase == null)
			{
				_SPSiteCacheWebAppIdLookupInMemCacheHit_RatioBase = new PCID(399906749u);
			}
			return _SPSiteCacheWebAppIdLookupInMemCacheHit_RatioBase;
		}
	}

	public static PCID SPSiteCacheWebAppIdLookupFileSysCacheHit_RatioBase
	{
		get
		{
			if (_SPSiteCacheWebAppIdLookupFileSysCacheHit_RatioBase == null)
			{
				_SPSiteCacheWebAppIdLookupFileSysCacheHit_RatioBase = new PCID(1748754222u);
			}
			return _SPSiteCacheWebAppIdLookupFileSysCacheHit_RatioBase;
		}
	}

	public static PCID SPSiteCacheWebAppIdLookupDatabaseHit_RatioBase
	{
		get
		{
			if (_SPSiteCacheWebAppIdLookupDatabaseHit_RatioBase == null)
			{
				_SPSiteCacheWebAppIdLookupDatabaseHit_RatioBase = new PCID(1687547773u);
			}
			return _SPSiteCacheWebAppIdLookupDatabaseHit_RatioBase;
		}
	}

	public static PCID SPSiteCacheHNSCLookupInMemCacheHit_RatioBase
	{
		get
		{
			if (_SPSiteCacheHNSCLookupInMemCacheHit_RatioBase == null)
			{
				_SPSiteCacheHNSCLookupInMemCacheHit_RatioBase = new PCID(482292994u);
			}
			return _SPSiteCacheHNSCLookupInMemCacheHit_RatioBase;
		}
	}

	public static PCID SPSiteCacheHNSCLookupFileSysCacheHit_RatioBase
	{
		get
		{
			if (_SPSiteCacheHNSCLookupFileSysCacheHit_RatioBase == null)
			{
				_SPSiteCacheHNSCLookupFileSysCacheHit_RatioBase = new PCID(1256493636u);
			}
			return _SPSiteCacheHNSCLookupFileSysCacheHit_RatioBase;
		}
	}

	public static PCID SPSiteCacheHNSCLookupDatabaseHit_RatioBase
	{
		get
		{
			if (_SPSiteCacheHNSCLookupDatabaseHit_RatioBase == null)
			{
				_SPSiteCacheHNSCLookupDatabaseHit_RatioBase = new PCID(977673166u);
			}
			return _SPSiteCacheHNSCLookupDatabaseHit_RatioBase;
		}
	}

	public static PCID SPSiteCacheSiteIdLookupInMemCacheHit_Ratio
	{
		get
		{
			if (_SPSiteCacheSiteIdLookupInMemCacheHit_Ratio == null)
			{
				_SPSiteCacheSiteIdLookupInMemCacheHit_Ratio = new PCID(255777943u);
			}
			return _SPSiteCacheSiteIdLookupInMemCacheHit_Ratio;
		}
	}

	public static PCID SPSiteCacheSiteIdLookupFileSysCacheHit_Ratio
	{
		get
		{
			if (_SPSiteCacheSiteIdLookupFileSysCacheHit_Ratio == null)
			{
				_SPSiteCacheSiteIdLookupFileSysCacheHit_Ratio = new PCID(1937995057u);
			}
			return _SPSiteCacheSiteIdLookupFileSysCacheHit_Ratio;
		}
	}

	public static PCID SPSiteCacheSiteIdLookupDatabaseHit_Ratio
	{
		get
		{
			if (_SPSiteCacheSiteIdLookupDatabaseHit_Ratio == null)
			{
				_SPSiteCacheSiteIdLookupDatabaseHit_Ratio = new PCID(1821037454u);
			}
			return _SPSiteCacheSiteIdLookupDatabaseHit_Ratio;
		}
	}

	public static PCID SPSiteCacheWebAppIdLookupInMemCacheHit_Ratio
	{
		get
		{
			if (_SPSiteCacheWebAppIdLookupInMemCacheHit_Ratio == null)
			{
				_SPSiteCacheWebAppIdLookupInMemCacheHit_Ratio = new PCID(1660156769u);
			}
			return _SPSiteCacheWebAppIdLookupInMemCacheHit_Ratio;
		}
	}

	public static PCID SPSiteCacheWebAppIdLookupFileSysCacheHit_Ratio
	{
		get
		{
			if (_SPSiteCacheWebAppIdLookupFileSysCacheHit_Ratio == null)
			{
				_SPSiteCacheWebAppIdLookupFileSysCacheHit_Ratio = new PCID(1411955329u);
			}
			return _SPSiteCacheWebAppIdLookupFileSysCacheHit_Ratio;
		}
	}

	public static PCID SPSiteCacheWebAppIdLookupDatabaseHit_Ratio
	{
		get
		{
			if (_SPSiteCacheWebAppIdLookupDatabaseHit_Ratio == null)
			{
				_SPSiteCacheWebAppIdLookupDatabaseHit_Ratio = new PCID(334347797u);
			}
			return _SPSiteCacheWebAppIdLookupDatabaseHit_Ratio;
		}
	}

	public static PCID SPSiteCacheHNSCLookupInMemCacheHit_Ratio
	{
		get
		{
			if (_SPSiteCacheHNSCLookupInMemCacheHit_Ratio == null)
			{
				_SPSiteCacheHNSCLookupInMemCacheHit_Ratio = new PCID(1764795832u);
			}
			return _SPSiteCacheHNSCLookupInMemCacheHit_Ratio;
		}
	}

	public static PCID SPSiteCacheHNSCLookupFileSysCacheHit_Ratio
	{
		get
		{
			if (_SPSiteCacheHNSCLookupFileSysCacheHit_Ratio == null)
			{
				_SPSiteCacheHNSCLookupFileSysCacheHit_Ratio = new PCID(184241712u);
			}
			return _SPSiteCacheHNSCLookupFileSysCacheHit_Ratio;
		}
	}

	public static PCID SPSiteCacheHNSCLookupDatabaseHit_Ratio
	{
		get
		{
			if (_SPSiteCacheHNSCLookupDatabaseHit_Ratio == null)
			{
				_SPSiteCacheHNSCLookupDatabaseHit_Ratio = new PCID(1323611634u);
			}
			return _SPSiteCacheHNSCLookupDatabaseHit_Ratio;
		}
	}

	public static PCID PersistedAuditEventCounts
	{
		get
		{
			if (_PersistedAuditEventCounts == null)
			{
				_PersistedAuditEventCounts = new PCID(635546871u);
			}
			return _PersistedAuditEventCounts;
		}
	}

	public static PCID AuditEventCountsByOperation
	{
		get
		{
			if (_AuditEventCountsByOperation == null)
			{
				_AuditEventCountsByOperation = new PCID(1223188542u);
			}
			return _AuditEventCountsByOperation;
		}
	}

	public static PCID ProcessPoolRequestsQueued_Count
	{
		get
		{
			if (_ProcessPoolRequestsQueued_Count == null)
			{
				_ProcessPoolRequestsQueued_Count = new PCID(1184816881u);
			}
			return _ProcessPoolRequestsQueued_Count;
		}
	}

	public static PCID ProcessPoolRequestsActive_Count
	{
		get
		{
			if (_ProcessPoolRequestsActive_Count == null)
			{
				_ProcessPoolRequestsActive_Count = new PCID(524723159u);
			}
			return _ProcessPoolRequestsActive_Count;
		}
	}

	public static PCID ProcessPoolRequestsTimedoutTotal_Count
	{
		get
		{
			if (_ProcessPoolRequestsTimedoutTotal_Count == null)
			{
				_ProcessPoolRequestsTimedoutTotal_Count = new PCID(1761657286u);
			}
			return _ProcessPoolRequestsTimedoutTotal_Count;
		}
	}

	public static PCID ProcessPoolRequestsTotal_Count
	{
		get
		{
			if (_ProcessPoolRequestsTotal_Count == null)
			{
				_ProcessPoolRequestsTotal_Count = new PCID(223668953u);
			}
			return _ProcessPoolRequestsTotal_Count;
		}
	}

	public static PCID ProcessPoolRequestsPerSec_Count
	{
		get
		{
			if (_ProcessPoolRequestsPerSec_Count == null)
			{
				_ProcessPoolRequestsPerSec_Count = new PCID(239130421u);
			}
			return _ProcessPoolRequestsPerSec_Count;
		}
	}

	public static PCID ProcessPoolProcessesAvailable_Count
	{
		get
		{
			if (_ProcessPoolProcessesAvailable_Count == null)
			{
				_ProcessPoolProcessesAvailable_Count = new PCID(1715270220u);
			}
			return _ProcessPoolProcessesAvailable_Count;
		}
	}

	public static PCID ProcessPoolProcessesStarting_Count
	{
		get
		{
			if (_ProcessPoolProcessesStarting_Count == null)
			{
				_ProcessPoolProcessesStarting_Count = new PCID(1842387808u);
			}
			return _ProcessPoolProcessesStarting_Count;
		}
	}

	public static PCID ProcessPoolProcessesStopping_Count
	{
		get
		{
			if (_ProcessPoolProcessesStopping_Count == null)
			{
				_ProcessPoolProcessesStopping_Count = new PCID(1398102876u);
			}
			return _ProcessPoolProcessesStopping_Count;
		}
	}

	public static PCID ProcessPoolProcessesAbandoned_Count
	{
		get
		{
			if (_ProcessPoolProcessesAbandoned_Count == null)
			{
				_ProcessPoolProcessesAbandoned_Count = new PCID(1119429457u);
			}
			return _ProcessPoolProcessesAbandoned_Count;
		}
	}

	public static PCID ProcessesStartedTotal_Count
	{
		get
		{
			if (_ProcessesStartedTotal_Count == null)
			{
				_ProcessesStartedTotal_Count = new PCID(1924406078u);
			}
			return _ProcessesStartedTotal_Count;
		}
	}

	public static PCID DocConvQueue_Count
	{
		get
		{
			if (_DocConvQueue_Count == null)
			{
				_DocConvQueue_Count = new PCID(1974169466u);
			}
			return _DocConvQueue_Count;
		}
	}

	public static PCID IncomingEmail_Rate
	{
		get
		{
			if (_IncomingEmail_Rate == null)
			{
				_IncomingEmail_Rate = new PCID(1746690350u);
			}
			return _IncomingEmail_Rate;
		}
	}

	public static PCID BSqmDatafilesReceived
	{
		get
		{
			if (_BSqmDatafilesReceived == null)
			{
				_BSqmDatafilesReceived = new PCID(2048655276u);
			}
			return _BSqmDatafilesReceived;
		}
	}

	public static PCID BSqmDatafilesDiscarded
	{
		get
		{
			if (_BSqmDatafilesDiscarded == null)
			{
				_BSqmDatafilesDiscarded = new PCID(993162411u);
			}
			return _BSqmDatafilesDiscarded;
		}
	}

	public static PCID BSqmDatafilesOverwritten
	{
		get
		{
			if (_BSqmDatafilesOverwritten == null)
			{
				_BSqmDatafilesOverwritten = new PCID(1704136611u);
			}
			return _BSqmDatafilesOverwritten;
		}
	}

	public static PCID BSqmDatafilesReceivedRate
	{
		get
		{
			if (_BSqmDatafilesReceivedRate == null)
			{
				_BSqmDatafilesReceivedRate = new PCID(179552925u);
			}
			return _BSqmDatafilesReceivedRate;
		}
	}

	public static PCID BSqmDatafilesDiscardedRate
	{
		get
		{
			if (_BSqmDatafilesDiscardedRate == null)
			{
				_BSqmDatafilesDiscardedRate = new PCID(1977083200u);
			}
			return _BSqmDatafilesDiscardedRate;
		}
	}

	public static PCID BSqmDatafilesOverwrittenRate
	{
		get
		{
			if (_BSqmDatafilesOverwrittenRate == null)
			{
				_BSqmDatafilesOverwrittenRate = new PCID(1658285204u);
			}
			return _BSqmDatafilesOverwrittenRate;
		}
	}

	public static PCID Cache_Total_Read_Requests
	{
		get
		{
			if (_Cache_Total_Read_Requests == null)
			{
				_Cache_Total_Read_Requests = new PCID(940929059u);
			}
			return _Cache_Total_Read_Requests;
		}
	}

	public static PCID Cache_Read_Requests_Per_Sec
	{
		get
		{
			if (_Cache_Read_Requests_Per_Sec == null)
			{
				_Cache_Read_Requests_Per_Sec = new PCID(59082847u);
			}
			return _Cache_Read_Requests_Per_Sec;
		}
	}

	public static PCID Cache_Hit_Ratio_Raw_Base
	{
		get
		{
			if (_Cache_Hit_Ratio_Raw_Base == null)
			{
				_Cache_Hit_Ratio_Raw_Base = new PCID(743030836u);
			}
			return _Cache_Hit_Ratio_Raw_Base;
		}
	}

	public static PCID Cache_Hit_Ratio
	{
		get
		{
			if (_Cache_Hit_Ratio == null)
			{
				_Cache_Hit_Ratio = new PCID(1767086309u);
			}
			return _Cache_Hit_Ratio;
		}
	}

	public static PCID Cache_Total_Write_Requests
	{
		get
		{
			if (_Cache_Total_Write_Requests == null)
			{
				_Cache_Total_Write_Requests = new PCID(1725737475u);
			}
			return _Cache_Total_Write_Requests;
		}
	}

	public static PCID Cache_Write_Requests_Per_Sec
	{
		get
		{
			if (_Cache_Write_Requests_Per_Sec == null)
			{
				_Cache_Write_Requests_Per_Sec = new PCID(752927287u);
			}
			return _Cache_Write_Requests_Per_Sec;
		}
	}

	public static PCID Cache_Data_Trnsfr_Per_Sec
	{
		get
		{
			if (_Cache_Data_Trnsfr_Per_Sec == null)
			{
				_Cache_Data_Trnsfr_Per_Sec = new PCID(1641417344u);
			}
			return _Cache_Data_Trnsfr_Per_Sec;
		}
	}

	public static PCID Cache_Miss_Count
	{
		get
		{
			if (_Cache_Miss_Count == null)
			{
				_Cache_Miss_Count = new PCID(1633794482u);
			}
			return _Cache_Miss_Count;
		}
	}

	public static PCID Cachel_Hit_Count
	{
		get
		{
			if (_Cachel_Hit_Count == null)
			{
				_Cachel_Hit_Count = new PCID(2044379466u);
			}
			return _Cachel_Hit_Count;
		}
	}

	public static PCID SiteFeatures
	{
		get
		{
			if (_SiteFeatures == null)
			{
				_SiteFeatures = new PCID(1940755171u);
			}
			return _SiteFeatures;
		}
	}

	public static PCID SiteCollectionFeatures
	{
		get
		{
			if (_SiteCollectionFeatures == null)
			{
				_SiteCollectionFeatures = new PCID(1696140529u);
			}
			return _SiteCollectionFeatures;
		}
	}

	public static PCID Lists
	{
		get
		{
			if (_Lists == null)
			{
				_Lists = new PCID(1806247611u);
			}
			return _Lists;
		}
	}

	public static PCID Modules
	{
		get
		{
			if (_Modules == null)
			{
				_Modules = new PCID(1607190715u);
			}
			return _Modules;
		}
	}

	public static PCID IssueOAuthS2SApplicationOnlyToken
	{
		get
		{
			if (_IssueOAuthS2SApplicationOnlyToken == null)
			{
				_IssueOAuthS2SApplicationOnlyToken = new PCID(452371763u);
			}
			return _IssueOAuthS2SApplicationOnlyToken;
		}
	}

	public static PCID IssueOAuthS2SApplicationOnlyTokenErrors
	{
		get
		{
			if (_IssueOAuthS2SApplicationOnlyTokenErrors == null)
			{
				_IssueOAuthS2SApplicationOnlyTokenErrors = new PCID(22380278u);
			}
			return _IssueOAuthS2SApplicationOnlyTokenErrors;
		}
	}

	public static PCID IssueOAuthS2SApplicationOnlyTokenLatency
	{
		get
		{
			if (_IssueOAuthS2SApplicationOnlyTokenLatency == null)
			{
				_IssueOAuthS2SApplicationOnlyTokenLatency = new PCID(1860729234u);
			}
			return _IssueOAuthS2SApplicationOnlyTokenLatency;
		}
	}

	public static PCID IssueOAuthS2SUserDelegationToken
	{
		get
		{
			if (_IssueOAuthS2SUserDelegationToken == null)
			{
				_IssueOAuthS2SUserDelegationToken = new PCID(929638942u);
			}
			return _IssueOAuthS2SUserDelegationToken;
		}
	}

	public static PCID IssueOAuthS2SUserDelegationTokenErrors
	{
		get
		{
			if (_IssueOAuthS2SUserDelegationTokenErrors == null)
			{
				_IssueOAuthS2SUserDelegationTokenErrors = new PCID(1403468102u);
			}
			return _IssueOAuthS2SUserDelegationTokenErrors;
		}
	}

	public static PCID IssueOAuthS2SUserDelegationTokenLatency
	{
		get
		{
			if (_IssueOAuthS2SUserDelegationTokenLatency == null)
			{
				_IssueOAuthS2SUserDelegationTokenLatency = new PCID(1666216089u);
			}
			return _IssueOAuthS2SUserDelegationTokenLatency;
		}
	}

	public static PCID IssueLoopbackToken
	{
		get
		{
			if (_IssueLoopbackToken == null)
			{
				_IssueLoopbackToken = new PCID(1240500710u);
			}
			return _IssueLoopbackToken;
		}
	}

	public static PCID IssueLoopbackTokenErrors
	{
		get
		{
			if (_IssueLoopbackTokenErrors == null)
			{
				_IssueLoopbackTokenErrors = new PCID(2022835110u);
			}
			return _IssueLoopbackTokenErrors;
		}
	}

	public static PCID IssueLoopbackTokenLatency
	{
		get
		{
			if (_IssueLoopbackTokenLatency == null)
			{
				_IssueLoopbackTokenLatency = new PCID(1449846635u);
			}
			return _IssueLoopbackTokenLatency;
		}
	}

	public static PCID GetAuthenticatorToken
	{
		get
		{
			if (_GetAuthenticatorToken == null)
			{
				_GetAuthenticatorToken = new PCID(1446220536u);
			}
			return _GetAuthenticatorToken;
		}
	}

	public static PCID GetAuthenticatorTokenErrors
	{
		get
		{
			if (_GetAuthenticatorTokenErrors == null)
			{
				_GetAuthenticatorTokenErrors = new PCID(175219971u);
			}
			return _GetAuthenticatorTokenErrors;
		}
	}

	public static PCID GetAuthenticatorTokenLatency
	{
		get
		{
			if (_GetAuthenticatorTokenLatency == null)
			{
				_GetAuthenticatorTokenLatency = new PCID(1244891163u);
			}
			return _GetAuthenticatorTokenLatency;
		}
	}

	public static PCID RequestSelfIssuedToken
	{
		get
		{
			if (_RequestSelfIssuedToken == null)
			{
				_RequestSelfIssuedToken = new PCID(734595606u);
			}
			return _RequestSelfIssuedToken;
		}
	}

	public static PCID RequestSelfIssuedTokenErrors
	{
		get
		{
			if (_RequestSelfIssuedTokenErrors == null)
			{
				_RequestSelfIssuedTokenErrors = new PCID(1943782009u);
			}
			return _RequestSelfIssuedTokenErrors;
		}
	}

	public static PCID RequestSelfIssuedTokenLatency
	{
		get
		{
			if (_RequestSelfIssuedTokenLatency == null)
			{
				_RequestSelfIssuedTokenLatency = new PCID(531315940u);
			}
			return _RequestSelfIssuedTokenLatency;
		}
	}

	public static PCID RequestExternalS2SToken
	{
		get
		{
			if (_RequestExternalS2SToken == null)
			{
				_RequestExternalS2SToken = new PCID(622462930u);
			}
			return _RequestExternalS2SToken;
		}
	}

	public static PCID RequestExternalS2STokenErrors
	{
		get
		{
			if (_RequestExternalS2STokenErrors == null)
			{
				_RequestExternalS2STokenErrors = new PCID(1705714011u);
			}
			return _RequestExternalS2STokenErrors;
		}
	}

	public static PCID RequestExternalS2STokenLatency
	{
		get
		{
			if (_RequestExternalS2STokenLatency == null)
			{
				_RequestExternalS2STokenLatency = new PCID(1866995698u);
			}
			return _RequestExternalS2STokenLatency;
		}
	}

	public static PCID SerializeOAuthS2SCredentials
	{
		get
		{
			if (_SerializeOAuthS2SCredentials == null)
			{
				_SerializeOAuthS2SCredentials = new PCID(1373700326u);
			}
			return _SerializeOAuthS2SCredentials;
		}
	}

	public static PCID SerializeOAuthS2SCredentialsErrors
	{
		get
		{
			if (_SerializeOAuthS2SCredentialsErrors == null)
			{
				_SerializeOAuthS2SCredentialsErrors = new PCID(703716045u);
			}
			return _SerializeOAuthS2SCredentialsErrors;
		}
	}

	public static PCID SerializeOAuthS2SCredentialsLatency
	{
		get
		{
			if (_SerializeOAuthS2SCredentialsLatency == null)
			{
				_SerializeOAuthS2SCredentialsLatency = new PCID(900967926u);
			}
			return _SerializeOAuthS2SCredentialsLatency;
		}
	}

	public static PCID DeserializeOAuthS2SCredentials
	{
		get
		{
			if (_DeserializeOAuthS2SCredentials == null)
			{
				_DeserializeOAuthS2SCredentials = new PCID(398691410u);
			}
			return _DeserializeOAuthS2SCredentials;
		}
	}

	public static PCID DeserializeOAuthS2SCredentialsErrors
	{
		get
		{
			if (_DeserializeOAuthS2SCredentialsErrors == null)
			{
				_DeserializeOAuthS2SCredentialsErrors = new PCID(184436727u);
			}
			return _DeserializeOAuthS2SCredentialsErrors;
		}
	}

	public static PCID DeserializeOAuthS2SCredentialsLatency
	{
		get
		{
			if (_DeserializeOAuthS2SCredentialsLatency == null)
			{
				_DeserializeOAuthS2SCredentialsLatency = new PCID(976126949u);
			}
			return _DeserializeOAuthS2SCredentialsLatency;
		}
	}

	public static PCID Marketplace_Outgoing_Hit_Count
	{
		get
		{
			if (_Marketplace_Outgoing_Hit_Count == null)
			{
				_Marketplace_Outgoing_Hit_Count = new PCID(401756835u);
			}
			return _Marketplace_Outgoing_Hit_Count;
		}
	}

	public static PCID S2S_Incoming_Hit_Count
	{
		get
		{
			if (_S2S_Incoming_Hit_Count == null)
			{
				_S2S_Incoming_Hit_Count = new PCID(1662431059u);
			}
			return _S2S_Incoming_Hit_Count;
		}
	}

	public static PCID Marketplace_Outgoing_Exceeding_Hit_Count
	{
		get
		{
			if (_Marketplace_Outgoing_Exceeding_Hit_Count == null)
			{
				_Marketplace_Outgoing_Exceeding_Hit_Count = new PCID(1696280052u);
			}
			return _Marketplace_Outgoing_Exceeding_Hit_Count;
		}
	}

	public static PCID S2S_Incoming_Exceeding_Hit_Count
	{
		get
		{
			if (_S2S_Incoming_Exceeding_Hit_Count == null)
			{
				_S2S_Incoming_Exceeding_Hit_Count = new PCID(1541893851u);
			}
			return _S2S_Incoming_Exceeding_Hit_Count;
		}
	}

	public static PCID Marketplace_Incoming_Hit_Count
	{
		get
		{
			if (_Marketplace_Incoming_Hit_Count == null)
			{
				_Marketplace_Incoming_Hit_Count = new PCID(827037482u);
			}
			return _Marketplace_Incoming_Hit_Count;
		}
	}

	public static PCID Marketplace_Incoming_Exceeding_Hit_Count
	{
		get
		{
			if (_Marketplace_Incoming_Exceeding_Hit_Count == null)
			{
				_Marketplace_Incoming_Exceeding_Hit_Count = new PCID(1366899222u);
			}
			return _Marketplace_Incoming_Exceeding_Hit_Count;
		}
	}

	public static PCID Loopback_Incoming_Hit_Count
	{
		get
		{
			if (_Loopback_Incoming_Hit_Count == null)
			{
				_Loopback_Incoming_Hit_Count = new PCID(1954617178u);
			}
			return _Loopback_Incoming_Hit_Count;
		}
	}

	public static PCID Loopback_Incoming_Exceeding_Hit_Count
	{
		get
		{
			if (_Loopback_Incoming_Exceeding_Hit_Count == null)
			{
				_Loopback_Incoming_Exceeding_Hit_Count = new PCID(168041735u);
			}
			return _Loopback_Incoming_Exceeding_Hit_Count;
		}
	}

	public static PCID S2S_Incoming_RPS
	{
		get
		{
			if (_S2S_Incoming_RPS == null)
			{
				_S2S_Incoming_RPS = new PCID(1741119759u);
			}
			return _S2S_Incoming_RPS;
		}
	}

	public static PCID S2S_Incoming_Avg_Latency
	{
		get
		{
			if (_S2S_Incoming_Avg_Latency == null)
			{
				_S2S_Incoming_Avg_Latency = new PCID(276519549u);
			}
			return _S2S_Incoming_Avg_Latency;
		}
	}

	public static PCID Marketplace_Incoming_RPS
	{
		get
		{
			if (_Marketplace_Incoming_RPS == null)
			{
				_Marketplace_Incoming_RPS = new PCID(652106026u);
			}
			return _Marketplace_Incoming_RPS;
		}
	}

	public static PCID Marketplace_Incoming_Avg_Latency
	{
		get
		{
			if (_Marketplace_Incoming_Avg_Latency == null)
			{
				_Marketplace_Incoming_Avg_Latency = new PCID(673190438u);
			}
			return _Marketplace_Incoming_Avg_Latency;
		}
	}

	public static PCID Loopback_Incoming_RPS
	{
		get
		{
			if (_Loopback_Incoming_RPS == null)
			{
				_Loopback_Incoming_RPS = new PCID(945868640u);
			}
			return _Loopback_Incoming_RPS;
		}
	}

	public static PCID Loopback_Incoming_Avg_Latency
	{
		get
		{
			if (_Loopback_Incoming_Avg_Latency == null)
			{
				_Loopback_Incoming_Avg_Latency = new PCID(1474345253u);
			}
			return _Loopback_Incoming_Avg_Latency;
		}
	}

	public static PCID Marketplace_Outgoing_RPS
	{
		get
		{
			if (_Marketplace_Outgoing_RPS == null)
			{
				_Marketplace_Outgoing_RPS = new PCID(177244839u);
			}
			return _Marketplace_Outgoing_RPS;
		}
	}

	public static PCID Marketplace_Outgoing_Avg_Latency
	{
		get
		{
			if (_Marketplace_Outgoing_Avg_Latency == null)
			{
				_Marketplace_Outgoing_Avg_Latency = new PCID(306356895u);
			}
			return _Marketplace_Outgoing_Avg_Latency;
		}
	}

	public static PCID OAuth2TokenIssueCount
	{
		get
		{
			if (_OAuth2TokenIssueCount == null)
			{
				_OAuth2TokenIssueCount = new PCID(667875644u);
			}
			return _OAuth2TokenIssueCount;
		}
	}

	public static PCID OAuth2TokenIssueErrors
	{
		get
		{
			if (_OAuth2TokenIssueErrors == null)
			{
				_OAuth2TokenIssueErrors = new PCID(1635629692u);
			}
			return _OAuth2TokenIssueErrors;
		}
	}

	public static PCID OAuth2TokenIssueLatency
	{
		get
		{
			if (_OAuth2TokenIssueLatency == null)
			{
				_OAuth2TokenIssueLatency = new PCID(1177333545u);
			}
			return _OAuth2TokenIssueLatency;
		}
	}

	public static PCID Bootstrap_Offline_Count
	{
		get
		{
			if (_Bootstrap_Offline_Count == null)
			{
				_Bootstrap_Offline_Count = new PCID(304011489u);
			}
			return _Bootstrap_Offline_Count;
		}
	}

	public static PCID Bootstrap_Offline_Duration
	{
		get
		{
			if (_Bootstrap_Offline_Duration == null)
			{
				_Bootstrap_Offline_Duration = new PCID(920517416u);
			}
			return _Bootstrap_Offline_Duration;
		}
	}

	public static PCID Bootstrap_Online_Count
	{
		get
		{
			if (_Bootstrap_Online_Count == null)
			{
				_Bootstrap_Online_Count = new PCID(1866824501u);
			}
			return _Bootstrap_Online_Count;
		}
	}

	public static PCID Bootstrap_Online_Duration
	{
		get
		{
			if (_Bootstrap_Online_Duration == null)
			{
				_Bootstrap_Online_Duration = new PCID(1245905372u);
			}
			return _Bootstrap_Online_Duration;
		}
	}

	public static PCID Encryption_Count
	{
		get
		{
			if (_Encryption_Count == null)
			{
				_Encryption_Count = new PCID(421795056u);
			}
			return _Encryption_Count;
		}
	}

	public static PCID Encryption_Duration
	{
		get
		{
			if (_Encryption_Duration == null)
			{
				_Encryption_Duration = new PCID(1028634284u);
			}
			return _Encryption_Duration;
		}
	}

	public static PCID Decryption_Count
	{
		get
		{
			if (_Decryption_Count == null)
			{
				_Decryption_Count = new PCID(1736818161u);
			}
			return _Decryption_Count;
		}
	}

	public static PCID Decryption_Duration
	{
		get
		{
			if (_Decryption_Duration == null)
			{
				_Decryption_Duration = new PCID(273104411u);
			}
			return _Decryption_Duration;
		}
	}

	public static PCID GetTemplateList_Online_Count
	{
		get
		{
			if (_GetTemplateList_Online_Count == null)
			{
				_GetTemplateList_Online_Count = new PCID(323970008u);
			}
			return _GetTemplateList_Online_Count;
		}
	}

	public static PCID GetTemplateList_Online_Duration
	{
		get
		{
			if (_GetTemplateList_Online_Duration == null)
			{
				_GetTemplateList_Online_Duration = new PCID(1806489516u);
			}
			return _GetTemplateList_Online_Duration;
		}
	}

	public static PCID ConnectionsCurrent
	{
		get
		{
			if (_ConnectionsCurrent == null)
			{
				_ConnectionsCurrent = new PCID(173640338u);
			}
			return _ConnectionsCurrent;
		}
	}

	public static PCID ConnectionsReusedPerSec
	{
		get
		{
			if (_ConnectionsReusedPerSec == null)
			{
				_ConnectionsReusedPerSec = new PCID(415175538u);
			}
			return _ConnectionsReusedPerSec;
		}
	}

	public static PCID RoutedRequestsPerSec
	{
		get
		{
			if (_RoutedRequestsPerSec == null)
			{
				_RoutedRequestsPerSec = new PCID(365774070u);
			}
			return _RoutedRequestsPerSec;
		}
	}

	public static PCID ThrottledRequestsPerSec
	{
		get
		{
			if (_ThrottledRequestsPerSec == null)
			{
				_ThrottledRequestsPerSec = new PCID(953215148u);
			}
			return _ThrottledRequestsPerSec;
		}
	}

	public static PCID FailedRequestsPerSec
	{
		get
		{
			if (_FailedRequestsPerSec == null)
			{
				_FailedRequestsPerSec = new PCID(1221237780u);
			}
			return _FailedRequestsPerSec;
		}
	}

	public static PCID AverageProcessingTime
	{
		get
		{
			if (_AverageProcessingTime == null)
			{
				_AverageProcessingTime = new PCID(402863692u);
			}
			return _AverageProcessingTime;
		}
	}

	public static PCID LastPingLatency
	{
		get
		{
			if (_LastPingLatency == null)
			{
				_LastPingLatency = new PCID(881667162u);
			}
			return _LastPingLatency;
		}
	}

	public static PCID ConnectionEndpointsCurrent
	{
		get
		{
			if (_ConnectionEndpointsCurrent == null)
			{
				_ConnectionEndpointsCurrent = new PCID(970054750u);
			}
			return _ConnectionEndpointsCurrent;
		}
	}

	public static PCID RoutedRequestsCurrent
	{
		get
		{
			if (_RoutedRequestsCurrent == null)
			{
				_RoutedRequestsCurrent = new PCID(2136010590u);
			}
			return _RoutedRequestsCurrent;
		}
	}

	public static PCID SPListItemUpdateStart
	{
		get
		{
			if (_SPListItemUpdateStart == null)
			{
				_SPListItemUpdateStart = new PCID(1981727861u);
			}
			return _SPListItemUpdateStart;
		}
	}

	public static PCID SPListItemUpdateSuccess
	{
		get
		{
			if (_SPListItemUpdateSuccess == null)
			{
				_SPListItemUpdateSuccess = new PCID(1624853071u);
			}
			return _SPListItemUpdateSuccess;
		}
	}

	public static PCID SPListUpdateStart
	{
		get
		{
			if (_SPListUpdateStart == null)
			{
				_SPListUpdateStart = new PCID(1919894578u);
			}
			return _SPListUpdateStart;
		}
	}

	public static PCID SPListUpdateSuccess
	{
		get
		{
			if (_SPListUpdateSuccess == null)
			{
				_SPListUpdateSuccess = new PCID(520471125u);
			}
			return _SPListUpdateSuccess;
		}
	}

	public static PCID SingleFileUploadStart
	{
		get
		{
			if (_SingleFileUploadStart == null)
			{
				_SingleFileUploadStart = new PCID(1956132960u);
			}
			return _SingleFileUploadStart;
		}
	}

	public static PCID SingleFileUploadSuccess
	{
		get
		{
			if (_SingleFileUploadSuccess == null)
			{
				_SingleFileUploadSuccess = new PCID(1664270291u);
			}
			return _SingleFileUploadSuccess;
		}
	}

	public static PCID MultipleFileUploadStart
	{
		get
		{
			if (_MultipleFileUploadStart == null)
			{
				_MultipleFileUploadStart = new PCID(1738829531u);
			}
			return _MultipleFileUploadStart;
		}
	}

	public static PCID MultipleFileUploadSuccess
	{
		get
		{
			if (_MultipleFileUploadSuccess == null)
			{
				_MultipleFileUploadSuccess = new PCID(897754631u);
			}
			return _MultipleFileUploadSuccess;
		}
	}

	public static PCID SPAppsIMFileUploadStart
	{
		get
		{
			if (_SPAppsIMFileUploadStart == null)
			{
				_SPAppsIMFileUploadStart = new PCID(1675032441u);
			}
			return _SPAppsIMFileUploadStart;
		}
	}

	public static PCID SPAppsIMFileUploadSuccess
	{
		get
		{
			if (_SPAppsIMFileUploadSuccess == null)
			{
				_SPAppsIMFileUploadSuccess = new PCID(1404645356u);
			}
			return _SPAppsIMFileUploadSuccess;
		}
	}

	public static PCID PutBlobsFail
	{
		get
		{
			if (_PutBlobsFail == null)
			{
				_PutBlobsFail = new PCID(1593763220u);
			}
			return _PutBlobsFail;
		}
	}

	public static PCID PutBlobsSuccess
	{
		get
		{
			if (_PutBlobsSuccess == null)
			{
				_PutBlobsSuccess = new PCID(1983175540u);
			}
			return _PutBlobsSuccess;
		}
	}

	public static PCID SPAppTaskUsercodeSolutionDeploymentSuccesses
	{
		get
		{
			if (_SPAppTaskUsercodeSolutionDeploymentSuccesses == null)
			{
				_SPAppTaskUsercodeSolutionDeploymentSuccesses = new PCID(2145187343u);
			}
			return _SPAppTaskUsercodeSolutionDeploymentSuccesses;
		}
	}

	public static PCID SPAppTaskUsercodeSolutionDeploymentRollbackSuccesses
	{
		get
		{
			if (_SPAppTaskUsercodeSolutionDeploymentRollbackSuccesses == null)
			{
				_SPAppTaskUsercodeSolutionDeploymentRollbackSuccesses = new PCID(1026244682u);
			}
			return _SPAppTaskUsercodeSolutionDeploymentRollbackSuccesses;
		}
	}

	public static PCID SPAppTaskUsercodeSolutionDeploymentFailures
	{
		get
		{
			if (_SPAppTaskUsercodeSolutionDeploymentFailures == null)
			{
				_SPAppTaskUsercodeSolutionDeploymentFailures = new PCID(814880241u);
			}
			return _SPAppTaskUsercodeSolutionDeploymentFailures;
		}
	}

	public static PCID SPAppTaskUsercodeSolutionDeploymentRollbackFailures
	{
		get
		{
			if (_SPAppTaskUsercodeSolutionDeploymentRollbackFailures == null)
			{
				_SPAppTaskUsercodeSolutionDeploymentRollbackFailures = new PCID(1982799350u);
			}
			return _SPAppTaskUsercodeSolutionDeploymentRollbackFailures;
		}
	}

	public static PCID SPAppTaskRemoteWebSiteDeploymentSuccesses
	{
		get
		{
			if (_SPAppTaskRemoteWebSiteDeploymentSuccesses == null)
			{
				_SPAppTaskRemoteWebSiteDeploymentSuccesses = new PCID(1616216007u);
			}
			return _SPAppTaskRemoteWebSiteDeploymentSuccesses;
		}
	}

	public static PCID SPAppTaskRemoteWebSiteDeploymentRollbackSuccesses
	{
		get
		{
			if (_SPAppTaskRemoteWebSiteDeploymentRollbackSuccesses == null)
			{
				_SPAppTaskRemoteWebSiteDeploymentRollbackSuccesses = new PCID(36189304u);
			}
			return _SPAppTaskRemoteWebSiteDeploymentRollbackSuccesses;
		}
	}

	public static PCID SPAppTaskRemoteWebSiteDeploymentFailures
	{
		get
		{
			if (_SPAppTaskRemoteWebSiteDeploymentFailures == null)
			{
				_SPAppTaskRemoteWebSiteDeploymentFailures = new PCID(393372661u);
			}
			return _SPAppTaskRemoteWebSiteDeploymentFailures;
		}
	}

	public static PCID SPAppTaskRemoteWebSiteDeploymentRollbackFailures
	{
		get
		{
			if (_SPAppTaskRemoteWebSiteDeploymentRollbackFailures == null)
			{
				_SPAppTaskRemoteWebSiteDeploymentRollbackFailures = new PCID(737141053u);
			}
			return _SPAppTaskRemoteWebSiteDeploymentRollbackFailures;
		}
	}

	public static PCID SPAppTaskDatabaseDeploymentSuccesses
	{
		get
		{
			if (_SPAppTaskDatabaseDeploymentSuccesses == null)
			{
				_SPAppTaskDatabaseDeploymentSuccesses = new PCID(1424520496u);
			}
			return _SPAppTaskDatabaseDeploymentSuccesses;
		}
	}

	public static PCID SPAppTaskDatabaseDeploymentRollbackSuccesses
	{
		get
		{
			if (_SPAppTaskDatabaseDeploymentRollbackSuccesses == null)
			{
				_SPAppTaskDatabaseDeploymentRollbackSuccesses = new PCID(912649292u);
			}
			return _SPAppTaskDatabaseDeploymentRollbackSuccesses;
		}
	}

	public static PCID SPAppTaskDatabaseDeploymentFailures
	{
		get
		{
			if (_SPAppTaskDatabaseDeploymentFailures == null)
			{
				_SPAppTaskDatabaseDeploymentFailures = new PCID(1136206151u);
			}
			return _SPAppTaskDatabaseDeploymentFailures;
		}
	}

	public static PCID SPAppTaskDatabaseDeploymentRollbackFailures
	{
		get
		{
			if (_SPAppTaskDatabaseDeploymentRollbackFailures == null)
			{
				_SPAppTaskDatabaseDeploymentRollbackFailures = new PCID(1344557904u);
			}
			return _SPAppTaskDatabaseDeploymentRollbackFailures;
		}
	}

	public static PCID WOPIFrameLoadStart
	{
		get
		{
			if (_WOPIFrameLoadStart == null)
			{
				_WOPIFrameLoadStart = new PCID(435690473u);
			}
			return _WOPIFrameLoadStart;
		}
	}

	public static PCID WOPIFrameLoadSuccess
	{
		get
		{
			if (_WOPIFrameLoadSuccess == null)
			{
				_WOPIFrameLoadSuccess = new PCID(1088828778u);
			}
			return _WOPIFrameLoadSuccess;
		}
	}

	public static PCID WOPIFrame2LoadStart
	{
		get
		{
			if (_WOPIFrame2LoadStart == null)
			{
				_WOPIFrame2LoadStart = new PCID(1275409339u);
			}
			return _WOPIFrame2LoadStart;
		}
	}

	public static PCID WOPIFrame2LoadSuccess
	{
		get
		{
			if (_WOPIFrame2LoadSuccess == null)
			{
				_WOPIFrame2LoadSuccess = new PCID(1754755667u);
			}
			return _WOPIFrame2LoadSuccess;
		}
	}

	public static PCID SendEmailStart
	{
		get
		{
			if (_SendEmailStart == null)
			{
				_SendEmailStart = new PCID(1979663279u);
			}
			return _SendEmailStart;
		}
	}

	public static PCID SendEmailSuccess
	{
		get
		{
			if (_SendEmailSuccess == null)
			{
				_SendEmailSuccess = new PCID(419245502u);
			}
			return _SendEmailSuccess;
		}
	}

	public static PCID CobaltInvalidSerialization
	{
		get
		{
			if (_CobaltInvalidSerialization == null)
			{
				_CobaltInvalidSerialization = new PCID(1677358897u);
			}
			return _CobaltInvalidSerialization;
		}
	}

	public static PCID CobaltStoreCorrupt
	{
		get
		{
			if (_CobaltStoreCorrupt == null)
			{
				_CobaltStoreCorrupt = new PCID(36631375u);
			}
			return _CobaltStoreCorrupt;
		}
	}

	public static PCID CobaltRequestsFailuresTotal
	{
		get
		{
			if (_CobaltRequestsFailuresTotal == null)
			{
				_CobaltRequestsFailuresTotal = new PCID(1385003814u);
			}
			return _CobaltRequestsFailuresTotal;
		}
	}

	public static PCID CobaltRequestsSuccessesTotal
	{
		get
		{
			if (_CobaltRequestsSuccessesTotal == null)
			{
				_CobaltRequestsSuccessesTotal = new PCID(1755263797u);
			}
			return _CobaltRequestsSuccessesTotal;
		}
	}

	public static PCID GetBlobsByIdFail
	{
		get
		{
			if (_GetBlobsByIdFail == null)
			{
				_GetBlobsByIdFail = new PCID(472134845u);
			}
			return _GetBlobsByIdFail;
		}
	}

	public static PCID GetBlobsByIdSuccess
	{
		get
		{
			if (_GetBlobsByIdSuccess == null)
			{
				_GetBlobsByIdSuccess = new PCID(287818994u);
			}
			return _GetBlobsByIdSuccess;
		}
	}

	public static PCID GetBlobsAfterBSNFail
	{
		get
		{
			if (_GetBlobsAfterBSNFail == null)
			{
				_GetBlobsAfterBSNFail = new PCID(1639394160u);
			}
			return _GetBlobsAfterBSNFail;
		}
	}

	public static PCID GetBlobsAfterBSNSuccess
	{
		get
		{
			if (_GetBlobsAfterBSNSuccess == null)
			{
				_GetBlobsAfterBSNSuccess = new PCID(1958758738u);
			}
			return _GetBlobsAfterBSNSuccess;
		}
	}

	public static PCID ResourceQuotaCheckFailures
	{
		get
		{
			if (_ResourceQuotaCheckFailures == null)
			{
				_ResourceQuotaCheckFailures = new PCID(913569508u);
			}
			return _ResourceQuotaCheckFailures;
		}
	}

	public static PCID ResourceQuotaCheckWarnings
	{
		get
		{
			if (_ResourceQuotaCheckWarnings == null)
			{
				_ResourceQuotaCheckWarnings = new PCID(1414179503u);
			}
			return _ResourceQuotaCheckWarnings;
		}
	}

	public static PCID CobaltStorageFailure
	{
		get
		{
			if (_CobaltStorageFailure == null)
			{
				_CobaltStorageFailure = new PCID(862238442u);
			}
			return _CobaltStorageFailure;
		}
	}

	public static PCID CobaltInvalidImplementation
	{
		get
		{
			if (_CobaltInvalidImplementation == null)
			{
				_CobaltInvalidImplementation = new PCID(857156681u);
			}
			return _CobaltInvalidImplementation;
		}
	}

	public static PCID CobaltInvalidDataElementTopology
	{
		get
		{
			if (_CobaltInvalidDataElementTopology == null)
			{
				_CobaltInvalidDataElementTopology = new PCID(1261634872u);
			}
			return _CobaltInvalidDataElementTopology;
		}
	}

	public static PCID CobaltDataElementImmutabilityViolation
	{
		get
		{
			if (_CobaltDataElementImmutabilityViolation == null)
			{
				_CobaltDataElementImmutabilityViolation = new PCID(1204999134u);
			}
			return _CobaltDataElementImmutabilityViolation;
		}
	}

	public static PCID CobaltInternalImplementationFailure
	{
		get
		{
			if (_CobaltInternalImplementationFailure == null)
			{
				_CobaltInternalImplementationFailure = new PCID(1677867137u);
			}
			return _CobaltInternalImplementationFailure;
		}
	}

	public static PCID CobaltInconsistentDataElementHash
	{
		get
		{
			if (_CobaltInconsistentDataElementHash == null)
			{
				_CobaltInconsistentDataElementHash = new PCID(1793130770u);
			}
			return _CobaltInconsistentDataElementHash;
		}
	}

	public static PCID SPFileSync_RootFolder_RootFolderInfo_Success
	{
		get
		{
			if (_SPFileSync_RootFolder_RootFolderInfo_Success == null)
			{
				_SPFileSync_RootFolder_RootFolderInfo_Success = new PCID(1670293979u);
			}
			return _SPFileSync_RootFolder_RootFolderInfo_Success;
		}
	}

	public static PCID SPFileSync_RootFolder_RootFolderInfo_Fail
	{
		get
		{
			if (_SPFileSync_RootFolder_RootFolderInfo_Fail == null)
			{
				_SPFileSync_RootFolder_RootFolderInfo_Fail = new PCID(1565058176u);
			}
			return _SPFileSync_RootFolder_RootFolderInfo_Fail;
		}
	}

	public static PCID SPFileSync_RootFolder_FullSync_Success
	{
		get
		{
			if (_SPFileSync_RootFolder_FullSync_Success == null)
			{
				_SPFileSync_RootFolder_FullSync_Success = new PCID(1551747436u);
			}
			return _SPFileSync_RootFolder_FullSync_Success;
		}
	}

	public static PCID SPFileSync_RootFolder_FullSync_Fail
	{
		get
		{
			if (_SPFileSync_RootFolder_FullSync_Fail == null)
			{
				_SPFileSync_RootFolder_FullSync_Fail = new PCID(846644600u);
			}
			return _SPFileSync_RootFolder_FullSync_Fail;
		}
	}

	public static PCID SPFileSync_RootFolder_IncSync_Success
	{
		get
		{
			if (_SPFileSync_RootFolder_IncSync_Success == null)
			{
				_SPFileSync_RootFolder_IncSync_Success = new PCID(1062037513u);
			}
			return _SPFileSync_RootFolder_IncSync_Success;
		}
	}

	public static PCID SPFileSync_RootFolder_IncSync_Fail
	{
		get
		{
			if (_SPFileSync_RootFolder_IncSync_Fail == null)
			{
				_SPFileSync_RootFolder_IncSync_Fail = new PCID(1336036686u);
			}
			return _SPFileSync_RootFolder_IncSync_Fail;
		}
	}

	public static PCID SPFileSync_RootFolder_ChangeBatch_Create_Success
	{
		get
		{
			if (_SPFileSync_RootFolder_ChangeBatch_Create_Success == null)
			{
				_SPFileSync_RootFolder_ChangeBatch_Create_Success = new PCID(1495928761u);
			}
			return _SPFileSync_RootFolder_ChangeBatch_Create_Success;
		}
	}

	public static PCID SPFileSync_RootFolder_ChangeBatch_Create_Fail
	{
		get
		{
			if (_SPFileSync_RootFolder_ChangeBatch_Create_Fail == null)
			{
				_SPFileSync_RootFolder_ChangeBatch_Create_Fail = new PCID(4751354u);
			}
			return _SPFileSync_RootFolder_ChangeBatch_Create_Fail;
		}
	}

	public static PCID SPFileSync_RootFolder_ChangeBatch_UpdateRename_Success
	{
		get
		{
			if (_SPFileSync_RootFolder_ChangeBatch_UpdateRename_Success == null)
			{
				_SPFileSync_RootFolder_ChangeBatch_UpdateRename_Success = new PCID(1215713194u);
			}
			return _SPFileSync_RootFolder_ChangeBatch_UpdateRename_Success;
		}
	}

	public static PCID SPFileSync_RootFolder_ChangeBatch_UpdateRename_Fail
	{
		get
		{
			if (_SPFileSync_RootFolder_ChangeBatch_UpdateRename_Fail == null)
			{
				_SPFileSync_RootFolder_ChangeBatch_UpdateRename_Fail = new PCID(798517150u);
			}
			return _SPFileSync_RootFolder_ChangeBatch_UpdateRename_Fail;
		}
	}

	public static PCID SPFileSync_RootFolder_ChangeBatch_UpdateMove_Success
	{
		get
		{
			if (_SPFileSync_RootFolder_ChangeBatch_UpdateMove_Success == null)
			{
				_SPFileSync_RootFolder_ChangeBatch_UpdateMove_Success = new PCID(432574214u);
			}
			return _SPFileSync_RootFolder_ChangeBatch_UpdateMove_Success;
		}
	}

	public static PCID SPFileSync_RootFolder_ChangeBatch_UpdateMove_Fail
	{
		get
		{
			if (_SPFileSync_RootFolder_ChangeBatch_UpdateMove_Fail == null)
			{
				_SPFileSync_RootFolder_ChangeBatch_UpdateMove_Fail = new PCID(1613714402u);
			}
			return _SPFileSync_RootFolder_ChangeBatch_UpdateMove_Fail;
		}
	}

	public static PCID SPFileSync_RootFolder_ChangeBatch_UpdateBitsCommit_Success
	{
		get
		{
			if (_SPFileSync_RootFolder_ChangeBatch_UpdateBitsCommit_Success == null)
			{
				_SPFileSync_RootFolder_ChangeBatch_UpdateBitsCommit_Success = new PCID(238017471u);
			}
			return _SPFileSync_RootFolder_ChangeBatch_UpdateBitsCommit_Success;
		}
	}

	public static PCID SPFileSync_RootFolder_ChangeBatch_UpdateBitsCommit_Fail
	{
		get
		{
			if (_SPFileSync_RootFolder_ChangeBatch_UpdateBitsCommit_Fail == null)
			{
				_SPFileSync_RootFolder_ChangeBatch_UpdateBitsCommit_Fail = new PCID(1549006712u);
			}
			return _SPFileSync_RootFolder_ChangeBatch_UpdateBitsCommit_Fail;
		}
	}

	public static PCID SPFileSync_RootFolder_ChangeBatch_UpdateLastModifiedTime_Success
	{
		get
		{
			if (_SPFileSync_RootFolder_ChangeBatch_UpdateLastModifiedTime_Success == null)
			{
				_SPFileSync_RootFolder_ChangeBatch_UpdateLastModifiedTime_Success = new PCID(700648722u);
			}
			return _SPFileSync_RootFolder_ChangeBatch_UpdateLastModifiedTime_Success;
		}
	}

	public static PCID SPFileSync_RootFolder_ChangeBatch_UpdateLastModifiedTime_Fail
	{
		get
		{
			if (_SPFileSync_RootFolder_ChangeBatch_UpdateLastModifiedTime_Fail == null)
			{
				_SPFileSync_RootFolder_ChangeBatch_UpdateLastModifiedTime_Fail = new PCID(1333783358u);
			}
			return _SPFileSync_RootFolder_ChangeBatch_UpdateLastModifiedTime_Fail;
		}
	}

	public static PCID SPFileSync_RootFolder_ChangeBatch_None_Success
	{
		get
		{
			if (_SPFileSync_RootFolder_ChangeBatch_None_Success == null)
			{
				_SPFileSync_RootFolder_ChangeBatch_None_Success = new PCID(1845369785u);
			}
			return _SPFileSync_RootFolder_ChangeBatch_None_Success;
		}
	}

	public static PCID SPFileSync_RootFolder_ChangeBatch_None_Fail
	{
		get
		{
			if (_SPFileSync_RootFolder_ChangeBatch_None_Fail == null)
			{
				_SPFileSync_RootFolder_ChangeBatch_None_Fail = new PCID(1496612842u);
			}
			return _SPFileSync_RootFolder_ChangeBatch_None_Fail;
		}
	}

	public static PCID SPFileSync_RootFolder_ChangeBatch_Delete_Success
	{
		get
		{
			if (_SPFileSync_RootFolder_ChangeBatch_Delete_Success == null)
			{
				_SPFileSync_RootFolder_ChangeBatch_Delete_Success = new PCID(466027863u);
			}
			return _SPFileSync_RootFolder_ChangeBatch_Delete_Success;
		}
	}

	public static PCID SPFileSync_RootFolder_ChangeBatch_Delete_Fail
	{
		get
		{
			if (_SPFileSync_RootFolder_ChangeBatch_Delete_Fail == null)
			{
				_SPFileSync_RootFolder_ChangeBatch_Delete_Fail = new PCID(1272336236u);
			}
			return _SPFileSync_RootFolder_ChangeBatch_Delete_Fail;
		}
	}

	public static PCID SPFileSync_RootFolder_UnknownSync_Success
	{
		get
		{
			if (_SPFileSync_RootFolder_UnknownSync_Success == null)
			{
				_SPFileSync_RootFolder_UnknownSync_Success = new PCID(2045272595u);
			}
			return _SPFileSync_RootFolder_UnknownSync_Success;
		}
	}

	public static PCID SPFileSync_RootFolder_UnknownSync_Fail
	{
		get
		{
			if (_SPFileSync_RootFolder_UnknownSync_Fail == null)
			{
				_SPFileSync_RootFolder_UnknownSync_Fail = new PCID(271983060u);
			}
			return _SPFileSync_RootFolder_UnknownSync_Fail;
		}
	}

	public static PCID SPFileSync_NotSupported_NotSupported_Success
	{
		get
		{
			if (_SPFileSync_NotSupported_NotSupported_Success == null)
			{
				_SPFileSync_NotSupported_NotSupported_Success = new PCID(1910393994u);
			}
			return _SPFileSync_NotSupported_NotSupported_Success;
		}
	}

	public static PCID SPFileSync_NotSupported_NotSupported_Fail
	{
		get
		{
			if (_SPFileSync_NotSupported_NotSupported_Fail == null)
			{
				_SPFileSync_NotSupported_NotSupported_Fail = new PCID(2137210084u);
			}
			return _SPFileSync_NotSupported_NotSupported_Fail;
		}
	}

	public static PCID SPFileSync_SPFileSync_SPFileSync_Success
	{
		get
		{
			if (_SPFileSync_SPFileSync_SPFileSync_Success == null)
			{
				_SPFileSync_SPFileSync_SPFileSync_Success = new PCID(1978244147u);
			}
			return _SPFileSync_SPFileSync_SPFileSync_Success;
		}
	}

	public static PCID SPFileSync_SPFileSync_SPFileSync_Fail
	{
		get
		{
			if (_SPFileSync_SPFileSync_SPFileSync_Fail == null)
			{
				_SPFileSync_SPFileSync_SPFileSync_Fail = new PCID(616538942u);
			}
			return _SPFileSync_SPFileSync_SPFileSync_Fail;
		}
	}

	public static PCID SPFileSync_SPFileSync_NotSupported_Success
	{
		get
		{
			if (_SPFileSync_SPFileSync_NotSupported_Success == null)
			{
				_SPFileSync_SPFileSync_NotSupported_Success = new PCID(45480033u);
			}
			return _SPFileSync_SPFileSync_NotSupported_Success;
		}
	}

	public static PCID SPFileSync_SPFileSync_NotSupported_Fail
	{
		get
		{
			if (_SPFileSync_SPFileSync_NotSupported_Fail == null)
			{
				_SPFileSync_SPFileSync_NotSupported_Fail = new PCID(2090628463u);
			}
			return _SPFileSync_SPFileSync_NotSupported_Fail;
		}
	}

	public static PCID SPFileSync_Sync_SyncScope_Success
	{
		get
		{
			if (_SPFileSync_Sync_SyncScope_Success == null)
			{
				_SPFileSync_Sync_SyncScope_Success = new PCID(995867409u);
			}
			return _SPFileSync_Sync_SyncScope_Success;
		}
	}

	public static PCID SPFileSync_Sync_SyncScope_Fail
	{
		get
		{
			if (_SPFileSync_Sync_SyncScope_Fail == null)
			{
				_SPFileSync_Sync_SyncScope_Fail = new PCID(328664977u);
			}
			return _SPFileSync_Sync_SyncScope_Fail;
		}
	}

	public static PCID SPFileSync_Sync_NotSupported_Success
	{
		get
		{
			if (_SPFileSync_Sync_NotSupported_Success == null)
			{
				_SPFileSync_Sync_NotSupported_Success = new PCID(376242725u);
			}
			return _SPFileSync_Sync_NotSupported_Success;
		}
	}

	public static PCID SPFileSync_Sync_NotSupported_Fail
	{
		get
		{
			if (_SPFileSync_Sync_NotSupported_Fail == null)
			{
				_SPFileSync_Sync_NotSupported_Fail = new PCID(1728781196u);
			}
			return _SPFileSync_Sync_NotSupported_Fail;
		}
	}

	public static PCID SPFileSync_Policy_Policy_Success
	{
		get
		{
			if (_SPFileSync_Policy_Policy_Success == null)
			{
				_SPFileSync_Policy_Policy_Success = new PCID(1580696805u);
			}
			return _SPFileSync_Policy_Policy_Success;
		}
	}

	public static PCID SPFileSync_Policy_Policy_Fail
	{
		get
		{
			if (_SPFileSync_Policy_Policy_Fail == null)
			{
				_SPFileSync_Policy_Policy_Fail = new PCID(1932286924u);
			}
			return _SPFileSync_Policy_Policy_Fail;
		}
	}

	public static PCID SPFileSync_Policy_NotSupported_Success
	{
		get
		{
			if (_SPFileSync_Policy_NotSupported_Success == null)
			{
				_SPFileSync_Policy_NotSupported_Success = new PCID(1501897334u);
			}
			return _SPFileSync_Policy_NotSupported_Success;
		}
	}

	public static PCID SPFileSync_Policy_NotSupported_Fail
	{
		get
		{
			if (_SPFileSync_Policy_NotSupported_Fail == null)
			{
				_SPFileSync_Policy_NotSupported_Fail = new PCID(650132497u);
			}
			return _SPFileSync_Policy_NotSupported_Fail;
		}
	}

	public static PCID SPFileSync_Items_BitsUpload_Success
	{
		get
		{
			if (_SPFileSync_Items_BitsUpload_Success == null)
			{
				_SPFileSync_Items_BitsUpload_Success = new PCID(2054998826u);
			}
			return _SPFileSync_Items_BitsUpload_Success;
		}
	}

	public static PCID SPFileSync_Items_BitsUpload_Fail
	{
		get
		{
			if (_SPFileSync_Items_BitsUpload_Fail == null)
			{
				_SPFileSync_Items_BitsUpload_Fail = new PCID(1353833724u);
			}
			return _SPFileSync_Items_BitsUpload_Fail;
		}
	}

	public static PCID SPFileSync_Items_NotSupported_Success
	{
		get
		{
			if (_SPFileSync_Items_NotSupported_Success == null)
			{
				_SPFileSync_Items_NotSupported_Success = new PCID(1390525820u);
			}
			return _SPFileSync_Items_NotSupported_Success;
		}
	}

	public static PCID SPFileSync_Items_NotSupported_Fail
	{
		get
		{
			if (_SPFileSync_Items_NotSupported_Fail == null)
			{
				_SPFileSync_Items_NotSupported_Fail = new PCID(796652923u);
			}
			return _SPFileSync_Items_NotSupported_Fail;
		}
	}

	public static PCID SPFileSync_ItemResource_BitsUpload_Success
	{
		get
		{
			if (_SPFileSync_ItemResource_BitsUpload_Success == null)
			{
				_SPFileSync_ItemResource_BitsUpload_Success = new PCID(119169522u);
			}
			return _SPFileSync_ItemResource_BitsUpload_Success;
		}
	}

	public static PCID SPFileSync_ItemResource_BitsUpload_Fail
	{
		get
		{
			if (_SPFileSync_ItemResource_BitsUpload_Fail == null)
			{
				_SPFileSync_ItemResource_BitsUpload_Fail = new PCID(1181010709u);
			}
			return _SPFileSync_ItemResource_BitsUpload_Fail;
		}
	}

	public static PCID SPFileSync_ItemResource_NotSupported_Success
	{
		get
		{
			if (_SPFileSync_ItemResource_NotSupported_Success == null)
			{
				_SPFileSync_ItemResource_NotSupported_Success = new PCID(133547078u);
			}
			return _SPFileSync_ItemResource_NotSupported_Success;
		}
	}

	public static PCID SPFileSync_ItemResource_NotSupported_Fail
	{
		get
		{
			if (_SPFileSync_ItemResource_NotSupported_Fail == null)
			{
				_SPFileSync_ItemResource_NotSupported_Fail = new PCID(955870275u);
			}
			return _SPFileSync_ItemResource_NotSupported_Fail;
		}
	}

	public static PCID SPFileSync_Subscription_None_Success
	{
		get
		{
			if (_SPFileSync_Subscription_None_Success == null)
			{
				_SPFileSync_Subscription_None_Success = new PCID(1658619605u);
			}
			return _SPFileSync_Subscription_None_Success;
		}
	}

	public static PCID SPFileSync_Subscription_None_Fail
	{
		get
		{
			if (_SPFileSync_Subscription_None_Fail == null)
			{
				_SPFileSync_Subscription_None_Fail = new PCID(1102113047u);
			}
			return _SPFileSync_Subscription_None_Fail;
		}
	}

	public static PCID SPFileSync_Subscription_SubscriptionPost_Success
	{
		get
		{
			if (_SPFileSync_Subscription_SubscriptionPost_Success == null)
			{
				_SPFileSync_Subscription_SubscriptionPost_Success = new PCID(659959852u);
			}
			return _SPFileSync_Subscription_SubscriptionPost_Success;
		}
	}

	public static PCID SPFileSync_Subscription_SubscriptionPost_Fail
	{
		get
		{
			if (_SPFileSync_Subscription_SubscriptionPost_Fail == null)
			{
				_SPFileSync_Subscription_SubscriptionPost_Fail = new PCID(1873347877u);
			}
			return _SPFileSync_Subscription_SubscriptionPost_Fail;
		}
	}

	public static PCID SPFileSync_SubscriptionId_SubscriptionDelete_Success
	{
		get
		{
			if (_SPFileSync_SubscriptionId_SubscriptionDelete_Success == null)
			{
				_SPFileSync_SubscriptionId_SubscriptionDelete_Success = new PCID(372088115u);
			}
			return _SPFileSync_SubscriptionId_SubscriptionDelete_Success;
		}
	}

	public static PCID SPFileSync_SubscriptionId_SubscriptionDelete_Fail
	{
		get
		{
			if (_SPFileSync_SubscriptionId_SubscriptionDelete_Fail == null)
			{
				_SPFileSync_SubscriptionId_SubscriptionDelete_Fail = new PCID(1868906895u);
			}
			return _SPFileSync_SubscriptionId_SubscriptionDelete_Fail;
		}
	}

	public static PCID SPFileSync_Subscription_NotSupported_Success
	{
		get
		{
			if (_SPFileSync_Subscription_NotSupported_Success == null)
			{
				_SPFileSync_Subscription_NotSupported_Success = new PCID(268556109u);
			}
			return _SPFileSync_Subscription_NotSupported_Success;
		}
	}

	public static PCID SPFileSync_Subscription_NotSupported_Fail
	{
		get
		{
			if (_SPFileSync_Subscription_NotSupported_Fail == null)
			{
				_SPFileSync_Subscription_NotSupported_Fail = new PCID(173399086u);
			}
			return _SPFileSync_Subscription_NotSupported_Fail;
		}
	}

	public static PCID SPFileSync_SubscriptionId_SubscriptionGet_Success
	{
		get
		{
			if (_SPFileSync_SubscriptionId_SubscriptionGet_Success == null)
			{
				_SPFileSync_SubscriptionId_SubscriptionGet_Success = new PCID(1397542823u);
			}
			return _SPFileSync_SubscriptionId_SubscriptionGet_Success;
		}
	}

	public static PCID SPFileSync_SubscriptionId_SubscriptionGet_Fail
	{
		get
		{
			if (_SPFileSync_SubscriptionId_SubscriptionGet_Fail == null)
			{
				_SPFileSync_SubscriptionId_SubscriptionGet_Fail = new PCID(1416208565u);
			}
			return _SPFileSync_SubscriptionId_SubscriptionGet_Fail;
		}
	}

	public static PCID SPFileSync_SubscriptionId_NotSupported_Success
	{
		get
		{
			if (_SPFileSync_SubscriptionId_NotSupported_Success == null)
			{
				_SPFileSync_SubscriptionId_NotSupported_Success = new PCID(321559666u);
			}
			return _SPFileSync_SubscriptionId_NotSupported_Success;
		}
	}

	public static PCID SPFileSync_SubscriptionId_NotSupported_Fail
	{
		get
		{
			if (_SPFileSync_SubscriptionId_NotSupported_Fail == null)
			{
				_SPFileSync_SubscriptionId_NotSupported_Fail = new PCID(255478575u);
			}
			return _SPFileSync_SubscriptionId_NotSupported_Fail;
		}
	}

	public static PCID SPFileSync_Stats_Stats_Success
	{
		get
		{
			if (_SPFileSync_Stats_Stats_Success == null)
			{
				_SPFileSync_Stats_Stats_Success = new PCID(2048436251u);
			}
			return _SPFileSync_Stats_Stats_Success;
		}
	}

	public static PCID SPFileSync_Stats_Stats_Fail
	{
		get
		{
			if (_SPFileSync_Stats_Stats_Fail == null)
			{
				_SPFileSync_Stats_Stats_Fail = new PCID(395748534u);
			}
			return _SPFileSync_Stats_Stats_Fail;
		}
	}

	public static PCID SPFileSync_Stats_NotSupported_Success
	{
		get
		{
			if (_SPFileSync_Stats_NotSupported_Success == null)
			{
				_SPFileSync_Stats_NotSupported_Success = new PCID(1395276123u);
			}
			return _SPFileSync_Stats_NotSupported_Success;
		}
	}

	public static PCID SPFileSync_Stats_NotSupported_Fail
	{
		get
		{
			if (_SPFileSync_Stats_NotSupported_Fail == null)
			{
				_SPFileSync_Stats_NotSupported_Fail = new PCID(2138137764u);
			}
			return _SPFileSync_Stats_NotSupported_Fail;
		}
	}

	public static PCID SPFileSync_Telemetry_Telemetry_Success
	{
		get
		{
			if (_SPFileSync_Telemetry_Telemetry_Success == null)
			{
				_SPFileSync_Telemetry_Telemetry_Success = new PCID(2130569129u);
			}
			return _SPFileSync_Telemetry_Telemetry_Success;
		}
	}

	public static PCID SPFileSync_Telemetry_Telemetry_Fail
	{
		get
		{
			if (_SPFileSync_Telemetry_Telemetry_Fail == null)
			{
				_SPFileSync_Telemetry_Telemetry_Fail = new PCID(199143488u);
			}
			return _SPFileSync_Telemetry_Telemetry_Fail;
		}
	}

	public static PCID SPFileSync_Telemetry_NotSupported_Success
	{
		get
		{
			if (_SPFileSync_Telemetry_NotSupported_Success == null)
			{
				_SPFileSync_Telemetry_NotSupported_Success = new PCID(2058886759u);
			}
			return _SPFileSync_Telemetry_NotSupported_Success;
		}
	}

	public static PCID SPFileSync_Telemetry_NotSupported_Fail
	{
		get
		{
			if (_SPFileSync_Telemetry_NotSupported_Fail == null)
			{
				_SPFileSync_Telemetry_NotSupported_Fail = new PCID(2067275542u);
			}
			return _SPFileSync_Telemetry_NotSupported_Fail;
		}
	}

	public static PCID SPFileSync_Success
	{
		get
		{
			if (_SPFileSync_Success == null)
			{
				_SPFileSync_Success = new PCID(635728365u);
			}
			return _SPFileSync_Success;
		}
	}

	public static PCID SPFileSync_Fail
	{
		get
		{
			if (_SPFileSync_Fail == null)
			{
				_SPFileSync_Fail = new PCID(1812710333u);
			}
			return _SPFileSync_Fail;
		}
	}

	public static PCID SPFileSync_Items_Items_Success
	{
		get
		{
			if (_SPFileSync_Items_Items_Success == null)
			{
				_SPFileSync_Items_Items_Success = new PCID(1150817017u);
			}
			return _SPFileSync_Items_Items_Success;
		}
	}

	public static PCID SPFileSync_Items_Items_Fail
	{
		get
		{
			if (_SPFileSync_Items_Items_Fail == null)
			{
				_SPFileSync_Items_Items_Fail = new PCID(1107574868u);
			}
			return _SPFileSync_Items_Items_Fail;
		}
	}

	public static PCID SPFileSync_ItemResource_None_Success
	{
		get
		{
			if (_SPFileSync_ItemResource_None_Success == null)
			{
				_SPFileSync_ItemResource_None_Success = new PCID(1040294013u);
			}
			return _SPFileSync_ItemResource_None_Success;
		}
	}

	public static PCID SPFileSync_ItemResource_None_Fail
	{
		get
		{
			if (_SPFileSync_ItemResource_None_Fail == null)
			{
				_SPFileSync_ItemResource_None_Fail = new PCID(1694077278u);
			}
			return _SPFileSync_ItemResource_None_Fail;
		}
	}

	public static PCID SPFileSync_RootFolder_ChangeBatch_Success
	{
		get
		{
			if (_SPFileSync_RootFolder_ChangeBatch_Success == null)
			{
				_SPFileSync_RootFolder_ChangeBatch_Success = new PCID(1626578067u);
			}
			return _SPFileSync_RootFolder_ChangeBatch_Success;
		}
	}

	public static PCID SPFileSync_RootFolder_ChangeBatch_Fail
	{
		get
		{
			if (_SPFileSync_RootFolder_ChangeBatch_Fail == null)
			{
				_SPFileSync_RootFolder_ChangeBatch_Fail = new PCID(1986772114u);
			}
			return _SPFileSync_RootFolder_ChangeBatch_Fail;
		}
	}

	public static PCID SPFileSync_NotSupported_None_Success
	{
		get
		{
			if (_SPFileSync_NotSupported_None_Success == null)
			{
				_SPFileSync_NotSupported_None_Success = new PCID(602048262u);
			}
			return _SPFileSync_NotSupported_None_Success;
		}
	}

	public static PCID SPFileSync_NotSupported_None_Fail
	{
		get
		{
			if (_SPFileSync_NotSupported_None_Fail == null)
			{
				_SPFileSync_NotSupported_None_Fail = new PCID(692628589u);
			}
			return _SPFileSync_NotSupported_None_Fail;
		}
	}

	public static PCID SPFileSync_RootFolder_NotSupported_Success
	{
		get
		{
			if (_SPFileSync_RootFolder_NotSupported_Success == null)
			{
				_SPFileSync_RootFolder_NotSupported_Success = new PCID(1934830665u);
			}
			return _SPFileSync_RootFolder_NotSupported_Success;
		}
	}

	public static PCID SPFileSync_RootFolder_NotSupported_Fail
	{
		get
		{
			if (_SPFileSync_RootFolder_NotSupported_Fail == null)
			{
				_SPFileSync_RootFolder_NotSupported_Fail = new PCID(2091085793u);
			}
			return _SPFileSync_RootFolder_NotSupported_Fail;
		}
	}

	public static PCID SPFileSync_Items_ItemResource_Success
	{
		get
		{
			if (_SPFileSync_Items_ItemResource_Success == null)
			{
				_SPFileSync_Items_ItemResource_Success = new PCID(463663333u);
			}
			return _SPFileSync_Items_ItemResource_Success;
		}
	}

	public static PCID SPFileSync_Items_ItemResource_Fail
	{
		get
		{
			if (_SPFileSync_Items_ItemResource_Fail == null)
			{
				_SPFileSync_Items_ItemResource_Fail = new PCID(535845816u);
			}
			return _SPFileSync_Items_ItemResource_Fail;
		}
	}

	public static PCID SPFileSync_RootFolder_ChangeBatch_DeleteIfEmpty_Success
	{
		get
		{
			if (_SPFileSync_RootFolder_ChangeBatch_DeleteIfEmpty_Success == null)
			{
				_SPFileSync_RootFolder_ChangeBatch_DeleteIfEmpty_Success = new PCID(363922711u);
			}
			return _SPFileSync_RootFolder_ChangeBatch_DeleteIfEmpty_Success;
		}
	}

	public static PCID SPFileSync_RootFolder_ChangeBatch_DeleteIfEmpty_Fail
	{
		get
		{
			if (_SPFileSync_RootFolder_ChangeBatch_DeleteIfEmpty_Fail == null)
			{
				_SPFileSync_RootFolder_ChangeBatch_DeleteIfEmpty_Fail = new PCID(1336185346u);
			}
			return _SPFileSync_RootFolder_ChangeBatch_DeleteIfEmpty_Fail;
		}
	}

	public static PCID SPFileSync_RootFolder_ChangeBatch_NotSet_Success
	{
		get
		{
			if (_SPFileSync_RootFolder_ChangeBatch_NotSet_Success == null)
			{
				_SPFileSync_RootFolder_ChangeBatch_NotSet_Success = new PCID(829810791u);
			}
			return _SPFileSync_RootFolder_ChangeBatch_NotSet_Success;
		}
	}

	public static PCID SPFileSync_RootFolder_ChangeBatch_NotSet_Fail
	{
		get
		{
			if (_SPFileSync_RootFolder_ChangeBatch_NotSet_Fail == null)
			{
				_SPFileSync_RootFolder_ChangeBatch_NotSet_Fail = new PCID(1183579578u);
			}
			return _SPFileSync_RootFolder_ChangeBatch_NotSet_Fail;
		}
	}

	public static PCID SPFileSync_RootFolder_ChangeBatch_Update_Success
	{
		get
		{
			if (_SPFileSync_RootFolder_ChangeBatch_Update_Success == null)
			{
				_SPFileSync_RootFolder_ChangeBatch_Update_Success = new PCID(773665229u);
			}
			return _SPFileSync_RootFolder_ChangeBatch_Update_Success;
		}
	}

	public static PCID SPFileSync_RootFolder_ChangeBatch_Update_Fail
	{
		get
		{
			if (_SPFileSync_RootFolder_ChangeBatch_Update_Fail == null)
			{
				_SPFileSync_RootFolder_ChangeBatch_Update_Fail = new PCID(1181328295u);
			}
			return _SPFileSync_RootFolder_ChangeBatch_Update_Fail;
		}
	}

	public static PCID SPFileSync_None_NotSupported_Success
	{
		get
		{
			if (_SPFileSync_None_NotSupported_Success == null)
			{
				_SPFileSync_None_NotSupported_Success = new PCID(39586603u);
			}
			return _SPFileSync_None_NotSupported_Success;
		}
	}

	public static PCID SPFileSync_None_NotSupported_Fail
	{
		get
		{
			if (_SPFileSync_None_NotSupported_Fail == null)
			{
				_SPFileSync_None_NotSupported_Fail = new PCID(1560734085u);
			}
			return _SPFileSync_None_NotSupported_Fail;
		}
	}

	public static PCID CobaltGuidIndexInvalid
	{
		get
		{
			if (_CobaltGuidIndexInvalid == null)
			{
				_CobaltGuidIndexInvalid = new PCID(438923437u);
			}
			return _CobaltGuidIndexInvalid;
		}
	}

	public static PCID CobaltACEOverall
	{
		get
		{
			if (_CobaltACEOverall == null)
			{
				_CobaltACEOverall = new PCID(2013002809u);
			}
			return _CobaltACEOverall;
		}
	}

	public static PCID SPFileCollectionAddFail
	{
		get
		{
			if (_SPFileCollectionAddFail == null)
			{
				_SPFileCollectionAddFail = new PCID(2116207148u);
			}
			return _SPFileCollectionAddFail;
		}
	}

	public static PCID SPFileCollectionAddSuccess
	{
		get
		{
			if (_SPFileCollectionAddSuccess == null)
			{
				_SPFileCollectionAddSuccess = new PCID(1185266108u);
			}
			return _SPFileCollectionAddSuccess;
		}
	}

	public static PCID SPFileOpenBinaryStreamFail
	{
		get
		{
			if (_SPFileOpenBinaryStreamFail == null)
			{
				_SPFileOpenBinaryStreamFail = new PCID(1889432778u);
			}
			return _SPFileOpenBinaryStreamFail;
		}
	}

	public static PCID SPFileOpenBinaryStreamSuccess
	{
		get
		{
			if (_SPFileOpenBinaryStreamSuccess == null)
			{
				_SPFileOpenBinaryStreamSuccess = new PCID(997238443u);
			}
			return _SPFileOpenBinaryStreamSuccess;
		}
	}

	public static PCID SPDocumentChangeProcessingJob_NumScanOutOfSLA
	{
		get
		{
			if (_SPDocumentChangeProcessingJob_NumScanOutOfSLA == null)
			{
				_SPDocumentChangeProcessingJob_NumScanOutOfSLA = new PCID(1692335569u);
			}
			return _SPDocumentChangeProcessingJob_NumScanOutOfSLA;
		}
	}

	public static PCID ABSBlobReadSuccess
	{
		get
		{
			if (_ABSBlobReadSuccess == null)
			{
				_ABSBlobReadSuccess = new PCID(763821785u);
			}
			return _ABSBlobReadSuccess;
		}
	}

	public static PCID ABSBlobReadFailures
	{
		get
		{
			if (_ABSBlobReadFailures == null)
			{
				_ABSBlobReadFailures = new PCID(1827771681u);
			}
			return _ABSBlobReadFailures;
		}
	}

	public static PCID ABSBlobsReadBytesPerSecond
	{
		get
		{
			if (_ABSBlobsReadBytesPerSecond == null)
			{
				_ABSBlobsReadBytesPerSecond = new PCID(2102871815u);
			}
			return _ABSBlobsReadBytesPerSecond;
		}
	}

	public static PCID ABSBlobsWriteBytesPerSecond
	{
		get
		{
			if (_ABSBlobsWriteBytesPerSecond == null)
			{
				_ABSBlobsWriteBytesPerSecond = new PCID(645743583u);
			}
			return _ABSBlobsWriteBytesPerSecond;
		}
	}

	public static PCID CobaltHighLevelExceptionThrown
	{
		get
		{
			if (_CobaltHighLevelExceptionThrown == null)
			{
				_CobaltHighLevelExceptionThrown = new PCID(1132808993u);
			}
			return _CobaltHighLevelExceptionThrown;
		}
	}

	public static PCID CobaltGetVersionListOverall
	{
		get
		{
			if (_CobaltGetVersionListOverall == null)
			{
				_CobaltGetVersionListOverall = new PCID(2146804506u);
			}
			return _CobaltGetVersionListOverall;
		}
	}

	public static PCID CobaltGetVersionListDisabled
	{
		get
		{
			if (_CobaltGetVersionListDisabled == null)
			{
				_CobaltGetVersionListDisabled = new PCID(194374822u);
			}
			return _CobaltGetVersionListDisabled;
		}
	}

	public static PCID SPAntivirusScanningChangeJob_ScanStartDelay
	{
		get
		{
			if (_SPAntivirusScanningChangeJob_ScanStartDelay == null)
			{
				_SPAntivirusScanningChangeJob_ScanStartDelay = new PCID(1743838907u);
			}
			return _SPAntivirusScanningChangeJob_ScanStartDelay;
		}
	}

	public static PCID ABSBlobReadsOverPerfThreshold
	{
		get
		{
			if (_ABSBlobReadsOverPerfThreshold == null)
			{
				_ABSBlobReadsOverPerfThreshold = new PCID(252326754u);
			}
			return _ABSBlobReadsOverPerfThreshold;
		}
	}

	public static PCID ABSBlobWritesOverPerfThreshold
	{
		get
		{
			if (_ABSBlobWritesOverPerfThreshold == null)
			{
				_ABSBlobWritesOverPerfThreshold = new PCID(704688353u);
			}
			return _ABSBlobWritesOverPerfThreshold;
		}
	}

	public static PCID ABSBlobReadsUnderPerfThreshold
	{
		get
		{
			if (_ABSBlobReadsUnderPerfThreshold == null)
			{
				_ABSBlobReadsUnderPerfThreshold = new PCID(882377845u);
			}
			return _ABSBlobReadsUnderPerfThreshold;
		}
	}

	public static PCID ABSBlobWritesUnderPerfThreshold
	{
		get
		{
			if (_ABSBlobWritesUnderPerfThreshold == null)
			{
				_ABSBlobWritesUnderPerfThreshold = new PCID(1042019869u);
			}
			return _ABSBlobWritesUnderPerfThreshold;
		}
	}

	public static PCID ABSBlobTimeUntilExpirationHours
	{
		get
		{
			if (_ABSBlobTimeUntilExpirationHours == null)
			{
				_ABSBlobTimeUntilExpirationHours = new PCID(1700145646u);
			}
			return _ABSBlobTimeUntilExpirationHours;
		}
	}

	public static PCID WnsNotificationFailures
	{
		get
		{
			if (_WnsNotificationFailures == null)
			{
				_WnsNotificationFailures = new PCID(1511736316u);
			}
			return _WnsNotificationFailures;
		}
	}

	public static PCID WnsNotificationSuccess
	{
		get
		{
			if (_WnsNotificationSuccess == null)
			{
				_WnsNotificationSuccess = new PCID(2018503635u);
			}
			return _WnsNotificationSuccess;
		}
	}

	public static PCID WnsNotificationTotal
	{
		get
		{
			if (_WnsNotificationTotal == null)
			{
				_WnsNotificationTotal = new PCID(268789358u);
			}
			return _WnsNotificationTotal;
		}
	}

	public static PCID ABSBlobNotFound
	{
		get
		{
			if (_ABSBlobNotFound == null)
			{
				_ABSBlobNotFound = new PCID(1000412472u);
			}
			return _ABSBlobNotFound;
		}
	}

	public static PCID ABSBlobWriteFailures
	{
		get
		{
			if (_ABSBlobWriteFailures == null)
			{
				_ABSBlobWriteFailures = new PCID(1439143962u);
			}
			return _ABSBlobWriteFailures;
		}
	}

	public static PCID ABSBlobWriteSuccess
	{
		get
		{
			if (_ABSBlobWriteSuccess == null)
			{
				_ABSBlobWriteSuccess = new PCID(155203418u);
			}
			return _ABSBlobWriteSuccess;
		}
	}

	public static PCID ABSNearBlobRequestThrottle
	{
		get
		{
			if (_ABSNearBlobRequestThrottle == null)
			{
				_ABSNearBlobRequestThrottle = new PCID(1396788207u);
			}
			return _ABSNearBlobRequestThrottle;
		}
	}

	public static PCID ABSFarBlobRequestThrottle
	{
		get
		{
			if (_ABSFarBlobRequestThrottle == null)
			{
				_ABSFarBlobRequestThrottle = new PCID(1475702540u);
			}
			return _ABSFarBlobRequestThrottle;
		}
	}

	public static PCID ABSAzStorServiceError
	{
		get
		{
			if (_ABSAzStorServiceError == null)
			{
				_ABSAzStorServiceError = new PCID(1507101821u);
			}
			return _ABSAzStorServiceError;
		}
	}

	public static PCID ClaimMapCacheHit_Count
	{
		get
		{
			if (_ClaimMapCacheHit_Count == null)
			{
				_ClaimMapCacheHit_Count = new PCID(1522829509u);
			}
			return _ClaimMapCacheHit_Count;
		}
	}

	public static PCID ClaimMapCacheMiss_Count
	{
		get
		{
			if (_ClaimMapCacheMiss_Count == null)
			{
				_ClaimMapCacheMiss_Count = new PCID(918975162u);
			}
			return _ClaimMapCacheMiss_Count;
		}
	}

	public static PCID ClaimMapCacheRecalc_Count
	{
		get
		{
			if (_ClaimMapCacheRecalc_Count == null)
			{
				_ClaimMapCacheRecalc_Count = new PCID(2022995888u);
			}
			return _ClaimMapCacheRecalc_Count;
		}
	}

	public static PCID ClaimMapCacheRecalc_AvgDuration
	{
		get
		{
			if (_ClaimMapCacheRecalc_AvgDuration == null)
			{
				_ClaimMapCacheRecalc_AvgDuration = new PCID(775146529u);
			}
			return _ClaimMapCacheRecalc_AvgDuration;
		}
	}

	public static PCID ClaimMapCacheRecalc_AvgDuration_Base
	{
		get
		{
			if (_ClaimMapCacheRecalc_AvgDuration_Base == null)
			{
				_ClaimMapCacheRecalc_AvgDuration_Base = new PCID(1133433185u);
			}
			return _ClaimMapCacheRecalc_AvgDuration_Base;
		}
	}

	public static PCID ClaimMapCacheDeserialize_Count
	{
		get
		{
			if (_ClaimMapCacheDeserialize_Count == null)
			{
				_ClaimMapCacheDeserialize_Count = new PCID(1075858369u);
			}
			return _ClaimMapCacheDeserialize_Count;
		}
	}

	public static PCID ClaimMapCacheDeserialize_AvgDuration
	{
		get
		{
			if (_ClaimMapCacheDeserialize_AvgDuration == null)
			{
				_ClaimMapCacheDeserialize_AvgDuration = new PCID(266506355u);
			}
			return _ClaimMapCacheDeserialize_AvgDuration;
		}
	}

	public static PCID ClaimMapCacheDeserialize_AvgDuration_Base
	{
		get
		{
			if (_ClaimMapCacheDeserialize_AvgDuration_Base == null)
			{
				_ClaimMapCacheDeserialize_AvgDuration_Base = new PCID(2054078374u);
			}
			return _ClaimMapCacheDeserialize_AvgDuration_Base;
		}
	}

	public static PCID ClaimMapCacheSerialize_Count
	{
		get
		{
			if (_ClaimMapCacheSerialize_Count == null)
			{
				_ClaimMapCacheSerialize_Count = new PCID(2021142005u);
			}
			return _ClaimMapCacheSerialize_Count;
		}
	}

	public static PCID ClaimMapCacheSerialize_AvgDuration
	{
		get
		{
			if (_ClaimMapCacheSerialize_AvgDuration == null)
			{
				_ClaimMapCacheSerialize_AvgDuration = new PCID(498228558u);
			}
			return _ClaimMapCacheSerialize_AvgDuration;
		}
	}

	public static PCID ClaimMapCacheSerialize_AvgDuration_Base
	{
		get
		{
			if (_ClaimMapCacheSerialize_AvgDuration_Base == null)
			{
				_ClaimMapCacheSerialize_AvgDuration_Base = new PCID(828761363u);
			}
			return _ClaimMapCacheSerialize_AvgDuration_Base;
		}
	}

	public static PCID SetUserClaims_AvgDuration
	{
		get
		{
			if (_SetUserClaims_AvgDuration == null)
			{
				_SetUserClaims_AvgDuration = new PCID(1563364258u);
			}
			return _SetUserClaims_AvgDuration;
		}
	}

	public static PCID SetUserClaims_AvgDuration_Base
	{
		get
		{
			if (_SetUserClaims_AvgDuration_Base == null)
			{
				_SetUserClaims_AvgDuration_Base = new PCID(147370309u);
			}
			return _SetUserClaims_AvgDuration_Base;
		}
	}

	public static PCID UserClaimCacheSuccess_Count
	{
		get
		{
			if (_UserClaimCacheSuccess_Count == null)
			{
				_UserClaimCacheSuccess_Count = new PCID(180949477u);
			}
			return _UserClaimCacheSuccess_Count;
		}
	}

	public static PCID UserClaimCacheFail_Count
	{
		get
		{
			if (_UserClaimCacheFail_Count == null)
			{
				_UserClaimCacheFail_Count = new PCID(508259280u);
			}
			return _UserClaimCacheFail_Count;
		}
	}

	public static PCID UserClaimCacheFallbackSuccess_Count
	{
		get
		{
			if (_UserClaimCacheFallbackSuccess_Count == null)
			{
				_UserClaimCacheFallbackSuccess_Count = new PCID(214531827u);
			}
			return _UserClaimCacheFallbackSuccess_Count;
		}
	}

	public static PCID UserClaimCacheFallbackFail_Count
	{
		get
		{
			if (_UserClaimCacheFallbackFail_Count == null)
			{
				_UserClaimCacheFallbackFail_Count = new PCID(1748316671u);
			}
			return _UserClaimCacheFallbackFail_Count;
		}
	}

	public static PCID UserClaimCacheDeserialize_AvgDuration
	{
		get
		{
			if (_UserClaimCacheDeserialize_AvgDuration == null)
			{
				_UserClaimCacheDeserialize_AvgDuration = new PCID(538594139u);
			}
			return _UserClaimCacheDeserialize_AvgDuration;
		}
	}

	public static PCID UserClaimCacheDeserialize_AvgDuration_Base
	{
		get
		{
			if (_UserClaimCacheDeserialize_AvgDuration_Base == null)
			{
				_UserClaimCacheDeserialize_AvgDuration_Base = new PCID(541880263u);
			}
			return _UserClaimCacheDeserialize_AvgDuration_Base;
		}
	}

	public static PCID UserClaimRecalcSuccess_Count
	{
		get
		{
			if (_UserClaimRecalcSuccess_Count == null)
			{
				_UserClaimRecalcSuccess_Count = new PCID(2140861980u);
			}
			return _UserClaimRecalcSuccess_Count;
		}
	}

	public static PCID UserClaimCacheRecalcSuccess_AvgDuration
	{
		get
		{
			if (_UserClaimCacheRecalcSuccess_AvgDuration == null)
			{
				_UserClaimCacheRecalcSuccess_AvgDuration = new PCID(399998856u);
			}
			return _UserClaimCacheRecalcSuccess_AvgDuration;
		}
	}

	public static PCID UserClaimCacheRecalcSuccess_AvgDuration_Base
	{
		get
		{
			if (_UserClaimCacheRecalcSuccess_AvgDuration_Base == null)
			{
				_UserClaimCacheRecalcSuccess_AvgDuration_Base = new PCID(380040645u);
			}
			return _UserClaimCacheRecalcSuccess_AvgDuration_Base;
		}
	}

	public static PCID UserClaimRecalcFail_Count
	{
		get
		{
			if (_UserClaimRecalcFail_Count == null)
			{
				_UserClaimRecalcFail_Count = new PCID(1302336102u);
			}
			return _UserClaimRecalcFail_Count;
		}
	}

	public static PCID UserClaimCacheRecalcFail_AvgDuration
	{
		get
		{
			if (_UserClaimCacheRecalcFail_AvgDuration == null)
			{
				_UserClaimCacheRecalcFail_AvgDuration = new PCID(1652710711u);
			}
			return _UserClaimCacheRecalcFail_AvgDuration;
		}
	}

	public static PCID UserClaimCacheRecalcFail_AvgDuration_Base
	{
		get
		{
			if (_UserClaimCacheRecalcFail_AvgDuration_Base == null)
			{
				_UserClaimCacheRecalcFail_AvgDuration_Base = new PCID(558549861u);
			}
			return _UserClaimCacheRecalcFail_AvgDuration_Base;
		}
	}

	public static PCID ClaimMapCacheHitRatio_Count
	{
		get
		{
			if (_ClaimMapCacheHitRatio_Count == null)
			{
				_ClaimMapCacheHitRatio_Count = new PCID(555683203u);
			}
			return _ClaimMapCacheHitRatio_Count;
		}
	}

	public static PCID ClaimMapCacheHitRatio_Base
	{
		get
		{
			if (_ClaimMapCacheHitRatio_Base == null)
			{
				_ClaimMapCacheHitRatio_Base = new PCID(1800588382u);
			}
			return _ClaimMapCacheHitRatio_Base;
		}
	}

	public static PCID UserClaimCacheHitRatio_Count
	{
		get
		{
			if (_UserClaimCacheHitRatio_Count == null)
			{
				_UserClaimCacheHitRatio_Count = new PCID(1303316727u);
			}
			return _UserClaimCacheHitRatio_Count;
		}
	}

	public static PCID UserClaimCacheHitRatio_Base
	{
		get
		{
			if (_UserClaimCacheHitRatio_Base == null)
			{
				_UserClaimCacheHitRatio_Base = new PCID(1438745533u);
			}
			return _UserClaimCacheHitRatio_Base;
		}
	}

	public static PCID ClaimMapRecordInsertion_Count
	{
		get
		{
			if (_ClaimMapRecordInsertion_Count == null)
			{
				_ClaimMapRecordInsertion_Count = new PCID(2144646178u);
			}
			return _ClaimMapRecordInsertion_Count;
		}
	}

	public static PCID ClaimMapRecordDeletion_Count
	{
		get
		{
			if (_ClaimMapRecordDeletion_Count == null)
			{
				_ClaimMapRecordDeletion_Count = new PCID(303206091u);
			}
			return _ClaimMapRecordDeletion_Count;
		}
	}

	public static PCID ClaimMapRecordAverageSizeInBytes_Count
	{
		get
		{
			if (_ClaimMapRecordAverageSizeInBytes_Count == null)
			{
				_ClaimMapRecordAverageSizeInBytes_Count = new PCID(963023161u);
			}
			return _ClaimMapRecordAverageSizeInBytes_Count;
		}
	}

	public static PCID ClaimMapTotalSizeInBytes_Count
	{
		get
		{
			if (_ClaimMapTotalSizeInBytes_Count == null)
			{
				_ClaimMapTotalSizeInBytes_Count = new PCID(780495450u);
			}
			return _ClaimMapTotalSizeInBytes_Count;
		}
	}

	public static PCID ClaimMapMaximumSizeInBytes_Count
	{
		get
		{
			if (_ClaimMapMaximumSizeInBytes_Count == null)
			{
				_ClaimMapMaximumSizeInBytes_Count = new PCID(1628896534u);
			}
			return _ClaimMapMaximumSizeInBytes_Count;
		}
	}

	public static PCID ClaimMapRecord_Count
	{
		get
		{
			if (_ClaimMapRecord_Count == null)
			{
				_ClaimMapRecord_Count = new PCID(1813856924u);
			}
			return _ClaimMapRecord_Count;
		}
	}

	public static PCID DynamicClaimFlightCheck_AvgDuration
	{
		get
		{
			if (_DynamicClaimFlightCheck_AvgDuration == null)
			{
				_DynamicClaimFlightCheck_AvgDuration = new PCID(316590186u);
			}
			return _DynamicClaimFlightCheck_AvgDuration;
		}
	}

	public static PCID DynamicClaimFlightCheck_AvgDuration_Base
	{
		get
		{
			if (_DynamicClaimFlightCheck_AvgDuration_Base == null)
			{
				_DynamicClaimFlightCheck_AvgDuration_Base = new PCID(1976566825u);
			}
			return _DynamicClaimFlightCheck_AvgDuration_Base;
		}
	}

	public static PCID ULSTotalCount
	{
		get
		{
			if (_ULSTotalCount == null)
			{
				_ULSTotalCount = new PCID(805279258u);
			}
			return _ULSTotalCount;
		}
	}

	public static PCID ULSVerboseAndVerbExCount
	{
		get
		{
			if (_ULSVerboseAndVerbExCount == null)
			{
				_ULSVerboseAndVerbExCount = new PCID(1898180316u);
			}
			return _ULSVerboseAndVerbExCount;
		}
	}

	public static PCID ULSEvents
	{
		get
		{
			if (_ULSEvents == null)
			{
				_ULSEvents = new PCID(964784437u);
			}
			return _ULSEvents;
		}
	}

	public static PCID InvitationEmailSendingSuccess
	{
		get
		{
			if (_InvitationEmailSendingSuccess == null)
			{
				_InvitationEmailSendingSuccess = new PCID(924191376u);
			}
			return _InvitationEmailSendingSuccess;
		}
	}

	public static PCID InvitationEmailSendingFailure
	{
		get
		{
			if (_InvitationEmailSendingFailure == null)
			{
				_InvitationEmailSendingFailure = new PCID(621015280u);
			}
			return _InvitationEmailSendingFailure;
		}
	}

	public static PCID ExternalUserLoginFailure
	{
		get
		{
			if (_ExternalUserLoginFailure == null)
			{
				_ExternalUserLoginFailure = new PCID(537668291u);
			}
			return _ExternalUserLoginFailure;
		}
	}

	public static PCID ExternalUserLoginAttempt
	{
		get
		{
			if (_ExternalUserLoginAttempt == null)
			{
				_ExternalUserLoginAttempt = new PCID(791315805u);
			}
			return _ExternalUserLoginAttempt;
		}
	}

	public static PCID InMemCacheHit_Rate
	{
		get
		{
			if (_InMemCacheHit_Rate == null)
			{
				_InMemCacheHit_Rate = new PCID(1833776136u);
			}
			return _InMemCacheHit_Rate;
		}
	}

	public static PCID InMemCacheHitRatio_RawBase
	{
		get
		{
			if (_InMemCacheHitRatio_RawBase == null)
			{
				_InMemCacheHitRatio_RawBase = new PCID(2036178274u);
			}
			return _InMemCacheHitRatio_RawBase;
		}
	}

	public static PCID InMemCacheHit_Ratio
	{
		get
		{
			if (_InMemCacheHit_Ratio == null)
			{
				_InMemCacheHit_Ratio = new PCID(286212138u);
			}
			return _InMemCacheHit_Ratio;
		}
	}

	public static PCID InMemCacheMiss_Rate
	{
		get
		{
			if (_InMemCacheMiss_Rate == null)
			{
				_InMemCacheMiss_Rate = new PCID(1829682505u);
			}
			return _InMemCacheMiss_Rate;
		}
	}

	public static PCID FileSysCacheHit_Rate
	{
		get
		{
			if (_FileSysCacheHit_Rate == null)
			{
				_FileSysCacheHit_Rate = new PCID(592246422u);
			}
			return _FileSysCacheHit_Rate;
		}
	}

	public static PCID FileSysCacheHitRatio_RawBase
	{
		get
		{
			if (_FileSysCacheHitRatio_RawBase == null)
			{
				_FileSysCacheHitRatio_RawBase = new PCID(412285666u);
			}
			return _FileSysCacheHitRatio_RawBase;
		}
	}

	public static PCID FileSysCacheHit_Ratio
	{
		get
		{
			if (_FileSysCacheHit_Ratio == null)
			{
				_FileSysCacheHit_Ratio = new PCID(281935728u);
			}
			return _FileSysCacheHit_Ratio;
		}
	}

	public static PCID FileSysCacheMiss_Rate
	{
		get
		{
			if (_FileSysCacheMiss_Rate == null)
			{
				_FileSysCacheMiss_Rate = new PCID(1825309203u);
			}
			return _FileSysCacheMiss_Rate;
		}
	}

	public static PCID FileSysCacheAverageReadTime_AverageBase
	{
		get
		{
			if (_FileSysCacheAverageReadTime_AverageBase == null)
			{
				_FileSysCacheAverageReadTime_AverageBase = new PCID(1685712878u);
			}
			return _FileSysCacheAverageReadTime_AverageBase;
		}
	}

	public static PCID FileSysCacheAverageReadTime_AverageTimer
	{
		get
		{
			if (_FileSysCacheAverageReadTime_AverageTimer == null)
			{
				_FileSysCacheAverageReadTime_AverageTimer = new PCID(1251673850u);
			}
			return _FileSysCacheAverageReadTime_AverageTimer;
		}
	}

	public static PCID FileSysCacheAverageWriteTime_AverageBase
	{
		get
		{
			if (_FileSysCacheAverageWriteTime_AverageBase == null)
			{
				_FileSysCacheAverageWriteTime_AverageBase = new PCID(1666884013u);
			}
			return _FileSysCacheAverageWriteTime_AverageBase;
		}
	}

	public static PCID FileSysCacheWriteTime_AverageTimer
	{
		get
		{
			if (_FileSysCacheWriteTime_AverageTimer == null)
			{
				_FileSysCacheWriteTime_AverageTimer = new PCID(908830710u);
			}
			return _FileSysCacheWriteTime_AverageTimer;
		}
	}

	public static PCID DBHit_Rate
	{
		get
		{
			if (_DBHit_Rate == null)
			{
				_DBHit_Rate = new PCID(1994832223u);
			}
			return _DBHit_Rate;
		}
	}

	public static PCID DBHitRatio_RawBase
	{
		get
		{
			if (_DBHitRatio_RawBase == null)
			{
				_DBHitRatio_RawBase = new PCID(293307515u);
			}
			return _DBHitRatio_RawBase;
		}
	}

	public static PCID DBHit_Ratio
	{
		get
		{
			if (_DBHit_Ratio == null)
			{
				_DBHit_Ratio = new PCID(1165855798u);
			}
			return _DBHit_Ratio;
		}
	}

	public static PCID DBAverageReadTime_AverageBase
	{
		get
		{
			if (_DBAverageReadTime_AverageBase == null)
			{
				_DBAverageReadTime_AverageBase = new PCID(115702652u);
			}
			return _DBAverageReadTime_AverageBase;
		}
	}

	public static PCID DBAverageReadTime_AverageTimer
	{
		get
		{
			if (_DBAverageReadTime_AverageTimer == null)
			{
				_DBAverageReadTime_AverageTimer = new PCID(703608547u);
			}
			return _DBAverageReadTime_AverageTimer;
		}
	}

	public static PCID CacheHitsPerSecond
	{
		get
		{
			if (_CacheHitsPerSecond == null)
			{
				_CacheHitsPerSecond = new PCID(660286208u);
			}
			return _CacheHitsPerSecond;
		}
	}

	public static PCID CacheMissesPerSecond
	{
		get
		{
			if (_CacheMissesPerSecond == null)
			{
				_CacheMissesPerSecond = new PCID(1804250881u);
			}
			return _CacheMissesPerSecond;
		}
	}

	public static PCID FindersPerSecond
	{
		get
		{
			if (_FindersPerSecond == null)
			{
				_FindersPerSecond = new PCID(75507682u);
			}
			return _FindersPerSecond;
		}
	}

	public static PCID SpecificFindersPerSecond
	{
		get
		{
			if (_SpecificFindersPerSecond == null)
			{
				_SpecificFindersPerSecond = new PCID(1486018371u);
			}
			return _SpecificFindersPerSecond;
		}
	}

	public static PCID GenericInvokersPerSecond
	{
		get
		{
			if (_GenericInvokersPerSecond == null)
			{
				_GenericInvokersPerSecond = new PCID(242792451u);
			}
			return _GenericInvokersPerSecond;
		}
	}

	public static PCID IdEnumeratorsPerSecond
	{
		get
		{
			if (_IdEnumeratorsPerSecond == null)
			{
				_IdEnumeratorsPerSecond = new PCID(1602560970u);
			}
			return _IdEnumeratorsPerSecond;
		}
	}

	public static PCID ScalarsPerSecond
	{
		get
		{
			if (_ScalarsPerSecond == null)
			{
				_ScalarsPerSecond = new PCID(1291985010u);
			}
			return _ScalarsPerSecond;
		}
	}

	public static PCID AccessCheckersPerSecond
	{
		get
		{
			if (_AccessCheckersPerSecond == null)
			{
				_AccessCheckersPerSecond = new PCID(957882823u);
			}
			return _AccessCheckersPerSecond;
		}
	}

	public static PCID CreatorsPerSecond
	{
		get
		{
			if (_CreatorsPerSecond == null)
			{
				_CreatorsPerSecond = new PCID(200385274u);
			}
			return _CreatorsPerSecond;
		}
	}

	public static PCID UpdatersPerSecond
	{
		get
		{
			if (_UpdatersPerSecond == null)
			{
				_UpdatersPerSecond = new PCID(1902069442u);
			}
			return _UpdatersPerSecond;
		}
	}

	public static PCID DeletersPerSecond
	{
		get
		{
			if (_DeletersPerSecond == null)
			{
				_DeletersPerSecond = new PCID(1831783689u);
			}
			return _DeletersPerSecond;
		}
	}

	public static PCID ChangedIdEnumeratorsPerSecond
	{
		get
		{
			if (_ChangedIdEnumeratorsPerSecond == null)
			{
				_ChangedIdEnumeratorsPerSecond = new PCID(606507726u);
			}
			return _ChangedIdEnumeratorsPerSecond;
		}
	}

	public static PCID DeletedIdEnumeratorsPerSecond
	{
		get
		{
			if (_DeletedIdEnumeratorsPerSecond == null)
			{
				_DeletedIdEnumeratorsPerSecond = new PCID(38632913u);
			}
			return _DeletedIdEnumeratorsPerSecond;
		}
	}

	public static PCID AssociationNavigatorsPerSecond
	{
		get
		{
			if (_AssociationNavigatorsPerSecond == null)
			{
				_AssociationNavigatorsPerSecond = new PCID(771984812u);
			}
			return _AssociationNavigatorsPerSecond;
		}
	}

	public static PCID AssociatorsPerSecond
	{
		get
		{
			if (_AssociatorsPerSecond == null)
			{
				_AssociatorsPerSecond = new PCID(1937846468u);
			}
			return _AssociatorsPerSecond;
		}
	}

	public static PCID DisassociatorsPerSecond
	{
		get
		{
			if (_DisassociatorsPerSecond == null)
			{
				_DisassociatorsPerSecond = new PCID(1806486009u);
			}
			return _DisassociatorsPerSecond;
		}
	}

	public static PCID StreamAccessorsPerSecond
	{
		get
		{
			if (_StreamAccessorsPerSecond == null)
			{
				_StreamAccessorsPerSecond = new PCID(104514764u);
			}
			return _StreamAccessorsPerSecond;
		}
	}

	public static PCID BinarySecurityDescriptorAccessorsPerSecond
	{
		get
		{
			if (_BinarySecurityDescriptorAccessorsPerSecond == null)
			{
				_BinarySecurityDescriptorAccessorsPerSecond = new PCID(581374769u);
			}
			return _BinarySecurityDescriptorAccessorsPerSecond;
		}
	}

	public static PCID BulkSpecificFindersPerSecond
	{
		get
		{
			if (_BulkSpecificFindersPerSecond == null)
			{
				_BulkSpecificFindersPerSecond = new PCID(1458245437u);
			}
			return _BulkSpecificFindersPerSecond;
		}
	}

	public static PCID BulkAssociatedIdEnumeratorsPerSecond
	{
		get
		{
			if (_BulkAssociatedIdEnumeratorsPerSecond == null)
			{
				_BulkAssociatedIdEnumeratorsPerSecond = new PCID(814569143u);
			}
			return _BulkAssociatedIdEnumeratorsPerSecond;
		}
	}

	public static PCID BulkAssociationNavigatorsPerSecond
	{
		get
		{
			if (_BulkAssociationNavigatorsPerSecond == null)
			{
				_BulkAssociationNavigatorsPerSecond = new PCID(672312640u);
			}
			return _BulkAssociationNavigatorsPerSecond;
		}
	}

	public static PCID BulkIdEnumeratorsPerSecond
	{
		get
		{
			if (_BulkIdEnumeratorsPerSecond == null)
			{
				_BulkIdEnumeratorsPerSecond = new PCID(115813783u);
			}
			return _BulkIdEnumeratorsPerSecond;
		}
	}

	public static PCID TotalCallsPerSecond
	{
		get
		{
			if (_TotalCallsPerSecond == null)
			{
				_TotalCallsPerSecond = new PCID(49984307u);
			}
			return _TotalCallsPerSecond;
		}
	}

	public static PCID OnlineFailures
	{
		get
		{
			if (_OnlineFailures == null)
			{
				_OnlineFailures = new PCID(331355569u);
			}
			return _OnlineFailures;
		}
	}

	private PCID(uint value)
		: base(value)
	{
	}
}
