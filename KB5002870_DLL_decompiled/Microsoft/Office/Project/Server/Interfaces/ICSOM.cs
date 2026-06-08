using System;
using System.ServiceModel;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Interfaces;

[ServiceContract(Namespace = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/", Name = "CSOM")]
[XmlSerializerFormat(Style = OperationFormatStyle.Document)]
public interface ICSOM
{
	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadTimesheet", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadTimesheetResponse")]
	TimesheetDataSet ReadTimesheet(Guid tsUID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadTimesheetList", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadTimesheetListResponse")]
	TimesheetListDataSet ReadTimesheetList(Guid resUID, DateTime startDate, DateTime finishDate, int select);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/SubmitTimesheetLines", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/SubmitTimesheetLinesResponse")]
	void SubmitTimesheetLines(Guid[] timesheetLines, string comment);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/CreateEnterpriseProjectType", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/CreateEnterpriseProjectTypeResponse")]
	void CreateEnterpriseProjectType(WorkflowDataSet workflowDS);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/CreateWorkflowPhase", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/CreateWorkflowPhaseResponse")]
	void CreateWorkflowPhase(WorkflowDataSet workflowDS);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/CreateWorkflowStage", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/CreateWorkflowStageResponse")]
	void CreateWorkflowStage(WorkflowDataSet workflowDS);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/DeleteEnterpriseProjectTypes", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/DeleteEnterpriseProjectTypesResponse")]
	void DeleteEnterpriseProjectTypes(Guid[] enterpriseProjectTypeUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/DeleteWorkflowPhases", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/DeleteWorkflowPhasesResponse")]
	void DeleteWorkflowPhases(Guid[] workflowPhaseUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/DeleteWorkflowStages", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/DeleteWorkflowStagesResponse")]
	void DeleteWorkflowStages(Guid[] workflowStageUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadEPTsByProjectUidList", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadEPTsByProjectUidListResponse")]
	WorkflowDataSet ReadEPTsByProjectUidList(Guid[] projectUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadWorkflowPhasesByProjectUidList", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadWorkflowPhasesByProjectUidListResponse")]
	WorkflowDataSet ReadWorkflowPhasesByProjectUidList(Guid[] projectUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadWorkflowStagesByProjectUidList", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadWorkflowStagesByProjectUidListResponse")]
	WorkflowDataSet ReadWorkflowStagesByProjectUidList(Guid[] projectUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/RunProjectWorkflow", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/RunProjectWorkflowResponse")]
	void RunProjectWorkflow(Guid projectUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/UpdateEnterpriseProjectType", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/UpdateEnterpriseProjectTypeResponse")]
	WorkflowDataSet UpdateEnterpriseProjectType(WorkflowDataSet workflowDS);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/UpdateWorkflowPhase", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/UpdateWorkflowPhaseResponse")]
	WorkflowDataSet UpdateWorkflowPhase(WorkflowDataSet workflowDS);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/UpdateWorkflowStage", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/UpdateWorkflowStageResponse")]
	WorkflowDataSet UpdateWorkflowStage(WorkflowDataSet workflowDS);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/UpdateProjectWorkflow", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/UpdateProjectWorkflowResponse")]
	void UpdateProjectWorkflow(Guid projectUid, Guid enterpriseProjectTypeUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/RestartWorkflow", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/RestartWorkflowResponse")]
	Guid RestartWorkflow(Guid projectUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/RestartWorkflowSkipToStage", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/RestartWorkflowSkipToStageResponse")]
	Guid RestartWorkflowSkipToStage(Guid projectUid, Guid stageGuid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadWorkflowInstancesForProjects", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadWorkflowInstancesForProjectsResponse")]
	WorkflowDataSet ReadWorkflowInstancesForProjects(Guid[] projectUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadWorkflowInstancesWithFilter", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadWorkflowInstancesWithFilterResponse")]
	WorkflowDataSet ReadWorkflowInstancesWithFilter(string filterXml);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/CreateWssSite2", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/CreateWssSite2Response")]
	void CreateWssSite2(Guid projectUID, string wssWebName);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadWssData", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadWssDataResponse")]
	ProjectWSSInfoDataSet ReadWssData(Guid projectUID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/QueueUpdateProjectNoScheduling", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/QueueUpdateProjectNoSchedulingResponse")]
	void QueueUpdateProjectNoScheduling(Guid jobUid, Guid sessionUid, ProjectDataSet dataset);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadEngagementMetadataForProjects", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadEngagementMetadataForProjectsResponse")]
	EngagementDataSet ReadEngagementMetadataForProjects(Guid[] projectUID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadEngagementMetadataForResources", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadEngagementMetadataForResourcesResponse")]
	EngagementDataSet ReadEngagementMetadataForResources(Guid[] resourceUIDs);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadCommentsForEngagements", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadCommentsForEngagementsResponse")]
	EngagementDataSet ReadCommentsForEngagements(Guid[] engagementUIDs);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadTimephasedDataForEngagements", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadTimephasedDataForEngagementsResponse")]
	EngagementDataSet ReadTimephasedDataForEngagements(Guid[] engagementUIDs, DateTime rangeStart, DateTime rangeEnd, TimeScaleClass.TimeScale timescale, ResourceEngagements.Status[] contourTypes);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/UpdateEngagementsForProject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/UpdateEngagementsForProjectResponse")]
	EngagementDataSet UpdateEngagementsForProject(EngagementDataSet dataSet, TrackedUpdatesInfo[] schedulePropertyUpdates, Guid[] engagementUIDsToSubmit);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/UpdateEngagementsForResources", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/UpdateEngagementsForResourcesResponse")]
	EngagementDataSet UpdateEngagementsForResources(EngagementDataSet dataSet, TrackedUpdatesInfo[] schedulePropertyUpdates);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadLocalCustomFieldDefinitions", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadLocalCustomFieldDefinitionsResponse")]
	LocalCustomFieldDataSet ReadLocalCustomFieldDefinitions(Guid[] projectUids, DataStoreEnum dataStore);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadLocalLookupTables", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadLocalLookupTablesResponse")]
	LocalLookupTableDataSet ReadLocalLookupTables(Guid[] projectUids, DataStoreEnum dataStore);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadEntityLinksForEntities", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadEntityLinksForEntitiesResponse")]
	EntityLinksDataSet ReadEntityLinksForEntities(Guid[] entityUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/AddDeleteEntityLinksForProjects", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/AddDeleteEntityLinksForProjectsResponse")]
	void AddDeleteEntityLinksForProjects(EntityLinksDataSet dataset);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/AddDeleteEntityLinksForChildEntitiesOfProject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/AddDeleteEntityLinksForChildEntitiesOfProjectResponse")]
	void AddDeleteEntityLinksForChildEntitiesOfProject(Guid project, EntityLinksDataSet dataset);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/UpdateServerConfigSettings", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/UpdateServerConfigSettingsResponse")]
	void UpdateServerConfigSettings(WebAdminDataSet settings);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/SetServerCurrency", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/SetServerCurrencyResponse")]
	void SetServerCurrency(string sCurrency);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadServerConfigSettings", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadServerConfigSettingsResponse")]
	WebAdminDataSet ReadServerConfigSettings();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadTaskPlanLinksByTaskUids", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadTaskPlanLinksByTaskUidsResponse")]
	TaskPlanLinksDataSet ReadTaskPlanLinksByTaskUids(Guid[] taskUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadTaskPlanLinksByProjectUids", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadTaskPlanLinksByProjectUidsResponse")]
	TaskPlanLinksDataSet ReadTaskPlanLinksByProjectUids(Guid[] projUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/AddTaskPlanLink", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/AddTaskPlanLinkResponse")]
	void AddTaskPlanLink(TaskPlanLinksDataSet dataset);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/DeleteTaskPlanLink", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/DeleteTaskPlanLinkResponse")]
	void DeleteTaskPlanLink(Guid projUid, Guid taskUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/CheckOutCalendars", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/CheckOutCalendarsResponse")]
	void CheckOutCalendars(Guid[] array);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/CheckInCalendars", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/CheckInCalendarsResponse")]
	void CheckInCalendars(Guid[] array, bool force);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/CreateCalendars", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/CreateCalendarsResponse")]
	void CreateCalendars(CalendarDataSet calendarDataSet, bool validateOnly, bool autoCheckIn);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/DeleteCalendars", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/DeleteCalendarsResponse")]
	void DeleteCalendars(Guid[] calendarGuids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadCalendarsForCurrentUser", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadCalendarsForCurrentUserResponse")]
	CalendarDataSet ReadCalendarsForCurrentUser(string filterXml);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/UpdateCalendars", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/UpdateCalendarsResponse")]
	void UpdateCalendars(CalendarDataSet calendarDataSet, bool validateOnly, bool autoCheckIn);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/CheckOutCustomFields", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/CheckOutCustomFieldsResponse")]
	void CheckOutCustomFields(Guid[] array);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/CheckInCustomFields", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/CheckInCustomFieldsResponse")]
	void CheckInCustomFields(Guid[] array, bool force);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadCustomFieldsByProjectUidList", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadCustomFieldsByProjectUidListResponse")]
	CustomFieldDataSet ReadCustomFieldsByProjectUidList(Guid[] projectUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadCustomFieldsByResoucesResCanView", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadCustomFieldsByResoucesResCanViewResponse")]
	CustomFieldDataSet ReadCustomFieldsByResoucesResCanView();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/UpdateCustomFields", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/UpdateCustomFieldsResponse")]
	void UpdateCustomFields(CustomFieldDataSet cfds, bool validateOnly, bool autoCheckIn);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/UpdateCustomFields2", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/UpdateCustomFields2Response")]
	void UpdateCustomFields2(CustomFieldDataSet cfds, bool validateOnly, bool autoCheckIn);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadEventsList", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadEventsListResponse")]
	EventsDataSet ReadEventsList();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/CreateEventHandlerAssociations", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/CreateEventHandlerAssociationsResponse")]
	void CreateEventHandlerAssociations(EventHandlersDataSet eventHandlers);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/UpdateEventHandlerAssociations", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/UpdateEventHandlerAssociationsResponse")]
	void UpdateEventHandlerAssociations(EventHandlersDataSet eventHandlers);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadEventHandlerAssociation", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadEventHandlerAssociationResponse")]
	EventHandlersDataSet ReadEventHandlerAssociation(Guid eventHandlerUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadEventHandlerAssociations", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadEventHandlerAssociationsResponse")]
	EventHandlersDataSet ReadEventHandlerAssociations();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/DeleteEventHandlerAssociations", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/DeleteEventHandlerAssociationsResponse")]
	void DeleteEventHandlerAssociations(Guid[] eventHandlerUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/CheckOutLookupTables", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/CheckOutLookupTablesResponse")]
	void CheckOutLookupTables(Guid[] array);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/CheckInLookupTables", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/CheckInLookupTablesResponse")]
	void CheckInLookupTables(Guid[] array, bool force);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadLookupTablesByProjectUidList", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadLookupTablesByProjectUidListResponse")]
	LookupTableDataSet ReadLookupTablesByProjectUidList(Guid[] projectUids, int language);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadLookupTablesByResourcesResCanView", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadLookupTablesByResourcesResCanViewResponse")]
	LookupTableDataSet ReadLookupTablesByResourcesResCanView(int language);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/UpdateLookupTables", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/UpdateLookupTablesResponse")]
	void UpdateLookupTables(LookupTableDataSet ltds, bool validateOnly, bool autoCheckIn, int language);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/AdminGetUsedWorkspacesIds", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/AdminGetUsedWorkspacesIdsResponse")]
	Guid[] AdminGetUsedWorkspacesIds();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ProjectCheckOutProject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ProjectCheckOutProjectResponse")]
	void ProjectCheckOutProject(Guid projectUid, Guid sessionUid, string sessionDescription);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ProjectQueueCheckInProject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ProjectQueueCheckInProjectResponse")]
	void ProjectQueueCheckInProject(Guid jobUid, Guid projectUid, bool force, Guid sessionUid, string sessionDescription);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ProjectQueueCreateProject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ProjectQueueCreateProjectResponse")]
	void ProjectQueueCreateProject(Guid jobUid, ProjectDataSet dataset, bool validateOnly);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ProjectQueueCreateProjectAndCheckOut", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ProjectQueueCreateProjectAndCheckOutResponse")]
	void ProjectQueueCreateProjectAndCheckOut(Guid jobUid, Guid sessionUid, string sessionDescription, ProjectDataSet dataset, bool validateOnly);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ProjectQueueDeleteProjects", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ProjectQueueDeleteProjectsResponse")]
	void ProjectQueueDeleteProjects(Guid jobUid, bool deleteWSS, Guid[] projectUids, bool deleteBoth);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ProjectQueuePublish", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ProjectQueuePublishResponse")]
	ProjectRelationsDataSet ProjectQueuePublish(Guid jobUid, Guid projectUid, bool fullPublish, string WssURL);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ProjectQueuePublishSummary", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ProjectQueuePublishSummaryResponse")]
	ProjectRelationsDataSet ProjectQueuePublishSummary(Guid jobUid, Guid projectUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ProjectQueueUpdateProject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ProjectQueueUpdateProjectResponse")]
	void ProjectQueueUpdateProject(Guid jobUid, Guid sessionUid, ProjectDataSet dataset, bool validateOnly);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ProjectQueueUpdateProject2", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ProjectQueueUpdateProject2Response")]
	void ProjectQueueUpdateProject2(Guid jobUid, Guid sessionUid, ProjectDataSet dataset, bool validateOnly);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ProjectQueueUpdateProjectTeam", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ProjectQueueUpdateProjectTeamResponse")]
	void ProjectQueueUpdateProjectTeam(Guid JobUid, Guid sessionUid, Guid projectUid, ProjectTeamDataSet dataset);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ProjectReadProject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ProjectReadProjectResponse")]
	ProjectDataSet ProjectReadProject(Guid projectUid, DataStoreEnum dataStore);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ProjectReadProjects", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ProjectReadProjectsResponse")]
	ProjectDataSet ProjectReadProjects(Guid[] projectUids, DataStoreEnum dataStore);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ProjectReadProjectSummariesWithFilter", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ProjectReadProjectSummariesWithFilterResponse")]
	void ProjectReadProjectSummariesWithFilter(out ProjectDataSet draftProjects, out ProjectDataSet publishedProjects, Guid[] projectUids, Microsoft.Office.Project.Server.Library.Project.ProjectType[] projectTypes, DataStoreEnum[] stores, string filterXml);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/QueueImportTaskLists", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/QueueImportTaskListsResponse")]
	ImportResult[] QueueImportTaskLists(TaskListImportInfo[] taskListImportInfo);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/QueueUpdatePDPProjectVisibilityMode", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/QueueUpdatePDPProjectVisibilityModeResponse")]
	void QueueUpdatePDPProjectVisibilityMode(Guid jobUid, Guid projectUid, ProjectDataSet dataset);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadDeletedAssignments", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadDeletedAssignmentsResponse")]
	DeletedAssignmentsDataSet ReadDeletedAssignments(DateTime deletedDate);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/CreateProjectFromListItem", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/CreateProjectFromListItemResponse")]
	CreateProjectFromListItemResultInfo CreateProjectFromListItem(Guid webId, Guid listId, int itemId, Guid eptId);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/UpdateIdeaListItemStatus", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/UpdateIdeaListItemStatusResponse")]
	void UpdateIdeaListItemStatus(Guid projectId, string status);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadProjectProperty", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadProjectPropertyResponse")]
	[ServiceKnownType(typeof(object[]))]
	object ReadProjectProperty(Guid projectId, string propertyName, Guid mdPropUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/EnterProjectStage", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/EnterProjectStageResponse")]
	void EnterProjectStage(Guid projectId, Guid stageId);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/UpdateProjectStageStatus", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/UpdateProjectStageStatusResponse")]
	void UpdateProjectStageStatus(Guid projectId, Guid stageId, string statusInformation, int stageStatusValue, bool append);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadyToLeaveProjectStage", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadyToLeaveProjectStageResponse")]
	int ReadyToLeaveProjectStage(Guid projectId);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/LeaveProjectStage", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/LeaveProjectStageResponse")]
	void LeaveProjectStage(Guid projectId, bool bUseWorkflowCompleted);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/UpdateProjectProperty", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/UpdateProjectPropertyResponse")]
	[ServiceKnownType(typeof(ProjectPropertyValues))]
	void UpdateProjectProperty(Guid projectId, string propertyName, Guid mdPropUid, object propertyValue, Guid jobUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/SecurityLinkResourceWithUser", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/SecurityLinkResourceWithUserResponse")]
	void SecurityLinkResourceWithUser(Guid resUid, string account);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/UserDelegationActivateDelegation", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/UserDelegationActivateDelegationResponse")]
	void UserDelegationActivateDelegation(Guid delegationUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/UserDelegationDeactivateDelegation", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/UserDelegationDeactivateDelegationResponse")]
	void UserDelegationDeactivateDelegation(Guid resUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/CancelJobAndCorrelation", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/CancelJobAndCorrelationResponse")]
	void CancelJobAndCorrelation(Guid jobUID, bool cancelSendIncompleteJobs);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadJobStatusSimple", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadJobStatusSimpleResponse")]
	QueueStatusDataSet ReadJobStatusSimple(Guid[] jobUIDs, bool includeWaitTime);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadProjectJobStatus", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadProjectJobStatusResponse")]
	QueueStatusDataSet ReadProjectJobStatus(Guid[] projectGUIDs, QueueConstants.QueueMsgType[] messageTypes, QueueConstants.JobState[] JobCompletionStates, DateTime fromDate, DateTime toDate, int maxRows, bool includeWaitTime, QueueConstants.SortColumn sortColumn, QueueConstants.SortOrder sortOrder);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/CheckOutResourcePlans", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/CheckOutResourcePlansResponse")]
	void CheckOutResourcePlans(Guid[] projectUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/QueueCheckInResourcePlans", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/QueueCheckInResourcePlansResponse")]
	void QueueCheckInResourcePlans(Guid[] projectUids, bool force, Guid[] jobUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/QueueCreateResourcePlan", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/QueueCreateResourcePlanResponse")]
	void QueueCreateResourcePlan(Guid projectUid, ResourcePlanDataSet rpds, bool timephasedFTE, bool autoCheckIn, Guid jobUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadResourcePlan", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadResourcePlanResponse")]
	ResourcePlanDataSet ReadResourcePlan(string filter, Guid projectUid, DateTime startDate, DateTime endDate, short timeScale, bool timephasedFTE, bool autoCheckOut);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/QueueUpdateResourcePlan", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/QueueUpdateResourcePlanResponse")]
	void QueueUpdateResourcePlan(Guid projectUid, ResourcePlanDataSet rpds, bool timephasedFTE, bool autoCheckIn, Guid jobUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/QueueDeleteResourcePlan", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/QueueDeleteResourcePlanResponse")]
	void QueueDeleteResourcePlan(Guid[] projectUids, Guid[] jobUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/QueuePublishResourcePlan", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/QueuePublishResourcePlanResponse")]
	void QueuePublishResourcePlan(Guid projectUid, Guid jobUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadResourcePlanStatus", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadResourcePlanStatusResponse")]
	Microsoft.Office.Project.Server.Library.ResourcePlan.ResPlanStatus ReadResourcePlanStatus(Guid projectUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/CheckOutResources", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/CheckOutResourcesResponse")]
	void CheckOutResources(Guid[] array);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/CheckInResources", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/CheckInResourcesResponse")]
	void CheckInResources(Guid[] array, bool force);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadResourcesByProjectUidList", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadResourcesByProjectUidListResponse")]
	ResourceDataSet ReadResourcesByProjectUidList(Guid[] projectUids, string xmlFilter);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadResourceByLoginName", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadResourceByLoginNameResponse")]
	bool ReadResourceByLoginName(string loginName, Guid projectUid, out ResourceDataSet result);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/CreateResources", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/CreateResourcesResponse")]
	ResourceDataSet CreateResources(ResourceDataSet rds, bool validateOnly, bool autoCheckIn, bool validateRequiredCustomFields);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/UpdateResources", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/UpdateResourcesResponse")]
	ResourceDataSet UpdateResources(ResourceDataSet rds, bool validateOnly, bool autoCheckIn, bool validateRequiredCFs);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/DeleteResources", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/DeleteResourcesResponse")]
	void DeleteResources(Guid[] arrayRes, string deletionComment);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/CreateNewAssignmentWithWork", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/CreateNewAssignmentWithWorkResponse")]
	void CreateNewAssignmentWithWork(string sName, Guid projGuid, Guid taskGuid, Guid assnGuid, Guid sumTaskGuid, DateTime dtStart, DateTime dtFinish, double actWork, bool fMilestone, bool fAddToTimesheet, bool fSubmit, string sComment);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/StatusingCreateNewAssignmentWithWorkForResource", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/StatusingCreateNewAssignmentWithWorkForResourceResponse")]
	void StatusingCreateNewAssignmentWithWorkForResource(Guid resGuid, string sName, Guid projGuid, Guid taskGuid, Guid assnGuid, Guid sumTaskGuid, DateTime dtStart, DateTime dtFinish, double actWork, bool fMilestone, bool fAddToTimesheet, bool fSubmit, string sComment);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadAssignmentHistoryForResource", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadAssignmentHistoryForResourceResponse")]
	AssnHistoryDataSet ReadAssignmentHistoryForResource(Guid itemid, AssnHistoryItemType itemtype, Guid resourceId);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadStatus", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadStatusResponse")]
	StatusingDataSet ReadStatus(Guid assnid, DateTime mindate, DateTime maxdate);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadStatusForResource", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadStatusForResourceResponse")]
	StatusingDataSet ReadStatusForResource(Guid resid, Guid assnid, DateTime mindate, DateTime maxdate);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadStatusForResources", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadStatusForResourcesResponse")]
	StatusingDataSet ReadStatusForResources(Guid[] resourceIds);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/SubmitStatusForResource", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/SubmitStatusForResourceResponse")]
	void SubmitStatusForResource(Guid resid, Guid[] updateGuids, string comment);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/SubmitStatus", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/SubmitStatusResponse")]
	void SubmitStatus(Guid[] updateGuids, string comment);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadStatusTimephasedData", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/ReadStatusTimephasedDataResponse")]
	StatusingTimephasedActualsDataSet ReadStatusTimephasedData(Guid projid, Guid assnid, DateTime start, DateTime end, long intervalInMinutes);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/UpdateStatus", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/UpdateStatusResponse")]
	void UpdateStatus(string changexml);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/CreateTimesheet", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/CreateTimesheetResponse")]
	void CreateTimesheet(TimesheetDataSet dsDelta, TimesheetEnum.PreloadType preloadType);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/PrepareTimesheetLine", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/PrepareTimesheetLineResponse")]
	void PrepareTimesheetLine(Guid tsUID, ref TimesheetDataSet dsDelta, Guid[] tlsNeedFill);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/QueueDeleteTimesheet", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/QueueDeleteTimesheetResponse")]
	void QueueDeleteTimesheet(Guid jobUID, Guid tsUID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/QueueSubmitTimesheet", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/QueueSubmitTimesheetResponse")]
	void QueueSubmitTimesheet(Guid jobUID, Guid tsUID, Guid approverUID, string comment);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/QueueRecallTimesheet", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/QueueRecallTimesheetResponse")]
	void QueueRecallTimesheet(Guid jobUID, Guid tsUID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/QueueUpdateTimesheet", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/QueueUpdateTimesheetResponse")]
	void QueueUpdateTimesheet(Guid jobUID, Guid tsUID, TimesheetDataSet dsDelta);
}
