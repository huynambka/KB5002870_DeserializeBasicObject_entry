using System;

namespace Microsoft.Office.Project.Server.Library;

public class PSEventNameMap
{
	private static readonly string[] _sourceNames = new string[228]
	{
		"Admin", "Admin", "Admin", "Admin", "Admin", "Admin", "WssInterop", "WssInterop", "", "",
		"Admin", "Admin", "Admin", "Admin", "Admin", "Admin", "Calendar", "Calendar", "Calendar", "Calendar",
		"Calendar", "Calendar", "Calendar", "Calendar", "Calendar", "Calendar", "CustomFields", "CustomFields", "CustomFields", "CustomFields",
		"CustomFields", "CustomFields", "CustomFields", "CustomFields", "CustomFields", "CustomFields", "LookupTable", "LookupTable", "LookupTable", "LookupTable",
		"LookupTable", "LookupTable", "LookupTable", "LookupTable", "LookupTable", "LookupTable", "Project", "Project", "Project", "Project",
		"Project", "Project", "Project", "Project", "Project", "Project", "Project", "Project", "Project", "Project",
		"Project", "Reporting", "Reporting", "Reporting", "Reporting", "Reporting", "Reporting", "Reporting", "Reporting", "Reporting",
		"Reporting", "Reporting", "Reporting", "Reporting", "Reporting", "Reporting", "Reporting", "Reporting", "Reporting", "Reporting",
		"Reporting", "Reporting", "Reporting", "Reporting", "Reporting", "Reporting", "Reporting", "Reporting", "Reporting", "Resource",
		"Resource", "Resource", "Resource", "Resource", "Resource", "Resource", "Resource", "Resource", "Resource", "Resource",
		"Resource", "Resource", "Resource", "Resource", "Resource", "Security", "Security", "Security", "Security", "Security",
		"Security", "Security", "Security", "Security", "Security", "Security", "Security", "Security", "Security", "Security",
		"Security", "Security", "Security", "Security", "Security", "StatusReports", "StatusReports", "StatusReports", "StatusReports", "StatusReports",
		"StatusReports", "StatusReports", "StatusReports", "Statusing", "Statusing", "Statusing", "Statusing", "Statusing", "Statusing", "Statusing",
		"Statusing", "Statusing", "Statusing", "Statusing", "Statusing", "Statusing", "Statusing", "Statusing", "Statusing", "Statusing",
		"Statusing", "Notifications", "Notifications", "Rules", "Rules", "Rules", "Rules", "Rules", "Rules", "Rules",
		"Rules", "Timesheet", "Timesheet", "Timesheet", "Timesheet", "Timesheet", "Timesheet", "Timesheet", "Timesheet", "Timesheet",
		"Timesheet", "Timesheet", "Timesheet", "Timesheet", "Timesheet", "CubeAdmin", "CubeAdmin", "Project", "Project", "Project",
		"Project", "Project", "Project", "CubeAdmin", "Security", "Security", "Security", "Security", "Security", "Security",
		"Project", "Project", "Optimizer", "Optimizer", "Reporting", "Workflow", "UserDelegation", "UserDelegation", "UserDelegation", "UserDelegation",
		"UserDelegation", "UserDelegation", "UserDelegation", "UserDelegation", "UserDelegation", "UserDelegation", "Project", "Project", "Reporting", "Reporting",
		"Reporting", "Reporting", "Reporting", "Reporting", "Reporting", "Reporting", "Reporting", "Workflow", "Workflow", "Workflow",
		"Workflow", "Workflow", "ResourcePlan", "ResourcePlan", "Project", "Project", "Project", "Project"
	};

