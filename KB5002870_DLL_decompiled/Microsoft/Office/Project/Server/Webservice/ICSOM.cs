using System;
using System.ServiceModel;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Webservice;

[WebServiceClass("CSOM")]
public interface ICSOM
{
	[BusinessObjectName("Calendar")]
	[PWAWebMethod("Checks out specified calendars", "ManageEnterpriseCalendars")]
	void CheckOutCalendars(Guid[] array);

	[BusinessObjectName("Calendar")]
	[PWAWebMethod("Checks in specified calendars", "CustomPermissions")]
	void CheckInCalendars(Guid[] array, bool force);

	[BusinessObjectName("Calendar")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("Allows creation of new calendars.", "ManageEnterpriseCalendars")]
	void CreateCalendars(CalendarDataSet calendarDataSet, bool validateOnly, bool autoCheckIn);

	[BusinessObjectName("Calendar")]
	[PWAWebMethod("Allows deleting existing calendars.", "ManageEnterpriseCalendars")]
	void DeleteCalendars(Guid[] calendarGuids);

	[BusinessObjectName("Calendar")]
	[PWAWebMethod("Returns enterprise calendars", "CustomPermissions", IsReadOnlySafeMethod = true)]
	CalendarDataSet ReadCalendarsForCurrentUser(string filterXml);

	[BusinessObjectName("Calendar")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("Allows adding, modifiying, or deleting calendars.", "ManageEnterpriseCalendars")]
	void UpdateCalendars(CalendarDataSet calendarDataSet, bool validateOnly, bool autoCheckIn);

	[BusinessObjectName("CustomFields")]
	[PWAWebMethod("Checks out specified custom fields", "ManageEnterpriseCustomFields")]
	void CheckOutCustomFields(Guid[] array);

	[BusinessObjectName("CustomFields")]
	[PWAWebMethod("Checks in specified custom fields", "CustomPermissions")]
	void CheckInCustomFields(Guid[] array, bool force);

	[BusinessObjectName("CustomFields")]
	[PWAWebMethod("Returns Custom Field definitions", true, new string[] { "CustomPermissions" }, IsReadOnlySafeMethod = true)]
	CustomFieldDataSet ReadCustomFieldsByProjectUidList(Guid[] projectUids);

	[BusinessObjectName("CustomFields")]
	[PWAWebMethod("Returns definitions of Custom Fields belong to resources a user has permissions", true, new string[] { "CustomPermissions" }, IsReadOnlySafeMethod = true)]
	CustomFieldDataSet ReadCustomFieldsByResoucesResCanView();

	[BusinessObjectName("CustomFields")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("Can Create or Delete custom fields, as well as make certain modifications to existing custom fields", "ManageEnterpriseCustomFields")]
	void UpdateCustomFields(CustomFieldDataSet cfds, bool validateOnly, bool autoCheckIn);

	[BusinessObjectName("CustomFields")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("Can Create or Delete custom fields, as well as make certain modifications to existing custom fields using language dependent formulae", "ManageEnterpriseCustomFields")]
	void UpdateCustomFields2(CustomFieldDataSet cfds, bool validateOnly, bool autoCheckIn);

	[BusinessObjectName("Admin")]
	[PWAWebMethod("This call is used to create event handlers association records.", false, new string[] { "ManageServerEvents" }, IsReadOnlySafeMethod = true)]
	EventsDataSet ReadEventsList();

	[BusinessObjectName("Admin")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("Returns a list of the currently registered events.", false, new string[] { "ManageServerEvents" })]
	void CreateEventHandlerAssociations(EventHandlersDataSet eventHandlers);

	[BusinessObjectName("Admin")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("This call is used to update Event Handler association records.", false, new string[] { "ManageServerEvents" })]
	void UpdateEventHandlerAssociations(EventHandlersDataSet eventHandlers);

	[BusinessObjectName("Admin")]
	[PWAWebMethod("This call returns a specific event handler association", false, new string[] { "ManageServerEvents" }, IsReadOnlySafeMethod = true)]
	EventHandlersDataSet ReadEventHandlerAssociation(Guid eventHandlerUid);

	[BusinessObjectName("Admin")]
	[PWAWebMethod("This call returns all the event handler association records for a given event.", false, new string[] { "ManageServerEvents" }, IsReadOnlySafeMethod = true)]
	EventHandlersDataSet ReadEventHandlerAssociations();

	[BusinessObjectName("Admin")]
	[PWAWebMethod("This call is used to delete the event handler association records.", false, new string[] { "ManageServerEvents" })]
	void DeleteEventHandlerAssociations(Guid[] eventHandlerUids);

