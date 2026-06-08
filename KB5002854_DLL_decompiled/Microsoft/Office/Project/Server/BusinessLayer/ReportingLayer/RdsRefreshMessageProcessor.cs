using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Project.Reporting.ProjectReportingPublic;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.Queue;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer.ReportingLayer;

[QueueMsgProcessor(QueueConstants.QueueMsgType.ReportingRefresh, QueueConstants.QueueID.ProjectQ, true)]
internal class RdsRefreshMessageProcessor : RDSBaseMessageProcessor
{
	private RefreshStorageData m_refreshStorageData;

	private RefreshErrorMode m_refreshErrorMode;

	private bool m_lockRDBOnErrors;

	private static readonly Guid TimesheetAssignmentsCorrelationUid = new Guid("{00E77074-AE5A-4757-8AFE-89E96F02D920}");

	public RdsRefreshMessageProcessor(IPlatformContext context)
		: base(context)
	{
	}

	public override void HandleMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		if (!GetMessage(msg.MessageBody, out var msg2))
		{
			mContext.ReturnValue = QueueProcReturnType.AbortGroup;
			return;
		}
		m_refreshErrorMode = msg2.ErrorMode;
		m_lockRDBOnErrors = msg2.LockReportingDatabaseOnErrors;
		try
		{
			Utils.LogStartRDSMessage(jobTicket, msg, m_context.Error);
			object queueLocalStorage = mContext.GetQueueLocalStorage();
			bool initialStage;
			if (queueLocalStorage != null)
			{
				initialStage = false;
				m_refreshStorageData = (RefreshStorageData)queueLocalStorage;
			}
			else
			{
				if (messageGroup.DuplicatesExist)
				{
					mContext.ReturnValue = QueueProcReturnType.SkipGroup;
					throw new ReportException("There is another RDS Refresh posted in the queue. Failing this one early so the last one can execute");
				}
				initialStage = true;
				m_refreshStorageData = new RefreshStorageData();
				mContext.SetQueueLocalStorage(m_refreshStorageData);
			}
			RefreshCompletionState refreshCompletionState = runRDSTransformation(msg2, initialStage, messageGroup.DuplicatesExist);
			mContext.SetQueueLocalStorage(m_refreshStorageData);
			switch (refreshCompletionState)
			{
			case RefreshCompletionState.Completed:
				if (m_refreshStorageData.ErrorOccured())
				{
					throw new ReportException("One of the stages of the Refresh operation failed");
				}
				if (m_refreshStorageData.DuplicateMessagePosted)
				{
					m_context.Error.SendTraceTag(1664381497u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "[RDS] There is another RDS Refresh posted in the queue. Skipping for optimization"));
					mContext.ReturnValue = QueueProcReturnType.SkipGroup;
					return;
				}
				flag = true;
				break;
			case RefreshCompletionState.WaitForJobsToComplete:
				mContext.WakeupTime = msg2.SleepTimeSpan;
				flag = false;
				break;
			}
		}
		catch (Exception ex)
		{
			if ((msg2.MessageArea & MessageAreaType.Epm) != 0 && m_refreshStorageData != null && m_refreshStorageData.EpmStage != RefreshEpmStage.Starting && m_refreshStorageData.EpmStage != RefreshEpmStage.Done)
			{
				TryMarkRefreshErrors(MessageAreaType.Epm);
			}
			if ((msg2.MessageArea & MessageAreaType.Wss) != 0 && m_refreshStorageData != null && m_refreshStorageData.WssStage != RefreshWssStage.Starting && m_refreshStorageData.WssStage != RefreshWssStage.Done)
			{
				TryMarkRefreshErrors(MessageAreaType.Wss);
			}
			if ((msg2.MessageArea & MessageAreaType.Timesheet) != 0 && m_refreshStorageData != null && m_refreshStorageData.TimesheetStage != RefreshTimesheetStage.Starting && m_refreshStorageData.TimesheetStage != RefreshTimesheetStage.Done)
			{
				TryMarkRefreshErrors(MessageAreaType.Timesheet);
			}
			m_context.Error.AddGeneralErrorTag(1635017832u, ULSCat.msoulscat_PS_ProjectReporting, "Reporting message processor failed", PSErrorID.ReportingRDBRefreshMessageFailed, ex.Message, msg2.ToString());
			m_context.Error.SendTraceTag(1635017833u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] ULS Event: ReportingRDBRefreshMessageFailed was associated with exception: {0}", ex);
			mContext.ReturnValue = QueueProcReturnType.AbortGroup;
			return;
		}
		mContext.ReturnValue = (flag ? QueueProcReturnType.Success : mContext.ReturnValue);
	}

	private void MarkStartOfRefresh(MessageAreaType messageArea)
	{
		ReportingMetadataDal reportingMetadata = m_context.Dal.Reporting.ReportingMetadata;
		if ((messageArea & MessageAreaType.Epm) != 0)
		{
			reportingMetadata.EpmRefreshModeStarted(m_lockRDBOnErrors);
			m_refreshStorageData.EpmStage = RefreshEpmStage.PurgeDatabase;
		}
		if ((messageArea & MessageAreaType.Wss) != 0)
		{
			reportingMetadata.WssRefreshModeStarted(m_lockRDBOnErrors);
			m_refreshStorageData.WssStage = RefreshWssStage.PurgeDatabase;
		}
		if ((messageArea & MessageAreaType.Timesheet) != 0)
		{
			reportingMetadata.TimesheetRefreshModeStarted(m_lockRDBOnErrors);
			m_refreshStorageData.TimesheetStage = RefreshTimesheetStage.PurgeDatabase;
		}
		m_context.Error.SendTraceTag(1635017834u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "[RDS] Start of RDB refresh was marked"));
	}

	private void TryMarkRefreshErrors(MessageAreaType messageArea)
	{
		try
		{
			MarkRefreshCompleted(messageArea, forceLockArea: false);
		}
		catch (Exception)
		{
		}
	}

	private void MarkRefreshCompleted(MessageAreaType messageArea, bool forceLockArea)
	{
		ReportingMetadataDal reportingMetadata = m_context.Dal.Reporting.ReportingMetadata;
		if ((messageArea & MessageAreaType.Epm) != 0)
		{
			Microsoft.Office.Project.Server.Library.Reporting.RefreshJobStatus refreshJobStatus = (m_refreshStorageData.ErrorOccuredInEpm ? ((!m_lockRDBOnErrors && !forceLockArea) ? Microsoft.Office.Project.Server.Library.Reporting.RefreshJobStatus.FailedNotLocked : Microsoft.Office.Project.Server.Library.Reporting.RefreshJobStatus.FailedLocked) : ((!m_refreshStorageData.DuplicateMessagePosted) ? Microsoft.Office.Project.Server.Library.Reporting.RefreshJobStatus.Succeded : Microsoft.Office.Project.Server.Library.Reporting.RefreshJobStatus.StoppingDueToPendingDuplicate));
			reportingMetadata.EpmRefreshCompleted((int)refreshJobStatus);
			m_context.Error.SendTraceTag(1635017835u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "[RDS] RDB-EPM refresh was marked as completed. Status: {0}", new object[1] { refreshJobStatus }));
		}
		if ((messageArea & MessageAreaType.Wss) != 0)
		{
			Microsoft.Office.Project.Server.Library.Reporting.RefreshJobStatus refreshJobStatus = (m_refreshStorageData.ErrorOccuredInWss ? ((!m_lockRDBOnErrors) ? Microsoft.Office.Project.Server.Library.Reporting.RefreshJobStatus.FailedNotLocked : Microsoft.Office.Project.Server.Library.Reporting.RefreshJobStatus.FailedLocked) : ((!m_refreshStorageData.DuplicateMessagePosted) ? Microsoft.Office.Project.Server.Library.Reporting.RefreshJobStatus.Succeded : Microsoft.Office.Project.Server.Library.Reporting.RefreshJobStatus.StoppingDueToPendingDuplicate));
			reportingMetadata.WssRefreshCompleted((int)refreshJobStatus);
			m_context.Error.SendTraceTag(1635017836u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "[RDS] RDB-WSS refresh was marked as completed. Status: {0}", new object[1] { refreshJobStatus }));
		}
		if ((messageArea & MessageAreaType.Timesheet) != 0)
		{
			Microsoft.Office.Project.Server.Library.Reporting.RefreshJobStatus refreshJobStatus = (m_refreshStorageData.ErrorOccuredInTimesheet ? ((!m_lockRDBOnErrors) ? Microsoft.Office.Project.Server.Library.Reporting.RefreshJobStatus.FailedNotLocked : Microsoft.Office.Project.Server.Library.Reporting.RefreshJobStatus.FailedLocked) : ((!m_refreshStorageData.DuplicateMessagePosted) ? Microsoft.Office.Project.Server.Library.Reporting.RefreshJobStatus.Succeded : Microsoft.Office.Project.Server.Library.Reporting.RefreshJobStatus.StoppingDueToPendingDuplicate));
			reportingMetadata.TimesheetRefreshCompleted((int)refreshJobStatus);
			m_context.Error.SendTraceTag(1635018088u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "[RDS] RDB-Timesheet refresh was marked as completed. Status: {0}", new object[1] { refreshJobStatus }));
		}
	}

	private RefreshCompletionState runRDSTransformation(ReportRefreshMessage reportRefreshMessage, bool initialStage, bool duplicateMessageFound)
	{
		if (initialStage)
		{
			MarkStartOfRefresh(reportRefreshMessage.MessageArea);
			PurgeReportingDatabaseArea(reportRefreshMessage.MessageArea);
		}
		if (duplicateMessageFound && !m_refreshStorageData.DuplicateMessagePosted)
		{
			m_refreshStorageData.DuplicateMessagePosted = true;
			MarkRefreshCompleted(reportRefreshMessage.MessageArea, forceLockArea: false);
		}
		return RepopulateReportingDatabase(reportRefreshMessage.MessageArea);
	}

	private void PurgeReportingDatabaseArea(MessageAreaType messageArea)
	{
		switch (messageArea)
		{
		case MessageAreaType.All:
			PurgeEntireRDB();
			return;
		case MessageAreaType.Epm:
			PurgeEpmArea();
			break;
		}
		if (messageArea == MessageAreaType.Wss)
		{
			PurgeWssArea();
		}
		if (messageArea == MessageAreaType.Timesheet)
		{
			PurgeTimesheetArea();
		}
		m_context.Error.SendTraceTag(1635018098u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "[RDS] RDB was purged. Area: {0}", new object[1] { messageArea }));
	}

	private void PurgeEntireRDB()
	{
		ReportingMetadataDal reportingMetadata = m_context.Dal.Reporting.ReportingMetadata;
		try
		{
			reportingMetadata.DeleteAllRDBData();
		}
		catch (Exception ex)
		{
			MarkRefreshCompleted(MessageAreaType.Epm, forceLockArea: true);
			MarkRefreshCompleted(MessageAreaType.Wss, forceLockArea: true);
			MarkRefreshCompleted(MessageAreaType.Timesheet, forceLockArea: true);
			m_refreshStorageData.EpmStage = RefreshEpmStage.Done;
			m_refreshStorageData.WssStage = RefreshWssStage.Done;
			m_refreshStorageData.TimesheetStage = RefreshTimesheetStage.Done;
			m_context.Error.SendTraceTag(1635018356u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] Delete all areas of RDB failed. Error: {0}", ex);
		}
	}

	private void PurgeEpmArea()
	{
		ReportingMetadataDal reportingMetadata = m_context.Dal.Reporting.ReportingMetadata;
		try
		{
			reportingMetadata.DeleteAllEpmData();
		}
		catch (Exception ex)
		{
			MarkRefreshCompleted(MessageAreaType.Epm, forceLockArea: true);
			m_refreshStorageData.EpmStage = RefreshEpmStage.Done;
			m_context.Error.SendTraceTag(1635018357u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] Delete of the EPM area of RDB failed. Error: {0}", ex);
			throw;
		}
	}

	private void PurgeWssArea()
	{
		ReportingMetadataDal reportingMetadata = m_context.Dal.Reporting.ReportingMetadata;
		try
		{
			reportingMetadata.DeleteAllWssData();
		}
		catch (Exception ex)
		{
			MarkRefreshCompleted(MessageAreaType.Wss, forceLockArea: true);
			m_refreshStorageData.WssStage = RefreshWssStage.Done;
			m_context.Error.SendTraceTag(1635018360u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] Delete of the WSS area of RDB failed. Error: {0}", ex);
		}
	}

	private void PurgeTimesheetArea()
	{
		ReportingMetadataDal reportingMetadata = m_context.Dal.Reporting.ReportingMetadata;
		try
		{
			reportingMetadata.DeleteAllTimesheetData();
		}
		catch (Exception ex)
		{
			MarkRefreshCompleted(MessageAreaType.Timesheet, forceLockArea: true);
			m_refreshStorageData.TimesheetStage = RefreshTimesheetStage.Done;
			m_context.Error.SendTraceTag(1635018362u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] Delete of Timesheet area of RDB failed. Error: {0}", ex);
		}
	}

	private RefreshCompletionState RepopulateReportingDatabase(MessageAreaType messageArea)
	{
		RefreshCompletionState refreshCompletionState = RefreshCompletionState.Completed;
		if ((messageArea & MessageAreaType.Epm) != 0)
		{
			refreshCompletionState = RepopulateEpmArea(m_refreshStorageData.EpmRefreshTrackingUid);
		}
		RefreshCompletionState refreshCompletionState2 = RefreshCompletionState.Completed;
		if ((messageArea & MessageAreaType.Wss) != 0)
		{
			refreshCompletionState2 = RepopulateWssArea(m_refreshStorageData.WssRefreshTrackingUid);
		}
		RefreshCompletionState refreshCompletionState3 = RefreshCompletionState.Completed;
		if ((messageArea & MessageAreaType.Timesheet) != 0)
		{
			refreshCompletionState3 = RepopulateTimesheetArea(m_refreshStorageData.TimesheetRefreshTrackingUid);
		}
		if (refreshCompletionState == RefreshCompletionState.Completed && refreshCompletionState2 == RefreshCompletionState.Completed && refreshCompletionState3 == RefreshCompletionState.Completed)
		{
			return RefreshCompletionState.Completed;
		}
		return RefreshCompletionState.WaitForJobsToComplete;
	}

	private RefreshCompletionState RepopulateEpmArea(Guid epmRefreshTrackingUid)
	{
		RefreshEpmStage epmStage = m_refreshStorageData.EpmStage;
		switch (epmStage)
		{
		case RefreshEpmStage.Done:
			return RefreshCompletionState.Completed;
		default:
		{
			SpawnedJobsStatus previousSpawnedJobsStatus = GetPreviousSpawnedJobsStatus(MessageAreaType.Epm, epmRefreshTrackingUid);
			m_context.Error.SendTraceTag(1635018593u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "[RDS] Query job status in EPM area. Status: {0}", new object[1] { previousSpawnedJobsStatus }));
			switch (previousSpawnedJobsStatus)
			{
			case SpawnedJobsStatus.InProgress:
				return RefreshCompletionState.WaitForJobsToComplete;
			case SpawnedJobsStatus.ErrorAndStop:
				MarkRefreshCompleted(MessageAreaType.Epm, forceLockArea: false);
				m_refreshStorageData.EpmStage = RefreshEpmStage.Done;
				return RefreshCompletionState.Completed;
			}
			break;
		}
		case RefreshEpmStage.PurgeDatabase:
			break;
		}
		if (m_refreshStorageData.DuplicateMessagePosted)
		{
			return RefreshCompletionState.Completed;
		}
		m_refreshStorageData.SetNewEpmRefreshTrackingUid();
		epmRefreshTrackingUid = m_refreshStorageData.EpmRefreshTrackingUid;
		epmStage++;
		m_refreshStorageData.EpmStage = epmStage;
		m_context.Error.SendTraceTag(1635018613u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "[RDS] RDB Refresh. EPM area. Executing stage: {0}", new object[1] { epmStage }));
		switch (epmStage)
		{
		case RefreshEpmStage.InitialEpmMessages:
			SpawnEpmInitialMessages(epmRefreshTrackingUid);
			break;
		case RefreshEpmStage.LookupTables:
			SpawnLookupTableSyncMessages(epmRefreshTrackingUid);
			break;
		case RefreshEpmStage.CustomFields:
			SpawnCustomFieldSyncMessages(epmRefreshTrackingUid);
			break;
		case RefreshEpmStage.Resources:
			SpawnResourceSyncMessages(epmRefreshTrackingUid);
			break;
		case RefreshEpmStage.Workflow:
			SpawnWorkflowMetadataMessages(epmRefreshTrackingUid);
			break;
		case RefreshEpmStage.Projects:
			SpawnProjectPublishMessages(epmRefreshTrackingUid);
			break;
		case RefreshEpmStage.CommitedSolutions:
			SpawnCommitedSolutionsSync(epmRefreshTrackingUid);
			break;
		case RefreshEpmStage.TimesheetAssignments:
			SpawnTimesheetAssignmentsSync(epmRefreshTrackingUid);
			break;
		case RefreshEpmStage.Done:
			MarkRefreshCompleted(MessageAreaType.Epm, forceLockArea: false);
			return RefreshCompletionState.Completed;
		default:
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Unhandled EPM stage when executing RepopulateEpmArea: {0}", new object[1] { epmStage }));
		}
		return RefreshCompletionState.WaitForJobsToComplete;
	}

	private void SpawnEpmInitialMessages(Guid epmRefreshTrackingUid)
	{
		QueueSystem.SendFiscalPeriodChangeMessage(m_context, isPartOfRefresh: true, epmRefreshTrackingUid);
		DateTime currentDateTime = PlatformContextUtility.GetCurrentDateTime(m_context);
		DateTime dtToday = new DateTime(currentDateTime.Year, currentDateTime.Month, currentDateTime.Day);
		ReportResourceCapacityRangeUpdateMessageEx resourceCapacityMessage = new ReportResourceCapacityRangeUpdateMessageEx(dtToday, forceFullSync: true, isPartOfRefresh: true);
		Guid jobUid = PSUtility.NewSequentialUid();
		QueueSystem.SendReportingResourcesCapacityUpdate(jobUid, m_context, resourceCapacityMessage, epmRefreshTrackingUid);
	}

	private void SpawnLookupTableSyncMessages(Guid epmRefreshTrackingUid)
	{
		ReportingEntitiesListDataSet listOfAllLookupTables = m_context.Dal.LookupTable.GetListOfAllLookupTables();
		for (int i = 0; i < listOfAllLookupTables.ListOfEntities.Count; i++)
		{
			Guid entityUID = listOfAllLookupTables.ListOfEntities[i].EntityUID;
			QueueSystem.SendReportingLookupTableChange(m_context, entityUID, ReportingChangeType.Add, ReportingLookupTableChange.All, isPartOfRefresh: true, epmRefreshTrackingUid);
		}
	}

	private void SpawnCustomFieldSyncMessages(Guid epmRefreshTrackingUid)
	{
		ReportingEntitiesListDataSet listOfAllPrimaryCustomFields = m_context.Dal.CustomField.GetListOfAllPrimaryCustomFields();
		for (int i = 0; i < listOfAllPrimaryCustomFields.ListOfEntities.Count; i++)
		{
			Guid entityUID = listOfAllPrimaryCustomFields.ListOfEntities[i].EntityUID;
			if (!entityUID.Equals(CustomField.RELATIVE_IMPORTANCE_MD_PROP_UID) && !entityUID.Equals(CustomField.PROJECT_IMPACT_MD_PROP_UID))
			{
				QueueSystem.SendReportingCustomFieldMetadataChange(m_context, entityUID, ReportingChangeType.Add, isPartOfRefresh: true, epmRefreshTrackingUid);
			}
		}
	}

	private void SpawnResourceSyncMessages(Guid epmRefreshTrackingUid)
	{
		ReportingResourcesListDataSet listOfAllEnterpriseResources = m_context.Dal.Resource.GetListOfAllEnterpriseResources();
		using (BatchQueueNotification.GetInstance(m_context))
		{
			for (int i = 0; i < listOfAllEnterpriseResources.ListOfResources.Count; i++)
			{
				Guid resourceUID = listOfAllEnterpriseResources.ListOfResources[i].ResourceUID;
				QueueSystem.SendReportingResourceChanged(m_context, resourceUID, ReportingResourceChangeType.All, ReportingChangeType.Add, isPartOfRefresh: true, epmRefreshTrackingUid);
			}
		}
	}

	private void SpawnProjectPublishMessages(Guid epmRefreshTrackingUid)
	{
		ReportingProjectsListDataSet listOfAllProjects = m_context.Dal.Operational.Project.GetListOfAllProjects();
		for (int i = 0; i < listOfAllProjects.ListOfProjects.Count; i++)
		{
			if (ProjectSummaryPublishMessageProcessor.ValidateProjectType((Microsoft.Office.Project.Server.Library.Project.ProjectType)listOfAllProjects.ListOfProjects[i].ProjectType))
			{
				Guid projectUID = listOfAllProjects.ListOfProjects[i].ProjectUID;
				JobTicket jobTicket = new JobTicket(PSUtility.NewSequentialUid(), m_context.TrackingId, epmRefreshTrackingUid);
				QueueSystem.SendReportingProjectPublish(m_context, projectUID, jobTicket, ReportingProjectPublishType.All, isPartOfRefresh: true);
			}
		}
	}

	private void SpawnWorkflowMetadataMessages(Guid epmRefreshTrackingUid)
	{
		WorkflowDataSet workflowDataSet = m_context.Dal.Operational.Workflow.ReadWorkflowEnterpriseProjectTypes(PsSharePointUtils.GetWssLayoutsFolder(m_context.Site));
		for (int i = 0; i < workflowDataSet.EnterpriseProjectType.Count; i++)
		{
			QueueSystem.SendReportingEptSync(workflowDataSet.EnterpriseProjectType[i].ENTERPRISE_PROJECT_TYPE_UID, EnterpriseProjectTypeSyncAction.AddOrUpdateEpt, m_context, epmRefreshTrackingUid);
		}
	}

	private void SpawnCommitedSolutionsSync(Guid epmRefreshTrackingUid)
	{
		List<Guid> list = m_context.Dal.Operational.Optimizer.ReadCommittedSolutionsList();
		foreach (Guid item in list)
		{
			QueueSystem.SendReportingSolutionCommitedDecisionChange(item, m_context, epmRefreshTrackingUid);
		}
	}

	private void SpawnTimesheetAssignmentsSync(Guid epmRefreshTrackingUid)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		ReportRdbBulkSyncMessage reportRdbBulkSyncMessage = null;
		try
		{
			reportRdbBulkSyncMessage = new ReportRdbBulkSyncMessage(new ExistingActions[1] { ExistingActions.TimesheetAssignmentSync }, isPartOfRefresh: true);
			QueueSystem queueSystem = new QueueSystem(m_context);
			Sender queueSender = queueSystem.GetQueueSender();
			queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.ReportingTimesheetAssignmentsRefresh, QueueConstants.QueueMsgPriority.MediumHighPriority, TimesheetAssignmentsCorrelationUid, new JobTicket(PSUtility.NewSequentialUid(), m_context.TrackingId, epmRefreshTrackingUid));
			queueSender.Send(reportRdbBulkSyncMessage);
			queueSender.EndMessageGroup();
		}
		catch (Exception ex)
		{
			throw new ReportException(string.Format(CultureInfo.InvariantCulture, "Failed to post the TimesheetAssignmentsSync message with exception: {0}", new object[1] { ex.Message }), ex);
		}
	}

	private RefreshCompletionState RepopulateWssArea(Guid wssRefreshTrackingUid)
	{
		RefreshWssStage wssStage = m_refreshStorageData.WssStage;
		switch (wssStage)
		{
		case RefreshWssStage.Done:
			return RefreshCompletionState.Completed;
		default:
		{
			SpawnedJobsStatus previousSpawnedJobsStatus = GetPreviousSpawnedJobsStatus(MessageAreaType.Wss, wssRefreshTrackingUid);
			m_context.Error.SendTraceTag(1635018615u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "[RDS] Query job status in WSS area. Status: {0}", new object[1] { previousSpawnedJobsStatus }));
			switch (previousSpawnedJobsStatus)
			{
			case SpawnedJobsStatus.InProgress:
				return RefreshCompletionState.WaitForJobsToComplete;
			case SpawnedJobsStatus.ErrorAndStop:
				MarkRefreshCompleted(MessageAreaType.Wss, forceLockArea: false);
				m_refreshStorageData.WssStage = RefreshWssStage.Done;
				return RefreshCompletionState.Completed;
			}
			break;
		}
		case RefreshWssStage.PurgeDatabase:
			break;
		}
		if (m_refreshStorageData.DuplicateMessagePosted)
		{
			return RefreshCompletionState.Completed;
		}
		m_refreshStorageData.SetNewWssRefreshTrackingUid();
		wssRefreshTrackingUid = m_refreshStorageData.WssRefreshTrackingUid;
		wssStage++;
		m_refreshStorageData.WssStage = wssStage;
		m_context.Error.SendTraceTag(1635018865u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "[RDS] RDB Refresh. WSS area. Executing stage: {0}", new object[1] { wssStage }));
		switch (wssStage)
		{
		case RefreshWssStage.Projects:
			SpawnWssProjectPublishMessages(wssRefreshTrackingUid);
			return RefreshCompletionState.WaitForJobsToComplete;
		case RefreshWssStage.Done:
			MarkRefreshCompleted(MessageAreaType.Wss, forceLockArea: false);
			return RefreshCompletionState.Completed;
		default:
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Unhandled WSS stage when execuing RepopulateWssArea: {0}", new object[1] { wssStage }));
		}
	}

	private void SpawnWssProjectPublishMessages(Guid wssRefreshTrackingUid)
	{
		ReportingProjectsListDataSet listOfAllProjects = m_context.Dal.Operational.Project.GetListOfAllProjects();
		for (int i = 0; i < listOfAllProjects.ListOfProjects.Count; i++)
		{
			Guid projectUID = listOfAllProjects.ListOfProjects[i].ProjectUID;
			QueueSystem.SendSynchronizeProjectWorkspaceMessage(PSUtility.NewSequentialUid(), m_context, projectUID, forceFullSync: true, Microsoft.Office.Project.Server.Library.Reporting.WSSReportingSyncTypes.All, isPartOfRefresh: true, wssRefreshTrackingUid);
		}
	}

	private RefreshCompletionState RepopulateTimesheetArea(Guid timesheetRefreshTrackingUid)
	{
		RefreshTimesheetStage timesheetStage = m_refreshStorageData.TimesheetStage;
		switch (timesheetStage)
		{
		case RefreshTimesheetStage.Done:
			return RefreshCompletionState.Completed;
		default:
		{
			SpawnedJobsStatus previousSpawnedJobsStatus = GetPreviousSpawnedJobsStatus(MessageAreaType.Timesheet, timesheetRefreshTrackingUid);
			m_context.Error.SendTraceTag(1635018867u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "[RDS] Query job status in Timesheet area. Status: {0}", new object[1] { previousSpawnedJobsStatus }));
			switch (previousSpawnedJobsStatus)
			{
			case SpawnedJobsStatus.InProgress:
				return RefreshCompletionState.WaitForJobsToComplete;
			case SpawnedJobsStatus.ErrorAndStop:
				MarkRefreshCompleted(MessageAreaType.Timesheet, forceLockArea: false);
				m_refreshStorageData.TimesheetStage = RefreshTimesheetStage.Done;
				return RefreshCompletionState.Completed;
			}
			break;
		}
		case RefreshTimesheetStage.PurgeDatabase:
			break;
		}
		if (m_refreshStorageData.DuplicateMessagePosted)
		{
			return RefreshCompletionState.Completed;
		}
		m_refreshStorageData.SetNewTimesheetRefreshTrackingUid();
		timesheetRefreshTrackingUid = m_refreshStorageData.TimesheetRefreshTrackingUid;
		timesheetStage++;
		m_refreshStorageData.TimesheetStage = timesheetStage;
		m_context.Error.SendTraceTag(1635019105u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "[RDS] RDB Refresh. Timesheet area. Executing stage: {0}", new object[1] { timesheetStage }));
		switch (timesheetStage)
		{
		case RefreshTimesheetStage.Done:
			MarkRefreshCompleted(MessageAreaType.Timesheet, forceLockArea: false);
			return RefreshCompletionState.Completed;
		default:
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Unhandled timesheet stage when execuing RepopulateTimesheetArea: {0}", new object[1] { timesheetStage }));
		case RefreshTimesheetStage.TSStage1:
			return RefreshCompletionState.WaitForJobsToComplete;
		}
	}

	public override void BeginMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
	}

	private SpawnedJobsStatus GetPreviousSpawnedJobsStatus(MessageAreaType messageAreaType, Guid refreshTrackingUid)
	{
		if (messageAreaType != MessageAreaType.Epm && messageAreaType != MessageAreaType.Wss && messageAreaType != MessageAreaType.Timesheet)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "GetPreviousSpawnedJobsStatus invoked with an illegal parameter messageAreaType: {0}", new object[1] { messageAreaType }));
		}
		bool flag = false;
		bool flag2 = false;
		QueueStatusDataSet queueStatusDataSet = new QueueSystem(m_context).ReadStatusForJobInfoUids(new Guid[1] { refreshTrackingUid });
		foreach (QueueStatusDataSet.StatusRow item in queueStatusDataSet.Status)
		{
			switch ((QueueConstants.JobState)item.JobCompletionState)
			{
			case QueueConstants.JobState.ReadyForProcessing:
			case QueueConstants.JobState.SendIncomplete:
			case QueueConstants.JobState.Processing:
			case QueueConstants.JobState.OnHold:
			case QueueConstants.JobState.Sleeping:
			case QueueConstants.JobState.ReadyForLaunch:
				flag = true;
				break;
			case QueueConstants.JobState.Failed:
			case QueueConstants.JobState.FailedNotBlocking:
			case QueueConstants.JobState.CorrelationBlocked:
			case QueueConstants.JobState.Canceled:
			case QueueConstants.JobState.LastState:
				flag2 = true;
				break;
			case QueueConstants.JobState.Unknown:
				flag2 = true;
				break;
			}
		}
		if (flag2)
		{
			if (messageAreaType == MessageAreaType.Epm)
			{
				m_refreshStorageData.ErrorOccuredInEpm = true;
			}
			if (messageAreaType == MessageAreaType.Wss)
			{
				m_refreshStorageData.ErrorOccuredInWss = true;
			}
			if (messageAreaType == MessageAreaType.Timesheet)
			{
				m_refreshStorageData.ErrorOccuredInTimesheet = true;
			}
			if (m_refreshErrorMode == RefreshErrorMode.StopOnFirstError)
			{
				return SpawnedJobsStatus.ErrorAndStop;
			}
		}
		if (flag)
		{
			return SpawnedJobsStatus.InProgress;
		}
		return SpawnedJobsStatus.AllCompleted;
	}

	public override void EndMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext, bool complete)
	{
	}

	private static bool GetMessage(object msgBody, out ReportRefreshMessage msg)
	{
		msg = msgBody as ReportRefreshMessage;
		return msg != null;
	}
}
