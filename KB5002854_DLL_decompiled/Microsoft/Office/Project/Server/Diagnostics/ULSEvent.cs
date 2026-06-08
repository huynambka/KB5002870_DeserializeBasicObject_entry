using Microsoft.Office.Project.Server.Diagnostics.ULSEventTemplates;

namespace Microsoft.Office.Project.Server.Diagnostics;

internal class ULSEvent : ULSEventBase
{
	private static ULSEvent_s _eventULS2064;

	private static ULSEvent_ _eventULS2065;

	private static ULSEvent_s _eventULS2066;

	private static ULSEvent_s _eventULS2067;

	private static ULSEvent_ _eventULS2068;

	private static ULSEvent_ _eventULS2069;

	private static ULSEvent_ _eventULS2070;

	private static ULSEvent_ _eventULS2071;

	private static ULSEvent_s _eventULS2072;

	private static ULSEvent_ _eventULS2073;

	private static ULSEvent_ _eventULS2074;

	private static ULSEvent_s _eventULS2075;

	private static ULSEvent_s _eventULS2076;

	private static ULSEvent_s _eventULS2077;

	private static ULSEvent_s _eventULS2078;

	private static ULSEvent_ _eventULS2079;

	private static ULSEvent_ _eventULS2080;

	private static ULSEvent_s _eventULS2111;

	private static ULSEvent_s _eventULS2112;

	private static ULSEvent_s _eventULS2113;

	private static ULSEvent_s _eventULS2114;

	private static ULSEvent_s _eventULS2115;

	private static ULSEvent_ss _eventULS2116;

	private static ULSEvent_ _eventULS2123;

	private static ULSEvent_s _eventULS2125;

	private static ULSEvent_s _eventULS2126;

	private static ULSEvent_s _eventULS2127;

	private static ULSEvent_s _eventULS2128;

	private static ULSEvent_ss _eventULS2129;

	private static ULSEvent_s _eventULS2130;

	private static ULSEvent_s _eventULS2131;

	private static ULSEvent_s _eventULS2132;

	private static ULSEvent_s _eventULS2133;

	private static ULSEvent_ss _eventULS2134;

	private static ULSEvent_ _eventULS5658;

	private static ULSEvent_sss _eventULS5961;

	private static ULSEvent_ss _eventULS5962;

	private static ULSEvent_s _eventULS5966;

	private static ULSEvent_s _eventULS6038;

	private static ULSEvent_ _eventULS6049;

	private static ULSEvent_ _eventULS6050;

	private static ULSEvent_ss _eventULS6051;

	private static ULSEvent_ _eventULS6053;

	private static ULSEvent_ _eventULS6055;

	private static ULSEvent_s _eventPsServerEventManagerCouldNotReachRemote;

	private static ULSEvent_s _eventPsServerEventRemoteCouldNotReachProxy;

	private static ULSEvent_ _eventULS6406;

	private static ULSEvent_sss _eventULS6410;

	private static ULSEvent_sss _eventULS6411;

	private static ULSEvent_ssss _eventULS6413;

	private static ULSEvent_sss _eventULS6414;

	private static ULSEvent_sss _eventULS6415;

	private static ULSEvent_ss _eventULS6421;

	private static ULSEvent_s _eventULS6422;

	private static ULSEvent_ssssssssss _eventULS6456;

	private static ULSEvent_ssss _eventULS6580;

	private static ULSEvent_ssss _eventULS6581;

	private static ULSEvent_s _eventULS6582;

	private static ULSEvent_s _eventULS6657;

	private static ULSEvent_ss _eventULS6658;

	private static ULSEvent_s _eventULS6659;

	private static ULSEvent_ssss _eventULS6660;

	private static ULSEvent_sss _eventULS6661;

	private static ULSEvent_sss _eventULS6663;

	private static ULSEvent_ss _eventULS6664;

	private static ULSEvent_s _eventULS6934;

	private static ULSEvent_ssss _eventULS6935;

	private static ULSEvent_sss _eventULS6937;

	private static ULSEvent_s _eventULS6938;

	private static ULSEvent_ss _eventULS6939;

	private static ULSEvent_sss _eventULS6940;

	private static ULSEvent_s _eventULS6942;

	private static ULSEvent_ss _eventULS6943;

	private static ULSEvent_ss _eventULS6944;

	private static ULSEvent_s _eventULS6945;

	private static ULSEvent_s _eventULS6946;

	private static ULSEvent_s _eventULS6948;

	private static ULSEvent_s _eventULS6949;

	private static ULSEvent_ss _eventULS6950;

	private static ULSEvent_sss _eventULS6953;

	private static ULSEvent_s _eventULS6954;

	private static ULSEvent_s _eventULS6955;

	private static ULSEvent_s _eventULS6956;

	private static ULSEvent_s _eventULS6957;

	private static ULSEvent_s _eventULS6958;

	private static ULSEvent_s _eventULS6959;

	private static ULSEvent_ss _eventULS6962;

	private static ULSEvent_s _eventULS6963;

	private static ULSEvent_s _eventULS6964;

	private static ULSEvent_ss _eventULS6966;

	private static ULSEvent_s _eventULS6970;

	private static ULSEvent_ss _eventULS6971;

	private static ULSEvent_sss _eventULS6972;

	private static ULSEvent_sss _eventULS6974;

	private static ULSEvent_sssssssss _eventULS6975;

	private static ULSEvent_s _eventULS6976;

	private static ULSEvent_s _eventULS6977;

	private static ULSEvent_s _eventULS6978;

	private static ULSEvent_s _eventULS6979;

	private static ULSEvent_sss _eventULS6980;

	private static ULSEvent_ss _eventULS6981;

	private static ULSEvent_ss _eventULS6982;

	private static ULSEvent_ss _eventULS6983;

	private static ULSEvent_ss _eventULS6984;

	private static ULSEvent_ss _eventULS6985;

	private static ULSEvent_ss _eventULS6986;

	private static ULSEvent_ss _eventULS6987;

	private static ULSEvent_sss _eventULS6988;

	private static ULSEvent_ss _eventULS6989;

	private static ULSEvent_ss _eventULS6993;

	private static ULSEvent_s _eventULS6994;

	private static ULSEvent_s _eventULS6995;

	private static ULSEvent_s _eventULS6996;

	private static ULSEvent_s _eventULS6997;

	private static ULSEvent_s _eventULS6999;

	private static ULSEvent_s _eventULS7000;

	private static ULSEvent_s _eventULS7001;

	private static ULSEvent_ss _eventULS7005;

	private static ULSEvent_s _eventULS7008;

	private static ULSEvent_s _eventULS7009;

	private static ULSEvent_s _eventULS7010;

	private static ULSEvent_s _eventULS7011;

	private static ULSEvent_s _eventULS7012;

	private static ULSEvent_ss _eventULS7013;

	private static ULSEvent_s _eventULS7014;

	private static ULSEvent_s _eventULS7015;

	private static ULSEvent_s _eventULS7016;

	private static ULSEvent_ _eventULS7020;

	private static ULSEvent_ _eventULS7021;

	private static ULSEvent_ss _eventULS7066;

	private static ULSEvent_s _eventULS7067;

	private static ULSEvent_s _eventULS7068;

	private static ULSEvent_ss _eventULS7069;

	private static ULSEvent_s _eventULS7070;

	private static ULSEvent_s _eventULS7073;

	private static ULSEvent_s _eventULS7074;

	private static ULSEvent_s _eventULS7092;

	private static ULSEvent_sss _eventULS7105;

	private static ULSEvent_sss _eventULS7110;

	private static ULSEvent_sss _eventULS7375;

	private static ULSEvent_ _eventULS7376;

	private static ULSEvent_s _eventULS7377;

	private static ULSEvent_s _eventULS7379;

	private static ULSEvent_s _eventULS7380;

	private static ULSEvent_ss _eventULS7381;

	private static ULSEvent_s _eventULS7382;

	private static ULSEvent_ _eventULS7384;

	private static ULSEvent_ _eventULS7385;

	private static ULSEvent_ _eventULS7386;

	private static ULSEvent_ _eventULS7387;

	private static ULSEvent_s _eventULS7622;

	private static ULSEvent_s _eventULS7623;

	private static ULSEvent_ssss _eventULS7625;

	private static ULSEvent_ssss _eventULS7626;

	private static ULSEvent_ssss _eventULS7627;

	private static ULSEvent_ _eventULS7628;

	private static ULSEvent_ _eventULS7642;

	private static ULSEvent_ss _eventULS7643;

	private static ULSEvent_ _eventULS7644;

	private static ULSEvent_ _eventULS7645;

	private static ULSEvent_s _eventULS7646;

	private static ULSEvent_s _eventPsActiveCacheDataValidationFailed;

	private static ULSEvent_ss _eventPsActiveCacheInvalidDataFormat;

	private static ULSEvent_ss _eventPsActiveCacheInvalidDataSize;

	private static ULSEvent_s _eventPsActiveCacheInvalidQueuedMessageFormat;

	private static ULSEvent_sss _eventPsActiveCacheInvalidQueuedMessageType;

	private static ULSEvent_s _eventPsActiveCacheInvalidVersionStampForSave;

	private static ULSEvent_si _eventPsActiveCacheNullQueuedMessage;

	private static ULSEvent_s _eventPsActiveCacheProjectTypeMismatch;

	private static ULSEvent_sis _eventPsActiveCacheQueuedMessageExecutionError;

	private static ULSEvent_s _eventPsActiveCacheQueueJobAlreadyStarted;

	private static ULSEvent_si _eventPsActiveCacheUnsupportedDataFormatVersion;

	private static ULSEvent_ss _eventPsActiveCacheUnsupportedQueueDataType;

	private static ULSEvent_si _eventPsActiveCacheUnsupportedQueuedMessageVersion;

	private static ULSEvent_s _eventPsAdSyncAdConnectFail;

	private static ULSEvent_s _eventPsAdSyncDeleteTimerJobFailed;

	private static ULSEvent_s _eventPsAdSyncUpdateTimerJobFailed;

	private static ULSEvent_s _eventPsArchiveCategoriesFailed;

	private static ULSEvent_ssssss _eventPsArchiveCategoriesFailure;

	private static ULSEvent_s _eventPsArchiveCustomFieldsFailed;

	private static ULSEvent_ssssss _eventPsArchiveCustomFieldsFailure;

	private static ULSEvent_s _eventPsArchiveGlobalProjectFailed;

	private static ULSEvent_ssssss _eventPsArchiveGlobalProjectFailure;

	private static ULSEvent_s _eventPsArchiveProjectFailed;

	private static ULSEvent_ssssss _eventPsArchiveProjectFailure;

	private static ULSEvent_s _eventPsArchiveProjectsFailed;

	private static ULSEvent_s _eventPsArchiveReadProjectArchiveRetentionSettingFailed;

	private static ULSEvent_s _eventPsArchiveResourcesFailed;

	private static ULSEvent_ssssss _eventPsArchiveResourcesFailure;

	private static ULSEvent_s _eventPsArchiveSystemSettingsFailed;

	private static ULSEvent_ssssss _eventPsArchiveSystemSettingsFailure;

	private static ULSEvent_s _eventPsArchiveViewsFailed;

	private static ULSEvent_ssssss _eventPsArchiveViewsFailure;

	private static ULSEvent_ss _eventPsCBSASConnectionFailure;

	private static ULSEvent_sss _eventPsCBSASEntityLimitation;

	private static ULSEvent_sss _eventPsCBSASServerLockTimeOut;

	private static ULSEvent_s _eventPsCBSAttemptToOverwrite;

	private static ULSEvent_ss _eventPsCBSDsoNotInstalled;

	private static ULSEvent_ss _eventPsCBSDsoTranslatorNotFound;

	private static ULSEvent_sss _eventPsCBSGeneralFailure;

	private static ULSEvent_sss _eventPsCBSMetadataProcessingFailure;

	private static ULSEvent_sss _eventPsCBSOlapDatabaseSetupFailure;

	private static ULSEvent_sss _eventPsCBSOlapProcessingFailure;

	private static ULSEvent_sss _eventPsCBSQueueingRequestFailed;

	private static ULSEvent_sss _eventPsCBSRequestInvalidArguments;

	private static ULSEvent_ss _eventPsCBSUpdateCubeCalculatedMeasureDefintionError;

	private static ULSEvent_s _eventPsGeneralActionCanceledBecauseServerEventServiceNotFound;

	private static ULSEvent_ss _eventPsGeneralActionCanceledBecauseServerEventServiceProblem;

	private static ULSEvent_ss _eventPsGeneralActionCanceledByEventHandler;

	private static ULSEvent_ssss _eventPsGeneralDalErrorConnectingToDatabase;

	private static ULSEvent_ss _eventPsGeneralDalErrorGettingConnectionStrings;

	private static ULSEvent_s _eventPsGeneralDalInvalidArgumentCountCreatingFilter;

	private static ULSEvent_s _eventPsGeneralInvalidDataStore;

	private static ULSEvent_ssss _eventPsGeneralQueueCorrelationBlocked;

	private static ULSEvent_sss _eventPsGeneralQueueException;

	private static ULSEvent_sssssss _eventPsGeneralQueueJobFailed;

	private static ULSEvent_sss _eventPsAdSyncAdTopLevelGroupHasNoMembers;

	private static ULSEvent_sss _eventPsAdSyncERPGroupCouldNotBeResolved;

	private static ULSEvent_s _eventPsAdSyncERPGroupGuidNotSet;

	private static ULSEvent_s _eventPsAdSyncERPSyncCancelledByEvent;

	private static ULSEvent_ssss _eventPsAdSyncExceptionOccurred;

	private static ULSEvent_sssss _eventPsAdSyncPWAGroupCouldNotBeResolved;

	private static ULSEvent_s _eventPsAdSyncSyncAllGroupsCancelledByEvent;

	private static ULSEvent_ssss _eventPsAdSyncSyncGroupCancelledByEvent;

	private static ULSEvent_s _eventPsApplyResourceCapacityTimeRangeJobEnd;

	private static ULSEvent_sss _eventPsApplyResourceCapacityTimeRangeJobFailed;

	private static ULSEvent_s _eventPsCBSRequestProcessEndInformationEvent;

	private static ULSEvent_s _eventPsCBSRequestProcessStartInformationEvent;

	private static ULSEvent_s _eventPsCBSRequestQueuedInformationEvent;

	private static ULSEvent_s _eventPsNotificationCheckReminderExecuted;

	private static ULSEvent_ss _eventPsNotificationCheckReminderFailed;

	private static ULSEvent_ss _eventPsPrjProjectDoesNotExist;

	private static ULSEvent_ssss _eventPsQueueJobsRedistributed;

	private static ULSEvent_ss _eventPsQueueOutOfSystemResources;

	private static ULSEvent_ssss _eventPsQueueSettingConstrained;

	private static ULSEvent_sss _eventPsQueueSqlError;

	private static ULSEvent_ss _eventPsQueueSystemCannotStart;

	private static ULSEvent_s _eventPsQueueSystemNoPWASites;

	private static ULSEvent_sss _eventPsQueueSystemRestarting;

	private static ULSEvent_ss _eventPsQueueSystemSqlFail;

	private static ULSEvent_ss _eventPsQueueSystemSqlRetry;

	private static ULSEvent_ss _eventPsQueueSystemStartedSuccessfully;

	private static ULSEvent_sss _eventPsQueueUnexpectedException;

	private static ULSEvent_ssss _eventPsReportingEventFireFailed;

	private static ULSEvent_ss _eventPsServerEventServiceCouldNotBeReached;

	private static ULSEvent_sssss _eventPsUserViewRefreshMessagedNotQueued;

	private static ULSEvent_ss _eventPsTimsheetUserViewRefreshMessagedNotQueued;

	private static ULSEvent_ss _eventPsUserViewWasTruncated;

	private static ULSEvent_ssss _eventPsWSSCannotCreateSPChangeToken;

	private static ULSEvent_ssss _eventPsWSSFormatError;

	private static ULSEvent_ssss _eventPsWSSIncrementalTransferFailed;

	private static ULSEvent_ss _eventPsWssUserNameNotValidNTAccount;

	private static ULSEvent_sss _eventPsWSSWrongWebTemplateLCIDEvent;

	private static ULSEvent_sss _eventPsNotificationEMailDeliveryFailed;

	private static ULSEvent_sss _eventPsNotificationQueueMessageFailed;

	private static ULSEvent_sss _eventPsNotificationReminderChildNotFound;

	private static ULSEvent_sss _eventPsNotificationReminderChildStillSubscribed;

	private static ULSEvent_sss _eventPsNotificationReminderParentNotFound;

	private static ULSEvent_sss _eventPsNotificationReminderParentNotSubscribed;

	private static ULSEvent_ss _eventPsNotificationReminderUnknown;

	private static ULSEvent_sss _eventPsNotificationXSLTTransformationError;

	private static ULSEvent_ssssss _eventPsProjectArchiveRetentionDeleteFailure;

	private static ULSEvent_ssssss _eventPsProjectDeleteFailure;

	private static ULSEvent_s _eventPsProjectFormulaCalculationException;

	private static ULSEvent_s _eventPsProjectGlobalNotFound;

	private static ULSEvent_ss _eventPsProjectNodeConsistencyException;

	private static ULSEvent_ss _eventPsProjectPublishEnqueueFailure;

	private static ULSEvent_s _eventPsProjectPublishFailed;

	private static ULSEvent_ssssss _eventPsProjectPublishFailure;

	private static ULSEvent_ssssss _eventPsProjectReversePublishFailure;

	private static ULSEvent_ss _eventPsProjectSchedulingEngineException;

	private static ULSEvent_s _eventPsProjectUpdateDatabaseException;

	private static ULSEvent_sss _eventPsReportingAttributeCubeSettingsChangedMessageFailed;

	private static ULSEvent_sss _eventPsReportingBaseCalendarChangeMessageFailed;

	private static ULSEvent_ssss _eventPsReportingCustomFieldMetadataChangeMessageFailed;

	private static ULSEvent_sss _eventPsReportingTimesheetProjectAggregationMessageFailed;

	private static ULSEvent_sss _eventPsReportingRdbBulkDataSyncMessageFailed;

	private static ULSEvent_ssss _eventPsReportingEntityUserViewChangedMessageFailed;

	private static ULSEvent_sss _eventPsReportingFiscalPeriodChangeMessageFailed;

	private static ULSEvent_sss _eventPsReportingGetSPWebFailed;

	private static ULSEvent_ssss _eventPsReportingLookupTableChangeMessageFailed;

	private static ULSEvent_ssss _eventPsReportingProjectChangeMessageFailed;

	private static ULSEvent_ssss _eventPsReportingQueueMessageSubmitFailed;

	private static ULSEvent_sss _eventPsReportingRDBRefreshMessageFailed;

	private static ULSEvent_ss _eventPsReportingResourceCapacityUpdateMessageFailed;

	private static ULSEvent_ssss _eventPsReportingResourceChangeMessageFailed;

	private static ULSEvent_ss _eventPsReportingSyncGlobalDataMessageFailed;

	private static ULSEvent_sss _eventPsReportingTimesheetAdjustMessageFailed;

	private static ULSEvent_sss _eventPsReportingTimesheetClassCreateMessageFailed;

	private static ULSEvent_ssss _eventPsReportingTimesheetDeleteMessageFailed;

	private static ULSEvent_sss _eventPsReportingTimesheetPeriodDeleteMessageFailed;

	private static ULSEvent_sss _eventPsReportingTimesheetPeriodMessageFailed;

	private static ULSEvent_ssss _eventPsReportingTimesheetSaveMessageFailed;

	private static ULSEvent_ssss _eventPsReportingTimesheetStatusChangeMessageFailed;

	private static ULSEvent_ss _eventPsReportingWssSyncHRefFailed;

	private static ULSEvent_ssss _eventPsReportingWssSyncListFailed;

	private static ULSEvent_ssss _eventPsReportingWSSSyncMessageFailed;

	private static ULSEvent_sss _eventPsReportingWssTransferLinksFailed;

	private static ULSEvent_ssssss _eventPsResourcePlanPublishFailure;

	private static ULSEvent_ss _eventPsResourcePlanResourceAlreadyExists;

	private static ULSEvent_s _eventPsRestoreCategoriesFailed;