	[BusinessObjectName("LookupTable")]
	[PWAWebMethod("Checks out specified lookup tables", "ManageEnterpriseCustomFields")]
	void CheckOutLookupTables(Guid[] array);

	[BusinessObjectName("LookupTable")]
	[PWAWebMethod("Checks in specified lookup tables", "CustomPermissions")]
	void CheckInLookupTables(Guid[] array, bool force);

	[BusinessObjectName("LookupTable")]
	[PWAWebMethod("Returns Lookup Table and the corresponding Code Mask.", true, new string[] { "CustomPermissions" }, IsReadOnlySafeMethod = true)]
	LookupTableDataSet ReadLookupTablesByProjectUidList(Guid[] projectUids, int language);

	[BusinessObjectName("LookupTable")]
	[PWAWebMethod("Returns Lookup Table belongs to all resource user has permissions and the corresponding Code Mask.", true, new string[] { "CustomPermissions" }, IsReadOnlySafeMethod = true)]
	LookupTableDataSet ReadLookupTablesByResourcesResCanView(int language);

	[BusinessObjectName("LookupTable")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("Allows Creation, Updating and Deletion of LookupTables and their corresponding Code Masks.", "ManageEnterpriseCustomFields")]
	void UpdateLookupTables(LookupTableDataSet ltds, bool validateOnly, bool autoCheckIn, int language);

	[BusinessObjectName("Admin", "GetUsedWorkspacesIds")]
	[PWAWebMethod("Retrieves the IDs of the webs that are already used as workspaces in the current site collection", "LogOn")]
	Guid[] AdminGetUsedWorkspacesIds();

	[BusinessObjectName("Project", "CheckOutProject")]
	[PSIBlockedInVisibility("projectUid")]
	[PWAWebMethod("Check out project.", "CustomPermissions")]
	void ProjectCheckOutProject(Guid projectUid, Guid sessionUid, string sessionDescription);

	[BusinessObjectName("Project", "QueueCheckInProject")]
	[PWAWebMethod("Check in project.", "CustomPermissions")]
	void ProjectQueueCheckInProject(Guid jobUid, Guid projectUid, bool force, Guid sessionUid, string sessionDescription);

	[BusinessObjectName("Project", "QueueCreateProject_WithoutRequiredCF")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("Creates existing project entities.", "CustomPermissions")]
	void ProjectQueueCreateProject(Guid jobUid, ProjectDataSet dataset, bool validateOnly);

	[BusinessObjectName("Project", "QueueCreateProjectAndCheckOut_WithoutRequiredCF")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("Creates existing project entities and keeps project checked out.", "CustomPermissions")]
	void ProjectQueueCreateProjectAndCheckOut(Guid jobUid, Guid sessionUid, string sessionDescription, ProjectDataSet dataset, bool validateOnly);

	[BusinessObjectName("Project", "QueueDeleteProjects")]
	[PWAWebMethod("Deletes the specified projects", "CustomPermissions")]
	void ProjectQueueDeleteProjects(Guid jobUid, bool deleteWSS, Guid[] projectUids, bool deleteBoth);

	[BusinessObjectName("Project", "QueuePublish")]
	[PWAWebMethod("Put a publish message in the queue", "CustomPermissions")]
	ProjectRelationsDataSet ProjectQueuePublish(Guid jobUid, Guid projectUid, bool fullPublish, string WssURL);

	[BusinessObjectName("Project", "QueuePublishSummary")]
	[PWAWebMethod("Put a summary publish message in the queue", "CustomPermissions")]
	ProjectRelationsDataSet ProjectQueuePublishSummary(Guid jobUid, Guid projectUid);

	[BusinessObjectName("Project", "QueueUpdateProject_WithoutRequiredCF")]
	[InProcessInvocationRequiresSerialization]
	[PSIBlockedInVisibility("dataset")]
	[PWAWebMethod("Update existing projects and related entities. Explicitly DOES NOT include creation or deletion of entities.", "CustomPermissions")]
	void ProjectQueueUpdateProject(Guid jobUid, Guid sessionUid, ProjectDataSet dataset, bool validateOnly);

	[BusinessObjectName("Project", "QueueUpdateProject2_WithoutRequiredCF")]
	[InProcessInvocationRequiresSerialization]
	[PSIBlockedInVisibility("dataset")]
	[PWAWebMethod("Update existing projects and related entities. Goes through the PCS for scheduling and DOES allow adding and removing entities.", "CustomPermissions")]
	void ProjectQueueUpdateProject2(Guid jobUid, Guid sessionUid, ProjectDataSet dataset, bool validateOnly);

