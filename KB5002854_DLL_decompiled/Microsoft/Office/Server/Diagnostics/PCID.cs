namespace Microsoft.Office.Server.Diagnostics;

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

	private static PCID _SspJobExecuteRate;

	private static PCID _WssSynchChangeProcessRate;

	private static PCID _WssSynchContentDBProcessRate;

	private static PCID _WssSynchProfileCopyRate;

	private static PCID _WssSynchSiteProcessRate;

	private static PCID _WssSynchColumnsCreated;

	private static PCID _SspPersonalThroughput;

	private static PCID _SspPublicThroughput;

	private static PCID _CacheCount;

	private static PCID _CacheHitRatio;

	private static PCID _CacheHits;

	private static PCID _CacheReads;

	private static PCID _AllocatedBytes;

	private static PCID _UsedBytes;

	private static PCID _ObjectCount;

	private static PCID _LMTRepopulationCount_Total;

	private static PCID _EntityRepopulationCount_Total;

	private static PCID _LMTCacheMiss_Ratio;

	private static PCID _LMTCacheMissRatio_RawBase;

	private static PCID _CrossGeoCalls_Total;

	private static PCID _CrossGeoErrors_Total;

	private static PCID _InProgressCreations;

	private static PCID _Queue1WaitTime;

	private static PCID _Queue1WaitTimeBase;

	private static PCID _Queue2WaitTime;

	private static PCID _Queue2WaitTimeBase;

	private static PCID _NonInteractiveQueueWaitTime;

	private static PCID _NonInteractiveQueueWaitTimeBase;

	private static PCID _MySiteRenameScenarioStart;

	private static PCID _MySiteRenameScenarioFail;

	private static PCID _MySiteRenameScenarioSuccess;

	private static PCID _PersonalSite_RedirectHitCount;

	private static PCID _PersonalSite_RedirectSuccessCount;

	private static PCID _PersonalSite_RedirectFailureCount;

	private static PCID _MySiteGetUserProfile;

	private static PCID _MySiteProcessWorkItemCore;

	private static PCID _ProcessWorkItemSuccess;

	private static PCID _ProcessWorkItemFailure;

	private static PCID _MySiteProcessWorkItemSuccess;

	private static PCID _MySiteProcessWorkItemFailure;

	private static PCID _InProgressFeatureCount;

	private static PCID _SingleFileUploadStart;

	private static PCID _SingleFileUploadSuccess;

	private static PCID _MultipleFileUploadStart;

	private static PCID _MultipleFileUploadSuccess;

	private static PCID _SPAppsIMFileUploadStart;

	private static PCID _SPAppsIMFileUploadSuccess;

	private static PCID _ManualWorkflowStartFailures;

	private static PCID _ManualWorkflowStartLatency;

	private static PCID _TaxonomyGetSessionDataStart;

	private static PCID _TaxonomyGetSessionDataSuccess;

	private static PCID _GroupSiteCollectionCreateStart;

	private static PCID _GroupSiteCollectionCreateSuccess;

	private static PCID _VideoProcessingJobStarted;

	private static PCID _VideoProcessingJobSucceed;

	private static PCID _VideoProcessingJobCanceled;

	private static PCID _SendEmailStart;

	private static PCID _SendEmailSuccess;

	private static PCID _ModernGroupCommitStart;

	private static PCID _ModernGroupCommitSuccess;

	private static PCID _ManualWorkflowStartSuccesses;

	private static PCID _FailedDirectoryObjectCommit;

	private static PCID _FailedDirectoryObjectGet;

	private static PCID _UserSiteCollectionCreateStart;

	private static PCID _UserSiteCollectionCreateSuccess;

	private static PCID _UserProfilesOWAWebService_TotalRequestCount;

	private static PCID _UserProfilesOWAWebService_TotalFailureCount;

	private static PCID _UserProfilesOWAWebService_OAuthFailureCount;

	private static PCID _UserProfilesOWAWebService_ExchangeFailureCount;

	private static PCID _SynchronousRequestsCount;

	private static PCID _SynchronousRequestsSuccessCount;

	private static PCID _SynchronousRequestsSuccessProcessingTime;

	private static PCID _SynchronousRequestsFailureCount;

	private static PCID _ProfilesLoadedFromDatabase;

	private static PCID _AverageLoadTimeProfileFromDatabase;

	private static PCID _BaseAverageLoadTimeProfileFromDatabase;

	private static PCID _ProfilesLoadedFromService;

	private static PCID _AverageLoadTimeProfileFromService;

	private static PCID _BaseAverageLoadTimeProfileFromService;

	private static PCID _ProfileCacheMiss;

	private static PCID _AverageProfileCacheMissDuration;

	private static PCID _BaseAverageProfileCacheMissDuration;

	private static PCID _FailedProfileLoads;

	private static PCID _ProfileUsersNotFound;

	private static PCID _FailedProfileDatabaseReadOnly;

	private static PCID _ProfilesLoadedFromDatabaseByPropertyValue;

	private static PCID _DirectoryQueueSize;

	private static PCID _BaseDirectoryAverageItemAge;

	private static PCID _DirectoryAverageItemAge;

	private static PCID _BaseDirectoryAverageItemProcessingDuration;

	private static PCID _DirectoryAverageItemProcessingDuration;

	private static PCID _FailedOperationsQueueSize;

	private static PCID _TotalRequests;

	private static PCID _RequestsPerSec;

	private static PCID _FailedRequestsPerSec;

	private static PCID _UnexpectedFailedRequestsPerSec;

	private static PCID _TotalSuccesses;

	private static PCID _TotalFailures;

	private static PCID _RequestFailureRatioBase;

	private static PCID _RequestFailureRatio;

	private static PCID _RequestUnexpectedFailureRatioBase;

	private static PCID _RequestUnexpectedFailureRatio;

	private static PCID _ReadSuccesses;

	private static PCID _ReadFailures;

	private static PCID _WriteSuccesses;

	private static PCID _WriteFailures;

	private static PCID _AverageReadLatencyBase;

	private static PCID _AverageReadLatencyMs;

	private static PCID _AverageWriteLatencyBase;

	private static PCID _AverageWriteLatencyMs;

	private static PCID _FDCacheReads;

	private static PCID _FDCacheReadsPerSec;

	private static PCID _FDCacheHits;

	private static PCID _FDCacheHitRatioBase;

	private static PCID _FDCacheHitRatio;

	private static PCID _AzureActiveDirectoryTotalOperations;

	private static PCID _AzureActiveDirectoryOperationsPerSec;

	private static PCID _AzureActiveDirectoryOperationFailureRatioBase;

	private static PCID _AzureActiveDirectoryOperationFailureRatio;

	private static PCID _AzureActiveDirectoryAverageOperationLatencyBase;

	private static PCID _AzureActiveDirectoryAverageOperationLatencyMs;

	private static PCID _AzureActiveDirectoryTotalSuccesses;

	private static PCID _AzureActiveDirectoryTotalFailures;

	private static PCID _AzureActiveDirectoryMalformedRequestFailures;

	private static PCID _AzureActiveDirectoryUnauthorizedFailures;

	private static PCID _AzureActiveDirectoryResourceNotFoundFailures;

	private static PCID _AzureActiveDirectoryThrottledFailures;

	private static PCID _AzureActiveDirectoryCurrentConnectionPoolCount;

	private static PCID _Adds;

	private static PCID _Deletes;

	private static PCID _Updates;

	private static PCID _Successes;

	private static PCID _Failures;

	private static PCID _Ignores;

	private static PCID _Age;

	private static PCID _Phase;

	private static PCID _AsDalGetObjectSchemaAverageDurationBase;

	private static PCID _AsDalGetObjectSchemaAverageDuration;

	private static PCID _AsDalDacExtractionAverageDurationBase;

	private static PCID _AsDalDacExtractionAverageDuration;

	private static PCID _AsDalDacInstallationAverageDurationBase;

	private static PCID _AsDalDacInstallationAverageDuration;

	private static PCID _AsDalAvgSQLConnectionRetryAttemptsBase;

	private static PCID _AsDalAvgSQLConnectionRetryAttempts;

	private static PCID _AsDalAvgSQLConnectionRetryFailuresBase;

	private static PCID _AsDalAvgSQLConnectionRetryFailures;

	private static PCID _AsDalAvgSucceededSQLRetryAttemptsBase;

	private static PCID _AsDalAvgSucceededSQLRetryAttempts;

	private static PCID _AsDalAvgSucceededSQLConnectionAttemptsBase;

	private static PCID _AsDalAvgSucceededSQLConnectionAttempts;

	private static PCID _AsDalTotalSQLConnectionAttempts;

	private static PCID _AsDalAvgSQLWriteFailuresBase;

	private static PCID _AsDalAvgSQLWriteFailures;

	private static PCID _AsDalTotalSQLWriteAttempts;

	private static PCID _AsDalTotalUniqueSQLConnectionAttempts;

	private static PCID _AsDalTotalUniqueSqlConnectionSuccess;

	private static PCID _AsDalTotalSqlConnectionRetryAttempts;

	private static PCID _AsDalTotalSqlConnectionRetrySuccess;

	private static PCID _AsDalPlaceHolder1;

	private static PCID _AsDalPlaceHolder2;

	private static PCID _AsDalPlaceHolder3;

	private static PCID _AsDalPlaceHolder4;

	private static PCID _AsDalPlaceHolder5;

	private static PCID _AsDalPlaceHolder6;

	private static PCID _AsDalPlaceHolder7;

	private static PCID _AsDalPlaceHolder8;

	private static PCID _AsDalPlaceHolder9;

	private static PCID _AsDalPlaceHolder10;

	private static PCID _AsDscSelectRequestsPerSecond;

	private static PCID _AsDscUpdateRequestsPerSecond;

	private static PCID _AsDscInsertRequestsPerSecond;

	private static PCID _AsDscDeleteRequestsPerSecond;

	private static PCID _AsDscSelectProcessingTimeAvg;

	private static PCID _AsDscSelectProcessingTimeAvgBase;

	private static PCID _AsDscUpdateProcessingTimeAvg;

	private static PCID _AsDscUpdateProcessingTimeAvgBase;

	private static PCID _AsDscInsertProcessingTimeAvg;

	private static PCID _AsDscInsertProcessingTimeAvgBase;

	private static PCID _AsDscDeleteProcessingTimeAvg;

	private static PCID _AsDscDeleteProcessingTimeAvgBase;

	private static PCID _AsDscSelectFailuresPerSecond;

	private static PCID _AsDscUpdateFailuresPerSecond;

	private static PCID _AsDscInsertFailuresPerSecond;

	private static PCID _AsDscDeleteFailuresPerSecond;

	private static PCID _AsDscDeleteAllRequestsPerSecond;

	private static PCID _AsDscDeleteAllFailuresPerSecond;

	private static PCID _AsDscDeleteAllProcessingTimeAvg;

	private static PCID _AsDscDeleteAllProcessingTimeAvgBase;

	private static PCID _AsDscPlaceHolder5;

	private static PCID _AsDscPlaceHolder6;

	private static PCID _AsDscPlaceHolder7;

	private static PCID _AsDscPlaceHolder8;

	private static PCID _AsDscPlaceHolder9;

	private static PCID _AsDscPlaceHolder10;

	private static PCID _AsQpCompilationsPerSecond;

	private static PCID _AsQpCompilationAverageDuration;

	private static PCID _AsQpCompilationAverageDurationBase;

	private static PCID _AsQpPlaceHolder1;

	private static PCID _AsQpPlaceHolder2;

	private static PCID _AsQpPlaceHolder3;

	private static PCID _AsQpPlaceHolder4;

	private static PCID _AsQpPlaceHolder5;

	private static PCID _AsQpPlaceHolder6;

	private static PCID _AsQpPlaceHolder7;

	private static PCID _AsQpPlaceHolder8;

	private static PCID _AsQpPlaceHolder9;

	private static PCID _AsQpPlaceHolder10;

	private static PCID _AsDfwpRequestsPerSecond;

	private static PCID _AsDfwpRequestProcessingTimeAvg;

	private static PCID _AsDfwpRequestProcessingTimeAvgBase;

	private static PCID _AsDfwpPlaceHolder1;

	private static PCID _AsDfwpPlaceHolder2;

	private static PCID _AsDfwpPlaceHolder3;

	private static PCID _AsDfwpPlaceHolder4;

	private static PCID _AsDfwpPlaceHolder5;

	private static PCID _AsDfwpPlaceHolder6;

	private static PCID _AsDfwpPlaceHolder7;

	private static PCID _AsDfwpPlaceHolder8;

	private static PCID _AsDfwpPlaceHolder9;

	private static PCID _AsDfwpPlaceHolder10;

	private static PCID _AsFrmOpRequestProcessingTimeAvg;

	private static PCID _AsFrmOpRequestProcessingTimeAvgBase;

	private static PCID _AsFrmOpGetDataTimeAvg;

	private static PCID _AsFrmOpGetDataTimeAvgBase;

	private static PCID _AsFrmOpInsertRecordTimeAvg;

	private static PCID _AsFrmOpInsertRecordTimeAvgBase;

	private static PCID _AsFrmOpUpdateRecordTimeAvg;

	private static PCID _AsFrmOpUpdateRecordTimeAvgBase;

	private static PCID _AsFrmOpDeleteRecordTimeAvg;

	private static PCID _AsFrmOpDeleteRecordTimeAvgBase;

	private static PCID _AsFrmOpDeleteAllRecordTimeAvg;

	private static PCID _AsFrmOpDeleteAllRecordTimeAvgBase;

	private static PCID _AsFrmOpPlaceHolder3;

	private static PCID _AsFrmOpPlaceHolder4;

	private static PCID _AsFrmOpPlaceHolder5;

	private static PCID _AsFrmOpPlaceHolder6;

	private static PCID _AsFrmOpPlaceHolder7;

	private static PCID _AsFrmOpPlaceHolder8;

	private static PCID _AsFrmOpPlaceHolder9;

	private static PCID _AsFrmOpPlaceHolder10;

	private static PCID _AsAdsOpenSessionTimeAvg;

	private static PCID _AsAdsOpenSessionTimeAvgBase;

	private static PCID _AsAdsOpenResultSetTimeAvg;

	private static PCID _AsAdsOpenResultSetTimeAvgBase;

	private static PCID _AsAdsGetCacheDataTimeAvg;

	private static PCID _AsAdsGetCacheDataTimeAvgBase;

	private static PCID _AsAdsActiveRequests;

	private static PCID _AsAdsActiveSessions;

	private static PCID _AsAdsRequestTimeAvg;

	private static PCID _AsAdsRequestTimeAvgBase;

	private static PCID _AsAdsSessionTimeAvg;

	private static PCID _AsAdsSessionTimeAvgBase;

	private static PCID _AsEsEcsActiveSessions;

	private static PCID _AsEsEcsAverageSessionTime;

	private static PCID _AsEsEcsAverageSessionTimeBase;

	private static PCID _AsEsEcsSessionsPerSecond;

	private static PCID _AsEsEcsActiveRequests;

	private static PCID _AsEsEcsAverageRequestTime;

	private static PCID _AsEsEcsAverageRequestTimeBase;

	private static PCID _AsEsEcsRequestsPerSecond;

	private static PCID _AsEsEcsRequestsWithErrorsPerSecond;

	private static PCID _AsEsEcsCurrentSizeOfMemoryCache;

	private static PCID _AsEsEcsCurrentHealth;

	private static PCID _AsAdsActiveDataStoreRequests;

	private static PCID _AsAdsDataStoreRequestsPerSecond;

	private static PCID _AsAdsDataStoreRequestsAvgRequestTime;

	private static PCID _AsAdsDataStoreRequestsAvgRequestTimeBase;

	private static PCID _AsAdsMaxMemUsage;

	private static PCID _AsAdsMaxCPUUsage;

	private static PCID _AsAdsCapacityAccessWorkload;

	private static PCID _AsAdsCapacityAppWorkload;

	private static PCID _AsAdsAvailabilityAccessWorkload;

	private static PCID _AsAdsAvailabilityAppWorkload;

	private static PCID _AsAdsPlaceHolder7;

	private static PCID _AsAdsPlaceHolder8;

	private static PCID _AsAdsPlaceHolder9;

	private static PCID _AsAdsPlaceHolder10;

	private static PCID _AsEsProxyRequestsPerSecond;

	private static PCID _AsEsProxyActiveRequests;

	private static PCID _AsEsProxyAverageRequestTime;

	private static PCID _AsEsProxyAverageRequestTimeBase;

	private static PCID _AsAdsTotalHealthyAvailableAdsServers;

	private static PCID _AsAdsTotalAvailableAdsServers;

	private static PCID _AsEsPlaceHolder1;

	private static PCID _AsEsPlaceHolder2;

	private static PCID _AsEsPlaceHolder3;

	private static PCID _AsEsPlaceHolder4;

	private static PCID _AsEsPlaceHolder5;

	private static PCID _AsEsPlaceHolder6;

	private static PCID _AsEsPlaceHolder7;

	private static PCID _AsEsPlaceHolder8;

	private static PCID _AsEsPlaceHolder9;

	private static PCID _AsEsPlaceHolder10;

	private static PCID _AsSSSAppLoginCreatePerSecond;

	private static PCID _AsSSSAppLoginDeletePerSecond;

	private static PCID _AsSSSAppLoginGetPerSecond;

	private static PCID _AsSSSAppLoginSetPerSecond;

	private static PCID _AsSSSServerLoginCreatePerSecond;

	private static PCID _AsSSSServerLoginDeletePerSecond;

	private static PCID _AsSSSServerLoginGetPerSecond;

	private static PCID _AsSSSServerLoginSetPerSecond;

	private static PCID _AsSSSAppLoginCreateTimeAvg;

	private static PCID _AsSSSAppLoginCreateTimeAvgBase;

	private static PCID _AsSSSAppLoginDeleteTimeAvg;

	private static PCID _AsSSSAppLoginDeleteTimeAvgBase;

	private static PCID _AsSSSAppLoginGetTimeAvg;

	private static PCID _AsSSSAppLoginGetTimeAvgBase;

	private static PCID _AsSSSAppLoginSetTimeAvg;

	private static PCID _AsSSSAppLoginSetTimeAvgBase;

	private static PCID _AsSSSServerLoginCreateTimeAvg;

	private static PCID _AsSSSServerLoginCreateTimeAvgBase;

	private static PCID _AsSSSServerLoginDeleteTimeAvg;

	private static PCID _AsSSSServerLoginDeleteTimeAvgBase;

	private static PCID _AsSSSServerLoginGetTimeAvg;

	private static PCID _AsSSSServerLoginGetTimeAvgBase;

	private static PCID _AsSSSServerLoginSetTimeAvg;

	private static PCID _AsSSSServerLoginSetTimeAvgBase;

	private static PCID _AsSSSPlaceHolder1;

	private static PCID _AsSSSPlaceHolder2;

	private static PCID _AsSSSPlaceHolder3;

	private static PCID _AsSSSPlaceHolder4;

	private static PCID _AsSSSPlaceHolder5;

	private static PCID _AsSSSPlaceHolder6;

	private static PCID _AsSSSPlaceHolder7;

	private static PCID _AsSSSPlaceHolder8;

	private static PCID _AsSSSPlaceHolder9;

	private static PCID _AsSSSPlaceHolder10;

	private static PCID _AsTemplateManagerSPAppExtractionDurationBase;

	private static PCID _AsTemplateManagerSPAppExtractionDuration;

	private static PCID _AsTemplateManagerSPAppInstallationDurationBase;

	private static PCID _AsTemplateManagerSPAppInstallationDuration;

	private static PCID _AsTemplateManagerPlaceHolder1;

	private static PCID _AsTemplateManagerPlaceHolder2;

	private static PCID _AsTemplateManagerPlaceHolder3;

	private static PCID _AsTemplateManagerPlaceHolder4;

	private static PCID _AsTemplateManagerPlaceHolder5;

	private static PCID _AsTemplateManagerPlaceHolder6;

	private static PCID _AsTemplateManagerPlaceHolder7;

	private static PCID _AsTemplateManagerPlaceHolder8;

	private static PCID _AsTemplateManagerPlaceHolder9;

	private static PCID _AsTemplateManagerPlaceHolder10;

	private static PCID _As14DalActiveInsertRequests;

	private static PCID _As14DalActiveGetDataRequests;

	private static PCID _As14DalActiveDeleteRequests;

	private static PCID _As14DalActiveUpdateRequests;

	private static PCID _As14DalInsertsPerSecond;

	private static PCID _As14DalFailedInsertsPerSecond;

	private static PCID _As14DalDeletesPerSecond;

	private static PCID _As14DalUpdatesPerSecond;

	private static PCID _As14DalFailedDeletesPerSecond;

	private static PCID _As14DalGetDataPerSecond;

	private static PCID _As14DalGetDataAverageDuration;

	private static PCID _As14DalGetDataAverageDurationBase;

	private static PCID _As14DalGetDataQueryFailuresPerSecond;

	private static PCID _As14DalGetDataChunksPerSecond;

	private static PCID _As14DalGetDataChunksAverageDuration;

	private static PCID _As14DalGetDataChunksAverageDurationBase;

	private static PCID _As14DalInvalidListRequestsPerSecond;

	private static PCID _As14DalUpdateConflictsPerSecond;

	private static PCID _As14DalUpdateAverageDuration;

	private static PCID _As14DalUpdateAverageDurationBase;

	private static PCID _As14DalInsertAverageDuration;

	private static PCID _As14DalInsertAverageDurationBase;

	private static PCID _As14DalDeleteAverageDuration;

	private static PCID _As14DalDeleteAverageDurationBase;

	private static PCID _As14DscSelectRequestsPerSecond;

	private static PCID _As14DscUpdateRequestsPerSecond;

	private static PCID _As14DscInsertRequestsPerSecond;

	private static PCID _As14DscDeleteRequestsPerSecond;

	private static PCID _As14DscSelectProcessingTimeAvg;

	private static PCID _As14DscSelectProcessingTimeAvgBase;

	private static PCID _As14DscUpdateProcessingTimeAvg;

	private static PCID _As14DscUpdateProcessingTimeAvgBase;

	private static PCID _As14DscInsertProcessingTimeAvg;

	private static PCID _As14DscInsertProcessingTimeAvgBase;

	private static PCID _As14DscDeleteProcessingTimeAvg;

	private static PCID _As14DscDeleteProcessingTimeAvgBase;

	private static PCID _As14DscSelectFailuresPerSecond;

	private static PCID _As14DscUpdateFailuresPerSecond;

	private static PCID _As14DscInsertFailuresPerSecond;

	private static PCID _As14DscDeleteFailuresPerSecond;

	private static PCID _As14ObjCompilationsTotal;

	private static PCID _As14ObjCompilationsFailedTotal;

	private static PCID _As14ObjCompilationsPerSecond;

	private static PCID _As14ObjCompilationsFailedPerSecond;

	private static PCID _As14ObjCompilationAverageDuration;

	private static PCID _As14ObjCompilationAverageDurationBase;

	private static PCID _As14ObjUpdatesTotal;

	private static PCID _As14ObjServerUpdatesTotal;

	private static PCID _As14ObjUpdatesFailedTotal;

	private static PCID _As14ObjUpdatesPerSecond;

	private static PCID _As14ObjServerUpdatesPerSecond;

	private static PCID _As14ObjUpdatesFailedPerSecond;

	private static PCID _As14ObjInsertsTotal;

	private static PCID _As14ObjInsertsFailedTotal;

	private static PCID _As14ObjInsertsPerSecond;

	private static PCID _As14ObjInsertsFailedPerSecond;

	private static PCID _As14ObjDeletesTotal;

	private static PCID _As14ObjDeletesPerSecond;

	private static PCID _As14QpActiveGetDataRequests;

	private static PCID _As14QpActiveGetMetaDataRequests;

	private static PCID _As14QpActiveInsertRequests;

	private static PCID _As14QpActiveDeleteRequests;

	private static PCID _As14QpActiveUpdateRequests;

	private static PCID _As14QpGetDataPerSecond;

	private static PCID _As14QpGetMetaDataPerSecond;

	private static PCID _As14QpCompilationsPerSecond;

	private static PCID _As14QpCompilationAverageDuration;

	private static PCID _As14QpCompilationAverageDurationBase;

	private static PCID _As14QpStorageReadsPerSecond;

	private static PCID _As14QpStorageWritesPerSecond;

	private static PCID _As14QpStorageReadDuration;

	private static PCID _As14QpStorageReadDurationBase;

	private static PCID _As14QpStorageWriteDuration;

	private static PCID _As14QpStorageWriteDurationBase;

	private static PCID _As14QpExecAverageDuration;

	private static PCID _As14QpExecAverageDurationBase;

	private static PCID _As14QpMetaDataCacheHitsRatio;

	private static PCID _As14QpMetaDataCacheHitsRatioBase;

	private static PCID _As14QpMetaDataCacheHitsPerSecond;

	private static PCID _As14QpMetaDataCacheMissRatio;

	private static PCID _As14QpMetaDataCacheMissRatioBase;

	private static PCID _As14QpMetaDataCacheMissesPerSecond;

	private static PCID _As14DfwpRequestsPerSecond;

	private static PCID _As14DfwpRequestProcessingTimeAvg;

	private static PCID _As14DfwpRequestProcessingTimeAvgBase;

	private static PCID _As14FrmOpRequestProcessingTimeAvg;

	private static PCID _As14FrmOpRequestProcessingTimeAvgBase;

	private static PCID _As14FrmOpGetDataTimeAvg;

	private static PCID _As14FrmOpGetDataTimeAvgBase;

	private static PCID _As14FrmOpInsertRecordTimeAvg;

	private static PCID _As14FrmOpInsertRecordTimeAvgBase;

	private static PCID _As14FrmOpUpdateRecordTimeAvg;

	private static PCID _As14FrmOpUpdateRecordTimeAvgBase;

	private static PCID _As14FrmOpDeleteRecordTimeAvg;

	private static PCID _As14FrmOpDeleteRecordTimeAvgBase;

	private static PCID _As14MacrosRunning;

	private static PCID _As14MacrosFailingPerSecond;

	private static PCID _As14MacroTotalTimeAvg;

	private static PCID _As14MacroTotalTimeAvgBase;

	private static PCID _As14MacroExecutionTimeAvg;

	private static PCID _As14MacroExecutionTimeAvgBase;

	private static PCID _As14AdsOpenSessionTimeAvg;

	private static PCID _As14AdsOpenSessionTimeAvgBase;

	private static PCID _As14AdsOpenResultSetTimeAvg;

	private static PCID _As14AdsOpenResultSetTimeAvgBase;

	private static PCID _As14AdsGetCacheDataTimeAvg;

	private static PCID _As14AdsGetCacheDataTimeAvgBase;

	private static PCID _As14AdsActiveRequests;

	private static PCID _As14AdsActiveSessions;

	private static PCID _As14AdsRequestTimeAvg;

	private static PCID _As14AdsRequestTimeAvgBase;

	private static PCID _As14AdsSessionTimeAvg;

	private static PCID _As14AdsSessionTimeAvgBase;

	private static PCID _As14AdsNumberOfRowsAvg;

	private static PCID _As14AdsNumberOfRowsAvgBase;

	private static PCID _As14AdsNumberOfColumnsAvg;

	private static PCID _As14AdsNumberOfColumnsAvgBase;

	private static PCID _CmsInstanceCacheHit_Rate;

	private static PCID _CmsInstanceCacheHit_Count;

	private static PCID _CmsInstanceCacheMiss_Rate;

	private static PCID _CmsInstanceCacheMiss_Count;

	private static PCID _CmsInstanceCacheHit_Ratio;

	private static PCID _CmsInstanceCacheHitRatio_RawBase;

	private static PCID _CmsInstanceCache_Count;

	private static PCID _CmsInstanceCacheTotalAdds_Count;

	private static PCID _CmsInstanceCacheTotalCompacts_Count;

	private static PCID _CmsInstanceCacheTotalFlushes_Count;

	private static PCID _CmsInstanceCacheFlush_Rate;

	private static PCID _CmsInstanceCacheTotalDiscards_Count;

	private static PCID _CmsInstanceBlobCacheTotalCompacts_Count;

	private static PCID _CmsInstanceBlobCacheTotalDiskSize_Count;

	private static PCID _CmsInstanceBlobCacheTotalDiscards_Count;

	private static PCID _CmsInstanceBlobCacheFillRatio;

	private static PCID _CmsInstanceBlobCacheFillRatio_RawBase;

	private static PCID _CmsInstanceBlobCacheTotalFlushes_Count;

	private static PCID _CmsInstanceBlobCacheFlush_Rate;

	private static PCID _CmsInstanceBlobCacheHit_Rate;

	private static PCID _CmsInstanceBlobCacheHit_Count;

	private static PCID _CmsInstanceBlobCacheMiss_Rate;

	private static PCID _CmsInstanceBlobCacheMiss_Count;

	private static PCID _CmsInstanceBlobCacheHit_Ratio;

	private static PCID _CmsInstanceBlobCacheHitRatio_RawBase;

	private static PCID _CmsInstanceBlobCacheTotalAdds_Count;

	private static PCID _CmsInstanceBlobCacheTotalIndexWrites_Count;

	private static PCID _CmsInstanceBlobCache_Count;

	private static PCID _CmsInstanceInProgressBlobCache_Count;

	private static PCID _CmsInstanceBlobCacheOldCacheFolders_Count;

	private static PCID _CmsInstanceBlobCacheAvgJSCSSRequestTime_AverageTimer;

	private static PCID _CmsInstanceBlobCacheCurrentRequests_RawCount;

	private static PCID _CmsInstanceBlobCacheAvgJSCSSRequestTime_AverageBase;

	private static PCID _CmsMigrationRequest_Count;

	private static PCID _CmsMigrationRequest_Rate;

	private static PCID _DlcRecordsExpired_Total;

	private static PCID _DlcRecordsExpiredRate_RawFraction;

	private static PCID _DlcRecordsExpiredRate_RawFractionBase;

	private static PCID _DlcHoldsProcessed_Total;

	private static PCID _DlcSearchandProcessed_Total;

	private static PCID _DlcRecordsProcessed_Total;

	private static PCID _DlcRecordsProcessed_RawFraction;

	private static PCID _DlcRecordsProcessed_RawFractionBase;

	private static PCID _DlcSearchandProcessedRate_RawFraction;

	private static PCID _DlcSearchandProcessedRate_RawFractionBase;

	private static PCID _TotalProcessingTimePerSyncRequest;

	private static PCID _TotalProcessingTimePerSyncRequestBase;

	private static PCID _ExecutionDelayTimePerSyncRequest;

	private static PCID _ExecutionDelayTimePerSyncRequestBase;

	private static PCID _InitializationTimePerSyncRequest;

	private static PCID _InitializationTimePerSyncRequestBase;

	private static PCID _TenantInfoProcessingTimePerSyncRequest;

	private static PCID _TenantInfoProcessingTimePerSyncRequestBase;

	private static PCID _PersistentQueueProcessingTimePerSyncRequest;

	private static PCID _PersistentQueueProcessingTimePerSyncRequestBase;

	private static PCID _ProcessedSyncRequestNumberPerSecond;

	private static PCID _ProcessedSyncRequestNumber;

	private static PCID _SuccessfulSyncRequestNumberPerSecond;

	private static PCID _SuccessfulSyncRequestNumber;

	private static PCID _PolicySyncWsCallTransientErrorNumberPerSecond;

	private static PCID _PolicySyncWsCallTransientErrorNumber;

	private static PCID _PolicySyncCrudMgrTransientErrorNumberPerSecond;

	private static PCID _PolicySyncCrudMgrTransientErrorNumber;

	private static PCID _PolicySyncWsCallPermanentErrorNumberPerSecond;

	private static PCID _PolicySyncWsCallPermanentErrorNumber;

	private static PCID _PolicySyncCrudMgrPermanentErrorNumberPerSecond;

	private static PCID _PolicySyncCrudMgrPermanentErrorNumber;

	private static PCID _StatusUpdatePermanentErrorNumberPerSecond;

	private static PCID _StatusUpdatePermanentErrorNumber;

	private static PCID _SyncRequestRetryNumberPerSecond;

	private static PCID _SyncRequestRetryNumber;

	private static PCID _WsCallNumberPerSyncRequest;

	private static PCID _WsCallNumberPerSyncRequestBase;

	private static PCID _TenantNumberPerSyncRequest;

	private static PCID _TenantNumberPerSyncRequestBase;

	private static PCID _ObjectNumberPerSyncRequest;

	private static PCID _ObjectNumberPerSyncRequestBase;

	private static PCID _WsCallTimeForPolicyPerSyncRequest;

	private static PCID _WsCallTimeForPolicyPerSyncRequestBase;

	private static PCID _WsCallTimeForRulePerSyncRequest;

	private static PCID _WsCallTimeForRulePerSyncRequestBase;

	private static PCID _WsCallTimeForBindingPerSyncRequest;

	private static PCID _WsCallTimeForBindingPerSyncRequestBase;

	private static PCID _WsCallTimeForAssociationPerSyncRequest;

	private static PCID _WsCallTimeForAssociationPerSyncRequestBase;

	private static PCID _CrudMgrTimeForPolicyPerSyncRequest;

	private static PCID _CrudMgrTimeForPolicyPerSyncRequestBase;

	private static PCID _CrudMgrTimeForRulePerSyncRequest;

	private static PCID _CrudMgrTimeForRulePerSyncRequestBase;

	private static PCID _CrudMgrTimeForBindingPerSyncRequest;

	private static PCID _CrudMgrTimeForBindingPerSyncRequestBase;

	private static PCID _CrudMgrTimeForAssociationPerSyncRequest;

	private static PCID _CrudMgrTimeForAssociationPerSyncRequestBase;

	private static PCID _DlcDarTasksQueued;

	private static PCID _DlcDarTasksTransientFailed;

	private static PCID _DlcDarTaskStateNone;

	private static PCID _DlcDarTaskStateReady;

	private static PCID _DlcDarTaskStateRunning;

	private static PCID _DlcDarTaskStateCompleted;

	private static PCID _DlcDarTaskStateFailed;

	private static PCID _DlcDarTaskStateCancelled;

	private static PCID _DlcDarAverageTaskDuration;

	private static PCID _DlcDarAverageTaskDurationBase;

	private static PCID _DlcDarAverageQueueDurationBase;

	private static PCID _DlcDarAverageQueueTaskDuration;

	private static PCID _DlcDarAverageTaskExecutionDurationBase;

	private static PCID _DlcDarAverageTaskExecutionDuration;

	private static PCID _DlcDarAverageTaskActualExecutionDurationBase;

	private static PCID _DlcDarAverageTaskActualExecutionDuration;

	private static PCID _DlpPeriodicTaskInternalExecutionNumber;

	private static PCID _DlpPeriodicTaskInternalErrorNumber;

	private static PCID _DlpSyncUpdateTaskInternalExecutionNumber;

	private static PCID _DlpSyncUpdateTaskInternalErrorNumber;

	private static PCID _DlpProcessedItemNumber;

	private static PCID _DlpProcessedItemSuccessNumber;

	private static PCID _DlpProcessedItemErrorNumber;

	private static PCID _DlpSkippedItemNumber;

	private static PCID _DlpActionApplicationNumber;

	private static PCID _DlpActionUndoneNumber;

	private static PCID _DlpActionApplicationNumberPerSecond;

	private static PCID _DlpActionUndoneNumberPerSecond;

	private static PCID _DlpPeriodicInternalProcessingTimePerTask;

	private static PCID _DlpPeriodicInternalProcessingTimePerTaskBase;

	private static PCID _DlpSyncUpdateInternalProcessingTimePerTask;

	private static PCID _DlpSyncUpdateInternalProcessingTimePerTaskBase;

	private static PCID _DlpProcessingTimePerItem;

	private static PCID _DlpProcessingTimePerItemBase;

	private static PCID _DlpPeriodicTaskInternalSuccessRate;

	private static PCID _DlpPeriodicTaskInternalSuccessRateBase;

	private static PCID _DlpSyncUpdateTaskInternalSuccessRate;

	private static PCID _DlpSyncUpdateTaskInternalSuccessRateBase;

	private static PCID _DlpPolicyApplicationLatency;

	private static PCID _DlpPolicyApplicationLatencyBase;

	private static PCID _DlpPeriodicTaskProcessedPolicyNumber;

	private static PCID _DlpPeriodicTaskProcessedRuleNumber;

	private static PCID _DlpPeriodicTaskLoadedPolicyNumber;

	private static PCID _DlpPeriodicTaskLoadedRuleNumber;

	private static PCID _TaskGeneratorInternalExecutionNumber;

	private static PCID _TaskGeneratorInternalErrorNumber;

	private static PCID _TaskGeneratorInternalProcessingTimePerTask;

	private static PCID _TaskGeneratorInternalProcessingTimePerTaskBase;

	private static PCID _TaskGeneratorInternalSuccessRate;

	private static PCID _TaskGeneratorInternalSuccessRateBase;

	private static PCID _FileSyncAttemptedSyncCallsPerSecond;

	private static PCID _FileSyncCompletedSyncCallsPerSecond;

	private static PCID _FileSyncDataPersistingCallLatencyInTicks;

	private static PCID _FileSyncDataPersistingCallLatencyInTicksBase;

	private static PCID _FileSyncDataPersistingCallsAttempted;

	private static PCID _FileSyncDataPersistingCallsFailed;

	private static PCID _FileSyncDataPersistingCallsSucceeded;

	private static PCID _FileSyncSyncErrorsPerSecond;

	private static PCID _FileSyncWebServiceCallLatencyinTicks;

	private static PCID _FileSyncWebServiceCallLatencyinTicksBase;

	private static PCID _FileSyncWebServiceSyncCallsAttempted;

	private static PCID _FileSyncWebServiceSyncCallsFailed;

	private static PCID _FileSyncWebServiceSyncCallsSucceeded;

	private static PCID _ActiveSessions;

	private static PCID _AvgSessionTime;

	private static PCID _CreateRequestsPerSec;

	private static PCID _UpdateRequestsPerSec;

	private static PCID _DeleteRequestsPerSec;

	private static PCID _ReadRequestsPerSec;

	private static PCID _AvgCreateRequestDuration;

	private static PCID _AvgUpdateRequestDuration;

	private static PCID _AvgDeleteRequestDuration;

	private static PCID _AvgReadRequestDuration;

	private static PCID _TotalCreateRequestsFailed;

	private static PCID _TotalUpdateRequestsFailed;

	private static PCID _TotalDeleteRequestsFailed;

	private static PCID _TotalReadRequestsFailed;

	private static PCID _CreateRequestsFailedPerSec;

	private static PCID _UpdateRequestsFailedPerSec;

	private static PCID _DeleteRequestsFailedPerSec;

	private static PCID _ReadRequestsFailedPerSec;

	private static PCID _ApplicationRequestsPerSec;

	private static PCID _AvgApplicationRequestDuration;

	private static PCID _TotalApplicationRequestsFailed;

	private static PCID _ApplicationRequestsFailedPerSec;

	private static PCID _AvgUserCacheRefreshDuration;

	private static PCID _UserCacheActiveRefreshes;

	private static PCID _UserCacheRefreshesPerSec;

	private static PCID _UserCacheRefreshesFailedPerSec;

	private static PCID _TotalUserCacheRefreshes;

	private static PCID _TotalUserCacheRefreshesFailed;

	private static PCID _AvgUserCacheRefreshedSize;

	private static PCID _AvgUserCacheChanges;

	private static PCID _AvgUserCacheSizeOfChanges;

	private static PCID _SitesProvisionedPerSec;

	private static PCID _ActiveSitesProvisioned;

	private static PCID _SiteProvisionsFailed;

	private static PCID _AvgSiteProvisioningDuration;

	private static PCID _EntitiesCreatedPerSec;

	private static PCID _EntitiesUpdatedPerSec;

	private static PCID _EntitiesDeletedPerSec;

	private static PCID _EntitiesReadPerSec;

	private static PCID _AvgEntityCreateDuration;

	private static PCID _AvgEntityUpdateDuration;

	private static PCID _AvgEntityDeleteDuration;

	private static PCID _AvgEntityReadDuration;

	private static PCID _TotalEntitiesCreated;

	private static PCID _TotalEntitiesUpdated;

	private static PCID _TotalEntitiesDeleted;

	private static PCID _TotalEntitiesRead;

	private static PCID _EntityCreatesFailedPerSec;

	private static PCID _EntityUpdatesFailedPerSec;

	private static PCID _EntityDeletesFailedPerSec;

	private static PCID _EntityReadsFailedPerSec;

	private static PCID _TotalEntityCreatesFailed;

	private static PCID _TotalEntityUpdatesFailed;

	private static PCID _TotalEntityDeletesFailed;

	private static PCID _TotalEntityReadsFailed;

	private static PCID _EduAlertFiringsPerSec;

	private static PCID _EduAlertFailuresPerSec;

	private static PCID _AverageExchangeWriteDuration;

	private static PCID _ExchangeConnectionsPerSec;

	private static PCID _TotalExchangeWrites;

	private static PCID _TotalExchangeFailures;

	private static PCID _AveQueueWaitTimeDuration;

	private static PCID _AvgEntitiesToCopy;

	private static PCID _AvgCopyOperationDuration;

	private static PCID _TotalCopyOperations;

	private static PCID _TotalCopyFailures;

	private static PCID _TotalFailuresToQueueCopyWorkItem;

	private static PCID _TotalCopyEntityOperationTimeouts;

	private static PCID _TotalCopyCourseOperationTimeouts;

	private static PCID _IpfsInstanceJobAverageDuration;

	private static PCID _IpfsInstanceJobAverageDurationBase;

	private static PCID _IpfsInstanceJobStartedRate;

	private static PCID _IpfsInstanceJobFinishedRate;

	private static PCID _IpfsInstanceSessionAverageDuration;

	private static PCID _IpfsInstanceSessionAverageDurationBase;

	private static PCID _IpfsInstanceSessionStartedRate;

	private static PCID _IpfsInstanceSessionFinishedRate;

	private static PCID _IpfsInstanceSubmitAverageDuration;

	private static PCID _IpfsInstanceSubmitAverageDurationBase;

	private static PCID _IpfsInstanceSubmitStartedRate;

	private static PCID _IpfsInstanceSubmitFinishedRate;

	private static PCID _IpfsInstanceSubmitFailureRate;

	private static PCID _IpfsInstanceQueryAverageDuration;

	private static PCID _IpfsInstanceQueryAverageDurationBase;

	private static PCID _IpfsInstanceQueryStartedRate;

	private static PCID _IpfsInstanceQueryFinishedRate;

	private static PCID _IpfsInstanceQueryFailureRate;

	private static PCID _IpfsInstanceCache_Count;

	private static PCID _IpfsInstanceLiveSolutionObjects;

	private static PCID _IpfsInstanceLiveDocumentObjects;

	private static PCID _IpfsInstanceAssembliesInMemory;

	private static PCID _PpsElementTotalReads;

	private static PCID _PpsElementReadsSec;

	private static PCID _PpsElementCacheHit;

	private static PCID _PpsElementCacheHitBase;

	private static PCID _PpsMetaDataTotalQueries;

	private static PCID _PpsMetaDataQueriesSec;

	private static PCID _PpsMetaDataLastLatency;

	private static PCID _PpsMetaDataAverageLatency;

	private static PCID _PpsMetaDataAverageLatencyBase;

	private static PCID _PpsMetaDataCacheHit;

	private static PCID _PpsMetaDataCacheHitBase;

	private static PCID _PpsViewTotalReads;

	private static PCID _PpsViewReadsSec;

	private static PCID _PpsViewCacheHit;

	private static PCID _PpsViewCacheHitBase;

	private static PCID _PpsViewLastLatency;

	private static PCID _PpsViewAverageLatency;

	private static PCID _PpsViewAverageLatencyBase;

	private static PCID _PpsParameterTotalQueries;

	private static PCID _PpsParameterQueriesSec;

	private static PCID _PpsParameterLastLatency;

	private static PCID _PpsParameterAverageLatency;

	private static PCID _PpsParameterAverageLatencyBase;

	private static PCID _PpsParameterCacheHit;

	private static PCID _PpsParameterCacheHitBase;

	private static PCID _PpsApplicationProxyCacheHit;

	private static PCID _PpsApplicationProxyCacheHitBase;

	private static PCID _PpsApplicationCacheHit;

	private static PCID _PpsApplicationCacheHitBase;

	private static PCID _TransSrvTimerJobDuration;

	private static PCID _TransSrvTimerJobDurationBase;

	private static PCID _TransSrvOmJobStart;

	private static PCID _TransSrvOmJobStartBase;

	private static PCID _OneSiteProvisioning_ProvisionRate;

	private static PCID _OneSiteProvisioning_SuccessfulProvisionCalls;

	private static PCID _OneSiteProvisioning_FailedProvisionCalls;

	private static PCID _ExpressSiteProvisioning_ProvisionRate;

	private static PCID _ExpressSiteProvisioning_SuccessfulProvisionCalls;

	private static PCID _ExpressSiteProvisioning_FailedProvisionCalls;

	private static PCID _SiteDesignerActivation_ActivationRate;

	private static PCID _SiteDesignerActivation_SuccessfulCalls;

	private static PCID _SiteDesignerActivation_FailedCalls;

	private static PCID _CredentialsRetrievedPerSecond;

	private static PCID _CredentialsSetPerSecond;

	private static PCID _TicketsIssuedPerSecond;

	private static PCID _TicketsRedeemedPerSecond;

	private static PCID _VsrvVGSDataRefreshTime;

	private static PCID _VsrvVGSDataRefreshTimeBase;

	private static PCID _VsrvVGSDataBindingTime;

	private static PCID _VsrvVGSDataBindingTimeBase;

	private static PCID _VsrvVGSRasterizationTime;

	private static PCID _VsrvVGSRasterizationTimeBase;

	private static PCID _VsrvVGSFileRetrievalAndParsingTime;

	private static PCID _VsrvVGSFileRetrievalAndParsingTimeBase;

	private static PCID _VsrvVGSRequestProcessingTime;

	private static PCID _VsrvVGSRequestProcessingTimeBase;

	private static PCID _VsrvVGSTextDataBindingTime;

	private static PCID _VsrvVGSTextDataBindingTimeBase;

	private static PCID _VsrvVGSRequestsReceivedPerSecond;

	private static PCID _VsrvVGSShapeBuildingTime;

	private static PCID _VsrvVGSShapeBuildingTimeBase;

	private static PCID _VsrvVGSFileRetrievalTime;

	private static PCID _VsrvVGSFileRetrievalTimeBase;

	private static PCID _VsrvVGSFileParsingTime;

	private static PCID _VsrvVGSFileParsingTimeBase;

	private static PCID _VsrvVGSDataRecalcTime;

	private static PCID _VsrvVGSDataRecalcTimeBase;

	private static PCID _VsrvVGSFormulaParsingTime;

	private static PCID _VsrvVGSFormulaParsingTimeBase;

	private static PCID _VsrvVWARequestsReceivedPerSecond;

	private static PCID _VsrvVWARequestProcessingTime;

	private static PCID _VsrvVWARequestProcessingTimeBase;

	private static PCID _VsrvVWARequestsWithErrorsPerSecond;

	private static PCID _VsrvVWAStaticContentInitialSendTime;

	private static PCID _VsrvVWAStaticContentInitialSendTimeBase;

	private static PCID _WdSrvTimerJobDuration;

	private static PCID _WdSrvTimerJobDurationBase;

	private static PCID _WdSrvOmJobStart;

	private static PCID _WdSrvOmJobStartBase;

	private static PCID _EsEcsActiveSessions;

	private static PCID _EsEcsAverageSessionTime;

	private static PCID _EsEcsAverageSessionTimeBase;

	private static PCID _EsEcsSessionsPerSecond;

	private static PCID _EsEcsActiveRequests;

	private static PCID _EsEcsAverageRequestTime;

	private static PCID _EsEcsAverageRequestTimeBase;

	private static PCID _EsEcsRequestsPerSecond;

	private static PCID _EsEcsEditRequestsPerSecond;

	private static PCID _EsEcsRequestsWithErrorsPerSecond;

	private static PCID _EsEcsCurrentSizeOfMemoryCache;

	private static PCID _EsEcsCurrentSizeOfWorkbookCache;

	private static PCID _EsEcsRenderedChartsRequestsPerSecond;

	private static PCID _EsEcsCachedChartsRequestsPerSecond;

	private static PCID _EsEcsCurrentHealth;

	private static PCID _EsEcsActiveEditSessions;

	private static PCID _EsProxyRequestsPerSecond;

	private static PCID _EsProxyActiveRequests;

	private static PCID _EsProxyAverageRequestTime;

	private static PCID _EsProxyAverageRequestTimeBase;

	private static PCID _EsWfePendingRESTRequests;

	private static PCID _EsWfeActiveRESTSessions;

	private static PCID _EsWfeAverageRESTSessionDuration;

	private static PCID _EsWfeAverageRESTSessionDurationBase;

	private static PCID _EsEwrAverageRequestTime;

	private static PCID _EsEwrAverageRequestTimeBase;

	private static PCID _EsEwrChartImageRequestsPerSecond;

	private static PCID _EsEwrChartImageAverageRequestTime;

	private static PCID _EsEwrChartImageAverageRequestTimeBase;

	private static PCID _EsEwrAverageGridContentRequestTime;

	private static PCID _EsEwrAverageGridContentRequestTimeBase;

	private static PCID _EsEwrAverageDeserializeTime;

	private static PCID _EsEwrAverageDeserializeTimeBase;

	private static PCID _EsEwrAJAXRequestsPerSecond;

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

	public static PCID SspJobExecuteRate
	{
		get
		{
			if (_SspJobExecuteRate == null)
			{
				_SspJobExecuteRate = new PCID(551461003u);
			}
			return _SspJobExecuteRate;
		}
	}

	public static PCID WssSynchChangeProcessRate
	{
		get
		{
			if (_WssSynchChangeProcessRate == null)
			{
				_WssSynchChangeProcessRate = new PCID(493333460u);
			}
			return _WssSynchChangeProcessRate;
		}
	}

	public static PCID WssSynchContentDBProcessRate
	{
		get
		{
			if (_WssSynchContentDBProcessRate == null)
			{
				_WssSynchContentDBProcessRate = new PCID(1928765341u);
			}
			return _WssSynchContentDBProcessRate;
		}
	}

	public static PCID WssSynchProfileCopyRate
	{
		get
		{
			if (_WssSynchProfileCopyRate == null)
			{
				_WssSynchProfileCopyRate = new PCID(796091180u);
			}
			return _WssSynchProfileCopyRate;
		}
	}

	public static PCID WssSynchSiteProcessRate
	{
		get
		{
			if (_WssSynchSiteProcessRate == null)
			{
				_WssSynchSiteProcessRate = new PCID(1452028910u);
			}
			return _WssSynchSiteProcessRate;
		}
	}

	public static PCID WssSynchColumnsCreated
	{
		get
		{
			if (_WssSynchColumnsCreated == null)
			{
				_WssSynchColumnsCreated = new PCID(388956831u);
			}
			return _WssSynchColumnsCreated;
		}
	}

	public static PCID SspPersonalThroughput
	{
		get
		{
			if (_SspPersonalThroughput == null)
			{
				_SspPersonalThroughput = new PCID(1821480495u);
			}
			return _SspPersonalThroughput;
		}
	}

	public static PCID SspPublicThroughput
	{
		get
		{
			if (_SspPublicThroughput == null)
			{
				_SspPublicThroughput = new PCID(1439113214u);
			}
			return _SspPublicThroughput;
		}
	}

	public static PCID CacheCount
	{
		get
		{
			if (_CacheCount == null)
			{
				_CacheCount = new PCID(742837138u);
			}
			return _CacheCount;
		}
	}

	public static PCID CacheHitRatio
	{
		get
		{
			if (_CacheHitRatio == null)
			{
				_CacheHitRatio = new PCID(2094420695u);
			}
			return _CacheHitRatio;
		}
	}

	public static PCID CacheHits
	{
		get
		{
			if (_CacheHits == null)
			{
				_CacheHits = new PCID(530100558u);
			}
			return _CacheHits;
		}
	}

	public static PCID CacheReads
	{
		get
		{
			if (_CacheReads == null)
			{
				_CacheReads = new PCID(1235080032u);
			}
			return _CacheReads;
		}
	}

	public static PCID AllocatedBytes
	{
		get
		{
			if (_AllocatedBytes == null)
			{
				_AllocatedBytes = new PCID(1836868738u);
			}
			return _AllocatedBytes;
		}
	}

	public static PCID UsedBytes
	{
		get
		{
			if (_UsedBytes == null)
			{
				_UsedBytes = new PCID(350107980u);
			}
			return _UsedBytes;
		}
	}

	public static PCID ObjectCount
	{
		get
		{
			if (_ObjectCount == null)
			{
				_ObjectCount = new PCID(141948708u);
			}
			return _ObjectCount;
		}
	}

	public static PCID LMTRepopulationCount_Total
	{
		get
		{
			if (_LMTRepopulationCount_Total == null)
			{
				_LMTRepopulationCount_Total = new PCID(564878900u);
			}
			return _LMTRepopulationCount_Total;
		}
	}

	public static PCID EntityRepopulationCount_Total
	{
		get
		{
			if (_EntityRepopulationCount_Total == null)
			{
				_EntityRepopulationCount_Total = new PCID(1830824822u);
			}
			return _EntityRepopulationCount_Total;
		}
	}

	public static PCID LMTCacheMiss_Ratio
	{
		get
		{
			if (_LMTCacheMiss_Ratio == null)
			{
				_LMTCacheMiss_Ratio = new PCID(364095789u);
			}
			return _LMTCacheMiss_Ratio;
		}
	}

	public static PCID LMTCacheMissRatio_RawBase
	{
		get
		{
			if (_LMTCacheMissRatio_RawBase == null)
			{
				_LMTCacheMissRatio_RawBase = new PCID(1964084694u);
			}
			return _LMTCacheMissRatio_RawBase;
		}
	}

	public static PCID CrossGeoCalls_Total
	{
		get
		{
			if (_CrossGeoCalls_Total == null)
			{
				_CrossGeoCalls_Total = new PCID(1658987851u);
			}
			return _CrossGeoCalls_Total;
		}
	}

	public static PCID CrossGeoErrors_Total
	{
		get
		{
			if (_CrossGeoErrors_Total == null)
			{
				_CrossGeoErrors_Total = new PCID(896195487u);
			}
			return _CrossGeoErrors_Total;
		}
	}

	public static PCID InProgressCreations
	{
		get
		{
			if (_InProgressCreations == null)
			{
				_InProgressCreations = new PCID(439992386u);
			}
			return _InProgressCreations;
		}
	}

	public static PCID Queue1WaitTime
	{
		get
		{
			if (_Queue1WaitTime == null)
			{
				_Queue1WaitTime = new PCID(84558467u);
			}
			return _Queue1WaitTime;
		}
	}

	public static PCID Queue1WaitTimeBase
	{
		get
		{
			if (_Queue1WaitTimeBase == null)
			{
				_Queue1WaitTimeBase = new PCID(170039380u);
			}
			return _Queue1WaitTimeBase;
		}
	}

	public static PCID Queue2WaitTime
	{
		get
		{
			if (_Queue2WaitTime == null)
			{
				_Queue2WaitTime = new PCID(1051538909u);
			}
			return _Queue2WaitTime;
		}
	}

	public static PCID Queue2WaitTimeBase
	{
		get
		{
			if (_Queue2WaitTimeBase == null)
			{
				_Queue2WaitTimeBase = new PCID(768077698u);
			}
			return _Queue2WaitTimeBase;
		}
	}

	public static PCID NonInteractiveQueueWaitTime
	{
		get
		{
			if (_NonInteractiveQueueWaitTime == null)
			{
				_NonInteractiveQueueWaitTime = new PCID(976218754u);
			}
			return _NonInteractiveQueueWaitTime;
		}
	}

	public static PCID NonInteractiveQueueWaitTimeBase
	{
		get
		{
			if (_NonInteractiveQueueWaitTimeBase == null)
			{
				_NonInteractiveQueueWaitTimeBase = new PCID(949390978u);
			}
			return _NonInteractiveQueueWaitTimeBase;
		}
	}

	public static PCID MySiteRenameScenarioStart
	{
		get
		{
			if (_MySiteRenameScenarioStart == null)
			{
				_MySiteRenameScenarioStart = new PCID(1191144617u);
			}
			return _MySiteRenameScenarioStart;
		}
	}

	public static PCID MySiteRenameScenarioFail
	{
		get
		{
			if (_MySiteRenameScenarioFail == null)
			{
				_MySiteRenameScenarioFail = new PCID(1587721329u);
			}
			return _MySiteRenameScenarioFail;
		}
	}

	public static PCID MySiteRenameScenarioSuccess
	{
		get
		{
			if (_MySiteRenameScenarioSuccess == null)
			{
				_MySiteRenameScenarioSuccess = new PCID(1928241060u);
			}
			return _MySiteRenameScenarioSuccess;
		}
	}

	public static PCID PersonalSite_RedirectHitCount
	{
		get
		{
			if (_PersonalSite_RedirectHitCount == null)
			{
				_PersonalSite_RedirectHitCount = new PCID(459052790u);
			}
			return _PersonalSite_RedirectHitCount;
		}
	}

	public static PCID PersonalSite_RedirectSuccessCount
	{
		get
		{
			if (_PersonalSite_RedirectSuccessCount == null)
			{
				_PersonalSite_RedirectSuccessCount = new PCID(2089269423u);
			}
			return _PersonalSite_RedirectSuccessCount;
		}
	}

	public static PCID PersonalSite_RedirectFailureCount
	{
		get
		{
			if (_PersonalSite_RedirectFailureCount == null)
			{
				_PersonalSite_RedirectFailureCount = new PCID(117718227u);
			}
			return _PersonalSite_RedirectFailureCount;
		}
	}

	public static PCID MySiteGetUserProfile
	{
		get
		{
			if (_MySiteGetUserProfile == null)
			{
				_MySiteGetUserProfile = new PCID(28107539u);
			}
			return _MySiteGetUserProfile;
		}
	}

	public static PCID MySiteProcessWorkItemCore
	{
		get
		{
			if (_MySiteProcessWorkItemCore == null)
			{
				_MySiteProcessWorkItemCore = new PCID(1101975354u);
			}
			return _MySiteProcessWorkItemCore;
		}
	}

	public static PCID ProcessWorkItemSuccess
	{
		get
		{
			if (_ProcessWorkItemSuccess == null)
			{
				_ProcessWorkItemSuccess = new PCID(1773286352u);
			}
			return _ProcessWorkItemSuccess;
		}
	}

	public static PCID ProcessWorkItemFailure
	{
		get
		{
			if (_ProcessWorkItemFailure == null)
			{
				_ProcessWorkItemFailure = new PCID(2074593712u);
			}
			return _ProcessWorkItemFailure;
		}
	}

	public static PCID MySiteProcessWorkItemSuccess
	{
		get
		{
			if (_MySiteProcessWorkItemSuccess == null)
			{
				_MySiteProcessWorkItemSuccess = new PCID(1315627347u);
			}
			return _MySiteProcessWorkItemSuccess;
		}
	}

	public static PCID MySiteProcessWorkItemFailure
	{
		get
		{
			if (_MySiteProcessWorkItemFailure == null)
			{
				_MySiteProcessWorkItemFailure = new PCID(1551833901u);
			}
			return _MySiteProcessWorkItemFailure;
		}
	}

	public static PCID InProgressFeatureCount
	{
		get
		{
			if (_InProgressFeatureCount == null)
			{
				_InProgressFeatureCount = new PCID(1514861877u);
			}
			return _InProgressFeatureCount;
		}
	}

	public static PCID SingleFileUploadStart
	{
		get
		{
			if (_SingleFileUploadStart == null)
			{
				_SingleFileUploadStart = new PCID(1431526581u);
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
				_SingleFileUploadSuccess = new PCID(1123670792u);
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
				_MultipleFileUploadStart = new PCID(1181682192u);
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
				_MultipleFileUploadSuccess = new PCID(340378324u);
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
				_SPAppsIMFileUploadStart = new PCID(1109234604u);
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
				_SPAppsIMFileUploadSuccess = new PCID(1920092985u);
			}
			return _SPAppsIMFileUploadSuccess;
		}
	}

	public static PCID ManualWorkflowStartFailures
	{
		get
		{
			if (_ManualWorkflowStartFailures == null)
			{
				_ManualWorkflowStartFailures = new PCID(1310012809u);
			}
			return _ManualWorkflowStartFailures;
		}
	}

	public static PCID ManualWorkflowStartLatency
	{
		get
		{
			if (_ManualWorkflowStartLatency == null)
			{
				_ManualWorkflowStartLatency = new PCID(995886505u);
			}
			return _ManualWorkflowStartLatency;
		}
	}

	public static PCID TaxonomyGetSessionDataStart
	{
		get
		{
			if (_TaxonomyGetSessionDataStart == null)
			{
				_TaxonomyGetSessionDataStart = new PCID(1566769551u);
			}
			return _TaxonomyGetSessionDataStart;
		}
	}

	public static PCID TaxonomyGetSessionDataSuccess
	{
		get
		{
			if (_TaxonomyGetSessionDataSuccess == null)
			{
				_TaxonomyGetSessionDataSuccess = new PCID(530727821u);
			}
			return _TaxonomyGetSessionDataSuccess;
		}
	}

	public static PCID GroupSiteCollectionCreateStart
	{
		get
		{
			if (_GroupSiteCollectionCreateStart == null)
			{
				_GroupSiteCollectionCreateStart = new PCID(1987040665u);
			}
			return _GroupSiteCollectionCreateStart;
		}
	}

	public static PCID GroupSiteCollectionCreateSuccess
	{
		get
		{
			if (_GroupSiteCollectionCreateSuccess == null)
			{
				_GroupSiteCollectionCreateSuccess = new PCID(876490028u);
			}
			return _GroupSiteCollectionCreateSuccess;
		}
	}

	public static PCID VideoProcessingJobStarted
	{
		get
		{
			if (_VideoProcessingJobStarted == null)
			{
				_VideoProcessingJobStarted = new PCID(239354166u);
			}
			return _VideoProcessingJobStarted;
		}
	}

	public static PCID VideoProcessingJobSucceed
	{
		get
		{
			if (_VideoProcessingJobSucceed == null)
			{
				_VideoProcessingJobSucceed = new PCID(1603960597u);
			}
			return _VideoProcessingJobSucceed;
		}
	}

	public static PCID VideoProcessingJobCanceled
	{
		get
		{
			if (_VideoProcessingJobCanceled == null)
			{
				_VideoProcessingJobCanceled = new PCID(520887773u);
			}
			return _VideoProcessingJobCanceled;
		}
	}

	public static PCID SendEmailStart
	{
		get
		{
			if (_SendEmailStart == null)
			{
				_SendEmailStart = new PCID(1412704124u);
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
				_SendEmailSuccess = new PCID(959859051u);
			}
			return _SendEmailSuccess;
		}
	}

	public static PCID ModernGroupCommitStart
	{
		get
		{
			if (_ModernGroupCommitStart == null)
			{
				_ModernGroupCommitStart = new PCID(894996699u);
			}
			return _ModernGroupCommitStart;
		}
	}

	public static PCID ModernGroupCommitSuccess
	{
		get
		{
			if (_ModernGroupCommitSuccess == null)
			{
				_ModernGroupCommitSuccess = new PCID(1901461617u);
			}
			return _ModernGroupCommitSuccess;
		}
	}

	public static PCID ManualWorkflowStartSuccesses
	{
		get
		{
			if (_ManualWorkflowStartSuccesses == null)
			{
				_ManualWorkflowStartSuccesses = new PCID(307435743u);
			}
			return _ManualWorkflowStartSuccesses;
		}
	}

	public static PCID FailedDirectoryObjectCommit
	{
		get
		{
			if (_FailedDirectoryObjectCommit == null)
			{
				_FailedDirectoryObjectCommit = new PCID(860789126u);
			}
			return _FailedDirectoryObjectCommit;
		}
	}

	public static PCID FailedDirectoryObjectGet
	{
		get
		{
			if (_FailedDirectoryObjectGet == null)
			{
				_FailedDirectoryObjectGet = new PCID(570269696u);
			}
			return _FailedDirectoryObjectGet;
		}
	}

	public static PCID UserSiteCollectionCreateStart
	{
		get
		{
			if (_UserSiteCollectionCreateStart == null)
			{
				_UserSiteCollectionCreateStart = new PCID(1263935891u);
			}
			return _UserSiteCollectionCreateStart;
		}
	}

	public static PCID UserSiteCollectionCreateSuccess
	{
		get
		{
			if (_UserSiteCollectionCreateSuccess == null)
			{
				_UserSiteCollectionCreateSuccess = new PCID(1068977294u);
			}
			return _UserSiteCollectionCreateSuccess;
		}
	}

	public static PCID UserProfilesOWAWebService_TotalRequestCount
	{
		get
		{
			if (_UserProfilesOWAWebService_TotalRequestCount == null)
			{
				_UserProfilesOWAWebService_TotalRequestCount = new PCID(504656017u);
			}
			return _UserProfilesOWAWebService_TotalRequestCount;
		}
	}

	public static PCID UserProfilesOWAWebService_TotalFailureCount
	{
		get
		{
			if (_UserProfilesOWAWebService_TotalFailureCount == null)
			{
				_UserProfilesOWAWebService_TotalFailureCount = new PCID(978273932u);
			}
			return _UserProfilesOWAWebService_TotalFailureCount;
		}
	}

	public static PCID UserProfilesOWAWebService_OAuthFailureCount
	{
		get
		{
			if (_UserProfilesOWAWebService_OAuthFailureCount == null)
			{
				_UserProfilesOWAWebService_OAuthFailureCount = new PCID(959897460u);
			}
			return _UserProfilesOWAWebService_OAuthFailureCount;
		}
	}

	public static PCID UserProfilesOWAWebService_ExchangeFailureCount
	{
		get
		{
			if (_UserProfilesOWAWebService_ExchangeFailureCount == null)
			{
				_UserProfilesOWAWebService_ExchangeFailureCount = new PCID(822857723u);
			}
			return _UserProfilesOWAWebService_ExchangeFailureCount;
		}
	}

	public static PCID SynchronousRequestsCount
	{
		get
		{
			if (_SynchronousRequestsCount == null)
			{
				_SynchronousRequestsCount = new PCID(989076694u);
			}
			return _SynchronousRequestsCount;
		}
	}

	public static PCID SynchronousRequestsSuccessCount
	{
		get
		{
			if (_SynchronousRequestsSuccessCount == null)
			{
				_SynchronousRequestsSuccessCount = new PCID(1738653216u);
			}
			return _SynchronousRequestsSuccessCount;
		}
	}

	public static PCID SynchronousRequestsSuccessProcessingTime
	{
		get
		{
			if (_SynchronousRequestsSuccessProcessingTime == null)
			{
				_SynchronousRequestsSuccessProcessingTime = new PCID(600076118u);
			}
			return _SynchronousRequestsSuccessProcessingTime;
		}
	}

	public static PCID SynchronousRequestsFailureCount
	{
		get
		{
			if (_SynchronousRequestsFailureCount == null)
			{
				_SynchronousRequestsFailureCount = new PCID(472005214u);
			}
			return _SynchronousRequestsFailureCount;
		}
	}

	public static PCID ProfilesLoadedFromDatabase
	{
		get
		{
			if (_ProfilesLoadedFromDatabase == null)
			{
				_ProfilesLoadedFromDatabase = new PCID(2005429654u);
			}
			return _ProfilesLoadedFromDatabase;
		}
	}

	public static PCID AverageLoadTimeProfileFromDatabase
	{
		get
		{
			if (_AverageLoadTimeProfileFromDatabase == null)
			{
				_AverageLoadTimeProfileFromDatabase = new PCID(1452026913u);
			}
			return _AverageLoadTimeProfileFromDatabase;
		}
	}

	public static PCID BaseAverageLoadTimeProfileFromDatabase
	{
		get
		{
			if (_BaseAverageLoadTimeProfileFromDatabase == null)
			{
				_BaseAverageLoadTimeProfileFromDatabase = new PCID(1051313230u);
			}
			return _BaseAverageLoadTimeProfileFromDatabase;
		}
	}

	public static PCID ProfilesLoadedFromService
	{
		get
		{
			if (_ProfilesLoadedFromService == null)
			{
				_ProfilesLoadedFromService = new PCID(1262861596u);
			}
			return _ProfilesLoadedFromService;
		}
	}

	public static PCID AverageLoadTimeProfileFromService
	{
		get
		{
			if (_AverageLoadTimeProfileFromService == null)
			{
				_AverageLoadTimeProfileFromService = new PCID(1000031988u);
			}
			return _AverageLoadTimeProfileFromService;
		}
	}

	public static PCID BaseAverageLoadTimeProfileFromService
	{
		get
		{
			if (_BaseAverageLoadTimeProfileFromService == null)
			{
				_BaseAverageLoadTimeProfileFromService = new PCID(1744003928u);
			}
			return _BaseAverageLoadTimeProfileFromService;
		}
	}

	public static PCID ProfileCacheMiss
	{
		get
		{
			if (_ProfileCacheMiss == null)
			{
				_ProfileCacheMiss = new PCID(1449168613u);
			}
			return _ProfileCacheMiss;
		}
	}

	public static PCID AverageProfileCacheMissDuration
	{
		get
		{
			if (_AverageProfileCacheMissDuration == null)
			{
				_AverageProfileCacheMissDuration = new PCID(729413124u);
			}
			return _AverageProfileCacheMissDuration;
		}
	}

	public static PCID BaseAverageProfileCacheMissDuration
	{
		get
		{
			if (_BaseAverageProfileCacheMissDuration == null)
			{
				_BaseAverageProfileCacheMissDuration = new PCID(993700356u);
			}
			return _BaseAverageProfileCacheMissDuration;
		}
	}

	public static PCID FailedProfileLoads
	{
		get
		{
			if (_FailedProfileLoads == null)
			{
				_FailedProfileLoads = new PCID(1424707241u);
			}
			return _FailedProfileLoads;
		}
	}

	public static PCID ProfileUsersNotFound
	{
		get
		{
			if (_ProfileUsersNotFound == null)
			{
				_ProfileUsersNotFound = new PCID(2146436938u);
			}
			return _ProfileUsersNotFound;
		}
	}

	public static PCID FailedProfileDatabaseReadOnly
	{
		get
		{
			if (_FailedProfileDatabaseReadOnly == null)
			{
				_FailedProfileDatabaseReadOnly = new PCID(1249225668u);
			}
			return _FailedProfileDatabaseReadOnly;
		}
	}

	public static PCID ProfilesLoadedFromDatabaseByPropertyValue
	{
		get
		{
			if (_ProfilesLoadedFromDatabaseByPropertyValue == null)
			{
				_ProfilesLoadedFromDatabaseByPropertyValue = new PCID(705278702u);
			}
			return _ProfilesLoadedFromDatabaseByPropertyValue;
		}
	}

	public static PCID DirectoryQueueSize
	{
		get
		{
			if (_DirectoryQueueSize == null)
			{
				_DirectoryQueueSize = new PCID(410101677u);
			}
			return _DirectoryQueueSize;
		}
	}

	public static PCID BaseDirectoryAverageItemAge
	{
		get
		{
			if (_BaseDirectoryAverageItemAge == null)
			{
				_BaseDirectoryAverageItemAge = new PCID(1922956980u);
			}
			return _BaseDirectoryAverageItemAge;
		}
	}

	public static PCID DirectoryAverageItemAge
	{
		get
		{
			if (_DirectoryAverageItemAge == null)
			{
				_DirectoryAverageItemAge = new PCID(757161111u);
			}
			return _DirectoryAverageItemAge;
		}
	}

	public static PCID BaseDirectoryAverageItemProcessingDuration
	{
		get
		{
			if (_BaseDirectoryAverageItemProcessingDuration == null)
			{
				_BaseDirectoryAverageItemProcessingDuration = new PCID(1365282722u);
			}
			return _BaseDirectoryAverageItemProcessingDuration;
		}
	}

	public static PCID DirectoryAverageItemProcessingDuration
	{
		get
		{
			if (_DirectoryAverageItemProcessingDuration == null)
			{
				_DirectoryAverageItemProcessingDuration = new PCID(520046805u);
			}
			return _DirectoryAverageItemProcessingDuration;
		}
	}

	public static PCID FailedOperationsQueueSize
	{
		get
		{
			if (_FailedOperationsQueueSize == null)
			{
				_FailedOperationsQueueSize = new PCID(466643630u);
			}
			return _FailedOperationsQueueSize;
		}
	}

	public static PCID TotalRequests
	{
		get
		{
			if (_TotalRequests == null)
			{
				_TotalRequests = new PCID(1126664002u);
			}
			return _TotalRequests;
		}
	}

	public static PCID RequestsPerSec
	{
		get
		{
			if (_RequestsPerSec == null)
			{
				_RequestsPerSec = new PCID(1656363611u);
			}
			return _RequestsPerSec;
		}
	}

	public static PCID FailedRequestsPerSec
	{
		get
		{
			if (_FailedRequestsPerSec == null)
			{
				_FailedRequestsPerSec = new PCID(1761736903u);
			}
			return _FailedRequestsPerSec;
		}
	}

	public static PCID UnexpectedFailedRequestsPerSec
	{
		get
		{
			if (_UnexpectedFailedRequestsPerSec == null)
			{
				_UnexpectedFailedRequestsPerSec = new PCID(1508393269u);
			}
			return _UnexpectedFailedRequestsPerSec;
		}
	}

	public static PCID TotalSuccesses
	{
		get
		{
			if (_TotalSuccesses == null)
			{
				_TotalSuccesses = new PCID(108732806u);
			}
			return _TotalSuccesses;
		}
	}

	public static PCID TotalFailures
	{
		get
		{
			if (_TotalFailures == null)
			{
				_TotalFailures = new PCID(889265538u);
			}
			return _TotalFailures;
		}
	}

	public static PCID RequestFailureRatioBase
	{
		get
		{
			if (_RequestFailureRatioBase == null)
			{
				_RequestFailureRatioBase = new PCID(1656082190u);
			}
			return _RequestFailureRatioBase;
		}
	}

	public static PCID RequestFailureRatio
	{
		get
		{
			if (_RequestFailureRatio == null)
			{
				_RequestFailureRatio = new PCID(756285209u);
			}
			return _RequestFailureRatio;
		}
	}

	public static PCID RequestUnexpectedFailureRatioBase
	{
		get
		{
			if (_RequestUnexpectedFailureRatioBase == null)
			{
				_RequestUnexpectedFailureRatioBase = new PCID(1376918759u);
			}
			return _RequestUnexpectedFailureRatioBase;
		}
	}

	public static PCID RequestUnexpectedFailureRatio
	{
		get
		{
			if (_RequestUnexpectedFailureRatio == null)
			{
				_RequestUnexpectedFailureRatio = new PCID(1676954297u);
			}
			return _RequestUnexpectedFailureRatio;
		}
	}

	public static PCID ReadSuccesses
	{
		get
		{
			if (_ReadSuccesses == null)
			{
				_ReadSuccesses = new PCID(584366286u);
			}
			return _ReadSuccesses;
		}
	}

	public static PCID ReadFailures
	{
		get
		{
			if (_ReadFailures == null)
			{
				_ReadFailures = new PCID(1445311042u);
			}
			return _ReadFailures;
		}
	}

	public static PCID WriteSuccesses
	{
		get
		{
			if (_WriteSuccesses == null)
			{
				_WriteSuccesses = new PCID(1210209975u);
			}
			return _WriteSuccesses;
		}
	}

	public static PCID WriteFailures
	{
		get
		{
			if (_WriteFailures == null)
			{
				_WriteFailures = new PCID(1800357044u);
			}
			return _WriteFailures;
		}
	}

	public static PCID AverageReadLatencyBase
	{
		get
		{
			if (_AverageReadLatencyBase == null)
			{
				_AverageReadLatencyBase = new PCID(168151822u);
			}
			return _AverageReadLatencyBase;
		}
	}

	public static PCID AverageReadLatencyMs
	{
		get
		{
			if (_AverageReadLatencyMs == null)
			{
				_AverageReadLatencyMs = new PCID(1303881722u);
			}
			return _AverageReadLatencyMs;
		}
	}

	public static PCID AverageWriteLatencyBase
	{
		get
		{
			if (_AverageWriteLatencyBase == null)
			{
				_AverageWriteLatencyBase = new PCID(1505163730u);
			}
			return _AverageWriteLatencyBase;
		}
	}

	public static PCID AverageWriteLatencyMs
	{
		get
		{
			if (_AverageWriteLatencyMs == null)
			{
				_AverageWriteLatencyMs = new PCID(82578430u);
			}
			return _AverageWriteLatencyMs;
		}
	}

	public static PCID FDCacheReads
	{
		get
		{
			if (_FDCacheReads == null)
			{
				_FDCacheReads = new PCID(1785420404u);
			}
			return _FDCacheReads;
		}
	}

	public static PCID FDCacheReadsPerSec
	{
		get
		{
			if (_FDCacheReadsPerSec == null)
			{
				_FDCacheReadsPerSec = new PCID(838815384u);
			}
			return _FDCacheReadsPerSec;
		}
	}

	public static PCID FDCacheHits
	{
		get
		{
			if (_FDCacheHits == null)
			{
				_FDCacheHits = new PCID(591706148u);
			}
			return _FDCacheHits;
		}
	}

	public static PCID FDCacheHitRatioBase
	{
		get
		{
			if (_FDCacheHitRatioBase == null)
			{
				_FDCacheHitRatioBase = new PCID(994770192u);
			}
			return _FDCacheHitRatioBase;
		}
	}

	public static PCID FDCacheHitRatio
	{
		get
		{
			if (_FDCacheHitRatio == null)
			{
				_FDCacheHitRatio = new PCID(643321115u);
			}
			return _FDCacheHitRatio;
		}
	}

	public static PCID AzureActiveDirectoryTotalOperations
	{
		get
		{
			if (_AzureActiveDirectoryTotalOperations == null)
			{
				_AzureActiveDirectoryTotalOperations = new PCID(1786704626u);
			}
			return _AzureActiveDirectoryTotalOperations;
		}
	}

	public static PCID AzureActiveDirectoryOperationsPerSec
	{
		get
		{
			if (_AzureActiveDirectoryOperationsPerSec == null)
			{
				_AzureActiveDirectoryOperationsPerSec = new PCID(837682665u);
			}
			return _AzureActiveDirectoryOperationsPerSec;
		}
	}

	public static PCID AzureActiveDirectoryOperationFailureRatioBase
	{
		get
		{
			if (_AzureActiveDirectoryOperationFailureRatioBase == null)
			{
				_AzureActiveDirectoryOperationFailureRatioBase = new PCID(1568133701u);
			}
			return _AzureActiveDirectoryOperationFailureRatioBase;
		}
	}

	public static PCID AzureActiveDirectoryOperationFailureRatio
	{
		get
		{
			if (_AzureActiveDirectoryOperationFailureRatio == null)
			{
				_AzureActiveDirectoryOperationFailureRatio = new PCID(1380564761u);
			}
			return _AzureActiveDirectoryOperationFailureRatio;
		}
	}

	public static PCID AzureActiveDirectoryAverageOperationLatencyBase
	{
		get
		{
			if (_AzureActiveDirectoryAverageOperationLatencyBase == null)
			{
				_AzureActiveDirectoryAverageOperationLatencyBase = new PCID(31213410u);
			}
			return _AzureActiveDirectoryAverageOperationLatencyBase;
		}
	}

	public static PCID AzureActiveDirectoryAverageOperationLatencyMs
	{
		get
		{
			if (_AzureActiveDirectoryAverageOperationLatencyMs == null)
			{
				_AzureActiveDirectoryAverageOperationLatencyMs = new PCID(600026137u);
			}
			return _AzureActiveDirectoryAverageOperationLatencyMs;
		}
	}

	public static PCID AzureActiveDirectoryTotalSuccesses
	{
		get
		{
			if (_AzureActiveDirectoryTotalSuccesses == null)
			{
				_AzureActiveDirectoryTotalSuccesses = new PCID(615525812u);
			}
			return _AzureActiveDirectoryTotalSuccesses;
		}
	}

	public static PCID AzureActiveDirectoryTotalFailures
	{
		get
		{
			if (_AzureActiveDirectoryTotalFailures == null)
			{
				_AzureActiveDirectoryTotalFailures = new PCID(874764008u);
			}
			return _AzureActiveDirectoryTotalFailures;
		}
	}

	public static PCID AzureActiveDirectoryMalformedRequestFailures
	{
		get
		{
			if (_AzureActiveDirectoryMalformedRequestFailures == null)
			{
				_AzureActiveDirectoryMalformedRequestFailures = new PCID(1359259191u);
			}
			return _AzureActiveDirectoryMalformedRequestFailures;
		}
	}

	public static PCID AzureActiveDirectoryUnauthorizedFailures
	{
		get
		{
			if (_AzureActiveDirectoryUnauthorizedFailures == null)
			{
				_AzureActiveDirectoryUnauthorizedFailures = new PCID(1470267500u);
			}
			return _AzureActiveDirectoryUnauthorizedFailures;
		}
	}

	public static PCID AzureActiveDirectoryResourceNotFoundFailures
	{
		get
		{
			if (_AzureActiveDirectoryResourceNotFoundFailures == null)
			{
				_AzureActiveDirectoryResourceNotFoundFailures = new PCID(1200328129u);
			}
			return _AzureActiveDirectoryResourceNotFoundFailures;
		}
	}

	public static PCID AzureActiveDirectoryThrottledFailures
	{
		get
		{
			if (_AzureActiveDirectoryThrottledFailures == null)
			{
				_AzureActiveDirectoryThrottledFailures = new PCID(1260406891u);
			}
			return _AzureActiveDirectoryThrottledFailures;
		}
	}

	public static PCID AzureActiveDirectoryCurrentConnectionPoolCount
	{
		get
		{
			if (_AzureActiveDirectoryCurrentConnectionPoolCount == null)
			{
				_AzureActiveDirectoryCurrentConnectionPoolCount = new PCID(1791456875u);
			}
			return _AzureActiveDirectoryCurrentConnectionPoolCount;
		}
	}

	public static PCID Adds
	{
		get
		{
			if (_Adds == null)
			{
				_Adds = new PCID(1201944529u);
			}
			return _Adds;
		}
	}

	public static PCID Deletes
	{
		get
		{
			if (_Deletes == null)
			{
				_Deletes = new PCID(58813944u);
			}
			return _Deletes;
		}
	}

	public static PCID Updates
	{
		get
		{
			if (_Updates == null)
			{
				_Updates = new PCID(824321391u);
			}
			return _Updates;
		}
	}

	public static PCID Successes
	{
		get
		{
			if (_Successes == null)
			{
				_Successes = new PCID(616628617u);
			}
			return _Successes;
		}
	}

	public static PCID Failures
	{
		get
		{
			if (_Failures == null)
			{
				_Failures = new PCID(735860791u);
			}
			return _Failures;
		}
	}

	public static PCID Ignores
	{
		get
		{
			if (_Ignores == null)
			{
				_Ignores = new PCID(998501606u);
			}
			return _Ignores;
		}
	}

	public static PCID Age
	{
		get
		{
			if (_Age == null)
			{
				_Age = new PCID(1368609781u);
			}
			return _Age;
		}
	}

	public static PCID Phase
	{
		get
		{
			if (_Phase == null)
			{
				_Phase = new PCID(1760790523u);
			}
			return _Phase;
		}
	}

	public static PCID AsDalGetObjectSchemaAverageDurationBase
	{
		get
		{
			if (_AsDalGetObjectSchemaAverageDurationBase == null)
			{
				_AsDalGetObjectSchemaAverageDurationBase = new PCID(1997273282u);
			}
			return _AsDalGetObjectSchemaAverageDurationBase;
		}
	}

	public static PCID AsDalGetObjectSchemaAverageDuration
	{
		get
		{
			if (_AsDalGetObjectSchemaAverageDuration == null)
			{
				_AsDalGetObjectSchemaAverageDuration = new PCID(574634000u);
			}
			return _AsDalGetObjectSchemaAverageDuration;
		}
	}

	public static PCID AsDalDacExtractionAverageDurationBase
	{
		get
		{
			if (_AsDalDacExtractionAverageDurationBase == null)
			{
				_AsDalDacExtractionAverageDurationBase = new PCID(537380986u);
			}
			return _AsDalDacExtractionAverageDurationBase;
		}
	}

	public static PCID AsDalDacExtractionAverageDuration
	{
		get
		{
			if (_AsDalDacExtractionAverageDuration == null)
			{
				_AsDalDacExtractionAverageDuration = new PCID(471230853u);
			}
			return _AsDalDacExtractionAverageDuration;
		}
	}

	public static PCID AsDalDacInstallationAverageDurationBase
	{
		get
		{
			if (_AsDalDacInstallationAverageDurationBase == null)
			{
				_AsDalDacInstallationAverageDurationBase = new PCID(1047195242u);
			}
			return _AsDalDacInstallationAverageDurationBase;
		}
	}

	public static PCID AsDalDacInstallationAverageDuration
	{
		get
		{
			if (_AsDalDacInstallationAverageDuration == null)
			{
				_AsDalDacInstallationAverageDuration = new PCID(617067183u);
			}
			return _AsDalDacInstallationAverageDuration;
		}
	}

	public static PCID AsDalAvgSQLConnectionRetryAttemptsBase
	{
		get
		{
			if (_AsDalAvgSQLConnectionRetryAttemptsBase == null)
			{
				_AsDalAvgSQLConnectionRetryAttemptsBase = new PCID(194223622u);
			}
			return _AsDalAvgSQLConnectionRetryAttemptsBase;
		}
	}

	public static PCID AsDalAvgSQLConnectionRetryAttempts
	{
		get
		{
			if (_AsDalAvgSQLConnectionRetryAttempts == null)
			{
				_AsDalAvgSQLConnectionRetryAttempts = new PCID(84535125u);
			}
			return _AsDalAvgSQLConnectionRetryAttempts;
		}
	}

	public static PCID AsDalAvgSQLConnectionRetryFailuresBase
	{
		get
		{
			if (_AsDalAvgSQLConnectionRetryFailuresBase == null)
			{
				_AsDalAvgSQLConnectionRetryFailuresBase = new PCID(1302233623u);
			}
			return _AsDalAvgSQLConnectionRetryFailuresBase;
		}
	}

	public static PCID AsDalAvgSQLConnectionRetryFailures
	{
		get
		{
			if (_AsDalAvgSQLConnectionRetryFailures == null)
			{
				_AsDalAvgSQLConnectionRetryFailures = new PCID(598114146u);
			}
			return _AsDalAvgSQLConnectionRetryFailures;
		}
	}

	public static PCID AsDalAvgSucceededSQLRetryAttemptsBase
	{
		get
		{
			if (_AsDalAvgSucceededSQLRetryAttemptsBase == null)
			{
				_AsDalAvgSucceededSQLRetryAttemptsBase = new PCID(653209208u);
			}
			return _AsDalAvgSucceededSQLRetryAttemptsBase;
		}
	}

	public static PCID AsDalAvgSucceededSQLRetryAttempts
	{
		get
		{
			if (_AsDalAvgSucceededSQLRetryAttempts == null)
			{
				_AsDalAvgSucceededSQLRetryAttempts = new PCID(1125153156u);
			}
			return _AsDalAvgSucceededSQLRetryAttempts;
		}
	}

	public static PCID AsDalAvgSucceededSQLConnectionAttemptsBase
	{
		get
		{
			if (_AsDalAvgSucceededSQLConnectionAttemptsBase == null)
			{
				_AsDalAvgSucceededSQLConnectionAttemptsBase = new PCID(1666036562u);
			}
			return _AsDalAvgSucceededSQLConnectionAttemptsBase;
		}
	}

	public static PCID AsDalAvgSucceededSQLConnectionAttempts
	{
		get
		{
			if (_AsDalAvgSucceededSQLConnectionAttempts == null)
			{
				_AsDalAvgSucceededSQLConnectionAttempts = new PCID(1411190167u);
			}
			return _AsDalAvgSucceededSQLConnectionAttempts;
		}
	}

	public static PCID AsDalTotalSQLConnectionAttempts
	{
		get
		{
			if (_AsDalTotalSQLConnectionAttempts == null)
			{
				_AsDalTotalSQLConnectionAttempts = new PCID(2077066841u);
			}
			return _AsDalTotalSQLConnectionAttempts;
		}
	}

	public static PCID AsDalAvgSQLWriteFailuresBase
	{
		get
		{
			if (_AsDalAvgSQLWriteFailuresBase == null)
			{
				_AsDalAvgSQLWriteFailuresBase = new PCID(1691147763u);
			}
			return _AsDalAvgSQLWriteFailuresBase;
		}
	}

	public static PCID AsDalAvgSQLWriteFailures
	{
		get
		{
			if (_AsDalAvgSQLWriteFailures == null)
			{
				_AsDalAvgSQLWriteFailures = new PCID(1484305726u);
			}
			return _AsDalAvgSQLWriteFailures;
		}
	}

	public static PCID AsDalTotalSQLWriteAttempts
	{
		get
		{
			if (_AsDalTotalSQLWriteAttempts == null)
			{
				_AsDalTotalSQLWriteAttempts = new PCID(1866919936u);
			}
			return _AsDalTotalSQLWriteAttempts;
		}
	}

	public static PCID AsDalTotalUniqueSQLConnectionAttempts
	{
		get
		{
			if (_AsDalTotalUniqueSQLConnectionAttempts == null)
			{
				_AsDalTotalUniqueSQLConnectionAttempts = new PCID(987304289u);
			}
			return _AsDalTotalUniqueSQLConnectionAttempts;
		}
	}

	public static PCID AsDalTotalUniqueSqlConnectionSuccess
	{
		get
		{
			if (_AsDalTotalUniqueSqlConnectionSuccess == null)
			{
				_AsDalTotalUniqueSqlConnectionSuccess = new PCID(157779158u);
			}
			return _AsDalTotalUniqueSqlConnectionSuccess;
		}
	}

	public static PCID AsDalTotalSqlConnectionRetryAttempts
	{
		get
		{
			if (_AsDalTotalSqlConnectionRetryAttempts == null)
			{
				_AsDalTotalSqlConnectionRetryAttempts = new PCID(121519158u);
			}
			return _AsDalTotalSqlConnectionRetryAttempts;
		}
	}

	public static PCID AsDalTotalSqlConnectionRetrySuccess
	{
		get
		{
			if (_AsDalTotalSqlConnectionRetrySuccess == null)
			{
				_AsDalTotalSqlConnectionRetrySuccess = new PCID(1696674148u);
			}
			return _AsDalTotalSqlConnectionRetrySuccess;
		}
	}

	public static PCID AsDalPlaceHolder1
	{
		get
		{
			if (_AsDalPlaceHolder1 == null)
			{
				_AsDalPlaceHolder1 = new PCID(2114319386u);
			}
			return _AsDalPlaceHolder1;
		}
	}

	public static PCID AsDalPlaceHolder2
	{
		get
		{
			if (_AsDalPlaceHolder2 == null)
			{
				_AsDalPlaceHolder2 = new PCID(1667438568u);
			}
			return _AsDalPlaceHolder2;
		}
	}

	public static PCID AsDalPlaceHolder3
	{
		get
		{
			if (_AsDalPlaceHolder3 == null)
			{
				_AsDalPlaceHolder3 = new PCID(1749109070u);
			}
			return _AsDalPlaceHolder3;
		}
	}

	public static PCID AsDalPlaceHolder4
	{
		get
		{
			if (_AsDalPlaceHolder4 == null)
			{
				_AsDalPlaceHolder4 = new PCID(1504628764u);
			}
			return _AsDalPlaceHolder4;
		}
	}

	public static PCID AsDalPlaceHolder5
	{
		get
		{
			if (_AsDalPlaceHolder5 == null)
			{
				_AsDalPlaceHolder5 = new PCID(1384943282u);
			}
			return _AsDalPlaceHolder5;
		}
	}

	public static PCID AsDalPlaceHolder6
	{
		get
		{
			if (_AsDalPlaceHolder6 == null)
			{
				_AsDalPlaceHolder6 = new PCID(1340763472u);
			}
			return _AsDalPlaceHolder6;
		}
	}

	public static PCID AsDalPlaceHolder7
	{
		get
		{
			if (_AsDalPlaceHolder7 == null)
			{
				_AsDalPlaceHolder7 = new PCID(1153971174u);
			}
			return _AsDalPlaceHolder7;
		}
	}

	public static PCID AsDalPlaceHolder8
	{
		get
		{
			if (_AsDalPlaceHolder8 == null)
			{
				_AsDalPlaceHolder8 = new PCID(741695460u);
			}
			return _AsDalPlaceHolder8;
		}
	}

	public static PCID AsDalPlaceHolder9
	{
		get
		{
			if (_AsDalPlaceHolder9 == null)
			{
				_AsDalPlaceHolder9 = new PCID(655819082u);
			}
			return _AsDalPlaceHolder9;
		}
	}

	public static PCID AsDalPlaceHolder10
	{
		get
		{
			if (_AsDalPlaceHolder10 == null)
			{
				_AsDalPlaceHolder10 = new PCID(983594641u);
			}
			return _AsDalPlaceHolder10;
		}
	}

	public static PCID AsDscSelectRequestsPerSecond
	{
		get
		{
			if (_AsDscSelectRequestsPerSecond == null)
			{
				_AsDscSelectRequestsPerSecond = new PCID(6963001u);
			}
			return _AsDscSelectRequestsPerSecond;
		}
	}

	public static PCID AsDscUpdateRequestsPerSecond
	{
		get
		{
			if (_AsDscUpdateRequestsPerSecond == null)
			{
				_AsDscUpdateRequestsPerSecond = new PCID(2077280993u);
			}
			return _AsDscUpdateRequestsPerSecond;
		}
	}

	public static PCID AsDscInsertRequestsPerSecond
	{
		get
		{
			if (_AsDscInsertRequestsPerSecond == null)
			{
				_AsDscInsertRequestsPerSecond = new PCID(877894191u);
			}
			return _AsDscInsertRequestsPerSecond;
		}
	}

	public static PCID AsDscDeleteRequestsPerSecond
	{
		get
		{
			if (_AsDscDeleteRequestsPerSecond == null)
			{
				_AsDscDeleteRequestsPerSecond = new PCID(204265669u);
			}
			return _AsDscDeleteRequestsPerSecond;
		}
	}

	public static PCID AsDscSelectProcessingTimeAvg
	{
		get
		{
			if (_AsDscSelectProcessingTimeAvg == null)
			{
				_AsDscSelectProcessingTimeAvg = new PCID(255016578u);
			}
			return _AsDscSelectProcessingTimeAvg;
		}
	}

	public static PCID AsDscSelectProcessingTimeAvgBase
	{
		get
		{
			if (_AsDscSelectProcessingTimeAvgBase == null)
			{
				_AsDscSelectProcessingTimeAvgBase = new PCID(920040126u);
			}
			return _AsDscSelectProcessingTimeAvgBase;
		}
	}

	public static PCID AsDscUpdateProcessingTimeAvg
	{
		get
		{
			if (_AsDscUpdateProcessingTimeAvg == null)
			{
				_AsDscUpdateProcessingTimeAvg = new PCID(1955187546u);
			}
			return _AsDscUpdateProcessingTimeAvg;
		}
	}

	public static PCID AsDscUpdateProcessingTimeAvgBase
	{
		get
		{
			if (_AsDscUpdateProcessingTimeAvgBase == null)
			{
				_AsDscUpdateProcessingTimeAvgBase = new PCID(587308390u);
			}
			return _AsDscUpdateProcessingTimeAvgBase;
		}
	}

	public static PCID AsDscInsertProcessingTimeAvg
	{
		get
		{
			if (_AsDscInsertProcessingTimeAvg == null)
			{
				_AsDscInsertProcessingTimeAvg = new PCID(990550934u);
			}
			return _AsDscInsertProcessingTimeAvg;
		}
	}

	public static PCID AsDscInsertProcessingTimeAvgBase
	{
		get
		{
			if (_AsDscInsertProcessingTimeAvgBase == null)
			{
				_AsDscInsertProcessingTimeAvgBase = new PCID(2142111282u);
			}
			return _AsDscInsertProcessingTimeAvgBase;
		}
	}

	public static PCID AsDscDeleteProcessingTimeAvg
	{
		get
		{
			if (_AsDscDeleteProcessingTimeAvg == null)
			{
				_AsDscDeleteProcessingTimeAvg = new PCID(58055038u);
			}
			return _AsDscDeleteProcessingTimeAvg;
		}
	}

	public static PCID AsDscDeleteProcessingTimeAvgBase
	{
		get
		{
			if (_AsDscDeleteProcessingTimeAvgBase == null)
			{
				_AsDscDeleteProcessingTimeAvgBase = new PCID(627165081u);
			}
			return _AsDscDeleteProcessingTimeAvgBase;
		}
	}

	public static PCID AsDscSelectFailuresPerSecond
	{
		get
		{
			if (_AsDscSelectFailuresPerSecond == null)
			{
				_AsDscSelectFailuresPerSecond = new PCID(1516492736u);
			}
			return _AsDscSelectFailuresPerSecond;
		}
	}

	public static PCID AsDscUpdateFailuresPerSecond
	{
		get
		{
			if (_AsDscUpdateFailuresPerSecond == null)
			{
				_AsDscUpdateFailuresPerSecond = new PCID(567878168u);
			}
			return _AsDscUpdateFailuresPerSecond;
		}
	}

	public static PCID AsDscInsertFailuresPerSecond
	{
		get
		{
			if (_AsDscInsertFailuresPerSecond == null)
			{
				_AsDscInsertFailuresPerSecond = new PCID(1851421400u);
			}
			return _AsDscInsertFailuresPerSecond;
		}
	}

	public static PCID AsDscDeleteFailuresPerSecond
	{
		get
		{
			if (_AsDscDeleteFailuresPerSecond == null)
			{
				_AsDscDeleteFailuresPerSecond = new PCID(1445277756u);
			}
			return _AsDscDeleteFailuresPerSecond;
		}
	}

	public static PCID AsDscDeleteAllRequestsPerSecond
	{
		get
		{
			if (_AsDscDeleteAllRequestsPerSecond == null)
			{
				_AsDscDeleteAllRequestsPerSecond = new PCID(1620860942u);
			}
			return _AsDscDeleteAllRequestsPerSecond;
		}
	}

	public static PCID AsDscDeleteAllFailuresPerSecond
	{
		get
		{
			if (_AsDscDeleteAllFailuresPerSecond == null)
			{
				_AsDscDeleteAllFailuresPerSecond = new PCID(982878455u);
			}
			return _AsDscDeleteAllFailuresPerSecond;
		}
	}

	public static PCID AsDscDeleteAllProcessingTimeAvg
	{
		get
		{
			if (_AsDscDeleteAllProcessingTimeAvg == null)
			{
				_AsDscDeleteAllProcessingTimeAvg = new PCID(1875206581u);
			}
			return _AsDscDeleteAllProcessingTimeAvg;
		}
	}

	public static PCID AsDscDeleteAllProcessingTimeAvgBase
	{
		get
		{
			if (_AsDscDeleteAllProcessingTimeAvgBase == null)
			{
				_AsDscDeleteAllProcessingTimeAvgBase = new PCID(1984138896u);
			}
			return _AsDscDeleteAllProcessingTimeAvgBase;
		}
	}

	public static PCID AsDscPlaceHolder5
	{
		get
		{
			if (_AsDscPlaceHolder5 == null)
			{
				_AsDscPlaceHolder5 = new PCID(1636777267u);
			}
			return _AsDscPlaceHolder5;
		}
	}

	public static PCID AsDscPlaceHolder6
	{
		get
		{
			if (_AsDscPlaceHolder6 == null)
			{
				_AsDscPlaceHolder6 = new PCID(2095701709u);
			}
			return _AsDscPlaceHolder6;
		}
	}

	public static PCID AsDscPlaceHolder7
	{
		get
		{
			if (_AsDscPlaceHolder7 == null)
			{
				_AsDscPlaceHolder7 = new PCID(2009825383u);
			}
			return _AsDscPlaceHolder7;
		}
	}

	public static PCID AsDscPlaceHolder8
	{
		get
		{
			if (_AsDscPlaceHolder8 == null)
			{
				_AsDscPlaceHolder8 = new PCID(523693153u);
			}
			return _AsDscPlaceHolder8;
		}
	}

	public static PCID AsDscPlaceHolder9
	{
		get
		{
			if (_AsDscPlaceHolder9 == null)
			{
				_AsDscPlaceHolder9 = new PCID(336900811u);
			}
			return _AsDscPlaceHolder9;
		}
	}

	public static PCID AsDscPlaceHolder10
	{
		get
		{
			if (_AsDscPlaceHolder10 == null)
			{
				_AsDscPlaceHolder10 = new PCID(957606768u);
			}
			return _AsDscPlaceHolder10;
		}
	}

	public static PCID AsQpCompilationsPerSecond
	{
		get
		{
			if (_AsQpCompilationsPerSecond == null)
			{
				_AsQpCompilationsPerSecond = new PCID(1050184202u);
			}
			return _AsQpCompilationsPerSecond;
		}
	}

	public static PCID AsQpCompilationAverageDuration
	{
		get
		{
			if (_AsQpCompilationAverageDuration == null)
			{
				_AsQpCompilationAverageDuration = new PCID(704487872u);
			}
			return _AsQpCompilationAverageDuration;
		}
	}

	public static PCID AsQpCompilationAverageDurationBase
	{
		get
		{
			if (_AsQpCompilationAverageDurationBase == null)
			{
				_AsQpCompilationAverageDurationBase = new PCID(1314380417u);
			}
			return _AsQpCompilationAverageDurationBase;
		}
	}

	public static PCID AsQpPlaceHolder1
	{
		get
		{
			if (_AsQpPlaceHolder1 == null)
			{
				_AsQpPlaceHolder1 = new PCID(186085835u);
			}
			return _AsQpPlaceHolder1;
		}
	}

	public static PCID AsQpPlaceHolder2
	{
		get
		{
			if (_AsQpPlaceHolder2 == null)
			{
				_AsQpPlaceHolder2 = new PCID(376541749u);
			}
			return _AsQpPlaceHolder2;
		}
	}

	public static PCID AsQpPlaceHolder3
	{
		get
		{
			if (_AsQpPlaceHolder3 == null)
			{
				_AsQpPlaceHolder3 = new PCID(492031135u);
			}
			return _AsQpPlaceHolder3;
		}
	}

	public static PCID AsQpPlaceHolder4
	{
		get
		{
			if (_AsQpPlaceHolder4 == null)
			{
				_AsQpPlaceHolder4 = new PCID(750540233u);
			}
			return _AsQpPlaceHolder4;
		}
	}

	public static PCID AsQpPlaceHolder5
	{
		get
		{
			if (_AsQpPlaceHolder5 == null)
			{
				_AsQpPlaceHolder5 = new PCID(664669027u);
			}
			return _AsQpPlaceHolder5;
		}
	}

	public static PCID AsQpPlaceHolder6
	{
		get
		{
			if (_AsQpPlaceHolder6 == null)
			{
				_AsQpPlaceHolder6 = new PCID(989391005u);
			}
			return _AsQpPlaceHolder6;
		}
	}

	public static PCID AsQpPlaceHolder7
	{
		get
		{
			if (_AsQpPlaceHolder7 == null)
			{
				_AsQpPlaceHolder7 = new PCID(836417079u);
			}
			return _AsQpPlaceHolder7;
		}
	}

	public static PCID AsQpPlaceHolder8
	{
		get
		{
			if (_AsQpPlaceHolder8 == null)
			{
				_AsQpPlaceHolder8 = new PCID(1495783985u);
			}
			return _AsQpPlaceHolder8;
		}
	}

	public static PCID AsQpPlaceHolder9
	{
		get
		{
			if (_AsQpPlaceHolder9 == null)
			{
				_AsQpPlaceHolder9 = new PCID(1376093339u);
			}
			return _AsQpPlaceHolder9;
		}
	}

	public static PCID AsQpPlaceHolder10
	{
		get
		{
			if (_AsQpPlaceHolder10 == null)
			{
				_AsQpPlaceHolder10 = new PCID(673576905u);
			}
			return _AsQpPlaceHolder10;
		}
	}

	public static PCID AsDfwpRequestsPerSecond
	{
		get
		{
			if (_AsDfwpRequestsPerSecond == null)
			{
				_AsDfwpRequestsPerSecond = new PCID(1572650955u);
			}
			return _AsDfwpRequestsPerSecond;
		}
	}

	public static PCID AsDfwpRequestProcessingTimeAvg
	{
		get
		{
			if (_AsDfwpRequestProcessingTimeAvg == null)
			{
				_AsDfwpRequestProcessingTimeAvg = new PCID(1407646932u);
			}
			return _AsDfwpRequestProcessingTimeAvg;
		}
	}

	public static PCID AsDfwpRequestProcessingTimeAvgBase
	{
		get
		{
			if (_AsDfwpRequestProcessingTimeAvgBase == null)
			{
				_AsDfwpRequestProcessingTimeAvgBase = new PCID(1240946827u);
			}
			return _AsDfwpRequestProcessingTimeAvgBase;
		}
	}

	public static PCID AsDfwpPlaceHolder1
	{
		get
		{
			if (_AsDfwpPlaceHolder1 == null)
			{
				_AsDfwpPlaceHolder1 = new PCID(1604755588u);
			}
			return _AsDfwpPlaceHolder1;
		}
	}

	public static PCID AsDfwpPlaceHolder2
	{
		get
		{
			if (_AsDfwpPlaceHolder2 == null)
			{
				_AsDfwpPlaceHolder2 = new PCID(1119896446u);
			}
			return _AsDfwpPlaceHolder2;
		}
	}

	public static PCID AsDfwpPlaceHolder3
	{
		get
		{
			if (_AsDfwpPlaceHolder3 == null)
			{
				_AsDfwpPlaceHolder3 = new PCID(1239555544u);
			}
			return _AsDfwpPlaceHolder3;
		}
	}

	public static PCID AsDfwpPlaceHolder4
	{
		get
		{
			if (_AsDfwpPlaceHolder4 == null)
			{
				_AsDfwpPlaceHolder4 = new PCID(2014151810u);
			}
			return _AsDfwpPlaceHolder4;
		}
	}

	public static PCID AsDfwpPlaceHolder5
	{
		get
		{
			if (_AsDfwpPlaceHolder5 == null)
			{
				_AsDfwpPlaceHolder5 = new PCID(1932515884u);
			}
			return _AsDfwpPlaceHolder5;
		}
	}

	public static PCID AsDfwpPlaceHolder6
	{
		get
		{
			if (_AsDfwpPlaceHolder6 == null)
			{
				_AsDfwpPlaceHolder6 = new PCID(1850292694u);
			}
			return _AsDfwpPlaceHolder6;
		}
	}

	public static PCID AsDfwpPlaceHolder7
	{
		get
		{
			if (_AsDfwpPlaceHolder7 == null)
			{
				_AsDfwpPlaceHolder7 = new PCID(1701537664u);
			}
			return _AsDfwpPlaceHolder7;
		}
	}

	public static PCID AsDfwpPlaceHolder8
	{
		get
		{
			if (_AsDfwpPlaceHolder8 == null)
			{
				_AsDfwpPlaceHolder8 = new PCID(227937146u);
			}
			return _AsDfwpPlaceHolder8;
		}
	}

	public static PCID AsDfwpPlaceHolder9
	{
		get
		{
			if (_AsDfwpPlaceHolder9 == null)
			{
				_AsDfwpPlaceHolder9 = new PCID(112481748u);
			}
			return _AsDfwpPlaceHolder9;
		}
	}

	public static PCID AsDfwpPlaceHolder10
	{
		get
		{
			if (_AsDfwpPlaceHolder10 == null)
			{
				_AsDfwpPlaceHolder10 = new PCID(1711998498u);
			}
			return _AsDfwpPlaceHolder10;
		}
	}

	public static PCID AsFrmOpRequestProcessingTimeAvg
	{
		get
		{
			if (_AsFrmOpRequestProcessingTimeAvg == null)
			{
				_AsFrmOpRequestProcessingTimeAvg = new PCID(1338094784u);
			}
			return _AsFrmOpRequestProcessingTimeAvg;
		}
	}

	public static PCID AsFrmOpRequestProcessingTimeAvgBase
	{
		get
		{
			if (_AsFrmOpRequestProcessingTimeAvgBase == null)
			{
				_AsFrmOpRequestProcessingTimeAvgBase = new PCID(1802817719u);
			}
			return _AsFrmOpRequestProcessingTimeAvgBase;
		}
	}

	public static PCID AsFrmOpGetDataTimeAvg
	{
		get
		{
			if (_AsFrmOpGetDataTimeAvg == null)
			{
				_AsFrmOpGetDataTimeAvg = new PCID(1561703330u);
			}
			return _AsFrmOpGetDataTimeAvg;
		}
	}

	public static PCID AsFrmOpGetDataTimeAvgBase
	{
		get
		{
			if (_AsFrmOpGetDataTimeAvgBase == null)
			{
				_AsFrmOpGetDataTimeAvgBase = new PCID(1317299225u);
			}
			return _AsFrmOpGetDataTimeAvgBase;
		}
	}

	public static PCID AsFrmOpInsertRecordTimeAvg
	{
		get
		{
			if (_AsFrmOpInsertRecordTimeAvg == null)
			{
				_AsFrmOpInsertRecordTimeAvg = new PCID(1942992156u);
			}
			return _AsFrmOpInsertRecordTimeAvg;
		}
	}

	public static PCID AsFrmOpInsertRecordTimeAvgBase
	{
		get
		{
			if (_AsFrmOpInsertRecordTimeAvgBase == null)
			{
				_AsFrmOpInsertRecordTimeAvgBase = new PCID(1175584437u);
			}
			return _AsFrmOpInsertRecordTimeAvgBase;
		}
	}

	public static PCID AsFrmOpUpdateRecordTimeAvg
	{
		get
		{
			if (_AsFrmOpUpdateRecordTimeAvg == null)
			{
				_AsFrmOpUpdateRecordTimeAvg = new PCID(579127149u);
			}
			return _AsFrmOpUpdateRecordTimeAvg;
		}
	}

	public static PCID AsFrmOpUpdateRecordTimeAvgBase
	{
		get
		{
			if (_AsFrmOpUpdateRecordTimeAvgBase == null)
			{
				_AsFrmOpUpdateRecordTimeAvgBase = new PCID(160607867u);
			}
			return _AsFrmOpUpdateRecordTimeAvgBase;
		}
	}

	public static PCID AsFrmOpDeleteRecordTimeAvg
	{
		get
		{
			if (_AsFrmOpDeleteRecordTimeAvg == null)
			{
				_AsFrmOpDeleteRecordTimeAvg = new PCID(1455372526u);
			}
			return _AsFrmOpDeleteRecordTimeAvg;
		}
	}

	public static PCID AsFrmOpDeleteRecordTimeAvgBase
	{
		get
		{
			if (_AsFrmOpDeleteRecordTimeAvgBase == null)
			{
				_AsFrmOpDeleteRecordTimeAvgBase = new PCID(2121186399u);
			}
			return _AsFrmOpDeleteRecordTimeAvgBase;
		}
	}

	public static PCID AsFrmOpDeleteAllRecordTimeAvg
	{
		get
		{
			if (_AsFrmOpDeleteAllRecordTimeAvg == null)
			{
				_AsFrmOpDeleteAllRecordTimeAvg = new PCID(1853510170u);
			}
			return _AsFrmOpDeleteAllRecordTimeAvg;
		}
	}

	public static PCID AsFrmOpDeleteAllRecordTimeAvgBase
	{
		get
		{
			if (_AsFrmOpDeleteAllRecordTimeAvgBase == null)
			{
				_AsFrmOpDeleteAllRecordTimeAvgBase = new PCID(1745343845u);
			}
			return _AsFrmOpDeleteAllRecordTimeAvgBase;
		}
	}

	public static PCID AsFrmOpPlaceHolder3
	{
		get
		{
			if (_AsFrmOpPlaceHolder3 == null)
			{
				_AsFrmOpPlaceHolder3 = new PCID(195197695u);
			}
			return _AsFrmOpPlaceHolder3;
		}
	}

	public static PCID AsFrmOpPlaceHolder4
	{
		get
		{
			if (_AsFrmOpPlaceHolder4 == null)
			{
				_AsFrmOpPlaceHolder4 = new PCID(978183081u);
			}
			return _AsFrmOpPlaceHolder4;
		}
	}

	public static PCID AsFrmOpPlaceHolder5
	{
		get
		{
			if (_AsFrmOpPlaceHolder5 == null)
			{
				_AsFrmOpPlaceHolder5 = new PCID(829406467u);
			}
			return _AsFrmOpPlaceHolder5;
		}
	}

	public static PCID AsFrmOpPlaceHolder6
	{
		get
		{
			if (_AsFrmOpPlaceHolder6 == null)
			{
				_AsFrmOpPlaceHolder6 = new PCID(738811645u);
			}
			return _AsFrmOpPlaceHolder6;
		}
	}

	public static PCID AsFrmOpPlaceHolder7
	{
		get
		{
			if (_AsFrmOpPlaceHolder7 == null)
			{
				_AsFrmOpPlaceHolder7 = new PCID(657129559u);
			}
			return _AsFrmOpPlaceHolder7;
		}
	}

	public static PCID AsFrmOpPlaceHolder8
	{
		get
		{
			if (_AsFrmOpPlaceHolder8 == null)
			{
				_AsFrmOpPlaceHolder8 = new PCID(1339452497u);
			}
			return _AsFrmOpPlaceHolder8;
		}
	}

	public static PCID AsFrmOpPlaceHolder9
	{
		get
		{
			if (_AsFrmOpPlaceHolder9 == null)
			{
				_AsFrmOpPlaceHolder9 = new PCID(1156854523u);
			}
			return _AsFrmOpPlaceHolder9;
		}
	}

	public static PCID AsFrmOpPlaceHolder10
	{
		get
		{
			if (_AsFrmOpPlaceHolder10 == null)
			{
				_AsFrmOpPlaceHolder10 = new PCID(644636965u);
			}
			return _AsFrmOpPlaceHolder10;
		}
	}

	public static PCID AsAdsOpenSessionTimeAvg
	{
		get
		{
			if (_AsAdsOpenSessionTimeAvg == null)
			{
				_AsAdsOpenSessionTimeAvg = new PCID(563581406u);
			}
			return _AsAdsOpenSessionTimeAvg;
		}
	}

	public static PCID AsAdsOpenSessionTimeAvgBase
	{
		get
		{
			if (_AsAdsOpenSessionTimeAvgBase == null)
			{
				_AsAdsOpenSessionTimeAvgBase = new PCID(206501868u);
			}
			return _AsAdsOpenSessionTimeAvgBase;
		}
	}

	public static PCID AsAdsOpenResultSetTimeAvg
	{
		get
		{
			if (_AsAdsOpenResultSetTimeAvg == null)
			{
				_AsAdsOpenResultSetTimeAvg = new PCID(293575090u);
			}
			return _AsAdsOpenResultSetTimeAvg;
		}
	}

	public static PCID AsAdsOpenResultSetTimeAvgBase
	{
		get
		{
			if (_AsAdsOpenResultSetTimeAvgBase == null)
			{
				_AsAdsOpenResultSetTimeAvgBase = new PCID(1888729805u);
			}
			return _AsAdsOpenResultSetTimeAvgBase;
		}
	}

	public static PCID AsAdsGetCacheDataTimeAvg
	{
		get
		{
			if (_AsAdsGetCacheDataTimeAvg == null)
			{
				_AsAdsGetCacheDataTimeAvg = new PCID(505057176u);
			}
			return _AsAdsGetCacheDataTimeAvg;
		}
	}

	public static PCID AsAdsGetCacheDataTimeAvgBase
	{
		get
		{
			if (_AsAdsGetCacheDataTimeAvgBase == null)
			{
				_AsAdsGetCacheDataTimeAvgBase = new PCID(2041167149u);
			}
			return _AsAdsGetCacheDataTimeAvgBase;
		}
	}

	public static PCID AsAdsActiveRequests
	{
		get
		{
			if (_AsAdsActiveRequests == null)
			{
				_AsAdsActiveRequests = new PCID(1290071932u);
			}
			return _AsAdsActiveRequests;
		}
	}

	public static PCID AsAdsActiveSessions
	{
		get
		{
			if (_AsAdsActiveSessions == null)
			{
				_AsAdsActiveSessions = new PCID(1244736438u);
			}
			return _AsAdsActiveSessions;
		}
	}

	public static PCID AsAdsRequestTimeAvg
	{
		get
		{
			if (_AsAdsRequestTimeAvg == null)
			{
				_AsAdsRequestTimeAvg = new PCID(196235213u);
			}
			return _AsAdsRequestTimeAvg;
		}
	}

	public static PCID AsAdsRequestTimeAvgBase
	{
		get
		{
			if (_AsAdsRequestTimeAvgBase == null)
			{
				_AsAdsRequestTimeAvgBase = new PCID(573710868u);
			}
			return _AsAdsRequestTimeAvgBase;
		}
	}

	public static PCID AsAdsSessionTimeAvg
	{
		get
		{
			if (_AsAdsSessionTimeAvg == null)
			{
				_AsAdsSessionTimeAvg = new PCID(1904497640u);
			}
			return _AsAdsSessionTimeAvg;
		}
	}

	public static PCID AsAdsSessionTimeAvgBase
	{
		get
		{
			if (_AsAdsSessionTimeAvgBase == null)
			{
				_AsAdsSessionTimeAvgBase = new PCID(926080502u);
			}
			return _AsAdsSessionTimeAvgBase;
		}
	}

	public static PCID AsEsEcsActiveSessions
	{
		get
		{
			if (_AsEsEcsActiveSessions == null)
			{
				_AsEsEcsActiveSessions = new PCID(165769315u);
			}
			return _AsEsEcsActiveSessions;
		}
	}

	public static PCID AsEsEcsAverageSessionTime
	{
		get
		{
			if (_AsEsEcsAverageSessionTime == null)
			{
				_AsEsEcsAverageSessionTime = new PCID(272648595u);
			}
			return _AsEsEcsAverageSessionTime;
		}
	}

	public static PCID AsEsEcsAverageSessionTimeBase
	{
		get
		{
			if (_AsEsEcsAverageSessionTimeBase == null)
			{
				_AsEsEcsAverageSessionTimeBase = new PCID(960486875u);
			}
			return _AsEsEcsAverageSessionTimeBase;
		}
	}

	public static PCID AsEsEcsSessionsPerSecond
	{
		get
		{
			if (_AsEsEcsSessionsPerSecond == null)
			{
				_AsEsEcsSessionsPerSecond = new PCID(23779197u);
			}
			return _AsEsEcsSessionsPerSecond;
		}
	}

	public static PCID AsEsEcsActiveRequests
	{
		get
		{
			if (_AsEsEcsActiveRequests == null)
			{
				_AsEsEcsActiveRequests = new PCID(255112361u);
			}
			return _AsEsEcsActiveRequests;
		}
	}

	public static PCID AsEsEcsAverageRequestTime
	{
		get
		{
			if (_AsEsEcsAverageRequestTime == null)
			{
				_AsEsEcsAverageRequestTime = new PCID(640248721u);
			}
			return _AsEsEcsAverageRequestTime;
		}
	}

	public static PCID AsEsEcsAverageRequestTimeBase
	{
		get
		{
			if (_AsEsEcsAverageRequestTimeBase == null)
			{
				_AsEsEcsAverageRequestTimeBase = new PCID(253996214u);
			}
			return _AsEsEcsAverageRequestTimeBase;
		}
	}

	public static PCID AsEsEcsRequestsPerSecond
	{
		get
		{
			if (_AsEsEcsRequestsPerSecond == null)
			{
				_AsEsEcsRequestsPerSecond = new PCID(1887426514u);
			}
			return _AsEsEcsRequestsPerSecond;
		}
	}

	public static PCID AsEsEcsRequestsWithErrorsPerSecond
	{
		get
		{
			if (_AsEsEcsRequestsWithErrorsPerSecond == null)
			{
				_AsEsEcsRequestsWithErrorsPerSecond = new PCID(923247149u);
			}
			return _AsEsEcsRequestsWithErrorsPerSecond;
		}
	}

	public static PCID AsEsEcsCurrentSizeOfMemoryCache
	{
		get
		{
			if (_AsEsEcsCurrentSizeOfMemoryCache == null)
			{
				_AsEsEcsCurrentSizeOfMemoryCache = new PCID(1132797507u);
			}
			return _AsEsEcsCurrentSizeOfMemoryCache;
		}
	}

	public static PCID AsEsEcsCurrentHealth
	{
		get
		{
			if (_AsEsEcsCurrentHealth == null)
			{
				_AsEsEcsCurrentHealth = new PCID(136811174u);
			}
			return _AsEsEcsCurrentHealth;
		}
	}

	public static PCID AsAdsActiveDataStoreRequests
	{
		get
		{
			if (_AsAdsActiveDataStoreRequests == null)
			{
				_AsAdsActiveDataStoreRequests = new PCID(1347259016u);
			}
			return _AsAdsActiveDataStoreRequests;
		}
	}

	public static PCID AsAdsDataStoreRequestsPerSecond
	{
		get
		{
			if (_AsAdsDataStoreRequestsPerSecond == null)
			{
				_AsAdsDataStoreRequestsPerSecond = new PCID(687784822u);
			}
			return _AsAdsDataStoreRequestsPerSecond;
		}
	}

	public static PCID AsAdsDataStoreRequestsAvgRequestTime
	{
		get
		{
			if (_AsAdsDataStoreRequestsAvgRequestTime == null)
			{
				_AsAdsDataStoreRequestsAvgRequestTime = new PCID(600147309u);
			}
			return _AsAdsDataStoreRequestsAvgRequestTime;
		}
	}

	public static PCID AsAdsDataStoreRequestsAvgRequestTimeBase
	{
		get
		{
			if (_AsAdsDataStoreRequestsAvgRequestTimeBase == null)
			{
				_AsAdsDataStoreRequestsAvgRequestTimeBase = new PCID(1915277189u);
			}
			return _AsAdsDataStoreRequestsAvgRequestTimeBase;
		}
	}

	public static PCID AsAdsMaxMemUsage
	{
		get
		{
			if (_AsAdsMaxMemUsage == null)
			{
				_AsAdsMaxMemUsage = new PCID(424585935u);
			}
			return _AsAdsMaxMemUsage;
		}
	}

	public static PCID AsAdsMaxCPUUsage
	{
		get
		{
			if (_AsAdsMaxCPUUsage == null)
			{
				_AsAdsMaxCPUUsage = new PCID(591503526u);
			}
			return _AsAdsMaxCPUUsage;
		}
	}

	public static PCID AsAdsCapacityAccessWorkload
	{
		get
		{
			if (_AsAdsCapacityAccessWorkload == null)
			{
				_AsAdsCapacityAccessWorkload = new PCID(1869931974u);
			}
			return _AsAdsCapacityAccessWorkload;
		}
	}

	public static PCID AsAdsCapacityAppWorkload
	{
		get
		{
			if (_AsAdsCapacityAppWorkload == null)
			{
				_AsAdsCapacityAppWorkload = new PCID(299695467u);
			}
			return _AsAdsCapacityAppWorkload;
		}
	}

	public static PCID AsAdsAvailabilityAccessWorkload
	{
		get
		{
			if (_AsAdsAvailabilityAccessWorkload == null)
			{
				_AsAdsAvailabilityAccessWorkload = new PCID(195217601u);
			}
			return _AsAdsAvailabilityAccessWorkload;
		}
	}

	public static PCID AsAdsAvailabilityAppWorkload
	{
		get
		{
			if (_AsAdsAvailabilityAppWorkload == null)
			{
				_AsAdsAvailabilityAppWorkload = new PCID(319723884u);
			}
			return _AsAdsAvailabilityAppWorkload;
		}
	}

	public static PCID AsAdsPlaceHolder7
	{
		get
		{
			if (_AsAdsPlaceHolder7 == null)
			{
				_AsAdsPlaceHolder7 = new PCID(883800120u);
			}
			return _AsAdsPlaceHolder7;
		}
	}

	public static PCID AsAdsPlaceHolder8
	{
		get
		{
			if (_AsAdsPlaceHolder8 == null)
			{
				_AsAdsPlaceHolder8 = new PCID(1548801086u);
			}
			return _AsAdsPlaceHolder8;
		}
	}

	public static PCID AsAdsPlaceHolder9
	{
		get
		{
			if (_AsAdsPlaceHolder9 == null)
			{
				_AsAdsPlaceHolder9 = new PCID(1467124372u);
			}
			return _AsAdsPlaceHolder9;
		}
	}

	public static PCID AsAdsPlaceHolder10
	{
		get
		{
			if (_AsAdsPlaceHolder10 == null)
			{
				_AsAdsPlaceHolder10 = new PCID(1596717788u);
			}
			return _AsAdsPlaceHolder10;
		}
	}

	public static PCID AsEsProxyRequestsPerSecond
	{
		get
		{
			if (_AsEsProxyRequestsPerSecond == null)
			{
				_AsEsProxyRequestsPerSecond = new PCID(77547898u);
			}
			return _AsEsProxyRequestsPerSecond;
		}
	}

	public static PCID AsEsProxyActiveRequests
	{
		get
		{
			if (_AsEsProxyActiveRequests == null)
			{
				_AsEsProxyActiveRequests = new PCID(792054984u);
			}
			return _AsEsProxyActiveRequests;
		}
	}

	public static PCID AsEsProxyAverageRequestTime
	{
		get
		{
			if (_AsEsProxyAverageRequestTime == null)
			{
				_AsEsProxyAverageRequestTime = new PCID(961022467u);
			}
			return _AsEsProxyAverageRequestTime;
		}
	}

	public static PCID AsEsProxyAverageRequestTimeBase
	{
		get
		{
			if (_AsEsProxyAverageRequestTimeBase == null)
			{
				_AsEsProxyAverageRequestTimeBase = new PCID(191740763u);
			}
			return _AsEsProxyAverageRequestTimeBase;
		}
	}

	public static PCID AsAdsTotalHealthyAvailableAdsServers
	{
		get
		{
			if (_AsAdsTotalHealthyAvailableAdsServers == null)
			{
				_AsAdsTotalHealthyAvailableAdsServers = new PCID(1996720957u);
			}
			return _AsAdsTotalHealthyAvailableAdsServers;
		}
	}

	public static PCID AsAdsTotalAvailableAdsServers
	{
		get
		{
			if (_AsAdsTotalAvailableAdsServers == null)
			{
				_AsAdsTotalAvailableAdsServers = new PCID(2071737372u);
			}
			return _AsAdsTotalAvailableAdsServers;
		}
	}

	public static PCID AsEsPlaceHolder1
	{
		get
		{
			if (_AsEsPlaceHolder1 == null)
			{
				_AsEsPlaceHolder1 = new PCID(1835946113u);
			}
			return _AsEsPlaceHolder1;
		}
	}

	public static PCID AsEsPlaceHolder2
	{
		get
		{
			if (_AsEsPlaceHolder2 == null)
			{
				_AsEsPlaceHolder2 = new PCID(1879618431u);
			}
			return _AsEsPlaceHolder2;
		}
	}

	public static PCID AsEsPlaceHolder3
	{
		get
		{
			if (_AsEsPlaceHolder3 == null)
			{
				_AsEsPlaceHolder3 = new PCID(2066410965u);
			}
			return _AsEsPlaceHolder3;
		}
	}

	public static PCID AsEsPlaceHolder4
	{
		get
		{
			if (_AsEsPlaceHolder4 == null)
			{
				_AsEsPlaceHolder4 = new PCID(1254454403u);
			}
			return _AsEsPlaceHolder4;
		}
	}

	public static PCID AsEsPlaceHolder5
	{
		get
		{
			if (_AsEsPlaceHolder5 == null)
			{
				_AsEsPlaceHolder5 = new PCID(1105668649u);
			}
			return _AsEsPlaceHolder5;
		}
	}

	public static PCID AsEsPlaceHolder6
	{
		get
		{
			if (_AsEsPlaceHolder6 == null)
			{
				_AsEsPlaceHolder6 = new PCID(1552009687u);
			}
			return _AsEsPlaceHolder6;
		}
	}

	public static PCID AsEsPlaceHolder7
	{
		get
		{
			if (_AsEsPlaceHolder7 == null)
			{
				_AsEsPlaceHolder7 = new PCID(1470338941u);
			}
			return _AsEsPlaceHolder7;
		}
	}

	public static PCID AsEsPlaceHolder8
	{
		get
		{
			if (_AsEsPlaceHolder8 == null)
			{
				_AsEsPlaceHolder8 = new PCID(1063189371u);
			}
			return _AsEsPlaceHolder8;
		}
	}

	public static PCID AsEsPlaceHolder9
	{
		get
		{
			if (_AsEsPlaceHolder9 == null)
			{
				_AsEsPlaceHolder9 = new PCID(880584145u);
			}
			return _AsEsPlaceHolder9;
		}
	}

	public static PCID AsEsPlaceHolder10
	{
		get
		{
			if (_AsEsPlaceHolder10 == null)
			{
				_AsEsPlaceHolder10 = new PCID(1359249419u);
			}
			return _AsEsPlaceHolder10;
		}
	}

	public static PCID AsSSSAppLoginCreatePerSecond
	{
		get
		{
			if (_AsSSSAppLoginCreatePerSecond == null)
			{
				_AsSSSAppLoginCreatePerSecond = new PCID(99621326u);
			}
			return _AsSSSAppLoginCreatePerSecond;
		}
	}

	public static PCID AsSSSAppLoginDeletePerSecond
	{
		get
		{
			if (_AsSSSAppLoginDeletePerSecond == null)
			{
				_AsSSSAppLoginDeletePerSecond = new PCID(386221621u);
			}
			return _AsSSSAppLoginDeletePerSecond;
		}
	}

	public static PCID AsSSSAppLoginGetPerSecond
	{
		get
		{
			if (_AsSSSAppLoginGetPerSecond == null)
			{
				_AsSSSAppLoginGetPerSecond = new PCID(1790133147u);
			}
			return _AsSSSAppLoginGetPerSecond;
		}
	}

	public static PCID AsSSSAppLoginSetPerSecond
	{
		get
		{
			if (_AsSSSAppLoginSetPerSecond == null)
			{
				_AsSSSAppLoginSetPerSecond = new PCID(418120280u);
			}
			return _AsSSSAppLoginSetPerSecond;
		}
	}

	public static PCID AsSSSServerLoginCreatePerSecond
	{
		get
		{
			if (_AsSSSServerLoginCreatePerSecond == null)
			{
				_AsSSSServerLoginCreatePerSecond = new PCID(1480593482u);
			}
			return _AsSSSServerLoginCreatePerSecond;
		}
	}

	public static PCID AsSSSServerLoginDeletePerSecond
	{
		get
		{
			if (_AsSSSServerLoginDeletePerSecond == null)
			{
				_AsSSSServerLoginDeletePerSecond = new PCID(1253396401u);
			}
			return _AsSSSServerLoginDeletePerSecond;
		}
	}

	public static PCID AsSSSServerLoginGetPerSecond
	{
		get
		{
			if (_AsSSSServerLoginGetPerSecond == null)
			{
				_AsSSSServerLoginGetPerSecond = new PCID(687501431u);
			}
			return _AsSSSServerLoginGetPerSecond;
		}
	}

	public static PCID AsSSSServerLoginSetPerSecond
	{
		get
		{
			if (_AsSSSServerLoginSetPerSecond == null)
			{
				_AsSSSServerLoginSetPerSecond = new PCID(1520775610u);
			}
			return _AsSSSServerLoginSetPerSecond;
		}
	}

	public static PCID AsSSSAppLoginCreateTimeAvg
	{
		get
		{
			if (_AsSSSAppLoginCreateTimeAvg == null)
			{
				_AsSSSAppLoginCreateTimeAvg = new PCID(1676413540u);
			}
			return _AsSSSAppLoginCreateTimeAvg;
		}
	}

	public static PCID AsSSSAppLoginCreateTimeAvgBase
	{
		get
		{
			if (_AsSSSAppLoginCreateTimeAvgBase == null)
			{
				_AsSSSAppLoginCreateTimeAvgBase = new PCID(1571925728u);
			}
			return _AsSSSAppLoginCreateTimeAvgBase;
		}
	}

	public static PCID AsSSSAppLoginDeleteTimeAvg
	{
		get
		{
			if (_AsSSSAppLoginDeleteTimeAvg == null)
			{
				_AsSSSAppLoginDeleteTimeAvg = new PCID(1397823626u);
			}
			return _AsSSSAppLoginDeleteTimeAvg;
		}
	}

	public static PCID AsSSSAppLoginDeleteTimeAvgBase
	{
		get
		{
			if (_AsSSSAppLoginDeleteTimeAvgBase == null)
			{
				_AsSSSAppLoginDeleteTimeAvgBase = new PCID(37839261u);
			}
			return _AsSSSAppLoginDeleteTimeAvgBase;
		}
	}

	public static PCID AsSSSAppLoginGetTimeAvg
	{
		get
		{
			if (_AsSSSAppLoginGetTimeAvg == null)
			{
				_AsSSSAppLoginGetTimeAvg = new PCID(1589418658u);
			}
			return _AsSSSAppLoginGetTimeAvg;
		}
	}

	public static PCID AsSSSAppLoginGetTimeAvgBase
	{
		get
		{
			if (_AsSSSAppLoginGetTimeAvgBase == null)
			{
				_AsSSSAppLoginGetTimeAvgBase = new PCID(131895791u);
			}
			return _AsSSSAppLoginGetTimeAvgBase;
		}
	}

	public static PCID AsSSSAppLoginSetTimeAvg
	{
		get
		{
			if (_AsSSSAppLoginSetTimeAvg == null)
			{
				_AsSSSAppLoginSetTimeAvg = new PCID(119990461u);
			}
			return _AsSSSAppLoginSetTimeAvg;
		}
	}

	public static PCID AsSSSAppLoginSetTimeAvgBase
	{
		get
		{
			if (_AsSSSAppLoginSetTimeAvgBase == null)
			{
				_AsSSSAppLoginSetTimeAvgBase = new PCID(1178650481u);
			}
			return _AsSSSAppLoginSetTimeAvgBase;
		}
	}

	public static PCID AsSSSServerLoginCreateTimeAvg
	{
		get
		{
			if (_AsSSSServerLoginCreateTimeAvg == null)
			{
				_AsSSSServerLoginCreateTimeAvg = new PCID(719300711u);
			}
			return _AsSSSServerLoginCreateTimeAvg;
		}
	}

	public static PCID AsSSSServerLoginCreateTimeAvgBase
	{
		get
		{
			if (_AsSSSServerLoginCreateTimeAvgBase == null)
			{
				_AsSSSServerLoginCreateTimeAvgBase = new PCID(1410579792u);
			}
			return _AsSSSServerLoginCreateTimeAvgBase;
		}
	}

	public static PCID AsSSSServerLoginDeleteTimeAvg
	{
		get
		{
			if (_AsSSSServerLoginDeleteTimeAvg == null)
			{
				_AsSSSServerLoginDeleteTimeAvg = new PCID(442677901u);
			}
			return _AsSSSServerLoginDeleteTimeAvg;
		}
	}

	public static PCID AsSSSServerLoginDeleteTimeAvgBase
	{
		get
		{
			if (_AsSSSServerLoginDeleteTimeAvgBase == null)
			{
				_AsSSSServerLoginDeleteTimeAvgBase = new PCID(199455245u);
			}
			return _AsSSSServerLoginDeleteTimeAvgBase;
		}
	}

	public static PCID AsSSSServerLoginGetTimeAvg
	{
		get
		{
			if (_AsSSSServerLoginGetTimeAvg == null)
			{
				_AsSSSServerLoginGetTimeAvg = new PCID(1101670168u);
			}
			return _AsSSSServerLoginGetTimeAvg;
		}
	}

	public static PCID AsSSSServerLoginGetTimeAvgBase
	{
		get
		{
			if (_AsSSSServerLoginGetTimeAvgBase == null)
			{
				_AsSSSServerLoginGetTimeAvgBase = new PCID(880729699u);
			}
			return _AsSSSServerLoginGetTimeAvgBase;
		}
	}

	public static PCID AsSSSServerLoginSetTimeAvg
	{
		get
		{
			if (_AsSSSServerLoginSetTimeAvg == null)
			{
				_AsSSSServerLoginSetTimeAvg = new PCID(405820679u);
			}
			return _AsSSSServerLoginSetTimeAvg;
		}
	}

	public static PCID AsSSSServerLoginSetTimeAvgBase
	{
		get
		{
			if (_AsSSSServerLoginSetTimeAvgBase == null)
			{
				_AsSSSServerLoginSetTimeAvgBase = new PCID(1977780477u);
			}
			return _AsSSSServerLoginSetTimeAvgBase;
		}
	}

	public static PCID AsSSSPlaceHolder1
	{
		get
		{
			if (_AsSSSPlaceHolder1 == null)
			{
				_AsSSSPlaceHolder1 = new PCID(396836131u);
			}
			return _AsSSSPlaceHolder1;
		}
	}

	public static PCID AsSSSPlaceHolder2
	{
		get
		{
			if (_AsSSSPlaceHolder2 == null)
			{
				_AsSSSPlaceHolder2 = new PCID(180477661u);
			}
			return _AsSSSPlaceHolder2;
		}
	}

	public static PCID AsSSSPlaceHolder3
	{
		get
		{
			if (_AsSSSPlaceHolder3 == null)
			{
				_AsSSSPlaceHolder3 = new PCID(31686775u);
			}
			return _AsSSSPlaceHolder3;
		}
	}

	public static PCID AsSSSPlaceHolder4
	{
		get
		{
			if (_AsSSSPlaceHolder4 == null)
			{
				_AsSSSPlaceHolder4 = new PCID(806099233u);
			}
			return _AsSSSPlaceHolder4;
		}
	}

	public static PCID AsSSSPlaceHolder5
	{
		get
		{
			if (_AsSSSPlaceHolder5 == null)
			{
				_AsSSSPlaceHolder5 = new PCID(992888715u);
			}
			return _AsSSSPlaceHolder5;
		}
	}

	public static PCID AsSSSPlaceHolder6
	{
		get
		{
			if (_AsSSSPlaceHolder6 == null)
			{
				_AsSSSPlaceHolder6 = new PCID(642294901u);
			}
			return _AsSSSPlaceHolder6;
		}
	}

	public static PCID AsSSSPlaceHolder7
	{
		get
		{
			if (_AsSSSPlaceHolder7 == null)
			{
				_AsSSSPlaceHolder7 = new PCID(761985759u);
			}
			return _AsSSSPlaceHolder7;
		}
	}

	public static PCID AsSSSPlaceHolder8
	{
		get
		{
			if (_AsSSSPlaceHolder8 == null)
			{
				_AsSSSPlaceHolder8 = new PCID(1167562457u);
			}
			return _AsSSSPlaceHolder8;
		}
	}

	public static PCID AsSSSPlaceHolder9
	{
		get
		{
			if (_AsSSSPlaceHolder9 == null)
			{
				_AsSSSPlaceHolder9 = new PCID(1320536179u);
			}
			return _AsSSSPlaceHolder9;
		}
	}

	public static PCID AsSSSPlaceHolder10
	{
		get
		{
			if (_AsSSSPlaceHolder10 == null)
			{
				_AsSSSPlaceHolder10 = new PCID(1737918874u);
			}
			return _AsSSSPlaceHolder10;
		}
	}

	public static PCID AsTemplateManagerSPAppExtractionDurationBase
	{
		get
		{
			if (_AsTemplateManagerSPAppExtractionDurationBase == null)
			{
				_AsTemplateManagerSPAppExtractionDurationBase = new PCID(1598096604u);
			}
			return _AsTemplateManagerSPAppExtractionDurationBase;
		}
	}

	public static PCID AsTemplateManagerSPAppExtractionDuration
	{
		get
		{
			if (_AsTemplateManagerSPAppExtractionDuration == null)
			{
				_AsTemplateManagerSPAppExtractionDuration = new PCID(925943685u);
			}
			return _AsTemplateManagerSPAppExtractionDuration;
		}
	}

	public static PCID AsTemplateManagerSPAppInstallationDurationBase
	{
		get
		{
			if (_AsTemplateManagerSPAppInstallationDurationBase == null)
			{
				_AsTemplateManagerSPAppInstallationDurationBase = new PCID(128886839u);
			}
			return _AsTemplateManagerSPAppInstallationDurationBase;
		}
	}

	public static PCID AsTemplateManagerSPAppInstallationDuration
	{
		get
		{
			if (_AsTemplateManagerSPAppInstallationDuration == null)
			{
				_AsTemplateManagerSPAppInstallationDuration = new PCID(1014614768u);
			}
			return _AsTemplateManagerSPAppInstallationDuration;
		}
	}

	public static PCID AsTemplateManagerPlaceHolder1
	{
		get
		{
			if (_AsTemplateManagerPlaceHolder1 == null)
			{
				_AsTemplateManagerPlaceHolder1 = new PCID(2097986091u);
			}
			return _AsTemplateManagerPlaceHolder1;
		}
	}

	public static PCID AsTemplateManagerPlaceHolder2
	{
		get
		{
			if (_AsTemplateManagerPlaceHolder2 == null)
			{
				_AsTemplateManagerPlaceHolder2 = new PCID(1617582549u);
			}
			return _AsTemplateManagerPlaceHolder2;
		}
	}

	public static PCID AsTemplateManagerPlaceHolder3
	{
		get
		{
			if (_AsTemplateManagerPlaceHolder3 == null)
			{
				_AsTemplateManagerPlaceHolder3 = new PCID(1799882623u);
			}
			return _AsTemplateManagerPlaceHolder3;
		}
	}

	public static PCID AsTemplateManagerPlaceHolder4
	{
		get
		{
			if (_AsTemplateManagerPlaceHolder4 == null)
			{
				_AsTemplateManagerPlaceHolder4 = new PCID(1520934441u);
			}
			return _AsTemplateManagerPlaceHolder4;
		}
	}

	public static PCID AsTemplateManagerPlaceHolder5
	{
		get
		{
			if (_AsTemplateManagerPlaceHolder5 == null)
			{
				_AsTemplateManagerPlaceHolder5 = new PCID(1367720067u);
			}
			return _AsTemplateManagerPlaceHolder5;
		}
	}

	public static PCID AsTemplateManagerPlaceHolder6
	{
		get
		{
			if (_AsTemplateManagerPlaceHolder6 == null)
			{
				_AsTemplateManagerPlaceHolder6 = new PCID(1289954173u);
			}
			return _AsTemplateManagerPlaceHolder6;
		}
	}

	public static PCID AsTemplateManagerPlaceHolder7
	{
		get
		{
			if (_AsTemplateManagerPlaceHolder7 == null)
			{
				_AsTemplateManagerPlaceHolder7 = new PCID(1203862999u);
			}
			return _AsTemplateManagerPlaceHolder7;
		}
	}

	public static PCID AsTemplateManagerPlaceHolder8
	{
		get
		{
			if (_AsTemplateManagerPlaceHolder8 == null)
			{
				_AsTemplateManagerPlaceHolder8 = new PCID(792465873u);
			}
			return _AsTemplateManagerPlaceHolder8;
		}
	}

	public static PCID AsTemplateManagerPlaceHolder9
	{
		get
		{
			if (_AsTemplateManagerPlaceHolder9 == null)
			{
				_AsTemplateManagerPlaceHolder9 = new PCID(605966203u);
			}
			return _AsTemplateManagerPlaceHolder9;
		}
	}

	public static PCID AsTemplateManagerPlaceHolder10
	{
		get
		{
			if (_AsTemplateManagerPlaceHolder10 == null)
			{
				_AsTemplateManagerPlaceHolder10 = new PCID(871253088u);
			}
			return _AsTemplateManagerPlaceHolder10;
		}
	}

	public static PCID As14DalActiveInsertRequests
	{
		get
		{
			if (_As14DalActiveInsertRequests == null)
			{
				_As14DalActiveInsertRequests = new PCID(207715610u);
			}
			return _As14DalActiveInsertRequests;
		}
	}

	public static PCID As14DalActiveGetDataRequests
	{
		get
		{
			if (_As14DalActiveGetDataRequests == null)
			{
				_As14DalActiveGetDataRequests = new PCID(2116845325u);
			}
			return _As14DalActiveGetDataRequests;
		}
	}

	public static PCID As14DalActiveDeleteRequests
	{
		get
		{
			if (_As14DalActiveDeleteRequests == null)
			{
				_As14DalActiveDeleteRequests = new PCID(955764021u);
			}
			return _As14DalActiveDeleteRequests;
		}
	}

	public static PCID As14DalActiveUpdateRequests
	{
		get
		{
			if (_As14DalActiveUpdateRequests == null)
			{
				_As14DalActiveUpdateRequests = new PCID(221116847u);
			}
			return _As14DalActiveUpdateRequests;
		}
	}

	public static PCID As14DalInsertsPerSecond
	{
		get
		{
			if (_As14DalInsertsPerSecond == null)
			{
				_As14DalInsertsPerSecond = new PCID(2118286372u);
			}
			return _As14DalInsertsPerSecond;
		}
	}

	public static PCID As14DalFailedInsertsPerSecond
	{
		get
		{
			if (_As14DalFailedInsertsPerSecond == null)
			{
				_As14DalFailedInsertsPerSecond = new PCID(1148779885u);
			}
			return _As14DalFailedInsertsPerSecond;
		}
	}

	public static PCID As14DalDeletesPerSecond
	{
		get
		{
			if (_As14DalDeletesPerSecond == null)
			{
				_As14DalDeletesPerSecond = new PCID(831353162u);
			}
			return _As14DalDeletesPerSecond;
		}
	}

	public static PCID As14DalUpdatesPerSecond
	{
		get
		{
			if (_As14DalUpdatesPerSecond == null)
			{
				_As14DalUpdatesPerSecond = new PCID(91160389u);
			}
			return _As14DalUpdatesPerSecond;
		}
	}

	public static PCID As14DalFailedDeletesPerSecond
	{
		get
		{
			if (_As14DalFailedDeletesPerSecond == null)
			{
				_As14DalFailedDeletesPerSecond = new PCID(196603905u);
			}
			return _As14DalFailedDeletesPerSecond;
		}
	}

	public static PCID As14DalGetDataPerSecond
	{
		get
		{
			if (_As14DalGetDataPerSecond == null)
			{
				_As14DalGetDataPerSecond = new PCID(649983368u);
			}
			return _As14DalGetDataPerSecond;
		}
	}

	public static PCID As14DalGetDataAverageDuration
	{
		get
		{
			if (_As14DalGetDataAverageDuration == null)
			{
				_As14DalGetDataAverageDuration = new PCID(943774050u);
			}
			return _As14DalGetDataAverageDuration;
		}
	}

	public static PCID As14DalGetDataAverageDurationBase
	{
		get
		{
			if (_As14DalGetDataAverageDurationBase == null)
			{
				_As14DalGetDataAverageDurationBase = new PCID(1587362602u);
			}
			return _As14DalGetDataAverageDurationBase;
		}
	}

	public static PCID As14DalGetDataQueryFailuresPerSecond
	{
		get
		{
			if (_As14DalGetDataQueryFailuresPerSecond == null)
			{
				_As14DalGetDataQueryFailuresPerSecond = new PCID(13403161u);
			}
			return _As14DalGetDataQueryFailuresPerSecond;
		}
	}

	public static PCID As14DalGetDataChunksPerSecond
	{
		get
		{
			if (_As14DalGetDataChunksPerSecond == null)
			{
				_As14DalGetDataChunksPerSecond = new PCID(304480705u);
			}
			return _As14DalGetDataChunksPerSecond;
		}
	}

	public static PCID As14DalGetDataChunksAverageDuration
	{
		get
		{
			if (_As14DalGetDataChunksAverageDuration == null)
			{
				_As14DalGetDataChunksAverageDuration = new PCID(883637654u);
			}
			return _As14DalGetDataChunksAverageDuration;
		}
	}

	public static PCID As14DalGetDataChunksAverageDurationBase
	{
		get
		{
			if (_As14DalGetDataChunksAverageDurationBase == null)
			{
				_As14DalGetDataChunksAverageDurationBase = new PCID(136349652u);
			}
			return _As14DalGetDataChunksAverageDurationBase;
		}
	}

	public static PCID As14DalInvalidListRequestsPerSecond
	{
		get
		{
			if (_As14DalInvalidListRequestsPerSecond == null)
			{
				_As14DalInvalidListRequestsPerSecond = new PCID(1805133923u);
			}
			return _As14DalInvalidListRequestsPerSecond;
		}
	}

	public static PCID As14DalUpdateConflictsPerSecond
	{
		get
		{
			if (_As14DalUpdateConflictsPerSecond == null)
			{
				_As14DalUpdateConflictsPerSecond = new PCID(1315631058u);
			}
			return _As14DalUpdateConflictsPerSecond;
		}
	}

	public static PCID As14DalUpdateAverageDuration
	{
		get
		{
			if (_As14DalUpdateAverageDuration == null)
			{
				_As14DalUpdateAverageDuration = new PCID(1390351303u);
			}
			return _As14DalUpdateAverageDuration;
		}
	}

	public static PCID As14DalUpdateAverageDurationBase
	{
		get
		{
			if (_As14DalUpdateAverageDurationBase == null)
			{
				_As14DalUpdateAverageDurationBase = new PCID(60819055u);
			}
			return _As14DalUpdateAverageDurationBase;
		}
	}

	public static PCID As14DalInsertAverageDuration
	{
		get
		{
			if (_As14DalInsertAverageDuration == null)
			{
				_As14DalInsertAverageDuration = new PCID(546284430u);
			}
			return _As14DalInsertAverageDuration;
		}
	}

	public static PCID As14DalInsertAverageDurationBase
	{
		get
		{
			if (_As14DalInsertAverageDurationBase == null)
			{
				_As14DalInsertAverageDurationBase = new PCID(1395088005u);
			}
			return _As14DalInsertAverageDurationBase;
		}
	}

	public static PCID As14DalDeleteAverageDuration
	{
		get
		{
			if (_As14DalDeleteAverageDuration == null)
			{
				_As14DalDeleteAverageDuration = new PCID(1391682619u);
			}
			return _As14DalDeleteAverageDuration;
		}
	}

	public static PCID As14DalDeleteAverageDurationBase
	{
		get
		{
			if (_As14DalDeleteAverageDurationBase == null)
			{
				_As14DalDeleteAverageDurationBase = new PCID(297009147u);
			}
			return _As14DalDeleteAverageDurationBase;
		}
	}

	public static PCID As14DscSelectRequestsPerSecond
	{
		get
		{
			if (_As14DscSelectRequestsPerSecond == null)
			{
				_As14DscSelectRequestsPerSecond = new PCID(1728582793u);
			}
			return _As14DscSelectRequestsPerSecond;
		}
	}

	public static PCID As14DscUpdateRequestsPerSecond
	{
		get
		{
			if (_As14DscUpdateRequestsPerSecond == null)
			{
				_As14DscUpdateRequestsPerSecond = new PCID(481485137u);
			}
			return _As14DscUpdateRequestsPerSecond;
		}
	}

	public static PCID As14DscInsertRequestsPerSecond
	{
		get
		{
			if (_As14DscInsertRequestsPerSecond == null)
			{
				_As14DscInsertRequestsPerSecond = new PCID(1395765663u);
			}
			return _As14DscInsertRequestsPerSecond;
		}
	}

	public static PCID As14DscDeleteRequestsPerSecond
	{
		get
		{
			if (_As14DscDeleteRequestsPerSecond == null)
			{
				_As14DscDeleteRequestsPerSecond = new PCID(1800336245u);
			}
			return _As14DscDeleteRequestsPerSecond;
		}
	}

	public static PCID As14DscSelectProcessingTimeAvg
	{
		get
		{
			if (_As14DscSelectProcessingTimeAvg == null)
			{
				_As14DscSelectProcessingTimeAvg = new PCID(1750144306u);
			}
			return _As14DscSelectProcessingTimeAvg;
		}
	}

	public static PCID As14DscSelectProcessingTimeAvgBase
	{
		get
		{
			if (_As14DscSelectProcessingTimeAvgBase == null)
			{
				_As14DscSelectProcessingTimeAvgBase = new PCID(1689881429u);
			}
			return _As14DscSelectProcessingTimeAvgBase;
		}
	}

	public static PCID As14DscUpdateProcessingTimeAvg
	{
		get
		{
			if (_As14DscUpdateProcessingTimeAvg == null)
			{
				_As14DscUpdateProcessingTimeAvg = new PCID(334225642u);
			}
			return _As14DscUpdateProcessingTimeAvg;
		}
	}

	public static PCID As14DscUpdateProcessingTimeAvgBase
	{
		get
		{
			if (_As14DscUpdateProcessingTimeAvgBase == null)
			{
				_As14DscUpdateProcessingTimeAvgBase = new PCID(1903076493u);
			}
			return _As14DscUpdateProcessingTimeAvgBase;
		}
	}

	public static PCID As14DscInsertProcessingTimeAvg
	{
		get
		{
			if (_As14DscInsertProcessingTimeAvg == null)
			{
				_As14DscInsertProcessingTimeAvg = new PCID(1550364710u);
			}
			return _As14DscInsertProcessingTimeAvg;
		}
	}

	public static PCID As14DscInsertProcessingTimeAvgBase
	{
		get
		{
			if (_As14DscInsertProcessingTimeAvgBase == null)
			{
				_As14DscInsertProcessingTimeAvgBase = new PCID(767639515u);
			}
			return _As14DscInsertProcessingTimeAvgBase;
		}
	}

	public static PCID As14DscDeleteProcessingTimeAvg
	{
		get
		{
			if (_As14DscDeleteProcessingTimeAvg == null)
			{
				_As14DscDeleteProcessingTimeAvg = new PCID(1679291086u);
			}
			return _As14DscDeleteProcessingTimeAvg;
		}
	}

	public static PCID As14DscDeleteProcessingTimeAvgBase
	{
		get
		{
			if (_As14DscDeleteProcessingTimeAvgBase == null)
			{
				_As14DscDeleteProcessingTimeAvgBase = new PCID(1997471348u);
			}
			return _As14DscDeleteProcessingTimeAvgBase;
		}
	}

	public static PCID As14DscSelectFailuresPerSecond
	{
		get
		{
			if (_As14DscSelectFailuresPerSecond == null)
			{
				_As14DscSelectFailuresPerSecond = new PCID(1023540336u);
			}
			return _As14DscSelectFailuresPerSecond;
		}
	}

	public static PCID As14DscUpdateFailuresPerSecond
	{
		get
		{
			if (_As14DscUpdateFailuresPerSecond == null)
			{
				_As14DscUpdateFailuresPerSecond = new PCID(1186662824u);
			}
			return _As14DscUpdateFailuresPerSecond;
		}
	}

	public static PCID As14DscInsertFailuresPerSecond
	{
		get
		{
			if (_As14DscInsertFailuresPerSecond == null)
			{
				_As14DscInsertFailuresPerSecond = new PCID(154687848u);
			}
			return _As14DscInsertFailuresPerSecond;
		}
	}

	public static PCID As14DscDeleteFailuresPerSecond
	{
		get
		{
			if (_As14DscDeleteFailuresPerSecond == null)
			{
				_As14DscDeleteFailuresPerSecond = new PCID(826743692u);
			}
			return _As14DscDeleteFailuresPerSecond;
		}
	}

	public static PCID As14ObjCompilationsTotal
	{
		get
		{
			if (_As14ObjCompilationsTotal == null)
			{
				_As14ObjCompilationsTotal = new PCID(596493204u);
			}
			return _As14ObjCompilationsTotal;
		}
	}

	public static PCID As14ObjCompilationsFailedTotal
	{
		get
		{
			if (_As14ObjCompilationsFailedTotal == null)
			{
				_As14ObjCompilationsFailedTotal = new PCID(1420465214u);
			}
			return _As14ObjCompilationsFailedTotal;
		}
	}

	public static PCID As14ObjCompilationsPerSecond
	{
		get
		{
			if (_As14ObjCompilationsPerSecond == null)
			{
				_As14ObjCompilationsPerSecond = new PCID(1339044882u);
			}
			return _As14ObjCompilationsPerSecond;
		}
	}

	public static PCID As14ObjCompilationsFailedPerSecond
	{
		get
		{
			if (_As14ObjCompilationsFailedPerSecond == null)
			{
				_As14ObjCompilationsFailedPerSecond = new PCID(1000402167u);
			}
			return _As14ObjCompilationsFailedPerSecond;
		}
	}

	public static PCID As14ObjCompilationAverageDuration
	{
		get
		{
			if (_As14ObjCompilationAverageDuration == null)
			{
				_As14ObjCompilationAverageDuration = new PCID(539491551u);
			}
			return _As14ObjCompilationAverageDuration;
		}
	}

	public static PCID As14ObjCompilationAverageDurationBase
	{
		get
		{
			if (_As14ObjCompilationAverageDurationBase == null)
			{
				_As14ObjCompilationAverageDurationBase = new PCID(337149468u);
			}
			return _As14ObjCompilationAverageDurationBase;
		}
	}

	public static PCID As14ObjUpdatesTotal
	{
		get
		{
			if (_As14ObjUpdatesTotal == null)
			{
				_As14ObjUpdatesTotal = new PCID(1939053520u);
			}
			return _As14ObjUpdatesTotal;
		}
	}

	public static PCID As14ObjServerUpdatesTotal
	{
		get
		{
			if (_As14ObjServerUpdatesTotal == null)
			{
				_As14ObjServerUpdatesTotal = new PCID(1242445894u);
			}
			return _As14ObjServerUpdatesTotal;
		}
	}

	public static PCID As14ObjUpdatesFailedTotal
	{
		get
		{
			if (_As14ObjUpdatesFailedTotal == null)
			{
				_As14ObjUpdatesFailedTotal = new PCID(545353060u);
			}
			return _As14ObjUpdatesFailedTotal;
		}
	}

	public static PCID As14ObjUpdatesPerSecond
	{
		get
		{
			if (_As14ObjUpdatesPerSecond == null)
			{
				_As14ObjUpdatesPerSecond = new PCID(1939750945u);
			}
			return _As14ObjUpdatesPerSecond;
		}
	}

	public static PCID As14ObjServerUpdatesPerSecond
	{
		get
		{
			if (_As14ObjServerUpdatesPerSecond == null)
			{
				_As14ObjServerUpdatesPerSecond = new PCID(288980635u);
			}
			return _As14ObjServerUpdatesPerSecond;
		}
	}

	public static PCID As14ObjUpdatesFailedPerSecond
	{
		get
		{
			if (_As14ObjUpdatesFailedPerSecond == null)
			{
				_As14ObjUpdatesFailedPerSecond = new PCID(1185894931u);
			}
			return _As14ObjUpdatesFailedPerSecond;
		}
	}

	public static PCID As14ObjInsertsTotal
	{
		get
		{
			if (_As14ObjInsertsTotal == null)
			{
				_As14ObjInsertsTotal = new PCID(807901908u);
			}
			return _As14ObjInsertsTotal;
		}
	}

	public static PCID As14ObjInsertsFailedTotal
	{
		get
		{
			if (_As14ObjInsertsFailedTotal == null)
			{
				_As14ObjInsertsFailedTotal = new PCID(1546639808u);
			}
			return _As14ObjInsertsFailedTotal;
		}
	}

	public static PCID As14ObjInsertsPerSecond
	{
		get
		{
			if (_As14ObjInsertsPerSecond == null)
			{
				_As14ObjInsertsPerSecond = new PCID(145933120u);
			}
			return _As14ObjInsertsPerSecond;
		}
	}

	public static PCID As14ObjInsertsFailedPerSecond
	{
		get
		{
			if (_As14ObjInsertsFailedPerSecond == null)
			{
				_As14ObjInsertsFailedPerSecond = new PCID(371142301u);
			}
			return _As14ObjInsertsFailedPerSecond;
		}
	}

	public static PCID As14ObjDeletesTotal
	{
		get
		{
			if (_As14ObjDeletesTotal == null)
			{
				_As14ObjDeletesTotal = new PCID(864071237u);
			}
			return _As14ObjDeletesTotal;
		}
	}

	public static PCID As14ObjDeletesPerSecond
	{
		get
		{
			if (_As14ObjDeletesPerSecond == null)
			{
				_As14ObjDeletesPerSecond = new PCID(1199427118u);
			}
			return _As14ObjDeletesPerSecond;
		}
	}

	public static PCID As14QpActiveGetDataRequests
	{
		get
		{
			if (_As14QpActiveGetDataRequests == null)
			{
				_As14QpActiveGetDataRequests = new PCID(1943466450u);
			}
			return _As14QpActiveGetDataRequests;
		}
	}

	public static PCID As14QpActiveGetMetaDataRequests
	{
		get
		{
			if (_As14QpActiveGetMetaDataRequests == null)
			{
				_As14QpActiveGetMetaDataRequests = new PCID(10965793u);
			}
			return _As14QpActiveGetMetaDataRequests;
		}
	}

	public static PCID As14QpActiveInsertRequests
	{
		get
		{
			if (_As14QpActiveInsertRequests == null)
			{
				_As14QpActiveInsertRequests = new PCID(1502836812u);
			}
			return _As14QpActiveInsertRequests;
		}
	}

	public static PCID As14QpActiveDeleteRequests
	{
		get
		{
			if (_As14QpActiveDeleteRequests == null)
			{
				_As14QpActiveDeleteRequests = new PCID(1829095527u);
			}
			return _As14QpActiveDeleteRequests;
		}
	}

	public static PCID As14QpActiveUpdateRequests
	{
		get
		{
			if (_As14QpActiveUpdateRequests == null)
			{
				_As14QpActiveUpdateRequests = new PCID(1491074301u);
			}
			return _As14QpActiveUpdateRequests;
		}
	}

	public static PCID As14QpGetDataPerSecond
	{
		get
		{
			if (_As14QpGetDataPerSecond == null)
			{
				_As14QpGetDataPerSecond = new PCID(1984142054u);
			}
			return _As14QpGetDataPerSecond;
		}
	}

	public static PCID As14QpGetMetaDataPerSecond
	{
		get
		{
			if (_As14QpGetMetaDataPerSecond == null)
			{
				_As14QpGetMetaDataPerSecond = new PCID(580664689u);
			}
			return _As14QpGetMetaDataPerSecond;
		}
	}

	public static PCID As14QpCompilationsPerSecond
	{
		get
		{
			if (_As14QpCompilationsPerSecond == null)
			{
				_As14QpCompilationsPerSecond = new PCID(1554995794u);
			}
			return _As14QpCompilationsPerSecond;
		}
	}

	public static PCID As14QpCompilationAverageDuration
	{
		get
		{
			if (_As14QpCompilationAverageDuration == null)
			{
				_As14QpCompilationAverageDuration = new PCID(40956866u);
			}
			return _As14QpCompilationAverageDuration;
		}
	}

	public static PCID As14QpCompilationAverageDurationBase
	{
		get
		{
			if (_As14QpCompilationAverageDurationBase == null)
			{
				_As14QpCompilationAverageDurationBase = new PCID(2006748308u);
			}
			return _As14QpCompilationAverageDurationBase;
		}
	}

	public static PCID As14QpStorageReadsPerSecond
	{
		get
		{
			if (_As14QpStorageReadsPerSecond == null)
			{
				_As14QpStorageReadsPerSecond = new PCID(395012577u);
			}
			return _As14QpStorageReadsPerSecond;
		}
	}

	public static PCID As14QpStorageWritesPerSecond
	{
		get
		{
			if (_As14QpStorageWritesPerSecond == null)
			{
				_As14QpStorageWritesPerSecond = new PCID(769902795u);
			}
			return _As14QpStorageWritesPerSecond;
		}
	}

	public static PCID As14QpStorageReadDuration
	{
		get
		{
			if (_As14QpStorageReadDuration == null)
			{
				_As14QpStorageReadDuration = new PCID(1826437853u);
			}
			return _As14QpStorageReadDuration;
		}
	}

	public static PCID As14QpStorageReadDurationBase
	{
		get
		{
			if (_As14QpStorageReadDurationBase == null)
			{
				_As14QpStorageReadDurationBase = new PCID(1997665177u);
			}
			return _As14QpStorageReadDurationBase;
		}
	}

	public static PCID As14QpStorageWriteDuration
	{
		get
		{
			if (_As14QpStorageWriteDuration == null)
			{
				_As14QpStorageWriteDuration = new PCID(251854988u);
			}
			return _As14QpStorageWriteDuration;
		}
	}

	public static PCID As14QpStorageWriteDurationBase
	{
		get
		{
			if (_As14QpStorageWriteDurationBase == null)
			{
				_As14QpStorageWriteDurationBase = new PCID(702480703u);
			}
			return _As14QpStorageWriteDurationBase;
		}
	}

	public static PCID As14QpExecAverageDuration
	{
		get
		{
			if (_As14QpExecAverageDuration == null)
			{
				_As14QpExecAverageDuration = new PCID(1736847802u);
			}
			return _As14QpExecAverageDuration;
		}
	}

	public static PCID As14QpExecAverageDurationBase
	{
		get
		{
			if (_As14QpExecAverageDurationBase == null)
			{
				_As14QpExecAverageDurationBase = new PCID(609467368u);
			}
			return _As14QpExecAverageDurationBase;
		}
	}

	public static PCID As14QpMetaDataCacheHitsRatio
	{
		get
		{
			if (_As14QpMetaDataCacheHitsRatio == null)
			{
				_As14QpMetaDataCacheHitsRatio = new PCID(1355896045u);
			}
			return _As14QpMetaDataCacheHitsRatio;
		}
	}

	public static PCID As14QpMetaDataCacheHitsRatioBase
	{
		get
		{
			if (_As14QpMetaDataCacheHitsRatioBase == null)
			{
				_As14QpMetaDataCacheHitsRatioBase = new PCID(1527945734u);
			}
			return _As14QpMetaDataCacheHitsRatioBase;
		}
	}

	public static PCID As14QpMetaDataCacheHitsPerSecond
	{
		get
		{
			if (_As14QpMetaDataCacheHitsPerSecond == null)
			{
				_As14QpMetaDataCacheHitsPerSecond = new PCID(1786967954u);
			}
			return _As14QpMetaDataCacheHitsPerSecond;
		}
	}

	public static PCID As14QpMetaDataCacheMissRatio
	{
		get
		{
			if (_As14QpMetaDataCacheMissRatio == null)
			{
				_As14QpMetaDataCacheMissRatio = new PCID(1789327735u);
			}
			return _As14QpMetaDataCacheMissRatio;
		}
	}

	public static PCID As14QpMetaDataCacheMissRatioBase
	{
		get
		{
			if (_As14QpMetaDataCacheMissRatioBase == null)
			{
				_As14QpMetaDataCacheMissRatioBase = new PCID(1523251920u);
			}
			return _As14QpMetaDataCacheMissRatioBase;
		}
	}

	public static PCID As14QpMetaDataCacheMissesPerSecond
	{
		get
		{
			if (_As14QpMetaDataCacheMissesPerSecond == null)
			{
				_As14QpMetaDataCacheMissesPerSecond = new PCID(1221298330u);
			}
			return _As14QpMetaDataCacheMissesPerSecond;
		}
	}

	public static PCID As14DfwpRequestsPerSecond
	{
		get
		{
			if (_As14DfwpRequestsPerSecond == null)
			{
				_As14DfwpRequestsPerSecond = new PCID(791355988u);
			}
			return _As14DfwpRequestsPerSecond;
		}
	}

	public static PCID As14DfwpRequestProcessingTimeAvg
	{
		get
		{
			if (_As14DfwpRequestProcessingTimeAvg == null)
			{
				_As14DfwpRequestProcessingTimeAvg = new PCID(2020322990u);
			}
			return _As14DfwpRequestProcessingTimeAvg;
		}
	}

	public static PCID As14DfwpRequestProcessingTimeAvgBase
	{
		get
		{
			if (_As14DfwpRequestProcessingTimeAvgBase == null)
			{
				_As14DfwpRequestProcessingTimeAvgBase = new PCID(1882984096u);
			}
			return _As14DfwpRequestProcessingTimeAvgBase;
		}
	}

	public static PCID As14FrmOpRequestProcessingTimeAvg
	{
		get
		{
			if (_As14FrmOpRequestProcessingTimeAvg == null)
			{
				_As14FrmOpRequestProcessingTimeAvg = new PCID(1030497367u);
			}
			return _As14FrmOpRequestProcessingTimeAvg;
		}
	}

	public static PCID As14FrmOpRequestProcessingTimeAvgBase
	{
		get
		{
			if (_As14FrmOpRequestProcessingTimeAvgBase == null)
			{
				_As14FrmOpRequestProcessingTimeAvgBase = new PCID(1608327310u);
			}
			return _As14FrmOpRequestProcessingTimeAvgBase;
		}
	}

	public static PCID As14FrmOpGetDataTimeAvg
	{
		get
		{
			if (_As14FrmOpGetDataTimeAvg == null)
			{
				_As14FrmOpGetDataTimeAvg = new PCID(2127314654u);
			}
			return _As14FrmOpGetDataTimeAvg;
		}
	}

	public static PCID As14FrmOpGetDataTimeAvgBase
	{
		get
		{
			if (_As14FrmOpGetDataTimeAvgBase == null)
			{
				_As14FrmOpGetDataTimeAvgBase = new PCID(749974593u);
			}
			return _As14FrmOpGetDataTimeAvgBase;
		}
	}

	public static PCID As14FrmOpInsertRecordTimeAvg
	{
		get
		{
			if (_As14FrmOpInsertRecordTimeAvg == null)
			{
				_As14FrmOpInsertRecordTimeAvg = new PCID(1142936162u);
			}
			return _As14FrmOpInsertRecordTimeAvg;
		}
	}

	public static PCID As14FrmOpInsertRecordTimeAvgBase
	{
		get
		{
			if (_As14FrmOpInsertRecordTimeAvgBase == null)
			{
				_As14FrmOpInsertRecordTimeAvgBase = new PCID(1838984395u);
			}
			return _As14FrmOpInsertRecordTimeAvgBase;
		}
	}

	public static PCID As14FrmOpUpdateRecordTimeAvg
	{
		get
		{
			if (_As14FrmOpUpdateRecordTimeAvg == null)
			{
				_As14FrmOpUpdateRecordTimeAvg = new PCID(357867539u);
			}
			return _As14FrmOpUpdateRecordTimeAvg;
		}
	}

	public static PCID As14FrmOpUpdateRecordTimeAvgBase
	{
		get
		{
			if (_As14FrmOpUpdateRecordTimeAvgBase == null)
			{
				_As14FrmOpUpdateRecordTimeAvgBase = new PCID(572521477u);
			}
			return _As14FrmOpUpdateRecordTimeAvgBase;
		}
	}

	public static PCID As14FrmOpDeleteRecordTimeAvg
	{
		get
		{
			if (_As14FrmOpDeleteRecordTimeAvg == null)
			{
				_As14FrmOpDeleteRecordTimeAvg = new PCID(1634688916u);
			}
			return _As14FrmOpDeleteRecordTimeAvg;
		}
	}

	public static PCID As14FrmOpDeleteRecordTimeAvgBase
	{
		get
		{
			if (_As14FrmOpDeleteRecordTimeAvgBase == null)
			{
				_As14FrmOpDeleteRecordTimeAvgBase = new PCID(1441000993u);
			}
			return _As14FrmOpDeleteRecordTimeAvgBase;
		}
	}

	public static PCID As14MacrosRunning
	{
		get
		{
			if (_As14MacrosRunning == null)
			{
				_As14MacrosRunning = new PCID(1257310363u);
			}
			return _As14MacrosRunning;
		}
	}

	public static PCID As14MacrosFailingPerSecond
	{
		get
		{
			if (_As14MacrosFailingPerSecond == null)
			{
				_As14MacrosFailingPerSecond = new PCID(516789309u);
			}
			return _As14MacrosFailingPerSecond;
		}
	}

	public static PCID As14MacroTotalTimeAvg
	{
		get
		{
			if (_As14MacroTotalTimeAvg == null)
			{
				_As14MacroTotalTimeAvg = new PCID(1522435055u);
			}
			return _As14MacroTotalTimeAvg;
		}
	}

	public static PCID As14MacroTotalTimeAvgBase
	{
		get
		{
			if (_As14MacroTotalTimeAvgBase == null)
			{
				_As14MacroTotalTimeAvgBase = new PCID(1165124836u);
			}
			return _As14MacroTotalTimeAvgBase;
		}
	}

	public static PCID As14MacroExecutionTimeAvg
	{
		get
		{
			if (_As14MacroExecutionTimeAvg == null)
			{
				_As14MacroExecutionTimeAvg = new PCID(1000020568u);
			}
			return _As14MacroExecutionTimeAvg;
		}
	}

	public static PCID As14MacroExecutionTimeAvgBase
	{
		get
		{
			if (_As14MacroExecutionTimeAvgBase == null)
			{
				_As14MacroExecutionTimeAvgBase = new PCID(572943949u);
			}
			return _As14MacroExecutionTimeAvgBase;
		}
	}

	public static PCID As14AdsOpenSessionTimeAvg
	{
		get
		{
			if (_As14AdsOpenSessionTimeAvg == null)
			{
				_As14AdsOpenSessionTimeAvg = new PCID(1392512069u);
			}
			return _As14AdsOpenSessionTimeAvg;
		}
	}

	public static PCID As14AdsOpenSessionTimeAvgBase
	{
		get
		{
			if (_As14AdsOpenSessionTimeAvgBase == null)
			{
				_As14AdsOpenSessionTimeAvgBase = new PCID(601254479u);
			}
			return _As14AdsOpenSessionTimeAvgBase;
		}
	}

	public static PCID As14AdsOpenResultSetTimeAvg
	{
		get
		{
			if (_As14AdsOpenResultSetTimeAvg == null)
			{
				_As14AdsOpenResultSetTimeAvg = new PCID(1934117354u);
			}
			return _As14AdsOpenResultSetTimeAvg;
		}
	}

	public static PCID As14AdsOpenResultSetTimeAvgBase
	{
		get
		{
			if (_As14AdsOpenResultSetTimeAvgBase == null)
			{
				_As14AdsOpenResultSetTimeAvgBase = new PCID(314062752u);
			}
			return _As14AdsOpenResultSetTimeAvgBase;
		}
	}

	public static PCID As14AdsGetCacheDataTimeAvg
	{
		get
		{
			if (_As14AdsGetCacheDataTimeAvg == null)
			{
				_As14AdsGetCacheDataTimeAvg = new PCID(1987623037u);
			}
			return _As14AdsGetCacheDataTimeAvg;
		}
	}

	public static PCID As14AdsGetCacheDataTimeAvgBase
	{
		get
		{
			if (_As14AdsGetCacheDataTimeAvgBase == null)
			{
				_As14AdsGetCacheDataTimeAvgBase = new PCID(516658845u);
			}
			return _As14AdsGetCacheDataTimeAvgBase;
		}
	}

	public static PCID As14AdsActiveRequests
	{
		get
		{
			if (_As14AdsActiveRequests == null)
			{
				_As14AdsActiveRequests = new PCID(526332704u);
			}
			return _As14AdsActiveRequests;
		}
	}

	public static PCID As14AdsActiveSessions
	{
		get
		{
			if (_As14AdsActiveSessions == null)
			{
				_As14AdsActiveSessions = new PCID(428537814u);
			}
			return _As14AdsActiveSessions;
		}
	}

	public static PCID As14AdsRequestTimeAvg
	{
		get
		{
			if (_As14AdsRequestTimeAvg == null)
			{
				_As14AdsRequestTimeAvg = new PCID(1477022639u);
			}
			return _As14AdsRequestTimeAvg;
		}
	}

	public static PCID As14AdsRequestTimeAvgBase
	{
		get
		{
			if (_As14AdsRequestTimeAvgBase == null)
			{
				_As14AdsRequestTimeAvgBase = new PCID(1353039755u);
			}
			return _As14AdsRequestTimeAvgBase;
		}
	}

	public static PCID As14AdsSessionTimeAvg
	{
		get
		{
			if (_As14AdsSessionTimeAvg == null)
			{
				_As14AdsSessionTimeAvg = new PCID(574590860u);
			}
			return _As14AdsSessionTimeAvg;
		}
	}

	public static PCID As14AdsSessionTimeAvgBase
	{
		get
		{
			if (_As14AdsSessionTimeAvgBase == null)
			{
				_As14AdsSessionTimeAvgBase = new PCID(1168457839u);
			}
			return _As14AdsSessionTimeAvgBase;
		}
	}

	public static PCID As14AdsNumberOfRowsAvg
	{
		get
		{
			if (_As14AdsNumberOfRowsAvg == null)
			{
				_As14AdsNumberOfRowsAvg = new PCID(2141309723u);
			}
			return _As14AdsNumberOfRowsAvg;
		}
	}

	public static PCID As14AdsNumberOfRowsAvgBase
	{
		get
		{
			if (_As14AdsNumberOfRowsAvgBase == null)
			{
				_As14AdsNumberOfRowsAvgBase = new PCID(1164343220u);
			}
			return _As14AdsNumberOfRowsAvgBase;
		}
	}

	public static PCID As14AdsNumberOfColumnsAvg
	{
		get
		{
			if (_As14AdsNumberOfColumnsAvg == null)
			{
				_As14AdsNumberOfColumnsAvg = new PCID(130700747u);
			}
			return _As14AdsNumberOfColumnsAvg;
		}
	}

	public static PCID As14AdsNumberOfColumnsAvgBase
	{
		get
		{
			if (_As14AdsNumberOfColumnsAvgBase == null)
			{
				_As14AdsNumberOfColumnsAvgBase = new PCID(678103875u);
			}
			return _As14AdsNumberOfColumnsAvgBase;
		}
	}

	public static PCID CmsInstanceCacheHit_Rate
	{
		get
		{
			if (_CmsInstanceCacheHit_Rate == null)
			{
				_CmsInstanceCacheHit_Rate = new PCID(1562653487u);
			}
			return _CmsInstanceCacheHit_Rate;
		}
	}

	public static PCID CmsInstanceCacheHit_Count
	{
		get
		{
			if (_CmsInstanceCacheHit_Count == null)
			{
				_CmsInstanceCacheHit_Count = new PCID(40330606u);
			}
			return _CmsInstanceCacheHit_Count;
		}
	}

	public static PCID CmsInstanceCacheMiss_Rate
	{
		get
		{
			if (_CmsInstanceCacheMiss_Rate == null)
			{
				_CmsInstanceCacheMiss_Rate = new PCID(291098685u);
			}
			return _CmsInstanceCacheMiss_Rate;
		}
	}

	public static PCID CmsInstanceCacheMiss_Count
	{
		get
		{
			if (_CmsInstanceCacheMiss_Count == null)
			{
				_CmsInstanceCacheMiss_Count = new PCID(2139373555u);
			}
			return _CmsInstanceCacheMiss_Count;
		}
	}

	public static PCID CmsInstanceCacheHit_Ratio
	{
		get
		{
			if (_CmsInstanceCacheHit_Ratio == null)
			{
				_CmsInstanceCacheHit_Ratio = new PCID(1834495326u);
			}
			return _CmsInstanceCacheHit_Ratio;
		}
	}

	public static PCID CmsInstanceCacheHitRatio_RawBase
	{
		get
		{
			if (_CmsInstanceCacheHitRatio_RawBase == null)
			{
				_CmsInstanceCacheHitRatio_RawBase = new PCID(1819379728u);
			}
			return _CmsInstanceCacheHitRatio_RawBase;
		}
	}

	public static PCID CmsInstanceCache_Count
	{
		get
		{
			if (_CmsInstanceCache_Count == null)
			{
				_CmsInstanceCache_Count = new PCID(1053374175u);
			}
			return _CmsInstanceCache_Count;
		}
	}

	public static PCID CmsInstanceCacheTotalAdds_Count
	{
		get
		{
			if (_CmsInstanceCacheTotalAdds_Count == null)
			{
				_CmsInstanceCacheTotalAdds_Count = new PCID(765400073u);
			}
			return _CmsInstanceCacheTotalAdds_Count;
		}
	}

	public static PCID CmsInstanceCacheTotalCompacts_Count
	{
		get
		{
			if (_CmsInstanceCacheTotalCompacts_Count == null)
			{
				_CmsInstanceCacheTotalCompacts_Count = new PCID(755027085u);
			}
			return _CmsInstanceCacheTotalCompacts_Count;
		}
	}

	public static PCID CmsInstanceCacheTotalFlushes_Count
	{
		get
		{
			if (_CmsInstanceCacheTotalFlushes_Count == null)
			{
				_CmsInstanceCacheTotalFlushes_Count = new PCID(89583612u);
			}
			return _CmsInstanceCacheTotalFlushes_Count;
		}
	}

	public static PCID CmsInstanceCacheFlush_Rate
	{
		get
		{
			if (_CmsInstanceCacheFlush_Rate == null)
			{
				_CmsInstanceCacheFlush_Rate = new PCID(994731277u);
			}
			return _CmsInstanceCacheFlush_Rate;
		}
	}

	public static PCID CmsInstanceCacheTotalDiscards_Count
	{
		get
		{
			if (_CmsInstanceCacheTotalDiscards_Count == null)
			{
				_CmsInstanceCacheTotalDiscards_Count = new PCID(1646565890u);
			}
			return _CmsInstanceCacheTotalDiscards_Count;
		}
	}

	public static PCID CmsInstanceBlobCacheTotalCompacts_Count
	{
		get
		{
			if (_CmsInstanceBlobCacheTotalCompacts_Count == null)
			{
				_CmsInstanceBlobCacheTotalCompacts_Count = new PCID(1380207711u);
			}
			return _CmsInstanceBlobCacheTotalCompacts_Count;
		}
	}

	public static PCID CmsInstanceBlobCacheTotalDiskSize_Count
	{
		get
		{
			if (_CmsInstanceBlobCacheTotalDiskSize_Count == null)
			{
				_CmsInstanceBlobCacheTotalDiskSize_Count = new PCID(1807494387u);
			}
			return _CmsInstanceBlobCacheTotalDiskSize_Count;
		}
	}

	public static PCID CmsInstanceBlobCacheTotalDiscards_Count
	{
		get
		{
			if (_CmsInstanceBlobCacheTotalDiscards_Count == null)
			{
				_CmsInstanceBlobCacheTotalDiscards_Count = new PCID(492837586u);
			}
			return _CmsInstanceBlobCacheTotalDiscards_Count;
		}
	}

	public static PCID CmsInstanceBlobCacheFillRatio
	{
		get
		{
			if (_CmsInstanceBlobCacheFillRatio == null)
			{
				_CmsInstanceBlobCacheFillRatio = new PCID(640251643u);
			}
			return _CmsInstanceBlobCacheFillRatio;
		}
	}

	public static PCID CmsInstanceBlobCacheFillRatio_RawBase
	{
		get
		{
			if (_CmsInstanceBlobCacheFillRatio_RawBase == null)
			{
				_CmsInstanceBlobCacheFillRatio_RawBase = new PCID(1582010940u);
			}
			return _CmsInstanceBlobCacheFillRatio_RawBase;
		}
	}

	public static PCID CmsInstanceBlobCacheTotalFlushes_Count
	{
		get
		{
			if (_CmsInstanceBlobCacheTotalFlushes_Count == null)
			{
				_CmsInstanceBlobCacheTotalFlushes_Count = new PCID(1311353655u);
			}
			return _CmsInstanceBlobCacheTotalFlushes_Count;
		}
	}

	public static PCID CmsInstanceBlobCacheFlush_Rate
	{
		get
		{
			if (_CmsInstanceBlobCacheFlush_Rate == null)
			{
				_CmsInstanceBlobCacheFlush_Rate = new PCID(1291050529u);
			}
			return _CmsInstanceBlobCacheFlush_Rate;
		}
	}

	public static PCID CmsInstanceBlobCacheHit_Rate
	{
		get
		{
			if (_CmsInstanceBlobCacheHit_Rate == null)
			{
				_CmsInstanceBlobCacheHit_Rate = new PCID(1586513047u);
			}
			return _CmsInstanceBlobCacheHit_Rate;
		}
	}

	public static PCID CmsInstanceBlobCacheHit_Count
	{
		get
		{
			if (_CmsInstanceBlobCacheHit_Count == null)
			{
				_CmsInstanceBlobCacheHit_Count = new PCID(1240408931u);
			}
			return _CmsInstanceBlobCacheHit_Count;
		}
	}

	public static PCID CmsInstanceBlobCacheMiss_Rate
	{
		get
		{
			if (_CmsInstanceBlobCacheMiss_Rate == null)
			{
				_CmsInstanceBlobCacheMiss_Rate = new PCID(1523684914u);
			}
			return _CmsInstanceBlobCacheMiss_Rate;
		}
	}

	public static PCID CmsInstanceBlobCacheMiss_Count
	{
		get
		{
			if (_CmsInstanceBlobCacheMiss_Count == null)
			{
				_CmsInstanceBlobCacheMiss_Count = new PCID(138249439u);
			}
			return _CmsInstanceBlobCacheMiss_Count;
		}
	}

	public static PCID CmsInstanceBlobCacheHit_Ratio
	{
		get
		{
			if (_CmsInstanceBlobCacheHit_Ratio == null)
			{
				_CmsInstanceBlobCacheHit_Ratio = new PCID(651193169u);
			}
			return _CmsInstanceBlobCacheHit_Ratio;
		}
	}

	public static PCID CmsInstanceBlobCacheHitRatio_RawBase
	{
		get
		{
			if (_CmsInstanceBlobCacheHitRatio_RawBase == null)
			{
				_CmsInstanceBlobCacheHitRatio_RawBase = new PCID(2071870617u);
			}
			return _CmsInstanceBlobCacheHitRatio_RawBase;
		}
	}

	public static PCID CmsInstanceBlobCacheTotalAdds_Count
	{
		get
		{
			if (_CmsInstanceBlobCacheTotalAdds_Count == null)
			{
				_CmsInstanceBlobCacheTotalAdds_Count = new PCID(646454201u);
			}
			return _CmsInstanceBlobCacheTotalAdds_Count;
		}
	}

	public static PCID CmsInstanceBlobCacheTotalIndexWrites_Count
	{
		get
		{
			if (_CmsInstanceBlobCacheTotalIndexWrites_Count == null)
			{
				_CmsInstanceBlobCacheTotalIndexWrites_Count = new PCID(653285412u);
			}
			return _CmsInstanceBlobCacheTotalIndexWrites_Count;
		}
	}

	public static PCID CmsInstanceBlobCache_Count
	{
		get
		{
			if (_CmsInstanceBlobCache_Count == null)
			{
				_CmsInstanceBlobCache_Count = new PCID(1166095707u);
			}
			return _CmsInstanceBlobCache_Count;
		}
	}

	public static PCID CmsInstanceInProgressBlobCache_Count
	{
		get
		{
			if (_CmsInstanceInProgressBlobCache_Count == null)
			{
				_CmsInstanceInProgressBlobCache_Count = new PCID(879040065u);
			}
			return _CmsInstanceInProgressBlobCache_Count;
		}
	}

	public static PCID CmsInstanceBlobCacheOldCacheFolders_Count
	{
		get
		{
			if (_CmsInstanceBlobCacheOldCacheFolders_Count == null)
			{
				_CmsInstanceBlobCacheOldCacheFolders_Count = new PCID(32740591u);
			}
			return _CmsInstanceBlobCacheOldCacheFolders_Count;
		}
	}

	public static PCID CmsInstanceBlobCacheAvgJSCSSRequestTime_AverageTimer
	{
		get
		{
			if (_CmsInstanceBlobCacheAvgJSCSSRequestTime_AverageTimer == null)
			{
				_CmsInstanceBlobCacheAvgJSCSSRequestTime_AverageTimer = new PCID(2141428829u);
			}
			return _CmsInstanceBlobCacheAvgJSCSSRequestTime_AverageTimer;
		}
	}

	public static PCID CmsInstanceBlobCacheCurrentRequests_RawCount
	{
		get
		{
			if (_CmsInstanceBlobCacheCurrentRequests_RawCount == null)
			{
				_CmsInstanceBlobCacheCurrentRequests_RawCount = new PCID(653752101u);
			}
			return _CmsInstanceBlobCacheCurrentRequests_RawCount;
		}
	}

	public static PCID CmsInstanceBlobCacheAvgJSCSSRequestTime_AverageBase
	{
		get
		{
			if (_CmsInstanceBlobCacheAvgJSCSSRequestTime_AverageBase == null)
			{
				_CmsInstanceBlobCacheAvgJSCSSRequestTime_AverageBase = new PCID(928614159u);
			}
			return _CmsInstanceBlobCacheAvgJSCSSRequestTime_AverageBase;
		}
	}

	public static PCID CmsMigrationRequest_Count
	{
		get
		{
			if (_CmsMigrationRequest_Count == null)
			{
				_CmsMigrationRequest_Count = new PCID(2046320376u);
			}
			return _CmsMigrationRequest_Count;
		}
	}

	public static PCID CmsMigrationRequest_Rate
	{
		get
		{
			if (_CmsMigrationRequest_Rate == null)
			{
				_CmsMigrationRequest_Rate = new PCID(1398778898u);
			}
			return _CmsMigrationRequest_Rate;
		}
	}

	public static PCID DlcRecordsExpired_Total
	{
		get
		{
			if (_DlcRecordsExpired_Total == null)
			{
				_DlcRecordsExpired_Total = new PCID(1468115000u);
			}
			return _DlcRecordsExpired_Total;
		}
	}

	public static PCID DlcRecordsExpiredRate_RawFraction
	{
		get
		{
			if (_DlcRecordsExpiredRate_RawFraction == null)
			{
				_DlcRecordsExpiredRate_RawFraction = new PCID(18137607u);
			}
			return _DlcRecordsExpiredRate_RawFraction;
		}
	}

	public static PCID DlcRecordsExpiredRate_RawFractionBase
	{
		get
		{
			if (_DlcRecordsExpiredRate_RawFractionBase == null)
			{
				_DlcRecordsExpiredRate_RawFractionBase = new PCID(1172344625u);
			}
			return _DlcRecordsExpiredRate_RawFractionBase;
		}
	}

	public static PCID DlcHoldsProcessed_Total
	{
		get
		{
			if (_DlcHoldsProcessed_Total == null)
			{
				_DlcHoldsProcessed_Total = new PCID(1588715187u);
			}
			return _DlcHoldsProcessed_Total;
		}
	}

	public static PCID DlcSearchandProcessed_Total
	{
		get
		{
			if (_DlcSearchandProcessed_Total == null)
			{
				_DlcSearchandProcessed_Total = new PCID(759958829u);
			}
			return _DlcSearchandProcessed_Total;
		}
	}

	public static PCID DlcRecordsProcessed_Total
	{
		get
		{
			if (_DlcRecordsProcessed_Total == null)
			{
				_DlcRecordsProcessed_Total = new PCID(644491331u);
			}
			return _DlcRecordsProcessed_Total;
		}
	}

	public static PCID DlcRecordsProcessed_RawFraction
	{
		get
		{
			if (_DlcRecordsProcessed_RawFraction == null)
			{
				_DlcRecordsProcessed_RawFraction = new PCID(924026185u);
			}
			return _DlcRecordsProcessed_RawFraction;
		}
	}

	public static PCID DlcRecordsProcessed_RawFractionBase
	{
		get
		{
			if (_DlcRecordsProcessed_RawFractionBase == null)
			{
				_DlcRecordsProcessed_RawFractionBase = new PCID(1266343329u);
			}
			return _DlcRecordsProcessed_RawFractionBase;
		}
	}

	public static PCID DlcSearchandProcessedRate_RawFraction
	{
		get
		{
			if (_DlcSearchandProcessedRate_RawFraction == null)
			{
				_DlcSearchandProcessedRate_RawFraction = new PCID(1705345941u);
			}
			return _DlcSearchandProcessedRate_RawFraction;
		}
	}

	public static PCID DlcSearchandProcessedRate_RawFractionBase
	{
		get
		{
			if (_DlcSearchandProcessedRate_RawFractionBase == null)
			{
				_DlcSearchandProcessedRate_RawFractionBase = new PCID(1846238005u);
			}
			return _DlcSearchandProcessedRate_RawFractionBase;
		}
	}

	public static PCID TotalProcessingTimePerSyncRequest
	{
		get
		{
			if (_TotalProcessingTimePerSyncRequest == null)
			{
				_TotalProcessingTimePerSyncRequest = new PCID(943405735u);
			}
			return _TotalProcessingTimePerSyncRequest;
		}
	}

	public static PCID TotalProcessingTimePerSyncRequestBase
	{
		get
		{
			if (_TotalProcessingTimePerSyncRequestBase == null)
			{
				_TotalProcessingTimePerSyncRequestBase = new PCID(1856771193u);
			}
			return _TotalProcessingTimePerSyncRequestBase;
		}
	}

	public static PCID ExecutionDelayTimePerSyncRequest
	{
		get
		{
			if (_ExecutionDelayTimePerSyncRequest == null)
			{
				_ExecutionDelayTimePerSyncRequest = new PCID(1946428624u);
			}
			return _ExecutionDelayTimePerSyncRequest;
		}
	}

	public static PCID ExecutionDelayTimePerSyncRequestBase
	{
		get
		{
			if (_ExecutionDelayTimePerSyncRequestBase == null)
			{
				_ExecutionDelayTimePerSyncRequestBase = new PCID(1938119616u);
			}
			return _ExecutionDelayTimePerSyncRequestBase;
		}
	}

	public static PCID InitializationTimePerSyncRequest
	{
		get
		{
			if (_InitializationTimePerSyncRequest == null)
			{
				_InitializationTimePerSyncRequest = new PCID(1948494425u);
			}
			return _InitializationTimePerSyncRequest;
		}
	}

	public static PCID InitializationTimePerSyncRequestBase
	{
		get
		{
			if (_InitializationTimePerSyncRequestBase == null)
			{
				_InitializationTimePerSyncRequestBase = new PCID(1702440814u);
			}
			return _InitializationTimePerSyncRequestBase;
		}
	}

	public static PCID TenantInfoProcessingTimePerSyncRequest
	{
		get
		{
			if (_TenantInfoProcessingTimePerSyncRequest == null)
			{
				_TenantInfoProcessingTimePerSyncRequest = new PCID(1508312750u);
			}
			return _TenantInfoProcessingTimePerSyncRequest;
		}
	}

	public static PCID TenantInfoProcessingTimePerSyncRequestBase
	{
		get
		{
			if (_TenantInfoProcessingTimePerSyncRequestBase == null)
			{
				_TenantInfoProcessingTimePerSyncRequestBase = new PCID(1866408924u);
			}
			return _TenantInfoProcessingTimePerSyncRequestBase;
		}
	}

	public static PCID PersistentQueueProcessingTimePerSyncRequest
	{
		get
		{
			if (_PersistentQueueProcessingTimePerSyncRequest == null)
			{
				_PersistentQueueProcessingTimePerSyncRequest = new PCID(953080753u);
			}
			return _PersistentQueueProcessingTimePerSyncRequest;
		}
	}

	public static PCID PersistentQueueProcessingTimePerSyncRequestBase
	{
		get
		{
			if (_PersistentQueueProcessingTimePerSyncRequestBase == null)
			{
				_PersistentQueueProcessingTimePerSyncRequestBase = new PCID(260451986u);
			}
			return _PersistentQueueProcessingTimePerSyncRequestBase;
		}
	}

	public static PCID ProcessedSyncRequestNumberPerSecond
	{
		get
		{
			if (_ProcessedSyncRequestNumberPerSecond == null)
			{
				_ProcessedSyncRequestNumberPerSecond = new PCID(569707181u);
			}
			return _ProcessedSyncRequestNumberPerSecond;
		}
	}

	public static PCID ProcessedSyncRequestNumber
	{
		get
		{
			if (_ProcessedSyncRequestNumber == null)
			{
				_ProcessedSyncRequestNumber = new PCID(1514133932u);
			}
			return _ProcessedSyncRequestNumber;
		}
	}

	public static PCID SuccessfulSyncRequestNumberPerSecond
	{
		get
		{
			if (_SuccessfulSyncRequestNumberPerSecond == null)
			{
				_SuccessfulSyncRequestNumberPerSecond = new PCID(1153563237u);
			}
			return _SuccessfulSyncRequestNumberPerSecond;
		}
	}

	public static PCID SuccessfulSyncRequestNumber
	{
		get
		{
			if (_SuccessfulSyncRequestNumber == null)
			{
				_SuccessfulSyncRequestNumber = new PCID(814195541u);
			}
			return _SuccessfulSyncRequestNumber;
		}
	}

	public static PCID PolicySyncWsCallTransientErrorNumberPerSecond
	{
		get
		{
			if (_PolicySyncWsCallTransientErrorNumberPerSecond == null)
			{
				_PolicySyncWsCallTransientErrorNumberPerSecond = new PCID(895497875u);
			}
			return _PolicySyncWsCallTransientErrorNumberPerSecond;
		}
	}

	public static PCID PolicySyncWsCallTransientErrorNumber
	{
		get
		{
			if (_PolicySyncWsCallTransientErrorNumber == null)
			{
				_PolicySyncWsCallTransientErrorNumber = new PCID(231175732u);
			}
			return _PolicySyncWsCallTransientErrorNumber;
		}
	}

	public static PCID PolicySyncCrudMgrTransientErrorNumberPerSecond
	{
		get
		{
			if (_PolicySyncCrudMgrTransientErrorNumberPerSecond == null)
			{
				_PolicySyncCrudMgrTransientErrorNumberPerSecond = new PCID(1279798926u);
			}
			return _PolicySyncCrudMgrTransientErrorNumberPerSecond;
		}
	}

	public static PCID PolicySyncCrudMgrTransientErrorNumber
	{
		get
		{
			if (_PolicySyncCrudMgrTransientErrorNumber == null)
			{
				_PolicySyncCrudMgrTransientErrorNumber = new PCID(478355780u);
			}
			return _PolicySyncCrudMgrTransientErrorNumber;
		}
	}

	public static PCID PolicySyncWsCallPermanentErrorNumberPerSecond
	{
		get
		{
			if (_PolicySyncWsCallPermanentErrorNumberPerSecond == null)
			{
				_PolicySyncWsCallPermanentErrorNumberPerSecond = new PCID(1066178021u);
			}
			return _PolicySyncWsCallPermanentErrorNumberPerSecond;
		}
	}

	public static PCID PolicySyncWsCallPermanentErrorNumber
	{
		get
		{
			if (_PolicySyncWsCallPermanentErrorNumber == null)
			{
				_PolicySyncWsCallPermanentErrorNumber = new PCID(1837643884u);
			}
			return _PolicySyncWsCallPermanentErrorNumber;
		}
	}

	public static PCID PolicySyncCrudMgrPermanentErrorNumberPerSecond
	{
		get
		{
			if (_PolicySyncCrudMgrPermanentErrorNumberPerSecond == null)
			{
				_PolicySyncCrudMgrPermanentErrorNumberPerSecond = new PCID(1185189370u);
			}
			return _PolicySyncCrudMgrPermanentErrorNumberPerSecond;
		}
	}

	public static PCID PolicySyncCrudMgrPermanentErrorNumber
	{
		get
		{
			if (_PolicySyncCrudMgrPermanentErrorNumber == null)
			{
				_PolicySyncCrudMgrPermanentErrorNumber = new PCID(2093772572u);
			}
			return _PolicySyncCrudMgrPermanentErrorNumber;
		}
	}

	public static PCID StatusUpdatePermanentErrorNumberPerSecond
	{
		get
		{
			if (_StatusUpdatePermanentErrorNumberPerSecond == null)
			{
				_StatusUpdatePermanentErrorNumberPerSecond = new PCID(325601984u);
			}
			return _StatusUpdatePermanentErrorNumberPerSecond;
		}
	}

	public static PCID StatusUpdatePermanentErrorNumber
	{
		get
		{
			if (_StatusUpdatePermanentErrorNumber == null)
			{
				_StatusUpdatePermanentErrorNumber = new PCID(1255346407u);
			}
			return _StatusUpdatePermanentErrorNumber;
		}
	}

	public static PCID SyncRequestRetryNumberPerSecond
	{
		get
		{
			if (_SyncRequestRetryNumberPerSecond == null)
			{
				_SyncRequestRetryNumberPerSecond = new PCID(1492978575u);
			}
			return _SyncRequestRetryNumberPerSecond;
		}
	}

	public static PCID SyncRequestRetryNumber
	{
		get
		{
			if (_SyncRequestRetryNumber == null)
			{
				_SyncRequestRetryNumber = new PCID(1891695882u);
			}
			return _SyncRequestRetryNumber;
		}
	}

	public static PCID WsCallNumberPerSyncRequest
	{
		get
		{
			if (_WsCallNumberPerSyncRequest == null)
			{
				_WsCallNumberPerSyncRequest = new PCID(1864078298u);
			}
			return _WsCallNumberPerSyncRequest;
		}
	}

	public static PCID WsCallNumberPerSyncRequestBase
	{
		get
		{
			if (_WsCallNumberPerSyncRequestBase == null)
			{
				_WsCallNumberPerSyncRequestBase = new PCID(101418108u);
			}
			return _WsCallNumberPerSyncRequestBase;
		}
	}

	public static PCID TenantNumberPerSyncRequest
	{
		get
		{
			if (_TenantNumberPerSyncRequest == null)
			{
				_TenantNumberPerSyncRequest = new PCID(177997822u);
			}
			return _TenantNumberPerSyncRequest;
		}
	}

	public static PCID TenantNumberPerSyncRequestBase
	{
		get
		{
			if (_TenantNumberPerSyncRequestBase == null)
			{
				_TenantNumberPerSyncRequestBase = new PCID(1637435380u);
			}
			return _TenantNumberPerSyncRequestBase;
		}
	}

	public static PCID ObjectNumberPerSyncRequest
	{
		get
		{
			if (_ObjectNumberPerSyncRequest == null)
			{
				_ObjectNumberPerSyncRequest = new PCID(135540083u);
			}
			return _ObjectNumberPerSyncRequest;
		}
	}

	public static PCID ObjectNumberPerSyncRequestBase
	{
		get
		{
			if (_ObjectNumberPerSyncRequestBase == null)
			{
				_ObjectNumberPerSyncRequestBase = new PCID(1836110256u);
			}
			return _ObjectNumberPerSyncRequestBase;
		}
	}

	public static PCID WsCallTimeForPolicyPerSyncRequest
	{
		get
		{
			if (_WsCallTimeForPolicyPerSyncRequest == null)
			{
				_WsCallTimeForPolicyPerSyncRequest = new PCID(409340299u);
			}
			return _WsCallTimeForPolicyPerSyncRequest;
		}
	}

	public static PCID WsCallTimeForPolicyPerSyncRequestBase
	{
		get
		{
			if (_WsCallTimeForPolicyPerSyncRequestBase == null)
			{
				_WsCallTimeForPolicyPerSyncRequestBase = new PCID(1461071033u);
			}
			return _WsCallTimeForPolicyPerSyncRequestBase;
		}
	}

	public static PCID WsCallTimeForRulePerSyncRequest
	{
		get
		{
			if (_WsCallTimeForRulePerSyncRequest == null)
			{
				_WsCallTimeForRulePerSyncRequest = new PCID(1693086902u);
			}
			return _WsCallTimeForRulePerSyncRequest;
		}
	}

	public static PCID WsCallTimeForRulePerSyncRequestBase
	{
		get
		{
			if (_WsCallTimeForRulePerSyncRequestBase == null)
			{
				_WsCallTimeForRulePerSyncRequestBase = new PCID(325168604u);
			}
			return _WsCallTimeForRulePerSyncRequestBase;
		}
	}

	public static PCID WsCallTimeForBindingPerSyncRequest
	{
		get
		{
			if (_WsCallTimeForBindingPerSyncRequest == null)
			{
				_WsCallTimeForBindingPerSyncRequest = new PCID(1551678001u);
			}
			return _WsCallTimeForBindingPerSyncRequest;
		}
	}

	public static PCID WsCallTimeForBindingPerSyncRequestBase
	{
		get
		{
			if (_WsCallTimeForBindingPerSyncRequestBase == null)
			{
				_WsCallTimeForBindingPerSyncRequestBase = new PCID(629747137u);
			}
			return _WsCallTimeForBindingPerSyncRequestBase;
		}
	}

	public static PCID WsCallTimeForAssociationPerSyncRequest
	{
		get
		{
			if (_WsCallTimeForAssociationPerSyncRequest == null)
			{
				_WsCallTimeForAssociationPerSyncRequest = new PCID(1516812514u);
			}
			return _WsCallTimeForAssociationPerSyncRequest;
		}
	}

	public static PCID WsCallTimeForAssociationPerSyncRequestBase
	{
		get
		{
			if (_WsCallTimeForAssociationPerSyncRequestBase == null)
			{
				_WsCallTimeForAssociationPerSyncRequestBase = new PCID(809223976u);
			}
			return _WsCallTimeForAssociationPerSyncRequestBase;
		}
	}

	public static PCID CrudMgrTimeForPolicyPerSyncRequest
	{
		get
		{
			if (_CrudMgrTimeForPolicyPerSyncRequest == null)
			{
				_CrudMgrTimeForPolicyPerSyncRequest = new PCID(447219899u);
			}
			return _CrudMgrTimeForPolicyPerSyncRequest;
		}
	}

	public static PCID CrudMgrTimeForPolicyPerSyncRequestBase
	{
		get
		{
			if (_CrudMgrTimeForPolicyPerSyncRequestBase == null)
			{
				_CrudMgrTimeForPolicyPerSyncRequestBase = new PCID(1942790399u);
			}
			return _CrudMgrTimeForPolicyPerSyncRequestBase;
		}
	}

	public static PCID CrudMgrTimeForRulePerSyncRequest
	{
		get
		{
			if (_CrudMgrTimeForRulePerSyncRequest == null)
			{
				_CrudMgrTimeForRulePerSyncRequest = new PCID(849835584u);
			}
			return _CrudMgrTimeForRulePerSyncRequest;
		}
	}

	public static PCID CrudMgrTimeForRulePerSyncRequestBase
	{
		get
		{
			if (_CrudMgrTimeForRulePerSyncRequestBase == null)
			{
				_CrudMgrTimeForRulePerSyncRequestBase = new PCID(305428123u);
			}
			return _CrudMgrTimeForRulePerSyncRequestBase;
		}
	}

	public static PCID CrudMgrTimeForBindingPerSyncRequest
	{
		get
		{
			if (_CrudMgrTimeForBindingPerSyncRequest == null)
			{
				_CrudMgrTimeForBindingPerSyncRequest = new PCID(1837240330u);
			}
			return _CrudMgrTimeForBindingPerSyncRequest;
		}
	}

	public static PCID CrudMgrTimeForBindingPerSyncRequestBase
	{
		get
		{
			if (_CrudMgrTimeForBindingPerSyncRequestBase == null)
			{
				_CrudMgrTimeForBindingPerSyncRequestBase = new PCID(16417635u);
			}
			return _CrudMgrTimeForBindingPerSyncRequestBase;
		}
	}

	public static PCID CrudMgrTimeForAssociationPerSyncRequest
	{
		get
		{
			if (_CrudMgrTimeForAssociationPerSyncRequest == null)
			{
				_CrudMgrTimeForAssociationPerSyncRequest = new PCID(2132481602u);
			}
			return _CrudMgrTimeForAssociationPerSyncRequest;
		}
	}

	public static PCID CrudMgrTimeForAssociationPerSyncRequestBase
	{
		get
		{
			if (_CrudMgrTimeForAssociationPerSyncRequestBase == null)
			{
				_CrudMgrTimeForAssociationPerSyncRequestBase = new PCID(161592494u);
			}
			return _CrudMgrTimeForAssociationPerSyncRequestBase;
		}
	}

	public static PCID DlcDarTasksQueued
	{
		get
		{
			if (_DlcDarTasksQueued == null)
			{
				_DlcDarTasksQueued = new PCID(1882597837u);
			}
			return _DlcDarTasksQueued;
		}
	}

	public static PCID DlcDarTasksTransientFailed
	{
		get
		{
			if (_DlcDarTasksTransientFailed == null)
			{
				_DlcDarTasksTransientFailed = new PCID(1617479133u);
			}
			return _DlcDarTasksTransientFailed;
		}
	}

	public static PCID DlcDarTaskStateNone
	{
		get
		{
			if (_DlcDarTaskStateNone == null)
			{
				_DlcDarTaskStateNone = new PCID(291180034u);
			}
			return _DlcDarTaskStateNone;
		}
	}

	public static PCID DlcDarTaskStateReady
	{
		get
		{
			if (_DlcDarTaskStateReady == null)
			{
				_DlcDarTaskStateReady = new PCID(629203705u);
			}
			return _DlcDarTaskStateReady;
		}
	}

	public static PCID DlcDarTaskStateRunning
	{
		get
		{
			if (_DlcDarTaskStateRunning == null)
			{
				_DlcDarTaskStateRunning = new PCID(836860227u);
			}
			return _DlcDarTaskStateRunning;
		}
	}

	public static PCID DlcDarTaskStateCompleted
	{
		get
		{
			if (_DlcDarTaskStateCompleted == null)
			{
				_DlcDarTaskStateCompleted = new PCID(926046143u);
			}
			return _DlcDarTaskStateCompleted;
		}
	}

	public static PCID DlcDarTaskStateFailed
	{
		get
		{
			if (_DlcDarTaskStateFailed == null)
			{
				_DlcDarTaskStateFailed = new PCID(1497871101u);
			}
			return _DlcDarTaskStateFailed;
		}
	}

	public static PCID DlcDarTaskStateCancelled
	{
		get
		{
			if (_DlcDarTaskStateCancelled == null)
			{
				_DlcDarTaskStateCancelled = new PCID(1193770384u);
			}
			return _DlcDarTaskStateCancelled;
		}
	}

	public static PCID DlcDarAverageTaskDuration
	{
		get
		{
			if (_DlcDarAverageTaskDuration == null)
			{
				_DlcDarAverageTaskDuration = new PCID(1521143814u);
			}
			return _DlcDarAverageTaskDuration;
		}
	}

	public static PCID DlcDarAverageTaskDurationBase
	{
		get
		{
			if (_DlcDarAverageTaskDurationBase == null)
			{
				_DlcDarAverageTaskDurationBase = new PCID(1293863315u);
			}
			return _DlcDarAverageTaskDurationBase;
		}
	}

	public static PCID DlcDarAverageQueueDurationBase
	{
		get
		{
			if (_DlcDarAverageQueueDurationBase == null)
			{
				_DlcDarAverageQueueDurationBase = new PCID(1416675125u);
			}
			return _DlcDarAverageQueueDurationBase;
		}
	}

	public static PCID DlcDarAverageQueueTaskDuration
	{
		get
		{
			if (_DlcDarAverageQueueTaskDuration == null)
			{
				_DlcDarAverageQueueTaskDuration = new PCID(1398822102u);
			}
			return _DlcDarAverageQueueTaskDuration;
		}
	}

	public static PCID DlcDarAverageTaskExecutionDurationBase
	{
		get
		{
			if (_DlcDarAverageTaskExecutionDurationBase == null)
			{
				_DlcDarAverageTaskExecutionDurationBase = new PCID(1028801092u);
			}
			return _DlcDarAverageTaskExecutionDurationBase;
		}
	}

	public static PCID DlcDarAverageTaskExecutionDuration
	{
		get
		{
			if (_DlcDarAverageTaskExecutionDuration == null)
			{
				_DlcDarAverageTaskExecutionDuration = new PCID(1662682525u);
			}
			return _DlcDarAverageTaskExecutionDuration;
		}
	}

	public static PCID DlcDarAverageTaskActualExecutionDurationBase
	{
		get
		{
			if (_DlcDarAverageTaskActualExecutionDurationBase == null)
			{
				_DlcDarAverageTaskActualExecutionDurationBase = new PCID(151597210u);
			}
			return _DlcDarAverageTaskActualExecutionDurationBase;
		}
	}

	public static PCID DlcDarAverageTaskActualExecutionDuration
	{
		get
		{
			if (_DlcDarAverageTaskActualExecutionDuration == null)
			{
				_DlcDarAverageTaskActualExecutionDuration = new PCID(1510306072u);
			}
			return _DlcDarAverageTaskActualExecutionDuration;
		}
	}

	public static PCID DlpPeriodicTaskInternalExecutionNumber
	{
		get
		{
			if (_DlpPeriodicTaskInternalExecutionNumber == null)
			{
				_DlpPeriodicTaskInternalExecutionNumber = new PCID(115862495u);
			}
			return _DlpPeriodicTaskInternalExecutionNumber;
		}
	}

	public static PCID DlpPeriodicTaskInternalErrorNumber
	{
		get
		{
			if (_DlpPeriodicTaskInternalErrorNumber == null)
			{
				_DlpPeriodicTaskInternalErrorNumber = new PCID(2109943948u);
			}
			return _DlpPeriodicTaskInternalErrorNumber;
		}
	}

	public static PCID DlpSyncUpdateTaskInternalExecutionNumber
	{
		get
		{
			if (_DlpSyncUpdateTaskInternalExecutionNumber == null)
			{
				_DlpSyncUpdateTaskInternalExecutionNumber = new PCID(2008661253u);
			}
			return _DlpSyncUpdateTaskInternalExecutionNumber;
		}
	}

	public static PCID DlpSyncUpdateTaskInternalErrorNumber
	{
		get
		{
			if (_DlpSyncUpdateTaskInternalErrorNumber == null)
			{
				_DlpSyncUpdateTaskInternalErrorNumber = new PCID(223694228u);
			}
			return _DlpSyncUpdateTaskInternalErrorNumber;
		}
	}

	public static PCID DlpProcessedItemNumber
	{
		get
		{
			if (_DlpProcessedItemNumber == null)
			{
				_DlpProcessedItemNumber = new PCID(1225486349u);
			}
			return _DlpProcessedItemNumber;
		}
	}

	public static PCID DlpProcessedItemSuccessNumber
	{
		get
		{
			if (_DlpProcessedItemSuccessNumber == null)
			{
				_DlpProcessedItemSuccessNumber = new PCID(1054767196u);
			}
			return _DlpProcessedItemSuccessNumber;
		}
	}

	public static PCID DlpProcessedItemErrorNumber
	{
		get
		{
			if (_DlpProcessedItemErrorNumber == null)
			{
				_DlpProcessedItemErrorNumber = new PCID(591367052u);
			}
			return _DlpProcessedItemErrorNumber;
		}
	}

	public static PCID DlpSkippedItemNumber
	{
		get
		{
			if (_DlpSkippedItemNumber == null)
			{
				_DlpSkippedItemNumber = new PCID(1845509390u);
			}
			return _DlpSkippedItemNumber;
		}
	}

	public static PCID DlpActionApplicationNumber
	{
		get
		{
			if (_DlpActionApplicationNumber == null)
			{
				_DlpActionApplicationNumber = new PCID(1913891024u);
			}
			return _DlpActionApplicationNumber;
		}
	}

	public static PCID DlpActionUndoneNumber
	{
		get
		{
			if (_DlpActionUndoneNumber == null)
			{
				_DlpActionUndoneNumber = new PCID(1772920927u);
			}
			return _DlpActionUndoneNumber;
		}
	}

	public static PCID DlpActionApplicationNumberPerSecond
	{
		get
		{
			if (_DlpActionApplicationNumberPerSecond == null)
			{
				_DlpActionApplicationNumberPerSecond = new PCID(524817655u);
			}
			return _DlpActionApplicationNumberPerSecond;
		}
	}

	public static PCID DlpActionUndoneNumberPerSecond
	{
		get
		{
			if (_DlpActionUndoneNumberPerSecond == null)
			{
				_DlpActionUndoneNumberPerSecond = new PCID(1949400628u);
			}
			return _DlpActionUndoneNumberPerSecond;
		}
	}

	public static PCID DlpPeriodicInternalProcessingTimePerTask
	{
		get
		{
			if (_DlpPeriodicInternalProcessingTimePerTask == null)
			{
				_DlpPeriodicInternalProcessingTimePerTask = new PCID(1061689730u);
			}
			return _DlpPeriodicInternalProcessingTimePerTask;
		}
	}

	public static PCID DlpPeriodicInternalProcessingTimePerTaskBase
	{
		get
		{
			if (_DlpPeriodicInternalProcessingTimePerTaskBase == null)
			{
				_DlpPeriodicInternalProcessingTimePerTaskBase = new PCID(379137756u);
			}
			return _DlpPeriodicInternalProcessingTimePerTaskBase;
		}
	}

	public static PCID DlpSyncUpdateInternalProcessingTimePerTask
	{
		get
		{
			if (_DlpSyncUpdateInternalProcessingTimePerTask == null)
			{
				_DlpSyncUpdateInternalProcessingTimePerTask = new PCID(1774370481u);
			}
			return _DlpSyncUpdateInternalProcessingTimePerTask;
		}
	}

	public static PCID DlpSyncUpdateInternalProcessingTimePerTaskBase
	{
		get
		{
			if (_DlpSyncUpdateInternalProcessingTimePerTaskBase == null)
			{
				_DlpSyncUpdateInternalProcessingTimePerTaskBase = new PCID(1753336796u);
			}
			return _DlpSyncUpdateInternalProcessingTimePerTaskBase;
		}
	}

	public static PCID DlpProcessingTimePerItem
	{
		get
		{
			if (_DlpProcessingTimePerItem == null)
			{
				_DlpProcessingTimePerItem = new PCID(686860458u);
			}
			return _DlpProcessingTimePerItem;
		}
	}

	public static PCID DlpProcessingTimePerItemBase
	{
		get
		{
			if (_DlpProcessingTimePerItemBase == null)
			{
				_DlpProcessingTimePerItemBase = new PCID(432457420u);
			}
			return _DlpProcessingTimePerItemBase;
		}
	}

	public static PCID DlpPeriodicTaskInternalSuccessRate
	{
		get
		{
			if (_DlpPeriodicTaskInternalSuccessRate == null)
			{
				_DlpPeriodicTaskInternalSuccessRate = new PCID(1323768373u);
			}
			return _DlpPeriodicTaskInternalSuccessRate;
		}
	}

	public static PCID DlpPeriodicTaskInternalSuccessRateBase
	{
		get
		{
			if (_DlpPeriodicTaskInternalSuccessRateBase == null)
			{
				_DlpPeriodicTaskInternalSuccessRateBase = new PCID(768444659u);
			}
			return _DlpPeriodicTaskInternalSuccessRateBase;
		}
	}

	public static PCID DlpSyncUpdateTaskInternalSuccessRate
	{
		get
		{
			if (_DlpSyncUpdateTaskInternalSuccessRate == null)
			{
				_DlpSyncUpdateTaskInternalSuccessRate = new PCID(1047619373u);
			}
			return _DlpSyncUpdateTaskInternalSuccessRate;
		}
	}

	public static PCID DlpSyncUpdateTaskInternalSuccessRateBase
	{
		get
		{
			if (_DlpSyncUpdateTaskInternalSuccessRateBase == null)
			{
				_DlpSyncUpdateTaskInternalSuccessRateBase = new PCID(1553194537u);
			}
			return _DlpSyncUpdateTaskInternalSuccessRateBase;
		}
	}

	public static PCID DlpPolicyApplicationLatency
	{
		get
		{
			if (_DlpPolicyApplicationLatency == null)
			{
				_DlpPolicyApplicationLatency = new PCID(899962340u);
			}
			return _DlpPolicyApplicationLatency;
		}
	}

	public static PCID DlpPolicyApplicationLatencyBase
	{
		get
		{
			if (_DlpPolicyApplicationLatencyBase == null)
			{
				_DlpPolicyApplicationLatencyBase = new PCID(1590765573u);
			}
			return _DlpPolicyApplicationLatencyBase;
		}
	}

	public static PCID DlpPeriodicTaskProcessedPolicyNumber
	{
		get
		{
			if (_DlpPeriodicTaskProcessedPolicyNumber == null)
			{
				_DlpPeriodicTaskProcessedPolicyNumber = new PCID(1216482628u);
			}
			return _DlpPeriodicTaskProcessedPolicyNumber;
		}
	}

	public static PCID DlpPeriodicTaskProcessedRuleNumber
	{
		get
		{
			if (_DlpPeriodicTaskProcessedRuleNumber == null)
			{
				_DlpPeriodicTaskProcessedRuleNumber = new PCID(1779577835u);
			}
			return _DlpPeriodicTaskProcessedRuleNumber;
		}
	}

	public static PCID DlpPeriodicTaskLoadedPolicyNumber
	{
		get
		{
			if (_DlpPeriodicTaskLoadedPolicyNumber == null)
			{
				_DlpPeriodicTaskLoadedPolicyNumber = new PCID(948228524u);
			}
			return _DlpPeriodicTaskLoadedPolicyNumber;
		}
	}

	public static PCID DlpPeriodicTaskLoadedRuleNumber
	{
		get
		{
			if (_DlpPeriodicTaskLoadedRuleNumber == null)
			{
				_DlpPeriodicTaskLoadedRuleNumber = new PCID(911588434u);
			}
			return _DlpPeriodicTaskLoadedRuleNumber;
		}
	}

	public static PCID TaskGeneratorInternalExecutionNumber
	{
		get
		{
			if (_TaskGeneratorInternalExecutionNumber == null)
			{
				_TaskGeneratorInternalExecutionNumber = new PCID(709240781u);
			}
			return _TaskGeneratorInternalExecutionNumber;
		}
	}

	public static PCID TaskGeneratorInternalErrorNumber
	{
		get
		{
			if (_TaskGeneratorInternalErrorNumber == null)
			{
				_TaskGeneratorInternalErrorNumber = new PCID(1813762059u);
			}
			return _TaskGeneratorInternalErrorNumber;
		}
	}

	public static PCID TaskGeneratorInternalProcessingTimePerTask
	{
		get
		{
			if (_TaskGeneratorInternalProcessingTimePerTask == null)
			{
				_TaskGeneratorInternalProcessingTimePerTask = new PCID(333822698u);
			}
			return _TaskGeneratorInternalProcessingTimePerTask;
		}
	}

	public static PCID TaskGeneratorInternalProcessingTimePerTaskBase
	{
		get
		{
			if (_TaskGeneratorInternalProcessingTimePerTaskBase == null)
			{
				_TaskGeneratorInternalProcessingTimePerTaskBase = new PCID(2010231437u);
			}
			return _TaskGeneratorInternalProcessingTimePerTaskBase;
		}
	}

	public static PCID TaskGeneratorInternalSuccessRate
	{
		get
		{
			if (_TaskGeneratorInternalSuccessRate == null)
			{
				_TaskGeneratorInternalSuccessRate = new PCID(1598028466u);
			}
			return _TaskGeneratorInternalSuccessRate;
		}
	}

	public static PCID TaskGeneratorInternalSuccessRateBase
	{
		get
		{
			if (_TaskGeneratorInternalSuccessRateBase == null)
			{
				_TaskGeneratorInternalSuccessRateBase = new PCID(23872737u);
			}
			return _TaskGeneratorInternalSuccessRateBase;
		}
	}

	public static PCID FileSyncAttemptedSyncCallsPerSecond
	{
		get
		{
			if (_FileSyncAttemptedSyncCallsPerSecond == null)
			{
				_FileSyncAttemptedSyncCallsPerSecond = new PCID(156057759u);
			}
			return _FileSyncAttemptedSyncCallsPerSecond;
		}
	}

	public static PCID FileSyncCompletedSyncCallsPerSecond
	{
		get
		{
			if (_FileSyncCompletedSyncCallsPerSecond == null)
			{
				_FileSyncCompletedSyncCallsPerSecond = new PCID(1271396736u);
			}
			return _FileSyncCompletedSyncCallsPerSecond;
		}
	}

	public static PCID FileSyncDataPersistingCallLatencyInTicks
	{
		get
		{
			if (_FileSyncDataPersistingCallLatencyInTicks == null)
			{
				_FileSyncDataPersistingCallLatencyInTicks = new PCID(670512330u);
			}
			return _FileSyncDataPersistingCallLatencyInTicks;
		}
	}

	public static PCID FileSyncDataPersistingCallLatencyInTicksBase
	{
		get
		{
			if (_FileSyncDataPersistingCallLatencyInTicksBase == null)
			{
				_FileSyncDataPersistingCallLatencyInTicksBase = new PCID(802255535u);
			}
			return _FileSyncDataPersistingCallLatencyInTicksBase;
		}
	}

	public static PCID FileSyncDataPersistingCallsAttempted
	{
		get
		{
			if (_FileSyncDataPersistingCallsAttempted == null)
			{
				_FileSyncDataPersistingCallsAttempted = new PCID(1453236532u);
			}
			return _FileSyncDataPersistingCallsAttempted;
		}
	}

	public static PCID FileSyncDataPersistingCallsFailed
	{
		get
		{
			if (_FileSyncDataPersistingCallsFailed == null)
			{
				_FileSyncDataPersistingCallsFailed = new PCID(139501257u);
			}
			return _FileSyncDataPersistingCallsFailed;
		}
	}

	public static PCID FileSyncDataPersistingCallsSucceeded
	{
		get
		{
			if (_FileSyncDataPersistingCallsSucceeded == null)
			{
				_FileSyncDataPersistingCallsSucceeded = new PCID(2116229285u);
			}
			return _FileSyncDataPersistingCallsSucceeded;
		}
	}

	public static PCID FileSyncSyncErrorsPerSecond
	{
		get
		{
			if (_FileSyncSyncErrorsPerSecond == null)
			{
				_FileSyncSyncErrorsPerSecond = new PCID(1715618878u);
			}
			return _FileSyncSyncErrorsPerSecond;
		}
	}

	public static PCID FileSyncWebServiceCallLatencyinTicks
	{
		get
		{
			if (_FileSyncWebServiceCallLatencyinTicks == null)
			{
				_FileSyncWebServiceCallLatencyinTicks = new PCID(618229636u);
			}
			return _FileSyncWebServiceCallLatencyinTicks;
		}
	}

	public static PCID FileSyncWebServiceCallLatencyinTicksBase
	{
		get
		{
			if (_FileSyncWebServiceCallLatencyinTicksBase == null)
			{
				_FileSyncWebServiceCallLatencyinTicksBase = new PCID(846273304u);
			}
			return _FileSyncWebServiceCallLatencyinTicksBase;
		}
	}

	public static PCID FileSyncWebServiceSyncCallsAttempted
	{
		get
		{
			if (_FileSyncWebServiceSyncCallsAttempted == null)
			{
				_FileSyncWebServiceSyncCallsAttempted = new PCID(1996097224u);
			}
			return _FileSyncWebServiceSyncCallsAttempted;
		}
	}

	public static PCID FileSyncWebServiceSyncCallsFailed
	{
		get
		{
			if (_FileSyncWebServiceSyncCallsFailed == null)
			{
				_FileSyncWebServiceSyncCallsFailed = new PCID(1060912494u);
			}
			return _FileSyncWebServiceSyncCallsFailed;
		}
	}

	public static PCID FileSyncWebServiceSyncCallsSucceeded
	{
		get
		{
			if (_FileSyncWebServiceSyncCallsSucceeded == null)
			{
				_FileSyncWebServiceSyncCallsSucceeded = new PCID(1581760337u);
			}
			return _FileSyncWebServiceSyncCallsSucceeded;
		}
	}

	public static PCID ActiveSessions
	{
		get
		{
			if (_ActiveSessions == null)
			{
				_ActiveSessions = new PCID(479402747u);
			}
			return _ActiveSessions;
		}
	}

	public static PCID AvgSessionTime
	{
		get
		{
			if (_AvgSessionTime == null)
			{
				_AvgSessionTime = new PCID(110924118u);
			}
			return _AvgSessionTime;
		}
	}

	public static PCID CreateRequestsPerSec
	{
		get
		{
			if (_CreateRequestsPerSec == null)
			{
				_CreateRequestsPerSec = new PCID(937330927u);
			}
			return _CreateRequestsPerSec;
		}
	}

	public static PCID UpdateRequestsPerSec
	{
		get
		{
			if (_UpdateRequestsPerSec == null)
			{
				_UpdateRequestsPerSec = new PCID(1749512557u);
			}
			return _UpdateRequestsPerSec;
		}
	}

	public static PCID DeleteRequestsPerSec
	{
		get
		{
			if (_DeleteRequestsPerSec == null)
			{
				_DeleteRequestsPerSec = new PCID(1404609178u);
			}
			return _DeleteRequestsPerSec;
		}
	}

	public static PCID ReadRequestsPerSec
	{
		get
		{
			if (_ReadRequestsPerSec == null)
			{
				_ReadRequestsPerSec = new PCID(796749840u);
			}
			return _ReadRequestsPerSec;
		}
	}

	public static PCID AvgCreateRequestDuration
	{
		get
		{
			if (_AvgCreateRequestDuration == null)
			{
				_AvgCreateRequestDuration = new PCID(1887928078u);
			}
			return _AvgCreateRequestDuration;
		}
	}

	public static PCID AvgUpdateRequestDuration
	{
		get
		{
			if (_AvgUpdateRequestDuration == null)
			{
				_AvgUpdateRequestDuration = new PCID(377569646u);
			}
			return _AvgUpdateRequestDuration;
		}
	}

	public static PCID AvgDeleteRequestDuration
	{
		get
		{
			if (_AvgDeleteRequestDuration == null)
			{
				_AvgDeleteRequestDuration = new PCID(380450450u);
			}
			return _AvgDeleteRequestDuration;
		}
	}

	public static PCID AvgReadRequestDuration
	{
		get
		{
			if (_AvgReadRequestDuration == null)
			{
				_AvgReadRequestDuration = new PCID(303708555u);
			}
			return _AvgReadRequestDuration;
		}
	}

	public static PCID TotalCreateRequestsFailed
	{
		get
		{
			if (_TotalCreateRequestsFailed == null)
			{
				_TotalCreateRequestsFailed = new PCID(763292550u);
			}
			return _TotalCreateRequestsFailed;
		}
	}

	public static PCID TotalUpdateRequestsFailed
	{
		get
		{
			if (_TotalUpdateRequestsFailed == null)
			{
				_TotalUpdateRequestsFailed = new PCID(1927746054u);
			}
			return _TotalUpdateRequestsFailed;
		}
	}

	public static PCID TotalDeleteRequestsFailed
	{
		get
		{
			if (_TotalDeleteRequestsFailed == null)
			{
				_TotalDeleteRequestsFailed = new PCID(1226359281u);
			}
			return _TotalDeleteRequestsFailed;
		}
	}

	public static PCID TotalReadRequestsFailed
	{
		get
		{
			if (_TotalReadRequestsFailed == null)
			{
				_TotalReadRequestsFailed = new PCID(1641574018u);
			}
			return _TotalReadRequestsFailed;
		}
	}

	public static PCID CreateRequestsFailedPerSec
	{
		get
		{
			if (_CreateRequestsFailedPerSec == null)
			{
				_CreateRequestsFailedPerSec = new PCID(101855516u);
			}
			return _CreateRequestsFailedPerSec;
		}
	}

	public static PCID UpdateRequestsFailedPerSec
	{
		get
		{
			if (_UpdateRequestsFailedPerSec == null)
			{
				_UpdateRequestsFailedPerSec = new PCID(37873933u);
			}
			return _UpdateRequestsFailedPerSec;
		}
	}

	public static PCID DeleteRequestsFailedPerSec
	{
		get
		{
			if (_DeleteRequestsFailedPerSec == null)
			{
				_DeleteRequestsFailedPerSec = new PCID(297301667u);
			}
			return _DeleteRequestsFailedPerSec;
		}
	}

	public static PCID ReadRequestsFailedPerSec
	{
		get
		{
			if (_ReadRequestsFailedPerSec == null)
			{
				_ReadRequestsFailedPerSec = new PCID(1295685633u);
			}
			return _ReadRequestsFailedPerSec;
		}
	}

	public static PCID ApplicationRequestsPerSec
	{
		get
		{
			if (_ApplicationRequestsPerSec == null)
			{
				_ApplicationRequestsPerSec = new PCID(302895244u);
			}
			return _ApplicationRequestsPerSec;
		}
	}

	public static PCID AvgApplicationRequestDuration
	{
		get
		{
			if (_AvgApplicationRequestDuration == null)
			{
				_AvgApplicationRequestDuration = new PCID(1260258101u);
			}
			return _AvgApplicationRequestDuration;
		}
	}

	public static PCID TotalApplicationRequestsFailed
	{
		get
		{
			if (_TotalApplicationRequestsFailed == null)
			{
				_TotalApplicationRequestsFailed = new PCID(221252178u);
			}
			return _TotalApplicationRequestsFailed;
		}
	}

	public static PCID ApplicationRequestsFailedPerSec
	{
		get
		{
			if (_ApplicationRequestsFailedPerSec == null)
			{
				_ApplicationRequestsFailedPerSec = new PCID(2016096559u);
			}
			return _ApplicationRequestsFailedPerSec;
		}
	}

	public static PCID AvgUserCacheRefreshDuration
	{
		get
		{
			if (_AvgUserCacheRefreshDuration == null)
			{
				_AvgUserCacheRefreshDuration = new PCID(612287450u);
			}
			return _AvgUserCacheRefreshDuration;
		}
	}

	public static PCID UserCacheActiveRefreshes
	{
		get
		{
			if (_UserCacheActiveRefreshes == null)
			{
				_UserCacheActiveRefreshes = new PCID(1851608445u);
			}
			return _UserCacheActiveRefreshes;
		}
	}

	public static PCID UserCacheRefreshesPerSec
	{
		get
		{
			if (_UserCacheRefreshesPerSec == null)
			{
				_UserCacheRefreshesPerSec = new PCID(191772658u);
			}
			return _UserCacheRefreshesPerSec;
		}
	}

	public static PCID UserCacheRefreshesFailedPerSec
	{
		get
		{
			if (_UserCacheRefreshesFailedPerSec == null)
			{
				_UserCacheRefreshesFailedPerSec = new PCID(1661143754u);
			}
			return _UserCacheRefreshesFailedPerSec;
		}
	}

	public static PCID TotalUserCacheRefreshes
	{
		get
		{
			if (_TotalUserCacheRefreshes == null)
			{
				_TotalUserCacheRefreshes = new PCID(91352133u);
			}
			return _TotalUserCacheRefreshes;
		}
	}

	public static PCID TotalUserCacheRefreshesFailed
	{
		get
		{
			if (_TotalUserCacheRefreshesFailed == null)
			{
				_TotalUserCacheRefreshesFailed = new PCID(498020226u);
			}
			return _TotalUserCacheRefreshesFailed;
		}
	}

	public static PCID AvgUserCacheRefreshedSize
	{
		get
		{
			if (_AvgUserCacheRefreshedSize == null)
			{
				_AvgUserCacheRefreshedSize = new PCID(660021648u);
			}
			return _AvgUserCacheRefreshedSize;
		}
	}

	public static PCID AvgUserCacheChanges
	{
		get
		{
			if (_AvgUserCacheChanges == null)
			{
				_AvgUserCacheChanges = new PCID(667509023u);
			}
			return _AvgUserCacheChanges;
		}
	}

	public static PCID AvgUserCacheSizeOfChanges
	{
		get
		{
			if (_AvgUserCacheSizeOfChanges == null)
			{
				_AvgUserCacheSizeOfChanges = new PCID(133876729u);
			}
			return _AvgUserCacheSizeOfChanges;
		}
	}

	public static PCID SitesProvisionedPerSec
	{
		get
		{
			if (_SitesProvisionedPerSec == null)
			{
				_SitesProvisionedPerSec = new PCID(111468290u);
			}
			return _SitesProvisionedPerSec;
		}
	}

	public static PCID ActiveSitesProvisioned
	{
		get
		{
			if (_ActiveSitesProvisioned == null)
			{
				_ActiveSitesProvisioned = new PCID(1434485467u);
			}
			return _ActiveSitesProvisioned;
		}
	}

	public static PCID SiteProvisionsFailed
	{
		get
		{
			if (_SiteProvisionsFailed == null)
			{
				_SiteProvisionsFailed = new PCID(674715686u);
			}
			return _SiteProvisionsFailed;
		}
	}

	public static PCID AvgSiteProvisioningDuration
	{
		get
		{
			if (_AvgSiteProvisioningDuration == null)
			{
				_AvgSiteProvisioningDuration = new PCID(371077344u);
			}
			return _AvgSiteProvisioningDuration;
		}
	}

	public static PCID EntitiesCreatedPerSec
	{
		get
		{
			if (_EntitiesCreatedPerSec == null)
			{
				_EntitiesCreatedPerSec = new PCID(1662465752u);
			}
			return _EntitiesCreatedPerSec;
		}
	}

	public static PCID EntitiesUpdatedPerSec
	{
		get
		{
			if (_EntitiesUpdatedPerSec == null)
			{
				_EntitiesUpdatedPerSec = new PCID(1084227177u);
			}
			return _EntitiesUpdatedPerSec;
		}
	}

	public static PCID EntitiesDeletedPerSec
	{
		get
		{
			if (_EntitiesDeletedPerSec == null)
			{
				_EntitiesDeletedPerSec = new PCID(1403659314u);
			}
			return _EntitiesDeletedPerSec;
		}
	}

	public static PCID EntitiesReadPerSec
	{
		get
		{
			if (_EntitiesReadPerSec == null)
			{
				_EntitiesReadPerSec = new PCID(1983135783u);
			}
			return _EntitiesReadPerSec;
		}
	}

	public static PCID AvgEntityCreateDuration
	{
		get
		{
			if (_AvgEntityCreateDuration == null)
			{
				_AvgEntityCreateDuration = new PCID(1570311467u);
			}
			return _AvgEntityCreateDuration;
		}
	}

	public static PCID AvgEntityUpdateDuration
	{
		get
		{
			if (_AvgEntityUpdateDuration == null)
			{
				_AvgEntityUpdateDuration = new PCID(716059487u);
			}
			return _AvgEntityUpdateDuration;
		}
	}

	public static PCID AvgEntityDeleteDuration
	{
		get
		{
			if (_AvgEntityDeleteDuration == null)
			{
				_AvgEntityDeleteDuration = new PCID(527697861u);
			}
			return _AvgEntityDeleteDuration;
		}
	}

	public static PCID AvgEntityReadDuration
	{
		get
		{
			if (_AvgEntityReadDuration == null)
			{
				_AvgEntityReadDuration = new PCID(790651067u);
			}
			return _AvgEntityReadDuration;
		}
	}

	public static PCID TotalEntitiesCreated
	{
		get
		{
			if (_TotalEntitiesCreated == null)
			{
				_TotalEntitiesCreated = new PCID(1637771293u);
			}
			return _TotalEntitiesCreated;
		}
	}

	public static PCID TotalEntitiesUpdated
	{
		get
		{
			if (_TotalEntitiesUpdated == null)
			{
				_TotalEntitiesUpdated = new PCID(1109357080u);
			}
			return _TotalEntitiesUpdated;
		}
	}

	public static PCID TotalEntitiesDeleted
	{
		get
		{
			if (_TotalEntitiesDeleted == null)
			{
				_TotalEntitiesDeleted = new PCID(1891383937u);
			}
			return _TotalEntitiesDeleted;
		}
	}

	public static PCID TotalEntitiesRead
	{
		get
		{
			if (_TotalEntitiesRead == null)
			{
				_TotalEntitiesRead = new PCID(484495060u);
			}
			return _TotalEntitiesRead;
		}
	}

	public static PCID EntityCreatesFailedPerSec
	{
		get
		{
			if (_EntityCreatesFailedPerSec == null)
			{
				_EntityCreatesFailedPerSec = new PCID(733218295u);
			}
			return _EntityCreatesFailedPerSec;
		}
	}

	public static PCID EntityUpdatesFailedPerSec
	{
		get
		{
			if (_EntityUpdatesFailedPerSec == null)
			{
				_EntityUpdatesFailedPerSec = new PCID(1863607256u);
			}
			return _EntityUpdatesFailedPerSec;
		}
	}

	public static PCID EntityDeletesFailedPerSec
	{
		get
		{
			if (_EntityDeletesFailedPerSec == null)
			{
				_EntityDeletesFailedPerSec = new PCID(456105049u);
			}
			return _EntityDeletesFailedPerSec;
		}
	}

	public static PCID EntityReadsFailedPerSec
	{
		get
		{
			if (_EntityReadsFailedPerSec == null)
			{
				_EntityReadsFailedPerSec = new PCID(2033759129u);
			}
			return _EntityReadsFailedPerSec;
		}
	}

	public static PCID TotalEntityCreatesFailed
	{
		get
		{
			if (_TotalEntityCreatesFailed == null)
			{
				_TotalEntityCreatesFailed = new PCID(307105670u);
			}
			return _TotalEntityCreatesFailed;
		}
	}

	public static PCID TotalEntityUpdatesFailed
	{
		get
		{
			if (_TotalEntityUpdatesFailed == null)
			{
				_TotalEntityUpdatesFailed = new PCID(835110711u);
			}
			return _TotalEntityUpdatesFailed;
		}
	}

	public static PCID TotalEntityDeletesFailed
	{
		get
		{
			if (_TotalEntityDeletesFailed == null)
			{
				_TotalEntityDeletesFailed = new PCID(586358124u);
			}
			return _TotalEntityDeletesFailed;
		}
	}

	public static PCID TotalEntityReadsFailed
	{
		get
		{
			if (_TotalEntityReadsFailed == null)
			{
				_TotalEntityReadsFailed = new PCID(1249283368u);
			}
			return _TotalEntityReadsFailed;
		}
	}

	public static PCID EduAlertFiringsPerSec
	{
		get
		{
			if (_EduAlertFiringsPerSec == null)
			{
				_EduAlertFiringsPerSec = new PCID(37074022u);
			}
			return _EduAlertFiringsPerSec;
		}
	}

	public static PCID EduAlertFailuresPerSec
	{
		get
		{
			if (_EduAlertFailuresPerSec == null)
			{
				_EduAlertFailuresPerSec = new PCID(968551646u);
			}
			return _EduAlertFailuresPerSec;
		}
	}

	public static PCID AverageExchangeWriteDuration
	{
		get
		{
			if (_AverageExchangeWriteDuration == null)
			{
				_AverageExchangeWriteDuration = new PCID(754025742u);
			}
			return _AverageExchangeWriteDuration;
		}
	}

	public static PCID ExchangeConnectionsPerSec
	{
		get
		{
			if (_ExchangeConnectionsPerSec == null)
			{
				_ExchangeConnectionsPerSec = new PCID(902356069u);
			}
			return _ExchangeConnectionsPerSec;
		}
	}

	public static PCID TotalExchangeWrites
	{
		get
		{
			if (_TotalExchangeWrites == null)
			{
				_TotalExchangeWrites = new PCID(1286457067u);
			}
			return _TotalExchangeWrites;
		}
	}

	public static PCID TotalExchangeFailures
	{
		get
		{
			if (_TotalExchangeFailures == null)
			{
				_TotalExchangeFailures = new PCID(1582059586u);
			}
			return _TotalExchangeFailures;
		}
	}

	public static PCID AveQueueWaitTimeDuration
	{
		get
		{
			if (_AveQueueWaitTimeDuration == null)
			{
				_AveQueueWaitTimeDuration = new PCID(1310177701u);
			}
			return _AveQueueWaitTimeDuration;
		}
	}

	public static PCID AvgEntitiesToCopy
	{
		get
		{
			if (_AvgEntitiesToCopy == null)
			{
				_AvgEntitiesToCopy = new PCID(1851587376u);
			}
			return _AvgEntitiesToCopy;
		}
	}

	public static PCID AvgCopyOperationDuration
	{
		get
		{
			if (_AvgCopyOperationDuration == null)
			{
				_AvgCopyOperationDuration = new PCID(637540520u);
			}
			return _AvgCopyOperationDuration;
		}
	}

	public static PCID TotalCopyOperations
	{
		get
		{
			if (_TotalCopyOperations == null)
			{
				_TotalCopyOperations = new PCID(1047003988u);
			}
			return _TotalCopyOperations;
		}
	}

	public static PCID TotalCopyFailures
	{
		get
		{
			if (_TotalCopyFailures == null)
			{
				_TotalCopyFailures = new PCID(1402781172u);
			}
			return _TotalCopyFailures;
		}
	}

	public static PCID TotalFailuresToQueueCopyWorkItem
	{
		get
		{
			if (_TotalFailuresToQueueCopyWorkItem == null)
			{
				_TotalFailuresToQueueCopyWorkItem = new PCID(1986438803u);
			}
			return _TotalFailuresToQueueCopyWorkItem;
		}
	}

	public static PCID TotalCopyEntityOperationTimeouts
	{
		get
		{
			if (_TotalCopyEntityOperationTimeouts == null)
			{
				_TotalCopyEntityOperationTimeouts = new PCID(1736786940u);
			}
			return _TotalCopyEntityOperationTimeouts;
		}
	}

	public static PCID TotalCopyCourseOperationTimeouts
	{
		get
		{
			if (_TotalCopyCourseOperationTimeouts == null)
			{
				_TotalCopyCourseOperationTimeouts = new PCID(750019092u);
			}
			return _TotalCopyCourseOperationTimeouts;
		}
	}

	public static PCID IpfsInstanceJobAverageDuration
	{
		get
		{
			if (_IpfsInstanceJobAverageDuration == null)
			{
				_IpfsInstanceJobAverageDuration = new PCID(1336449700u);
			}
			return _IpfsInstanceJobAverageDuration;
		}
	}

	public static PCID IpfsInstanceJobAverageDurationBase
	{
		get
		{
			if (_IpfsInstanceJobAverageDurationBase == null)
			{
				_IpfsInstanceJobAverageDurationBase = new PCID(1351657778u);
			}
			return _IpfsInstanceJobAverageDurationBase;
		}
	}

	public static PCID IpfsInstanceJobStartedRate
	{
		get
		{
			if (_IpfsInstanceJobStartedRate == null)
			{
				_IpfsInstanceJobStartedRate = new PCID(459482187u);
			}
			return _IpfsInstanceJobStartedRate;
		}
	}

	public static PCID IpfsInstanceJobFinishedRate
	{
		get
		{
			if (_IpfsInstanceJobFinishedRate == null)
			{
				_IpfsInstanceJobFinishedRate = new PCID(995607221u);
			}
			return _IpfsInstanceJobFinishedRate;
		}
	}

	public static PCID IpfsInstanceSessionAverageDuration
	{
		get
		{
			if (_IpfsInstanceSessionAverageDuration == null)
			{
				_IpfsInstanceSessionAverageDuration = new PCID(508339108u);
			}
			return _IpfsInstanceSessionAverageDuration;
		}
	}

	public static PCID IpfsInstanceSessionAverageDurationBase
	{
		get
		{
			if (_IpfsInstanceSessionAverageDurationBase == null)
			{
				_IpfsInstanceSessionAverageDurationBase = new PCID(1533641857u);
			}
			return _IpfsInstanceSessionAverageDurationBase;
		}
	}

	public static PCID IpfsInstanceSessionStartedRate
	{
		get
		{
			if (_IpfsInstanceSessionStartedRate == null)
			{
				_IpfsInstanceSessionStartedRate = new PCID(1320812392u);
			}
			return _IpfsInstanceSessionStartedRate;
		}
	}

	public static PCID IpfsInstanceSessionFinishedRate
	{
		get
		{
			if (_IpfsInstanceSessionFinishedRate == null)
			{
				_IpfsInstanceSessionFinishedRate = new PCID(510868840u);
			}
			return _IpfsInstanceSessionFinishedRate;
		}
	}

	public static PCID IpfsInstanceSubmitAverageDuration
	{
		get
		{
			if (_IpfsInstanceSubmitAverageDuration == null)
			{
				_IpfsInstanceSubmitAverageDuration = new PCID(1577475678u);
			}
			return _IpfsInstanceSubmitAverageDuration;
		}
	}

	public static PCID IpfsInstanceSubmitAverageDurationBase
	{
		get
		{
			if (_IpfsInstanceSubmitAverageDurationBase == null)
			{
				_IpfsInstanceSubmitAverageDurationBase = new PCID(1259604347u);
			}
			return _IpfsInstanceSubmitAverageDurationBase;
		}
	}

	public static PCID IpfsInstanceSubmitStartedRate
	{
		get
		{
			if (_IpfsInstanceSubmitStartedRate == null)
			{
				_IpfsInstanceSubmitStartedRate = new PCID(408126316u);
			}
			return _IpfsInstanceSubmitStartedRate;
		}
	}

	public static PCID IpfsInstanceSubmitFinishedRate
	{
		get
		{
			if (_IpfsInstanceSubmitFinishedRate == null)
			{
				_IpfsInstanceSubmitFinishedRate = new PCID(200336454u);
			}
			return _IpfsInstanceSubmitFinishedRate;
		}
	}

	public static PCID IpfsInstanceSubmitFailureRate
	{
		get
		{
			if (_IpfsInstanceSubmitFailureRate == null)
			{
				_IpfsInstanceSubmitFailureRate = new PCID(1841638406u);
			}
			return _IpfsInstanceSubmitFailureRate;
		}
	}

	public static PCID IpfsInstanceQueryAverageDuration
	{
		get
		{
			if (_IpfsInstanceQueryAverageDuration == null)
			{
				_IpfsInstanceQueryAverageDuration = new PCID(290136612u);
			}
			return _IpfsInstanceQueryAverageDuration;
		}
	}

	public static PCID IpfsInstanceQueryAverageDurationBase
	{
		get
		{
			if (_IpfsInstanceQueryAverageDurationBase == null)
			{
				_IpfsInstanceQueryAverageDurationBase = new PCID(1836318691u);
			}
			return _IpfsInstanceQueryAverageDurationBase;
		}
	}

	public static PCID IpfsInstanceQueryStartedRate
	{
		get
		{
			if (_IpfsInstanceQueryStartedRate == null)
			{
				_IpfsInstanceQueryStartedRate = new PCID(1781720575u);
			}
			return _IpfsInstanceQueryStartedRate;
		}
	}

	public static PCID IpfsInstanceQueryFinishedRate
	{
		get
		{
			if (_IpfsInstanceQueryFinishedRate == null)
			{
				_IpfsInstanceQueryFinishedRate = new PCID(1788232396u);
			}
			return _IpfsInstanceQueryFinishedRate;
		}
	}

	public static PCID IpfsInstanceQueryFailureRate
	{
		get
		{
			if (_IpfsInstanceQueryFailureRate == null)
			{
				_IpfsInstanceQueryFailureRate = new PCID(530860695u);
			}
			return _IpfsInstanceQueryFailureRate;
		}
	}

	public static PCID IpfsInstanceCache_Count
	{
		get
		{
			if (_IpfsInstanceCache_Count == null)
			{
				_IpfsInstanceCache_Count = new PCID(212508336u);
			}
			return _IpfsInstanceCache_Count;
		}
	}

	public static PCID IpfsInstanceLiveSolutionObjects
	{
		get
		{
			if (_IpfsInstanceLiveSolutionObjects == null)
			{
				_IpfsInstanceLiveSolutionObjects = new PCID(32675811u);
			}
			return _IpfsInstanceLiveSolutionObjects;
		}
	}

	public static PCID IpfsInstanceLiveDocumentObjects
	{
		get
		{
			if (_IpfsInstanceLiveDocumentObjects == null)
			{
				_IpfsInstanceLiveDocumentObjects = new PCID(192940329u);
			}
			return _IpfsInstanceLiveDocumentObjects;
		}
	}

	public static PCID IpfsInstanceAssembliesInMemory
	{
		get
		{
			if (_IpfsInstanceAssembliesInMemory == null)
			{
				_IpfsInstanceAssembliesInMemory = new PCID(1726860726u);
			}
			return _IpfsInstanceAssembliesInMemory;
		}
	}

	public static PCID PpsElementTotalReads
	{
		get
		{
			if (_PpsElementTotalReads == null)
			{
				_PpsElementTotalReads = new PCID(481494937u);
			}
			return _PpsElementTotalReads;
		}
	}

	public static PCID PpsElementReadsSec
	{
		get
		{
			if (_PpsElementReadsSec == null)
			{
				_PpsElementReadsSec = new PCID(729250849u);
			}
			return _PpsElementReadsSec;
		}
	}

	public static PCID PpsElementCacheHit
	{
		get
		{
			if (_PpsElementCacheHit == null)
			{
				_PpsElementCacheHit = new PCID(1984124820u);
			}
			return _PpsElementCacheHit;
		}
	}

	public static PCID PpsElementCacheHitBase
	{
		get
		{
			if (_PpsElementCacheHitBase == null)
			{
				_PpsElementCacheHitBase = new PCID(87911432u);
			}
			return _PpsElementCacheHitBase;
		}
	}

	public static PCID PpsMetaDataTotalQueries
	{
		get
		{
			if (_PpsMetaDataTotalQueries == null)
			{
				_PpsMetaDataTotalQueries = new PCID(11031194u);
			}
			return _PpsMetaDataTotalQueries;
		}
	}

	public static PCID PpsMetaDataQueriesSec
	{
		get
		{
			if (_PpsMetaDataQueriesSec == null)
			{
				_PpsMetaDataQueriesSec = new PCID(748878618u);
			}
			return _PpsMetaDataQueriesSec;
		}
	}

	public static PCID PpsMetaDataLastLatency
	{
		get
		{
			if (_PpsMetaDataLastLatency == null)
			{
				_PpsMetaDataLastLatency = new PCID(138890810u);
			}
			return _PpsMetaDataLastLatency;
		}
	}

	public static PCID PpsMetaDataAverageLatency
	{
		get
		{
			if (_PpsMetaDataAverageLatency == null)
			{
				_PpsMetaDataAverageLatency = new PCID(1467182430u);
			}
			return _PpsMetaDataAverageLatency;
		}
	}

	public static PCID PpsMetaDataAverageLatencyBase
	{
		get
		{
			if (_PpsMetaDataAverageLatencyBase == null)
			{
				_PpsMetaDataAverageLatencyBase = new PCID(1429607830u);
			}
			return _PpsMetaDataAverageLatencyBase;
		}
	}

	public static PCID PpsMetaDataCacheHit
	{
		get
		{
			if (_PpsMetaDataCacheHit == null)
			{
				_PpsMetaDataCacheHit = new PCID(1868231063u);
			}
			return _PpsMetaDataCacheHit;
		}
	}

	public static PCID PpsMetaDataCacheHitBase
	{
		get
		{
			if (_PpsMetaDataCacheHitBase == null)
			{
				_PpsMetaDataCacheHitBase = new PCID(760998446u);
			}
			return _PpsMetaDataCacheHitBase;
		}
	}

	public static PCID PpsViewTotalReads
	{
		get
		{
			if (_PpsViewTotalReads == null)
			{
				_PpsViewTotalReads = new PCID(200161732u);
			}
			return _PpsViewTotalReads;
		}
	}

	public static PCID PpsViewReadsSec
	{
		get
		{
			if (_PpsViewReadsSec == null)
			{
				_PpsViewReadsSec = new PCID(1532848940u);
			}
			return _PpsViewReadsSec;
		}
	}

	public static PCID PpsViewCacheHit
	{
		get
		{
			if (_PpsViewCacheHit == null)
			{
				_PpsViewCacheHit = new PCID(107561119u);
			}
			return _PpsViewCacheHit;
		}
	}

	public static PCID PpsViewCacheHitBase
	{
		get
		{
			if (_PpsViewCacheHitBase == null)
			{
				_PpsViewCacheHitBase = new PCID(990709962u);
			}
			return _PpsViewCacheHitBase;
		}
	}

	public static PCID PpsViewLastLatency
	{
		get
		{
			if (_PpsViewLastLatency == null)
			{
				_PpsViewLastLatency = new PCID(1599150240u);
			}
			return _PpsViewLastLatency;
		}
	}

	public static PCID PpsViewAverageLatency
	{
		get
		{
			if (_PpsViewAverageLatency == null)
			{
				_PpsViewAverageLatency = new PCID(1241996777u);
			}
			return _PpsViewAverageLatency;
		}
	}

	public static PCID PpsViewAverageLatencyBase
	{
		get
		{
			if (_PpsViewAverageLatencyBase == null)
			{
				_PpsViewAverageLatencyBase = new PCID(129677024u);
			}
			return _PpsViewAverageLatencyBase;
		}
	}

	public static PCID PpsParameterTotalQueries
	{
		get
		{
			if (_PpsParameterTotalQueries == null)
			{
				_PpsParameterTotalQueries = new PCID(1642494538u);
			}
			return _PpsParameterTotalQueries;
		}
	}

	public static PCID PpsParameterQueriesSec
	{
		get
		{
			if (_PpsParameterQueriesSec == null)
			{
				_PpsParameterQueriesSec = new PCID(925722049u);
			}
			return _PpsParameterQueriesSec;
		}
	}

	public static PCID PpsParameterLastLatency
	{
		get
		{
			if (_PpsParameterLastLatency == null)
			{
				_PpsParameterLastLatency = new PCID(2015756326u);
			}
			return _PpsParameterLastLatency;
		}
	}

	public static PCID PpsParameterAverageLatency
	{
		get
		{
			if (_PpsParameterAverageLatency == null)
			{
				_PpsParameterAverageLatency = new PCID(2141048580u);
			}
			return _PpsParameterAverageLatency;
		}
	}

	public static PCID PpsParameterAverageLatencyBase
	{
		get
		{
			if (_PpsParameterAverageLatencyBase == null)
			{
				_PpsParameterAverageLatencyBase = new PCID(1571879824u);
			}
			return _PpsParameterAverageLatencyBase;
		}
	}

	public static PCID PpsParameterCacheHit
	{
		get
		{
			if (_PpsParameterCacheHit == null)
			{
				_PpsParameterCacheHit = new PCID(1734677988u);
			}
			return _PpsParameterCacheHit;
		}
	}

	public static PCID PpsParameterCacheHitBase
	{
		get
		{
			if (_PpsParameterCacheHitBase == null)
			{
				_PpsParameterCacheHitBase = new PCID(1276494590u);
			}
			return _PpsParameterCacheHitBase;
		}
	}

	public static PCID PpsApplicationProxyCacheHit
	{
		get
		{
			if (_PpsApplicationProxyCacheHit == null)
			{
				_PpsApplicationProxyCacheHit = new PCID(1667425490u);
			}
			return _PpsApplicationProxyCacheHit;
		}
	}

	public static PCID PpsApplicationProxyCacheHitBase
	{
		get
		{
			if (_PpsApplicationProxyCacheHitBase == null)
			{
				_PpsApplicationProxyCacheHitBase = new PCID(214228242u);
			}
			return _PpsApplicationProxyCacheHitBase;
		}
	}

	public static PCID PpsApplicationCacheHit
	{
		get
		{
			if (_PpsApplicationCacheHit == null)
			{
				_PpsApplicationCacheHit = new PCID(672674868u);
			}
			return _PpsApplicationCacheHit;
		}
	}

	public static PCID PpsApplicationCacheHitBase
	{
		get
		{
			if (_PpsApplicationCacheHitBase == null)
			{
				_PpsApplicationCacheHitBase = new PCID(1967401250u);
			}
			return _PpsApplicationCacheHitBase;
		}
	}

	public static PCID TransSrvTimerJobDuration
	{
		get
		{
			if (_TransSrvTimerJobDuration == null)
			{
				_TransSrvTimerJobDuration = new PCID(176350105u);
			}
			return _TransSrvTimerJobDuration;
		}
	}

	public static PCID TransSrvTimerJobDurationBase
	{
		get
		{
			if (_TransSrvTimerJobDurationBase == null)
			{
				_TransSrvTimerJobDurationBase = new PCID(1389788767u);
			}
			return _TransSrvTimerJobDurationBase;
		}
	}

	public static PCID TransSrvOmJobStart
	{
		get
		{
			if (_TransSrvOmJobStart == null)
			{
				_TransSrvOmJobStart = new PCID(1962118545u);
			}
			return _TransSrvOmJobStart;
		}
	}

	public static PCID TransSrvOmJobStartBase
	{
		get
		{
			if (_TransSrvOmJobStartBase == null)
			{
				_TransSrvOmJobStartBase = new PCID(747757417u);
			}
			return _TransSrvOmJobStartBase;
		}
	}

	public static PCID OneSiteProvisioning_ProvisionRate
	{
		get
		{
			if (_OneSiteProvisioning_ProvisionRate == null)
			{
				_OneSiteProvisioning_ProvisionRate = new PCID(1525384513u);
			}
			return _OneSiteProvisioning_ProvisionRate;
		}
	}

	public static PCID OneSiteProvisioning_SuccessfulProvisionCalls
	{
		get
		{
			if (_OneSiteProvisioning_SuccessfulProvisionCalls == null)
			{
				_OneSiteProvisioning_SuccessfulProvisionCalls = new PCID(2023178340u);
			}
			return _OneSiteProvisioning_SuccessfulProvisionCalls;
		}
	}

	public static PCID OneSiteProvisioning_FailedProvisionCalls
	{
		get
		{
			if (_OneSiteProvisioning_FailedProvisionCalls == null)
			{
				_OneSiteProvisioning_FailedProvisionCalls = new PCID(1254032313u);
			}
			return _OneSiteProvisioning_FailedProvisionCalls;
		}
	}

	public static PCID ExpressSiteProvisioning_ProvisionRate
	{
		get
		{
			if (_ExpressSiteProvisioning_ProvisionRate == null)
			{
				_ExpressSiteProvisioning_ProvisionRate = new PCID(588157218u);
			}
			return _ExpressSiteProvisioning_ProvisionRate;
		}
	}

	public static PCID ExpressSiteProvisioning_SuccessfulProvisionCalls
	{
		get
		{
			if (_ExpressSiteProvisioning_SuccessfulProvisionCalls == null)
			{
				_ExpressSiteProvisioning_SuccessfulProvisionCalls = new PCID(1117446086u);
			}
			return _ExpressSiteProvisioning_SuccessfulProvisionCalls;
		}
	}

	public static PCID ExpressSiteProvisioning_FailedProvisionCalls
	{
		get
		{
			if (_ExpressSiteProvisioning_FailedProvisionCalls == null)
			{
				_ExpressSiteProvisioning_FailedProvisionCalls = new PCID(488055645u);
			}
			return _ExpressSiteProvisioning_FailedProvisionCalls;
		}
	}

	public static PCID SiteDesignerActivation_ActivationRate
	{
		get
		{
			if (_SiteDesignerActivation_ActivationRate == null)
			{
				_SiteDesignerActivation_ActivationRate = new PCID(257670743u);
			}
			return _SiteDesignerActivation_ActivationRate;
		}
	}

	public static PCID SiteDesignerActivation_SuccessfulCalls
	{
		get
		{
			if (_SiteDesignerActivation_SuccessfulCalls == null)
			{
				_SiteDesignerActivation_SuccessfulCalls = new PCID(1899158751u);
			}
			return _SiteDesignerActivation_SuccessfulCalls;
		}
	}

	public static PCID SiteDesignerActivation_FailedCalls
	{
		get
		{
			if (_SiteDesignerActivation_FailedCalls == null)
			{
				_SiteDesignerActivation_FailedCalls = new PCID(836880497u);
			}
			return _SiteDesignerActivation_FailedCalls;
		}
	}

	public static PCID CredentialsRetrievedPerSecond
	{
		get
		{
			if (_CredentialsRetrievedPerSecond == null)
			{
				_CredentialsRetrievedPerSecond = new PCID(1418182776u);
			}
			return _CredentialsRetrievedPerSecond;
		}
	}

	public static PCID CredentialsSetPerSecond
	{
		get
		{
			if (_CredentialsSetPerSecond == null)
			{
				_CredentialsSetPerSecond = new PCID(1277315512u);
			}
			return _CredentialsSetPerSecond;
		}
	}

	public static PCID TicketsIssuedPerSecond
	{
		get
		{
			if (_TicketsIssuedPerSecond == null)
			{
				_TicketsIssuedPerSecond = new PCID(1947489299u);
			}
			return _TicketsIssuedPerSecond;
		}
	}

	public static PCID TicketsRedeemedPerSecond
	{
		get
		{
			if (_TicketsRedeemedPerSecond == null)
			{
				_TicketsRedeemedPerSecond = new PCID(731193225u);
			}
			return _TicketsRedeemedPerSecond;
		}
	}

	public static PCID VsrvVGSDataRefreshTime
	{
		get
		{
			if (_VsrvVGSDataRefreshTime == null)
			{
				_VsrvVGSDataRefreshTime = new PCID(1118861530u);
			}
			return _VsrvVGSDataRefreshTime;
		}
	}

	public static PCID VsrvVGSDataRefreshTimeBase
	{
		get
		{
			if (_VsrvVGSDataRefreshTimeBase == null)
			{
				_VsrvVGSDataRefreshTimeBase = new PCID(879781003u);
			}
			return _VsrvVGSDataRefreshTimeBase;
		}
	}

	public static PCID VsrvVGSDataBindingTime
	{
		get
		{
			if (_VsrvVGSDataBindingTime == null)
			{
				_VsrvVGSDataBindingTime = new PCID(596295096u);
			}
			return _VsrvVGSDataBindingTime;
		}
	}

	public static PCID VsrvVGSDataBindingTimeBase
	{
		get
		{
			if (_VsrvVGSDataBindingTimeBase == null)
			{
				_VsrvVGSDataBindingTimeBase = new PCID(1606936901u);
			}
			return _VsrvVGSDataBindingTimeBase;
		}
	}

	public static PCID VsrvVGSRasterizationTime
	{
		get
		{
			if (_VsrvVGSRasterizationTime == null)
			{
				_VsrvVGSRasterizationTime = new PCID(192890637u);
			}
			return _VsrvVGSRasterizationTime;
		}
	}

	public static PCID VsrvVGSRasterizationTimeBase
	{
		get
		{
			if (_VsrvVGSRasterizationTimeBase == null)
			{
				_VsrvVGSRasterizationTimeBase = new PCID(1495017044u);
			}
			return _VsrvVGSRasterizationTimeBase;
		}
	}

	public static PCID VsrvVGSFileRetrievalAndParsingTime
	{
		get
		{
			if (_VsrvVGSFileRetrievalAndParsingTime == null)
			{
				_VsrvVGSFileRetrievalAndParsingTime = new PCID(1113565561u);
			}
			return _VsrvVGSFileRetrievalAndParsingTime;
		}
	}

	public static PCID VsrvVGSFileRetrievalAndParsingTimeBase
	{
		get
		{
			if (_VsrvVGSFileRetrievalAndParsingTimeBase == null)
			{
				_VsrvVGSFileRetrievalAndParsingTimeBase = new PCID(1536361917u);
			}
			return _VsrvVGSFileRetrievalAndParsingTimeBase;
		}
	}

	public static PCID VsrvVGSRequestProcessingTime
	{
		get
		{
			if (_VsrvVGSRequestProcessingTime == null)
			{
				_VsrvVGSRequestProcessingTime = new PCID(392903727u);
			}
			return _VsrvVGSRequestProcessingTime;
		}
	}

	public static PCID VsrvVGSRequestProcessingTimeBase
	{
		get
		{
			if (_VsrvVGSRequestProcessingTimeBase == null)
			{
				_VsrvVGSRequestProcessingTimeBase = new PCID(1700818055u);
			}
			return _VsrvVGSRequestProcessingTimeBase;
		}
	}

	public static PCID VsrvVGSTextDataBindingTime
	{
		get
		{
			if (_VsrvVGSTextDataBindingTime == null)
			{
				_VsrvVGSTextDataBindingTime = new PCID(107694121u);
			}
			return _VsrvVGSTextDataBindingTime;
		}
	}

	public static PCID VsrvVGSTextDataBindingTimeBase
	{
		get
		{
			if (_VsrvVGSTextDataBindingTimeBase == null)
			{
				_VsrvVGSTextDataBindingTimeBase = new PCID(978716483u);
			}
			return _VsrvVGSTextDataBindingTimeBase;
		}
	}

	public static PCID VsrvVGSRequestsReceivedPerSecond
	{
		get
		{
			if (_VsrvVGSRequestsReceivedPerSecond == null)
			{
				_VsrvVGSRequestsReceivedPerSecond = new PCID(1588334336u);
			}
			return _VsrvVGSRequestsReceivedPerSecond;
		}
	}

	public static PCID VsrvVGSShapeBuildingTime
	{
		get
		{
			if (_VsrvVGSShapeBuildingTime == null)
			{
				_VsrvVGSShapeBuildingTime = new PCID(1171536369u);
			}
			return _VsrvVGSShapeBuildingTime;
		}
	}

	public static PCID VsrvVGSShapeBuildingTimeBase
	{
		get
		{
			if (_VsrvVGSShapeBuildingTimeBase == null)
			{
				_VsrvVGSShapeBuildingTimeBase = new PCID(1170676301u);
			}
			return _VsrvVGSShapeBuildingTimeBase;
		}
	}

	public static PCID VsrvVGSFileRetrievalTime
	{
		get
		{
			if (_VsrvVGSFileRetrievalTime == null)
			{
				_VsrvVGSFileRetrievalTime = new PCID(1641431568u);
			}
			return _VsrvVGSFileRetrievalTime;
		}
	}

	public static PCID VsrvVGSFileRetrievalTimeBase
	{
		get
		{
			if (_VsrvVGSFileRetrievalTimeBase == null)
			{
				_VsrvVGSFileRetrievalTimeBase = new PCID(413736712u);
			}
			return _VsrvVGSFileRetrievalTimeBase;
		}
	}

	public static PCID VsrvVGSFileParsingTime
	{
		get
		{
			if (_VsrvVGSFileParsingTime == null)
			{
				_VsrvVGSFileParsingTime = new PCID(164496383u);
			}
			return _VsrvVGSFileParsingTime;
		}
	}

	public static PCID VsrvVGSFileParsingTimeBase
	{
		get
		{
			if (_VsrvVGSFileParsingTimeBase == null)
			{
				_VsrvVGSFileParsingTimeBase = new PCID(1326056460u);
			}
			return _VsrvVGSFileParsingTimeBase;
		}
	}

	public static PCID VsrvVGSDataRecalcTime
	{
		get
		{
			if (_VsrvVGSDataRecalcTime == null)
			{
				_VsrvVGSDataRecalcTime = new PCID(783315667u);
			}
			return _VsrvVGSDataRecalcTime;
		}
	}

	public static PCID VsrvVGSDataRecalcTimeBase
	{
		get
		{
			if (_VsrvVGSDataRecalcTimeBase == null)
			{
				_VsrvVGSDataRecalcTimeBase = new PCID(797680443u);
			}
			return _VsrvVGSDataRecalcTimeBase;
		}
	}

	public static PCID VsrvVGSFormulaParsingTime
	{
		get
		{
			if (_VsrvVGSFormulaParsingTime == null)
			{
				_VsrvVGSFormulaParsingTime = new PCID(1835036493u);
			}
			return _VsrvVGSFormulaParsingTime;
		}
	}

	public static PCID VsrvVGSFormulaParsingTimeBase
	{
		get
		{
			if (_VsrvVGSFormulaParsingTimeBase == null)
			{
				_VsrvVGSFormulaParsingTimeBase = new PCID(1748398615u);
			}
			return _VsrvVGSFormulaParsingTimeBase;
		}
	}

	public static PCID VsrvVWARequestsReceivedPerSecond
	{
		get
		{
			if (_VsrvVWARequestsReceivedPerSecond == null)
			{
				_VsrvVWARequestsReceivedPerSecond = new PCID(1405140296u);
			}
			return _VsrvVWARequestsReceivedPerSecond;
		}
	}

	public static PCID VsrvVWARequestProcessingTime
	{
		get
		{
			if (_VsrvVWARequestProcessingTime == null)
			{
				_VsrvVWARequestProcessingTime = new PCID(1835009095u);
			}
			return _VsrvVWARequestProcessingTime;
		}
	}

	public static PCID VsrvVWARequestProcessingTimeBase
	{
		get
		{
			if (_VsrvVWARequestProcessingTimeBase == null)
			{
				_VsrvVWARequestProcessingTimeBase = new PCID(1745674033u);
			}
			return _VsrvVWARequestProcessingTimeBase;
		}
	}

	public static PCID VsrvVWARequestsWithErrorsPerSecond
	{
		get
		{
			if (_VsrvVWARequestsWithErrorsPerSecond == null)
			{
				_VsrvVWARequestsWithErrorsPerSecond = new PCID(1273998276u);
			}
			return _VsrvVWARequestsWithErrorsPerSecond;
		}
	}

	public static PCID VsrvVWAStaticContentInitialSendTime
	{
		get
		{
			if (_VsrvVWAStaticContentInitialSendTime == null)
			{
				_VsrvVWAStaticContentInitialSendTime = new PCID(2077690782u);
			}
			return _VsrvVWAStaticContentInitialSendTime;
		}
	}

	public static PCID VsrvVWAStaticContentInitialSendTimeBase
	{
		get
		{
			if (_VsrvVWAStaticContentInitialSendTimeBase == null)
			{
				_VsrvVWAStaticContentInitialSendTimeBase = new PCID(836214239u);
			}
			return _VsrvVWAStaticContentInitialSendTimeBase;
		}
	}

	public static PCID WdSrvTimerJobDuration
	{
		get
		{
			if (_WdSrvTimerJobDuration == null)
			{
				_WdSrvTimerJobDuration = new PCID(421837176u);
			}
			return _WdSrvTimerJobDuration;
		}
	}

	public static PCID WdSrvTimerJobDurationBase
	{
		get
		{
			if (_WdSrvTimerJobDurationBase == null)
			{
				_WdSrvTimerJobDurationBase = new PCID(641939027u);
			}
			return _WdSrvTimerJobDurationBase;
		}
	}

	public static PCID WdSrvOmJobStart
	{
		get
		{
			if (_WdSrvOmJobStart == null)
			{
				_WdSrvOmJobStart = new PCID(1417726424u);
			}
			return _WdSrvOmJobStart;
		}
	}

	public static PCID WdSrvOmJobStartBase
	{
		get
		{
			if (_WdSrvOmJobStartBase == null)
			{
				_WdSrvOmJobStartBase = new PCID(844384745u);
			}
			return _WdSrvOmJobStartBase;
		}
	}

	public static PCID EsEcsActiveSessions
	{
		get
		{
			if (_EsEcsActiveSessions == null)
			{
				_EsEcsActiveSessions = new PCID(382846127u);
			}
			return _EsEcsActiveSessions;
		}
	}

	public static PCID EsEcsAverageSessionTime
	{
		get
		{
			if (_EsEcsAverageSessionTime == null)
			{
				_EsEcsAverageSessionTime = new PCID(904259117u);
			}
			return _EsEcsAverageSessionTime;
		}
	}

	public static PCID EsEcsAverageSessionTimeBase
	{
		get
		{
			if (_EsEcsAverageSessionTimeBase == null)
			{
				_EsEcsAverageSessionTimeBase = new PCID(1979124843u);
			}
			return _EsEcsAverageSessionTimeBase;
		}
	}

	public static PCID EsEcsSessionsPerSecond
	{
		get
		{
			if (_EsEcsSessionsPerSecond == null)
			{
				_EsEcsSessionsPerSecond = new PCID(1045394095u);
			}
			return _EsEcsSessionsPerSecond;
		}
	}

	public static PCID EsEcsActiveRequests
	{
		get
		{
			if (_EsEcsActiveRequests == null)
			{
				_EsEcsActiveRequests = new PCID(268697701u);
			}
			return _EsEcsActiveRequests;
		}
	}

	public static PCID EsEcsAverageRequestTime
	{
		get
		{
			if (_EsEcsAverageRequestTime == null)
			{
				_EsEcsAverageRequestTime = new PCID(59556911u);
			}
			return _EsEcsAverageRequestTime;
		}
	}

	public static PCID EsEcsAverageRequestTimeBase
	{
		get
		{
			if (_EsEcsAverageRequestTimeBase == null)
			{
				_EsEcsAverageRequestTimeBase = new PCID(1139506440u);
			}
			return _EsEcsAverageRequestTimeBase;
		}
	}

	public static PCID EsEcsRequestsPerSecond
	{
		get
		{
			if (_EsEcsRequestsPerSecond == null)
			{
				_EsEcsRequestsPerSecond = new PCID(1331327490u);
			}
			return _EsEcsRequestsPerSecond;
		}
	}

	public static PCID EsEcsEditRequestsPerSecond
	{
		get
		{
			if (_EsEcsEditRequestsPerSecond == null)
			{
				_EsEcsEditRequestsPerSecond = new PCID(1169925540u);
			}
			return _EsEcsEditRequestsPerSecond;
		}
	}

	public static PCID EsEcsRequestsWithErrorsPerSecond
	{
		get
		{
			if (_EsEcsRequestsWithErrorsPerSecond == null)
			{
				_EsEcsRequestsWithErrorsPerSecond = new PCID(2038357142u);
			}
			return _EsEcsRequestsWithErrorsPerSecond;
		}
	}

	public static PCID EsEcsCurrentSizeOfMemoryCache
	{
		get
		{
			if (_EsEcsCurrentSizeOfMemoryCache == null)
			{
				_EsEcsCurrentSizeOfMemoryCache = new PCID(1837261598u);
			}
			return _EsEcsCurrentSizeOfMemoryCache;
		}
	}

	public static PCID EsEcsCurrentSizeOfWorkbookCache
	{
		get
		{
			if (_EsEcsCurrentSizeOfWorkbookCache == null)
			{
				_EsEcsCurrentSizeOfWorkbookCache = new PCID(576056327u);
			}
			return _EsEcsCurrentSizeOfWorkbookCache;
		}
	}

	public static PCID EsEcsRenderedChartsRequestsPerSecond
	{
		get
		{
			if (_EsEcsRenderedChartsRequestsPerSecond == null)
			{
				_EsEcsRenderedChartsRequestsPerSecond = new PCID(155808175u);
			}
			return _EsEcsRenderedChartsRequestsPerSecond;
		}
	}

	public static PCID EsEcsCachedChartsRequestsPerSecond
	{
		get
		{
			if (_EsEcsCachedChartsRequestsPerSecond == null)
			{
				_EsEcsCachedChartsRequestsPerSecond = new PCID(1660289757u);
			}
			return _EsEcsCachedChartsRequestsPerSecond;
		}
	}

	public static PCID EsEcsCurrentHealth
	{
		get
		{
			if (_EsEcsCurrentHealth == null)
			{
				_EsEcsCurrentHealth = new PCID(1674010033u);
			}
			return _EsEcsCurrentHealth;
		}
	}

	public static PCID EsEcsActiveEditSessions
	{
		get
		{
			if (_EsEcsActiveEditSessions == null)
			{
				_EsEcsActiveEditSessions = new PCID(1139374489u);
			}
			return _EsEcsActiveEditSessions;
		}
	}

	public static PCID EsProxyRequestsPerSecond
	{
		get
		{
			if (_EsProxyRequestsPerSecond == null)
			{
				_EsProxyRequestsPerSecond = new PCID(1590655980u);
			}
			return _EsProxyRequestsPerSecond;
		}
	}

	public static PCID EsProxyActiveRequests
	{
		get
		{
			if (_EsProxyActiveRequests == null)
			{
				_EsProxyActiveRequests = new PCID(1678436648u);
			}
			return _EsProxyActiveRequests;
		}
	}

	public static PCID EsProxyAverageRequestTime
	{
		get
		{
			if (_EsProxyAverageRequestTime == null)
			{
				_EsProxyAverageRequestTime = new PCID(1769650453u);
			}
			return _EsProxyAverageRequestTime;
		}
	}

	public static PCID EsProxyAverageRequestTimeBase
	{
		get
		{
			if (_EsProxyAverageRequestTimeBase == null)
			{
				_EsProxyAverageRequestTimeBase = new PCID(627754504u);
			}
			return _EsProxyAverageRequestTimeBase;
		}
	}

	public static PCID EsWfePendingRESTRequests
	{
		get
		{
			if (_EsWfePendingRESTRequests == null)
			{
				_EsWfePendingRESTRequests = new PCID(886248685u);
			}
			return _EsWfePendingRESTRequests;
		}
	}

	public static PCID EsWfeActiveRESTSessions
	{
		get
		{
			if (_EsWfeActiveRESTSessions == null)
			{
				_EsWfeActiveRESTSessions = new PCID(1648896435u);
			}
			return _EsWfeActiveRESTSessions;
		}
	}

	public static PCID EsWfeAverageRESTSessionDuration
	{
		get
		{
			if (_EsWfeAverageRESTSessionDuration == null)
			{
				_EsWfeAverageRESTSessionDuration = new PCID(1580854468u);
			}
			return _EsWfeAverageRESTSessionDuration;
		}
	}

	public static PCID EsWfeAverageRESTSessionDurationBase
	{
		get
		{
			if (_EsWfeAverageRESTSessionDurationBase == null)
			{
				_EsWfeAverageRESTSessionDurationBase = new PCID(1383636525u);
			}
			return _EsWfeAverageRESTSessionDurationBase;
		}
	}

	public static PCID EsEwrAverageRequestTime
	{
		get
		{
			if (_EsEwrAverageRequestTime == null)
			{
				_EsEwrAverageRequestTime = new PCID(329004236u);
			}
			return _EsEwrAverageRequestTime;
		}
	}

	public static PCID EsEwrAverageRequestTimeBase
	{
		get
		{
			if (_EsEwrAverageRequestTimeBase == null)
			{
				_EsEwrAverageRequestTimeBase = new PCID(1183301263u);
			}
			return _EsEwrAverageRequestTimeBase;
		}
	}

	public static PCID EsEwrChartImageRequestsPerSecond
	{
		get
		{
			if (_EsEwrChartImageRequestsPerSecond == null)
			{
				_EsEwrChartImageRequestsPerSecond = new PCID(878988637u);
			}
			return _EsEwrChartImageRequestsPerSecond;
		}
	}

	public static PCID EsEwrChartImageAverageRequestTime
	{
		get
		{
			if (_EsEwrChartImageAverageRequestTime == null)
			{
				_EsEwrChartImageAverageRequestTime = new PCID(1035193837u);
			}
			return _EsEwrChartImageAverageRequestTime;
		}
	}

	public static PCID EsEwrChartImageAverageRequestTimeBase
	{
		get
		{
			if (_EsEwrChartImageAverageRequestTimeBase == null)
			{
				_EsEwrChartImageAverageRequestTimeBase = new PCID(791943992u);
			}
			return _EsEwrChartImageAverageRequestTimeBase;
		}
	}

	public static PCID EsEwrAverageGridContentRequestTime
	{
		get
		{
			if (_EsEwrAverageGridContentRequestTime == null)
			{
				_EsEwrAverageGridContentRequestTime = new PCID(1844916481u);
			}
			return _EsEwrAverageGridContentRequestTime;
		}
	}

	public static PCID EsEwrAverageGridContentRequestTimeBase
	{
		get
		{
			if (_EsEwrAverageGridContentRequestTimeBase == null)
			{
				_EsEwrAverageGridContentRequestTimeBase = new PCID(908915731u);
			}
			return _EsEwrAverageGridContentRequestTimeBase;
		}
	}

	public static PCID EsEwrAverageDeserializeTime
	{
		get
		{
			if (_EsEwrAverageDeserializeTime == null)
			{
				_EsEwrAverageDeserializeTime = new PCID(1951954534u);
			}
			return _EsEwrAverageDeserializeTime;
		}
	}

	public static PCID EsEwrAverageDeserializeTimeBase
	{
		get
		{
			if (_EsEwrAverageDeserializeTimeBase == null)
			{
				_EsEwrAverageDeserializeTimeBase = new PCID(1431388949u);
			}
			return _EsEwrAverageDeserializeTimeBase;
		}
	}

	public static PCID EsEwrAJAXRequestsPerSecond
	{
		get
		{
			if (_EsEwrAJAXRequestsPerSecond == null)
			{
				_EsEwrAJAXRequestsPerSecond = new PCID(691609851u);
			}
			return _EsEwrAJAXRequestsPerSecond;
		}
	}

	private PCID(uint value)
		: base(value)
	{
	}
}