	private static ULSEvent_ssssss _eventPsRestoreCategoriesFailure;

	private static ULSEvent_s _eventPsRestoreCustomFieldsFailed;

	private static ULSEvent_ssssss _eventPsRestoreCustomFieldsFailure;

	private static ULSEvent_s _eventPsRestoreGlobalProjectFailed;

	private static ULSEvent_ssssss _eventPsRestoreGlobalProjectFailure;

	private static ULSEvent_s _eventPsRestoreProjectFailed;

	private static ULSEvent_ssssss _eventPsRestoreProjectFailure;

	private static ULSEvent_s _eventPsRestoreResourcesFailed;

	private static ULSEvent_ssssss _eventPsRestoreResourcesFailure;

	private static ULSEvent_s _eventPsRestoreSystemSettingsFailed;

	private static ULSEvent_ssssss _eventPsRestoreSystemSettingsFailure;

	private static ULSEvent_s _eventPsRestoreViewsFailed;

	private static ULSEvent_ssssss _eventPsRestoreViewsFailure;

	private static ULSEvent_s _eventPsServerEventHandlerDuplicateEntry;

	private static ULSEvent_s _eventPsServerEventHandlerDuplicateName;

	private static ULSEvent_s _eventPsServerEventHandlerMalformedAssemblyName;

	private static ULSEvent_s _eventPsServerEventHandlerNotFound;

	private static ULSEvent_s _eventPsServerEventHandlerNotSigned;

	private static ULSEvent_s _eventPsServerEventHandlerOrderInvalid;

	private static ULSEvent_s _eventPsServerEventServiceNotFound;

	private static ULSEvent_s _eventPsStatusingApplyUpdatesFailed;

	private static ULSEvent_sssss _eventPsStatusingApplyUpdatesFailure;

	private static ULSEvent_ssss _eventPsStatusingInvalidChangelist;

	private static ULSEvent_ss _eventPsStatusingInvalidData;

	private static ULSEvent_s _eventPsStatusingInvalidInterval;

	private static ULSEvent_s _eventPsStatusingInvalidNameAttribute;

	private static ULSEvent_s _eventPsStatusingInvalidTransaction;

	private static ULSEvent_s _eventPsStatusingInvalidWorkData;

	private static ULSEvent_s _eventPsStatusingMissingNameAttribute;

	private static ULSEvent_s _eventPsStatusingTooManyResults;

	private static ULSEvent_ss _eventPsStatusReportsInvalidFormInput;

	private static ULSEvent_ss _eventPsTimesheetIncorrectPeriod;

	private static ULSEvent_s _eventPsWSSCannotCreateWebWithBlankName;

	private static ULSEvent_sss _eventPsWSSCannotDeleteSiteCollection;

	private static ULSEvent_ss _eventPsWSSCreateSiteFailure;

	private static ULSEvent_sss _eventPsWSSInvalidProjectUID;

	private static ULSEvent_ss _eventPsWSSInvalidWssServerUid;

	private static ULSEvent_s _eventPsWSSOLPCreateLinkFailure;

	private static ULSEvent_ss _eventPsWSSOLPDeleteWebObjectLinkError;

	private static ULSEvent_s _eventPsWSSProjectAlreadyHasSpWeb;

	private static ULSEvent_s _eventPsWSSSpWebAlreadyLinkedToProject;

	private static ULSEvent_s _eventPsWSSSyncReportingDataFailed;

	private static ULSEvent_ss _eventPsWSSSyncUsersFailed;

	private static ULSEvent_ss _eventPsWSSURIInvalidFormat;

	private static ULSEvent_ss _eventPsWSSWebAlreadyExists;

	private static ULSEvent_s _eventPsWSSWebCannotStartOrEndOnPeriod;

	private static ULSEvent_ss _eventPsWSSWebDoesNotExist;

	private static ULSEvent_ss _eventPsWSSWebHierarchyDoesNotExist;

	private static ULSEvent_ss _eventPsWSSWebIsNotProjectWorkspace;

	private static ULSEvent_ss _eventPsWSSWorkspaceNameContainsIllegalChars;

	private static ULSEvent_ss _eventPsWSSWorkspaceUrlPathTooLong;

	private static ULSEvent_ss _eventPsWSSWrongWebTemplate;

	private static ULSEvent_sss _eventPsWSSWrongWebTemplateLCID;

	private static ULSEvent_ss _eventULS7882;

	private static ULSEvent_s _eventULS7903;

	private static ULSEvent_s _eventULS7907;

	private static ULSEvent_s _eventULS7908;

	private static ULSEvent_s _eventULS7909;

	private static ULSEvent_s _eventULS7910;

	private static ULSEvent_s _eventULS7911;

	private static ULSEvent_sss _eventULS7914;

	private static ULSEvent_ss _eventPsWSSSPWebHasChildren;

	private static ULSEvent_sssss _eventULS7941;

	private static ULSEvent_s _eventULS7952;

	private static ULSEvent_ _eventULS7953;

	private static ULSEvent_ _eventULS7954;

	private static ULSEvent_ _eventULS7956;

	private static ULSEvent_ _eventULS7957;

	private static ULSEvent_ _eventULS7958;

	private static ULSEvent_ _eventULS7960;

	private static ULSEvent_ _eventULS7961;

	private static ULSEvent_s _eventULS8016;

	private static ULSEvent_ _eventULS8017;

	private static ULSEvent_ss _eventPsGeneralExchangeSyncError;

	private static ULSEvent_ss _eventPsWorkflowNoWorkflowsDefined;

	private static ULSEvent_ _eventPsEURProvisioningReportCenterStarted;

	private static ULSEvent_ _eventPsEURProvisioningReportCenterDoneOk;

	private static ULSEvent_ _eventPsEURUpdatingReportCenterStarted;

	private static ULSEvent_ _eventPsEURUpdatingReportCenterDoneOk;

	private static ULSEvent_ _eventPsEURUpgradingReportCenterStarted;

	private static ULSEvent_ _eventPsEURUpgradingReportCenterDoneOk;

	private static ULSEvent_s _eventPsEURCreatingReportCenterWebFailed;

	private static ULSEvent_s _eventPsEURReportCenterContentDeploymentFailed;

	private static ULSEvent_s _eventULS8028;

	private static ULSEvent_s _eventULS8019;

	private static ULSEvent_s _eventULS8020;

	private static ULSEvent_s _eventULS8021;

	private static ULSEvent_ss _eventULS8022;

	private static ULSEvent_si _eventPsAdminServerCompatibilityModeChanged;

	private static ULSEvent_ss _eventPsAdminProjectProfessionalMinimumBuildNumbersChanged;

	private static ULSEvent_s _eventPsEURLangPackInstallReportCenterStarted;

	private static ULSEvent_s _eventPsEURLangPackInstallReportCenterDoneOk;

	private static ULSEvent_sss _eventPsReportingWorkflowMetadataSyncMessageFailed;

	private static ULSEvent_sss _eventPsReportingProjectWorkflowInformationSyncMessageFailed;

	private static ULSEvent_sss _eventPsReportingEptSyncMessageFailed;

	private static ULSEvent_sss _eventPsReportingSummaryProjectPublishMessageFailed;

	private static ULSEvent_sss _eventPsReportingSolutionCommitedDecisionChangedMessageFailed;

	private static ULSEvent_ss _eventProvReuseExistingSite;

	private static ULSEvent_sss _eventPsReportingDelayedUpgradeFailed;

	private static ULSEvent_ss _eventProvUpgradeFailInUpdateSite;

	private static ULSEvent_ssss _eventProvGrantDatabaseAccessFail;

	private static ULSEvent_sss _eventProvGrantServiceAppAccessFail;

	private static ULSEvent_s _eventEventConfigJobFailure;

	private static ULSEvent_ss _eventProvInvalidPwaLang;

	private static ULSEvent_ _eventPsWSSSyncInvalidEntityUids;

	private static ULSEvent_ _eventPsWSSSyncInvalidSyncData;

	private static ULSEvent_ _eventPsWSSSyncSharePointListNotAccessibleError;

	private static ULSEvent_ss _eventPsWSSWebIsNotUnderDefaultCollection;

	private static ULSEvent_sss _eventPSSharedResourceProviderTimerServiceJobFailed_sss;

	private static ULSEvent_siss _eventPSJobHandlerFailedWillRetry_sdss;

	private static ULSEvent_sii _eventPSJobHandlerFailedWontRetry_sdd;

	private static ULSEvent_ss _eventPSJobSchedulerFailed_ss;

	private static ULSEvent_ss _eventOSrvGeneralSuppressedException_ss;

	private static ULSEvent_sss _eventPsProvSetAdminError;

	private static ULSEvent_ss _eventPsWFEAppServersConnectivityError;

	private static ULSEvent_sssss _eventProvGrantDatabaseLoginForUserFail;

	private static ULSEvent_sssss _eventProvGrantDatabaseAccessForUserFail;

	private static ULSEvent_ss _eventPcsManagerRequestFailedToOpenProject;

	private static ULSEvent_ _eventPcsManagerServersAreBusy;

	private static ULSEvent_s _eventPcsManagerMaxWorkersHit;

	private static ULSEvent_s _eventPcsManagerWorkerOutOfMemory;

	private static ULSEvent_s _eventPcsManagerWorkerUnresponsive;

	private static ULSEvent_s _eventPcsManagerWorkerTimeout;

	private static ULSEvent_s _eventPcsManagerUserInactivity;

	private static ULSEvent_s _eventPcsManagerCleanedCache;

	private static ULSEvent_ _eventPcsManagerWorkerRecoveryFailed;

	private static ULSEvent_s _eventPcsManagerProjectCheckedOut;

	private static ULSEvent_si _eventPcsManagerLongCallThreshold;

	private static ULSEvent_si _eventPcsManagerMinimumCallThreshold;

	private static ULSEvent_ss _eventPsSqlServerFailoverDetected;

	private static ULSEvent_ss _eventPsSqlServerFailbackDetected;

	private static ULSEvent_ssss _eventPsGeneralNotLicensed;

	private static ULSEvent_s _eventProvInvalidUIVersion;

	private static ULSEvent_ss _eventPsWFEAppServersMessageProcessingConnectivityError;

	private static ULSEvent_sss _eventProjectDatabasePreUpgradeError;

	private static ULSEvent_s _eventPsReportingColumnPoolTableCapacityExceeded;

	private static ULSEvent_sss _eventPsServiceAppDomainCallbackError;

	private static ULSEvent_ss _eventPsServiceAppDomainUnandledException;

	private static ULSEvent_sss _eventPsServiceRunUberServiceException;

	private static ULSEvent_sss _eventPsServiceGetExecServiceException;

	private static ULSEvent_isi _eventULSFloodedEventSuppressedCritical;

	private static ULSEvent_isi _eventULSFloodedEventSuppressedError;

	private static ULSEvent_isi _eventULSFloodedEventSuppressedWarning;

	private static ULSEvent_isi _eventULSFloodedEventSuppressedInformational;

	private static ULSEvent_isi _eventULSFloodedEventSuppressedVerbose;

	private static ULSEvent_sxss _eventULSFailedToGetLogPath;

	public static ULSEvent_s eventULS2064
	{
		get
		{
			if (_eventULS2064 == null)
			{
				_eventULS2064 = new ULSEvent_s(186740736u);
			}
			return _eventULS2064;
		}
	}

	public static ULSEvent_ eventULS2065
	{
		get
		{
			if (_eventULS2065 == null)
			{
				_eventULS2065 = new ULSEvent_(186740737u);
			}
			return _eventULS2065;
		}
	}

	public static ULSEvent_s eventULS2066
	{
		get
		{
			if (_eventULS2066 == null)
			{
				_eventULS2066 = new ULSEvent_s(186740738u);
			}
			return _eventULS2066;
		}
	}

	public static ULSEvent_s eventULS2067
	{
		get
		{
			if (_eventULS2067 == null)
			{
				_eventULS2067 = new ULSEvent_s(186740739u);
			}
			return _eventULS2067;
		}
	}

	public static ULSEvent_ eventULS2068
	{
		get
		{
			if (_eventULS2068 == null)
			{
				_eventULS2068 = new ULSEvent_(186740740u);
			}
			return _eventULS2068;
		}
	}

	public static ULSEvent_ eventULS2069
	{
		get
		{
			if (_eventULS2069 == null)
			{
				_eventULS2069 = new ULSEvent_(186740741u);
			}
			return _eventULS2069;
		}
	}

	public static ULSEvent_ eventULS2070
	{
		get
		{
			if (_eventULS2070 == null)
			{
				_eventULS2070 = new ULSEvent_(186740742u);
			}
			return _eventULS2070;
		}
	}

	public static ULSEvent_ eventULS2071
	{
		get
		{
			if (_eventULS2071 == null)
			{
				_eventULS2071 = new ULSEvent_(186740743u);
			}
			return _eventULS2071;
		}
	}

	public static ULSEvent_s eventULS2072
	{
		get
		{
			if (_eventULS2072 == null)
			{
				_eventULS2072 = new ULSEvent_s(186740744u);
			}
			return _eventULS2072;
		}
	}

	public static ULSEvent_ eventULS2073
	{
		get
		{
			if (_eventULS2073 == null)
			{
				_eventULS2073 = new ULSEvent_(186740745u);
			}
			return _eventULS2073;
		}
	}

	public static ULSEvent_ eventULS2074
	{
		get
		{
			if (_eventULS2074 == null)
			{
				_eventULS2074 = new ULSEvent_(186740746u);
			}
			return _eventULS2074;
		}
	}

	public static ULSEvent_s eventULS2075
	{
		get
		{
			if (_eventULS2075 == null)
			{
				_eventULS2075 = new ULSEvent_s(186740747u);
			}
			return _eventULS2075;
		}
	}

	public static ULSEvent_s eventULS2076
	{
		get
		{
			if (_eventULS2076 == null)
			{
				_eventULS2076 = new ULSEvent_s(186740748u);
			}
			return _eventULS2076;
		}
	}

	public static ULSEvent_s eventULS2077
	{
		get
		{
			if (_eventULS2077 == null)
			{
				_eventULS2077 = new ULSEvent_s(186740749u);
			}
			return _eventULS2077;
		}
	}

	public static ULSEvent_s eventULS2078
	{
		get
		{
			if (_eventULS2078 == null)
			{
				_eventULS2078 = new ULSEvent_s(186740750u);
			}
			return _eventULS2078;
		}
	}

	public static ULSEvent_ eventULS2079
	{
		get
		{
			if (_eventULS2079 == null)
			{
				_eventULS2079 = new ULSEvent_(186740751u);
			}
			return _eventULS2079;
		}
	}

	public static ULSEvent_ eventULS2080
	{
		get
		{
			if (_eventULS2080 == null)
			{
				_eventULS2080 = new ULSEvent_(186740752u);
			}
			return _eventULS2080;
		}
	}

	public static ULSEvent_s eventULS2111
	{
		get
		{
			if (_eventULS2111 == null)
			{
				_eventULS2111 = new ULSEvent_s(186740753u);
			}
			return _eventULS2111;
		}
	}

	public static ULSEvent_s eventULS2112
	{
		get
		{
			if (_eventULS2112 == null)
			{
				_eventULS2112 = new ULSEvent_s(186740754u);
			}
			return _eventULS2112;
		}
	}

	public static ULSEvent_s eventULS2113
	{
		get
		{
			if (_eventULS2113 == null)
			{
				_eventULS2113 = new ULSEvent_s(186740755u);
			}
			return _eventULS2113;
		}
	}

	public static ULSEvent_s eventULS2114
	{
		get
		{
			if (_eventULS2114 == null)
			{
				_eventULS2114 = new ULSEvent_s(186740756u);
			}
			return _eventULS2114;
		}
	}

	public static ULSEvent_s eventULS2115
	{
		get
		{
			if (_eventULS2115 == null)
			{
				_eventULS2115 = new ULSEvent_s(186740757u);
			}
			return _eventULS2115;
		}
	}

	public static ULSEvent_ss eventULS2116
	{
		get
		{
			if (_eventULS2116 == null)
			{
				_eventULS2116 = new ULSEvent_ss(186740758u);
			}
			return _eventULS2116;
		}
	}

	public static ULSEvent_ eventULS2123
	{
		get
		{
			if (_eventULS2123 == null)
			{
				_eventULS2123 = new ULSEvent_(186740759u);
			}
			return _eventULS2123;
		}
	}

	public static ULSEvent_s eventULS2125
	{
		get
		{
			if (_eventULS2125 == null)
			{
				_eventULS2125 = new ULSEvent_s(186740760u);
			}
			return _eventULS2125;
		}
	}

	public static ULSEvent_s eventULS2126
	{
		get
		{
			if (_eventULS2126 == null)
			{
				_eventULS2126 = new ULSEvent_s(186740761u);
			}
			return _eventULS2126;
		}
	}

	public static ULSEvent_s eventULS2127
	{
		get
		{
			if (_eventULS2127 == null)
			{
				_eventULS2127 = new ULSEvent_s(186740762u);
			}
			return _eventULS2127;
		}
	}

	public static ULSEvent_s eventULS2128
	{
		get
		{
			if (_eventULS2128 == null)
			{
				_eventULS2128 = new ULSEvent_s(186740763u);
			}
			return _eventULS2128;
		}
	}

	public static ULSEvent_ss eventULS2129
	{
		get
		{
			if (_eventULS2129 == null)
			{
				_eventULS2129 = new ULSEvent_ss(186740764u);
			}
			return _eventULS2129;
		}
	}

	public static ULSEvent_s eventULS2130
	{
		get
		{
			if (_eventULS2130 == null)
			{
				_eventULS2130 = new ULSEvent_s(186740765u);
			}
			return _eventULS2130;
		}
	}

	public static ULSEvent_s eventULS2131
	{
		get
		{
			if (_eventULS2131 == null)
			{
				_eventULS2131 = new ULSEvent_s(186740766u);
			}
			return _eventULS2131;
		}
	}

	public static ULSEvent_s eventULS2132
	{
		get
		{
			if (_eventULS2132 == null)
			{
				_eventULS2132 = new ULSEvent_s(186740767u);
			}
			return _eventULS2132;
		}
	}

	public static ULSEvent_s eventULS2133
	{
		get
		{
			if (_eventULS2133 == null)
			{
				_eventULS2133 = new ULSEvent_s(186740768u);
			}
			return _eventULS2133;
		}
	}

	public static ULSEvent_ss eventULS2134
	{
		get
		{
			if (_eventULS2134 == null)
			{
				_eventULS2134 = new ULSEvent_ss(186740769u);
			}
			return _eventULS2134;
		}
	}

	public static ULSEvent_ eventULS5658
	{
		get
		{
			if (_eventULS5658 == null)
			{
				_eventULS5658 = new ULSEvent_(186740770u);
			}
			return _eventULS5658;
		}
	}

	public static ULSEvent_sss eventULS5961
	{
		get
		{
			if (_eventULS5961 == null)
			{
				_eventULS5961 = new ULSEvent_sss(186740771u);
			}
			return _eventULS5961;
		}
	}

	public static ULSEvent_ss eventULS5962
	{
		get
		{
			if (_eventULS5962 == null)
			{
				_eventULS5962 = new ULSEvent_ss(186740772u);
			}
			return _eventULS5962;
		}
	}

	public static ULSEvent_s eventULS5966
	{
		get
		{
			if (_eventULS5966 == null)
			{
				_eventULS5966 = new ULSEvent_s(186740773u);
			}
			return _eventULS5966;
		}
	}

	public static ULSEvent_s eventULS6038
	{
		get
		{
			if (_eventULS6038 == null)
			{
				_eventULS6038 = new ULSEvent_s(186740774u);
			}
			return _eventULS6038;
		}
	}

	public static ULSEvent_ eventULS6049
	{
		get
		{
			if (_eventULS6049 == null)
			{
				_eventULS6049 = new ULSEvent_(186740775u);
			}
			return _eventULS6049;
		}
	}

	public static ULSEvent_ eventULS6050
	{
		get
		{
			if (_eventULS6050 == null)
			{
				_eventULS6050 = new ULSEvent_(186740776u);
			}
			return _eventULS6050;
		}
	}

