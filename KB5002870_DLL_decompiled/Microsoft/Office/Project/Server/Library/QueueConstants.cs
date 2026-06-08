using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Project.Server.Library;

public class QueueConstants
{
	public struct QueueMsgInfo
	{
		public QueueMsgPriority MsgPriority;

		public QueueID MsgQueueID;

		public string MsgFriendlyName;

		public string MsgDescription;

		public QueueMsgInfo(QueueMsgPriority priority, QueueID queueID, string friendlyName, string description)
		{
			MsgPriority = priority;
			MsgQueueID = queueID;
			MsgFriendlyName = friendlyName;
			MsgDescription = description;
		}
	}

	[ClientCallableType(ServerTypeId = "36D65B01-45D6-4A7D-A9EC-74C9671D2E65")]
	public enum QueueMsgType
	{
		Unknown,
		ACProjectSave,
		AdSyncERP,
		AdSyncGroup,
		ArchiveCategories,
		ArchiveCustomFields,
		ArchiveGlobalProject,
		ArchiveResources,
		[PSObsolete]
		ArchiveSystemSettings,
		ArchiveViews,
		BumpPriority,
		CBSProjRendezvous,
		CBSRequest,
		CBSTsRendezvous,
		CreateProposalProject,
		CreateWssSite,
		DeleteWssSite,
		LWPUpgradeToProject,
		NotificationMessage,
		ProjectArchive,
		ProjectArchiveRetentionDelete,
		ProjectCheckIn,
		ProjectCreate,
		ProjectDelete,
		ProjectPublish,
		ProjectRename,
		ProjectRestore,
		[PSObsolete]
		ProjectReversePublish,
		ProjectUpdate,
		ProjectUpdateTeam,
		PublishNotifications,
		QueueCleanup,
		ReportingAttributeCubeSettingsSync,
		ReportingBaseCalendarSync,
		ReportingCustomFieldMetadataSync,
		ReportingEntityUserViewRefresh,
		ReportingFiscalPeriodsSync,
		ReportingLookupTableSync,
		ReportingProjectDelete,
		ReportingProjectPublish,
		ReportingResourcesCapacityRangeSync,
		ReportingResourceSync,
		ReportingTimesheetAdjust,
		ReportingTimesheetClassSync,
		ReportingTimesheetDelete,
		ReportingTimesheetPeriodDelete,
		ReportingTimesheetPeriodSync,
		ReportingTimesheetSave,
		ReportingTimesheetStatusSync,
		ReportingWSSSync,
		ResourcePlanCheckIn,
		ResourcePlanDelete,
		ResourcePlanPublish,
		ResourcePlanSave,
		RestoreCategories,
		RestoreCustomFields,
		RestoreGlobalProject,
		RestoreResources,
		[PSObsolete]
		RestoreSystemSettings,
		RestoreViews,
		RulesProcessAll,
		RulesProcessAllAutoForManager,
		RulesProcessAllForManager,
		RulesProcessSingleForManager,
		StatusApproval,
		Timer1,
		Timer10,
		Timer2,
		Timer3,
		Timer4,
		Timer5,
		Timer6,
		Timer7,
		Timer8,
		Timer9,
		TimerMessage,
		TimerRzNotify,
		TimerRzProj,
		TimerRzTS,
		TimesheetMessage,
		TimesheetDelete,
		TimesheetRecall,
		TimesheetReview,
		TimesheetSubmit,
		TimesheetUpdate,
		ReportingSyncGlobalData,
		SynchronizeMembershipForWssSite,
		SynchronizeSingleUserMembershipInWss,
		ReportingRefresh,
		UpdateScheduledProject,
		WorkflowStartWorkflow,
		AnalysisDelete,
		AnalysisCreate,
		AnalysisUpdate,
		PlannerSolutionCreate,
		PlannerSolutionDelete,
		OptimizerSolutionCreate,
		OptimizerSolutionDelete,
		TimesheetLineApproval,
		PeriodicTasks,
		PDPUpdateProjectImpacts,
		ExchangeSyncTasks,
		ReportingAttributeCubeDepartmentSync,
		ReportingTimesheetProjectAggregation,
		ReportingTimesheetAssignmentsUpgrade,
		[PSObsolete]
		WorkflowCheckinNotify,
		WorkflowChangeWorkflow,
		ProjectPublishSummary,
		ReportingOlapDatabaseSettingsSync,
		[PSObsolete]
		ReportingWorkflowMetadataSync,
		[PSObsolete]
		ReportWorkflowProjectDataSync,
		ReportEptSync,
		ReportingSummaryPublish,
		ReportingSolutionCommitedDecisionSync,
		WorkflowCommitNotify,
		ReportingTimesheetAssignmentsRefresh,
		UpdateProjectSitePath,
		AddSingleUserMembershipInWss,
		DeleteSingleUserMembershipInWss,
		TimeSheetUpdateResourceNonWorkingTime,
		SyncProjectEnterpriseEntities,
		LastMessage,
		ExchangeCalOofSync,
		PreparePSPermissionSynchronization,
		PSPermissionSynchronizePWASite,
		PSPermissionSynchronizeProjectSite,
		PreparePSProjectPermissionSynchronization,
		ScheduleWebPartSave,
		ProjectImportTaskList,
		TimesheetUpdateSRAForResource,
		ActiveMonitorCheck,
		ManagedModeTaskSynchronization,
		ResourcePlanMigrate,
		ReportingWSSIssueSync,
		ReportingWSSRiskSync,
		ReportingWSSDocSync,
		ReportingWSSDeliverableSync
	}

