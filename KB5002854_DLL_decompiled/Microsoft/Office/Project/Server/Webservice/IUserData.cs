using System;
using System.Data;
using Microsoft.Office.Project.Server.BusinessLayer;

namespace Microsoft.Office.Project.Server.Webservice;

[WebServiceClass("UserData")]
public interface IUserData
{
	[BusinessObjectName("UserData", "GetResourceIdFromClaimsAccount")]
	[PSIWebMethod("Lookup resource id from claims account", false, new string[] { "CustomPermissions" }, IsReadOnlySafeMethod = true)]
	Guid UserDataGetResourceIdFromClaimsAccount(string userClaimsAccount);

	[BusinessObjectName("UserData", "RedactUserByResourceId")]
	[PSIWebMethod("Redact a user resource from the system", false, new string[] { "CustomPermissions" }, IsReadOnlySafeMethod = false)]
	string UserDataRedactUserByResourceId(Guid userUid, string updateName, bool redactTimesheet);

	[BusinessObjectName("UserData", "RedactUserByClaimsAccount")]
	[PSIWebMethod("Redact a user resource from the system", false, new string[] { "CustomPermissions" }, IsReadOnlySafeMethod = false)]
	string UserDataRedactUserByClaimsAccount(string userClaimsAccount, string updateName, bool redactTimesheet);

	[BusinessObjectName("UserData", "ExportUserTimesheetList")]
	[PSIWebMethod("Exports the list of timesheet for a user", false, new string[] { "CustomPermissions" }, IsReadOnlySafeMethod = true)]
	Guid[] UserDataExportTimesheetList(Guid userUid);

	[BusinessObjectName("UserData", "ExportUserTimesheetDetails")]
	[PSIWebMethod("Exports timesheet user data from a list of timesheets", false, new string[] { "CustomPermissions" }, IsReadOnlySafeMethod = true)]
	string UserDataExportTimesheetsDetails(Guid userUid, Guid[] timesheetUids);

	[BusinessObjectName("UserData", "ExportUserReportingTimesheets")]
	[PSIWebMethod("Exports timesheet user data", false, new string[] { "CustomPermissions" }, IsReadOnlySafeMethod = true)]
	string UserDataExportReportingTimesheets(Guid userUid);

	[BusinessObjectName("UserData", "ExportUserReportingTimesheetList")]
	[PSIWebMethod("Exports the list of timesheet from reporting", false, new string[] { "CustomPermissions" }, IsReadOnlySafeMethod = true)]
	Guid[] UserDataExportReportingTimesheetList(Guid userUid);

	[BusinessObjectName("UserData", "ExportUserReportingTimesheetDetails")]
	[PSIWebMethod("Exports timesheet user data", false, new string[] { "CustomPermissions" }, IsReadOnlySafeMethod = true)]
	string UserDataExportReportingTimesheetDetails(Guid userUid, Guid[] timesheetUids);

	[BusinessObjectName("UserData", "ExportUserStatusReports")]
	[PSIWebMethod("Export user Status Reports user data", false, new string[] { "CustomPermissions" }, IsReadOnlySafeMethod = true)]
	string UserDataExportStatusReports(Guid userUid);

	[BusinessObjectName("UserData", "ExportDrivers")]
	[PSIWebMethod("Exports driver user data", false, new string[] { "CustomPermissions" }, IsReadOnlySafeMethod = true)]
	string UserDataExportDrivers(Guid userUid);

	[BusinessObjectName("UserData", "ExportPrioritizations")]
	[PSIWebMethod("Exports prioritization user data", false, new string[] { "CustomPermissions" }, IsReadOnlySafeMethod = true)]
	string UserDataExportPrioritizations(Guid userUid);

	[BusinessObjectName("UserData", "ExportAnalyses")]
	[PSIWebMethod("Exports analyses user data", false, new string[] { "CustomPermissions" }, IsReadOnlySafeMethod = true)]
	string UserDataExportAnalyses(Guid userUid);

	[AuditInfo(/*Could not decode attribute arguments.*/)]
	[BusinessObjectName("UserData", "ExportResourceData")]
	[PSIWebMethod("Exports resource data", false, new string[] { "CustomPermissions" }, IsReadOnlySafeMethod = true)]
	string UserDataExportResource(Guid userUid);

	[AuditInfo(NoAuditReason.Redundant, "Always called after UserDataExportResource")]
	[BusinessObjectName("UserData", "ExportReportingResourceData")]
	[PSIWebMethod("Exports reporting resource data", false, new string[] { "CustomPermissions" }, IsReadOnlySafeMethod = true)]
	string UserDataExportReportingResource(Guid userUid);

	[BusinessObjectName("UserData", "ExportAdminAuditData")]
	[PSIWebMethod("Export admin audit user data", false, new string[] { "CustomPermissions" }, IsReadOnlySafeMethod = true)]
	string UserDataExportAdminAudit(Guid userUid);

	[BusinessObjectName("UserData", "ExportRulesData")]
	[PSIWebMethod("Export rules user data", false, new string[] { "CustomPermissions" }, IsReadOnlySafeMethod = true)]
	string UserDataExportRules(Guid userUid);