	public static ULSEvent_ss eventULS6051
	{
		get
		{
			if (_eventULS6051 == null)
			{
				_eventULS6051 = new ULSEvent_ss(186740777u);
			}
			return _eventULS6051;
		}
	}

	public static ULSEvent_ eventULS6053
	{
		get
		{
			if (_eventULS6053 == null)
			{
				_eventULS6053 = new ULSEvent_(186740778u);
			}
			return _eventULS6053;
		}
	}

	public static ULSEvent_ eventULS6055
	{
		get
		{
			if (_eventULS6055 == null)
			{
				_eventULS6055 = new ULSEvent_(186740779u);
			}
			return _eventULS6055;
		}
	}

	public static ULSEvent_s eventPsServerEventManagerCouldNotReachRemote
	{
		get
		{
			if (_eventPsServerEventManagerCouldNotReachRemote == null)
			{
				_eventPsServerEventManagerCouldNotReachRemote = new ULSEvent_s(186740780u);
			}
			return _eventPsServerEventManagerCouldNotReachRemote;
		}
	}

	public static ULSEvent_s eventPsServerEventRemoteCouldNotReachProxy
	{
		get
		{
			if (_eventPsServerEventRemoteCouldNotReachProxy == null)
			{
				_eventPsServerEventRemoteCouldNotReachProxy = new ULSEvent_s(186740781u);
			}
			return _eventPsServerEventRemoteCouldNotReachProxy;
		}
	}

	public static ULSEvent_ eventULS6406
	{
		get
		{
			if (_eventULS6406 == null)
			{
				_eventULS6406 = new ULSEvent_(186740782u);
			}
			return _eventULS6406;
		}
	}

	public static ULSEvent_sss eventULS6410
	{
		get
		{
			if (_eventULS6410 == null)
			{
				_eventULS6410 = new ULSEvent_sss(186740783u);
			}
			return _eventULS6410;
		}
	}

	public static ULSEvent_sss eventULS6411
	{
		get
		{
			if (_eventULS6411 == null)
			{
				_eventULS6411 = new ULSEvent_sss(186740784u);
			}
			return _eventULS6411;
		}
	}

	public static ULSEvent_ssss eventULS6413
	{
		get
		{
			if (_eventULS6413 == null)
			{
				_eventULS6413 = new ULSEvent_ssss(186740785u);
			}
			return _eventULS6413;
		}
	}

	public static ULSEvent_sss eventULS6414
	{
		get
		{
			if (_eventULS6414 == null)
			{
				_eventULS6414 = new ULSEvent_sss(186740786u);
			}
			return _eventULS6414;
		}
	}

	public static ULSEvent_sss eventULS6415
	{
		get
		{
			if (_eventULS6415 == null)
			{
				_eventULS6415 = new ULSEvent_sss(186740787u);
			}
			return _eventULS6415;
		}
	}

	public static ULSEvent_ss eventULS6421
	{
		get
		{
			if (_eventULS6421 == null)
			{
				_eventULS6421 = new ULSEvent_ss(186740788u);
			}
			return _eventULS6421;
		}
	}

	public static ULSEvent_s eventULS6422
	{
		get
		{
			if (_eventULS6422 == null)
			{
				_eventULS6422 = new ULSEvent_s(186740789u);
			}
			return _eventULS6422;
		}
	}

	public static ULSEvent_ssssssssss eventULS6456
	{
		get
		{
			if (_eventULS6456 == null)
			{
				_eventULS6456 = new ULSEvent_ssssssssss(186740790u);
			}
			return _eventULS6456;
		}
	}

	public static ULSEvent_ssss eventULS6580
	{
		get
		{
			if (_eventULS6580 == null)
			{
				_eventULS6580 = new ULSEvent_ssss(186740791u);
			}
			return _eventULS6580;
		}
	}

	public static ULSEvent_ssss eventULS6581
	{
		get
		{
			if (_eventULS6581 == null)
			{
				_eventULS6581 = new ULSEvent_ssss(186740792u);
			}
			return _eventULS6581;
		}
	}

	public static ULSEvent_s eventULS6582
	{
		get
		{
			if (_eventULS6582 == null)
			{
				_eventULS6582 = new ULSEvent_s(186740793u);
			}
			return _eventULS6582;
		}
	}

	public static ULSEvent_s eventULS6657
	{
		get
		{
			if (_eventULS6657 == null)
			{
				_eventULS6657 = new ULSEvent_s(186740794u);
			}
			return _eventULS6657;
		}
	}

	public static ULSEvent_ss eventULS6658
	{
		get
		{
			if (_eventULS6658 == null)
			{
				_eventULS6658 = new ULSEvent_ss(186740795u);
			}
			return _eventULS6658;
		}
	}

	public static ULSEvent_s eventULS6659
	{
		get
		{
			if (_eventULS6659 == null)
			{
				_eventULS6659 = new ULSEvent_s(186740796u);
			}
			return _eventULS6659;
		}
	}

	public static ULSEvent_ssss eventULS6660
	{
		get
		{
			if (_eventULS6660 == null)
			{
				_eventULS6660 = new ULSEvent_ssss(186740797u);
			}
			return _eventULS6660;
		}
	}

	public static ULSEvent_sss eventULS6661
	{
		get
		{
			if (_eventULS6661 == null)
			{
				_eventULS6661 = new ULSEvent_sss(186740798u);
			}
			return _eventULS6661;
		}
	}

	public static ULSEvent_sss eventULS6663
	{
		get
		{
			if (_eventULS6663 == null)
			{
				_eventULS6663 = new ULSEvent_sss(186740799u);
			}
			return _eventULS6663;
		}
	}

	public static ULSEvent_ss eventULS6664
	{
		get
		{
			if (_eventULS6664 == null)
			{
				_eventULS6664 = new ULSEvent_ss(186740800u);
			}
			return _eventULS6664;
		}
	}

	public static ULSEvent_s eventULS6934
	{
		get
		{
			if (_eventULS6934 == null)
			{
				_eventULS6934 = new ULSEvent_s(186740801u);
			}
			return _eventULS6934;
		}
	}

	public static ULSEvent_ssss eventULS6935
	{
		get
		{
			if (_eventULS6935 == null)
			{
				_eventULS6935 = new ULSEvent_ssss(186740802u);
			}
			return _eventULS6935;
		}
	}

	public static ULSEvent_sss eventULS6937
	{
		get
		{
			if (_eventULS6937 == null)
			{
				_eventULS6937 = new ULSEvent_sss(186740803u);
			}
			return _eventULS6937;
		}
	}

	public static ULSEvent_s eventULS6938
	{
		get
		{
			if (_eventULS6938 == null)
			{
				_eventULS6938 = new ULSEvent_s(186740804u);
			}
			return _eventULS6938;
		}
	}

	public static ULSEvent_ss eventULS6939
	{
		get
		{
			if (_eventULS6939 == null)
			{
				_eventULS6939 = new ULSEvent_ss(186740805u);
			}
			return _eventULS6939;
		}
	}

	public static ULSEvent_sss eventULS6940
	{
		get
		{
			if (_eventULS6940 == null)
			{
				_eventULS6940 = new ULSEvent_sss(186740806u);
			}
			return _eventULS6940;
		}
	}

	public static ULSEvent_s eventULS6942
	{
		get
		{
			if (_eventULS6942 == null)
			{
				_eventULS6942 = new ULSEvent_s(186740807u);
			}
			return _eventULS6942;
		}
	}

	public static ULSEvent_ss eventULS6943
	{
		get
		{
			if (_eventULS6943 == null)
			{
				_eventULS6943 = new ULSEvent_ss(186740808u);
			}
			return _eventULS6943;
		}
	}

	public static ULSEvent_ss eventULS6944
	{
		get
		{
			if (_eventULS6944 == null)
			{
				_eventULS6944 = new ULSEvent_ss(186740809u);
			}
			return _eventULS6944;
		}
	}

	public static ULSEvent_s eventULS6945
	{
		get
		{
			if (_eventULS6945 == null)
			{
				_eventULS6945 = new ULSEvent_s(186740810u);
			}
			return _eventULS6945;
		}
	}

	public static ULSEvent_s eventULS6946
	{
		get
		{
			if (_eventULS6946 == null)
			{
				_eventULS6946 = new ULSEvent_s(186740811u);
			}
			return _eventULS6946;
		}
	}

	public static ULSEvent_s eventULS6948
	{
		get
		{
			if (_eventULS6948 == null)
			{
				_eventULS6948 = new ULSEvent_s(186740812u);
			}
			return _eventULS6948;
		}
	}

	public static ULSEvent_s eventULS6949
	{
		get
		{
			if (_eventULS6949 == null)
			{
				_eventULS6949 = new ULSEvent_s(186740813u);
			}
			return _eventULS6949;
		}
	}

	public static ULSEvent_ss eventULS6950
	{
		get
		{
			if (_eventULS6950 == null)
			{
				_eventULS6950 = new ULSEvent_ss(186740814u);
			}
			return _eventULS6950;
		}
	}

	public static ULSEvent_sss eventULS6953
	{
		get
		{
			if (_eventULS6953 == null)
			{
				_eventULS6953 = new ULSEvent_sss(186740815u);
			}
			return _eventULS6953;
		}
	}

	public static ULSEvent_s eventULS6954
	{
		get
		{
			if (_eventULS6954 == null)
			{
				_eventULS6954 = new ULSEvent_s(186740816u);
			}
			return _eventULS6954;
		}
	}

	public static ULSEvent_s eventULS6955
	{
		get
		{
			if (_eventULS6955 == null)
			{
				_eventULS6955 = new ULSEvent_s(186740817u);
			}
			return _eventULS6955;
		}
	}

	public static ULSEvent_s eventULS6956
	{
		get
		{
			if (_eventULS6956 == null)
			{
				_eventULS6956 = new ULSEvent_s(186740818u);
			}
			return _eventULS6956;
		}
	}

	public static ULSEvent_s eventULS6957
	{
		get
		{
			if (_eventULS6957 == null)
			{
				_eventULS6957 = new ULSEvent_s(186740819u);
			}
			return _eventULS6957;
		}
	}

	public static ULSEvent_s eventULS6958
	{
		get
		{
			if (_eventULS6958 == null)
			{
				_eventULS6958 = new ULSEvent_s(186740820u);
			}
			return _eventULS6958;
		}
	}

	public static ULSEvent_s eventULS6959
	{
		get
		{
			if (_eventULS6959 == null)
			{
				_eventULS6959 = new ULSEvent_s(186740821u);
			}
			return _eventULS6959;
		}
	}

	public static ULSEvent_ss eventULS6962
	{
		get
		{
			if (_eventULS6962 == null)
			{
				_eventULS6962 = new ULSEvent_ss(186740822u);
			}
			return _eventULS6962;
		}
	}

	public static ULSEvent_s eventULS6963
	{
		get
		{
			if (_eventULS6963 == null)
			{
				_eventULS6963 = new ULSEvent_s(186740823u);
			}
			return _eventULS6963;
		}
	}

	public static ULSEvent_s eventULS6964
	{
		get
		{
			if (_eventULS6964 == null)
			{
				_eventULS6964 = new ULSEvent_s(186740824u);
			}
			return _eventULS6964;
		}
	}

	public static ULSEvent_ss eventULS6966
	{
		get
		{
			if (_eventULS6966 == null)
			{
				_eventULS6966 = new ULSEvent_ss(186740825u);
			}
			return _eventULS6966;
		}
	}

	public static ULSEvent_s eventULS6970
	{
		get
		{
			if (_eventULS6970 == null)
			{
				_eventULS6970 = new ULSEvent_s(186740826u);
			}
			return _eventULS6970;
		}
	}

	public static ULSEvent_ss eventULS6971
	{
		get
		{
			if (_eventULS6971 == null)
			{
				_eventULS6971 = new ULSEvent_ss(186740827u);
			}
			return _eventULS6971;
		}
	}

	public static ULSEvent_sss eventULS6972
	{
		get
		{
			if (_eventULS6972 == null)
			{
				_eventULS6972 = new ULSEvent_sss(186740828u);
			}
			return _eventULS6972;
		}
	}

	public static ULSEvent_sss eventULS6974
	{
		get
		{
			if (_eventULS6974 == null)
			{
				_eventULS6974 = new ULSEvent_sss(186740829u);
			}
			return _eventULS6974;
		}
	}

	public static ULSEvent_sssssssss eventULS6975
	{
		get
		{
			if (_eventULS6975 == null)
			{
				_eventULS6975 = new ULSEvent_sssssssss(186740830u);
			}
			return _eventULS6975;
		}
	}

	public static ULSEvent_s eventULS6976
	{
		get
		{
			if (_eventULS6976 == null)
			{
				_eventULS6976 = new ULSEvent_s(186740831u);
			}
			return _eventULS6976;
		}
	}

	public static ULSEvent_s eventULS6977
	{
		get
		{
			if (_eventULS6977 == null)
			{
				_eventULS6977 = new ULSEvent_s(186740832u);
			}
			return _eventULS6977;
		}
	}

	public static ULSEvent_s eventULS6978
	{
		get
		{
			if (_eventULS6978 == null)
			{
				_eventULS6978 = new ULSEvent_s(186740833u);
			}
			return _eventULS6978;
		}
	}

	public static ULSEvent_s eventULS6979
	{
		get
		{
			if (_eventULS6979 == null)
			{
				_eventULS6979 = new ULSEvent_s(186740834u);
			}
			return _eventULS6979;
		}
	}

	public static ULSEvent_sss eventULS6980
	{
		get
		{
			if (_eventULS6980 == null)
			{
				_eventULS6980 = new ULSEvent_sss(186740835u);
			}
			return _eventULS6980;
		}
	}

	public static ULSEvent_ss eventULS6981
	{
		get
		{
			if (_eventULS6981 == null)
			{
				_eventULS6981 = new ULSEvent_ss(186740836u);
			}
			return _eventULS6981;
		}
	}

	public static ULSEvent_ss eventULS6982
	{
		get
		{
			if (_eventULS6982 == null)
			{
				_eventULS6982 = new ULSEvent_ss(186740837u);
			}
			return _eventULS6982;
		}
	}

	public static ULSEvent_ss eventULS6983
	{
		get
		{
			if (_eventULS6983 == null)
			{
				_eventULS6983 = new ULSEvent_ss(186740838u);
			}
			return _eventULS6983;
		}
	}

	public static ULSEvent_ss eventULS6984
	{
		get
		{
			if (_eventULS6984 == null)
			{
				_eventULS6984 = new ULSEvent_ss(186740839u);
			}
			return _eventULS6984;
		}
	}

	public static ULSEvent_ss eventULS6985
	{
		get
		{
			if (_eventULS6985 == null)
			{
				_eventULS6985 = new ULSEvent_ss(186740840u);
			}
			return _eventULS6985;
		}
	}

	public static ULSEvent_ss eventULS6986
	{
		get
		{
			if (_eventULS6986 == null)
			{
				_eventULS6986 = new ULSEvent_ss(186740841u);
			}
			return _eventULS6986;
		}
	}

	public static ULSEvent_ss eventULS6987
	{
		get
		{
			if (_eventULS6987 == null)
			{
				_eventULS6987 = new ULSEvent_ss(186740842u);
			}
			return _eventULS6987;
		}
	}

	public static ULSEvent_sss eventULS6988
	{
		get
		{
			if (_eventULS6988 == null)
			{
				_eventULS6988 = new ULSEvent_sss(186740843u);
			}
			return _eventULS6988;
		}
	}

	public static ULSEvent_ss eventULS6989
	{
		get
		{
			if (_eventULS6989 == null)
			{
				_eventULS6989 = new ULSEvent_ss(186740844u);
			}
			return _eventULS6989;
		}
	}

	public static ULSEvent_ss eventULS6993
	{
		get
		{
			if (_eventULS6993 == null)
			{
				_eventULS6993 = new ULSEvent_ss(186740845u);
			}
			return _eventULS6993;
		}
	}

	public static ULSEvent_s eventULS6994
	{
		get
		{
			if (_eventULS6994 == null)
			{
				_eventULS6994 = new ULSEvent_s(186740846u);
			}
			return _eventULS6994;
		}
	}

	public static ULSEvent_s eventULS6995
	{
		get
		{
			if (_eventULS6995 == null)
			{
				_eventULS6995 = new ULSEvent_s(186740847u);
			}
			return _eventULS6995;
		}
	}

	public static ULSEvent_s eventULS6996
	{
		get
		{
			if (_eventULS6996 == null)
			{
				_eventULS6996 = new ULSEvent_s(186740848u);
			}
			return _eventULS6996;
		}
	}

	public static ULSEvent_s eventULS6997
	{
		get
		{
			if (_eventULS6997 == null)
			{
				_eventULS6997 = new ULSEvent_s(186740849u);
			}
			return _eventULS6997;
		}
	}

	public static ULSEvent_s eventULS6999
	{
		get
		{
			if (_eventULS6999 == null)
			{
				_eventULS6999 = new ULSEvent_s(186740850u);
			}
			return _eventULS6999;
		}
	}

	public static ULSEvent_s eventULS7000
	{
		get
		{
			if (_eventULS7000 == null)
			{
				_eventULS7000 = new ULSEvent_s(186740851u);
			}
			return _eventULS7000;
		}
	}

	public static ULSEvent_s eventULS7001
	{
		get
		{
			if (_eventULS7001 == null)
			{
				_eventULS7001 = new ULSEvent_s(186740852u);
			}
			return _eventULS7001;
		}
	}

	public static ULSEvent_ss eventULS7005
	{
		get
		{
			if (_eventULS7005 == null)
			{
				_eventULS7005 = new ULSEvent_ss(186740853u);
			}
			return _eventULS7005;
		}
	}

	public static ULSEvent_s eventULS7008
	{
		get
		{
			if (_eventULS7008 == null)
			{
				_eventULS7008 = new ULSEvent_s(186740854u);
			}
			return _eventULS7008;
		}
	}

	public static ULSEvent_s eventULS7009
	{
		get
		{
			if (_eventULS7009 == null)
			{
				_eventULS7009 = new ULSEvent_s(186740855u);
			}
			return _eventULS7009;
		}
	}

	public static ULSEvent_s eventULS7010
	{
		get
		{
			if (_eventULS7010 == null)
			{
				_eventULS7010 = new ULSEvent_s(186740856u);
			}
			return _eventULS7010;
		}
	}

	public static ULSEvent_s eventULS7011
	{
		get
		{
			if (_eventULS7011 == null)
			{
				_eventULS7011 = new ULSEvent_s(186740857u);
			}
			return _eventULS7011;
		}
	}

	public static ULSEvent_s eventULS7012
	{
		get
		{
			if (_eventULS7012 == null)
			{
				_eventULS7012 = new ULSEvent_s(186740858u);
			}
			return _eventULS7012;
		}
	}

	public static ULSEvent_ss eventULS7013
	{
		get
		{
			if (_eventULS7013 == null)
			{
				_eventULS7013 = new ULSEvent_ss(186740859u);
			}
			return _eventULS7013;
		}
	}

	public static ULSEvent_s eventULS7014
	{
		get
		{
			if (_eventULS7014 == null)
			{
				_eventULS7014 = new ULSEvent_s(186740860u);
			}
			return _eventULS7014;
		}
	}

	public static ULSEvent_s eventULS7015
	{
		get
		{
			if (_eventULS7015 == null)
			{
				_eventULS7015 = new ULSEvent_s(186740861u);
			}
			return _eventULS7015;
		}
	}

	public static ULSEvent_s eventULS7016
	{
		get
		{
			if (_eventULS7016 == null)
			{
				_eventULS7016 = new ULSEvent_s(186740862u);
			}
			return _eventULS7016;
		}
	}

	public static ULSEvent_ eventULS7020
	{
		get
		{
			if (_eventULS7020 == null)
			{
				_eventULS7020 = new ULSEvent_(186740863u);
			}
			return _eventULS7020;
		}
	}

	public static ULSEvent_ eventULS7021
	{
		get
		{
			if (_eventULS7021 == null)
			{
				_eventULS7021 = new ULSEvent_(186740864u);
			}
			return _eventULS7021;
		}
	}

	public static ULSEvent_ss eventULS7066
	{
		get
		{
			if (_eventULS7066 == null)
			{
				_eventULS7066 = new ULSEvent_ss(186740865u);
			}
			return _eventULS7066;
		}
	}