	[ClientCallableType(ServerTypeId = "C3034589-BAB9-40CA-AC6D-924CD8D2716B")]
	public enum JobState
	{
		Unknown,
		ReadyForProcessing,
		SendIncomplete,
		Processing,
		Success,
		Failed,
		FailedNotBlocking,
		ProcessingDeferred,
		CorrelationBlocked,
		Canceled,
		OnHold,
		Sleeping,
		ReadyForLaunch,
		LastState
	}

	public enum GroupState
	{
		Unknown,
		Unlocked,
		LockedForSending,
		LockedForReceiving,
		CompletedSuccess,
		CompletedFailure,
		CompletedFailureNotBlocking,
		Skipped,
		Blocked,
		Canceled,
		OnHold,
		Sleeping,
		ReadyForLaunch,
		LastState
	}

	public enum RendezvousState
	{
		Unknown,
		Initialized,
		Launched,
		Docking,
		Ready,
		Canceled,
		Failed,
		Complete,
		Purged,
		LastState
	}

	public enum QueueMsgPriority
	{
		Unknown,
		RecoverPriority,
		HighPriority,
		MediumHighPriority,
		StandardPriority,
		MediumLowPriority,
		LowPriority,
		LastPriority
	}

	public enum CorrelationPriority
	{
		Unknown,
		HighPriority,
		StandardPriority,
		LowPriority,
		LastPriority
	}

	public enum QueueID
	{
		UnknownQ,
		ProjectQ,
		TimesheetQ,
		EndQList
	}

	public enum StatType
	{
		None = 0,
		ProcessingTime = 2,
		LastStat = 3
	}

	public enum BlockPolicy
	{
		Undefined,
		Block,
		DontBlock,
		LastPolicy
	}

	public enum SortColumn
	{
		Undefined,
		CorrelationGUID,
		CorrelationPriority,
		GroupPriority,
		JobCompletionState,
		JobGUID,
		JobGroupGUID,
		JobInfoGUID,
		LastAdminAction,
		MachineName,
		MessageType,
		PercentComplete,
		QueueCompletedTime,
		QueueEntryTime,
		QueueId,
		QueuePosition,
		QueueProcessingTime,
		QueueWakeupTime,
		ResourceGUID,
		ServiceName,
		LastColumn
	}

	public enum SortOrder
	{
		Undefined,
		Ascending,
		Descending,
		LastOrder
	}

	public enum AdminAction
	{
		None,
		CancelCorrelation,
		RetryCorrelation,
		UnblockCorrelation,
		CancelJob,
		RetryJob,
		CanceledByEventHandler,
		LastAction
	}

	internal const int LockNextGroupSqlCommandTimeout = 90;

	public const int MaxConcurrentServerCount = 10;

	public static Hashtable QueueMsgTable;

	public static Hashtable GroupStateMap;

	public static Hashtable JobStateMap;

	internal static readonly QueueMsgType MaxValueQueueMsgType;

	internal static bool CurrentlyRunningInQueue { get; set; }

	static QueueConstants()
	{
		InitializeQueueMsgTable();
		InitializeJobStateMap();
		InitializeGroupStateMap();
		Array values = Enum.GetValues(typeof(QueueMsgType));
		MaxValueQueueMsgType = (QueueMsgType)values.GetValue(values.Length - 1);
	}

	public static IEnumerable<JobState> InvalidJobStates()
	{
		yield return JobState.Unknown;
		yield return JobState.LastState;
	}

	public static IEnumerable<JobState> ValidJobStates()
	{
		return Enum.GetValues(typeof(JobState)).Cast<JobState>().Except(InvalidJobStates());
	}

	public static IEnumerable<JobState> CompletedJobStates()
	{
		yield return JobState.Success;
		yield return JobState.Failed;
		yield return JobState.FailedNotBlocking;
		yield return JobState.Canceled;
	}

	public static IEnumerable<JobState> PendingJobStates()
	{
		return ValidJobStates().Except(CompletedJobStates());
	}

