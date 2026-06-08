using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters;
using System.Runtime.Serialization.Formatters.Binary;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.BusinessLayer.ReportingLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class QueueBlobObject
{
	private object _queueBlob;

	private byte[] _queueBlobBytes;

	internal static Type[] ExpectedQueueMessageTypes = new Type[323]
	{
		typeof(int),
		typeof(int?),
		typeof(bool),
		typeof(string),
		typeof(Guid),
		typeof(Guid?),
		typeof(Guid[]),
		typeof(DateTime),
		typeof(System.Version),
		typeof(HashSet<string>),
		typeof(List<Guid>),
		typeof(byte[]),
		typeof(CultureInfo),
		typeof(CompareInfo),
		typeof(TextInfo),
		typeof(NumberFormatInfo),
		typeof(DateTimeFormatInfo),
		typeof(GregorianCalendar),
		typeof(EqualityComparer<string>).Assembly.GetType("System.Collections.Generic.GenericEqualityComparer`1[[System.String]]"),
		Type.GetType("System.OrdinalComparer"),
		typeof(UmAlQuraCalendar),
		typeof(ThaiBuddhistCalendar),
		Type.GetType("System.Globalization.GregorianCalendarHelper"),
		Type.GetType("System.Globalization.EraInfo"),
		typeof(SPDiagnosticsState),
		typeof(AdSyncERPMessage),
		typeof(AdSyncGroupMessage),
		typeof(AnalysisMessage),
		typeof(AnalysisDataSet),
		typeof(ArchiveResourceTablesMessage),
		typeof(RestoreResourceTablesMessage),
		typeof(ArchiveCustomFieldsTablesMessage),
		typeof(RestoreCustomFieldsTablesMessage),
		typeof(ArchiveCategoriesTablesMessage),
		typeof(RestoreCategoriesTablesMessage),
		typeof(ArchiveViewsTablesMessage),
		typeof(RestoreViewsTablesMessage),
		typeof(ArchiveGlobalProjectMessage),
		typeof(RestoreGlobalProjectMessage),
		typeof(ValidateGlobalProjectArchiveMessage),
		typeof(GetRevCounterValuesForRestoreEGlobalMessage),
		typeof(ValidateProjectRestoreMessage),
		typeof(CBSQueueMessage),
		typeof(CreateWssSiteMessage),
		typeof(DeleteWssSiteMessage),
		typeof(SpawnCreateWssSiteMessage),
		typeof(SpawnUpdateTaskListMessage),
		typeof(SpawnDeleteWssSiteMessage),
		typeof(UpdateProjectSitePathMessage),
		typeof(ExchangeSyncPublishingMessage),
		typeof(ExchangeUpdateReason),
		typeof(ExchangeCalendarOofSyncUpdate),
		typeof(ExchangeProfileDataSet),
		typeof(ExchangeDeleteCalExceptions),
		typeof(JobInfoData),
		typeof(JobTicket),
		typeof(UpgradeLWPToRealProjectMessage),
		typeof(CreateProposalProjectMessage),
		typeof(ProjectDataSet),
		typeof(ProjectProposalPublish),
		typeof(CreateProposalWssListItemMessage),
		typeof(QueueCleanupMessage),
		typeof(QueueCleanupMessage2),
		typeof(QueueConstants.QueueMsgType[]),
		typeof(QueueConstants.QueueMsgType?),
		typeof(QueueConstants.GroupState[]),
		typeof(NotificationData),
		typeof(ResourceSubmitsNewTaskNotificationData),
		typeof(ManagerRejectsNewTaskNotificationData),
		typeof(ManagerRejectsNewAssignmentNotificationData),
		typeof(ManagerRejectsUpdateToAssignmentNotificationData),
		typeof(TaskDelegationRequestNotificationData),
		typeof(ManagerRequestsTaskUpdateNotificationData),
		typeof(StatusReportRequestChangedNotificationData),
		typeof(ResourceSubmitsStatusReportNotificationData),
		typeof(ResourceSubmitsAdminTimeNotificationData),
		typeof(QueueJobFailedNotificationData2),
		typeof(CompositeNotification),
		typeof(OptimizerSolutionCreateMessage),
		typeof(OptimizerSolutionDeleteMessage),
		typeof(OptimizerSolutionDataSet),
		typeof(PlannerSolutionMessage),
		typeof(PlannerSolutionDataSet),
		typeof(ProjectCheckinApplyStatusUpdatesMessage),
		typeof(ProjectCheckinParamsMessage),
		typeof(ProjectCheckinAcquireProjectWriteLockMessage),
		typeof(ProjectCheckinReleaseProjectWriteLockMessage),
		typeof(ProjectCheckinMessage),
		typeof(ProjectCheckinFireCheckinPostEventMessage),
		typeof(ProjectCheckinCleanupProjectDataMessage),
		typeof(UpdateProjectImpactValuesMessage),
		typeof(ProjectImpactDataSet),
		typeof(ProjectImportTaskListMessage),
		typeof(SetAssignmentsSavedConflictFlagMessage),
		typeof(SetLastPublishedMessage),
		typeof(UpdatePublishStaleFlagMessage),
		typeof(SetPublishStatusMessage),
		typeof(MiscellaneousPublishMessage),
		typeof(SubwebFixupMessage),
		typeof(DeleteSRAMessage),
		typeof(RemoveIdeaListLinkMessage),
		typeof(DeleteEngagmentsMessage),
		typeof(UpdateSRAMessage),
		typeof(ConflictResolutionMessage),
		typeof(BuildTaskHierarchyMessage),
		typeof(VerifyWorkingProjectExistsMessage),
		typeof(VerifyPublishedProjectExistsMessage),
		typeof(CheckWssSiteExistsMessage),
		typeof(UpdateWSSCountersMessage),
		typeof(GetProjectTypeMessage),
		typeof(CheckProjectCurrencyPolicyMessage),
		typeof(ProjectPublishParamsMessage),
		typeof(ProjectPublishSummaryParamsMessage),
		typeof(GetPublishRevCounterProjectPublishSummaryMessage),
		typeof(GetPublishRevCounterProjectPublishMessage),
		typeof(GetPublishRevCounterResourcePlanMessage),
		typeof(ProjectDeleteParamsMessage),
		typeof(GetProjectNameMessage),
		typeof(GetWssSiteInfoMessage),
		typeof(ProjectDeleteStatusingMessage),
		typeof(ProjectDeleteOLPMessage),
		typeof(CleanupProjectOwnersMessage),
		typeof(CleanupSecurityProjectCategoryMessage),
		typeof(PublishProjectMessage),
		typeof(PublishProjectSummaryMessage),
		typeof(FullPublishDeleteMessage),
		typeof(FullPublishSummaryDeleteMessage),
		typeof(DeletePublishedProjectMessage),
		typeof(SpawnRDSMessage),
		typeof(SpawnRDSProjectDeleteMessage),
		typeof(SpawnPublishMessage),
		typeof(ArchiveProjectMessage),
		typeof(ArchiveRetentionDeleteMessage),
		typeof(ProjectArchiveParamsMessage),
		typeof(CheckIsValidVersionUIDMessage),
		typeof(DeleteArchivedProjectMessage),
		typeof(DeleteWorkingProjectMessage),
		typeof(UpdateArchiveDescriptionMessage),
		typeof(MakeArchivePermanentMessage),
		typeof(GetRevCountersForProjUIDMessage),
		typeof(ValidateVersionMessage),
		typeof(RestoreProjectMessage),
		typeof(RestoreProjectParamsMessage),
		typeof(AcquireWriteLockMessage),
		typeof(ReleaseWriteLockMessage),
		typeof(FailIfNotCheckedOutMessage),
		typeof(ProjectPrePublishEventMessage),
		typeof(ProjectPreSummaryPublishEventMessage),
		typeof(ProjectPostPublishEventMessage),
		typeof(ProjectPostSummaryPublishEventMessage),
		typeof(ProjectPreDeleteEventMessage),
		typeof(ProjectPostDeleteEventMessage),
		typeof(ProjectPublishSendNotificationMessage),
		typeof(CheckValidWssUrlMessage),
		typeof(AdjustTimeSheetForDeletedProjectMessage),
		typeof(FixupLinksFieldMessage),
		typeof(SynchronizeTaskListInManagedModeMessage),
		typeof(FixupOlpDataMessage),
		typeof(AddIdeaListLinkMessage),
		typeof(PSContextInfoQStorage),
		typeof(PreparePSPermissionSynchronizationMessage),
		typeof(PreparePSProjectPermissionSynchronizationMessage),
		typeof(PreparePSProjectPublishPermissionSynchronizationMessage),
		typeof(PSPermissionSynchronizePWASiteMessage),
		typeof(PSPermissionSynchronizeProjectSiteMessage),
		typeof(QLSPublishBlob),
		typeof(QLSProjectDeleteBlob),
		typeof(QLSArchiveBlob),
		typeof(QLSRestoreBlob),
		typeof(QLSArchiveRestoreBlob),
		typeof(QLSStatusApprovalBlob),
		typeof(QLSActiveCacheSaveBlob),
		typeof(QLSTimerMessageBlob),
		typeof(QLSProjectCheckinBlob),
		typeof(QueueBlobObject),
		typeof(CBSProjRendezvousMessage),
		typeof(TimerRzMessage),
		typeof(ReportingLookupTableChange),
		typeof(ReportingResourceChangeType),
		typeof(ReportingChangeType),
		typeof(ReportingProjectPublishType),
		typeof(ReportProjectPublishMessage),
		typeof(ReportProjectDeleteMessage),
		typeof(ReportLookupTableSyncMessage),
		typeof(ReportCustomFieldMetadataSyncMessage),
		typeof(ReportBaseCalendarSyncMessage),
		typeof(ReportResourceSyncMessage),
		typeof(ReportResourceCapacityRangeUpdateMessage),
		typeof(ReportTimesheetSaveMessage),
		typeof(ReportTimesheetDeleteMessage),
		typeof(ReportTimesheetAdjustMessage),
		typeof(ReportTimesheetStatusSyncMessage),
		typeof(ReportTimesheetPeriodSyncMessage),
		typeof(ReportTimesheetPeriodDeleteMessage),
		typeof(ReportTimesheetClassSyncMessage),
		typeof(ReportAttributeCubeSettingsSyncMessage),
		typeof(WSSSyncMessage),
		typeof(ReportFiscalPeriodSyncMessage),
		typeof(ReportEntityUserViewRefreshMessage),
		typeof(ReportSynchronizeGlobalDataWithRDB),
		typeof(MessageAreaType),
		typeof(WorkflowMetadataSyncAction),
		typeof(EnterpriseProjectTypeSyncAction),
		typeof(ReportingBaseMessage),
		typeof(ReportProjectPublishMessageEx),
		typeof(ReportSummaryProjectPublishMessageEx),
		typeof(ReportProjectDeleteMessageEx),
		typeof(ReportLookupTableSyncMessageEx),
		typeof(ReportCustomFieldMetadataSyncMessageEx),
		typeof(ReportBaseCalendarSyncMessageEx),
		typeof(ReportResourceSyncMessageEx),
		typeof(ReportResourceCapacityRangeUpdateMessageEx),
		typeof(ReportAttributeCubeSettingsSyncMessageEx),
		typeof(ReportAttributeCubeSettingsSyncMessageEx2),
		typeof(ReportOlapDatabaseSettingsSyncMessageEx2),
		typeof(ReportAttributeCubeDepartmentSyncMessageEx2),
		typeof(ReportFiscalPeriodSyncMessageEx),
		typeof(ReportEntityUserViewRefreshMessageEx),
		typeof(ReportTimesheetProjectAggregationMessage),
		typeof(ReportRdbBulkSyncMessage),
		typeof(ReportWorkflowMetadataSyncMessage),
		typeof(ReportEptSyncMessage),
		typeof(ReportWorkflowProjectDataSyncMessage),
		typeof(ReportCommitedSolutionDecisionSyncMessage),
		typeof(ReportTimesheetSaveMessageEx),
		typeof(ReportTimesheetDeleteMessageEx),
		typeof(ReportTimesheetAdjustMessageEx),
		typeof(ReportTimesheetStatusSyncMessageEx),
		typeof(ReportTimesheetPeriodSyncMessageEx),
		typeof(ReportTimesheetPeriodDeleteMessageEx),
		typeof(ReportTimesheetClassSyncMessageEx),
		typeof(WSSSyncMessageEx),
		typeof(RefreshErrorMode),
		typeof(ReportRefreshMessage),
		typeof(ResourcePlanPublishMessage),
		typeof(ResourcePlanSaveMessage),
		typeof(ResourcePlanDataSet),
		typeof(ResourcePlanCheckInMessage),
		typeof(ResourcePlanDeleteMessage),
		typeof(ResourcePlanPrePublishEventMessage),
		typeof(ResourcePlanPostPublishEventMessage),
		typeof(ResourcePlanMigrateMessage),
		typeof(RulesMessage),
		typeof(SaveProjectChunkMessage),
		typeof(SaveProjectFinalChunkMessage),
		typeof(ProjectCreateMessage),
		typeof(ProjectAddToMessage),
		typeof(ProjectAddToWithPCSMessage),
		typeof(ProjectAddToForTemplateMessage),
		typeof(ProjectUpdateMessage),
		typeof(ProjectUpdateWithPCSMessage),
		typeof(ProjectUpdate2Message),
		typeof(ProjectRenameMessage),
		typeof(ProjectUpdateTeamMessage),
		typeof(ProjectUpdateTeamWithPCSMessage),
		typeof(ProjectDeleteMessage),
		typeof(ProjectDeleteFromMessage),
		typeof(StagedMessageBase),
		typeof(StatusApprovalMessage),
		typeof(GuidArray),
		typeof(StatusApprovalCheckOutProjectMessage),
		typeof(StatusApprovalCheckInProjectMessage),
		typeof(StatusApprovalAcquireProjectWriteLockMessage),
		typeof(StatusApprovalReleaseProjectWriteLockMessage),
		typeof(StatusApprovalAutoPublishProjectMessage),
		typeof(TimerMessage),
		typeof(ApproveTimesheetLinesMessage),
		typeof(RejectTimesheetLinesMessage),
		typeof(RdsUpdateTimesheetSpawnerMessage),
		typeof(PendingNonWorkingTimeUpdate),
		typeof(QueueMessageInvalidFormatException),
		typeof(QueueMessageUnsupportedVersionException),
		typeof(QueueMessageUnsupportedDataTypeException),
		typeof(QueueMessageInvalidMessageTypeException),
		typeof(WPFailIfNotCheckedOutMessage),
		typeof(ProjectAcquireWriteLockMessage),
		typeof(ProjectUpdateWriteLockMessage),
		typeof(ProjectReleaseWriteLockMessage),
		typeof(FinishProjectSaveMessage),
		typeof(FinishProjectSaveMessage2),
		typeof(StartProjectSaveMessage),
		typeof(StartProjectSaveMessage2),
		typeof(FireProjectSavedEventMessage),
		typeof(FireProjectCreatedEventMessage),
		typeof(FireSWPSavedEventMessage),
		typeof(FixupAssignmentTrackingModeMessage),
		typeof(DeleteOldProjectCustomFieldsMessage),
		typeof(DeleteOldProjectLookupTablesMessage),
		typeof(DeleteOldProjectLookupTableStructuresMessage),
		typeof(DeleteOldProjectLookupTableMasksMessage),
		typeof(DeleteOldProjectProjectCustomFieldValuesMessage),
		typeof(DeleteOldTaskCustomFieldValuesMessage),
		typeof(DeleteOldAssignmentCustomFieldValuesMessage),
		typeof(DeleteOldProjectResourceCustomFieldValuesMessage),
		typeof(DeleteOldProjectAssignmentBaselinesMessage),
		typeof(DeleteOldProjectTaskBaselinesMessage),
		typeof(DeleteOldProjectResourceBaselinesMessage),
		typeof(DeleteOldProjectAssignmentsMessage),
		typeof(DeleteOldProjectLinksMessage),
		typeof(DeleteOldProjectResourcesMessage),
		typeof(DeleteOldProjectTasksMessage),
		typeof(DeleteOldProjectCalendarsMessage),
		typeof(DeleteOldProjectFrontEndsMessage),
		typeof(FixupProjectHierarchiesMessage),
		typeof(FixupInsertedProjectTypesMessage),
		typeof(RollupStaleFlagsToMasterMessage),
		typeof(UpdateGhostTasksStaleFlagsMessage),
		typeof(ValidateProjectDataMessage),
		typeof(BreakLinkFromTaskListToDocLibMppMessage),
		typeof(SaveChunkMessage),
		typeof(SProcCommand),
		typeof(SProcCommand.Parameter),
		typeof(ACMessageSerializer),
		typeof(WorkflowStartWorkflowMessage),
		typeof(DeleteProjectWorkflowMessage),
		typeof(WorkflowChangeWorkflowMessage),
		typeof(ProjectCommitNotifyWorkflowMessage),
		typeof(RelTime),
		typeof(DayType),
		typeof(NonWorkingTime),
		typeof(TaskListImportInfo),
		typeof(ProjectTeamDataSet),
		typeof(RefreshStorageData)
	};

	public object QueueBlob
	{
		get
		{
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Expected O, but got Unknown
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Expected O, but got Unknown
			if (_queueBlob == null && _queueBlobBytes != null)
			{
				using MemoryStream serializationStream = new MemoryStream(_queueBlobBytes, writable: false);
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				binaryFormatter.AssemblyFormat = FormatterAssemblyStyle.Simple;
				string text = "Class: QueueBlobObject Method: QueueBlob.get";
				SPValidatingBinder binder = new SPValidatingBinder((IEnumerable<Type>)ExpectedQueueMessageTypes, true, true, text);
				binaryFormatter.Binder = (SerializationBinder)(object)binder;
				if (binaryFormatter.SurrogateSelector != null)
				{
					string text2 = "Found unexpected surogate selector for binary deserialization";
					ULS.SendTraceTag(540160929u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Unexpected, text2);
					throw new InvalidOperationException(text2);
				}
				binaryFormatter.SurrogateSelector = (ISurrogateSelector)new DataSetSurrogateSelector(XmlValidator.Default);
				_queueBlob = binaryFormatter.Deserialize(serializationStream);
			}
			return _queueBlob;
		}
	}

	public byte[] QueueBlobBytes
	{
		get
		{
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			if (_queueBlobBytes == null && _queueBlob != null)
			{
				SPMonitoredScope val = new SPMonitoredScope($"[QUEUE] QueueBlobObject Serializing {_queueBlob.GetType().FullName}", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
				try
				{
					using MemoryStream memoryStream = new MemoryStream();
					BinaryFormatter binaryFormatter = new BinaryFormatter();
					binaryFormatter.AssemblyFormat = FormatterAssemblyStyle.Simple;
					binaryFormatter.Serialize(memoryStream, _queueBlob);
					_queueBlobBytes = memoryStream.ToArray();
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			return _queueBlobBytes;
		}
	}

	public QueueBlobObject()
	{
	}

	public QueueBlobObject(object queueBlob)
	{
		_queueBlob = queueBlob;
	}

	public QueueBlobObject(byte[] queueBlobBytes)
	{
		_queueBlobBytes = queueBlobBytes;
	}
}