	[BusinessObjectName("UserData", "ExportSecurityData")]
	[PSIWebMethod("Exports security data", false, new string[] { "CustomPermissions" }, IsReadOnlySafeMethod = true)]
	string UserDataExportSecurity(Guid userUid);

	[BusinessObjectName("UserData", "ExportWorkflowData")]
	[PSIWebMethod("Exports workflow data", false, new string[] { "CustomPermissions" }, IsReadOnlySafeMethod = true)]
	string UserDataExportWorkflow(Guid userUid);

	[BusinessObjectName("UserData", "ExportCustomFields")]
	[PSIWebMethod("Export user custom field definition data", false, new string[] { "CustomPermissions" }, IsReadOnlySafeMethod = true)]
	string UserDataExportCustomFields(Guid userUid);

	[BusinessObjectName("UserData", "ExportLookupTables")]
	[PSIWebMethod("Export user lookup table definition data", false, new string[] { "CustomPermissions" }, IsReadOnlySafeMethod = true)]
	string UserDataExportLookupTables(Guid userUid);

	[BusinessObjectName("UserData", "ExportCalendars")]
	[PSIWebMethod("Export user calendar data", false, new string[] { "CustomPermissions" }, IsReadOnlySafeMethod = true)]
	string UserDataExportCalendars(Guid userUid);

	[BusinessObjectName("UserData", "ExportDelegations")]
	[PSIWebMethod("Export user delegation data", false, new string[] { "CustomPermissions" }, IsReadOnlySafeMethod = true)]
	string UserDataExportDelegations(Guid userUid);

	[BusinessObjectName("UserData", "ExportQueueJobs")]
	[PSIWebMethod("Export user queue job data", false, new string[] { "CustomPermissions" }, IsReadOnlySafeMethod = true)]
	string UserDataExportQueueJobs(Guid userUid);

	[BusinessObjectName("UserData", "ExportUnsubscribedAlerts")]
	[PSIWebMethod("Export user alert unsubscription data", false, new string[] { "CustomPermissions" }, IsReadOnlySafeMethod = true)]
	string UserDataExportUnsubscribedAlerts(Guid userUid);

	[BusinessObjectName("UserData", "ExportSubscribedReminders")]
	[PSIWebMethod("Export user reminder subscription data", false, new string[] { "CustomPermissions" }, IsReadOnlySafeMethod = true)]
	string UserDataExportSubscribedReminders(Guid userUid);

	[BusinessObjectName("UserData", "ExportReminderEmails")]
	[PSIWebMethod("Export user reminder temp storage data", false, new string[] { "CustomPermissions" }, IsReadOnlySafeMethod = true)]
	string UserDataExportReminderEmails(Guid userUid);

	[BusinessObjectName("UserData", "UserDataExportDraftProject")]
	[PSIWebMethod("Export draft data for given project", false, new string[] { "CustomPermissions" }, IsReadOnlySafeMethod = true)]
	string UserDataExportDraftProject(Guid userUid, Guid projectUid);

	[BusinessObjectName("UserData", "UserDataExportPubProject")]
	[PSIWebMethod("Export pub data for given project", false, new string[] { "CustomPermissions" }, IsReadOnlySafeMethod = true)]
	string UserDataExportPubProject(Guid userUid, Guid projectUid);

	[BusinessObjectName("UserData", "UserDataExportReportingProject")]
	[PSIWebMethod("Export reporting data for given project", false, new string[] { "CustomPermissions" }, IsReadOnlySafeMethod = true)]
	string UserDataExportReportingProject(Guid userUid, Guid projectUid);

	[BusinessObjectName("UserData", "UserDataExportReportingProjectBaseline")]
	[PSIWebMethod("Export reporting data for given project's baseline data", false, new string[] { "CustomPermissions" }, IsReadOnlySafeMethod = true)]
	string UserDataExportReportingProjectBaseline(Guid userUid, Guid projectUid);

	[BusinessObjectName("UserData", "UserDataExportDraftProjectList")]
	[PSIWebMethod("Export list of draft projects for the given resource", false, new string[] { "CustomPermissions" }, IsReadOnlySafeMethod = true)]
	DataSet UserDataExportDraftProjectList(Guid userUid);

	[BusinessObjectName("UserData", "UserDataExportPublishedProjectList")]
	[PSIWebMethod("Export list of published projects for the given resource", false, new string[] { "CustomPermissions" }, IsReadOnlySafeMethod = true)]
	DataSet UserDataExportPublishedProjectList(Guid userUid);

	[BusinessObjectName("UserData", "UserDataExportReportingProjectList")]
	[PSIWebMethod("Export list of reporting projects for the given resource", false, new string[] { "CustomPermissions" }, IsReadOnlySafeMethod = true)]
	DataSet UserDataExportReportingProjectList(Guid userUid);

	[BusinessObjectName("UserData", "ExportIssuesRisksDeliverablesDocumentsByGuid")]
	[PSIWebMethod("Exports issues, risks, deliverables, documents data", false, new string[] { "CustomPermissions" }, IsReadOnlySafeMethod = true)]
	string UserDataExportIssuesRisksDeliverablesDocumentsByGuid(Guid userUid);