	private static void InitializeGroupStateMap()
	{
		GroupStateMap = new Hashtable();
		GroupStateMap.Add(GroupState.Unknown, JobState.Unknown);
		GroupStateMap.Add(GroupState.Unlocked, JobState.ReadyForProcessing);
		GroupStateMap.Add(GroupState.LockedForSending, JobState.SendIncomplete);
		GroupStateMap.Add(GroupState.LockedForReceiving, JobState.Processing);
		GroupStateMap.Add(GroupState.CompletedSuccess, JobState.Success);
		GroupStateMap.Add(GroupState.CompletedFailure, JobState.Failed);
		GroupStateMap.Add(GroupState.CompletedFailureNotBlocking, JobState.FailedNotBlocking);
		GroupStateMap.Add(GroupState.Skipped, JobState.ProcessingDeferred);
		GroupStateMap.Add(GroupState.Blocked, JobState.CorrelationBlocked);
		GroupStateMap.Add(GroupState.Canceled, JobState.Canceled);
		GroupStateMap.Add(GroupState.OnHold, JobState.OnHold);
		GroupStateMap.Add(GroupState.Sleeping, JobState.Sleeping);
		GroupStateMap.Add(GroupState.ReadyForLaunch, JobState.ReadyForLaunch);
		GroupStateMap.Add(GroupState.LastState, JobState.LastState);
	}

	private static void InitializeJobStateMap()
	{
		JobStateMap = new Hashtable();
		JobStateMap.Add(JobState.Unknown, GroupState.Unknown);
		JobStateMap.Add(JobState.ReadyForProcessing, GroupState.Unlocked);
		JobStateMap.Add(JobState.SendIncomplete, GroupState.LockedForSending);
		JobStateMap.Add(JobState.Processing, GroupState.LockedForReceiving);
		JobStateMap.Add(JobState.Success, GroupState.CompletedSuccess);
		JobStateMap.Add(JobState.Failed, GroupState.CompletedFailure);
		JobStateMap.Add(JobState.FailedNotBlocking, GroupState.CompletedFailureNotBlocking);
		JobStateMap.Add(JobState.ProcessingDeferred, GroupState.Skipped);
		JobStateMap.Add(JobState.CorrelationBlocked, GroupState.Blocked);
		JobStateMap.Add(JobState.Canceled, GroupState.Canceled);
		JobStateMap.Add(JobState.OnHold, GroupState.OnHold);
		JobStateMap.Add(JobState.Sleeping, GroupState.Sleeping);
		JobStateMap.Add(JobState.ReadyForLaunch, GroupState.ReadyForLaunch);
		JobStateMap.Add(JobState.LastState, GroupState.LastState);
	}