	public static ULSEvent_s eventULS7067
	{
		get
		{
			if (_eventULS7067 == null)
			{
				_eventULS7067 = new ULSEvent_s(186740866u);
			}
			return _eventULS7067;
		}
	}

	public static ULSEvent_s eventULS7068
	{
		get
		{
			if (_eventULS7068 == null)
			{
				_eventULS7068 = new ULSEvent_s(186740867u);
			}
			return _eventULS7068;
		}
	}

	public static ULSEvent_ss eventULS7069
	{
		get
		{
			if (_eventULS7069 == null)
			{
				_eventULS7069 = new ULSEvent_ss(186740868u);
			}
			return _eventULS7069;
		}
	}

	public static ULSEvent_s eventULS7070
	{
		get
		{
			if (_eventULS7070 == null)
			{
				_eventULS7070 = new ULSEvent_s(186740869u);
			}
			return _eventULS7070;
		}
	}

	public static ULSEvent_s eventULS7073
	{
		get
		{
			if (_eventULS7073 == null)
			{
				_eventULS7073 = new ULSEvent_s(186740870u);
			}
			return _eventULS7073;
		}
	}

	public static ULSEvent_s eventULS7074
	{
		get
		{
			if (_eventULS7074 == null)
			{
				_eventULS7074 = new ULSEvent_s(186740871u);
			}
			return _eventULS7074;
		}
	}

	public static ULSEvent_s eventULS7092
	{
		get
		{
			if (_eventULS7092 == null)
			{
				_eventULS7092 = new ULSEvent_s(186740872u);
			}
			return _eventULS7092;
		}
	}

	public static ULSEvent_sss eventULS7105
	{
		get
		{
			if (_eventULS7105 == null)
			{
				_eventULS7105 = new ULSEvent_sss(186740873u);
			}
			return _eventULS7105;
		}
	}

	public static ULSEvent_sss eventULS7110
	{
		get
		{
			if (_eventULS7110 == null)
			{
				_eventULS7110 = new ULSEvent_sss(186740874u);
			}
			return _eventULS7110;
		}
	}

	public static ULSEvent_sss eventULS7375
	{
		get
		{
			if (_eventULS7375 == null)
			{
				_eventULS7375 = new ULSEvent_sss(186740875u);
			}
			return _eventULS7375;
		}
	}

	public static ULSEvent_ eventULS7376
	{
		get
		{
			if (_eventULS7376 == null)
			{
				_eventULS7376 = new ULSEvent_(186740876u);
			}
			return _eventULS7376;
		}
	}

	public static ULSEvent_s eventULS7377
	{
		get
		{
			if (_eventULS7377 == null)
			{
				_eventULS7377 = new ULSEvent_s(186740877u);
			}
			return _eventULS7377;
		}
	}

	public static ULSEvent_s eventULS7379
	{
		get
		{
			if (_eventULS7379 == null)
			{
				_eventULS7379 = new ULSEvent_s(186740878u);
			}
			return _eventULS7379;
		}
	}

	public static ULSEvent_s eventULS7380
	{
		get
		{
			if (_eventULS7380 == null)
			{
				_eventULS7380 = new ULSEvent_s(186740879u);
			}
			return _eventULS7380;
		}
	}

	public static ULSEvent_ss eventULS7381
	{
		get
		{
			if (_eventULS7381 == null)
			{
				_eventULS7381 = new ULSEvent_ss(186740880u);
			}
			return _eventULS7381;
		}
	}

	public static ULSEvent_s eventULS7382
	{
		get
		{
			if (_eventULS7382 == null)
			{
				_eventULS7382 = new ULSEvent_s(186740881u);
			}
			return _eventULS7382;
		}
	}

	public static ULSEvent_ eventULS7384
	{
		get
		{
			if (_eventULS7384 == null)
			{
				_eventULS7384 = new ULSEvent_(186740882u);
			}
			return _eventULS7384;
		}
	}

	public static ULSEvent_ eventULS7385
	{
		get
		{
			if (_eventULS7385 == null)
			{
				_eventULS7385 = new ULSEvent_(186740883u);
			}
			return _eventULS7385;
		}
	}

	public static ULSEvent_ eventULS7386
	{
		get
		{
			if (_eventULS7386 == null)
			{
				_eventULS7386 = new ULSEvent_(186740884u);
			}
			return _eventULS7386;
		}
	}

	public static ULSEvent_ eventULS7387
	{
		get
		{
			if (_eventULS7387 == null)
			{
				_eventULS7387 = new ULSEvent_(186740885u);
			}
			return _eventULS7387;
		}
	}

	public static ULSEvent_s eventULS7622
	{
		get
		{
			if (_eventULS7622 == null)
			{
				_eventULS7622 = new ULSEvent_s(186740886u);
			}
			return _eventULS7622;
		}
	}

	public static ULSEvent_s eventULS7623
	{
		get
		{
			if (_eventULS7623 == null)
			{
				_eventULS7623 = new ULSEvent_s(186740887u);
			}
			return _eventULS7623;
		}
	}

	public static ULSEvent_ssss eventULS7625
	{
		get
		{
			if (_eventULS7625 == null)
			{
				_eventULS7625 = new ULSEvent_ssss(186740888u);
			}
			return _eventULS7625;
		}
	}

	public static ULSEvent_ssss eventULS7626
	{
		get
		{
			if (_eventULS7626 == null)
			{
				_eventULS7626 = new ULSEvent_ssss(186740889u);
			}
			return _eventULS7626;
		}
	}

	public static ULSEvent_ssss eventULS7627
	{
		get
		{
			if (_eventULS7627 == null)
			{
				_eventULS7627 = new ULSEvent_ssss(186740890u);
			}
			return _eventULS7627;
		}
	}

	public static ULSEvent_ eventULS7628
	{
		get
		{
			if (_eventULS7628 == null)
			{
				_eventULS7628 = new ULSEvent_(186740891u);
			}
			return _eventULS7628;
		}
	}

	public static ULSEvent_ eventULS7642
	{
		get
		{
			if (_eventULS7642 == null)
			{
				_eventULS7642 = new ULSEvent_(186740892u);
			}
			return _eventULS7642;
		}
	}

	public static ULSEvent_ss eventULS7643
	{
		get
		{
			if (_eventULS7643 == null)
			{
				_eventULS7643 = new ULSEvent_ss(186740893u);
			}
			return _eventULS7643;
		}
	}

	public static ULSEvent_ eventULS7644
	{
		get
		{
			if (_eventULS7644 == null)
			{
				_eventULS7644 = new ULSEvent_(186740894u);
			}
			return _eventULS7644;
		}
	}

	public static ULSEvent_ eventULS7645
	{
		get
		{
			if (_eventULS7645 == null)
			{
				_eventULS7645 = new ULSEvent_(186740895u);
			}
			return _eventULS7645;
		}
	}

	public static ULSEvent_s eventULS7646
	{
		get
		{
			if (_eventULS7646 == null)
			{
				_eventULS7646 = new ULSEvent_s(186740896u);
			}
			return _eventULS7646;
		}
	}

	public static ULSEvent_s eventPsActiveCacheDataValidationFailed
	{
		get
		{
			if (_eventPsActiveCacheDataValidationFailed == null)
			{
				_eventPsActiveCacheDataValidationFailed = new ULSEvent_s(186740897u);
			}
			return _eventPsActiveCacheDataValidationFailed;
		}
	}

	public static ULSEvent_ss eventPsActiveCacheInvalidDataFormat
	{
		get
		{
			if (_eventPsActiveCacheInvalidDataFormat == null)
			{
				_eventPsActiveCacheInvalidDataFormat = new ULSEvent_ss(186740898u);
			}
			return _eventPsActiveCacheInvalidDataFormat;
		}
	}

	public static ULSEvent_ss eventPsActiveCacheInvalidDataSize
	{
		get
		{
			if (_eventPsActiveCacheInvalidDataSize == null)
			{
				_eventPsActiveCacheInvalidDataSize = new ULSEvent_ss(186740899u);
			}
			return _eventPsActiveCacheInvalidDataSize;
		}
	}

	public static ULSEvent_s eventPsActiveCacheInvalidQueuedMessageFormat
	{
		get
		{
			if (_eventPsActiveCacheInvalidQueuedMessageFormat == null)
			{
				_eventPsActiveCacheInvalidQueuedMessageFormat = new ULSEvent_s(186740900u);
			}
			return _eventPsActiveCacheInvalidQueuedMessageFormat;
		}
	}

	public static ULSEvent_sss eventPsActiveCacheInvalidQueuedMessageType
	{
		get
		{
			if (_eventPsActiveCacheInvalidQueuedMessageType == null)
			{
				_eventPsActiveCacheInvalidQueuedMessageType = new ULSEvent_sss(186740901u);
			}
			return _eventPsActiveCacheInvalidQueuedMessageType;
		}
	}

	public static ULSEvent_s eventPsActiveCacheInvalidVersionStampForSave
	{
		get
		{
			if (_eventPsActiveCacheInvalidVersionStampForSave == null)
			{
				_eventPsActiveCacheInvalidVersionStampForSave = new ULSEvent_s(186740902u);
			}
			return _eventPsActiveCacheInvalidVersionStampForSave;
		}
	}

	public static ULSEvent_si eventPsActiveCacheNullQueuedMessage
	{
		get
		{
			if (_eventPsActiveCacheNullQueuedMessage == null)
			{
				_eventPsActiveCacheNullQueuedMessage = new ULSEvent_si(186740903u);
			}
			return _eventPsActiveCacheNullQueuedMessage;
		}
	}

	public static ULSEvent_s eventPsActiveCacheProjectTypeMismatch
	{
		get
		{
			if (_eventPsActiveCacheProjectTypeMismatch == null)
			{
				_eventPsActiveCacheProjectTypeMismatch = new ULSEvent_s(186740904u);
			}
			return _eventPsActiveCacheProjectTypeMismatch;
		}
	}

	public static ULSEvent_sis eventPsActiveCacheQueuedMessageExecutionError
	{
		get
		{
			if (_eventPsActiveCacheQueuedMessageExecutionError == null)
			{
				_eventPsActiveCacheQueuedMessageExecutionError = new ULSEvent_sis(186740905u);
			}
			return _eventPsActiveCacheQueuedMessageExecutionError;
		}
	}

	public static ULSEvent_s eventPsActiveCacheQueueJobAlreadyStarted
	{
		get
		{
			if (_eventPsActiveCacheQueueJobAlreadyStarted == null)
			{
				_eventPsActiveCacheQueueJobAlreadyStarted = new ULSEvent_s(186740906u);
			}
			return _eventPsActiveCacheQueueJobAlreadyStarted;
		}
	}

	public static ULSEvent_si eventPsActiveCacheUnsupportedDataFormatVersion
	{
		get
		{
			if (_eventPsActiveCacheUnsupportedDataFormatVersion == null)
			{
				_eventPsActiveCacheUnsupportedDataFormatVersion = new ULSEvent_si(186740907u);
			}
			return _eventPsActiveCacheUnsupportedDataFormatVersion;
		}
	}

	public static ULSEvent_ss eventPsActiveCacheUnsupportedQueueDataType
	{
		get
		{
			if (_eventPsActiveCacheUnsupportedQueueDataType == null)
			{
				_eventPsActiveCacheUnsupportedQueueDataType = new ULSEvent_ss(186740908u);
			}
			return _eventPsActiveCacheUnsupportedQueueDataType;
		}
	}

	public static ULSEvent_si eventPsActiveCacheUnsupportedQueuedMessageVersion
	{
		get
		{
			if (_eventPsActiveCacheUnsupportedQueuedMessageVersion == null)
			{
				_eventPsActiveCacheUnsupportedQueuedMessageVersion = new ULSEvent_si(186740909u);
			}
			return _eventPsActiveCacheUnsupportedQueuedMessageVersion;
		}
	}

	public static ULSEvent_s eventPsAdSyncAdConnectFail
	{
		get
		{
			if (_eventPsAdSyncAdConnectFail == null)
			{
				_eventPsAdSyncAdConnectFail = new ULSEvent_s(186740910u);
			}
			return _eventPsAdSyncAdConnectFail;
		}
	}

	public static ULSEvent_s eventPsAdSyncDeleteTimerJobFailed
	{
		get
		{
			if (_eventPsAdSyncDeleteTimerJobFailed == null)
			{
				_eventPsAdSyncDeleteTimerJobFailed = new ULSEvent_s(186740911u);
			}
			return _eventPsAdSyncDeleteTimerJobFailed;
		}
	}

	public static ULSEvent_s eventPsAdSyncUpdateTimerJobFailed
	{
		get
		{
			if (_eventPsAdSyncUpdateTimerJobFailed == null)
			{
				_eventPsAdSyncUpdateTimerJobFailed = new ULSEvent_s(186740912u);
			}
			return _eventPsAdSyncUpdateTimerJobFailed;
		}
	}

	public static ULSEvent_s eventPsArchiveCategoriesFailed
	{
		get
		{
			if (_eventPsArchiveCategoriesFailed == null)
			{
				_eventPsArchiveCategoriesFailed = new ULSEvent_s(186740913u);
			}
			return _eventPsArchiveCategoriesFailed;
		}
	}

	public static ULSEvent_ssssss eventPsArchiveCategoriesFailure
	{
		get
		{
			if (_eventPsArchiveCategoriesFailure == null)
			{
				_eventPsArchiveCategoriesFailure = new ULSEvent_ssssss(186740914u);
			}
			return _eventPsArchiveCategoriesFailure;
		}
	}

	public static ULSEvent_s eventPsArchiveCustomFieldsFailed
	{
		get
		{
			if (_eventPsArchiveCustomFieldsFailed == null)
			{
				_eventPsArchiveCustomFieldsFailed = new ULSEvent_s(186740915u);
			}
			return _eventPsArchiveCustomFieldsFailed;
		}
	}

	public static ULSEvent_ssssss eventPsArchiveCustomFieldsFailure
	{
		get
		{
			if (_eventPsArchiveCustomFieldsFailure == null)
			{
				_eventPsArchiveCustomFieldsFailure = new ULSEvent_ssssss(186740916u);
			}
			return _eventPsArchiveCustomFieldsFailure;
		}
	}

	public static ULSEvent_s eventPsArchiveGlobalProjectFailed
	{
		get
		{
			if (_eventPsArchiveGlobalProjectFailed == null)
			{
				_eventPsArchiveGlobalProjectFailed = new ULSEvent_s(186740917u);
			}
			return _eventPsArchiveGlobalProjectFailed;
		}
	}

	public static ULSEvent_ssssss eventPsArchiveGlobalProjectFailure
	{
		get
		{
			if (_eventPsArchiveGlobalProjectFailure == null)
			{
				_eventPsArchiveGlobalProjectFailure = new ULSEvent_ssssss(186740918u);
			}
			return _eventPsArchiveGlobalProjectFailure;
		}
	}

	public static ULSEvent_s eventPsArchiveProjectFailed
	{
		get
		{
			if (_eventPsArchiveProjectFailed == null)
			{
				_eventPsArchiveProjectFailed = new ULSEvent_s(186740919u);
			}
			return _eventPsArchiveProjectFailed;
		}
	}

	public static ULSEvent_ssssss eventPsArchiveProjectFailure
	{
		get
		{
			if (_eventPsArchiveProjectFailure == null)
			{
				_eventPsArchiveProjectFailure = new ULSEvent_ssssss(186740920u);
			}
			return _eventPsArchiveProjectFailure;
		}
	}

	public static ULSEvent_s eventPsArchiveProjectsFailed
	{
		get
		{
			if (_eventPsArchiveProjectsFailed == null)
			{
				_eventPsArchiveProjectsFailed = new ULSEvent_s(186740921u);
			}
			return _eventPsArchiveProjectsFailed;
		}
	}

	public static ULSEvent_s eventPsArchiveReadProjectArchiveRetentionSettingFailed
	{
		get
		{
			if (_eventPsArchiveReadProjectArchiveRetentionSettingFailed == null)
			{
				_eventPsArchiveReadProjectArchiveRetentionSettingFailed = new ULSEvent_s(186740922u);
			}
			return _eventPsArchiveReadProjectArchiveRetentionSettingFailed;
		}
	}

	public static ULSEvent_s eventPsArchiveResourcesFailed
	{
		get
		{
			if (_eventPsArchiveResourcesFailed == null)
			{
				_eventPsArchiveResourcesFailed = new ULSEvent_s(186740923u);
			}
			return _eventPsArchiveResourcesFailed;
		}
	}

	public static ULSEvent_ssssss eventPsArchiveResourcesFailure
	{
		get
		{
			if (_eventPsArchiveResourcesFailure == null)
			{
				_eventPsArchiveResourcesFailure = new ULSEvent_ssssss(186740924u);
			}
			return _eventPsArchiveResourcesFailure;
		}
	}

	public static ULSEvent_s eventPsArchiveSystemSettingsFailed
	{
		get
		{
			if (_eventPsArchiveSystemSettingsFailed == null)
			{
				_eventPsArchiveSystemSettingsFailed = new ULSEvent_s(186740925u);
			}
			return _eventPsArchiveSystemSettingsFailed;
		}
	}

	public static ULSEvent_ssssss eventPsArchiveSystemSettingsFailure
	{
		get
		{
			if (_eventPsArchiveSystemSettingsFailure == null)
			{
				_eventPsArchiveSystemSettingsFailure = new ULSEvent_ssssss(186740926u);
			}
			return _eventPsArchiveSystemSettingsFailure;
		}
	}

	public static ULSEvent_s eventPsArchiveViewsFailed
	{
		get
		{
			if (_eventPsArchiveViewsFailed == null)
			{
				_eventPsArchiveViewsFailed = new ULSEvent_s(186740927u);
			}
			return _eventPsArchiveViewsFailed;
		}
	}

	public static ULSEvent_ssssss eventPsArchiveViewsFailure
	{
		get
		{
			if (_eventPsArchiveViewsFailure == null)
			{
				_eventPsArchiveViewsFailure = new ULSEvent_ssssss(186740928u);
			}
			return _eventPsArchiveViewsFailure;
		}
	}

	public static ULSEvent_ss eventPsCBSASConnectionFailure
	{
		get
		{
			if (_eventPsCBSASConnectionFailure == null)
			{
				_eventPsCBSASConnectionFailure = new ULSEvent_ss(186740929u);
			}
			return _eventPsCBSASConnectionFailure;
		}
	}

	public static ULSEvent_sss eventPsCBSASEntityLimitation
	{
		get
		{
			if (_eventPsCBSASEntityLimitation == null)
			{
				_eventPsCBSASEntityLimitation = new ULSEvent_sss(186740930u);
			}
			return _eventPsCBSASEntityLimitation;
		}
	}

	public static ULSEvent_sss eventPsCBSASServerLockTimeOut
	{
		get
		{
			if (_eventPsCBSASServerLockTimeOut == null)
			{
				_eventPsCBSASServerLockTimeOut = new ULSEvent_sss(186740931u);
			}
			return _eventPsCBSASServerLockTimeOut;
		}
	}

	public static ULSEvent_s eventPsCBSAttemptToOverwrite
	{
		get
		{
			if (_eventPsCBSAttemptToOverwrite == null)
			{
				_eventPsCBSAttemptToOverwrite = new ULSEvent_s(186740932u);
			}
			return _eventPsCBSAttemptToOverwrite;
		}
	}

	public static ULSEvent_ss eventPsCBSDsoNotInstalled
	{
		get
		{
			if (_eventPsCBSDsoNotInstalled == null)
			{
				_eventPsCBSDsoNotInstalled = new ULSEvent_ss(186740933u);
			}
			return _eventPsCBSDsoNotInstalled;
		}
	}

	public static ULSEvent_ss eventPsCBSDsoTranslatorNotFound
	{
		get
		{
			if (_eventPsCBSDsoTranslatorNotFound == null)
			{
				_eventPsCBSDsoTranslatorNotFound = new ULSEvent_ss(186740934u);
			}
			return _eventPsCBSDsoTranslatorNotFound;
		}
	}

	public static ULSEvent_sss eventPsCBSGeneralFailure
	{
		get
		{
			if (_eventPsCBSGeneralFailure == null)
			{
				_eventPsCBSGeneralFailure = new ULSEvent_sss(186740935u);
			}
			return _eventPsCBSGeneralFailure;
		}
	}