	[BusinessObjectName("Project", "QueueUpdateProjectTeam")]
	[InProcessInvocationRequiresSerialization]
	[PSIBlockedInVisibility("projectUid")]
	[PWAWebMethod("Update existing project team.", "CustomPermissions")]
	void ProjectQueueUpdateProjectTeam(Guid JobUid, Guid sessionUid, Guid projectUid, ProjectTeamDataSet dataset);

	[BusinessObjectName("Project", "ReadProjectForCSOM")]
	[PWAWebMethod("Returns information about a project and its associated entities.", "CustomPermissions", IsReadOnlySafeMethod = true)]
	ProjectDataSet ProjectReadProject(Guid projectUid, DataStoreEnum dataStore);

	[BusinessObjectName("Project", "ReadProjects")]
	[PWAWebMethod("Returns information about a set of projects and their associated entities.", "CustomPermissions", IsReadOnlySafeMethod = true)]
	ProjectDataSet ProjectReadProjects(Guid[] projectUids, DataStoreEnum dataStore);

	[BusinessObjectName("Project", "ReadProjectSummariesWithFilter")]
	[PWAWebMethod("Reads summaries for specified Projects", "LogOn", IsReadOnlySafeMethod = true)]
	void ProjectReadProjectSummariesWithFilter(out ProjectDataSet draftProjects, out ProjectDataSet publishedProjects, Guid[] projectUids, Microsoft.Office.Project.Server.Library.Project.ProjectType[] projectTypes, DataStoreEnum[] stores, string filterXml);

	[BusinessObjectName("Project", "QueueImportTaskLists")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("Import the given SPLists as new visibility-mode projects.", "NewProject", IsReadOnlySafeMethod = false)]
	ImportResult[] QueueImportTaskLists(TaskListImportInfo[] taskListImportInfo);

	[BusinessObjectName("Project", "QueueUpdatePDPProjectVisibilityMode")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("Updates project when in Visibility mode.", "CustomPermissions")]
	void QueueUpdatePDPProjectVisibilityMode(Guid jobUid, Guid projectUid, ProjectDataSet dataset);

	[BusinessObjectName("Project", "ReadDeletedAssignments")]
	[PWAWebMethod("Read all assignments deleted after a specified date", false, new string[] { "LogOn" }, IsReadOnlySafeMethod = true)]
	DeletedAssignmentsDataSet ReadDeletedAssignments(DateTime deletedDate);

	[BusinessObjectName("WorkflowActivities", "CreateProjectFromListItem")]
	[PWAWebMethod("CreateProjectFromListItem", "NewProject")]
	CreateProjectFromListItemResultInfo CreateProjectFromListItem(Guid webId, Guid listId, int itemId, Guid eptId);

	[BusinessObjectName("WorkflowActivities", "UpdateIdeaListItemStatus")]
	[PWAWebMethod("UpdateIdeaListItemStatus", "CustomPermissions")]
	void UpdateIdeaListItemStatus(Guid projectId, string status);

	[BusinessObjectName("WorkflowActivities", "ReadProjectProperty")]
	[PWAWebMethod("ReadProjectProperty", "CustomPermissions", IsReadOnlySafeMethod = true)]
	[ServiceKnownType(typeof(object[]))]
	object ReadProjectProperty(Guid projectId, string propertyName, Guid mdPropUid);

	[BusinessObjectName("WorkflowActivities", "EnterProjectStage")]
	[PWAWebMethod("EnterProjectStage", "ManageWorkflow", InProcPermissions = new string[] { "CustomPermissions" })]
	void EnterProjectStage(Guid projectId, Guid stageId);

	[BusinessObjectName("WorkflowActivities", "UpdateProjectStageStatus")]
	[PWAWebMethod("UpdateProjectStageStatus", "CustomPermissions")]
	void UpdateProjectStageStatus(Guid projectId, Guid stageId, string statusInformation, int stageStatusValue, bool append);

	[BusinessObjectName("WorkflowActivities", "ReadyToLeaveProjectStage")]
	[PWAWebMethod("ReadyToLeaveProjectStage", "ManageWorkflow", IsReadOnlySafeMethod = true, InProcPermissions = new string[] { "CustomPermissions" })]
	int ReadyToLeaveProjectStage(Guid projectId);

