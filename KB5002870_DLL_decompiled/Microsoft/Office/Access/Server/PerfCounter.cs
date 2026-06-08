using System.Collections.Generic;

namespace Microsoft.Office.Access.Server;

internal static class PerfCounter
{
	public enum PerfCounterType
	{
		Count,
		Rate,
		AverageTimer,
		AverageBase,
		SampleFraction
	}

	public struct PerfCounterMetadata
	{
		public string Id;

		public PerfCounterType Type;
	}

	private static class HostEnvironment
	{
		internal static ISimplePerfCounterAdapter PerfCounterAdapter => AccessServicesHost.Host.PerfCounterAdapter;
	}

	public enum PerfCounterId
	{
		ConversionActiveRequests,
		ConversionActiveGetData,
		ConversionBackendCacheItemNotFound,
		ConversionBackendCacheItemInProgress,
		ConversionFailedRequests,
		ConversionGetDataServiceBusy,
		ConversionLoadBalancerDispatchedRequests,
		ConversionProcessRequestServiceBusy,
		ConversionQueuedRequests,
		ConversionReceivedResponses,
		ConversionRequestsInProgress,
		ConversionRequestsProcessed,
		ConversionTimedoutRequests,
		ConversionWordDocumentToPng,
		ConversionWordDocumentToSilverlight,
		ConversionPowerpointSlideshowToPng,
		ConversionPowerpointReadingViewToPng,
		ConversionPowerPointStaticView,
		ConversionWordMobileImage,
		ConversionWordAccessiblePdf,
		ConversionWordAutoPrintPdf,
		ConversionWordDocx,
		ConversionPowerPointPptx,
		ConversionOtherFormats,
		ConversionRequestWordPngMainCacheHit,
		ConversionRequestWordSilverlightMainCacheHit,
		ConversionRequestPowerpointSlideshowMainCacheHit,
		ConversionRequestPowerpointReadingViewMainCacheHit,
		ConversionRequestPowerPointStaticViewMainCacheHit,
		ConversionRequestWordMobileImageMainCacheHit,
		ConversionRequestWordAccessiblePdfMainCacheHit,
		ConversionRequestWordAutoPrintPdfMainCacheHit,
		ConversionRequestWordDocxMainCacheHit,
		ConversionRequestPowerPointPptxMainCacheHit,
		ConversionRequestOtherFormatsMainCacheHit,
		ConversionRequestWordPngBackendCacheHit,
		ConversionRequestWordSilverlightBackendCacheHit,
		ConversionRequestPowerpointSlideshowBackendCacheHit,
		ConversionRequestPowerpointReadingViewBackendCacheHit,
		ConversionRequestPowerPointStaticViewBackendCacheHit,
		ConversionRequestWordMobileImageBackendCacheHit,
		ConversionRequestWordAccessiblePdfBackendCacheHit,
		ConversionRequestWordAutoPrintPdfBackendCacheHit,
		ConversionRequestWordDocxBackendCacheHit,
		ConversionRequestPowerPointPptxBackendCacheHit,
		ConversionRequestOtherFormatsBackendCacheHit,
		ConversionRequestWordPngNotCached,
		ConversionRequestWordSilverlightNotCached,
		ConversionRequestPowerpointSlideshowNotCached,
		ConversionRequestPowerpointReadingViewNotCached,
		ConversionRequestPowerPointStaticViewNotCached,
		ConversionRequestWordMobileImageNotCached,
		ConversionRequestWordAccessiblePdfNotCached,
		ConversionRequestWordAutoPrintPdfNotCached,
		ConversionRequestWordDocxNotCached,
		ConversionRequestPowerPointPptxNotCached,
		ConversionRequestOtherFormatsNotCached,
		ConversionCompletedTimeWordDocumentToPng,
		ConversionCompletedTimeWordDocumentToPngBase,
		ConversionCompletedTimeWordDocumentToSilverlight,
		ConversionCompletedTimeWordDocumentToSilverlightBase,
		ConversionCompletedTimePowerpointSlideshowToPng,
		ConversionCompletedTimePowerpointSlideshowToPngBase,
		ConversionCompletedTimePowerpointReadingViewToPng,
		ConversionCompletedTimePowerpointReadingViewToPngBase,
		ConversionCompletedTimePowerPointStaticView,
		ConversionCompletedTimePowerPointStaticViewBase,
		ConversionCompletedTimeWordMobileImage,
		ConversionCompletedTimeWordMobileImageBase,
		ConversionCompletedTimeWordAccessiblePdf,
		ConversionCompletedTimeWordAccessiblePdfBase,
		ConversionCompletedTimeWordAutoPrintPdf,
		ConversionCompletedTimeWordAutoPrintPdfBase,
		ConversionCompletedTimeWordDocx,
		ConversionCompletedTimeWordDocxBase,
		ConversionCompletedTimePowerPointPptx,
		ConversionCompletedTimePowerPointPptxBase,
		ConversionCompletedTimeOtherFormats,
		ConversionCompletedTimeOtherFormatsBase,
		ConversionResponseReadyTimeWordDocumentToPng,
		ConversionResponseReadyTimeWordDocumentToPngBase,
		ConversionResponseReadyTimeWordDocumentToSilverlight,
		ConversionResponseReadyTimeWordDocumentToSilverlightBase,
		ConversionResponseReadyTimePowerpointSlideshowToPng,
		ConversionResponseReadyTimePowerpointSlideshowToPngBase,
		ConversionResponseReadyTimePowerpointReadingViewToPng,
		ConversionResponseReadyTimePowerpointReadingViewToPngBase,
		ConversionResponseReadyTimePowerPointStaticView,
		ConversionResponseReadyTimePowerPointStaticViewBase,
		ConversionResponseReadyTimeWordMobileImage,
		ConversionResponseReadyTimeWordMobileImageBase,
		ConversionResponseReadyTimeWordAccessiblePdf,
		ConversionResponseReadyTimeWordAccessiblePdfBase,
		ConversionResponseReadyTimeWordAutoPrintPdf,
		ConversionResponseReadyTimeWordAutoPrintPdfBase,
		ConversionResponseReadyTimeWordDocx,
		ConversionResponseReadyTimeWordDocxBase,
		ConversionResponseReadyTimePowerPointPptx,
		ConversionResponseReadyTimePowerPointPptxBase,
		ConversionResponseReadyTimeOtherFormats,
		ConversionResponseReadyTimeOtherFormatsBase,
		ConversionRequestWaitTime,
		ConversionRequestWaitTimeBase,
		ConversionRequestDownloadTime,
		ConversionRequestDownloadTimeBase,
		ConversionRequestCacheUploadTime,
		ConversionRequestCacheUploadTimeBase,
		ConversionFailureOfAnyKindInViewer,
		WordViewerRenderViewPng,
		WordViewerCacheViewPng,
		WordViewerDownloadSizePng,
		WordViewerRenderViewSilverlight,
		WordViewerCacheViewSilverlight,
		WordViewerDownloadSizeSilverlight,
		WordViewerRenderViewMobileImage,
		WordViewerCacheViewMobileImage,
		WordViewerDownloadSizeMobileImage,
		WordViewerRenderViewAccessiblePdf,
		WordViewerCacheViewAccessiblePdf,
		WordViewerDownloadSizeAccessiblePdf,
		WordViewerRenderViewAutoPrintPdf,
		WordViewerCacheViewAutoPrintPdf,
		WordViewerDownloadSizeAutoPrintPdf,
		WordViewerRenderViewOtherFormats,
		WordViewerCacheViewOtherFormats,
		WordViewerDownloadSizeOtherFormats,
		PowerPointBroadcastTotalSessions,
		PowerPointBroadcastTotalViewers,
		PowerPointBroadcastActiveSessions,
		PowerPointBroadcastPutDataRequestsPerSecond,
		PowerPointBroadcastGetDataRequestsPerSecond,
		ConversionRequestFrontEndCacheHit,
		ConversionRequestFrontEndCacheWrite,
		ConversionRequestFrontEndCacheItemsCount,
		ConversionRequestFrontEndCacheCacheTrim,
		ConversionRequestFrontEndCacheCacheItemLifetime,
		ConversionRequestFrontEndCacheCacheItemLifetimeBase,
		PlaceholderCounter7,
		PlaceholderCounter8,
		PlaceholderCounter9,
		PlaceholderCounter10,
		PlaceholderCounter11,
		PlaceholderCounter12,
		PlaceholderCounter13,
		PlaceholderCounter14,
		PlaceholderCounter15,
		PlaceholderCounter16,
		PlaceholderCounter17,
		PlaceholderCounter18,
		PlaceholderCounter19,
		PlaceholderCounter20,
		PlaceholderCounter21,
		PlaceholderCounter22,
		PlaceholderCounter23,
		PlaceholderCounter24,
		PlaceholderCounter25,
		PlaceholderCounter26,
		PlaceholderCounter27,
		PlaceholderCounter28,
		PlaceholderCounter29,
		PlaceholderCounter30,
		PlaceholderCounter31,
		PlaceholderCounter32,
		PlaceholderCounter33,
		PlaceholderCounter34,
		PlaceholderCounter35,
		PlaceholderCounter36,
		PlaceholderCounter37,
		PlaceholderCounter38,
		PlaceholderCounter39,
		PlaceholderCounter40,
		PlaceholderCounter41,
		PlaceholderCounter42,
		PlaceholderCounter43,
		PlaceholderCounter44,
		PlaceholderCounter45,
		PlaceholderCounter46,
		PlaceholderCounter47,
		PlaceholderCounter48,
		PlaceholderCounter49,
		PlaceholderCounter50,
		PlaceholderCounter51,
		PlaceholderCounter52,
		PlaceholderCounter53,
		PlaceholderCounter54,
		PlaceholderCounter55,
		PlaceholderCounter56,
		PlaceholderCounter57,
		PlaceholderCounter58,
		PlaceholderCounter59,
		PlaceholderCounter60,
		PlaceholderCounter61,
		PlaceholderCounter62,
		PlaceholderCounter63,
		PlaceholderCounter64,
		PlaceholderCounter65,
		PlaceholderCounter66,
		PlaceholderCounter67,
		PlaceholderCounter68,
		PlaceholderCounter69,
		PlaceholderCounter70,
		PlaceholderCounter71,
		PlaceholderCounter72,
		PlaceholderCounter73,
		PlaceholderCounter74,
		PlaceholderCounter75,
		PlaceholderCounter76,
		PlaceholderCounter77,
		PlaceholderCounter78,
		PlaceholderCounter79,
		PlaceholderCounter80,
		PlaceholderCounter81,
		PlaceholderCounter82,
		PlaceholderCounter83,
		PlaceholderCounter84,
		PlaceholderCounter85,
		PlaceholderCounter86,
		PlaceholderCounter87,
		PlaceholderCounter88,
		PlaceholderCounter89,
		PlaceholderCounter90,
		PlaceholderCounter91,
		PlaceholderCounter92,
		PlaceholderCounter93,
		PlaceholderCounter94,
		PlaceholderCounter95,
		PlaceholderCounter96,
		PlaceholderCounter97,
		PlaceholderCounter98,
		PlaceholderCounter99,
		PlaceholderCounter100,
		WordViewerPageLoad,
		WordEditorPageLoad,
		OneNoteViewerPageLoad,
		OneNoteEditorPageLoad,
		OneNoteNewNotebook,
		PowerPointWeb_Frame_RenderTime,
		PowerPointWeb_Frame_RenderTimeBase,
		PowerPointWeb_Frame_ReadingViewRate,
		PowerPointWeb_Frame_EditingViewRate,
		PowerPointWeb_Frame_SlideShowViewRate,
		PowerPointWeb_Frame_AttendeeViewRate,
		PowerPointWeb_GetPresentationInfoXmlTime,
		PowerPointWeb_GetPresentationInfoXmlTimeBase,
		PowerPointWeb_GetPresentationInfoXmlRate,
		PowerPointWeb_GetSlideInfoTime,
		PowerPointWeb_GetSlideInfoTimeBase,
		PowerPointWeb_GetSlideInfoRate,
		PowerPointWeb_GetNotesHtmlServiceResultTime,
		PowerPointWeb_GetNotesHtmlServiceResultTimeBase,
		PowerPointWeb_GetNotesHtmlServiceResultRate,
		PowerPointWeb_GetEditPresInfoTime,
		PowerPointWeb_GetEditPresInfoTimeBase,
		PowerPointWeb_GetEditPresInfoRate,
		PowerPointWeb_GetEditSlideTime,
		PowerPointWeb_GetEditSlideTimeBase,
		PowerPointWeb_GetEditSlideRate,
		PowerPointWeb_MoveSlideTime,
		PowerPointWeb_MoveSlideTimeBase,
		PowerPointWeb_MoveSlideRate,
		PowerPointWeb_InsertSlideTime,
		PowerPointWeb_InsertSlideTimeBase,
		PowerPointWeb_InsertSlideRate,
		PowerPointWeb_DeleteAllCommentsTime,
		PowerPointWeb_DeleteAllCommentsTimeBase,
		PowerPointWeb_DeleteAllCommentsRate,
		PowerPointWeb_ReplaceTextTime,
		PowerPointWeb_ReplaceTextTimeBase,
		PowerPointWeb_ReplaceTextRate,
		PowerPointWeb_ClearPlaceholderTime,
		PowerPointWeb_ClearPlaceholderTimeBase,
		PowerPointWeb_ClearPlaceholderRate,
		PowerPointWeb_DeleteSlideTime,
		PowerPointWeb_DeleteSlideTimeBase,
		PowerPointWeb_DeleteSlideRate,
		PowerPointWeb_DuplicateSlideTime,
		PowerPointWeb_DuplicateSlideTimeBase,
		PowerPointWeb_DuplicateSlideRate,
		PowerPointWeb_ShowHideSlideTime,
		PowerPointWeb_ShowHideSlideTimeBase,
		PowerPointWeb_ShowHideSlideRate,
		PowerPointWeb_ReplaceNotesTime,
		PowerPointWeb_ReplaceNotesTimeBase,
		PowerPointWeb_ReplaceNotesRate,
		PowerPointWeb_UndoTime,
		PowerPointWeb_UndoTimeBase,
		PowerPointWeb_UndoRate,
		PowerPointWeb_RedoTime,
		PowerPointWeb_RedoTimeBase,
		PowerPointWeb_RedoRate,
		PowerPointWeb_ChangePictureStyleTime,
		PowerPointWeb_ChangePictureStyleTimeBase,
		PowerPointWeb_ChangePictureStyleRate,
		PowerPointWeb_SaveAndCloseTime,
		PowerPointWeb_SaveAndCloseTimeBase,
		PowerPointWeb_SaveAndCloseRate,
		PowerPointWeb_ChangeSmartArtLayoutTime,
		PowerPointWeb_ChangeSmartArtLayoutTimeBase,
		PowerPointWeb_ChangeSmartArtLayoutRate,
		PowerPointWeb_ChangeSmartArtColorTime,
		PowerPointWeb_ChangeSmartArtColorTimeBase,
		PowerPointWeb_ChangeSmartArtColorRate,
		PowerPointWeb_ChangeSmartArtStyleTime,
		PowerPointWeb_ChangeSmartArtStyleTimeBase,
		PowerPointWeb_ChangeSmartArtStyleRate,
		PowerPointWeb_InsertSmartArtTime,
		PowerPointWeb_InsertSmartArtTimeBase,
		PowerPointWeb_InsertSmartArtRate,
		PowerPointWeb_ResetSmartArtTime,
		PowerPointWeb_ResetSmartArtTimeBase,
		PowerPointWeb_ResetSmartArtRate,
		PowerPointWeb_ReverseSmartArtTime,
		PowerPointWeb_ReverseSmartArtTimeBase,
		PowerPointWeb_ReverseSmartArtRate,
		PowerPointWeb_BroadcastStartSessionRate,
		PowerPointWeb_BroadcastStartSessionTime,
		PowerPointWeb_BroadcastStartSessionTimeBase,
		PowerPointWeb_BroadcastEndSessionRate,
		PowerPointWeb_BroadcastEndSessionTime,
		PowerPointWeb_BroadcastEndSessionTimeBase,
		PowerPointWeb_BroadcastJoinSessionRate,
		PowerPointWeb_BroadcastJoinSessionTime,
		PowerPointWeb_BroadcastJoinSessionTimeBase,
		PowerPointWeb_BroadcastPutDataRate,
		PowerPointWeb_BroadcastPutDataTime,
		PowerPointWeb_BroadcastPutDataTimeBase,
		PowerPointWeb_BroadcastGetDataRate,
		PowerPointWeb_BroadcastGetDataTime,
		PowerPointWeb_BroadcastGetDataTimeBase,
		PowerPointWeb_BroadcastGetHostInfoRate,
		PowerPointWeb_BroadcastGetHostInfoTime,
		PowerPointWeb_BroadcastGetHostInfoTimeBase,
		PowerPointWeb_BroadcastGetProtocolVersionRate,
		PowerPointWeb_BroadcastGetProtocolVersionTime,
		PowerPointWeb_BroadcastGetProtocolVersionTimeBase,
		PowerPointWeb_BroadcastGetNewUploadFileRate,
		PowerPointWeb_BroadcastGetNewUploadFileTime,
		PowerPointWeb_BroadcastGetNewUploadFileTimeBase,
		PowerPointWeb_BroadcastGetHostTokenRate,
		PowerPointWeb_BroadcastGetHostTokenTime,
		PowerPointWeb_BroadcastGetHostTokenTimeBase,
		PowerPointWeb_BroadcastGetAttendeeUrlRate,
		PowerPointWeb_BroadcastGetAttendeeUrlTime,
		PowerPointWeb_BroadcastGetAttendeeUrlTimeBase,
		PowerPointWeb_BroadcastGetStateServiceUrlRate,
		PowerPointWeb_BroadcastGetStateServiceUrlTime,
		PowerPointWeb_BroadcastGetStateServiceUrlTimeBase,
		PowerPointWeb_BroadcastDeleteUploadFileRate,
		PowerPointWeb_BroadcastDeleteUploadFileTime,
		PowerPointWeb_BroadcastDeleteUploadFileTimeBase,
		PowerPointWeb_BroadcastGetServerInfoRate,
		PowerPointWeb_BroadcastGetServerInfoTime,
		PowerPointWeb_BroadcastGetServerInfoTimeBase,
		PowerPointWeb_ImageHandler_ReadingViewRate,
		PowerPointWeb_ImageHandler_SlideShowViewRate,
		PowerPointWeb_ImageHandler_AttendeeViewRate,
		PowerPointWeb_ImageHandler_EditingViewRate,
		PowerPointWeb_ImageHandlerTime,
		PowerPointWeb_ImageHandlerTimeBase,
		PowerPointWeb_PptInsertPictureRate,
		PowerPointWeb_PptInsertPictureTime,
		PowerPointWeb_PptInsertPictureTimeBase,
		PowerPointWeb_DatacenterBroadcastUploadHandlerRate,
		PowerPointWeb_DatacenterBroadcastUploadHandlerTime,
		PowerPointWeb_DatacenterBroadcastUploadHandlerTimeBase,
		PowerPointWeb_WSHI_CheckFileInfoRate,
		PowerPointWeb_WSHI_CheckFileInfoTime,
		PowerPointWeb_WSHI_CheckFileInfoTimeBase,
		PowerPointWeb_WSHI_GetFileRate,
		PowerPointWeb_WSHI_GetFileTime,
		PowerPointWeb_WSHI_GetFileTimeBase,
		PowerPointWeb_ErrorResponseRate,
		PowerPointEdit_SessionLifeTime,
		PowerPointEdit_SessionLifeTimeBase,
		PowerPointEdit_SessionCount,
		PowerPointEdit_EditRate,
		PowerPointEdit_EditTime,
		PowerPointEdit_EditTimeBase,
		PowerPointEdit_NonEditRate,
		PowerPointEdit_NonEditTime,
		PowerPointEdit_NonEditTimeBase,
		PowerPointEdit_RequestsQueuedCount,
		PowerPointEdit_PendingSavesToUploadCount,
		PowerPointEdit_DownloadTime,
		PowerPointEdit_DownloadTimeBase,
		PowerPointEdit_WrongServerRate,
		PowerPointEdit_ServerFullRate,
		PowerPointEdit_FailedServerRate,
		PowerPointEdit_NoAvailableServerRate,
		PowerPointBroadcast_ActiveSessionsCount,
		PowerPointBroadcast_SessionLifeTime,
		PowerPointBroadcast_SessionLifeTimeBase,
		PowerPointBroadcast_InactiveSessionsCount,
		PowerPointBroadcast_AttendeeJoinRate,
		PowerPointBroadcast_FailedServerRate,
		PowerPointBroadcast_NoAvailableServerRate,
		PowerPointWeb_BinaryConvertTime,
		PowerPointWeb_BinaryConvertTimeBase,
		PowerPointWeb_BinaryConvertRate,
		OneNoteWebAppBrowserToStoreTime,
		OneNoteWebAppBrowserToStoreTimeBase,
		OneNoteWebAppStoreToBrowserTime,
		OneNoteWebAppStoreToBrowserTimeBase,
		OneNoteWebAppOutstandingRequests,
		OneNoteWebAppOutstandingCellStorageRequests,
		OneNoteWebAppGetCellsTime,
		OneNoteWebAppGetCellsTimeBase,
		OneNoteWebAppGetChangesTime,
		OneNoteWebAppGetChangesTimeBase,
		OneNoteWebAppPutChangesTime,
		OneNoteWebAppPutChangesTimeBase,
		OneNoteWebAppProcessRequestTime,
		OneNoteWebAppProcessRequestTimeBase,
		OneNoteWebAppCellStorageRequestTime,
		OneNoteWebAppCellStorageRequestTimeBase,
		OneNoteWebAppRequestDeserializationTime,
		OneNoteWebAppRequestDeserializationTimeBase,
		OneNoteWebAppRequestSerializationTime,
		OneNoteWebAppRequestSerializationTimeBase,
		WacSpellingRequestTime,
		WacSpellingRequestTimeBase,
		OneNoteWebAppResponseCompressionTime,
		OneNoteWebAppResponseCompressionTimeBase,
		OneNoteWebAppMergeRequestTime,
		OneNoteWebAppMergeRequestTimeBase,
		OneNoteWebAppMergeExecuteTime,
		OneNoteWebAppMergeExecuteTimeBase,
		OneNoteWebAppMergeCallOmTime,
		OneNoteWebAppMergeCallOmTimeBase,
		OneNoteWebAppMergeQueueLength,
		OneNoteWebAppMergeFailures,
		OneNoteWebAppSimpleMergesPerformed,
		OneNoteWebAppOneNoteMergesPerformed,
		OneNoteWebAppServerCreatedConflictPages,
		OneNoteWebAppMergesWithConflicts,
		OneNoteWebAppProcessRequestGetChangesCount,
		OneNoteWebAppProcessRequestSetCurrentRevisionCount,
		OneNoteWebAppProcessRequestGetCellsCount,
		WordWebAppProcessRequestGetCellsCount,
		OneNoteWebAppProcessRequestPutChangesCount,
		WordWebAppProcessRequestPutChangesCount,
		OneNoteWebAppDeleteFileTime,
		OneNoteWebAppDeleteFileTimeBase,
		WacTraceTime,
		WacTraceTimeBase,
		WacShouldTraceTime,
		WacShouldTraceTimeBase,
		WacStartTraceCorrelationTime,
		WacStartTraceCorrelationTimeBase,
		WacEndTraceCorrelationTime,
		WacEndTraceCorrelationTimeBase,
		WacAddTraceCorrelationTime,
		WacAddTraceCorrelationTimeBase,
		WacDebugAssertTime,
		WacDebugAssertTimeBase,
		WacShipAssertTime,
		WacShipAssertTimeBase,
		WacReportExceptionTime,
		WacReportExceptionTimeBase,
		WacWatchdogResultReportTime,
		WacWatchdogResultReportTimeBase,
		WssCacheReadTime,
		WssCacheReadTimeBase,
		WssCacheWriteTime,
		WssCacheWriteTimeBase,
		WssStorageReadTime,
		WssStorageReadTimeBase,
		WssStorageWriteTime,
		WssStorageWriteTimeBase,
		WacWLSRefreshDirectoryExpirationTime,
		WacWLSRefreshDirectoryExpirationTimeBase,
		WacWLSPutFileTime,
		WacWLSPutFileTimeBase,
		WacWLSCacheWriteTime,
		WacWLSCacheWriteTimeBase,
		WacWLSGetFileTime,
		WacWLSGetFileTimeBase,
		WacWLSCacheReadTime,
		WacWLSCacheReadTimeBase,
		WacWLSCacheDirCreationTime,
		WacWLSCacheDirCreationTimeBase,
		WacWlsCacheHit,
		WacWlsCacheMiss,
		WacWlsDirectReadHit,
		WacWlsDirectReadMiss,
		WacWlsRead,
		WacWlsReadFailure,
		WacWlsWrite,
		WacWlsWriteFailure,
		WacWlsCreateDir,
		WacWlsCreateDirFailure,
		WacWlsUpdateExpiration,
		WacWlsUpdateExpirationFailure,
		CheckFileInfoCount,
		WacWSHICheckFileInfoTime,
		WacWSHICheckFileInfoTimeBase,
		WacWSHIGetFileTime,
		WacWSHIGetFileTimeBase,
		WacWSHIPutFileTime,
		WacWSHIPutFileTimeBase,
		WacWSHILockTime,
		WacWSHILockTimeBase,
		WacWSHIUnlockTime,
		WacWSHIUnlockTimeBase,
		WacWSHIRefreshLockTime,
		WacWSHIRefreshLockTimeBase,
		WacWSHIUnlockAndRelockTime,
		WacWSHIUnlockAndRelockTimeBase,
		WacWSHIExecuteCellStorageRequestTime,
		WacWSHIExecuteCellStorageRequestTimeBase,
		WacWSHIExecuteCellStorageRelativeTime,
		WacWSHIExecuteCellStorageRelativeTimeBase,
		WacWSHIEnumerateSiblingsTime,
		WacWSHIEnumerateSiblingsTimeBase,
		WacWSHIEnumerateFolderTime,
		WacWSHIEnumerateFolderTimeBase,
		WacWSHICreateRelativeFolderTime,
		WacWSHICreateRelativeFolderTimeBase,
		WacWSHIDeleteFileTime,
		WacWSHIDeleteFileTimeBase,
		BSqmDatafilesReceived,
		BSqmDatafilesDiscarded,
		BSqmDatafilesOverwritten,
		BSqmDatafilesReceivedRate,
		BSqmDatafilesDiscardedRate,
		BSqmDatafilesOverwrittenRate,
		WacProcessRequestSpellingCount,
		WacSpellingSuccess,
		WacSpellingUnauthenticated,
		WacSpellingOverLimit,
		WacSpellingErrors,
		WacSpellingLanguageWorkerExpired,
		WacSpellingUnsupportedLanguageRequests,
		WacSpellingQueueLength,
		WacSpellingProcessingTime,
		WacSpellingProcessingTimeBase,
		WacSpellingQueueTime,
		WacSpellingQueueTimeBase,
		EsEcsActiveSessions,
		EsEcsAverageSessionTime,
		EsEcsAverageSessionTimeBase,
		EsEcsSessionsPerSecond,
		EsEcsActiveRequests,
		EsEcsAverageRequestTime,
		EsEcsAverageRequestTimeBase,
		EsEcsRequestsPerSecond,
		EsEcsEditRequestsPerSecond,
		EsEcsRequestsWithErrorsPerSecond,
		EsEcsCurrentSizeOfMemoryCache,
		EsEcsCurrentSizeOfWorkbookCache,
		EsEcsRenderedChartsRequestsPerSecond,
		EsEcsCachedChartsRequestsPerSecond,
		EsEcsCurrentHealth,
		EsEcsActiveEditSessions,
		EsProxyRequestsPerSecond,
		EsProxyActiveRequests,
		EsProxyAverageRequestTime,
		EsProxyAverageRequestTimeBase,
		EsWfePendingRESTRequests,
		EsWfeActiveRESTSessions,
		EsWfeAverageRESTSessionDuration,
		EsWfeAverageRESTSessionDurationBase,
		EsEwrAverageRequestTime,
		EsEwrAverageRequestTimeBase,
		EsEwrChartImageRequestsPerSecond,
		EsEwrChartImageAverageRequestTime,
		EsEwrChartImageAverageRequestTimeBase,
		EsEwrAverageGridContentRequestTime,
		EsEwrAverageGridContentRequestTimeBase,
		EsEwrAverageDeserializeTime,
		EsEwrAverageDeserializeTimeBase,
		EsEwrAJAXRequestsPerSecond
	}