	public static ULSEvent_sss eventPsCBSMetadataProcessingFailure
	{
		get
		{
			if (_eventPsCBSMetadataProcessingFailure == null)
			{
				_eventPsCBSMetadataProcessingFailure = new ULSEvent_sss(186740936u);
			}
			return _eventPsCBSMetadataProcessingFailure;
		}
	}

	public static ULSEvent_sss eventPsCBSOlapDatabaseSetupFailure
	{
		get
		{
			if (_eventPsCBSOlapDatabaseSetupFailure == null)
			{
				_eventPsCBSOlapDatabaseSetupFailure = new ULSEvent_sss(186740937u);
			}
			return _eventPsCBSOlapDatabaseSetupFailure;
		}
	}

	public static ULSEvent_sss eventPsCBSOlapProcessingFailure
	{
		get
		{
			if (_eventPsCBSOlapProcessingFailure == null)
			{
				_eventPsCBSOlapProcessingFailure = new ULSEvent_sss(186740938u);
			}
			return _eventPsCBSOlapProcessingFailure;
		}
	}

	public static ULSEvent_sss eventPsCBSQueueingRequestFailed
	{
		get
		{
			if (_eventPsCBSQueueingRequestFailed == null)
			{
				_eventPsCBSQueueingRequestFailed = new ULSEvent_sss(186740939u);
			}
			return _eventPsCBSQueueingRequestFailed;
		}
	}

	public static ULSEvent_sss eventPsCBSRequestInvalidArguments
	{
		get
		{
			if (_eventPsCBSRequestInvalidArguments == null)
			{
				_eventPsCBSRequestInvalidArguments = new ULSEvent_sss(186740940u);
			}
			return _eventPsCBSRequestInvalidArguments;
		}
	}

	public static ULSEvent_ss eventPsCBSUpdateCubeCalculatedMeasureDefintionError
	{
		get
		{
			if (_eventPsCBSUpdateCubeCalculatedMeasureDefintionError == null)
			{
				_eventPsCBSUpdateCubeCalculatedMeasureDefintionError = new ULSEvent_ss(186740941u);
			}
			return _eventPsCBSUpdateCubeCalculatedMeasureDefintionError;
		}
	}

	public static ULSEvent_s eventPsGeneralActionCanceledBecauseServerEventServiceNotFound
	{
		get
		{
			if (_eventPsGeneralActionCanceledBecauseServerEventServiceNotFound == null)
			{
				_eventPsGeneralActionCanceledBecauseServerEventServiceNotFound = new ULSEvent_s(186740942u);
			}
			return _eventPsGeneralActionCanceledBecauseServerEventServiceNotFound;
		}
	}

	public static ULSEvent_ss eventPsGeneralActionCanceledBecauseServerEventServiceProblem
	{
		get
		{
			if (_eventPsGeneralActionCanceledBecauseServerEventServiceProblem == null)
			{
				_eventPsGeneralActionCanceledBecauseServerEventServiceProblem = new ULSEvent_ss(186740943u);
			}
			return _eventPsGeneralActionCanceledBecauseServerEventServiceProblem;
		}
	}

	public static ULSEvent_ss eventPsGeneralActionCanceledByEventHandler
	{
		get
		{
			if (_eventPsGeneralActionCanceledByEventHandler == null)
			{
				_eventPsGeneralActionCanceledByEventHandler = new ULSEvent_ss(186740944u);
			}
			return _eventPsGeneralActionCanceledByEventHandler;
		}
	}

	public static ULSEvent_ssss eventPsGeneralDalErrorConnectingToDatabase
	{
		get
		{
			if (_eventPsGeneralDalErrorConnectingToDatabase == null)
			{
				_eventPsGeneralDalErrorConnectingToDatabase = new ULSEvent_ssss(186740945u);
			}
			return _eventPsGeneralDalErrorConnectingToDatabase;
		}
	}

	public static ULSEvent_ss eventPsGeneralDalErrorGettingConnectionStrings
	{
		get
		{
			if (_eventPsGeneralDalErrorGettingConnectionStrings == null)
			{
				_eventPsGeneralDalErrorGettingConnectionStrings = new ULSEvent_ss(186740946u);
			}
			return _eventPsGeneralDalErrorGettingConnectionStrings;
		}
	}

	public static ULSEvent_s eventPsGeneralDalInvalidArgumentCountCreatingFilter
	{
		get
		{
			if (_eventPsGeneralDalInvalidArgumentCountCreatingFilter == null)
			{
				_eventPsGeneralDalInvalidArgumentCountCreatingFilter = new ULSEvent_s(186740947u);
			}
			return _eventPsGeneralDalInvalidArgumentCountCreatingFilter;
		}
	}

	public static ULSEvent_s eventPsGeneralInvalidDataStore
	{
		get
		{
			if (_eventPsGeneralInvalidDataStore == null)
			{
				_eventPsGeneralInvalidDataStore = new ULSEvent_s(186740948u);
			}
			return _eventPsGeneralInvalidDataStore;
		}
	}

	public static ULSEvent_ssss eventPsGeneralQueueCorrelationBlocked
	{
		get
		{
			if (_eventPsGeneralQueueCorrelationBlocked == null)
			{
				_eventPsGeneralQueueCorrelationBlocked = new ULSEvent_ssss(186740949u);
			}
			return _eventPsGeneralQueueCorrelationBlocked;
		}
	}

	public static ULSEvent_sss eventPsGeneralQueueException
	{
		get
		{
			if (_eventPsGeneralQueueException == null)
			{
				_eventPsGeneralQueueException = new ULSEvent_sss(186740950u);
			}
			return _eventPsGeneralQueueException;
		}
	}

	public static ULSEvent_sssssss eventPsGeneralQueueJobFailed
	{
		get
		{
			if (_eventPsGeneralQueueJobFailed == null)
			{
				_eventPsGeneralQueueJobFailed = new ULSEvent_sssssss(186740951u);
			}
			return _eventPsGeneralQueueJobFailed;
		}
	}

	public static ULSEvent_sss eventPsAdSyncAdTopLevelGroupHasNoMembers
	{
		get
		{
			if (_eventPsAdSyncAdTopLevelGroupHasNoMembers == null)
			{
				_eventPsAdSyncAdTopLevelGroupHasNoMembers = new ULSEvent_sss(186740952u);
			}
			return _eventPsAdSyncAdTopLevelGroupHasNoMembers;
		}
	}

	public static ULSEvent_sss eventPsAdSyncERPGroupCouldNotBeResolved
	{
		get
		{
			if (_eventPsAdSyncERPGroupCouldNotBeResolved == null)
			{
				_eventPsAdSyncERPGroupCouldNotBeResolved = new ULSEvent_sss(186740953u);
			}
			return _eventPsAdSyncERPGroupCouldNotBeResolved;
		}
	}

	public static ULSEvent_s eventPsAdSyncERPGroupGuidNotSet
	{
		get
		{
			if (_eventPsAdSyncERPGroupGuidNotSet == null)
			{
				_eventPsAdSyncERPGroupGuidNotSet = new ULSEvent_s(186740954u);
			}
			return _eventPsAdSyncERPGroupGuidNotSet;
		}
	}

	public static ULSEvent_s eventPsAdSyncERPSyncCancelledByEvent
	{
		get
		{
			if (_eventPsAdSyncERPSyncCancelledByEvent == null)
			{
				_eventPsAdSyncERPSyncCancelledByEvent = new ULSEvent_s(186740955u);
			}
			return _eventPsAdSyncERPSyncCancelledByEvent;
		}
	}

	public static ULSEvent_ssss eventPsAdSyncExceptionOccurred
	{
		get
		{
			if (_eventPsAdSyncExceptionOccurred == null)
			{
				_eventPsAdSyncExceptionOccurred = new ULSEvent_ssss(186740956u);
			}
			return _eventPsAdSyncExceptionOccurred;
		}
	}

	public static ULSEvent_sssss eventPsAdSyncPWAGroupCouldNotBeResolved
	{
		get
		{
			if (_eventPsAdSyncPWAGroupCouldNotBeResolved == null)
			{
				_eventPsAdSyncPWAGroupCouldNotBeResolved = new ULSEvent_sssss(186740957u);
			}
			return _eventPsAdSyncPWAGroupCouldNotBeResolved;
		}
	}

	public static ULSEvent_s eventPsAdSyncSyncAllGroupsCancelledByEvent
	{
		get
		{
			if (_eventPsAdSyncSyncAllGroupsCancelledByEvent == null)
			{
				_eventPsAdSyncSyncAllGroupsCancelledByEvent = new ULSEvent_s(186740958u);
			}
			return _eventPsAdSyncSyncAllGroupsCancelledByEvent;
		}
	}

	public static ULSEvent_ssss eventPsAdSyncSyncGroupCancelledByEvent
	{
		get
		{
			if (_eventPsAdSyncSyncGroupCancelledByEvent == null)
			{
				_eventPsAdSyncSyncGroupCancelledByEvent = new ULSEvent_ssss(186740959u);
			}
			return _eventPsAdSyncSyncGroupCancelledByEvent;
		}
	}

	public static ULSEvent_s eventPsApplyResourceCapacityTimeRangeJobEnd
	{
		get
		{
			if (_eventPsApplyResourceCapacityTimeRangeJobEnd == null)
			{
				_eventPsApplyResourceCapacityTimeRangeJobEnd = new ULSEvent_s(186740960u);
			}
			return _eventPsApplyResourceCapacityTimeRangeJobEnd;
		}
	}

	public static ULSEvent_sss eventPsApplyResourceCapacityTimeRangeJobFailed
	{
		get
		{
			if (_eventPsApplyResourceCapacityTimeRangeJobFailed == null)
			{
				_eventPsApplyResourceCapacityTimeRangeJobFailed = new ULSEvent_sss(186740961u);
			}
			return _eventPsApplyResourceCapacityTimeRangeJobFailed;
		}
	}

	public static ULSEvent_s eventPsCBSRequestProcessEndInformationEvent
	{
		get
		{
			if (_eventPsCBSRequestProcessEndInformationEvent == null)
			{
				_eventPsCBSRequestProcessEndInformationEvent = new ULSEvent_s(186740962u);
			}
			return _eventPsCBSRequestProcessEndInformationEvent;
		}
	}

	public static ULSEvent_s eventPsCBSRequestProcessStartInformationEvent
	{
		get
		{
			if (_eventPsCBSRequestProcessStartInformationEvent == null)
			{
				_eventPsCBSRequestProcessStartInformationEvent = new ULSEvent_s(186740963u);
			}
			return _eventPsCBSRequestProcessStartInformationEvent;
		}
	}

	public static ULSEvent_s eventPsCBSRequestQueuedInformationEvent
	{
		get
		{
			if (_eventPsCBSRequestQueuedInformationEvent == null)
			{
				_eventPsCBSRequestQueuedInformationEvent = new ULSEvent_s(186740964u);
			}
			return _eventPsCBSRequestQueuedInformationEvent;
		}
	}

	public static ULSEvent_s eventPsNotificationCheckReminderExecuted
	{
		get
		{
			if (_eventPsNotificationCheckReminderExecuted == null)
			{
				_eventPsNotificationCheckReminderExecuted = new ULSEvent_s(186740965u);
			}
			return _eventPsNotificationCheckReminderExecuted;
		}
	}

	public static ULSEvent_ss eventPsNotificationCheckReminderFailed
	{
		get
		{
			if (_eventPsNotificationCheckReminderFailed == null)
			{
				_eventPsNotificationCheckReminderFailed = new ULSEvent_ss(186740966u);
			}
			return _eventPsNotificationCheckReminderFailed;
		}
	}

	public static ULSEvent_ss eventPsPrjProjectDoesNotExist
	{
		get
		{
			if (_eventPsPrjProjectDoesNotExist == null)
			{
				_eventPsPrjProjectDoesNotExist = new ULSEvent_ss(186740967u);
			}
			return _eventPsPrjProjectDoesNotExist;
		}
	}

	public static ULSEvent_ssss eventPsQueueJobsRedistributed
	{
		get
		{
			if (_eventPsQueueJobsRedistributed == null)
			{
				_eventPsQueueJobsRedistributed = new ULSEvent_ssss(186740968u);
			}
			return _eventPsQueueJobsRedistributed;
		}
	}

	public static ULSEvent_ss eventPsQueueOutOfSystemResources
	{
		get
		{
			if (_eventPsQueueOutOfSystemResources == null)
			{
				_eventPsQueueOutOfSystemResources = new ULSEvent_ss(186740969u);
			}
			return _eventPsQueueOutOfSystemResources;
		}
	}

	public static ULSEvent_ssss eventPsQueueSettingConstrained
	{
		get
		{
			if (_eventPsQueueSettingConstrained == null)
			{
				_eventPsQueueSettingConstrained = new ULSEvent_ssss(186740970u);
			}
			return _eventPsQueueSettingConstrained;
		}
	}

	public static ULSEvent_sss eventPsQueueSqlError
	{
		get
		{
			if (_eventPsQueueSqlError == null)
			{
				_eventPsQueueSqlError = new ULSEvent_sss(186740971u);
			}
			return _eventPsQueueSqlError;
		}
	}

	public static ULSEvent_ss eventPsQueueSystemCannotStart
	{
		get
		{
			if (_eventPsQueueSystemCannotStart == null)
			{
				_eventPsQueueSystemCannotStart = new ULSEvent_ss(186740972u);
			}
			return _eventPsQueueSystemCannotStart;
		}
	}

	public static ULSEvent_s eventPsQueueSystemNoPWASites
	{
		get
		{
			if (_eventPsQueueSystemNoPWASites == null)
			{
				_eventPsQueueSystemNoPWASites = new ULSEvent_s(186740973u);
			}
			return _eventPsQueueSystemNoPWASites;
		}
	}

	public static ULSEvent_sss eventPsQueueSystemRestarting
	{
		get
		{
			if (_eventPsQueueSystemRestarting == null)
			{
				_eventPsQueueSystemRestarting = new ULSEvent_sss(186740974u);
			}
			return _eventPsQueueSystemRestarting;
		}
	}

	public static ULSEvent_ss eventPsQueueSystemSqlFail
	{
		get
		{
			if (_eventPsQueueSystemSqlFail == null)
			{
				_eventPsQueueSystemSqlFail = new ULSEvent_ss(186740975u);
			}
			return _eventPsQueueSystemSqlFail;
		}
	}

	public static ULSEvent_ss eventPsQueueSystemSqlRetry
	{
		get
		{
			if (_eventPsQueueSystemSqlRetry == null)
			{
				_eventPsQueueSystemSqlRetry = new ULSEvent_ss(186740976u);
			}
			return _eventPsQueueSystemSqlRetry;
		}
	}

	public static ULSEvent_ss eventPsQueueSystemStartedSuccessfully
	{
		get
		{
			if (_eventPsQueueSystemStartedSuccessfully == null)
			{
				_eventPsQueueSystemStartedSuccessfully = new ULSEvent_ss(186740977u);
			}
			return _eventPsQueueSystemStartedSuccessfully;
		}
	}

	public static ULSEvent_sss eventPsQueueUnexpectedException
	{
		get
		{
			if (_eventPsQueueUnexpectedException == null)
			{
				_eventPsQueueUnexpectedException = new ULSEvent_sss(186740978u);
			}
			return _eventPsQueueUnexpectedException;
		}
	}

	public static ULSEvent_ssss eventPsReportingEventFireFailed
	{
		get
		{
			if (_eventPsReportingEventFireFailed == null)
			{
				_eventPsReportingEventFireFailed = new ULSEvent_ssss(186740979u);
			}
			return _eventPsReportingEventFireFailed;
		}
	}

	public static ULSEvent_ss eventPsServerEventServiceCouldNotBeReached
	{
		get
		{
			if (_eventPsServerEventServiceCouldNotBeReached == null)
			{
				_eventPsServerEventServiceCouldNotBeReached = new ULSEvent_ss(186740980u);
			}
			return _eventPsServerEventServiceCouldNotBeReached;
		}
	}

	public static ULSEvent_sssss eventPsUserViewRefreshMessagedNotQueued
	{
		get
		{
			if (_eventPsUserViewRefreshMessagedNotQueued == null)
			{
				_eventPsUserViewRefreshMessagedNotQueued = new ULSEvent_sssss(186740981u);
			}
			return _eventPsUserViewRefreshMessagedNotQueued;
		}
	}

	public static ULSEvent_ss eventPsTimsheetUserViewRefreshMessagedNotQueued
	{
		get
		{
			if (_eventPsTimsheetUserViewRefreshMessagedNotQueued == null)
			{
				_eventPsTimsheetUserViewRefreshMessagedNotQueued = new ULSEvent_ss(186740982u);
			}
			return _eventPsTimsheetUserViewRefreshMessagedNotQueued;
		}
	}

	public static ULSEvent_ss eventPsUserViewWasTruncated
	{
		get
		{
			if (_eventPsUserViewWasTruncated == null)
			{
				_eventPsUserViewWasTruncated = new ULSEvent_ss(186740983u);
			}
			return _eventPsUserViewWasTruncated;
		}
	}

	public static ULSEvent_ssss eventPsWSSCannotCreateSPChangeToken
	{
		get
		{
			if (_eventPsWSSCannotCreateSPChangeToken == null)
			{
				_eventPsWSSCannotCreateSPChangeToken = new ULSEvent_ssss(186740984u);
			}
			return _eventPsWSSCannotCreateSPChangeToken;
		}
	}

	public static ULSEvent_ssss eventPsWSSFormatError
	{
		get
		{
			if (_eventPsWSSFormatError == null)
			{
				_eventPsWSSFormatError = new ULSEvent_ssss(186740985u);
			}
			return _eventPsWSSFormatError;
		}
	}

	public static ULSEvent_ssss eventPsWSSIncrementalTransferFailed
	{
		get
		{
			if (_eventPsWSSIncrementalTransferFailed == null)
			{
				_eventPsWSSIncrementalTransferFailed = new ULSEvent_ssss(186740986u);
			}
			return _eventPsWSSIncrementalTransferFailed;
		}
	}

	public static ULSEvent_ss eventPsWssUserNameNotValidNTAccount
	{
		get
		{
			if (_eventPsWssUserNameNotValidNTAccount == null)
			{
				_eventPsWssUserNameNotValidNTAccount = new ULSEvent_ss(186740987u);
			}
			return _eventPsWssUserNameNotValidNTAccount;
		}
	}

	public static ULSEvent_sss eventPsWSSWrongWebTemplateLCIDEvent
	{
		get
		{
			if (_eventPsWSSWrongWebTemplateLCIDEvent == null)
			{
				_eventPsWSSWrongWebTemplateLCIDEvent = new ULSEvent_sss(186740988u);
			}
			return _eventPsWSSWrongWebTemplateLCIDEvent;
		}
	}

	public static ULSEvent_sss eventPsNotificationEMailDeliveryFailed
	{
		get
		{
			if (_eventPsNotificationEMailDeliveryFailed == null)
			{
				_eventPsNotificationEMailDeliveryFailed = new ULSEvent_sss(186740989u);
			}
			return _eventPsNotificationEMailDeliveryFailed;
		}
	}

	public static ULSEvent_sss eventPsNotificationQueueMessageFailed
	{
		get
		{
			if (_eventPsNotificationQueueMessageFailed == null)
			{
				_eventPsNotificationQueueMessageFailed = new ULSEvent_sss(186740990u);
			}
			return _eventPsNotificationQueueMessageFailed;
		}
	}

	public static ULSEvent_sss eventPsNotificationReminderChildNotFound
	{
		get
		{
			if (_eventPsNotificationReminderChildNotFound == null)
			{
				_eventPsNotificationReminderChildNotFound = new ULSEvent_sss(186740991u);
			}
			return _eventPsNotificationReminderChildNotFound;
		}
	}

	public static ULSEvent_sss eventPsNotificationReminderChildStillSubscribed
	{
		get
		{
			if (_eventPsNotificationReminderChildStillSubscribed == null)
			{
				_eventPsNotificationReminderChildStillSubscribed = new ULSEvent_sss(186740992u);
			}
			return _eventPsNotificationReminderChildStillSubscribed;
		}
	}