	[BusinessObjectName("WorkflowActivities", "LeaveProjectStage")]
	[PWAWebMethod("LeaveProjectStage", "ManageWorkflow", InProcPermissions = new string[] { "CustomPermissions" })]
	void LeaveProjectStage(Guid projectId, bool bUseWorkflowCompleted);

	[BusinessObjectName("WorkflowActivities", "UpdateProjectProperty")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("UpdateProjectProperty", "CustomPermissions")]
	[ServiceKnownType(typeof(ProjectPropertyValues))]
	void UpdateProjectProperty(Guid projectId, string propertyName, Guid mdPropUid, object propertyValue, Guid jobUid);

	[BusinessObjectName("Security", "LinkResourceWithUser")]
	[PWAWebMethod("LinkResourceWithUser", "ManageUsersAndGroups")]
	void SecurityLinkResourceWithUser(Guid resUid, string account);

	[BusinessObjectName("UserDelegation", "ActivateDelegation")]
	[PWAWebMethod("ActivateDelegation", "CustomPermissions")]
	void UserDelegationActivateDelegation(Guid delegationUid);

	[BusinessObjectName("UserDelegation", "DeactivateDelegation")]
	[PWAWebMethod("DeactivateDelegation", "CustomPermissions")]
	void UserDelegationDeactivateDelegation(Guid resUid);

	[BusinessObjectName("QueueSystem")]
	[PWAWebMethod("CancelJobAndCorrelation", "ManageQueue")]
	void CancelJobAndCorrelation(Guid jobUID, bool cancelSendIncompleteJobs);

	[BusinessObjectName("QueueSystem")]
	[PWAWebMethod("Get status of a list of jobs", "CustomPermissions", IsReadOnlySafeMethod = true)]
	QueueStatusDataSet ReadJobStatusSimple(Guid[] jobUIDs, bool includeWaitTime);

	[BusinessObjectName("QueueSystem")]
	[PWAWebMethod("Get status of all jobs for given projects", "CustomPermissions", IsReadOnlySafeMethod = true)]
	QueueStatusDataSet ReadProjectJobStatus(Guid[] projectGUIDs, QueueConstants.QueueMsgType[] messageTypes, QueueConstants.JobState[] JobCompletionStates, DateTime fromDate, DateTime toDate, int maxRows, bool includeWaitTime, QueueConstants.SortColumn sortColumn, QueueConstants.SortOrder sortOrder);

	[BusinessObjectName("ResourcePlan")]
	[PWAWebMethod("Checks out specified resource plans", "CustomPermissions")]
	void CheckOutResourcePlans(Guid[] projectUids);

	[BusinessObjectName("ResourcePlan")]
	[PWAWebMethod("Checks in specified resource plans", "CustomPermissions")]
	void QueueCheckInResourcePlans(Guid[] projectUids, bool force, Guid[] jobUids);

	[BusinessObjectName("ResourcePlan")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("Allows creation of new resource plans", "CustomPermissions")]
	void QueueCreateResourcePlan(Guid projectUid, ResourcePlanDataSet rpds, bool timephasedFTE, bool autoCheckIn, Guid jobUid);

	[BusinessObjectName("ResourcePlan")]
	[PWAWebMethod("Reads resource plan data", "CustomPermissions", IsReadOnlySafeMethod = true)]
	ResourcePlanDataSet ReadResourcePlan(string filter, Guid projectUid, DateTime startDate, DateTime endDate, short timeScale, bool timephasedFTE, bool autoCheckOut);

	[BusinessObjectName("ResourcePlan")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("Allows update and deletion of existing resource plans, as well as creation of new ones", "CustomPermissions")]
	void QueueUpdateResourcePlan(Guid projectUid, ResourcePlanDataSet rpds, bool timephasedFTE, bool autoCheckIn, Guid jobUid);

	[BusinessObjectName("ResourcePlan")]
	[PWAWebMethod("Allows deletion of existing resource plans", "CustomPermissions")]
	void QueueDeleteResourcePlan(Guid[] projectUids, Guid[] jobUids);

	[BusinessObjectName("ResourcePlan")]
	[PWAWebMethod("Allows publishing of existing resource plans", "CustomPermissions")]
	void QueuePublishResourcePlan(Guid projectUid, Guid jobUid);

	[BusinessObjectName("ResourcePlan")]
	[PWAWebMethod("ResourcePlanExists", "CustomPermissions", IsReadOnlySafeMethod = true)]
	Microsoft.Office.Project.Server.Library.ResourcePlan.ResPlanStatus ReadResourcePlanStatus(Guid projectUid);