	[BusinessObjectName("UserData", "ExportIssuesRisksDeliverablesDocumentsByResClaims")]
	[PSIWebMethod("Exports issues, risks, deliverables, documents data", false, new string[] { "CustomPermissions" }, IsReadOnlySafeMethod = true)]
	string UserDataExportIssuesRisksDeliverablesDocumentsByResClaims(string userClaimsAccount);

	[BusinessObjectName("UserData", "ExportAssignmentsHistoryList")]
	[PSIWebMethod("Exports the list of transacations from assignments history user data", false, new string[] { "CustomPermissions" }, IsReadOnlySafeMethod = true)]
	Guid[] UserDataExportAssignmentsHistoryList(Guid userUid);

	[BusinessObjectName("UserData", "ExportAssignmentsHistory")]
	[PSIWebMethod("Exports assignments history user data", false, new string[] { "CustomPermissions" }, IsReadOnlySafeMethod = true)]
	string UserDataExportAssignmentsHistoryDetails(Guid userUid, Guid[] transactionUids);

	[BusinessObjectName("UserData", "ExportUserProperties")]
	[PSIWebMethod("Exports user properties", false, new string[] { "CustomPermissions" }, IsReadOnlySafeMethod = true)]
	string UserDataExportUserProperties(Guid userUid);

	[BusinessObjectName("UserData", "ExportAssignmentsSubmitted")]
	[PSIWebMethod("Exports assignments submitted user data", false, new string[] { "CustomPermissions" }, IsReadOnlySafeMethod = true)]
	string UserDataExportAssignmentsSubmitted(Guid userUid);

	[BusinessObjectName("UserData", "ExportAssignmentsSaved")]
	[PSIWebMethod("Exports assignments saved user data", false, new string[] { "CustomPermissions" }, IsReadOnlySafeMethod = true)]
	string UserDataExportAssignmentsSaved(Guid userUid);

	[BusinessObjectName("UserData", "ExportEngagementList")]
	[PSIWebMethod("Exports the list of engagements for a user", false, new string[] { "CustomPermissions" }, IsReadOnlySafeMethod = true)]
	Guid[] UserDataExportEngagementList(Guid userUid);

	[BusinessObjectName("UserData", "ExportEngagements")]
	[PSIWebMethod("Exports user engagment data from a list of engagements", false, new string[] { "CustomPermissions" }, IsReadOnlySafeMethod = true)]
	string UserDataExportEngagementsDetails(Guid userUid, Guid[] engagementUids);

	[BusinessObjectName("UserData", "ExportDraftResourcePlanDataList")]
	[PSIWebMethod("Export the list of draft user resource plan data", false, new string[] { "CustomPermissions" }, IsReadOnlySafeMethod = true)]
	Guid[] UserDataExportDraftResourcePlanList(Guid userUid);

	[BusinessObjectName("UserData", "ExportDraftResourcePlanData")]
	[PSIWebMethod("Export draft user resource plan data from a list", false, new string[] { "CustomPermissions" }, IsReadOnlySafeMethod = true)]
	string UserDataExportDraftResourcePlansDetails(Guid userUid, Guid[] projectUids);

	[BusinessObjectName("UserData", "ExportPublishedResourcePlanDataList")]
	[PSIWebMethod("Export the list of draft user resource plan data", false, new string[] { "CustomPermissions" }, IsReadOnlySafeMethod = true)]
	Guid[] UserDataExportPublishedResourcePlanList(Guid userUid);

	[BusinessObjectName("UserData", "ExportPublishedResourcePlanData")]
	[PSIWebMethod("Export draft user resource plan data from a list", false, new string[] { "CustomPermissions" }, IsReadOnlySafeMethod = true)]
	string UserDataExportPublishedResourcePlansDetails(Guid userUid, Guid[] projectUids);

	[BusinessObjectName("UserData", "ExportReportingResourcePlanData")]
	[PSIWebMethod("Export user resource plan data", false, new string[] { "CustomPermissions" }, IsReadOnlySafeMethod = true)]
	string UserDataExportReportingResourcePlans(Guid userUid);

	[BusinessObjectName("UserData", "ExportReportingProjectTasks")]
	[PSIWebMethod("Export reporting data for given project's tasks", false, new string[] { "CustomPermissions" }, IsReadOnlySafeMethod = true)]
	string UserDataExportReportingProjectTasks(Guid userUid, Guid projectUid);

	[BusinessObjectName("UserData", "ExportReportingProjectAssignments")]
	[PSIWebMethod("Export reporting data for given project's assignments", false, new string[] { "CustomPermissions" }, IsReadOnlySafeMethod = true)]
	string UserDataExportReportingProjectAssignments(Guid userUid, Guid projectUid);

	[BusinessObjectName("UserData", "ExportReportingProjectResources")]
	[PSIWebMethod("Export reporting data for given project's resources", false, new string[] { "CustomPermissions" }, IsReadOnlySafeMethod = true)]
	string UserDataExportReportingProjectResources(Guid userUid, Guid projectUid);
}