	public static ULSEvent_sss eventPsNotificationReminderParentNotFound
	{
		get
		{
			if (_eventPsNotificationReminderParentNotFound == null)
			{
				_eventPsNotificationReminderParentNotFound = new ULSEvent_sss(186740993u);
			}
			return _eventPsNotificationReminderParentNotFound;
		}
	}

	public static ULSEvent_sss eventPsNotificationReminderParentNotSubscribed
	{
		get
		{
			if (_eventPsNotificationReminderParentNotSubscribed == null)
			{
				_eventPsNotificationReminderParentNotSubscribed = new ULSEvent_sss(186740994u);
			}
			return _eventPsNotificationReminderParentNotSubscribed;
		}
	}

	public static ULSEvent_ss eventPsNotificationReminderUnknown
	{
		get
		{
			if (_eventPsNotificationReminderUnknown == null)
			{
				_eventPsNotificationReminderUnknown = new ULSEvent_ss(186740995u);
			}
			return _eventPsNotificationReminderUnknown;
		}
	}

	public static ULSEvent_sss eventPsNotificationXSLTTransformationError
	{
		get
		{
			if (_eventPsNotificationXSLTTransformationError == null)
			{
				_eventPsNotificationXSLTTransformationError = new ULSEvent_sss(186740996u);
			}
			return _eventPsNotificationXSLTTransformationError;
		}
	}

	public static ULSEvent_ssssss eventPsProjectArchiveRetentionDeleteFailure
	{
		get
		{
			if (_eventPsProjectArchiveRetentionDeleteFailure == null)
			{
				_eventPsProjectArchiveRetentionDeleteFailure = new ULSEvent_ssssss(186740997u);
			}
			return _eventPsProjectArchiveRetentionDeleteFailure;
		}
	}

	public static ULSEvent_ssssss eventPsProjectDeleteFailure
	{
		get
		{
			if (_eventPsProjectDeleteFailure == null)
			{
				_eventPsProjectDeleteFailure = new ULSEvent_ssssss(186740998u);
			}
			return _eventPsProjectDeleteFailure;
		}
	}

	public static ULSEvent_s eventPsProjectFormulaCalculationException
	{
		get
		{
			if (_eventPsProjectFormulaCalculationException == null)
			{
				_eventPsProjectFormulaCalculationException = new ULSEvent_s(186740999u);
			}
			return _eventPsProjectFormulaCalculationException;
		}
	}

	public static ULSEvent_s eventPsProjectGlobalNotFound
	{
		get
		{
			if (_eventPsProjectGlobalNotFound == null)
			{
				_eventPsProjectGlobalNotFound = new ULSEvent_s(186741000u);
			}
			return _eventPsProjectGlobalNotFound;
		}
	}

	public static ULSEvent_ss eventPsProjectNodeConsistencyException
	{
		get
		{
			if (_eventPsProjectNodeConsistencyException == null)
			{
				_eventPsProjectNodeConsistencyException = new ULSEvent_ss(186741001u);
			}
			return _eventPsProjectNodeConsistencyException;
		}
	}

	public static ULSEvent_ss eventPsProjectPublishEnqueueFailure
	{
		get
		{
			if (_eventPsProjectPublishEnqueueFailure == null)
			{
				_eventPsProjectPublishEnqueueFailure = new ULSEvent_ss(186741002u);
			}
			return _eventPsProjectPublishEnqueueFailure;
		}
	}

	public static ULSEvent_s eventPsProjectPublishFailed
	{
		get
		{
			if (_eventPsProjectPublishFailed == null)
			{
				_eventPsProjectPublishFailed = new ULSEvent_s(186741003u);
			}
			return _eventPsProjectPublishFailed;
		}
	}

	public static ULSEvent_ssssss eventPsProjectPublishFailure
	{
		get
		{
			if (_eventPsProjectPublishFailure == null)
			{
				_eventPsProjectPublishFailure = new ULSEvent_ssssss(186741004u);
			}
			return _eventPsProjectPublishFailure;
		}
	}

	public static ULSEvent_ssssss eventPsProjectReversePublishFailure
	{
		get
		{
			if (_eventPsProjectReversePublishFailure == null)
			{
				_eventPsProjectReversePublishFailure = new ULSEvent_ssssss(186741005u);
			}
			return _eventPsProjectReversePublishFailure;
		}
	}

	public static ULSEvent_ss eventPsProjectSchedulingEngineException
	{
		get
		{
			if (_eventPsProjectSchedulingEngineException == null)
			{
				_eventPsProjectSchedulingEngineException = new ULSEvent_ss(186741006u);
			}
			return _eventPsProjectSchedulingEngineException;
		}
	}

	public static ULSEvent_s eventPsProjectUpdateDatabaseException
	{
		get
		{
			if (_eventPsProjectUpdateDatabaseException == null)
			{
				_eventPsProjectUpdateDatabaseException = new ULSEvent_s(186741007u);
			}
			return _eventPsProjectUpdateDatabaseException;
		}
	}

	public static ULSEvent_sss eventPsReportingAttributeCubeSettingsChangedMessageFailed
	{
		get
		{
			if (_eventPsReportingAttributeCubeSettingsChangedMessageFailed == null)
			{
				_eventPsReportingAttributeCubeSettingsChangedMessageFailed = new ULSEvent_sss(186741008u);
			}
			return _eventPsReportingAttributeCubeSettingsChangedMessageFailed;
		}
	}

	public static ULSEvent_sss eventPsReportingBaseCalendarChangeMessageFailed
	{
		get
		{
			if (_eventPsReportingBaseCalendarChangeMessageFailed == null)
			{
				_eventPsReportingBaseCalendarChangeMessageFailed = new ULSEvent_sss(186741009u);
			}
			return _eventPsReportingBaseCalendarChangeMessageFailed;
		}
	}

	public static ULSEvent_ssss eventPsReportingCustomFieldMetadataChangeMessageFailed
	{
		get
		{
			if (_eventPsReportingCustomFieldMetadataChangeMessageFailed == null)
			{
				_eventPsReportingCustomFieldMetadataChangeMessageFailed = new ULSEvent_ssss(186741010u);
			}
			return _eventPsReportingCustomFieldMetadataChangeMessageFailed;
		}
	}

	public static ULSEvent_sss eventPsReportingTimesheetProjectAggregationMessageFailed
	{
		get
		{
			if (_eventPsReportingTimesheetProjectAggregationMessageFailed == null)
			{
				_eventPsReportingTimesheetProjectAggregationMessageFailed = new ULSEvent_sss(186741011u);
			}
			return _eventPsReportingTimesheetProjectAggregationMessageFailed;
		}
	}

	public static ULSEvent_sss eventPsReportingRdbBulkDataSyncMessageFailed
	{
		get
		{
			if (_eventPsReportingRdbBulkDataSyncMessageFailed == null)
			{
				_eventPsReportingRdbBulkDataSyncMessageFailed = new ULSEvent_sss(186741012u);
			}
			return _eventPsReportingRdbBulkDataSyncMessageFailed;
		}
	}

	public static ULSEvent_ssss eventPsReportingEntityUserViewChangedMessageFailed
	{
		get
		{
			if (_eventPsReportingEntityUserViewChangedMessageFailed == null)
			{
				_eventPsReportingEntityUserViewChangedMessageFailed = new ULSEvent_ssss(186741013u);
			}
			return _eventPsReportingEntityUserViewChangedMessageFailed;
		}
	}

	public static ULSEvent_sss eventPsReportingFiscalPeriodChangeMessageFailed
	{
		get
		{
			if (_eventPsReportingFiscalPeriodChangeMessageFailed == null)
			{
				_eventPsReportingFiscalPeriodChangeMessageFailed = new ULSEvent_sss(186741014u);
			}
			return _eventPsReportingFiscalPeriodChangeMessageFailed;
		}
	}

	public static ULSEvent_sss eventPsReportingGetSPWebFailed
	{
		get
		{
			if (_eventPsReportingGetSPWebFailed == null)
			{
				_eventPsReportingGetSPWebFailed = new ULSEvent_sss(186741015u);
			}
			return _eventPsReportingGetSPWebFailed;
		}
	}

	public static ULSEvent_ssss eventPsReportingLookupTableChangeMessageFailed
	{
		get
		{
			if (_eventPsReportingLookupTableChangeMessageFailed == null)
			{
				_eventPsReportingLookupTableChangeMessageFailed = new ULSEvent_ssss(186741016u);
			}
			return _eventPsReportingLookupTableChangeMessageFailed;
		}
	}

	public static ULSEvent_ssss eventPsReportingProjectChangeMessageFailed
	{
		get
		{
			if (_eventPsReportingProjectChangeMessageFailed == null)
			{
				_eventPsReportingProjectChangeMessageFailed = new ULSEvent_ssss(186741017u);
			}
			return _eventPsReportingProjectChangeMessageFailed;
		}
	}

	public static ULSEvent_ssss eventPsReportingQueueMessageSubmitFailed
	{
		get
		{
			if (_eventPsReportingQueueMessageSubmitFailed == null)
			{
				_eventPsReportingQueueMessageSubmitFailed = new ULSEvent_ssss(186741018u);
			}
			return _eventPsReportingQueueMessageSubmitFailed;
		}
	}

	public static ULSEvent_sss eventPsReportingRDBRefreshMessageFailed
	{
		get
		{
			if (_eventPsReportingRDBRefreshMessageFailed == null)
			{
				_eventPsReportingRDBRefreshMessageFailed = new ULSEvent_sss(186741019u);
			}
			return _eventPsReportingRDBRefreshMessageFailed;
		}
	}

	public static ULSEvent_ss eventPsReportingResourceCapacityUpdateMessageFailed
	{
		get
		{
			if (_eventPsReportingResourceCapacityUpdateMessageFailed == null)
			{
				_eventPsReportingResourceCapacityUpdateMessageFailed = new ULSEvent_ss(186741020u);
			}
			return _eventPsReportingResourceCapacityUpdateMessageFailed;
		}
	}

	public static ULSEvent_ssss eventPsReportingResourceChangeMessageFailed
	{
		get
		{
			if (_eventPsReportingResourceChangeMessageFailed == null)
			{
				_eventPsReportingResourceChangeMessageFailed = new ULSEvent_ssss(186741021u);
			}
			return _eventPsReportingResourceChangeMessageFailed;
		}
	}

	public static ULSEvent_ss eventPsReportingSyncGlobalDataMessageFailed
	{
		get
		{
			if (_eventPsReportingSyncGlobalDataMessageFailed == null)
			{
				_eventPsReportingSyncGlobalDataMessageFailed = new ULSEvent_ss(186741022u);
			}
			return _eventPsReportingSyncGlobalDataMessageFailed;
		}
	}

	public static ULSEvent_sss eventPsReportingTimesheetAdjustMessageFailed
	{
		get
		{
			if (_eventPsReportingTimesheetAdjustMessageFailed == null)
			{
				_eventPsReportingTimesheetAdjustMessageFailed = new ULSEvent_sss(186741023u);
			}
			return _eventPsReportingTimesheetAdjustMessageFailed;
		}
	}

	public static ULSEvent_sss eventPsReportingTimesheetClassCreateMessageFailed
	{
		get
		{
			if (_eventPsReportingTimesheetClassCreateMessageFailed == null)
			{
				_eventPsReportingTimesheetClassCreateMessageFailed = new ULSEvent_sss(186741024u);
			}
			return _eventPsReportingTimesheetClassCreateMessageFailed;
		}
	}

	public static ULSEvent_ssss eventPsReportingTimesheetDeleteMessageFailed
	{
		get
		{
			if (_eventPsReportingTimesheetDeleteMessageFailed == null)
			{
				_eventPsReportingTimesheetDeleteMessageFailed = new ULSEvent_ssss(186741025u);
			}
			return _eventPsReportingTimesheetDeleteMessageFailed;
		}
	}

	public static ULSEvent_sss eventPsReportingTimesheetPeriodDeleteMessageFailed
	{
		get
		{
			if (_eventPsReportingTimesheetPeriodDeleteMessageFailed == null)
			{
				_eventPsReportingTimesheetPeriodDeleteMessageFailed = new ULSEvent_sss(186741026u);
			}
			return _eventPsReportingTimesheetPeriodDeleteMessageFailed;
		}
	}

	public static ULSEvent_sss eventPsReportingTimesheetPeriodMessageFailed
	{
		get
		{
			if (_eventPsReportingTimesheetPeriodMessageFailed == null)
			{
				_eventPsReportingTimesheetPeriodMessageFailed = new ULSEvent_sss(186741027u);
			}
			return _eventPsReportingTimesheetPeriodMessageFailed;
		}
	}

	public static ULSEvent_ssss eventPsReportingTimesheetSaveMessageFailed
	{
		get
		{
			if (_eventPsReportingTimesheetSaveMessageFailed == null)
			{
				_eventPsReportingTimesheetSaveMessageFailed = new ULSEvent_ssss(186741028u);
			}
			return _eventPsReportingTimesheetSaveMessageFailed;
		}
	}

	public static ULSEvent_ssss eventPsReportingTimesheetStatusChangeMessageFailed
	{
		get
		{
			if (_eventPsReportingTimesheetStatusChangeMessageFailed == null)
			{
				_eventPsReportingTimesheetStatusChangeMessageFailed = new ULSEvent_ssss(186741029u);
			}
			return _eventPsReportingTimesheetStatusChangeMessageFailed;
		}
	}

	public static ULSEvent_ss eventPsReportingWssSyncHRefFailed
	{
		get
		{
			if (_eventPsReportingWssSyncHRefFailed == null)
			{
				_eventPsReportingWssSyncHRefFailed = new ULSEvent_ss(186741030u);
			}
			return _eventPsReportingWssSyncHRefFailed;
		}
	}

	public static ULSEvent_ssss eventPsReportingWssSyncListFailed
	{
		get
		{
			if (_eventPsReportingWssSyncListFailed == null)
			{
				_eventPsReportingWssSyncListFailed = new ULSEvent_ssss(186741031u);
			}
			return _eventPsReportingWssSyncListFailed;
		}
	}

	public static ULSEvent_ssss eventPsReportingWSSSyncMessageFailed
	{
		get
		{
			if (_eventPsReportingWSSSyncMessageFailed == null)
			{
				_eventPsReportingWSSSyncMessageFailed = new ULSEvent_ssss(186741032u);
			}
			return _eventPsReportingWSSSyncMessageFailed;
		}
	}

	public static ULSEvent_sss eventPsReportingWssTransferLinksFailed
	{
		get
		{
			if (_eventPsReportingWssTransferLinksFailed == null)
			{
				_eventPsReportingWssTransferLinksFailed = new ULSEvent_sss(186741033u);
			}
			return _eventPsReportingWssTransferLinksFailed;
		}
	}

	public static ULSEvent_ssssss eventPsResourcePlanPublishFailure
	{
		get
		{
			if (_eventPsResourcePlanPublishFailure == null)
			{
				_eventPsResourcePlanPublishFailure = new ULSEvent_ssssss(186741034u);
			}
			return _eventPsResourcePlanPublishFailure;
		}
	}

	public static ULSEvent_ss eventPsResourcePlanResourceAlreadyExists
	{
		get
		{
			if (_eventPsResourcePlanResourceAlreadyExists == null)
			{
				_eventPsResourcePlanResourceAlreadyExists = new ULSEvent_ss(186741035u);
			}
			return _eventPsResourcePlanResourceAlreadyExists;
		}
	}

	public static ULSEvent_s eventPsRestoreCategoriesFailed
	{
		get
		{
			if (_eventPsRestoreCategoriesFailed == null)
			{
				_eventPsRestoreCategoriesFailed = new ULSEvent_s(186741036u);
			}
			return _eventPsRestoreCategoriesFailed;
		}
	}

	public static ULSEvent_ssssss eventPsRestoreCategoriesFailure
	{
		get
		{
			if (_eventPsRestoreCategoriesFailure == null)
			{
				_eventPsRestoreCategoriesFailure = new ULSEvent_ssssss(186741037u);
			}
			return _eventPsRestoreCategoriesFailure;
		}
	}

	public static ULSEvent_s eventPsRestoreCustomFieldsFailed
	{
		get
		{
			if (_eventPsRestoreCustomFieldsFailed == null)
			{
				_eventPsRestoreCustomFieldsFailed = new ULSEvent_s(186741038u);
			}
			return _eventPsRestoreCustomFieldsFailed;
		}
	}

	public static ULSEvent_ssssss eventPsRestoreCustomFieldsFailure
	{
		get
		{
			if (_eventPsRestoreCustomFieldsFailure == null)
			{
				_eventPsRestoreCustomFieldsFailure = new ULSEvent_ssssss(186741039u);
			}
			return _eventPsRestoreCustomFieldsFailure;
		}
	}

	public static ULSEvent_s eventPsRestoreGlobalProjectFailed
	{
		get
		{
			if (_eventPsRestoreGlobalProjectFailed == null)
			{
				_eventPsRestoreGlobalProjectFailed = new ULSEvent_s(186741040u);
			}
			return _eventPsRestoreGlobalProjectFailed;
		}
	}

	public static ULSEvent_ssssss eventPsRestoreGlobalProjectFailure
	{
		get
		{
			if (_eventPsRestoreGlobalProjectFailure == null)
			{
				_eventPsRestoreGlobalProjectFailure = new ULSEvent_ssssss(186741041u);
			}
			return _eventPsRestoreGlobalProjectFailure;
		}
	}

	public static ULSEvent_s eventPsRestoreProjectFailed
	{
		get
		{
			if (_eventPsRestoreProjectFailed == null)
			{
				_eventPsRestoreProjectFailed = new ULSEvent_s(186741042u);
			}
			return _eventPsRestoreProjectFailed;
		}
	}

	public static ULSEvent_ssssss eventPsRestoreProjectFailure
	{
		get
		{
			if (_eventPsRestoreProjectFailure == null)
			{
				_eventPsRestoreProjectFailure = new ULSEvent_ssssss(186741043u);
			}
			return _eventPsRestoreProjectFailure;
		}
	}

	public static ULSEvent_s eventPsRestoreResourcesFailed
	{
		get
		{
			if (_eventPsRestoreResourcesFailed == null)
			{
				_eventPsRestoreResourcesFailed = new ULSEvent_s(186741044u);
			}
			return _eventPsRestoreResourcesFailed;
		}
	}

	public static ULSEvent_ssssss eventPsRestoreResourcesFailure
	{
		get
		{
			if (_eventPsRestoreResourcesFailure == null)
			{
				_eventPsRestoreResourcesFailure = new ULSEvent_ssssss(186741045u);
			}
			return _eventPsRestoreResourcesFailure;
		}
	}

	public static ULSEvent_s eventPsRestoreSystemSettingsFailed
	{
		get
		{
			if (_eventPsRestoreSystemSettingsFailed == null)
			{
				_eventPsRestoreSystemSettingsFailed = new ULSEvent_s(186741046u);
			}
			return _eventPsRestoreSystemSettingsFailed;
		}
	}

	public static ULSEvent_ssssss eventPsRestoreSystemSettingsFailure
	{
		get
		{
			if (_eventPsRestoreSystemSettingsFailure == null)
			{
				_eventPsRestoreSystemSettingsFailure = new ULSEvent_ssssss(186741047u);
			}
			return _eventPsRestoreSystemSettingsFailure;
		}
	}

	public static ULSEvent_s eventPsRestoreViewsFailed
	{
		get
		{
			if (_eventPsRestoreViewsFailed == null)
			{
				_eventPsRestoreViewsFailed = new ULSEvent_s(186741048u);
			}
			return _eventPsRestoreViewsFailed;
		}
	}

	public static ULSEvent_ssssss eventPsRestoreViewsFailure
	{
		get
		{
			if (_eventPsRestoreViewsFailure == null)
			{
				_eventPsRestoreViewsFailure = new ULSEvent_ssssss(186741049u);
			}
			return _eventPsRestoreViewsFailure;
		}
	}

	public static ULSEvent_s eventPsServerEventHandlerDuplicateEntry
	{
		get
		{
			if (_eventPsServerEventHandlerDuplicateEntry == null)
			{
				_eventPsServerEventHandlerDuplicateEntry = new ULSEvent_s(186741050u);
			}
			return _eventPsServerEventHandlerDuplicateEntry;
		}
	}