	[BusinessObjectName("Resource")]
	[PWAWebMethod("Checks Resources Out", "CustomPermissions")]
	void CheckOutResources(Guid[] array);

	[BusinessObjectName("Resource")]
	[PWAWebMethod("Checks in specified resources", "CustomPermissions")]
	void CheckInResources(Guid[] array, bool force);

	[BusinessObjectName("Resource")]
	[PWAWebMethod("Returns resource and user data", "CustomPermissions", IsReadOnlySafeMethod = true)]
	ResourceDataSet ReadResourcesByProjectUidList(Guid[] projectUids, string xmlFilter);

	[BusinessObjectName("Resource")]
	[PWAWebMethod("Returns true if new stored procedure is installed, and result will contain the matching resource", "CustomPermissions", IsReadOnlySafeMethod = true)]
	bool ReadResourceByLoginName(string loginName, Guid projectUid, out ResourceDataSet result);

	[BusinessObjectName("Resource")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("Allows creation of new resources/users.", true, new string[] { "NewResource", "ManageUsersAndGroups" })]
	ResourceDataSet CreateResources(ResourceDataSet rds, bool validateOnly, bool autoCheckIn, bool validateRequiredCustomFields);

	[BusinessObjectName("Resource")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("Allows updating and deleting existing resources/users, as well as creation of new ones.", "CustomPermissions")]
	ResourceDataSet UpdateResources(ResourceDataSet rds, bool validateOnly, bool autoCheckIn, bool validateRequiredCFs);

	[BusinessObjectName("Resource")]
	[PWAWebMethod("Allows deleting existing resources/users", "CleanupProjectServerDatabase")]
	void DeleteResources(Guid[] arrayRes, string deletionComment);

	[BusinessObjectName("Statusing")]
	[PWAWebMethod("Creates a new saved task with the given name, under the given project and summary task, with the given start/end dates or total amount of work.", "CustomPermissions")]
	void CreateNewAssignmentWithWork(string sName, Guid projGuid, Guid taskGuid, Guid assnGuid, Guid sumTaskGuid, DateTime dtStart, DateTime dtFinish, double actWork, bool fMilestone, bool fAddToTimesheet, bool fSubmit, string sComment);

	[BusinessObjectName("Statusing", "CreateNewAssignmentWithWork2")]
	[PWAWebMethod("Creates a new saved task for the specified resource with the given name, under the given project and summary task, with the given start/end dates or total amount of work.", "StatusBrokerPermission")]
	void StatusingCreateNewAssignmentWithWorkForResource(Guid resGuid, string sName, Guid projGuid, Guid taskGuid, Guid assnGuid, Guid sumTaskGuid, DateTime dtStart, DateTime dtFinish, double actWork, bool fMilestone, bool fAddToTimesheet, bool fSubmit, string sComment);

	[BusinessObjectName("Statusing", "ReadAssignmentHistoryForResource")]
	[PWAWebMethod("Returns a dataset containing the transaction history of a given assignment, task, or transaction id.", "StatusBrokerPermission", IsReadOnlySafeMethod = true)]
	AssnHistoryDataSet ReadAssignmentHistoryForResource(Guid itemid, AssnHistoryItemType itemtype, Guid resourceId);

	[BusinessObjectName("Statusing")]
	[PWAWebMethod("Gets Statusing data for the current user.  Pass in a guid of a specific assignment, or Guid.Empty for all assignments the current resource owns.", "CustomPermissions", IsReadOnlySafeMethod = true)]
	StatusingDataSet ReadStatus(Guid assnid, DateTime mindate, DateTime maxdate);

	[BusinessObjectName("Statusing")]
	[PWAWebMethod("Gets Statusing data for a specified user.  Pass in a guid of a specific assignment, or Guid.Empty for all assignments the given resource owns.", "StatusBrokerPermission", IsReadOnlySafeMethod = true)]
	StatusingDataSet ReadStatusForResource(Guid resid, Guid assnid, DateTime mindate, DateTime maxdate);

	[BusinessObjectName("Statusing")]
	[PWAWebMethod("Gets Statusing data for the specified resources.", "StatusBrokerPermission", IsReadOnlySafeMethod = true)]
	StatusingDataSet ReadStatusForResources(Guid[] resourceIds);

	[BusinessObjectName("Statusing")]
	[PWAWebMethod("Submits modified saved assignments to the PM for approval for a given resource.  Pass in null to submit all changed assignments, or an array of specific assignments to submit.", "StatusBrokerPermission")]
	void SubmitStatusForResource(Guid resid, Guid[] updateGuids, string comment);