	private static void InitializeQueueMsgTable()
	{
		QueueMsgTable = new Hashtable();
		QueueMsgTable.Add(QueueMsgType.ACProjectSave, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.ProjectQ, "WinProj Save", "Save Project from WinProj"));
		QueueMsgTable.Add(QueueMsgType.AdSyncERP, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.TimesheetQ, "ADSync Synchronization Message", "ADSync Synchronization Message."));
		QueueMsgTable.Add(QueueMsgType.AdSyncGroup, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.TimesheetQ, "ADSync Synchronization Message", "ADSync Synchronization Message."));
		QueueMsgTable.Add(QueueMsgType.ArchiveCategories, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.TimesheetQ, "Archive Categories", "Archive Categories to the Versions DB"));
		QueueMsgTable.Add(QueueMsgType.ArchiveCustomFields, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.TimesheetQ, "Archive Custom Fields", "Archive Custom Fields to the Versions DB"));
		QueueMsgTable.Add(QueueMsgType.ArchiveGlobalProject, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.TimesheetQ, "Archive the global project", "Archive the global project in the versions database"));
		QueueMsgTable.Add(QueueMsgType.ArchiveResources, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.TimesheetQ, "Archive Resources", "Archive Resources to the Versions DB"));
		QueueMsgTable.Add(QueueMsgType.ArchiveSystemSettings, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.TimesheetQ, "Archive System Settings", "Archive System Settings to the Versions DB"));
		QueueMsgTable.Add(QueueMsgType.ArchiveViews, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.TimesheetQ, "Archive Views", "Archive Views to the Versions DB"));
		QueueMsgTable.Add(QueueMsgType.BumpPriority, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.TimesheetQ, "Priority Bump", "Priority Bump"));
		QueueMsgTable.Add(QueueMsgType.CBSProjRendezvous, new QueueMsgInfo(QueueMsgPriority.LowPriority, QueueID.ProjectQ, "CBS ProjectQ Rendezvous", "Rendezvous message for CBS to block RDS messages in the project queue."));
		QueueMsgTable.Add(QueueMsgType.CBSRequest, new QueueMsgInfo(QueueMsgPriority.LowPriority, QueueID.ProjectQ, "Cube Build", "Build a Cube"));
		QueueMsgTable.Add(QueueMsgType.CBSTsRendezvous, new QueueMsgInfo(QueueMsgPriority.LowPriority, QueueID.TimesheetQ, "CBS TimesheetQ Rendezvous", "Rendezvous message for CBS to block RDS messages in the timesheet queue."));
		QueueMsgTable.Add(QueueMsgType.CreateProposalProject, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.ProjectQ, "Create Proposal Project - Obsolete", "Creates a Proposal project - Obsolete"));
		QueueMsgTable.Add(QueueMsgType.CreateWssSite, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.ProjectQ, "Create Wss Site", "Creates a WssSite for a project after publish"));
		QueueMsgTable.Add(QueueMsgType.DeleteWssSite, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.ProjectQ, "Delete Wss Site", "Deletes a WssSite for a project"));
		QueueMsgTable.Add(QueueMsgType.ReportEptSync, new QueueMsgInfo(QueueMsgPriority.MediumLowPriority, QueueID.ProjectQ, "Reporting - Sync Enterprise Project Type Information", "Sync enterprise project type information in Reporting DB"));
		QueueMsgTable.Add(QueueMsgType.LWPUpgradeToProject, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.ProjectQ, "Upgrade Light Weight Project to a Regular Project - Obsolete", "Upgrades a light weight project to a regular project - Obsolete"));
		QueueMsgTable.Add(QueueMsgType.NotificationMessage, new QueueMsgInfo(QueueMsgPriority.LowPriority, QueueID.TimesheetQ, "Notification", "General Notifications"));
		QueueMsgTable.Add(QueueMsgType.ProjectArchive, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.ProjectQ, "Project Archive", "Archive a Project to the Versions DB"));
		QueueMsgTable.Add(QueueMsgType.ProjectArchiveRetentionDelete, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.ProjectQ, "Project Archive Retention Delete", "Delete a Project from the Versions DB according to the retention policy"));
		QueueMsgTable.Add(QueueMsgType.ProjectCheckIn, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.ProjectQ, "SSP Project Check-In", "Check-in a Project via Server Side Projects"));
		QueueMsgTable.Add(QueueMsgType.ProjectCreate, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.ProjectQ, "SSP Project Create", "Create a Project via Server Side Projects"));
		QueueMsgTable.Add(QueueMsgType.ProjectDelete, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.ProjectQ, "Project Delete", "Delete a Project"));
		QueueMsgTable.Add(QueueMsgType.ProjectPublish, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.ProjectQ, "Project Publish", "Publish Project from WinProj, PWA, or SSP"));
		QueueMsgTable.Add(QueueMsgType.ProjectPublishSummary, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.ProjectQ, "Project Summary Publish", "Publish Project Summary"));
		QueueMsgTable.Add(QueueMsgType.ProjectRename, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.ProjectQ, "Rename Project", "Renames a project"));
		QueueMsgTable.Add(QueueMsgType.ProjectRestore, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.ProjectQ, "Project Restore", "Restore a Project from the Versions DB"));
		QueueMsgTable.Add(QueueMsgType.ProjectReversePublish, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.ProjectQ, "Reverse Publish Project - Obsolete", "Copies project data from published DB to working DB - Obsolete"));
		QueueMsgTable.Add(QueueMsgType.ProjectUpdate, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.ProjectQ, "SSP Project Update", "Update a Project via Server Side Projects"));
		QueueMsgTable.Add(QueueMsgType.ProjectUpdateTeam, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.ProjectQ, "SSP Update Team", "Create a Project Team via Server Side Projects"));
		QueueMsgTable.Add(QueueMsgType.PublishNotifications, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.ProjectQ, "Notifications for Publishing", "Notifications sent when a Project is Published"));
		QueueMsgTable.Add(QueueMsgType.ReportWorkflowProjectDataSync, new QueueMsgInfo(QueueMsgPriority.MediumLowPriority, QueueID.ProjectQ, "Reporting - Sync Project workflow information", "Sync project workflow information in Reporting DB"));
		QueueMsgTable.Add(QueueMsgType.QueueCleanup, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.TimesheetQ, "Queue Cleanup", "Queue Cleanup"));
		QueueMsgTable.Add(QueueMsgType.ReportingAttributeCubeSettingsSync, new QueueMsgInfo(QueueMsgPriority.MediumLowPriority, QueueID.ProjectQ, "Reporting - Cube Configuration Settings", "Transfer data to the Reporting DB when Cube Configuration Settings for a custom field are created, deleted or changed"));
		QueueMsgTable.Add(QueueMsgType.ReportingBaseCalendarSync, new QueueMsgInfo(QueueMsgPriority.MediumLowPriority, QueueID.ProjectQ, "Reporting - Base Calendar Sync", "Refresh resource capacity data in the Reporting DB when a Base Calendar is created, deleted or changed"));
		QueueMsgTable.Add(QueueMsgType.ReportingCustomFieldMetadataSync, new QueueMsgInfo(QueueMsgPriority.MediumLowPriority, QueueID.ProjectQ, "Reporting - Custom Field Sync", "Transfer data to the Reporting DB when a Custom Field is created, deleted or changed"));
		QueueMsgTable.Add(QueueMsgType.ReportingEntityUserViewRefresh, new QueueMsgInfo(QueueMsgPriority.MediumLowPriority, QueueID.ProjectQ, "Reporting - User View Refresh", "Refresh the user view for a given entity (project, task, etc) after a Custom Field is created, deleted or changed"));
		QueueMsgTable.Add(QueueMsgType.ReportingFiscalPeriodsSync, new QueueMsgInfo(QueueMsgPriority.MediumLowPriority, QueueID.TimesheetQ, "Reporting - Fiscal Periods Transfer", "Transfer date to the Reporting DB when fiscal periods are changed"));
		QueueMsgTable.Add(QueueMsgType.ReportingLookupTableSync, new QueueMsgInfo(QueueMsgPriority.MediumLowPriority, QueueID.ProjectQ, "Reporting - Lookup Table Sync", "Transfer data to the Reporting DB when a Lookup Table is created, deleted or changed"));
		QueueMsgTable.Add(QueueMsgType.ReportingProjectDelete, new QueueMsgInfo(QueueMsgPriority.MediumLowPriority, QueueID.ProjectQ, "Reporting - Project Delete", "Transfer data to the Reporting DB when a Project is deleted"));
		QueueMsgTable.Add(QueueMsgType.ReportingProjectPublish, new QueueMsgInfo(QueueMsgPriority.MediumLowPriority, QueueID.ProjectQ, "Reporting - Project Publishing", "Transfer data to the Reporting DB when a Project is published"));
		QueueMsgTable.Add(QueueMsgType.ReportingSummaryPublish, new QueueMsgInfo(QueueMsgPriority.MediumLowPriority, QueueID.ProjectQ, "Reporting - Project Summary Publishing", "Transfer some of the project data to the Reporting DB when it is saved"));
		QueueMsgTable.Add(QueueMsgType.ReportingResourcesCapacityRangeSync, new QueueMsgInfo(QueueMsgPriority.MediumLowPriority, QueueID.ProjectQ, "Reporting - Resource Capacity Range", "Refresh resource capacity data in the Reporting DB when the Reporting Resource Capacity Time Range is changed"));
		QueueMsgTable.Add(QueueMsgType.ReportingResourceSync, new QueueMsgInfo(QueueMsgPriority.MediumLowPriority, QueueID.ProjectQ, "Reporting - Resource Sync", "Transfer data to the Reporting DB when a Resource is created, deleted or changed"));
		QueueMsgTable.Add(QueueMsgType.ReportingTimesheetAdjust, new QueueMsgInfo(QueueMsgPriority.MediumLowPriority, QueueID.TimesheetQ, "Reporting - Timesheet Adjust", "Transfer data to the Reporting DB when a Timesheet is adjusted"));
		QueueMsgTable.Add(QueueMsgType.ReportingTimesheetClassSync, new QueueMsgInfo(QueueMsgPriority.MediumLowPriority, QueueID.TimesheetQ, "Reporting - Timesheet Class Sync", "Transfer data to the Reporting DB when a Timesheet Class is created or changed"));
		QueueMsgTable.Add(QueueMsgType.ReportingTimesheetDelete, new QueueMsgInfo(QueueMsgPriority.MediumLowPriority, QueueID.TimesheetQ, "Reporting - Timesheet Delete", "Propagate the Timesheet delete operation to the Reporting DB"));
		QueueMsgTable.Add(QueueMsgType.ReportingTimesheetPeriodDelete, new QueueMsgInfo(QueueMsgPriority.MediumLowPriority, QueueID.TimesheetQ, "Reporting - Timesheet Period Delete", "Propagate the Timesheet Period delete operation to the Reporting DB"));
		QueueMsgTable.Add(QueueMsgType.ReportingTimesheetPeriodSync, new QueueMsgInfo(QueueMsgPriority.MediumLowPriority, QueueID.TimesheetQ, "Reporting - Timesheet Period Sync", "Transfer data to the Reporting DB when a Timesheet Period is created or changed"));
		QueueMsgTable.Add(QueueMsgType.ReportingTimesheetSave, new QueueMsgInfo(QueueMsgPriority.MediumLowPriority, QueueID.TimesheetQ, "Reporting - Timesheet Save", "Transfer data to the Reporting DB when a Timesheet is saved"));
		QueueMsgTable.Add(QueueMsgType.ReportingTimesheetStatusSync, new QueueMsgInfo(QueueMsgPriority.MediumLowPriority, QueueID.TimesheetQ, "Reporting - Timesheet Status Sync", "Transfer data to the Reporting DB when a Timesheet Status is changed"));
		QueueMsgTable.Add(QueueMsgType.ReportingTimesheetProjectAggregation, new QueueMsgInfo(QueueMsgPriority.LowPriority, QueueID.TimesheetQ, "Reporting - Timesheet Project Aggregation", "Aggregate task level data in the Timesheet Project in Reporting database."));
		QueueMsgTable.Add(QueueMsgType.ReportingTimesheetAssignmentsUpgrade, new QueueMsgInfo(QueueMsgPriority.MediumHighPriority, QueueID.TimesheetQ, "Reporting - Timesheet Assignments Upgrade", "Used to transfer/fix timesheet assignment data during upgrade."));
		QueueMsgTable.Add(QueueMsgType.ReportingWSSSync, new QueueMsgInfo(QueueMsgPriority.MediumLowPriority, QueueID.ProjectQ, "Reporting - sync WSS data", "Sync WSS data in Reporting DB"));
		QueueMsgTable.Add(QueueMsgType.ReportingWorkflowMetadataSync, new QueueMsgInfo(QueueMsgPriority.MediumLowPriority, QueueID.ProjectQ, "Reporting - Sync workflow metadata", "Sync workflow metadata in Reporting DB"));
		QueueMsgTable.Add(QueueMsgType.ReportingSolutionCommitedDecisionSync, new QueueMsgInfo(QueueMsgPriority.MediumLowPriority, QueueID.ProjectQ, "Reporting - Sync Commited Decisions", "Sync commited decisions in Reporting DB"));
		QueueMsgTable.Add(QueueMsgType.ResourcePlanCheckIn, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.ProjectQ, "ResourcePlan CheckIn", "ResourcePlan CheckIn."));
		QueueMsgTable.Add(QueueMsgType.ResourcePlanDelete, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.ProjectQ, "ResourcePlan Delete", "ResourcePlan Delete."));
		QueueMsgTable.Add(QueueMsgType.ResourcePlanPublish, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.ProjectQ, "Resource Plan Publish", "Publishes a resource plan"));
		QueueMsgTable.Add(QueueMsgType.ResourcePlanSave, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.ProjectQ, "ResourcePlan Save", "ResourcePlan Save."));
		QueueMsgTable.Add(QueueMsgType.RestoreCategories, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.TimesheetQ, "Restore Categories", "Restore Categories from the Versions DB"));
		QueueMsgTable.Add(QueueMsgType.RestoreCustomFields, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.TimesheetQ, "Restore Custom Fields", "Restore Custom Fields from the Versions DB"));
		QueueMsgTable.Add(QueueMsgType.RestoreGlobalProject, new QueueMsgInfo(QueueMsgPriority.MediumLowPriority, QueueID.TimesheetQ, "Restore the global project", "Restore the global project from the versions database"));
		QueueMsgTable.Add(QueueMsgType.RestoreResources, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.TimesheetQ, "Restore Resources", "Restore Resources from the Versions DB"));
		QueueMsgTable.Add(QueueMsgType.RestoreSystemSettings, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.TimesheetQ, "Restore System Settings", "Restore System Settings from the Versions DB"));
		QueueMsgTable.Add(QueueMsgType.RestoreViews, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.TimesheetQ, "Restore Views", "Restore Views from the Versions DB"));
		QueueMsgTable.Add(QueueMsgType.RulesProcessAll, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.ProjectQ, "Rules - Process All", "Process all rules"));
		QueueMsgTable.Add(QueueMsgType.RulesProcessAllAutoForManager, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.ProjectQ, "Rules - AutoProcess All For Manager", "Auto-process all rules for a particular manager"));
		QueueMsgTable.Add(QueueMsgType.RulesProcessAllForManager, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.ProjectQ, "Rules - Process All For Manager", "Process all rules for a particular manager"));
		QueueMsgTable.Add(QueueMsgType.RulesProcessSingleForManager, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.ProjectQ, "Rules - Process Single For Manager", "Process a single rule for a manager"));
		QueueMsgTable.Add(QueueMsgType.StatusApproval, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.ProjectQ, "Status Approval", "Reported Actuals have been approved"));
		QueueMsgTable.Add(QueueMsgType.Timer1, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.ProjectQ, "queue internal use", "queue internal use"));
		QueueMsgTable.Add(QueueMsgType.Timer10, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.TimesheetQ, "queue internal use", "queue internal use"));
		QueueMsgTable.Add(QueueMsgType.Timer2, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.ProjectQ, "queue internal use", "queue internal use"));
		QueueMsgTable.Add(QueueMsgType.Timer3, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.ProjectQ, "queue internal use", "queue internal use"));
		QueueMsgTable.Add(QueueMsgType.Timer4, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.ProjectQ, "queue internal use", "queue internal use"));
		QueueMsgTable.Add(QueueMsgType.Timer5, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.ProjectQ, "queue internal use", "queue internal use"));
		QueueMsgTable.Add(QueueMsgType.Timer6, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.TimesheetQ, "queue internal use", "queue internal use"));
		QueueMsgTable.Add(QueueMsgType.Timer7, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.TimesheetQ, "queue internal use", "queue internal use"));
		QueueMsgTable.Add(QueueMsgType.Timer8, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.TimesheetQ, "queue internal use", "queue internal use"));
		QueueMsgTable.Add(QueueMsgType.Timer9, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.TimesheetQ, "queue internal use", "queue internal use"));
		QueueMsgTable.Add(QueueMsgType.TimerMessage, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.TimesheetQ, "queue internal use", "queue internal use"));
		QueueMsgTable.Add(QueueMsgType.TimerRzNotify, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.TimesheetQ, "queue internal use", "queue internal use"));
		QueueMsgTable.Add(QueueMsgType.TimerRzProj, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.ProjectQ, "queue internal use", "queue internal use"));
		QueueMsgTable.Add(QueueMsgType.TimerRzTS, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.TimesheetQ, "queue internal use", "queue internal use"));
		QueueMsgTable.Add(QueueMsgType.TimesheetDelete, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.TimesheetQ, "Timesheet Delete", "Delete timesheets"));
		QueueMsgTable.Add(QueueMsgType.TimesheetMessage, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.TimesheetQ, "Timesheet", "Timesheet data"));
		QueueMsgTable.Add(QueueMsgType.TimesheetRecall, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.TimesheetQ, "Timesheet Recall", "Recall a timesheet."));
		QueueMsgTable.Add(QueueMsgType.TimesheetReview, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.TimesheetQ, "Timesheet Review", "Review a timesheet."));
		QueueMsgTable.Add(QueueMsgType.TimesheetSubmit, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.TimesheetQ, "Timesheet Submit", "Submit a timesheet."));
		QueueMsgTable.Add(QueueMsgType.TimesheetUpdate, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.TimesheetQ, "Timesheet Update", "Update a timesheet."));
		QueueMsgTable.Add(QueueMsgType.TimesheetLineApproval, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.TimesheetQ, "Timesheet Line Approval", "Approvel a Project Timesheet Line."));
		QueueMsgTable.Add(QueueMsgType.ReportingSyncGlobalData, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.ProjectQ, "Synchronize RDB Global Data", "Synchronize global data with reporting databse."));
		QueueMsgTable.Add(QueueMsgType.SynchronizeMembershipForWssSite, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.ProjectQ, "Synchronize membership for a Wss workspace", "Synchronize user membership to a Wss project workspace"));
		QueueMsgTable.Add(QueueMsgType.SynchronizeSingleUserMembershipInWss, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.ProjectQ, "Synchronize single user in Wss", "Synchronize user membership to a Pwa/Wss root site and all the project workspaces"));
		QueueMsgTable.Add(QueueMsgType.ReportingRefresh, new QueueMsgInfo(QueueMsgPriority.MediumLowPriority, QueueID.ProjectQ, "Reporting Database Refresh", "Refreshes all or specific areas in the reporting database"));
		QueueMsgTable.Add(QueueMsgType.UpdateScheduledProject, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.ProjectQ, "Changelist Project Update", "Applies new changes in sequence, schedules the project and then saves the scheduled project"));
		QueueMsgTable.Add(QueueMsgType.WorkflowStartWorkflow, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.ProjectQ, "Project Create", "Starts a new workflow for a new project based on the workflow association"));
		QueueMsgTable.Add(QueueMsgType.AnalysisDelete, new QueueMsgInfo(QueueMsgPriority.MediumLowPriority, QueueID.ProjectQ, "Analysis Delete", "Analysis Delete."));
		QueueMsgTable.Add(QueueMsgType.AnalysisCreate, new QueueMsgInfo(QueueMsgPriority.MediumLowPriority, QueueID.ProjectQ, "Analysis Create", "Analysis Create."));
		QueueMsgTable.Add(QueueMsgType.AnalysisUpdate, new QueueMsgInfo(QueueMsgPriority.MediumLowPriority, QueueID.ProjectQ, "Analysis Create", "Analysis Update."));
		QueueMsgTable.Add(QueueMsgType.PlannerSolutionCreate, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.ProjectQ, "Create planner solution", "Creates a new planner solution."));
		QueueMsgTable.Add(QueueMsgType.PlannerSolutionDelete, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.ProjectQ, "Delete planner solution", "Deletes a planner solution."));
		QueueMsgTable.Add(QueueMsgType.OptimizerSolutionCreate, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.ProjectQ, "Create Optimizer Solution", "Creates an Optimizer Solution"));
		QueueMsgTable.Add(QueueMsgType.OptimizerSolutionDelete, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.ProjectQ, "Delete Optimizer Solution", "Deletes an Optimizer Solution"));
		QueueMsgTable.Add(QueueMsgType.PeriodicTasks, new QueueMsgInfo(QueueMsgPriority.LowPriority, QueueID.ProjectQ, "PeriodicTasks", "Hook for external periodic tasks"));
		QueueMsgTable.Add(QueueMsgType.PDPUpdateProjectImpacts, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.ProjectQ, "Update strategic impact values", "Updates Project Detail Pages project to drivers strategic impact values."));
		QueueMsgTable.Add(QueueMsgType.ExchangeSyncTasks, new QueueMsgInfo(QueueMsgPriority.LastPriority, QueueID.ProjectQ, "Exchange Tasks Sync", "Sync's tasks between Project Server and Exchange Server"));
		QueueMsgTable.Add(QueueMsgType.WorkflowCheckinNotify, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.ProjectQ, "Checkin Notification for Workflow", "Notify the workflow that the project has been checked in"));
		QueueMsgTable.Add(QueueMsgType.WorkflowChangeWorkflow, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.ProjectQ, "Workflow Admin", "Changes the running workflow for an existing project"));
		QueueMsgTable.Add(QueueMsgType.WorkflowCommitNotify, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.ProjectQ, "Commit Notification for Workflow", "Notify the workflow that the project has been commited in the optimizer or planner"));
		QueueMsgTable.Add(QueueMsgType.ReportingTimesheetAssignmentsRefresh, new QueueMsgInfo(QueueMsgPriority.MediumHighPriority, QueueID.TimesheetQ, "Reporting - Timesheet Assignments Refresh", "Used to transfer/fix timesheet assignment data during Epm refresh."));
		QueueMsgTable.Add(QueueMsgType.AddSingleUserMembershipInWss, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.ProjectQ, "Add single user in Wss", "Adds single user membership to a Pwa/Wss root site and all the project workspaces"));
		QueueMsgTable.Add(QueueMsgType.DeleteSingleUserMembershipInWss, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.ProjectQ, "Delete single user in Wss", "Deletes single user membership to a Pwa/Wss root site and all the project workspaces"));
		QueueMsgTable.Add(QueueMsgType.TimeSheetUpdateResourceNonWorkingTime, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.TimesheetQ, "Update Resource Non Working Time", "Asynchronous update for the non working time of a resource"));
		QueueMsgTable.Add(QueueMsgType.SyncProjectEnterpriseEntities, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.ProjectQ, "Sync Project Enterprise Entities", "Sync the enterprise entities properties that the project used, schedules the project and saves it"));
		QueueMsgTable.Add(QueueMsgType.ExchangeCalOofSync, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.ProjectQ, "Exchange Calendar Out Of Office Sync", "Sync user's Exchange Server Calendar Out Of Office time."));
		QueueMsgTable.Add(QueueMsgType.PreparePSPermissionSynchronization, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.ProjectQ, "Prepare ProjectServer Permissions Synchronization", "Prepares synchronization information for synchronization permissions from Project Server to SharePoint"));
		QueueMsgTable.Add(QueueMsgType.PSPermissionSynchronizePWASite, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.ProjectQ, "Synchronize ProjectServer Permissions to Project Web App", "Synchronizes global permissions to Project Web App"));
		QueueMsgTable.Add(QueueMsgType.PSPermissionSynchronizeProjectSite, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.ProjectQ, "Synchronize ProjectServer Permissions to Project Site", "Synchronizes category permissions to the respective Project Site"));
		QueueMsgTable.Add(QueueMsgType.PreparePSProjectPermissionSynchronization, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.ProjectQ, "Prepare ProjectServer Permissions Synchronization For Projects", "Prepares synchronization information for synchronization projects permissions from Project Server to SharePoint"));
		QueueMsgTable.Add(QueueMsgType.ScheduleWebPartSave, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.ProjectQ, "Project Save from Schedule Webpart", "Project Save from Schedule Webpart"));
		QueueMsgTable.Add(QueueMsgType.ProjectImportTaskList, new QueueMsgInfo(QueueMsgPriority.MediumLowPriority, QueueID.ProjectQ, "Import a Task List as a Project", "Imports a task list from SharePoint into Project Server"));
		QueueMsgTable.Add(QueueMsgType.TimesheetUpdateSRAForResource, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.TimesheetQ, "Updates Timesheet SRAs", "Updates the SRA for a resource with his/her Timesheet Data"));
		QueueMsgTable.Add(QueueMsgType.ActiveMonitorCheck, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.ProjectQ, "Queue Active Monitor Check", "Empty message used to probe the health of the queue system"));
		QueueMsgTable.Add(QueueMsgType.ManagedModeTaskSynchronization, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.ProjectQ, "Managed Mode Task Synchronization for Project Publish", "Synchronizes tasks to a SharePoint List"));
		QueueMsgTable.Add(QueueMsgType.ResourcePlanMigrate, new QueueMsgInfo(QueueMsgPriority.StandardPriority, QueueID.ProjectQ, "Migrate Resource Plan", "Migrates the resource plan for a project"));
		QueueMsgTable.Add(QueueMsgType.ReportingWSSIssueSync, new QueueMsgInfo(QueueMsgPriority.MediumLowPriority, QueueID.ProjectQ, "Reporting - sync WSS Issue data", "Sync WSS Issue data in Reporting DB"));
		QueueMsgTable.Add(QueueMsgType.ReportingWSSRiskSync, new QueueMsgInfo(QueueMsgPriority.MediumLowPriority, QueueID.ProjectQ, "Reporting - sync WSS Risk data", "Sync WSS Risk data in Reporting DB"));
		QueueMsgTable.Add(QueueMsgType.ReportingWSSDocSync, new QueueMsgInfo(QueueMsgPriority.MediumLowPriority, QueueID.ProjectQ, "Reporting - sync WSS Document data", "Sync WSS Document data in Reporting DB"));
		QueueMsgTable.Add(QueueMsgType.ReportingWSSDeliverableSync, new QueueMsgInfo(QueueMsgPriority.MediumLowPriority, QueueID.ProjectQ, "Reporting - sync WSS Deliverable data", "Sync WSS Deliverable data in Reporting DB"));
	}
}