	public static ULSEvent_s eventPsServerEventHandlerDuplicateName
	{
		get
		{
			if (_eventPsServerEventHandlerDuplicateName == null)
			{
				_eventPsServerEventHandlerDuplicateName = new ULSEvent_s(186741051u);
			}
			return _eventPsServerEventHandlerDuplicateName;
		}
	}

	public static ULSEvent_s eventPsServerEventHandlerMalformedAssemblyName
	{
		get
		{
			if (_eventPsServerEventHandlerMalformedAssemblyName == null)
			{
				_eventPsServerEventHandlerMalformedAssemblyName = new ULSEvent_s(186741052u);
			}
			return _eventPsServerEventHandlerMalformedAssemblyName;
		}
	}

	public static ULSEvent_s eventPsServerEventHandlerNotFound
	{
		get
		{
			if (_eventPsServerEventHandlerNotFound == null)
			{
				_eventPsServerEventHandlerNotFound = new ULSEvent_s(186741053u);
			}
			return _eventPsServerEventHandlerNotFound;
		}
	}

	public static ULSEvent_s eventPsServerEventHandlerNotSigned
	{
		get
		{
			if (_eventPsServerEventHandlerNotSigned == null)
			{
				_eventPsServerEventHandlerNotSigned = new ULSEvent_s(186741054u);
			}
			return _eventPsServerEventHandlerNotSigned;
		}
	}

	public static ULSEvent_s eventPsServerEventHandlerOrderInvalid
	{
		get
		{
			if (_eventPsServerEventHandlerOrderInvalid == null)
			{
				_eventPsServerEventHandlerOrderInvalid = new ULSEvent_s(186741055u);
			}
			return _eventPsServerEventHandlerOrderInvalid;
		}
	}

	public static ULSEvent_s eventPsServerEventServiceNotFound
	{
		get
		{
			if (_eventPsServerEventServiceNotFound == null)
			{
				_eventPsServerEventServiceNotFound = new ULSEvent_s(186741056u);
			}
			return _eventPsServerEventServiceNotFound;
		}
	}

	public static ULSEvent_s eventPsStatusingApplyUpdatesFailed
	{
		get
		{
			if (_eventPsStatusingApplyUpdatesFailed == null)
			{
				_eventPsStatusingApplyUpdatesFailed = new ULSEvent_s(186741057u);
			}
			return _eventPsStatusingApplyUpdatesFailed;
		}
	}

	public static ULSEvent_sssss eventPsStatusingApplyUpdatesFailure
	{
		get
		{
			if (_eventPsStatusingApplyUpdatesFailure == null)
			{
				_eventPsStatusingApplyUpdatesFailure = new ULSEvent_sssss(186741058u);
			}
			return _eventPsStatusingApplyUpdatesFailure;
		}
	}

	public static ULSEvent_ssss eventPsStatusingInvalidChangelist
	{
		get
		{
			if (_eventPsStatusingInvalidChangelist == null)
			{
				_eventPsStatusingInvalidChangelist = new ULSEvent_ssss(186741059u);
			}
			return _eventPsStatusingInvalidChangelist;
		}
	}

	public static ULSEvent_ss eventPsStatusingInvalidData
	{
		get
		{
			if (_eventPsStatusingInvalidData == null)
			{
				_eventPsStatusingInvalidData = new ULSEvent_ss(186741060u);
			}
			return _eventPsStatusingInvalidData;
		}
	}

	public static ULSEvent_s eventPsStatusingInvalidInterval
	{
		get
		{
			if (_eventPsStatusingInvalidInterval == null)
			{
				_eventPsStatusingInvalidInterval = new ULSEvent_s(186741061u);
			}
			return _eventPsStatusingInvalidInterval;
		}
	}

	public static ULSEvent_s eventPsStatusingInvalidNameAttribute
	{
		get
		{
			if (_eventPsStatusingInvalidNameAttribute == null)
			{
				_eventPsStatusingInvalidNameAttribute = new ULSEvent_s(186741062u);
			}
			return _eventPsStatusingInvalidNameAttribute;
		}
	}

	public static ULSEvent_s eventPsStatusingInvalidTransaction
	{
		get
		{
			if (_eventPsStatusingInvalidTransaction == null)
			{
				_eventPsStatusingInvalidTransaction = new ULSEvent_s(186741063u);
			}
			return _eventPsStatusingInvalidTransaction;
		}
	}

	public static ULSEvent_s eventPsStatusingInvalidWorkData
	{
		get
		{
			if (_eventPsStatusingInvalidWorkData == null)
			{
				_eventPsStatusingInvalidWorkData = new ULSEvent_s(186741064u);
			}
			return _eventPsStatusingInvalidWorkData;
		}
	}

	public static ULSEvent_s eventPsStatusingMissingNameAttribute
	{
		get
		{
			if (_eventPsStatusingMissingNameAttribute == null)
			{
				_eventPsStatusingMissingNameAttribute = new ULSEvent_s(186741065u);
			}
			return _eventPsStatusingMissingNameAttribute;
		}
	}

	public static ULSEvent_s eventPsStatusingTooManyResults
	{
		get
		{
			if (_eventPsStatusingTooManyResults == null)
			{
				_eventPsStatusingTooManyResults = new ULSEvent_s(186741066u);
			}
			return _eventPsStatusingTooManyResults;
		}
	}

	public static ULSEvent_ss eventPsStatusReportsInvalidFormInput
	{
		get
		{
			if (_eventPsStatusReportsInvalidFormInput == null)
			{
				_eventPsStatusReportsInvalidFormInput = new ULSEvent_ss(186741067u);
			}
			return _eventPsStatusReportsInvalidFormInput;
		}
	}

	public static ULSEvent_ss eventPsTimesheetIncorrectPeriod
	{
		get
		{
			if (_eventPsTimesheetIncorrectPeriod == null)
			{
				_eventPsTimesheetIncorrectPeriod = new ULSEvent_ss(186741068u);
			}
			return _eventPsTimesheetIncorrectPeriod;
		}
	}

	public static ULSEvent_s eventPsWSSCannotCreateWebWithBlankName
	{
		get
		{
			if (_eventPsWSSCannotCreateWebWithBlankName == null)
			{
				_eventPsWSSCannotCreateWebWithBlankName = new ULSEvent_s(186741069u);
			}
			return _eventPsWSSCannotCreateWebWithBlankName;
		}
	}

	public static ULSEvent_sss eventPsWSSCannotDeleteSiteCollection
	{
		get
		{
			if (_eventPsWSSCannotDeleteSiteCollection == null)
			{
				_eventPsWSSCannotDeleteSiteCollection = new ULSEvent_sss(186741070u);
			}
			return _eventPsWSSCannotDeleteSiteCollection;
		}
	}

	public static ULSEvent_ss eventPsWSSCreateSiteFailure
	{
		get
		{
			if (_eventPsWSSCreateSiteFailure == null)
			{
				_eventPsWSSCreateSiteFailure = new ULSEvent_ss(186741071u);
			}
			return _eventPsWSSCreateSiteFailure;
		}
	}

	public static ULSEvent_sss eventPsWSSInvalidProjectUID
	{
		get
		{
			if (_eventPsWSSInvalidProjectUID == null)
			{
				_eventPsWSSInvalidProjectUID = new ULSEvent_sss(186741072u);
			}
			return _eventPsWSSInvalidProjectUID;
		}
	}

	public static ULSEvent_ss eventPsWSSInvalidWssServerUid
	{
		get
		{
			if (_eventPsWSSInvalidWssServerUid == null)
			{
				_eventPsWSSInvalidWssServerUid = new ULSEvent_ss(186741073u);
			}
			return _eventPsWSSInvalidWssServerUid;
		}
	}

	public static ULSEvent_s eventPsWSSOLPCreateLinkFailure
	{
		get
		{
			if (_eventPsWSSOLPCreateLinkFailure == null)
			{
				_eventPsWSSOLPCreateLinkFailure = new ULSEvent_s(186741074u);
			}
			return _eventPsWSSOLPCreateLinkFailure;
		}
	}

	public static ULSEvent_ss eventPsWSSOLPDeleteWebObjectLinkError
	{
		get
		{
			if (_eventPsWSSOLPDeleteWebObjectLinkError == null)
			{
				_eventPsWSSOLPDeleteWebObjectLinkError = new ULSEvent_ss(186741075u);
			}
			return _eventPsWSSOLPDeleteWebObjectLinkError;
		}
	}

	public static ULSEvent_s eventPsWSSProjectAlreadyHasSpWeb
	{
		get
		{
			if (_eventPsWSSProjectAlreadyHasSpWeb == null)
			{
				_eventPsWSSProjectAlreadyHasSpWeb = new ULSEvent_s(186741076u);
			}
			return _eventPsWSSProjectAlreadyHasSpWeb;
		}
	}

	public static ULSEvent_s eventPsWSSSpWebAlreadyLinkedToProject
	{
		get
		{
			if (_eventPsWSSSpWebAlreadyLinkedToProject == null)
			{
				_eventPsWSSSpWebAlreadyLinkedToProject = new ULSEvent_s(186741077u);
			}
			return _eventPsWSSSpWebAlreadyLinkedToProject;
		}
	}

	public static ULSEvent_s eventPsWSSSyncReportingDataFailed
	{
		get
		{
			if (_eventPsWSSSyncReportingDataFailed == null)
			{
				_eventPsWSSSyncReportingDataFailed = new ULSEvent_s(186741078u);
			}
			return _eventPsWSSSyncReportingDataFailed;
		}
	}

	public static ULSEvent_ss eventPsWSSSyncUsersFailed
	{
		get
		{
			if (_eventPsWSSSyncUsersFailed == null)
			{
				_eventPsWSSSyncUsersFailed = new ULSEvent_ss(186741079u);
			}
			return _eventPsWSSSyncUsersFailed;
		}
	}

	public static ULSEvent_ss eventPsWSSURIInvalidFormat
	{
		get
		{
			if (_eventPsWSSURIInvalidFormat == null)
			{
				_eventPsWSSURIInvalidFormat = new ULSEvent_ss(186741080u);
			}
			return _eventPsWSSURIInvalidFormat;
		}
	}

	public static ULSEvent_ss eventPsWSSWebAlreadyExists
	{
		get
		{
			if (_eventPsWSSWebAlreadyExists == null)
			{
				_eventPsWSSWebAlreadyExists = new ULSEvent_ss(186741081u);
			}
			return _eventPsWSSWebAlreadyExists;
		}
	}

	public static ULSEvent_s eventPsWSSWebCannotStartOrEndOnPeriod
	{
		get
		{
			if (_eventPsWSSWebCannotStartOrEndOnPeriod == null)
			{
				_eventPsWSSWebCannotStartOrEndOnPeriod = new ULSEvent_s(186741082u);
			}
			return _eventPsWSSWebCannotStartOrEndOnPeriod;
		}
	}

	public static ULSEvent_ss eventPsWSSWebDoesNotExist
	{
		get
		{
			if (_eventPsWSSWebDoesNotExist == null)
			{
				_eventPsWSSWebDoesNotExist = new ULSEvent_ss(186741083u);
			}
			return _eventPsWSSWebDoesNotExist;
		}
	}

	public static ULSEvent_ss eventPsWSSWebHierarchyDoesNotExist
	{
		get
		{
			if (_eventPsWSSWebHierarchyDoesNotExist == null)
			{
				_eventPsWSSWebHierarchyDoesNotExist = new ULSEvent_ss(186741084u);
			}
			return _eventPsWSSWebHierarchyDoesNotExist;
		}
	}

	public static ULSEvent_ss eventPsWSSWebIsNotProjectWorkspace
	{
		get
		{
			if (_eventPsWSSWebIsNotProjectWorkspace == null)
			{
				_eventPsWSSWebIsNotProjectWorkspace = new ULSEvent_ss(186741085u);
			}
			return _eventPsWSSWebIsNotProjectWorkspace;
		}
	}

	public static ULSEvent_ss eventPsWSSWorkspaceNameContainsIllegalChars
	{
		get
		{
			if (_eventPsWSSWorkspaceNameContainsIllegalChars == null)
			{
				_eventPsWSSWorkspaceNameContainsIllegalChars = new ULSEvent_ss(186741086u);
			}
			return _eventPsWSSWorkspaceNameContainsIllegalChars;
		}
	}

	public static ULSEvent_ss eventPsWSSWorkspaceUrlPathTooLong
	{
		get
		{
			if (_eventPsWSSWorkspaceUrlPathTooLong == null)
			{
				_eventPsWSSWorkspaceUrlPathTooLong = new ULSEvent_ss(186741087u);
			}
			return _eventPsWSSWorkspaceUrlPathTooLong;
		}
	}

	public static ULSEvent_ss eventPsWSSWrongWebTemplate
	{
		get
		{
			if (_eventPsWSSWrongWebTemplate == null)
			{
				_eventPsWSSWrongWebTemplate = new ULSEvent_ss(186741088u);
			}
			return _eventPsWSSWrongWebTemplate;
		}
	}

	public static ULSEvent_sss eventPsWSSWrongWebTemplateLCID
	{
		get
		{
			if (_eventPsWSSWrongWebTemplateLCID == null)
			{
				_eventPsWSSWrongWebTemplateLCID = new ULSEvent_sss(186741089u);
			}
			return _eventPsWSSWrongWebTemplateLCID;
		}
	}

	public static ULSEvent_ss eventULS7882
	{
		get
		{
			if (_eventULS7882 == null)
			{
				_eventULS7882 = new ULSEvent_ss(186741090u);
			}
			return _eventULS7882;
		}
	}

	public static ULSEvent_s eventULS7903
	{
		get
		{
			if (_eventULS7903 == null)
			{
				_eventULS7903 = new ULSEvent_s(186741091u);
			}
			return _eventULS7903;
		}
	}

	public static ULSEvent_s eventULS7907
	{
		get
		{
			if (_eventULS7907 == null)
			{
				_eventULS7907 = new ULSEvent_s(186741092u);
			}
			return _eventULS7907;
		}
	}

	public static ULSEvent_s eventULS7908
	{
		get
		{
			if (_eventULS7908 == null)
			{
				_eventULS7908 = new ULSEvent_s(186741093u);
			}
			return _eventULS7908;
		}
	}

	public static ULSEvent_s eventULS7909
	{
		get
		{
			if (_eventULS7909 == null)
			{
				_eventULS7909 = new ULSEvent_s(186741094u);
			}
			return _eventULS7909;
		}
	}

	public static ULSEvent_s eventULS7910
	{
		get
		{
			if (_eventULS7910 == null)
			{
				_eventULS7910 = new ULSEvent_s(186741095u);
			}
			return _eventULS7910;
		}
	}

	public static ULSEvent_s eventULS7911
	{
		get
		{
			if (_eventULS7911 == null)
			{
				_eventULS7911 = new ULSEvent_s(186741096u);
			}
			return _eventULS7911;
		}
	}

	public static ULSEvent_sss eventULS7914
	{
		get
		{
			if (_eventULS7914 == null)
			{
				_eventULS7914 = new ULSEvent_sss(186741097u);
			}
			return _eventULS7914;
		}
	}

	public static ULSEvent_ss eventPsWSSSPWebHasChildren
	{
		get
		{
			if (_eventPsWSSSPWebHasChildren == null)
			{
				_eventPsWSSSPWebHasChildren = new ULSEvent_ss(186741098u);
			}
			return _eventPsWSSSPWebHasChildren;
		}
	}

	public static ULSEvent_sssss eventULS7941
	{
		get
		{
			if (_eventULS7941 == null)
			{
				_eventULS7941 = new ULSEvent_sssss(186741099u);
			}
			return _eventULS7941;
		}
	}

	public static ULSEvent_s eventULS7952
	{
		get
		{
			if (_eventULS7952 == null)
			{
				_eventULS7952 = new ULSEvent_s(186741100u);
			}
			return _eventULS7952;
		}
	}

	public static ULSEvent_ eventULS7953
	{
		get
		{
			if (_eventULS7953 == null)
			{
				_eventULS7953 = new ULSEvent_(186741101u);
			}
			return _eventULS7953;
		}
	}

	public static ULSEvent_ eventULS7954
	{
		get
		{
			if (_eventULS7954 == null)
			{
				_eventULS7954 = new ULSEvent_(186741102u);
			}
			return _eventULS7954;
		}
	}

	public static ULSEvent_ eventULS7956
	{
		get
		{
			if (_eventULS7956 == null)
			{
				_eventULS7956 = new ULSEvent_(186741103u);
			}
			return _eventULS7956;
		}
	}

	public static ULSEvent_ eventULS7957
	{
		get
		{
			if (_eventULS7957 == null)
			{
				_eventULS7957 = new ULSEvent_(186741104u);
			}
			return _eventULS7957;
		}
	}

	public static ULSEvent_ eventULS7958
	{
		get
		{
			if (_eventULS7958 == null)
			{
				_eventULS7958 = new ULSEvent_(186741105u);
			}
			return _eventULS7958;
		}
	}

	public static ULSEvent_ eventULS7960
	{
		get
		{
			if (_eventULS7960 == null)
			{
				_eventULS7960 = new ULSEvent_(186741106u);
			}
			return _eventULS7960;
		}
	}

	public static ULSEvent_ eventULS7961
	{
		get
		{
			if (_eventULS7961 == null)
			{
				_eventULS7961 = new ULSEvent_(186741107u);
			}
			return _eventULS7961;
		}
	}

	public static ULSEvent_s eventULS8016
	{
		get
		{
			if (_eventULS8016 == null)
			{
				_eventULS8016 = new ULSEvent_s(186741108u);
			}
			return _eventULS8016;
		}
	}

	public static ULSEvent_ eventULS8017
	{
		get
		{
			if (_eventULS8017 == null)
			{
				_eventULS8017 = new ULSEvent_(186741109u);
			}
			return _eventULS8017;
		}
	}

	public static ULSEvent_ss eventPsGeneralExchangeSyncError
	{
		get
		{
			if (_eventPsGeneralExchangeSyncError == null)
			{
				_eventPsGeneralExchangeSyncError = new ULSEvent_ss(186741110u);
			}
			return _eventPsGeneralExchangeSyncError;
		}
	}

	public static ULSEvent_ss eventPsWorkflowNoWorkflowsDefined
	{
		get
		{
			if (_eventPsWorkflowNoWorkflowsDefined == null)
			{
				_eventPsWorkflowNoWorkflowsDefined = new ULSEvent_ss(186741111u);
			}
			return _eventPsWorkflowNoWorkflowsDefined;
		}
	}

	public static ULSEvent_ eventPsEURProvisioningReportCenterStarted
	{
		get
		{
			if (_eventPsEURProvisioningReportCenterStarted == null)
			{
				_eventPsEURProvisioningReportCenterStarted = new ULSEvent_(186741112u);
			}
			return _eventPsEURProvisioningReportCenterStarted;
		}
	}

	public static ULSEvent_ eventPsEURProvisioningReportCenterDoneOk
	{
		get
		{
			if (_eventPsEURProvisioningReportCenterDoneOk == null)
			{
				_eventPsEURProvisioningReportCenterDoneOk = new ULSEvent_(186741113u);
			}
			return _eventPsEURProvisioningReportCenterDoneOk;
		}
	}

	public static ULSEvent_ eventPsEURUpdatingReportCenterStarted
	{
		get
		{
			if (_eventPsEURUpdatingReportCenterStarted == null)
			{
				_eventPsEURUpdatingReportCenterStarted = new ULSEvent_(186741114u);
			}
			return _eventPsEURUpdatingReportCenterStarted;
		}
	}

	public static ULSEvent_ eventPsEURUpdatingReportCenterDoneOk
	{
		get
		{
			if (_eventPsEURUpdatingReportCenterDoneOk == null)
			{
				_eventPsEURUpdatingReportCenterDoneOk = new ULSEvent_(186741115u);
			}
			return _eventPsEURUpdatingReportCenterDoneOk;
		}
	}

	public static ULSEvent_ eventPsEURUpgradingReportCenterStarted
	{
		get
		{
			if (_eventPsEURUpgradingReportCenterStarted == null)
			{
				_eventPsEURUpgradingReportCenterStarted = new ULSEvent_(186741116u);
			}
			return _eventPsEURUpgradingReportCenterStarted;
		}
	}