	[BusinessObjectName("Statusing")]
	[PWAWebMethod("Submits modified saved assignments to the PM for approval.  Pass in null to submit all changed assignments, or an array of specific assignments to submit.", "CustomPermissions")]
	void SubmitStatus(Guid[] updateGuids, string comment);

	[BusinessObjectName("Statusing")]
	[PWAWebMethod("Gets a DataSet containing the timephased actuals for a given assignment between the two dates (clipped to the assignment interval, which is specified in minutes).", "CustomPermissions", IsReadOnlySafeMethod = true)]
	StatusingTimephasedActualsDataSet ReadStatusTimephasedData(Guid projid, Guid assnid, DateTime start, DateTime end, long intervalInMinutes);

	[BusinessObjectName("Statusing")]
	[PWAWebMethod("Applies changes to saved assignments based on an xml delta of those changes and optionally submits those assignments.", "LogOn")]
	void UpdateStatus(string changexml);

	[BusinessObjectName("TimeSheet")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("Create a timesheet", "CustomPermissions")]
	void CreateTimesheet(TimesheetDataSet dsDelta, TimesheetEnum.PreloadType preloadType);

	[BusinessObjectName("TimeSheet")]
	[PWAWebMethod("Validate and populate a timesheet line and also preload actuals", "CustomPermissions")]
	void PrepareTimesheetLine(Guid tsUID, ref TimesheetDataSet dsDelta, Guid[] tlsNeedFill);

	[BusinessObjectName("TimeSheet")]
	[PWAWebMethod("Delete timesheets.", "CustomPermissions")]
	void QueueDeleteTimesheet(Guid jobUID, Guid tsUID);

	[BusinessObjectName("TimeSheet")]
	[PWAWebMethod("Submit a timesheet", "CustomPermissions")]
	void QueueSubmitTimesheet(Guid jobUID, Guid tsUID, Guid approverUID, string comment);

	[BusinessObjectName("TimeSheet")]
	[PWAWebMethod("Recall a timesheet", "CustomPermissions")]
	void QueueRecallTimesheet(Guid jobUID, Guid tsUID);

	[BusinessObjectName("TimeSheet")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("Update a timesheet", "CustomPermissions")]
	void QueueUpdateTimesheet(Guid jobUID, Guid tsUID, TimesheetDataSet dsDelta);

	[BusinessObjectName("TimeSheet")]
	[PWAWebMethod("Get a timesheets header, timesheet lines and its period information based on TimesheetUID", "CustomPermissions", IsReadOnlySafeMethod = true)]
	TimesheetDataSet ReadTimesheet(Guid tsUID);

	[BusinessObjectName("TimeSheet")]
	[PWAWebMethod("Get a timesheet summary view between a start and finish date for a resouce", "CustomPermissions", IsReadOnlySafeMethod = true)]
	TimesheetListDataSet ReadTimesheetList(Guid resUID, DateTime startDate, DateTime finishDate, int select);

	[BusinessObjectName("TimeSheet")]
	[PWAWebMethod("Submit Timesheet Lines for approval", "CustomPermissions")]
	void SubmitTimesheetLines(Guid[] timesheetLines, string comment);

	[BusinessObjectName("Workflow")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("CreateEnterpriseProjectType", "ManageWorkflow")]
	void CreateEnterpriseProjectType(WorkflowDataSet workflowDS);

	[BusinessObjectName("Workflow")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("CreateWorkflowPhase", "ManageWorkflow")]
	void CreateWorkflowPhase(WorkflowDataSet workflowDS);

	[BusinessObjectName("Workflow")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("CreateWorkflowStage", "ManageWorkflow")]
	void CreateWorkflowStage(WorkflowDataSet workflowDS);

	[BusinessObjectName("Workflow")]
	[PWAWebMethod("DeleteEnterpriseProjectType", "ManageWorkflow")]
	void DeleteEnterpriseProjectTypes(Guid[] enterpriseProjectTypeUid);

	[BusinessObjectName("Workflow")]
	[PWAWebMethod("WorkflowDeleteWorkflowPhases", "ManageWorkflow")]
	void DeleteWorkflowPhases(Guid[] workflowPhaseUid);

	[BusinessObjectName("Workflow")]
	[PWAWebMethod("DeleteWorkflowStages", "ManageWorkflow")]
	void DeleteWorkflowStages(Guid[] workflowStageUid);

