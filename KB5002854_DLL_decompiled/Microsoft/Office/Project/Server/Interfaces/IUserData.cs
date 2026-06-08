using System;
using System.Data;
using System.ServiceModel;

namespace Microsoft.Office.Project.Server.Interfaces;

[ServiceContract(Namespace = "http://schemas.microsoft.com/office/project/server/webservices/UserData/", Name = "UserData")]
[XmlSerializerFormat(Style = OperationFormatStyle.Document)]
public interface IUserData
{
	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataGetResourceIdFromClaimsAccount", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataGetResourceIdFromClaimsAccountResponse")]
	Guid UserDataGetResourceIdFromClaimsAccount(string userClaimsAccount);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataRedactUserByResourceId", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataRedactUserByResourceIdResponse")]
	string UserDataRedactUserByResourceId(Guid userUid, string updateName, bool redactTimesheet);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataRedactUserByClaimsAccount", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataRedactUserByClaimsAccountResponse")]
	string UserDataRedactUserByClaimsAccount(string userClaimsAccount, string updateName, bool redactTimesheet);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportTimesheetList", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportTimesheetListResponse")]
	Guid[] UserDataExportTimesheetList(Guid userUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportTimesheetsDetails", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportTimesheetsDetailsResponse")]
	string UserDataExportTimesheetsDetails(Guid userUid, Guid[] timesheetUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportReportingTimesheets", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportReportingTimesheetsResponse")]
	string UserDataExportReportingTimesheets(Guid userUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportReportingTimesheetList", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportReportingTimesheetListResponse")]
	Guid[] UserDataExportReportingTimesheetList(Guid userUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportReportingTimesheetDetails", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportReportingTimesheetDetailsResponse")]
	string UserDataExportReportingTimesheetDetails(Guid userUid, Guid[] timesheetUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportStatusReports", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportStatusReportsResponse")]
	string UserDataExportStatusReports(Guid userUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportDrivers", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportDriversResponse")]
	string UserDataExportDrivers(Guid userUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportPrioritizations", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportPrioritizationsResponse")]
	string UserDataExportPrioritizations(Guid userUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportAnalyses", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportAnalysesResponse")]
	string UserDataExportAnalyses(Guid userUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportResource", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportResourceResponse")]
	string UserDataExportResource(Guid userUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportReportingResource", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportReportingResourceResponse")]
	string UserDataExportReportingResource(Guid userUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportAdminAudit", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportAdminAuditResponse")]
	string UserDataExportAdminAudit(Guid userUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportRules", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportRulesResponse")]
	string UserDataExportRules(Guid userUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportSecurity", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportSecurityResponse")]
	string UserDataExportSecurity(Guid userUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportWorkflow", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportWorkflowResponse")]
	string UserDataExportWorkflow(Guid userUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportCustomFields", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportCustomFieldsResponse")]
	string UserDataExportCustomFields(Guid userUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportLookupTables", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportLookupTablesResponse")]
	string UserDataExportLookupTables(Guid userUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportCalendars", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportCalendarsResponse")]
	string UserDataExportCalendars(Guid userUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportDelegations", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportDelegationsResponse")]
	string UserDataExportDelegations(Guid userUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportQueueJobs", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportQueueJobsResponse")]
	string UserDataExportQueueJobs(Guid userUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportUnsubscribedAlerts", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportUnsubscribedAlertsResponse")]
	string UserDataExportUnsubscribedAlerts(Guid userUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportSubscribedReminders", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportSubscribedRemindersResponse")]
	string UserDataExportSubscribedReminders(Guid userUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportReminderEmails", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportReminderEmailsResponse")]
	string UserDataExportReminderEmails(Guid userUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportDraftProject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportDraftProjectResponse")]
	string UserDataExportDraftProject(Guid userUid, Guid projectUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportPubProject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportPubProjectResponse")]
	string UserDataExportPubProject(Guid userUid, Guid projectUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportReportingProject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportReportingProjectResponse")]
	string UserDataExportReportingProject(Guid userUid, Guid projectUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportReportingProjectBaseline", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportReportingProjectBaselineResponse")]
	string UserDataExportReportingProjectBaseline(Guid userUid, Guid projectUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportDraftProjectList", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportDraftProjectListResponse")]
	DataSet UserDataExportDraftProjectList(Guid userUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportPublishedProjectList", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportPublishedProjectListResponse")]
	DataSet UserDataExportPublishedProjectList(Guid userUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportReportingProjectList", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportReportingProjectListResponse")]
	DataSet UserDataExportReportingProjectList(Guid userUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportIssuesRisksDeliverablesDocumentsByGuid", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportIssuesRisksDeliverablesDocumentsByGuidResponse")]
	string UserDataExportIssuesRisksDeliverablesDocumentsByGuid(Guid userUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportIssuesRisksDeliverablesDocumentsByResClaims", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportIssuesRisksDeliverablesDocumentsByResClaimsResponse")]
	string UserDataExportIssuesRisksDeliverablesDocumentsByResClaims(string userClaimsAccount);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportAssignmentsHistoryList", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportAssignmentsHistoryListResponse")]
	Guid[] UserDataExportAssignmentsHistoryList(Guid userUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportAssignmentsHistoryDetails", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportAssignmentsHistoryDetailsResponse")]
	string UserDataExportAssignmentsHistoryDetails(Guid userUid, Guid[] transactionUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportUserProperties", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportUserPropertiesResponse")]
	string UserDataExportUserProperties(Guid userUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportAssignmentsSubmitted", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportAssignmentsSubmittedResponse")]
	string UserDataExportAssignmentsSubmitted(Guid userUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportAssignmentsSaved", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportAssignmentsSavedResponse")]
	string UserDataExportAssignmentsSaved(Guid userUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportEngagementList", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportEngagementListResponse")]
	Guid[] UserDataExportEngagementList(Guid userUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportEngagementsDetails", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportEngagementsDetailsResponse")]
	string UserDataExportEngagementsDetails(Guid userUid, Guid[] engagementUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportDraftResourcePlanList", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportDraftResourcePlanListResponse")]
	Guid[] UserDataExportDraftResourcePlanList(Guid userUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportDraftResourcePlansDetails", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportDraftResourcePlansDetailsResponse")]
	string UserDataExportDraftResourcePlansDetails(Guid userUid, Guid[] projectUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportPublishedResourcePlanList", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportPublishedResourcePlanListResponse")]
	Guid[] UserDataExportPublishedResourcePlanList(Guid userUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportPublishedResourcePlansDetails", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportPublishedResourcePlansDetailsResponse")]
	string UserDataExportPublishedResourcePlansDetails(Guid userUid, Guid[] projectUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportReportingResourcePlans", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportReportingResourcePlansResponse")]
	string UserDataExportReportingResourcePlans(Guid userUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportReportingProjectTasks", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportReportingProjectTasksResponse")]
	string UserDataExportReportingProjectTasks(Guid userUid, Guid projectUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportReportingProjectAssignments", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportReportingProjectAssignmentsResponse")]
	string UserDataExportReportingProjectAssignments(Guid userUid, Guid projectUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportReportingProjectResources", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/UserData/UserDataExportReportingProjectResourcesResponse")]
	string UserDataExportReportingProjectResources(Guid userUid, Guid projectUid);
}