	public static ULSEvent_ eventPsEURUpgradingReportCenterDoneOk
	{
		get
		{
			if (_eventPsEURUpgradingReportCenterDoneOk == null)
			{
				_eventPsEURUpgradingReportCenterDoneOk = new ULSEvent_(186741117u);
			}
			return _eventPsEURUpgradingReportCenterDoneOk;
		}
	}

	public static ULSEvent_s eventPsEURCreatingReportCenterWebFailed
	{
		get
		{
			if (_eventPsEURCreatingReportCenterWebFailed == null)
			{
				_eventPsEURCreatingReportCenterWebFailed = new ULSEvent_s(186741118u);
			}
			return _eventPsEURCreatingReportCenterWebFailed;
		}
	}

	public static ULSEvent_s eventPsEURReportCenterContentDeploymentFailed
	{
		get
		{
			if (_eventPsEURReportCenterContentDeploymentFailed == null)
			{
				_eventPsEURReportCenterContentDeploymentFailed = new ULSEvent_s(186741119u);
			}
			return _eventPsEURReportCenterContentDeploymentFailed;
		}
	}

	public static ULSEvent_s eventULS8028
	{
		get
		{
			if (_eventULS8028 == null)
			{
				_eventULS8028 = new ULSEvent_s(186741120u);
			}
			return _eventULS8028;
		}
	}

	public static ULSEvent_s eventULS8019
	{
		get
		{
			if (_eventULS8019 == null)
			{
				_eventULS8019 = new ULSEvent_s(186741121u);
			}
			return _eventULS8019;
		}
	}

	public static ULSEvent_s eventULS8020
	{
		get
		{
			if (_eventULS8020 == null)
			{
				_eventULS8020 = new ULSEvent_s(186741122u);
			}
			return _eventULS8020;
		}
	}

	public static ULSEvent_s eventULS8021
	{
		get
		{
			if (_eventULS8021 == null)
			{
				_eventULS8021 = new ULSEvent_s(186741123u);
			}
			return _eventULS8021;
		}
	}

	public static ULSEvent_ss eventULS8022
	{
		get
		{
			if (_eventULS8022 == null)
			{
				_eventULS8022 = new ULSEvent_ss(186741124u);
			}
			return _eventULS8022;
		}
	}

	public static ULSEvent_si eventPsAdminServerCompatibilityModeChanged
	{
		get
		{
			if (_eventPsAdminServerCompatibilityModeChanged == null)
			{
				_eventPsAdminServerCompatibilityModeChanged = new ULSEvent_si(186741125u);
			}
			return _eventPsAdminServerCompatibilityModeChanged;
		}
	}

	public static ULSEvent_ss eventPsAdminProjectProfessionalMinimumBuildNumbersChanged
	{
		get
		{
			if (_eventPsAdminProjectProfessionalMinimumBuildNumbersChanged == null)
			{
				_eventPsAdminProjectProfessionalMinimumBuildNumbersChanged = new ULSEvent_ss(186741126u);
			}
			return _eventPsAdminProjectProfessionalMinimumBuildNumbersChanged;
		}
	}

	public static ULSEvent_s eventPsEURLangPackInstallReportCenterStarted
	{
		get
		{
			if (_eventPsEURLangPackInstallReportCenterStarted == null)
			{
				_eventPsEURLangPackInstallReportCenterStarted = new ULSEvent_s(186741127u);
			}
			return _eventPsEURLangPackInstallReportCenterStarted;
		}
	}

	public static ULSEvent_s eventPsEURLangPackInstallReportCenterDoneOk
	{
		get
		{
			if (_eventPsEURLangPackInstallReportCenterDoneOk == null)
			{
				_eventPsEURLangPackInstallReportCenterDoneOk = new ULSEvent_s(186741128u);
			}
			return _eventPsEURLangPackInstallReportCenterDoneOk;
		}
	}

	public static ULSEvent_sss eventPsReportingWorkflowMetadataSyncMessageFailed
	{
		get
		{
			if (_eventPsReportingWorkflowMetadataSyncMessageFailed == null)
			{
				_eventPsReportingWorkflowMetadataSyncMessageFailed = new ULSEvent_sss(186741129u);
			}
			return _eventPsReportingWorkflowMetadataSyncMessageFailed;
		}
	}

	public static ULSEvent_sss eventPsReportingProjectWorkflowInformationSyncMessageFailed
	{
		get
		{
			if (_eventPsReportingProjectWorkflowInformationSyncMessageFailed == null)
			{
				_eventPsReportingProjectWorkflowInformationSyncMessageFailed = new ULSEvent_sss(186741130u);
			}
			return _eventPsReportingProjectWorkflowInformationSyncMessageFailed;
		}
	}

	public static ULSEvent_sss eventPsReportingEptSyncMessageFailed
	{
		get
		{
			if (_eventPsReportingEptSyncMessageFailed == null)
			{
				_eventPsReportingEptSyncMessageFailed = new ULSEvent_sss(186741131u);
			}
			return _eventPsReportingEptSyncMessageFailed;
		}
	}

	public static ULSEvent_sss eventPsReportingSummaryProjectPublishMessageFailed
	{
		get
		{
			if (_eventPsReportingSummaryProjectPublishMessageFailed == null)
			{
				_eventPsReportingSummaryProjectPublishMessageFailed = new ULSEvent_sss(186741132u);
			}
			return _eventPsReportingSummaryProjectPublishMessageFailed;
		}
	}

	public static ULSEvent_sss eventPsReportingSolutionCommitedDecisionChangedMessageFailed
	{
		get
		{
			if (_eventPsReportingSolutionCommitedDecisionChangedMessageFailed == null)
			{
				_eventPsReportingSolutionCommitedDecisionChangedMessageFailed = new ULSEvent_sss(186741133u);
			}
			return _eventPsReportingSolutionCommitedDecisionChangedMessageFailed;
		}
	}

	public static ULSEvent_ss eventProvReuseExistingSite
	{
		get
		{
			if (_eventProvReuseExistingSite == null)
			{
				_eventProvReuseExistingSite = new ULSEvent_ss(186741134u);
			}
			return _eventProvReuseExistingSite;
		}
	}

	public static ULSEvent_sss eventPsReportingDelayedUpgradeFailed
	{
		get
		{
			if (_eventPsReportingDelayedUpgradeFailed == null)
			{
				_eventPsReportingDelayedUpgradeFailed = new ULSEvent_sss(186741135u);
			}
			return _eventPsReportingDelayedUpgradeFailed;
		}
	}

	public static ULSEvent_ss eventProvUpgradeFailInUpdateSite
	{
		get
		{
			if (_eventProvUpgradeFailInUpdateSite == null)
			{
				_eventProvUpgradeFailInUpdateSite = new ULSEvent_ss(186741136u);
			}
			return _eventProvUpgradeFailInUpdateSite;
		}
	}

	public static ULSEvent_ssss eventProvGrantDatabaseAccessFail
	{
		get
		{
			if (_eventProvGrantDatabaseAccessFail == null)
			{
				_eventProvGrantDatabaseAccessFail = new ULSEvent_ssss(186741137u);
			}
			return _eventProvGrantDatabaseAccessFail;
		}
	}

	public static ULSEvent_sss eventProvGrantServiceAppAccessFail
	{
		get
		{
			if (_eventProvGrantServiceAppAccessFail == null)
			{
				_eventProvGrantServiceAppAccessFail = new ULSEvent_sss(186741138u);
			}
			return _eventProvGrantServiceAppAccessFail;
		}
	}

	public static ULSEvent_s eventEventConfigJobFailure
	{
		get
		{
			if (_eventEventConfigJobFailure == null)
			{
				_eventEventConfigJobFailure = new ULSEvent_s(186741139u);
			}
			return _eventEventConfigJobFailure;
		}
	}

	public static ULSEvent_ss eventProvInvalidPwaLang
	{
		get
		{
			if (_eventProvInvalidPwaLang == null)
			{
				_eventProvInvalidPwaLang = new ULSEvent_ss(186741140u);
			}
			return _eventProvInvalidPwaLang;
		}
	}

	public static ULSEvent_ eventPsWSSSyncInvalidEntityUids
	{
		get
		{
			if (_eventPsWSSSyncInvalidEntityUids == null)
			{
				_eventPsWSSSyncInvalidEntityUids = new ULSEvent_(186741141u);
			}
			return _eventPsWSSSyncInvalidEntityUids;
		}
	}

	public static ULSEvent_ eventPsWSSSyncInvalidSyncData
	{
		get
		{
			if (_eventPsWSSSyncInvalidSyncData == null)
			{
				_eventPsWSSSyncInvalidSyncData = new ULSEvent_(186741142u);
			}
			return _eventPsWSSSyncInvalidSyncData;
		}
	}

	public static ULSEvent_ eventPsWSSSyncSharePointListNotAccessibleError
	{
		get
		{
			if (_eventPsWSSSyncSharePointListNotAccessibleError == null)
			{
				_eventPsWSSSyncSharePointListNotAccessibleError = new ULSEvent_(186741143u);
			}
			return _eventPsWSSSyncSharePointListNotAccessibleError;
		}
	}

	public static ULSEvent_ss eventPsWSSWebIsNotUnderDefaultCollection
	{
		get
		{
			if (_eventPsWSSWebIsNotUnderDefaultCollection == null)
			{
				_eventPsWSSWebIsNotUnderDefaultCollection = new ULSEvent_ss(186741144u);
			}
			return _eventPsWSSWebIsNotUnderDefaultCollection;
		}
	}

	public static ULSEvent_sss eventPSSharedResourceProviderTimerServiceJobFailed_sss
	{
		get
		{
			if (_eventPSSharedResourceProviderTimerServiceJobFailed_sss == null)
			{
				_eventPSSharedResourceProviderTimerServiceJobFailed_sss = new ULSEvent_sss(186741145u);
			}
			return _eventPSSharedResourceProviderTimerServiceJobFailed_sss;
		}
	}

	public static ULSEvent_siss eventPSJobHandlerFailedWillRetry_sdss
	{
		get
		{
			if (_eventPSJobHandlerFailedWillRetry_sdss == null)
			{
				_eventPSJobHandlerFailedWillRetry_sdss = new ULSEvent_siss(186741146u);
			}
			return _eventPSJobHandlerFailedWillRetry_sdss;
		}
	}

	public static ULSEvent_sii eventPSJobHandlerFailedWontRetry_sdd
	{
		get
		{
			if (_eventPSJobHandlerFailedWontRetry_sdd == null)
			{
				_eventPSJobHandlerFailedWontRetry_sdd = new ULSEvent_sii(186741147u);
			}
			return _eventPSJobHandlerFailedWontRetry_sdd;
		}
	}

	public static ULSEvent_ss eventPSJobSchedulerFailed_ss
	{
		get
		{
			if (_eventPSJobSchedulerFailed_ss == null)
			{
				_eventPSJobSchedulerFailed_ss = new ULSEvent_ss(186741148u);
			}
			return _eventPSJobSchedulerFailed_ss;
		}
	}

	public static ULSEvent_ss eventOSrvGeneralSuppressedException_ss
	{
		get
		{
			if (_eventOSrvGeneralSuppressedException_ss == null)
			{
				_eventOSrvGeneralSuppressedException_ss = new ULSEvent_ss(186741149u);
			}
			return _eventOSrvGeneralSuppressedException_ss;
		}
	}

	public static ULSEvent_sss eventPsProvSetAdminError
	{
		get
		{
			if (_eventPsProvSetAdminError == null)
			{
				_eventPsProvSetAdminError = new ULSEvent_sss(186741150u);
			}
			return _eventPsProvSetAdminError;
		}
	}

	public static ULSEvent_ss eventPsWFEAppServersConnectivityError
	{
		get
		{
			if (_eventPsWFEAppServersConnectivityError == null)
			{
				_eventPsWFEAppServersConnectivityError = new ULSEvent_ss(186741151u);
			}
			return _eventPsWFEAppServersConnectivityError;
		}
	}

	public static ULSEvent_sssss eventProvGrantDatabaseLoginForUserFail
	{
		get
		{
			if (_eventProvGrantDatabaseLoginForUserFail == null)
			{
				_eventProvGrantDatabaseLoginForUserFail = new ULSEvent_sssss(186741152u);
			}
			return _eventProvGrantDatabaseLoginForUserFail;
		}
	}

	public static ULSEvent_sssss eventProvGrantDatabaseAccessForUserFail
	{
		get
		{
			if (_eventProvGrantDatabaseAccessForUserFail == null)
			{
				_eventProvGrantDatabaseAccessForUserFail = new ULSEvent_sssss(186741153u);
			}
			return _eventProvGrantDatabaseAccessForUserFail;
		}
	}

	public static ULSEvent_ss eventPcsManagerRequestFailedToOpenProject
	{
		get
		{
			if (_eventPcsManagerRequestFailedToOpenProject == null)
			{
				_eventPcsManagerRequestFailedToOpenProject = new ULSEvent_ss(186741154u);
			}
			return _eventPcsManagerRequestFailedToOpenProject;
		}
	}

	public static ULSEvent_ eventPcsManagerServersAreBusy
	{
		get
		{
			if (_eventPcsManagerServersAreBusy == null)
			{
				_eventPcsManagerServersAreBusy = new ULSEvent_(186741155u);
			}
			return _eventPcsManagerServersAreBusy;
		}
	}

	public static ULSEvent_s eventPcsManagerMaxWorkersHit
	{
		get
		{
			if (_eventPcsManagerMaxWorkersHit == null)
			{
				_eventPcsManagerMaxWorkersHit = new ULSEvent_s(186741156u);
			}
			return _eventPcsManagerMaxWorkersHit;
		}
	}

	public static ULSEvent_s eventPcsManagerWorkerOutOfMemory
	{
		get
		{
			if (_eventPcsManagerWorkerOutOfMemory == null)
			{
				_eventPcsManagerWorkerOutOfMemory = new ULSEvent_s(186741157u);
			}
			return _eventPcsManagerWorkerOutOfMemory;
		}
	}

	public static ULSEvent_s eventPcsManagerWorkerUnresponsive
	{
		get
		{
			if (_eventPcsManagerWorkerUnresponsive == null)
			{
				_eventPcsManagerWorkerUnresponsive = new ULSEvent_s(186741158u);
			}
			return _eventPcsManagerWorkerUnresponsive;
		}
	}

	public static ULSEvent_s eventPcsManagerWorkerTimeout
	{
		get
		{
			if (_eventPcsManagerWorkerTimeout == null)
			{
				_eventPcsManagerWorkerTimeout = new ULSEvent_s(186741159u);
			}
			return _eventPcsManagerWorkerTimeout;
		}
	}

	public static ULSEvent_s eventPcsManagerUserInactivity
	{
		get
		{
			if (_eventPcsManagerUserInactivity == null)
			{
				_eventPcsManagerUserInactivity = new ULSEvent_s(186741160u);
			}
			return _eventPcsManagerUserInactivity;
		}
	}

	public static ULSEvent_s eventPcsManagerCleanedCache
	{
		get
		{
			if (_eventPcsManagerCleanedCache == null)
			{
				_eventPcsManagerCleanedCache = new ULSEvent_s(186741161u);
			}
			return _eventPcsManagerCleanedCache;
		}
	}

	public static ULSEvent_ eventPcsManagerWorkerRecoveryFailed
	{
		get
		{
			if (_eventPcsManagerWorkerRecoveryFailed == null)
			{
				_eventPcsManagerWorkerRecoveryFailed = new ULSEvent_(186741162u);
			}
			return _eventPcsManagerWorkerRecoveryFailed;
		}
	}

	public static ULSEvent_s eventPcsManagerProjectCheckedOut
	{
		get
		{
			if (_eventPcsManagerProjectCheckedOut == null)
			{
				_eventPcsManagerProjectCheckedOut = new ULSEvent_s(186741163u);
			}
			return _eventPcsManagerProjectCheckedOut;
		}
	}

	public static ULSEvent_si eventPcsManagerLongCallThreshold
	{
		get
		{
			if (_eventPcsManagerLongCallThreshold == null)
			{
				_eventPcsManagerLongCallThreshold = new ULSEvent_si(186741164u);
			}
			return _eventPcsManagerLongCallThreshold;
		}
	}

	public static ULSEvent_si eventPcsManagerMinimumCallThreshold
	{
		get
		{
			if (_eventPcsManagerMinimumCallThreshold == null)
			{
				_eventPcsManagerMinimumCallThreshold = new ULSEvent_si(186741165u);
			}
			return _eventPcsManagerMinimumCallThreshold;
		}
	}

	public static ULSEvent_ss eventPsSqlServerFailoverDetected
	{
		get
		{
			if (_eventPsSqlServerFailoverDetected == null)
			{
				_eventPsSqlServerFailoverDetected = new ULSEvent_ss(186741166u);
			}
			return _eventPsSqlServerFailoverDetected;
		}
	}

	public static ULSEvent_ss eventPsSqlServerFailbackDetected
	{
		get
		{
			if (_eventPsSqlServerFailbackDetected == null)
			{
				_eventPsSqlServerFailbackDetected = new ULSEvent_ss(186741167u);
			}
			return _eventPsSqlServerFailbackDetected;
		}
	}

	public static ULSEvent_ssss eventPsGeneralNotLicensed
	{
		get
		{
			if (_eventPsGeneralNotLicensed == null)
			{
				_eventPsGeneralNotLicensed = new ULSEvent_ssss(186741168u);
			}
			return _eventPsGeneralNotLicensed;
		}
	}

	public static ULSEvent_s eventProvInvalidUIVersion
	{
		get
		{
			if (_eventProvInvalidUIVersion == null)
			{
				_eventProvInvalidUIVersion = new ULSEvent_s(186741169u);
			}
			return _eventProvInvalidUIVersion;
		}
	}

	public static ULSEvent_ss eventPsWFEAppServersMessageProcessingConnectivityError
	{
		get
		{
			if (_eventPsWFEAppServersMessageProcessingConnectivityError == null)
			{
				_eventPsWFEAppServersMessageProcessingConnectivityError = new ULSEvent_ss(186741170u);
			}
			return _eventPsWFEAppServersMessageProcessingConnectivityError;
		}
	}

	public static ULSEvent_sss eventProjectDatabasePreUpgradeError
	{
		get
		{
			if (_eventProjectDatabasePreUpgradeError == null)
			{
				_eventProjectDatabasePreUpgradeError = new ULSEvent_sss(186741171u);
			}
			return _eventProjectDatabasePreUpgradeError;
		}
	}

	public static ULSEvent_s eventPsReportingColumnPoolTableCapacityExceeded
	{
		get
		{
			if (_eventPsReportingColumnPoolTableCapacityExceeded == null)
			{
				_eventPsReportingColumnPoolTableCapacityExceeded = new ULSEvent_s(186741172u);
			}
			return _eventPsReportingColumnPoolTableCapacityExceeded;
		}
	}

	public static ULSEvent_sss eventPsServiceAppDomainCallbackError
	{
		get
		{
			if (_eventPsServiceAppDomainCallbackError == null)
			{
				_eventPsServiceAppDomainCallbackError = new ULSEvent_sss(186741173u);
			}
			return _eventPsServiceAppDomainCallbackError;
		}
	}

	public static ULSEvent_ss eventPsServiceAppDomainUnandledException
	{
		get
		{
			if (_eventPsServiceAppDomainUnandledException == null)
			{
				_eventPsServiceAppDomainUnandledException = new ULSEvent_ss(186741174u);
			}
			return _eventPsServiceAppDomainUnandledException;
		}
	}

	public static ULSEvent_sss eventPsServiceRunUberServiceException
	{
		get
		{
			if (_eventPsServiceRunUberServiceException == null)
			{
				_eventPsServiceRunUberServiceException = new ULSEvent_sss(186741175u);
			}
			return _eventPsServiceRunUberServiceException;
		}
	}

	public static ULSEvent_sss eventPsServiceGetExecServiceException
	{
		get
		{
			if (_eventPsServiceGetExecServiceException == null)
			{
				_eventPsServiceGetExecServiceException = new ULSEvent_sss(186741176u);
			}
			return _eventPsServiceGetExecServiceException;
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

	protected ULSEvent(uint value)
		: base(value)
	{
	}
}