	public static List<PerfCounterMetadata> PerfCounterMetadataMap = new List<PerfCounterMetadata>
	{
		new PerfCounterMetadata
		{
			Id = "ConversionActiveRequests",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "ConversionActiveGetData",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "ConversionBackendCacheItemNotFound",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "ConversionBackendCacheItemInProgress",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "ConversionFailedRequests",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "ConversionGetDataServiceBusy",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "ConversionLoadBalancerDispatchedRequests",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "ConversionProcessRequestServiceBusy",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "ConversionQueuedRequests",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "ConversionReceivedResponses",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "ConversionRequestsInProgress",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "ConversionRequestsProcessed",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "ConversionTimedoutRequests",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "ConversionWordDocumentToPng",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "ConversionWordDocumentToSilverlight",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "ConversionPowerpointSlideshowToPng",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "ConversionPowerpointReadingViewToPng",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "ConversionPowerPointStaticView",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "ConversionWordMobileImage",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "ConversionWordAccessiblePdf",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "ConversionWordAutoPrintPdf",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "ConversionWordDocx",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "ConversionPowerPointPptx",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "ConversionOtherFormats",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "ConversionRequestWordPngMainCacheHit",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "ConversionRequestWordSilverlightMainCacheHit",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "ConversionRequestPowerpointSlideshowMainCacheHit",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "ConversionRequestPowerpointReadingViewMainCacheHit",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "ConversionRequestPowerPointStaticViewMainCacheHit",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "ConversionRequestWordMobileImageMainCacheHit",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "ConversionRequestWordAccessiblePdfMainCacheHit",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "ConversionRequestWordAutoPrintPdfMainCacheHit",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "ConversionRequestWordDocxMainCacheHit",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "ConversionRequestPowerPointPptxMainCacheHit",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "ConversionRequestOtherFormatsMainCacheHit",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "ConversionRequestWordPngBackendCacheHit",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "ConversionRequestWordSilverlightBackendCacheHit",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "ConversionRequestPowerpointSlideshowBackendCacheHit",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "ConversionRequestPowerpointReadingViewBackendCacheHit",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "ConversionRequestPowerPointStaticViewBackendCacheHit",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "ConversionRequestWordMobileImageBackendCacheHit",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "ConversionRequestWordAccessiblePdfBackendCacheHit",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "ConversionRequestWordAutoPrintPdfBackendCacheHit",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "ConversionRequestWordDocxBackendCacheHit",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "ConversionRequestPowerPointPptxBackendCacheHit",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "ConversionRequestOtherFormatsBackendCacheHit",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "ConversionRequestWordPngNotCached",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "ConversionRequestWordSilverlightNotCached",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "ConversionRequestPowerpointSlideshowNotCached",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "ConversionRequestPowerpointReadingViewNotCached",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "ConversionRequestPowerPointStaticViewNotCached",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "ConversionRequestWordMobileImageNotCached",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "ConversionRequestWordAccessiblePdfNotCached",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "ConversionRequestWordAutoPrintPdfNotCached",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "ConversionRequestWordDocxNotCached",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "ConversionRequestPowerPointPptxNotCached",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "ConversionRequestOtherFormatsNotCached",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "ConversionCompletedTimeWordDocumentToPng",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "ConversionCompletedTimeWordDocumentToPngBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "ConversionCompletedTimeWordDocumentToSilverlight",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "ConversionCompletedTimeWordDocumentToSilverlightBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "ConversionCompletedTimePowerpointSlideshowToPng",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "ConversionCompletedTimePowerpointSlideshowToPngBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "ConversionCompletedTimePowerpointReadingViewToPng",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "ConversionCompletedTimePowerpointReadingViewToPngBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "ConversionCompletedTimePowerPointStaticView",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "ConversionCompletedTimePowerPointStaticViewBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "ConversionCompletedTimeWordMobileImage",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "ConversionCompletedTimeWordMobileImageBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "ConversionCompletedTimeWordAccessiblePdf",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "ConversionCompletedTimeWordAccessiblePdfBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "ConversionCompletedTimeWordAutoPrintPdf",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "ConversionCompletedTimeWordAutoPrintPdfBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "ConversionCompletedTimeWordDocx",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "ConversionCompletedTimeWordDocxBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "ConversionCompletedTimePowerPointPptx",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "ConversionCompletedTimePowerPointPptxBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "ConversionCompletedTimeOtherFormats",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "ConversionCompletedTimeOtherFormatsBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "ConversionResponseReadyTimeWordDocumentToPng",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "ConversionResponseReadyTimeWordDocumentToPngBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "ConversionResponseReadyTimeWordDocumentToSilverlight",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "ConversionResponseReadyTimeWordDocumentToSilverlightBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "ConversionResponseReadyTimePowerpointSlideshowToPng",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "ConversionResponseReadyTimePowerpointSlideshowToPngBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "ConversionResponseReadyTimePowerpointReadingViewToPng",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "ConversionResponseReadyTimePowerpointReadingViewToPngBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "ConversionResponseReadyTimePowerPointStaticView",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "ConversionResponseReadyTimePowerPointStaticViewBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "ConversionResponseReadyTimeWordMobileImage",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "ConversionResponseReadyTimeWordMobileImageBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "ConversionResponseReadyTimeWordAccessiblePdf",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "ConversionResponseReadyTimeWordAccessiblePdfBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "ConversionResponseReadyTimeWordAutoPrintPdf",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "ConversionResponseReadyTimeWordAutoPrintPdfBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "ConversionResponseReadyTimeWordDocx",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "ConversionResponseReadyTimeWordDocxBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "ConversionResponseReadyTimePowerPointPptx",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "ConversionResponseReadyTimePowerPointPptxBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "ConversionResponseReadyTimeOtherFormats",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "ConversionResponseReadyTimeOtherFormatsBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "ConversionRequestWaitTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "ConversionRequestWaitTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "ConversionRequestDownloadTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "ConversionRequestDownloadTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "ConversionRequestCacheUploadTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "ConversionRequestCacheUploadTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "ConversionFailureOfAnyKindInViewer",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "WordViewerRenderViewPng",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "WordViewerCacheViewPng",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "WordViewerDownloadSizePng",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "WordViewerRenderViewSilverlight",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "WordViewerCacheViewSilverlight",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "WordViewerDownloadSizeSilverlight",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "WordViewerRenderViewMobileImage",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "WordViewerCacheViewMobileImage",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "WordViewerDownloadSizeMobileImage",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "WordViewerRenderViewAccessiblePdf",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "WordViewerCacheViewAccessiblePdf",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "WordViewerDownloadSizeAccessiblePdf",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "WordViewerRenderViewAutoPrintPdf",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "WordViewerCacheViewAutoPrintPdf",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "WordViewerDownloadSizeAutoPrintPdf",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "WordViewerRenderViewOtherFormats",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "WordViewerCacheViewOtherFormats",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "WordViewerDownloadSizeOtherFormats",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointBroadcastTotalSessions",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointBroadcastTotalViewers",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointBroadcastActiveSessions",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointBroadcastPutDataRequestsPerSecond",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointBroadcastGetDataRequestsPerSecond",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "ConversionRequestFrontEndCacheHit",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "ConversionRequestFrontEndCacheWrite",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "ConversionRequestFrontEndCacheItemsCount",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "ConversionRequestFrontEndCacheCacheTrim",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "ConversionRequestFrontEndCacheCacheItemLifetime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "ConversionRequestFrontEndCacheCacheItemLifetimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter7",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter8",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter9",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter10",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter11",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter12",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter13",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter14",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter15",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter16",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter17",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter18",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter19",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter20",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter21",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter22",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter23",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter24",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter25",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter26",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter27",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter28",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter29",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter30",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter31",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter32",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter33",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter34",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter35",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter36",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter37",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter38",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter39",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter40",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter41",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter42",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter43",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter44",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter45",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter46",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter47",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter48",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter49",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter50",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter51",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter52",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter53",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter54",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter55",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter56",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter57",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter58",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter59",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter60",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter61",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter62",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter63",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter64",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter65",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter66",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter67",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter68",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter69",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter70",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter71",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter72",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter73",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter74",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter75",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter76",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter77",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter78",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter79",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter80",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter81",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter82",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter83",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter84",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter85",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter86",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter87",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter88",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter89",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter90",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter91",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter92",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter93",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter94",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter95",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter96",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter97",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter98",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter99",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PlaceholderCounter100",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "WordViewerPageLoad",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "WordEditorPageLoad",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "OneNoteViewerPageLoad",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "OneNoteEditorPageLoad",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "OneNoteNewNotebook",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_Frame_RenderTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_Frame_RenderTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_Frame_ReadingViewRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_Frame_EditingViewRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_Frame_SlideShowViewRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_Frame_AttendeeViewRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_GetPresentationInfoXmlTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_GetPresentationInfoXmlTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_GetPresentationInfoXmlRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_GetSlideInfoTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_GetSlideInfoTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_GetSlideInfoRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_GetNotesHtmlServiceResultTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_GetNotesHtmlServiceResultTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_GetNotesHtmlServiceResultRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_GetEditPresInfoTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_GetEditPresInfoTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_GetEditPresInfoRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_GetEditSlideTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_GetEditSlideTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_GetEditSlideRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_MoveSlideTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_MoveSlideTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_MoveSlideRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_InsertSlideTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_InsertSlideTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_InsertSlideRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_DeleteAllCommentsTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_DeleteAllCommentsTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_DeleteAllCommentsRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_ReplaceTextTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_ReplaceTextTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_ReplaceTextRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_ClearPlaceholderTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_ClearPlaceholderTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_ClearPlaceholderRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_DeleteSlideTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_DeleteSlideTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_DeleteSlideRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_DuplicateSlideTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_DuplicateSlideTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_DuplicateSlideRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_ShowHideSlideTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_ShowHideSlideTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_ShowHideSlideRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_ReplaceNotesTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_ReplaceNotesTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_ReplaceNotesRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_UndoTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_UndoTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_UndoRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_RedoTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_RedoTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_RedoRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_ChangePictureStyleTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_ChangePictureStyleTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_ChangePictureStyleRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_SaveAndCloseTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_SaveAndCloseTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_SaveAndCloseRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_ChangeSmartArtLayoutTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_ChangeSmartArtLayoutTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_ChangeSmartArtLayoutRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_ChangeSmartArtColorTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_ChangeSmartArtColorTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_ChangeSmartArtColorRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_ChangeSmartArtStyleTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_ChangeSmartArtStyleTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_ChangeSmartArtStyleRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_InsertSmartArtTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_InsertSmartArtTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_InsertSmartArtRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_ResetSmartArtTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_ResetSmartArtTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_ResetSmartArtRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_ReverseSmartArtTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_ReverseSmartArtTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_ReverseSmartArtRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_BroadcastStartSessionRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_BroadcastStartSessionTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_BroadcastStartSessionTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_BroadcastEndSessionRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_BroadcastEndSessionTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_BroadcastEndSessionTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_BroadcastJoinSessionRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_BroadcastJoinSessionTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_BroadcastJoinSessionTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_BroadcastPutDataRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_BroadcastPutDataTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_BroadcastPutDataTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_BroadcastGetDataRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_BroadcastGetDataTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_BroadcastGetDataTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_BroadcastGetHostInfoRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_BroadcastGetHostInfoTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_BroadcastGetHostInfoTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_BroadcastGetProtocolVersionRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_BroadcastGetProtocolVersionTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_BroadcastGetProtocolVersionTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_BroadcastGetNewUploadFileRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_BroadcastGetNewUploadFileTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_BroadcastGetNewUploadFileTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_BroadcastGetHostTokenRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_BroadcastGetHostTokenTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_BroadcastGetHostTokenTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_BroadcastGetAttendeeUrlRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_BroadcastGetAttendeeUrlTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_BroadcastGetAttendeeUrlTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_BroadcastGetStateServiceUrlRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_BroadcastGetStateServiceUrlTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_BroadcastGetStateServiceUrlTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_BroadcastDeleteUploadFileRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_BroadcastDeleteUploadFileTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_BroadcastDeleteUploadFileTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_BroadcastGetServerInfoRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_BroadcastGetServerInfoTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_BroadcastGetServerInfoTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_ImageHandler_ReadingViewRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_ImageHandler_SlideShowViewRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_ImageHandler_AttendeeViewRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_ImageHandler_EditingViewRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_ImageHandlerTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_ImageHandlerTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_PptInsertPictureRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_PptInsertPictureTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_PptInsertPictureTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_DatacenterBroadcastUploadHandlerRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_DatacenterBroadcastUploadHandlerTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_DatacenterBroadcastUploadHandlerTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_WSHI_CheckFileInfoRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_WSHI_CheckFileInfoTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_WSHI_CheckFileInfoTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_WSHI_GetFileRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_WSHI_GetFileTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_WSHI_GetFileTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_ErrorResponseRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointEdit_SessionLifeTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointEdit_SessionLifeTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointEdit_SessionCount",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointEdit_EditRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointEdit_EditTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointEdit_EditTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointEdit_NonEditRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointEdit_NonEditTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointEdit_NonEditTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointEdit_RequestsQueuedCount",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointEdit_PendingSavesToUploadCount",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointEdit_DownloadTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointEdit_DownloadTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointEdit_WrongServerRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointEdit_ServerFullRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointEdit_FailedServerRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointEdit_NoAvailableServerRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointBroadcast_ActiveSessionsCount",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointBroadcast_SessionLifeTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointBroadcast_SessionLifeTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointBroadcast_InactiveSessionsCount",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointBroadcast_AttendeeJoinRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointBroadcast_FailedServerRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointBroadcast_NoAvailableServerRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_BinaryConvertTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_BinaryConvertTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "PowerPointWeb_BinaryConvertRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "OneNoteWebAppBrowserToStoreTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "OneNoteWebAppBrowserToStoreTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "OneNoteWebAppStoreToBrowserTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "OneNoteWebAppStoreToBrowserTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "OneNoteWebAppOutstandingRequests",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "OneNoteWebAppOutstandingCellStorageRequests",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "OneNoteWebAppGetCellsTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "OneNoteWebAppGetCellsTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "OneNoteWebAppGetChangesTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "OneNoteWebAppGetChangesTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "OneNoteWebAppPutChangesTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "OneNoteWebAppPutChangesTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "OneNoteWebAppProcessRequestTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "OneNoteWebAppProcessRequestTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "OneNoteWebAppCellStorageRequestTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "OneNoteWebAppCellStorageRequestTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "OneNoteWebAppRequestDeserializationTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "OneNoteWebAppRequestDeserializationTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "OneNoteWebAppRequestSerializationTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "OneNoteWebAppRequestSerializationTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "WacSpellingRequestTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "WacSpellingRequestTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "OneNoteWebAppResponseCompressionTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "OneNoteWebAppResponseCompressionTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "OneNoteWebAppMergeRequestTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "OneNoteWebAppMergeRequestTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "OneNoteWebAppMergeExecuteTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "OneNoteWebAppMergeExecuteTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "OneNoteWebAppMergeCallOmTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "OneNoteWebAppMergeCallOmTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "OneNoteWebAppMergeQueueLength",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "OneNoteWebAppMergeFailures",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "OneNoteWebAppSimpleMergesPerformed",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "OneNoteWebAppOneNoteMergesPerformed",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "OneNoteWebAppServerCreatedConflictPages",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "OneNoteWebAppMergesWithConflicts",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "OneNoteWebAppProcessRequestGetChangesCount",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "OneNoteWebAppProcessRequestSetCurrentRevisionCount",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "OneNoteWebAppProcessRequestGetCellsCount",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "WordWebAppProcessRequestGetCellsCount",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "OneNoteWebAppProcessRequestPutChangesCount",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "WordWebAppProcessRequestPutChangesCount",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "OneNoteWebAppDeleteFileTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "OneNoteWebAppDeleteFileTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "WacTraceTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "WacTraceTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "WacShouldTraceTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "WacShouldTraceTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "WacStartTraceCorrelationTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "WacStartTraceCorrelationTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "WacEndTraceCorrelationTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "WacEndTraceCorrelationTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "WacAddTraceCorrelationTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "WacAddTraceCorrelationTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "WacDebugAssertTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "WacDebugAssertTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "WacShipAssertTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "WacShipAssertTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "WacReportExceptionTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "WacReportExceptionTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "WacWatchdogResultReportTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "WacWatchdogResultReportTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "WssCacheReadTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "WssCacheReadTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "WssCacheWriteTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "WssCacheWriteTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "WssStorageReadTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "WssStorageReadTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "WssStorageWriteTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "WssStorageWriteTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "WacWLSRefreshDirectoryExpirationTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "WacWLSRefreshDirectoryExpirationTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "WacWLSPutFileTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "WacWLSPutFileTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "WacWLSCacheWriteTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "WacWLSCacheWriteTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "WacWLSGetFileTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "WacWLSGetFileTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "WacWLSCacheReadTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "WacWLSCacheReadTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "WacWLSCacheDirCreationTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "WacWLSCacheDirCreationTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "WacWlsCacheHit",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "WacWlsCacheMiss",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "WacWlsDirectReadHit",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "WacWlsDirectReadMiss",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "WacWlsRead",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "WacWlsReadFailure",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "WacWlsWrite",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "WacWlsWriteFailure",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "WacWlsCreateDir",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "WacWlsCreateDirFailure",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "WacWlsUpdateExpiration",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "WacWlsUpdateExpirationFailure",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "CheckFileInfoCount",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "WacWSHICheckFileInfoTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "WacWSHICheckFileInfoTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "WacWSHIGetFileTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "WacWSHIGetFileTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "WacWSHIPutFileTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "WacWSHIPutFileTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "WacWSHILockTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "WacWSHILockTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "WacWSHIUnlockTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "WacWSHIUnlockTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "WacWSHIRefreshLockTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "WacWSHIRefreshLockTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "WacWSHIUnlockAndRelockTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "WacWSHIUnlockAndRelockTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "WacWSHIExecuteCellStorageRequestTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "WacWSHIExecuteCellStorageRequestTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "WacWSHIExecuteCellStorageRelativeTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "WacWSHIExecuteCellStorageRelativeTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "WacWSHIEnumerateSiblingsTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "WacWSHIEnumerateSiblingsTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "WacWSHIEnumerateFolderTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "WacWSHIEnumerateFolderTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "WacWSHICreateRelativeFolderTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "WacWSHICreateRelativeFolderTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "WacWSHIDeleteFileTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "WacWSHIDeleteFileTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "BSqmDatafilesReceived",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "BSqmDatafilesDiscarded",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "BSqmDatafilesOverwritten",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "BSqmDatafilesReceivedRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "BSqmDatafilesDiscardedRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "BSqmDatafilesOverwrittenRate",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "WacProcessRequestSpellingCount",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "WacSpellingSuccess",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "WacSpellingUnauthenticated",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "WacSpellingOverLimit",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "WacSpellingErrors",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "WacSpellingLanguageWorkerExpired",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "WacSpellingUnsupportedLanguageRequests",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "WacSpellingQueueLength",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "WacSpellingProcessingTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "WacSpellingProcessingTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "WacSpellingQueueTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "WacSpellingQueueTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "EsEcsActiveSessions",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "EsEcsAverageSessionTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "EsEcsAverageSessionTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "EsEcsSessionsPerSecond",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "EsEcsActiveRequests",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "EsEcsAverageRequestTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "EsEcsAverageRequestTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "EsEcsRequestsPerSecond",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "EsEcsEditRequestsPerSecond",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "EsEcsRequestsWithErrorsPerSecond",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "EsEcsCurrentSizeOfMemoryCache",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "EsEcsCurrentSizeOfWorkbookCache",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "EsEcsRenderedChartsRequestsPerSecond",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "EsEcsCachedChartsRequestsPerSecond",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "EsEcsCurrentHealth",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "EsEcsActiveEditSessions",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "EsProxyRequestsPerSecond",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "EsProxyActiveRequests",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "EsProxyAverageRequestTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "EsProxyAverageRequestTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "EsWfePendingRESTRequests",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "EsWfeActiveRESTSessions",
			Type = PerfCounterType.Count
		},
		new PerfCounterMetadata
		{
			Id = "EsWfeAverageRESTSessionDuration",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "EsWfeAverageRESTSessionDurationBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "EsEwrAverageRequestTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "EsEwrAverageRequestTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "EsEwrChartImageRequestsPerSecond",
			Type = PerfCounterType.Rate
		},
		new PerfCounterMetadata
		{
			Id = "EsEwrChartImageAverageRequestTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "EsEwrChartImageAverageRequestTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "EsEwrAverageGridContentRequestTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "EsEwrAverageGridContentRequestTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "EsEwrAverageDeserializeTime",
			Type = PerfCounterType.AverageTimer
		},
		new PerfCounterMetadata
		{
			Id = "EsEwrAverageDeserializeTimeBase",
			Type = PerfCounterType.AverageBase
		},
		new PerfCounterMetadata
		{
			Id = "EsEwrAJAXRequestsPerSecond",
			Type = PerfCounterType.Rate
		}
	};

	public static void Set(PerfCounterId id, long value)
	{
		HostEnvironment.PerfCounterAdapter.Set(id, value);
	}

	public static void Increment(PerfCounterId id)
	{
		HostEnvironment.PerfCounterAdapter.Add(id, 1L);
	}

	public static void Decrement(PerfCounterId id)
	{
		HostEnvironment.PerfCounterAdapter.Add(id, -1L);
	}

	public static void Add(PerfCounterId id, long value)
	{
		HostEnvironment.PerfCounterAdapter.Add(id, value);
	}

	public static void Subtract(PerfCounterId id, long value)
	{
		HostEnvironment.PerfCounterAdapter.Add(id, -1 * value);
	}
}