	[BusinessObjectName("Workflow")]
	[PWAWebMethod("ReadEPTsByProjectUidList", true, new string[] { "CustomPermissions" }, IsReadOnlySafeMethod = true)]
	WorkflowDataSet ReadEPTsByProjectUidList(Guid[] projectUids);

	[BusinessObjectName("Workflow")]
	[PWAWebMethod("ReadWorkflowPhasesByProjectUidList", "CustomPermissions", IsReadOnlySafeMethod = true)]
	WorkflowDataSet ReadWorkflowPhasesByProjectUidList(Guid[] projectUids);

	[BusinessObjectName("Workflow")]
	[PWAWebMethod("ReadWorkflowStagesByProjectUidList", "CustomPermissions", IsReadOnlySafeMethod = true)]
	WorkflowDataSet ReadWorkflowStagesByProjectUidList(Guid[] projectUids);

	[BusinessObjectName("Workflow")]
	[PWAWebMethod("RunProjectWorkflow", "CustomPermissions")]
	void RunProjectWorkflow(Guid projectUid);

	[BusinessObjectName("Workflow")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("UpdateEnterpriseProjectType", "ManageWorkflow")]
	WorkflowDataSet UpdateEnterpriseProjectType(WorkflowDataSet workflowDS);

	[BusinessObjectName("Workflow")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("WorkflowUpdateWorkflowPhase", "ManageWorkflow")]
	WorkflowDataSet UpdateWorkflowPhase(WorkflowDataSet workflowDS);

	[BusinessObjectName("Workflow")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("UpdateWorkflowStage", "ManageWorkflow")]
	WorkflowDataSet UpdateWorkflowStage(WorkflowDataSet workflowDS);

	[BusinessObjectName("Workflow")]
	[PWAWebMethod("UpdateProjectWorkflow", false, new string[] { "CustomPermissions" })]
	void UpdateProjectWorkflow(Guid projectUid, Guid enterpriseProjectTypeUid);

	[BusinessObjectName("Workflow")]
	[PWAWebMethod("RestartWorkflow", false, new string[] { "CustomPermissions" })]
	Guid RestartWorkflow(Guid projectUid);

	[BusinessObjectName("Workflow")]
	[PWAWebMethod("RestartWorkflowSkipToStage", false, new string[] { "CustomPermissions" })]
	Guid RestartWorkflowSkipToStage(Guid projectUid, Guid stageGuid);

	[BusinessObjectName("Workflow")]
	[PWAWebMethod("ReadWorkflowInstancesForProjects", false, new string[] { "CustomPermissions" }, IsReadOnlySafeMethod = true)]
	WorkflowDataSet ReadWorkflowInstancesForProjects(Guid[] projectUids);

	[BusinessObjectName("Workflow")]
	[PWAWebMethod("ReadWorkflowInstancesWithFilter", false, new string[] { "CustomPermissions" }, IsReadOnlySafeMethod = true)]
	WorkflowDataSet ReadWorkflowInstancesWithFilter(string filterXml);

	[BusinessObjectName("Admin")]
	[PWAWebMethod("CreateWssSite2", "CustomPermissions")]
	void CreateWssSite2(Guid projectUID, string wssWebName);

	[BusinessObjectName("Admin")]
	[PWAWebMethod("ReadWssData", "CustomPermissions", IsReadOnlySafeMethod = true)]
	ProjectWSSInfoDataSet ReadWssData(Guid projectUID);

	[BusinessObjectName("Project")]
	[PWAWebMethod("QueueUpdateProjectNoScheduling", "CustomPermissions", IsReadOnlySafeMethod = false)]
	void QueueUpdateProjectNoScheduling(Guid jobUid, Guid sessionUid, ProjectDataSet dataset);

	[BusinessObjectName("Engagement")]
	[PWAWebMethod("Retrieves metadata only (no comments or timephased data) for all engagements in the specified projects", "CustomPermissions", IsReadOnlySafeMethod = true)]
	EngagementDataSet ReadEngagementMetadataForProjects(Guid[] projectUID);

	[BusinessObjectName("Engagement")]
	[PWAWebMethod("Retrieves metadata only (no comments or timephased data) for all engagements for the specified list of resources", "CustomPermissions", IsReadOnlySafeMethod = true)]
	EngagementDataSet ReadEngagementMetadataForResources(Guid[] resourceUIDs);

	[BusinessObjectName("Engagement")]
	[PWAWebMethod("Retrieves comments for the engagements the current user has permissions to see within the list of specified engagements", "CustomPermissions", IsReadOnlySafeMethod = true)]
	EngagementDataSet ReadCommentsForEngagements(Guid[] engagementUIDs);