	private static readonly string[] _eventNames = new string[228]
	{
		"ReportingPeriodUpdated", "ReportingPeriodUpdating", "LineClassUpdated", "LineClassUpdating", "StatusReportsDeleted", "StatusReportsDeleting", "WssWorkspaceCreated", "WssWorkspaceCreating", "", "",
		"AdSyncERPSynchronized", "AdSyncERPSynchronizing", "AdSyncGroupSynchronized", "AdSyncGroupSynchronizing", "AdSyncGroupsSynchronized", "AdSyncGroupsSynchronizing", "Created", "Creating", "Deleted", "Deleting",
		"Changed", "Changing", "CheckedOut", "CheckingOut", "CheckedIn", "CheckingIn", "Created", "Creating", "Deleted", "Deleting",
		"Updated", "Updating", "CheckedOut", "CheckingOut", "CheckedIn", "CheckingIn", "Created", "Creating", "Deleted", "Deleting",
		"Updated", "Updating", "CheckedOut", "CheckingOut", "CheckedIn", "CheckingIn", "Created", "Creating", "Deleted", "Deleting",
		"Saved", "CheckIn", "SaveFailed", "Published", "Publishing", "WssWorkspaceAddressUpdated", "WssWorkspaceAddressUpdating", "WssWorkspaceAddressDeleted", "WssWorkspaceAddressDeleting", "ActivityUpgraded",
		"ActivityUpgrading", "ResourceCapacitiesChanged", "CustomFieldCreated", "CustomFieldChanged", "CustomFieldDeleted", "UserViewChanged", "FiscalPeriodChanged", "FiscalPeriodDeleted", "LookupTableCreated", "LookupTableChanged",
		"LookupTableDeleted", "ProjectCreated", "ProjectChanged", "ProjectDeleted", "ResourceCapacityTimeRangeChanged", "ResourceCreated", "ResourceChanged", "ResourceDeleted", "TimesheetSaved", "TimesheetAdjusted",
		"TimesheetDeleted", "TimesheetClassChanged", "TimesheetPeriodCreated", "TimesheetPeriodChanged", "TimesheetPeriodDeleted", "TimesheetStatusChanged", "ProjectWorkspaceCreated", "ProjectWorkspaceChanged", "ProjectWorkspaceDeleted", "Created",
		"Creating", "Deleted", "Deleting", "Deactivated", "Deactivating", "Changed", "Changing", "Activated", "Activating", "CheckedOut",
		"CheckingOut", "CheckedIn", "CheckingIn", "SetAuthorization", "SettingAuthorization", "OrganizationalPermissionsUpdated", "OrganizationalPermissionsUpdating", "GroupDeleted", "GroupDeleting", "GroupCreated",
		"GroupCreating", "GroupUpdated", "GroupUpdating", "CategoryDeleted", "CategoryDeleting", "CategoryCreated", "CategoryCreating", "CategoryUpdated", "CategoryUpdating", "TemplateCreated",
		"TemplateCreating", "TemplateUpdated", "TemplateUpdating", "TemplateDeleted", "TemplateDeleting", "RequestCreated", "RequestCreating", "RequestUpdated", "RequestUpdating", "ResponseCreated",
		"ResponseCreating", "ResponseUpdated", "ResponseUpdating", "Applied", "Applying", "HistoryDeleted", "HistoryDeleting", "StatusUpdated", "StatusUpdating", "StatusSubmitted",
		"StatusSubmiting", "AssignmentDeleted", "AssignmentDeleting", "AssignmentDelegated", "AssignmentDelegating", "TaskCreated", "TaskCreating", "AssignmentWorkDataSet", "AssignmentWorkDataSetting", "ApprovalsUpdated",
		"ApprovalsUpdating", "Sent", "Sending", "Created", "Creating", "Deleted", "Deleting", "Copied", "Copying", "Processed",
		"Processing", "Created", "Creating", "Deleted", "Deleting", "Updated", "Updating", "Submitted", "Submitting", "Recalled",
		"Recalling", "Reviewed", "Reviewing", "LineApproved", "LineApproving", "CubeBuilt", "CubeBuilding", "Updated", "Updating", "Added",
		"Adding", "EntitiesDeleted", "EntitiesDeleting", "CubeProcessed", "ProjectCategoryCreated", "ProjectCategoryCreating", "ProjectCategoryUpdated", "ProjectCategoryUpdating", "ProjectCategoryDeleted", "ProjectCategoryDeleting",
		"UpdatedScheduledProject", "UpdatingScheduledProject", "PlannerSolutionCommitted", "OptimizerSolutionCommitted", "TimesheetProjectAggregated", "Running", "Activated", "Activating", "Changed", "Changing",
		"Deactivated", "Deactivating", "Created", "Creating", "Deleted", "Deleting", "SummaryPublished", "SummaryPublishing", "WorkflowPhaseUpdated", "WorkflowPhaseDeleted",
		"WorkflowStageUpdated", "WorkflowStageDeleted", "EnterpriseProjectTypeUpdated", "EnterpriseProjectTypeDeleted", "ProjectWorkflowInformationChanged", "ProjectSummaryChanged", "CommittedSolutionDecisionChanged", "ProjectTypeChanging", "ProjectTypeChanged", "StageEntered",
		"Started", "Completed", "ResourcePlanPublished", "ResourcePlanPublishing", "SyncedProjectEnterpriseEntities", "SyncingProjectEnterpriseEntities", "UpdatedPwaProject", "UpdatingPwaProject"
	};

	public static string GetSourceName(PSEventID id)
	{
		if ((int)id >= _sourceNames.Length || string.IsNullOrEmpty(_sourceNames[(int)id]))
		{
			throw new ArgumentOutOfRangeException("id");
		}
		return _sourceNames[(int)id];
	}

	public static string GetEventName(PSEventID id)
	{
		if ((int)id >= _eventNames.Length || string.IsNullOrEmpty(_eventNames[(int)id]))
		{
			throw new ArgumentOutOfRangeException("id");
		}
		return _eventNames[(int)id];
	}
}