	[BusinessObjectName("Engagement")]
	[PWAWebMethod("Retrieves timephased data for the list of engagements using the date range, timescale and contours specified.", "CustomPermissions", IsReadOnlySafeMethod = true)]
	EngagementDataSet ReadTimephasedDataForEngagements(Guid[] engagementUIDs, DateTime rangeStart, DateTime rangeEnd, TimeScaleClass.TimeScale timescale, ResourceEngagements.Status[] contourTypes);

	[BusinessObjectName("Engagement")]
	[PWAWebMethod("Saves changes to the server and, if provided, submits the specified engagements.", "CustomPermissions")]
	EngagementDataSet UpdateEngagementsForProject(EngagementDataSet dataSet, TrackedUpdatesInfo[] schedulePropertyUpdates, Guid[] engagementUIDsToSubmit);

	[BusinessObjectName("Engagement")]
	[PWAWebMethod("Saves changes to the server.", "CustomPermissions")]
	EngagementDataSet UpdateEngagementsForResources(EngagementDataSet dataSet, TrackedUpdatesInfo[] schedulePropertyUpdates);

	[BusinessObjectName("CustomFields")]
	[PWAWebMethod("ReadLocalCustomFieldDefinitions", "CustomPermissions", IsReadOnlySafeMethod = true)]
	LocalCustomFieldDataSet ReadLocalCustomFieldDefinitions(Guid[] projectUids, DataStoreEnum dataStore);

	[BusinessObjectName("LookupTable")]
	[PWAWebMethod("ReadLocalLookupTableDefinitions", "CustomPermissions", IsReadOnlySafeMethod = true)]
	LocalLookupTableDataSet ReadLocalLookupTables(Guid[] projectUids, DataStoreEnum dataStore);

	[BusinessObjectName("EntityLinks")]
	[PWAWebMethod("ReadEntityLinksForEntities", "CustomPermissions", IsReadOnlySafeMethod = true)]
	EntityLinksDataSet ReadEntityLinksForEntities(Guid[] entityUids);

	[BusinessObjectName("EntityLinks")]
	[PWAWebMethod("AddDeleteEntityLinksForProjects", "CustomPermissions", IsReadOnlySafeMethod = false)]
	void AddDeleteEntityLinksForProjects(EntityLinksDataSet dataset);

	[BusinessObjectName("EntityLinks")]
	[PWAWebMethod("AddDeleteEntityLinksForChildEntitiesOfProject", "CustomPermissions", IsReadOnlySafeMethod = false)]
	void AddDeleteEntityLinksForChildEntitiesOfProject(Guid project, EntityLinksDataSet dataset);

	[BusinessObjectName("Admin", "UpdateServerConfigSettings")]
	[PWAWebMethod("Update server configuration settings", "ManageServerConfiguration")]
	void UpdateServerConfigSettings(WebAdminDataSet settings);

	[BusinessObjectName("Admin", "SetServerCurrency")]
	[PWAWebMethod("Set the currency setting of the server", "ManageServerConfiguration")]
	void SetServerCurrency(string sCurrency);

	[BusinessObjectName("Admin", "ReadServerConfigSettings")]
	[PWAWebMethod("Reads the server configuration settings", "LogOn", IsReadOnlySafeMethod = true)]
	WebAdminDataSet ReadServerConfigSettings();

	[BusinessObjectName("TaskPlanLinks")]
	[PWAWebMethod("ReadTaskPlanLinksByTaskUids", "CustomPermissions", IsReadOnlySafeMethod = true)]
	TaskPlanLinksDataSet ReadTaskPlanLinksByTaskUids(Guid[] taskUids);

	[BusinessObjectName("TaskPlanLinks")]
	[PWAWebMethod("ReadTaskPlanLinksByProjectUids", "CustomPermissions", IsReadOnlySafeMethod = true)]
	TaskPlanLinksDataSet ReadTaskPlanLinksByProjectUids(Guid[] projUids);

	[BusinessObjectName("TaskPlanLinks")]
	[PWAWebMethod("AddTaskPlanLink", "CustomPermissions", IsReadOnlySafeMethod = false)]
	void AddTaskPlanLink(TaskPlanLinksDataSet dataset);

	[BusinessObjectName("TaskPlanLinks")]
	[PWAWebMethod("DeleteTaskPlanLink", "CustomPermissions", IsReadOnlySafeMethod = false)]
	void DeleteTaskPlanLink(Guid projUid, Guid taskUid);
}
