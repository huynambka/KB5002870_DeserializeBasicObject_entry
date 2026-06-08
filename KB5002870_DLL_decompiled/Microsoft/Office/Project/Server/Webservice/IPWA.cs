using System;
using System.Data;
using System.ServiceModel;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.Office.Project.Server.Utility.JsGrid;

namespace Microsoft.Office.Project.Server.Webservice;

[WebServiceClass("PWA")]
public interface IPWA
{
	[BusinessObjectName("Admin", "QueueDeleteArchivedProjects")]
	[PWAWebMethod("Deletes a project from archive", "CustomPermissions")]
	void AdminQueueDeleteArchivedProjects(Guid[] projectUIDs, Guid[] archiveUIDs);

	[BusinessObjectName("Admin", "ReadCheckedOutCalendars")]
	[PWAWebMethod("Returns all checked out calendars.", "ManageCheckIns", IsReadOnlySafeMethod = true)]
	AdminCheckedOutCalendarsDataSet AdminReadCheckedOutCalendars();

	[BusinessObjectName("Admin", "ReadCheckedOutCustomFields")]
	[PWAWebMethod("Returns all checked out custom fields.", "ManageCheckIns", IsReadOnlySafeMethod = true)]
	AdminCheckedOutCustomFieldsDataSet AdminReadCheckedOutCustomFields();

	[BusinessObjectName("Admin", "ReadCheckedOutLookupTables")]
	[PWAWebMethod("Returns all checked out lookup tables.", "ManageCheckIns", IsReadOnlySafeMethod = true)]
	AdminCheckedOutLookupTablesDataSet AdminReadCheckedOutLookupTables();

	[BusinessObjectName("Admin", "ReadCheckedOutEnterpriseProjects")]
	[PWAWebMethod("Returns all checked out projects. If the user has ManageEnterpriseProjects permission, they will see all projects, otherwise they will see just projects they own.", "CustomPermissions", IsReadOnlySafeMethod = true)]
	AdminCheckedOutProjectsDataSet AdminReadCheckedOutEnterpriseProjects();

	[BusinessObjectName("Admin", "ReadCheckedOutEnterpriseResources")]
	[PWAWebMethod("Returns all checked out resources.", "ManageCheckIns", IsReadOnlySafeMethod = true)]
	AdminCheckedOutResourcesDataSet AdminReadCheckedOutEnterpriseResources();

	[BusinessObjectName("Admin", "ReadCheckedOutEnterpriseResourcePlans")]
	[PWAWebMethod("Returns all checked out resource plans.", "ManageCheckIns", IsReadOnlySafeMethod = true)]
	AdminCheckedOutResourcePlansDataSet AdminReadCheckedOutEnterpriseResourcePlans();

	[BusinessObjectName("Admin", "ReadFilteredProjects")]
	[PWAWebMethod("ReadFilteredProjects", "ManageSecurity", IsReadOnlySafeMethod = true)]
	string AdminReadFilteredProjects(Guid[] previouslyEnteredItems, string filter);

	[BusinessObjectName("Admin", "ReadFilteredResources")]
	[PWAWebMethod("ReadFilteredResources", "ManageSecurity", IsReadOnlySafeMethod = true)]
	string AdminReadFilteredResources(Guid[] previouslyEnteredItems, string filter);

	[BusinessObjectName("Admin", "ReadFilteredUsersAndGroups")]
	[PWAWebMethod("ReadFilteredResources", "LogOn", IsReadOnlySafeMethod = true)]
	string AdminReadFilteredUsersAndGroups(Guid[] previouslyEnteredItems, string filter);

	[BusinessObjectName("Admin", "ReadFilteredUsers")]
	[PWAWebMethod("ReadFilteredResources", "ManageSecurity", IsReadOnlySafeMethod = true)]
	string AdminReadFilteredUsers(Guid[] previouslyEnteredItems, string filter);

	[BusinessObjectName("Admin", "DeleteFiscalYears")]
	[PWAWebMethod("Delete fiscal period objects", "ManageTimesheetAndFinancialPeriods")]
	void AdminDeleteFiscalYears(int[] fiscalYears);

	[BusinessObjectName("Admin", "GetGanttSettingsForGridTyped")]
	[PWAWebMethod("GetGanttSettingsForGridTyped description", "ManageGanttChartAndGroupingFormats", IsReadOnlySafeMethod = true)]
	GanttSettingsDataSet AdminGetGanttSettingsForGridTyped();

	[BusinessObjectName("Admin", "ReadGanttSchemes")]
	[PWAWebMethod("GetGanttSchemes description", true, new string[] { "ManageGanttChartAndGroupingFormats", "ManageViews" }, IsReadOnlySafeMethod = true)]
	GanttSchemesDataSet AdminReadGanttSchemes();

	[BusinessObjectName("Admin", "RenameGanttScheme")]
	[PWAWebMethod("RenameGanttScheme description", "ManageGanttChartAndGroupingFormats")]
	void AdminRenameGanttScheme(Guid GanttSchemeUID, string NewName);

	[BusinessObjectName("Admin", "UpdateGanttSettings")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("UpdateGanttSettings description", "ManageGanttChartAndGroupingFormats")]
	int AdminUpdateGanttSettings(GanttSettingsDataSet dsDelta);

	[BusinessObjectName("Admin", "GetGroupSettingsForGridTyped")]
	[PWAWebMethod("GetGroupSettingsForGridTyped description", true, new string[] { "LogOn" }, IsReadOnlySafeMethod = true)]
	GroupSettingsDataSet AdminGetGroupSettingsForGridTyped();

	[BusinessObjectName("Admin", "ReadGroupSchemes")]
	[PWAWebMethod("GetGroupSchemes description", true, new string[] { "ManageGanttChartAndGroupingFormats", "ManageViews" }, IsReadOnlySafeMethod = true)]
	GroupSchemesDataSet AdminReadGroupSchemes();

	[BusinessObjectName("Admin", "RenameGroupScheme")]
	[PWAWebMethod("RenameGroupScheme description", "ManageGanttChartAndGroupingFormats")]
	void AdminRenameGroupScheme(Guid GroupSchemeUID, string NewName);

	[BusinessObjectName("Admin", "UpdateGroupSettings")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("UpdateGroupSettings description", "ManageGanttChartAndGroupingFormats")]
	int AdminUpdateGroupSettings(GroupSettingsDataSet dsDelta);

	[BusinessObjectName("Admin", "GetAllProjectsAndWorkspaces")]
	[PWAWebMethod("GetAllProjectsAndWorkspaces", "ManageWindowsSharePointServices", IsReadOnlySafeMethod = true)]
	DataSet AdminGetAllProjectsAndWorkspaces();

	[BusinessObjectName("Admin", "GetAllProjectsAndWorkspacesExtended")]
	[PWAWebMethod("Returns all values from GetAllProjectsAndWorkspaces plus additional ones from EPT table", "ManageWindowsSharePointServices", IsReadOnlySafeMethod = true)]
	DataSet AdminGetAllProjectsAndWorkspacesExtended();

	[BusinessObjectName("Admin", "ReadWssInstalledLanguagesAndWebTempalates")]
	[PWAWebMethod("ReadWssInstalledLanguagesAndWebTempalates", true, new string[] { "ManageWindowsSharePointServices", "ManageWorkflow" }, IsReadOnlySafeMethod = true)]
	DataSet AdminReadWssInstalledLanguagesAndWebTempalates();

	[BusinessObjectName("Admin", "SynchronizeMembershipForWssSites")]
	[PWAWebMethod("SynchronizeMembershipForWssSites", "ManageWindowsSharePointServices")]
	void AdminSynchronizeMembershipForWssSites(Guid[] projectUids);

	[BusinessObjectName("Admin", "UpdateFiscalPeriods")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("Update fiscal period", "ManageTimesheetAndFinancialPeriods")]
	void AdminUpdateFiscalPeriods(FiscalPeriodDataSet dsDelta);

	[BusinessObjectName("Admin", "ReadDBCleanableProjects")]
	[PWAWebMethod("Gets the list of projects displayed in DB Cleanup Page", "CleanupProjectServerDatabase", IsReadOnlySafeMethod = true)]
	DataSet AdminReadDBCleanableProjects(bool fFromWorking);

	[BusinessObjectName("Admin", "GetDBCleanableResources")]
	[PWAWebMethod("Gets the list of resources displayed in DB Cleanup Page", "CleanupProjectServerDatabase", IsReadOnlySafeMethod = true)]
	ResourceDataSet AdminGetDBCleanableResources(string filter);

	[BusinessObjectName("Admin", "ReadServerConfigSettings")]
	[ExemptedFromLicenseCheck]
	[PWAWebMethod("Reads the server configuration settings", true, new string[] { "LogOn" }, IsReadOnlySafeMethod = true)]
	WebAdminDataSet AdminReadServerConfigSettings();

	[AuditInfo(/*Could not decode attribute arguments.*/)]
	[BusinessObjectName("Admin", "UpdateServerConfigSettings")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("Update server configuration settings", "ManageServerConfiguration")]
	void AdminUpdateServerConfigSettings(WebAdminDataSet settings);

	[BusinessObjectName("Admin", "ReadConflictingProjects")]
	[PWAWebMethod("Reads the server configuration settings", "ManageServerConfiguration", IsReadOnlySafeMethod = true)]
	DataTable AdminReadConflictingProjects(string sCurrency);

	[BusinessObjectName("Admin", "SetServerCurrency")]
	[PWAWebMethod("Set the currency setting of the server", "ManageServerConfiguration")]
	void AdminSetServerCurrency(string sCurrency);

	[BusinessObjectName("Admin", "ReadActualsProtected")]
	[PWAWebMethod("Reads whether actuals are protected or not.", "LogOn", IsReadOnlySafeMethod = true)]
	bool AdminReadActualsProtected();

	[BusinessObjectName("Admin", "SetResourceEmailLanguage")]
	[PWAWebMethod("Sets the email language for the user", "LogOn")]
	void AdminSetResourceEmailLanguage(int emailLcid);

	[BusinessObjectName("Admin", "GetResourceEmailLanguage")]
	[PWAWebMethod("Gets the email language for the user", "LogOn", IsReadOnlySafeMethod = true)]
	int AdminGetResourceEmailLanguage();

	[BusinessObjectName("Admin", "GetUserProperty")]
	[PWAWebMethod("Gets the specified persisted property for the given user.", "LogOn", IsReadOnlySafeMethod = true)]
	object AdminGetUserProperty(string propname);

	[BusinessObjectName("Admin", "SetUserProperty")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("Sets the specified persisted property for the given user.", "LogOn", IsReadOnlySafeMethod = true)]
	void AdminSetUserProperty(string propname, string propstring, object propdata);

	[BusinessObjectName("Admin", "PersistUserWebpartProperties")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("Set the specified persisted properties for the given user and webpart.", "LogOn", IsReadOnlySafeMethod = true)]
	void AdminPersistUserWebpartProperties(string webpartId, string[] propnames, string[] propstrings, object[] propobjects);

	[BusinessObjectName("Admin", "GetUserWebpartProperties")]
	[PWAWebMethod("Set the specified persisted properties for the given user and webpart.", "LogOn", IsReadOnlySafeMethod = true)]
	DataSet AdminGetUserWebpartProperties(string webpartId);

	[BusinessObjectName("Admin", "ReadSiteMapTyped")]
	[ExemptedFromLicenseCheck]
	[PWAWebMethod("ReadSiteMap", "LogOn", IsReadOnlySafeMethod = true)]
	SiteMapDataSet AdminReadSiteMapTyped();

	[BusinessObjectName("Admin", "GetAllRemindersCount")]
	[PWAWebMethod("Gets all reminders count. Needed by RemindersPart", "LogOn", IsReadOnlySafeMethod = true)]
	int[] AdminGetAllRemindersCount(bool getCountOfTasks, bool getCountOfResourceLateTimesheets, bool getCountOfLateTimesheets, bool getCountOfAdminTaskUpdatesToApprove, bool getCountOfAdminTimesheetsPendingApproval, bool getCountOfAdminTimeOffRequestsToApprove, bool getCountOfStatusReports, bool getCountOfIssues, bool getCountOfRisks, bool getCountOfProjectTimesheetLinesPendingApproval);

	[BusinessObjectName("Admin", "SystemValidate")]
	[PWAWebMethod("This method validates system invariants", "CleanupProjectServerDatabase", IsReadOnlySafeMethod = true)]
	bool AdminSystemValidate(string validationContext, ValidationStore store, ValidationItemType item);

	[BusinessObjectName("Admin", "GetSpecifiedGanttSettingsForGridDS")]
	[PWAWebMethod("Gantt styles for given Gantt scheme uid", "LogOn", IsReadOnlySafeMethod = true)]
	DataSet AdminGetSpecifiedGanttSettingsForGridDS(Guid GanttSchemeUID);

	[BusinessObjectName("Admin", "SpecificItemValidate")]
	[PWAWebMethod("This method validates system invariants for a specific item", "CleanupProjectServerDatabase", IsReadOnlySafeMethod = true)]
	bool AdminSpecificItemValidate(string validationContext, ValidationStore store, ValidationItemType item, Guid itemUid);

	[BusinessObjectName("CubeAdmin", "GetASCubeSetting")]
	[PWAWebMethod("Get the schedule information for one Analysis Server database", false, new string[] { "ManageCubeBuildingService" }, IsReadOnlySafeMethod = true)]
	DataSet CubeAdminGetASCubeSetting();

	[BusinessObjectName("CubeAdmin", "GetCubeBuildStatus")]
	[PWAWebMethod("Get the status of a cube building operation", false, new string[] { "ManageCubeBuildingService" }, IsReadOnlySafeMethod = true)]
	DataSet CubeAdminGetCubeBuildStatus(Guid cubeGuid);

	[BusinessObjectName("CubeAdmin", "GetLastStatus")]
	[PWAWebMethod("GetLastStatus", false, new string[] { "ManageCubeBuildingService" }, IsReadOnlySafeMethod = true)]
	DataSet CubeAdminGetLastStatus(Guid cubeGuid);

	[BusinessObjectName("CubeAdmin", "GetTimeRange")]
	[PWAWebMethod("GetTimeRange", false, new string[] { "ManageCubeBuildingService" }, IsReadOnlySafeMethod = true)]
	DataSet CubeAdminGetTimeRange(Guid cubeGuid);

	[BusinessObjectName("CubeAdmin", "UpdateOlapDatabaseAssocFields")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("UpdateOlapDatabaseAssocFields", false, new string[] { "ManageCubeBuildingService" })]
	void UpdateOlapDatabaseAssocFields(Guid olapDatabaseGuid, FieldsAssocSettingsDataSet fieldsAssocSettingsDataSet);

	[BusinessObjectName("CubeAdmin", "ReadOlapDatabaseAssocFields")]
	[PWAWebMethod("ReadOlapDatabaseAssocFields", false, new string[] { "ManageCubeBuildingService" }, IsReadOnlySafeMethod = true)]
	FieldsAssocSettingsDataSet ReadOlapDatabaseAssocFields(Guid olapDatabaseGuid);

	[BusinessObjectName("CubeAdmin", "SetCubeFieldsSettingsFromListForGroupMeasure")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("SetCubeFieldsSettingsFromListForGroupMeasure", false, new string[] { "ManageCubeBuildingService" })]
	CubeSettingsDataSet SetCubeFieldsSettingsFromListForGroupMeasure(Guid olapDatabaseGuid, BuiltInFieldsGroup[] fieldsGrouping, CubeSettingsDataSet cubesettingsCurrent);

	[BusinessObjectName("CubeAdmin", "SetCubeFieldsSettingsFromListForDimension")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("SetCubeFieldsSettingsFromListForDimension", false, new string[] { "ManageCubeBuildingService" })]
	CubeSettingsDataSet SetCubeFieldsSettingsFromListForDimension(Guid olapDatabaseGuid, CubeSettingsDataSet cubeSettingsDataSet, Guid[] Dim_Project_PropUID_Add, Guid[] Dim_Project_PropUID_Del, Guid[] Dim_Resource_PropUID_Add, Guid[] Dim_Resource_PropUID_Del, Guid[] Dim_Task_PropUID_Add, Guid[] Dim_Task_PropUID_Del, Guid[] Dim_Assignment_PropUID_Add, Guid[] Dim_Assignment_PropUID_Del);

	[BusinessObjectName("CubeAdmin", "SetCubeFieldsSettingsFromListForMeasure")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("SetCubeFieldsSettingsFromListForMeasure", false, new string[] { "ManageCubeBuildingService" })]
	CubeSettingsDataSet SetCubeFieldsSettingsFromListForMeasure(Guid olapDatabaseGuid, CubeSettingsDataSet cubeSettingsDataSet, Guid[] Measure_Project_PropUID_Add, Guid[] Measure_Project_PropUID_Del, Guid[] Measure_Resource_PropUID_Add, Guid[] Measure_Resource_PropUID_Del, Guid[] Measure_Task_PropUID_Add, Guid[] Measure_Task_PropUID_Del, Guid[] Measure_Assignment_PropUID_Add, Guid[] Measure_Assignment_PropUID_Del);

	[BusinessObjectName("ObjectLinkProvider", "UpdateItemLinks")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("UpdateItemLinks", "CustomPermissions")]
	void ObjectLinkProviderUpdateItemLinks(ObjectLinkProviderDataSet dsOlp, PWSLinkDataSet dsPws);

	[BusinessObjectName("Optimizer", "UpdateOptimizerSolutionProperties")]
	[PWAWebMethod("UpdateOptimizerSolutionProperties", "ManagePortfolioAnalyses")]
	bool OptimizerUpdateOptimizerSolutionProperties(Guid analysisUid, Guid solutionUid, string solutionName, bool isTemporary);

	[BusinessObjectName("Project", "ReadProjectOnlyInfo")]
	[PWAWebMethod("Returns information about a project.", "CustomPermissions", IsReadOnlySafeMethod = true)]
	ProjectDataSet ProjectReadProjectOnlyInfo(Guid projectUid);

	[BusinessObjectName("Project", "ReadSyncProjectTeam")]
	[PWAWebMethod("Returns information about a project team.", "CustomPermissions", IsReadOnlySafeMethod = true)]
	ProjectTeamDataSet ProjectReadSyncProjectTeam(Guid projectUid);

	[BusinessObjectName("Project", "CheckProjectExistsInWorkingStore")]
	[PWAWebMethod("Checks whether a project exists in the working store", "CustomPermissions", IsReadOnlySafeMethod = true)]
	bool ProjectCheckProjectExistsInWorkingStore(Guid projectUid);

	[BusinessObjectName("Project", "GetProjectCurrency")]
	[PWAWebMethod("Reads the project currency for a given project", "CustomPermissions", IsReadOnlySafeMethod = true)]
	string ProjectGetProjectCurrency(Guid projectUid);

	[BusinessObjectName("Project", "ReadProjectSet")]
	[PWAWebMethod("Get information about the set of projects in the working store", "ViewProjectCenter", IsReadOnlySafeMethod = true)]
	ProjectDataSet ProjectReadProjectSet(DataStoreEnum dataStore);

	[BusinessObjectName("Project", "ReadProjectsForAddTask")]
	[PWAWebMethod("Returns dataset containing all projects in which the given resource is a team member of and can add a new task for.", "NewTaskAssignment", IsReadOnlySafeMethod = true)]
	DataSet ProjectReadProjectsForAddTask();

	[BusinessObjectName("Project", "ReadTopLevelSummaryTasksForProject")]
	[PWAWebMethod("Returns dataset containing all summary tasks in a given project.", "CustomPermissions", IsReadOnlySafeMethod = true)]
	DataSet ProjectReadTopLevelSummaryTasksForProject(Guid projectUid, DataStoreEnum dataStore);

	[BusinessObjectName("Project", "ReadMyAvailableTasksByProject")]
	[PWAWebMethod("Returns dataset containing all tasks available for the current user under the given project and summary task.  Only tasks in which the user is not already assigned to will be returned.", "CustomPermissions", IsReadOnlySafeMethod = true)]
	DataSet ProjectReadMyAvailableTasksByProject(Guid projectUid, Guid taskID);

	[BusinessObjectName("Project", "GenerateGuids")]
	[PWAWebMethod("Creates N new guids because JavaScript can't", "LogOn", IsReadOnlySafeMethod = true)]
	string ProjectGenerateGuids(uint count);

	[BusinessObjectName("RemoteTextConverter", "ConvertGroup")]
	[PWAWebMethod("Calls RemoteTextConverter for each item", "LogOn", IsReadOnlySafeMethod = true)]
	string RemoteTextConverterConvertGroup(int[] conversionTypes, string[] newValues, bool[] newValuesLocalized, int[] formatTypes, string[] serializedTextConverterConfigurations);

	[BusinessObjectName("RemoteTextConverter", "Convert")]
	[PWAWebMethod("Takes localized new value; returns array of isValid, dataValue, normalizedLocalValue", "LogOn", IsReadOnlySafeMethod = true)]
	string RemoteTextConverterConvert(int conversionType, string newValue, bool newValueLocalized, int formatType, string serializedTextConverterConfiguration);

	[BusinessObjectName("Project", "CheckOutProjectWithResult")]
	[PWAWebMethod("Tries to check out the project. Returns true if check out successful, false if it failed", "LogOn")]
	bool ProjectCheckOutProjectWithResult(Guid projectUid, Guid sessionUid, string sessionDescription);

	[BusinessObjectName("Project", "UpdateTeam")]
	[PWAWebMethod("Update the project team", "CustomPermissions")]
	string ProjectUpdateTeam(string updatesJson, Guid projUid, Guid sessionUid, bool checkInProject);

	[BusinessObjectName("Project", "SyncTeamWithResourcePlan")]
	[PWAWebMethod("Synchronize team with resource plan", "CustomPermissions")]
	string ProjectSyncTeamWithResourcePlan(Guid projUid, Guid sessionUid, bool checkInProject);

	[BusinessObjectName("Project", "GetProjectIsPublished")]
	[PWAWebMethod("GetProjectIsPublished", "CustomPermissions", IsReadOnlySafeMethod = true)]
	int ProjectGetProjectIsPublished(Guid projectUid);

	[BusinessObjectName("Project", "ForceCheckInEnterpriseGlobalProject")]
	[PWAWebMethod("Force check in the enterprise global project.", "ManageCheckIns")]
	void ProjectForceCheckInEnterpriseGlobalProject();

	[BusinessObjectName("Project", "GetDataForPWSWebPart")]
	[PWAWebMethod("Returns data for binding to the grid in the Project Workspace web part", "LogOn", IsReadOnlySafeMethod = true)]
	DataSet ProjectGetDataForPWSWebPart(PWSWebPartViewType viewType);

	[BusinessObjectName("Project", "PWSGetAllTasks")]
	[PWAWebMethod("PWSGetAllTasks", "CustomPermissions", IsReadOnlySafeMethod = true)]
	DataSet ProjectPWSGetAllTasks(Guid projectUid);

	[BusinessObjectName("Project", "PWSGetMyTasks")]
	[PWAWebMethod("PWSGetMyTasks", "CustomPermissions", IsReadOnlySafeMethod = true)]
	DataSet ProjectPWSGetMyTasks(Guid projectUid);

	[BusinessObjectName("Project", "PWSGetTaskDetails")]
	[PWAWebMethod("PWSGetTaskDetails", "CustomPermissions", IsReadOnlySafeMethod = true)]
	DataSet ProjectPWSGetTaskDetails(Guid projectUid, Guid taskUid);

	[BusinessObjectName("Project", "PWSReadTaskName")]
	[PWAWebMethod("Returns task name", "CustomPermissions", IsReadOnlySafeMethod = true)]
	string ProjectPWSReadTaskName(Guid projectUid, Guid taskUid);

	[BusinessObjectName("Project", "ReadPublishableProjectList")]
	[PWAWebMethod("ReadPublishableProjectList", "CustomPermissions", IsReadOnlySafeMethod = true)]
	ProjectDataSet ProjectReadPublishableProjectList();

	[BusinessObjectName("Project", "ReadPDPIntrinsicAndCustomFieldsForProject")]
	[PWAWebMethod("ReadPDPIntrinsicAndCustomFieldsForProject", "CustomPermissions", IsReadOnlySafeMethod = true)]
	ProjectCenterDataSet ProjectReadPDPIntrinsicAndCustomFieldsForProject(Guid projectUid, Guid[] propUids, Guid pdpUid, Guid webPartUid);

	[BusinessObjectName("Project", "QueueUpdatePDPProjectCF")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("QueueUpdatePDPProjectCF", "CustomPermissions")]
	void ProjectQueueUpdatePDPProjectCF(ProjectDataSet inDataSet, Guid pdpUid, Guid webPartUid);

	[BusinessObjectName("Project", "UpdateLastPDPSaved")]
	[PWAWebMethod("UpdateLastPDPSaved", "LogOn")]
	void ProjectUpdateLastPDPSaved(Guid projectUid, Guid pdpUid);

	[BusinessObjectName("Project", "ReadLastPdpSavedAndCheckinStatus")]
	[PWAWebMethod("ReadLastPdpSavedAndCheckinStatus", "LogOn", IsReadOnlySafeMethod = true)]
	DataSet ProjectReadLastPdpSavedAndCheckinStatus(Guid projectUid, bool includePDPStatus);

	[BusinessObjectName("Project", "ReadProjectCount")]
	[PWAWebMethod("ReadProjectCount", "ManageSecurity", IsReadOnlySafeMethod = true)]
	int ProjectReadProjectCount();

	[BusinessObjectName("Project", "ReadProjectsFiltered")]
	[PWAWebMethod("ReadProjectsFiltered", true, new string[] { "ManageSecurity" }, IsReadOnlySafeMethod = true)]
	DataSet ProjectReadProjectsFiltered(string filter);

	[BusinessObjectName("Project", "GuidsToNames")]
	[PWAWebMethod("Returns the names of the project guids specified", "ManageSecurity", IsReadOnlySafeMethod = true)]
	DataSet ProjectGuidsToNames(Guid[] resGuids);

	[BusinessObjectName("Project", "QueueCreateProjectAndCheckOut2")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("Creates a new Project with the option to publish the project", "CustomPermissions")]
	int QueueCreateProjectAndCheckOut2(Guid jobUid, Guid sessionUid, string sessionDescription, ProjectDataSet dataset, bool validateOnly, bool publishProject);

	[BusinessObjectName("QueueSystem", "ReadJobStatusUI")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("Get status of a list of jobs", "ManageQueue", IsReadOnlySafeMethod = true)]
	QueueStatusDataSet QueueSystemReadJobStatusUI(QueueStatusRequestDataSet qsrDS, bool includeWaitTime, string defaultProjName, string defaultOwnerName, QueueConstants.SortColumn sortColumn, QueueConstants.SortOrder sortOrder);

	[BusinessObjectName("QueueSystem", "ReadAllJobStatusUI")]
	[PWAWebMethod("Get status of all jobs", "ManageQueue", IsReadOnlySafeMethod = true)]
	QueueStatusDataSet QueueSystemReadAllJobStatusUI(QueueConstants.JobState[] jobStates, QueueConstants.QueueMsgType[] messageTypes, DateTime fromDate, DateTime toDate, int maxRows, bool includeWaitTime, string defaultProjName, string defaultOwnerName, QueueConstants.SortColumn sortColumn, QueueConstants.SortOrder sortOrder);

	[BusinessObjectName("QueueSystem", "ReadProjectJobStatusUI")]
	[PWAWebMethod("Get status of all jobs for given projects", "CustomPermissions", IsReadOnlySafeMethod = true)]
	QueueStatusDataSet QueueSystemReadProjectJobStatusUI(Guid[] projectGUIDs, QueueConstants.QueueMsgType[] messageTypes, QueueConstants.JobState[] JobCompletionStates, DateTime fromDate, DateTime toDate, int maxRows, bool includeWaitTime, string defaultProjName, string defaultOwnerName, QueueConstants.SortColumn sortColumn, QueueConstants.SortOrder sortOrder);

	[BusinessObjectName("QueueSystem", "ReadMyJobStatusUI")]
	[PWAWebMethod("Get status of all jobs owned by the caller", "LogOn", IsReadOnlySafeMethod = true)]
	QueueStatusDataSet QueueSystemReadMyJobStatusUI(QueueConstants.QueueMsgType[] messageTypes, QueueConstants.JobState[] JobCompletionState, DateTime fromDate, DateTime toDate, int maxRows, bool includeWaitTime, string defaultProjName, string defaultOwnerName, QueueConstants.SortColumn sortColumn, QueueConstants.SortOrder sortOrder);

	[BusinessObjectName("Resource", "GetTeamBuilderResourcesForGridJson")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("GetTeamBuilderResourcesForGridJson", "CustomPermissions", IsReadOnlySafeMethod = true)]
	string ResourceGetTeamBuilderResourcesForGridJson(JsGridSerializerArguments gridSerializerArgs, string queryInfoClassName, Guid matchFilterResourceUid, Guid viewUid, int store, bool clearPersistedProperties);

	[BusinessObjectName("Resource", "CheckResourceHasAssignResourcesPermission")]
	[PWAWebMethod("CheckResourceHasAssignResourcesPermission", "LogOn", IsReadOnlySafeMethod = true)]
	bool ResourceCheckResourceHasAssignResourcesPermission();

	[BusinessObjectName("Resource", "FindValidDefaultAssignmentOwnerResources")]
	[PWAWebMethod("Returns resources that the user can assign and whose RES_NAME or WRES_EMAIL is like Query", "ManageUsersAndGroups", IsReadOnlySafeMethod = true)]
	DataSet ResourceFindValidDefaultAssignmentOwnerResources(string query);

	[BusinessObjectName("Resource", "FindValidTimesheetManagerResources")]
	[PWAWebMethod("Returns resources that have AcceptTimesheets permission and whose RES_NAME or RES_EMAIL is like Query", "ManageUsersAndGroups", IsReadOnlySafeMethod = true)]
	DataSet ResourceFindValidTimesheetManagerResources(string query, Guid timesheetSubject);

	[BusinessObjectName("Resource", "GetResourceAssignmentsForGridJson")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("Get resource assignments for JS grid", "CustomPermissions", IsReadOnlySafeMethod = true)]
	string ResourceGetResourceAssignmentsForGridJson(JsGridSerializerArguments gridSerializerArgs, bool includeSummaryTasks, bool timephased, Guid[] resourceUids, Guid viewUid, int store, string serializedDateEarliest, string serializedDateLatest, bool clearPersistedProperties, bool isOvertimeWorkEnabled, bool isScheduledWorkEnabled);

	[BusinessObjectName("Resource", "ReadResourceCount")]
	[PWAWebMethod("Returns the number of users", true, new string[] { "ManageSecurity", "ManageUsersAndGroups", "CleanupProjectServerDatabase", "ViewProjectCenter", "ViewProjectView" }, IsReadOnlySafeMethod = true)]
	int ResourceReadResourceCount(int resourceFilter);

	[BusinessObjectName("Resource", "ReadResourceListAll")]
	[PWAWebMethod("Returns the RES_UID and RES_NAME of all resources, both active and disabled. Pure users are not included.", "ManageUsersAndGroups", IsReadOnlySafeMethod = true)]
	ResourceDataSet ResourceReadResourceListAll();

	[BusinessObjectName("Resource", "ReadUserListAll")]
	[PWAWebMethod("Returns the RES_UID and RES_NAME of all users, both active and disabled.", true, new string[] { "ManageUsersAndGroups", "ManageSecurity", "ManageWorkflow" }, IsReadOnlySafeMethod = true)]
	ResourceDataSet ResourceReadUserListAll();

	[BusinessObjectName("Resource", "ReadUserSummary")]
	[PWAWebMethod("Returns the RES_UID, RES_NAME, WRES_EMAIL, whether or not the resource is active, and RBS information for the user with the specified RES_UID", "ManageUsersAndGroups", IsReadOnlySafeMethod = true)]
	ResourceDataSet ResourceReadUserSummary(Guid resourceUid);

	[BusinessObjectName("Resource", "ReadCurrentUserSummary")]
	[PWAWebMethod("Returns basic information for the current user.", "LogOn", IsReadOnlySafeMethod = true)]
	ResourceDataSet ResourceReadCurrentUserSummary();

	[BusinessObjectName("Resource", "ReadUserSummariesFilterByNameOrEmail")]
	[PWAWebMethod("Returns the RES_UID, RES_NAME, WRES_EMAIL, whether or not the resources are active, and RBS information for the users that have an email address or name that begin with the filter", true, new string[] { "ManageUsersAndGroups" }, IsReadOnlySafeMethod = true)]
	ResourceDataSet ResourceReadUserSummariesFilterByNameOrEmail(string filter);

	[BusinessObjectName("Resource", "ReadUserSummariesAll")]
	[PWAWebMethod("Returns the RES_UID, RES_NAME, WRES_EMAIL, whether or not the resources are active, and RBS information for all users.", true, new string[] { "CustomPermissions" }, IsReadOnlySafeMethod = true)]
	ResourceDataSet ResourceReadUserSummariesAll();

	[BusinessObjectName("Resource", "UserGuidsToNames")]
	[PWAWebMethod("Returns the names of the user guids specified", "LogOn", IsReadOnlySafeMethod = true)]
	ResourceDataSet ResourceUserGuidsToNames(Guid[] resGuids);

	[BusinessObjectName("Resource", "GuidsToNames")]
	[PWAWebMethod("Returns the names of the resource guids specified", "LogOn", IsReadOnlySafeMethod = true)]
	DataSet ResourceGuidsToNames(Guid[] resGuids);

	[BusinessObjectName("Resource", "UserNamesToGuids")]
	[PWAWebMethod("Returns the guids of the user names specified", "LogOn", IsReadOnlySafeMethod = true)]
	DataSet ResourceUserNamesToGuids(string[] resNames);

	[BusinessObjectName("Resource", "ReadResourceCountUsingCategoryPermissionCheck")]
	[PWAWebMethod("Returns the number of users using a Category Permission check.", "CustomPermissions", IsReadOnlySafeMethod = true)]
	int ResourceReadResourceCountUsingCategoryPermissionCheck(bool usersOnly, Guid[] projUids);

	[BusinessObjectName("Resource", "ReadUserListUsingCategoryPermissionCheck")]
	[PWAWebMethod("Returns the RES_UID and RES_NAME of all users that are active or inactive using a Category Permission check.", "CustomPermissions", IsReadOnlySafeMethod = true)]
	ResourceDataSet ResourceReadUserListUsingCategoryPermissionCheck(ResourceActiveFilter filter, Guid[] projUids);

	[BusinessObjectName("Resource", "GuidsToNamesUsingCategoryPermissionCheck")]
	[PWAWebMethod("Returns the names of the resource guids specified using a Category Permission check.", "CustomPermissions", IsReadOnlySafeMethod = true)]
	DataSet ResourceGuidsToNamesUsingCategoryPermissionCheck(Guid[] resGuids, Guid[] projUids);

	[BusinessObjectName("Resource", "UserNamesToGuidsForTimesheet")]
	[PWAWebMethod("Returns the guids of the user names specified", "LogOn", IsReadOnlySafeMethod = true)]
	DataSet ResourceUserNamesToGuidsForTimesheet(string[] resNames, Guid tsUID);

	[BusinessObjectName("Resource", "UpdateResourceAndAuthorization")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("Updates a single resource and sets their user authorization.", "ManageUsersAndGroups")]
	void ResourceUpdateResourceAndAuthorization(ResourceDataSet resources, ResourceAuthorizationDataSet users, bool validateOnly);

	[BusinessObjectName("Resource", "DeleteResourcesCleanup")]
	[PWAWebMethod("Deletes the specified resources.", "CleanupProjectServerDatabase")]
	void ResourceDeleteResourcesCleanup(Guid[] rscsList);

	[BusinessObjectName("ResourcePlan", "UpdateResourcePlan")]
	[PWAWebMethod("Update the resource plan", "CustomPermissions")]
	string ResourcePlanUpdateResourcePlan(string newResourcesJson, string removedResourcesJson, Guid projUid);

	[BusinessObjectName("ResourcePlan", "GetResourcesInPlan")]
	[PWAWebMethod("GetResourcesInPlan", "CustomPermissions", IsReadOnlySafeMethod = true)]
	ResourcePlanDataSet ResourcePlanGetResourcesInPlan(Guid projectUid);

	[BusinessObjectName("Rules", "GetProjectsForOwner")]
	[PWAWebMethod("Returns a Project Name list for all the projects owned by this manager", "ManageRules", IsReadOnlySafeMethod = true)]
	DataSet RulesGetProjectsForOwner();

	[BusinessObjectName("Rules", "GetMgrResourcesOrderByName")]
	[PWAWebMethod("Returns a Resource Name list for all the resources on projects owned by this manager", "ManageRules", IsReadOnlySafeMethod = true)]
	DataSet RulesGetMgrResourcesOrderByName();

	[BusinessObjectName("Rules", "ReadRulesSummaryForMgr")]
	[PWAWebMethod("Read rule summary info", "ManageRules", IsReadOnlySafeMethod = true)]
	DataSet RulesReadRulesSummaryForMgr();

	[BusinessObjectName("Rules", "ReadProjectsForRule")]
	[PWAWebMethod("Read projects for rule", "ManageRules", IsReadOnlySafeMethod = true)]
	DataSet RulesReadProjectsForRule(Guid ruleUID);

	[BusinessObjectName("Rules", "ReadRevertedProjectsForRule")]
	[PWAWebMethod("Read projects not excluded", "ManageRules", IsReadOnlySafeMethod = true)]
	DataSet RulesReadRevertedProjectsForRule(Guid ruleUID);

	[BusinessObjectName("Rules", "ReadResourcesForRule")]
	[PWAWebMethod("Read resources for rule", "ManageRules", IsReadOnlySafeMethod = true)]
	DataSet RulesReadResourcesForRule(Guid ruleUID);

	[BusinessObjectName("Rules", "ReadRevertedResourcesForRule")]
	[PWAWebMethod("Read resources not excluded", "ManageRules", IsReadOnlySafeMethod = true)]
	DataSet RulesReadRevertedResourcesForRule(Guid ruleUID);

	[BusinessObjectName("Rules", "ReadDelegToResourcesForRule")]
	[PWAWebMethod("Read delegatees for rule", "ManageRules", IsReadOnlySafeMethod = true)]
	DataSet RulesReadDelegToResourcesForRule(Guid ruleUID);

	[BusinessObjectName("Rules", "ReadRevertedDelegToResourcesForRule")]
	[PWAWebMethod("Read delegatees not excluded", "ManageRules", IsReadOnlySafeMethod = true)]
	DataSet RulesReadRevertedDelegToResourcesForRule(Guid ruleUID);

	[BusinessObjectName("Rules", "ReplaceRule")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("Replaces a rule. This is not because it is not safe unless particular rules are followed that would be complex to document.", "ManageRules")]
	void RulesReplaceRule(Guid ruleUID, RulesDataSet ds);

	[BusinessObjectName("Rules", "CopyRule")]
	[PWAWebMethod("Copies an automatic update approval rule", "ManageRules")]
	void RulesCopyRule(Guid ruleUID);

	[BusinessObjectName("Rules", "ReadRule")]
	[PWAWebMethod("Reads a rule for a manager", "ManageRules", IsReadOnlySafeMethod = true)]
	RulesDataSet RulesReadRule(Guid ruleUID);

	[BusinessObjectName("Rules", "ReadRulesFieldList")]
	[PWAWebMethod("Returns the list of fields that can be used for comparisons when specifying criteria for accepting approvals for task updates.", "ManageRules", IsReadOnlySafeMethod = true)]
	RulesFieldListDataSet RulesReadRulesFieldList(int lcid);

	[BusinessObjectName("Rules", "CreateRules")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("Create automatic update approval rules", "ManageRules")]
	void RulesCreateRules(RulesDataSet ds);

	[BusinessObjectName("Rules", "DeleteRules")]
	[PWAWebMethod("Delete automatic update approval rules", "ManageRules")]
	void RulesDeleteRules(Guid[] ruleUIDs);

	[BusinessObjectName("Rules", "QueueProcessRule")]
	[PWAWebMethod("Process an individual rule for a manager", "ManageRules")]
	void RulesQueueProcessRule(Guid jobUID, Guid ruleUID);

	[BusinessObjectName("Rules", "QueueProcessAllRules")]
	[PWAWebMethod("Process all rules for a particular manager", "ManageRules")]
	void RulesQueueProcessAllRules(Guid jobUID);

	[BusinessObjectName("Security", "ReadUserGrantedGlobalPermissions")]
	[ExemptedFromLicenseCheck]
	[PWAWebMethod("ReadGrantedGlobalPermissions", "LogOn", IsReadOnlySafeMethod = true)]
	DataSet SecurityReadUserGrantedGlobalPermissions();

	[BusinessObjectName("Security", "ReadGroupSummariesAll")]
	[PWAWebMethod("Reads summary information for all Groups.", "ManageUsersAndGroups", IsReadOnlySafeMethod = true)]
	SecurityGroupsDataSet SecurityReadGroupSummariesAll();

	[BusinessObjectName("Security", "ReadCategorySummariesAll")]
	[PWAWebMethod("Reads summary information for all Categories.", "ManageSecurity", IsReadOnlySafeMethod = true)]
	SecurityCategoriesDataSet SecurityReadCategorySummariesAll();

	[BusinessObjectName("Security", "ReadGroupListUsingCategoryPermissionCheck")]
	[PWAWebMethod("Reads summary information for all Groups using a Category Permission check.", "CustomPermissions", IsReadOnlySafeMethod = true)]
	SecurityGroupsDataSet SecurityReadGroupListUsingCategoryPermissionCheck(Guid[] projUids);

	[BusinessObjectName("Security", "ReadTemplateGlobalPermissions")]
	[PWAWebMethod("Reads all of a Template's Global Permissions.", "ManageUsersAndGroups", IsReadOnlySafeMethod = true)]
	SecurityTemplatesDataSet SecurityReadTemplateGlobalPermissions(Guid templateUid);

	[BusinessObjectName("Security", "ReadTemplateCategoryPermissions")]
	[PWAWebMethod("Reads all of a Template's Category Permissions.", true, new string[] { "ManageSecurity", "ManageUsersAndGroups" }, IsReadOnlySafeMethod = true)]
	SecurityTemplatesDataSet SecurityReadTemplateCategoryPermissions(Guid templateUid);

	[BusinessObjectName("Security", "ReadTemplateSummariesAll")]
	[PWAWebMethod("Reads summary information for all Templates.", "ManageSecurity", IsReadOnlySafeMethod = true)]
	SecurityTemplatesDataSet SecurityReadTemplateSummariesAll();

	[BusinessObjectName("Security", "SetPermissionMode")]
	[PWAWebMethod("Sets which permission mode the system is operating in: SharePoint (0) or ProjectServer (1)", "ManageSecurity")]
	void SecuritySetPermissionMode(Microsoft.Office.Project.Server.Library.Security.PermissionMode newMode);

	[BusinessObjectName("Statusing", "ReadStatusApprovalsForProjectForGridJson")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("Reads status approvals for the JsGrid.", "CustomPermissions", IsReadOnlySafeMethod = true)]
	string StatusingReadStatusApprovalsForProjectForGridJson(JsGridSerializerArguments gridSerializerArgs, string fromDate, string toDate);

	[BusinessObjectName("Statusing", "ReadStatusApprovalsForProjectForGridJson2")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("Reads status approvals for the JsGrid.", "CustomPermissions", IsReadOnlySafeMethod = true)]
	string StatusingReadStatusApprovalsForProjectForGridJson2(JsGridSerializerArguments gridSerializerArgs, string fromDate, string toDate, int durationFormat, int workFormat, int filter);

	[BusinessObjectName("Statusing", "UpdateApprovalCenterItems")]
	[PWAWebMethod("Set accept/reject information for submitted Approval Center items.", "ViewApprovals")]
	void StatusingUpdateApprovalCenterItems(string approvals, bool accept, Guid nextApprover, string comment);

	[BusinessObjectName("Statusing", "ReadTaskContacts")]
	[PWAWebMethod("Returns a dataset containing contact information for a given task and assignment.", "CustomPermissions", IsReadOnlySafeMethod = true)]
	StatusingTaskContactDataSet StatusingReadTaskContacts(Guid taskGuid, Guid assnGuid);

	[BusinessObjectName("Statusing", "ReadStatusForStatusingViews")]
	[PWAWebMethod("Gets Statusing data for the current user.  Pass in a guid of a specific assignment, or Guid.Empty for all assignments the current resource owns.", "CustomPermissions", IsReadOnlySafeMethod = true)]
	StatusingDataSet StatusingReadStatusForStatusingViews(Guid assnid, DateTime mindate, DateTime maxdate);

	[BusinessObjectName("Statusing", "ReadTeamStatusForStatusingViews")]
	[PWAWebMethod("Gets Statusing data for the current user's team resources. ", "CustomPermissions", IsReadOnlySafeMethod = true)]
	StatusingDataSet StatusingReadTeamStatusForStatusingViews(DateTime mindate, DateTime maxdate);

	[BusinessObjectName("Statusing", "ReadWssLinksForTask")]
	[PWAWebMethod("Returns WSS link data for a specified task.", "CustomPermissions", IsReadOnlySafeMethod = true)]
	StatusingTaskLinksDataSet StatusingReadWssLinksForTask(Guid projectUid, Guid taskUid);

	[BusinessObjectName("Statusing", "ReadTaskDataForAddTask")]
	[PWAWebMethod("Returns data for a specified saved task to be used on the Add Task page.", "CustomPermissions", IsReadOnlySafeMethod = true)]
	DataSet StatusingReadTaskDataForAddTask(Guid projguid, Guid taskguid);

	[BusinessObjectName("Statusing", "ReadLookupTableForProjectCustomField")]
	[PWAWebMethod("Returns data for project lookup table for specified project custom field.", "CustomPermissions", IsReadOnlySafeMethod = true)]
	LookupTableDataSet StatusingReadLookupTableForProjectCustomField(Guid projGuid, Guid cfGuid);

	[BusinessObjectName("Statusing", "ReadLookupTableForEnterpriseCustomField")]
	[PWAWebMethod("Returns data for enterprise lookup table for specified enterprise custom field.", "CustomPermissions", IsReadOnlySafeMethod = true)]
	LookupTableDataSet StatusingReadLookupTableForEnterpriseCustomField(Guid projGuid, Guid cfGuid, int lcid);

	[BusinessObjectName("Statusing", "SendGridUpdatesForNodeConsistency")]
	[PWAWebMethod("Process grid changes through node consistency", "CustomPermissions")]
	string StatusingSendGridUpdatesForNodeConsistency(string unvalidatedChangesJson, string validatedChangesJson, string projectAssignmentsMap, bool compressGuids, string timephasedStart, string timephasedEnd, int durationType, int workType, int dateFormat, bool doSave);

	[BusinessObjectName("Statusing", "SubmitStatusJson")]
	[PWAWebMethod("Submits modified saved assignments to the PM for approval.", "CustomPermissions")]
	string StatusingSubmitStatusJson(Guid[] updateGuids, string comment);

	[BusinessObjectName("Statusing", "CheckSubmittedStatusApprovals")]
	[PWAWebMethod("Get number of transactions submitted to the PM for approval and to be processed in queue for a project.", "CustomPermissions", IsReadOnlySafeMethod = true)]
	bool StatusingCheckSubmittedStatusApprovals(Guid projUid, out int submittedTransactions, out int processingTransactions);

	[BusinessObjectName("StatusReports", "CreateRequest")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("Create Request", "EditStatusReportRequest")]
	void StatusReportsCreateRequest(StatusReportsDataSet ds);

	[BusinessObjectName("StatusReports", "ReadRequests")]
	[PWAWebMethod("Read Status Report Requests for the specified array of guids. Specify Sender or Receiver read mode", "CustomPermissions", IsReadOnlySafeMethod = true)]
	StatusReportsDataSet StatusReportsReadRequests(Guid[] srUid, SRConstants.ReadMode readMode, bool ReadInactive);

	[BusinessObjectName("StatusReports", "ReadRequestSummaries")]
	[PWAWebMethod("Read Status Report Request Summaries. Specify Sender or Receiver read mode", "CustomPermissions", IsReadOnlySafeMethod = true)]
	StatusReportsDataSet StatusReportsReadRequestSummaries(SRConstants.ReadMode readMode);

	[BusinessObjectName("StatusReports", "UpdateRequest")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("Update Request", "EditStatusReportRequest")]
	void StatusReportsUpdateRequest(StatusReportsDataSet dsNew);

	[BusinessObjectName("StatusReports", "CreateResponse")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("Create Status Report response", "LogOn")]
	void StatusReportsCreateResponse(StatusReportsDataSet ds);

	[BusinessObjectName("StatusReports", "ReadResponses")]
	[PWAWebMethod("Read Responses", "CustomPermissions", IsReadOnlySafeMethod = true)]
	StatusReportsDataSet StatusReportsReadResponses(Guid[] srRespUid);

	[BusinessObjectName("StatusReports", "UpdateResponse")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("Update Response", "LogOn")]
	void StatusReportsUpdateResponse(StatusReportsDataSet ds);

	[BusinessObjectName("StatusReports", "ReadAvailablePeriods")]
	[PWAWebMethod("Read Available Periods", true, new string[] { "EditStatusReportRequest", "LogOn" }, IsReadOnlySafeMethod = true)]
	StatusReportsDataSet StatusReportsReadAvailablePeriods(Guid srUid, Guid resUid);

	[BusinessObjectName("StatusReports", "ReadMergedResponses")]
	[PWAWebMethod("Read responses for Response View page", "EditStatusReportRequest", IsReadOnlySafeMethod = true)]
	DataSet StatusReportsReadMergedResponses(string csvRespUid);

	[BusinessObjectName("StatusReports", "ReadMatchingResponses")]
	[PWAWebMethod("Read Matching Responses for SrTeam page", "EditStatusReportRequest", IsReadOnlySafeMethod = true)]
	DataSet StatusReportsReadMatchingResponses(Guid srUid);

	[BusinessObjectName("StatusReports", "ReadUnmatchedResponses")]
	[PWAWebMethod("Read unmatched responses for SrTeam page", "EditStatusReportRequest", IsReadOnlySafeMethod = true)]
	DataSet StatusReportsReadUnmatchedResponses(Guid srUid);

	[BusinessObjectName("StatusReports", "MatchResponses")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("Match Responses", "LogOn")]
	void StatusReportsMatchResponses(StatusReportsDataSet dsMatched);

	[BusinessObjectName("StatusReports", "ReadArchivePageData")]
	[PWAWebMethod("Read Archive Page Data", "LogOn", IsReadOnlySafeMethod = true)]
	StatusReportsDataSet StatusReportsReadArchivePageData();

	[BusinessObjectName("StatusReports", "ReadDefaultSections")]
	[PWAWebMethod("Read default status report section data", "EditStatusReportRequest", IsReadOnlySafeMethod = true)]
	DataSet StatusReportsReadDefaultSections();

	[BusinessObjectName("StatusReports", "ReadMiscResponses")]
	[PWAWebMethod("Read Miscellaneous Status Reports", "LogOn", IsReadOnlySafeMethod = true)]
	DataSet StatusReportsReadMiscResponses();

	[BusinessObjectName("StatusReports", "DeleteStatusReportsOlderThan")]
	[PWAWebMethod("Deletes the status reports that fit the criteria", "CleanupProjectServerDatabase")]
	void StatusReportsDeleteStatusReportsOlderThan(DateTime olderThanDate);

	[BusinessObjectName("TimeSheet", "ReadCurrentAssignments")]
	[PWAWebMethod("Get all assignments available to add to a timesheet", "CustomPermissions", IsReadOnlySafeMethod = true)]
	DataSet TimeSheetReadCurrentAssignments(Guid tsUID);

	[BusinessObjectName("TimeSheet", "GetResourceTimesheetMgr")]
	[PWAWebMethod("Get timesheet manager name", "CustomPermissions", IsReadOnlySafeMethod = true)]
	DataSet TimeSheetGetResourceTimesheetMgr(Guid resUID);

	[BusinessObjectName("View", "ManagerReadView")]
	[PWAWebMethod("ViewManagerReadView", "ManageViews", IsReadOnlySafeMethod = true)]
	PWAViewReportsDataSet ViewManagerReadView(Guid view_uid);

	[BusinessObjectName("View", "CheckDuplicateViewName")]
	[PWAWebMethod("Check whether the view name is dup to any existing view names", "ManageViews", IsReadOnlySafeMethod = true)]
	bool ViewCheckDuplicateViewName(int viewType, string viewName);

	[BusinessObjectName("View", "GetAllPortfolioFieldsAndTypesTyped")]
	[PWAWebMethod("GetAllPortfolioFieldsAndTypes", "LogOn", IsReadOnlySafeMethod = true)]
	ViewFieldsDataSet ViewGetAllPortfolioFieldsAndTypesTyped();

	[BusinessObjectName("View", "GetAllProjectFieldsAndTypesTyped")]
	[PWAWebMethod("GetAllProjectFieldsAndTypes", "LogOn", IsReadOnlySafeMethod = true)]
	ViewFieldsDataSet ViewGetAllProjectFieldsAndTypesTyped(Guid table_uid);

	[BusinessObjectName("View", "GetAllResRegFieldsAndTypesTyped")]
	[PWAWebMethod("GetAllResRegFieldsAndTypes", "LogOn", IsReadOnlySafeMethod = true)]
	ViewFieldsDataSet ViewGetAllResRegFieldsAndTypesTyped();

	[BusinessObjectName("View", "GetViewReportsByType")]
	[PWAWebMethod("GetViewReportsByType", "LogOn", IsReadOnlySafeMethod = true)]
	DataSet ViewGetViewReportsByType(ViewConstants.ViewType viewType, Guid tsUID);

	[BusinessObjectName("WinProj", "GetEGlobalProjectGuid")]
	[PWAWebMethod("GetEGlobalProjectGuid", "LogOn", IsReadOnlySafeMethod = true)]
	Guid WinProjGetEGlobalProjectGuid();

	[BusinessObjectName("Optimizer", "PlannerQueueCreateBaselineOrTemporarySolution")]
	[PWAWebMethod("PlannerQueueCreateBaselineOrTemporarySolution", "ManagePortfolioAnalyses")]
	string PlannerQueueCreateBaselineOrTemporarySolution(Guid analysisUid, Guid optimizerSolutionUid, Guid oldSolutionUid, string[] solutionOptions, string solutionGridChangesJson, string[] costPerRoleValues);

	[BusinessObjectName("Optimizer", "GetPlannerSolutionReportJSON")]
	[PWAWebMethod("GetPlannerSolutionReportJSON", "ManagePortfolioAnalyses", IsReadOnlySafeMethod = true)]
	string OptimizerGetPlannerSolutionReportJSON(int reportType, Guid analysisUid, Guid solutionUid, string[] sortColNames, bool[] sortColOrders, Guid[] projUids, Guid[] roleUids, string fromDate, string toDate);

	[BusinessObjectName("Optimizer", "GetPlannerRequestAvailabilityReportJSON")]
	[PWAWebMethod("GetPlannerRequestAvailabilityReportJSON", "ManagePortfolioAnalyses", IsReadOnlySafeMethod = true)]
	string OptimizerGetPlannerRequestAvailabilityReportJSON(Guid analysisUid, Guid solutionUid, Guid[] projUids, Guid[] roleUids, string fromDate, string toDate, Guid viewUid, string[] sortColNames, bool[] sortColOrders, int sortGridType, long utcOffsetTicks);

	[BusinessObjectName("Optimizer", "PlannerUpdateSolutionProperties")]
	[PWAWebMethod("UpdatePlannerSolutionProperties", "ManagePortfolioAnalyses")]
	void PlannerUpdateSolutionProperties(Guid solutionUid, string solutionName, bool temporary);

	[BusinessObjectName("Optimizer", "PlannerGetTemporarySolutionUid")]
	[PWAWebMethod("GetPlannerTemporarySolutionUid", "ManagePortfolioAnalyses", IsReadOnlySafeMethod = true)]
	Guid PlannerGetTemporarySolutionUid(Guid optimizerSolutionUid);

	[BusinessObjectName("Optimizer", "ReadOptimizerSolutions")]
	[PWAWebMethod("OptimizerReadOptimizerSolutions", "ManagePortfolioAnalyses", IsReadOnlySafeMethod = true)]
	OptimizerSolutionDataSet OptimizerReadOptimizerSolutions(Guid analysisUid, Guid[] solutionUids);

	[BusinessObjectName("Optimizer", "GetTemporaryOptimizerSolutionUid")]
	[PWAWebMethod("GetTemporaryOptimizerSolutionUid", "ManagePortfolioAnalyses", IsReadOnlySafeMethod = true)]
	Guid OptimizerGetTemporaryOptimizerSolutionUid(Guid analysisUid);

	[BusinessObjectName("Optimizer", "PlannerReadSolutions")]
	[PWAWebMethod("PlannerReadSolutions", "ManagePortfolioAnalyses", IsReadOnlySafeMethod = true)]
	PlannerSolutionDataSet PlannerReadSolutions(Guid optimizerSolutionUid, Guid[] solutionUids);

	[BusinessObjectName("Optimizer", "ReadMetricsValuesForOptimizerSolutions")]
	[PWAWebMethod("ReadMetricsValuesForOptimizerSolutions", "ManagePortfolioAnalyses", IsReadOnlySafeMethod = true)]
	OptimizerMetricValue[] OptimizerReadMetricsValuesForOptimizerSolutions(Guid analysisUid, Guid[] solutionUIDs);

	[BusinessObjectName("Optimizer", "ReadMetricsValuesForPlannerSolutions")]
	[PWAWebMethod("ReadMetricsValuesForPlannerSolutions", "ManagePortfolioAnalyses", IsReadOnlySafeMethod = true)]
	OptimizerMetricValue[] OptimizerReadMetricsValuesForPlannerSolutions(Guid analysisUid, Guid[] solutionUIDs);

	[BusinessObjectName("Workflow", "ReadPDPsForProject")]
	[PWAWebMethod("WorkflowReadPDPsForProject", "LogOn", IsReadOnlySafeMethod = true)]
	PDPItem[] WorkflowReadPDPsForProject(Guid proj_uid);

	[BusinessObjectName("Project", "ReadIssueAndRiskDataFromReportingStore")]
	[PWAWebMethod("Reads the count of issues or risks assigned to the current user", "LogOn", IsReadOnlySafeMethod = true)]
	DataTable ProjectReadIssueAndRiskDataFromReportingStore(PWSListTemplateType templateType);

	[BusinessObjectName("Project", "QueueSynchronizeSPList")]
	[PWAWebMethod("QueueSynchronizeSPList", "CustomPermissions")]
	void ProjectQueueSynchronizeSPList(Guid jobUid, Guid projectUid, PWSListTemplateType templateType);

	[BusinessObjectName("Optimizer", "QueueCreateOptimizerSolutionJSON")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("QueueCreateOptimizerSolutionJSON", "ManagePortfolioAnalyses", IsReadOnlySafeMethod = true)]
	string OptimizerQueueCreateOptimizerSolutionJSON(Guid analysisUid, Guid oldSolutionUid, string solutionName, Guid[] constraintUids, string[] constraintLimits, OptimizerSolutionUpdate[] solutionUpdates, bool useDependencies, bool reloadConstraints, bool isTemporary, bool isBaseline);

	[BusinessObjectName("Optimizer", "GetOptimizerSolutionDashboardJSON")]
	[PWAWebMethod("GetOptimizerSolutionDashboardJSON", "ManagePortfolioAnalyses", IsReadOnlySafeMethod = true)]
	string OptimizerGetOptimizerSolutionDashboardJSON(Guid solutionUid, Guid[] constraintUids, bool refreshConstraints, string[] sortColNames, bool[] sortColOrders, Guid[] compareToProjUids, int[] compareToProjStatuses, Guid viewUid, long utcOffsetTicks);

	[BusinessObjectName("Optimizer", "GetPlannerSolutionDashboardJSON")]
	[PWAWebMethod("GetPlannerSolutionDashboardJSON", "ManagePortfolioAnalyses", IsReadOnlySafeMethod = true)]
	string OptimizerGetPlannerSolutionDashboardJSON(Guid solutionUid, Guid viewUid, string[] sortColNames, bool[] sortColOrders, string compareToProjectStatusesJson, string unchangedStartDatesJson, long utcOffsetTicks);

	[BusinessObjectName("Project", "ReadProjectImpactsForPWA")]
	[PWAWebMethod("ReadProjectImpactsForPWA", "CustomPermissions", IsReadOnlySafeMethod = true)]
	ProjectImpactDataSet ProjectReadProjectImpactsForPWA(Guid projectUid, Guid pdpUid, Guid webPartUid);

	[BusinessObjectName("Project", "QueueUpdateProjectImpactsForPWA")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("QueueUpdateProjectImpactsForPWA", "CustomPermissions")]
	void ProjectQueueUpdateProjectImpactsForPWA(Guid jobUid, Guid sessionUid, ProjectImpactDataSet projectImpactDataSet, Guid pdpUid, Guid webPartUid);

	[BusinessObjectName("Optimizer", "UpdateOptimizerAnalysisMetrics")]
	[PWAWebMethod("UpdateOptimizerAnalysisMetrics", "ManagePortfolioAnalyses")]
	bool OptimizerUpdateOptimizerAnalysisMetrics(Guid analysisUid, Guid[] metricUIDs, int metricType, int metricUsage);

	[BusinessObjectName("Optimizer", "GetOptimizerSolutionTotalsMetricJSON")]
	[PWAWebMethod("GetOptimizerSolutionTotalsMetricJSON", "ManagePortfolioAnalyses", IsReadOnlySafeMethod = true)]
	string OptimizerGetOptimizerSolutionTotalsMetricJSON(Guid analysisUid, Guid solutionUid, bool forOptimizer);

	[BusinessObjectName("Optimizer", "ReadOptimizerAnalysisMetrics")]
	[PWAWebMethod("ReadOptimizerAnalysisMetrics", "ManagePortfolioAnalyses", IsReadOnlySafeMethod = true)]
	DataTable OptimizerReadOptimizerAnalysisMetrics(Guid analysisUid, int metricType, int metricUsage);

	[BusinessObjectName("Project", "ValidateRequiredProjectSummaryData")]
	[PWAWebMethod("ValidateRequiredProjectSummaryData", "CustomPermissions", IsReadOnlySafeMethod = true)]
	DataSet ProjectValidateRequiredProjectSummaryData(Guid projectUid, int validationLevel);

	[BusinessObjectName("Workflow", "UpdateWorkflowStatus")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("WorkflowUpdateWorkflowStatus", "ManageWorkflow")]
	void WorkflowUpdateWorkflowStatus(WorkflowDataSet workflowDS);

	[BusinessObjectName("Workflow", "RegisterForEvent")]
	[PWAWebMethod("WorkflowRegisterForEvent", "ManageWorkflow")]
	void WorkflowRegisterForEvent(Guid instanceUid, string eventName, Guid correlationId, Guid subscriptionUid);

	[BusinessObjectName("Workflow", "UnregisterForEvent")]
	[PWAWebMethod("WorkflowUnregisterForEvent", "ManageWorkflow")]
	void WorkflowUnregisterForEvent(Guid subscriptionUid);

	[BusinessObjectName("Workflow", "GetEventSubscriptionCount")]
	[PWAWebMethod("WorkflowGetEventSubscriptionCount", "ManageWorkflow", IsReadOnlySafeMethod = true)]
	int WorkflowGetEventSubscriptionCount(Guid instanceUid, string eventName, Guid correlationId);

	[BusinessObjectName("Workflow", "ReadCurrentWorkflowStage")]
	[PWAWebMethod("WorkflowReadCurrentWorkflowStage", "CustomPermissions", IsReadOnlySafeMethod = true)]
	string WorkflowReadCurrentWorkflowStage(Guid projectUid);

	[BusinessObjectName("UserDelegation", "ActivateDelegation")]
	[PWAWebMethod("ActivateDelegation", "CustomPermissions")]
	void UserDelegationActivateDelegation(Guid delegationUid);

	[BusinessObjectName("UserDelegation", "DeactivateDelegation")]
	[PWAWebMethod("DeactivateDelegation", "CustomPermissions")]
	void UserDelegationDeactivateDelegation(Guid resUid);

	[BusinessObjectName("UserDelegation", "ReadDelegableResources")]
	[PWAWebMethod("ReadDelegableResources", true, new string[] { "ManageMyDelegations", "ManageMyResourceDelegations" }, IsReadOnlySafeMethod = true)]
	ResourceDataSet UserDelegationReadDelegableResources();

	[BusinessObjectName("UserDelegation", "DeleteDelegationsBefore")]
	[PWAWebMethod("DeleteDelegationsBefore", "CleanupProjectServerDatabase")]
	void UserDelegationDeleteDelegationsBefore(DateTime endDate);

	[BusinessObjectName("UserDelegation", "ReadManageableResources")]
	[PWAWebMethod("ReadManageableResources", "ManageMyResourceDelegations", IsReadOnlySafeMethod = true)]
	ResourceDataSet UserDelegationReadManageableResources();

	[BusinessObjectName("Optimizer", "GetOptimizerAnalysisSelectedProjectsJSON")]
	[PWAWebMethod("GetOptimizerAnalysisSelectedProjectsJSON", "ManagePortfolioAnalyses", IsReadOnlySafeMethod = true)]
	string OptimizerGetOptimizerAnalysisSelectedProjectsJSON(Guid[] projectUids, Guid viewUid, string[] sortColumnNames, bool[] sortColumnOrders, long utcOffsetTicks);

	[BusinessObjectName("Optimizer", "ReadPlannerEfficientFrontier")]
	[PWAWebMethod("ReadPlannerEfficientFrontier", "ManagePortfolioAnalyses", IsReadOnlySafeMethod = true)]
	PlannerSolutionDataSet OptimizerReadPlannerEfficientFrontier(Guid analysisUid, Guid selectedSolutionUid);

	[BusinessObjectName("QueueSystem", "ReadAllJobStatusForCorrelation")]
	[PWAWebMethod("Get a DataSet for all jobs with the given correlation", "ManageQueue", IsReadOnlySafeMethod = true)]
	QueueStatusDataSet QueueSystemReadAllJobStatusForCorrelation(Guid correlationUid);

	[BusinessObjectName("Driver", "GetDriverUidsWithProjectImpactValues")]
	[PWAWebMethod("Returns an array of distinct Driver guids that have associated Project Impact Values", true, new string[] { "ManagePrioritizations", "ManageDrivers" }, IsReadOnlySafeMethod = true)]
	Guid[] DriverGetDriverUidsWithProjectImpactValues();

	[BusinessObjectName("Workflow", "ReadProjectListByEnterpriseProjectTypeJSON")]
	[PWAWebMethod("ReadProjectListByEnterpriseProjectTypeJSON", "ManageWorkflow", IsReadOnlySafeMethod = true)]
	string WorkflowReadProjectListByEnterpriseProjectTypeJSON(Guid enterpriseProjectTypeUid, string[] sortColumnNames, bool[] sortColumnOrders);

	[BusinessObjectName("Optimizer", "ReadEfficientFrontier")]
	[PWAWebMethod("ReadEfficientFrontier", "ManagePortfolioAnalyses", IsReadOnlySafeMethod = true)]
	OptimizerSolutionDataSet OptimizerReadEfficientFrontier(Guid analysisUid, Guid selectedSolutionUid);

	[BusinessObjectName("Driver", "NormalizePriorityValuesJSON")]
	[PWAWebMethod("Given a DriverPrioritizationDataSet, normalizes all of the non-null DRIVER_PRIORITY values", "ManagePrioritizations", IsReadOnlySafeMethod = true)]
	string DriverNormalizePriorityValuesJSON(Guid prioritizationUid, Guid[] keyUids, double[] percentValues, string[] percentValuesLocalized);

	[BusinessObjectName("Optimizer", "QueueRefreshPlannerData")]
	[PWAWebMethod("QueueRefreshPlannerData", "ManagePortfolioAnalyses")]
	string OptimizerQueueRefreshPlannerData(Guid analysisUid);

	[BusinessObjectName("Workflow", "ReadDependenciesOnPDP")]
	[PWAWebMethod("ReadDependenciesOnPDP", "ManageWorkflow", IsReadOnlySafeMethod = true)]
	DataSet WorkflowReadDependenciesOnPDP(Guid pdpUid);

	[BusinessObjectName("Statusing", "ReadStatusApprovalHistoryForGridJson")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("Gets status approval history data", "ViewApprovals", IsReadOnlySafeMethod = true)]
	string StatusingReadStatusApprovalHistoryForGridJson(JsGridSerializerArguments gridSerializerArgs, string filter, string fromDate, string toDate);

	[BusinessObjectName("Statusing", "DeleteStatusApprovalHistories")]
	[PWAWebMethod("Deletes status approval history data", "CustomPermissions")]
	void StatusingDeleteStatusApprovalHistories(Guid[] historyUids);

	[BusinessObjectName("LookupTable", "ReadLocalLookupTablesByUids")]
	[PWAWebMethod("Reads local lookup table definitions for the specified project", "CustomPermissions", IsReadOnlySafeMethod = true)]
	LookupTableDataSet LookupTableReadLocalLookupTablesByUids(Guid projUid, Guid[] ltUidList);

	[BusinessObjectName("Project", "ProcessProjectsToOpenFromProjectCenter")]
	[PWAWebMethod("Takes a comma delimited list of projects and returns the list of the names that calling user has permissions for", "CustomPermissions", IsReadOnlySafeMethod = true)]
	string[] ProjectProcessProjectsToOpenFromProjectCenter(Guid[] projectUids, bool openReadOnly);

	[BusinessObjectName("StatusReports", "ReadUsersForStatusReports")]
	[PWAWebMethod("Reads a list of active users", "LogOn", IsReadOnlySafeMethod = true)]
	DataSet StatusReportsReadUsersForStatusReports();

	[BusinessObjectName("Workflow", "CleanUpDeletedPDPUsage")]
	[PWAWebMethod("WorkflowCleanUpDeletedPDPUsage", "ManageWorkflow")]
	void WorkflowCleanUpDeletedPDPUsage(Guid pdpUid);

	[BusinessObjectName("Driver", "ReadDriverImpactStatements")]
	[PWAWebMethod("Retrieve the impact statements for specified list of drivers", true, new string[] { "ManageDrivers", "ManagePrioritizations", "ManagePortfolioAnalyses" }, IsReadOnlySafeMethod = true)]
	DriverDataSet DriverReadDriverImpactStatements(Guid[] driverUidList);

	[BusinessObjectName("Resource", "GetTeamBuilderTeamForGridJson")]
	[PWAWebMethod("GetTeamBuilderTeamForGridJson", "CustomPermissions", IsReadOnlySafeMethod = true)]
	string ResourceGetTeamBuilderTeamForGridJson(string queryInfoClassName, Guid projectUid, int store);

	[BusinessObjectName("Admin", "ReadSubwebNames")]
	[PWAWebMethod("AdminReadSubwebNames", IsReadOnlySafeMethod = true)]
	[RequiresFarmAdmin]
	DataSet AdminReadSubwebNames(Guid[] webAppUids);

	[BusinessObjectName("Statusing", "ReadTeamTasksForGridJson")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("Reads team assignments for Team Task webpart", "CustomPermissions", IsReadOnlySafeMethod = true)]
	string StatusingReadTeamTasksForGridJson(JsGridSerializerArguments gridSerializerArgs, Guid viewUid);

	[BusinessObjectName("Statusing", "UpdateTeamTasks")]
	[PWAWebMethod("Reassigns Team Tasks", "CustomPermissions")]
	void StatusingUpdateTeamTasks(string updateXml);

	[BusinessObjectName("Optimizer", "GetAnalysisResourceCount")]
	[PWAWebMethod("Returns the number of resources involved in an analysis.", "ManagePortfolioAnalyses", IsReadOnlySafeMethod = true)]
	int PlannerGetAnalysisResourceCount(Guid roleCustomFieldGuid, string projUids, Guid deptGuid, Guid rbsGuid);

	[BusinessObjectName("View", "GetResourceAssignmentFieldsAndTypesTyped")]
	[PWAWebMethod("GetResourceAssignmentFieldsAndTypes", "LogOn", IsReadOnlySafeMethod = true)]
	ViewFieldsDataSet ViewGetResourceAssignmentFieldsAndTypesTyped();

	[BusinessObjectName("Project", "GetEnterpriseStandardCalendarUid")]
	[PWAWebMethod("Returns the guid of the enterprise standard calendar.", "LogOn", IsReadOnlySafeMethod = true)]
	Guid ProjectGetEnterpriseStandardCalendarUid();

	[BusinessObjectName("Resource", "GetResourceCenterResourceSelectionDataJson")]
	[PWAWebMethod("GetResourceCenterResourceSelectionDataJson", "CustomPermissions", IsReadOnlySafeMethod = true)]
	string ResourceGetResourceCenterResourceSelectionDataJson(string resUids);

	[BusinessObjectName("Project", "IsMasterProject")]
	[PWAWebMethod("Specifies whether this project is a master project", "LogOn", IsReadOnlySafeMethod = true)]
	bool ProjectIsMasterProject(Guid projectUid);

	[BusinessObjectName("Workflow", "ReadEptForGridJson")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("Reads EPT list for EPTSatellite", "CustomPermissions", IsReadOnlySafeMethod = true)]
	string WorkflowReadEptForGridJson(JsGridSerializerArguments gridSerializerArgs, string filter);

	[BusinessObjectName("Optimizer", "GetPrioritiesUsingCustomFieldsGridJson")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("OptimizerGetPrioritiesUsingCustomFieldsGridJson", "ManagePortfolioAnalyses", IsReadOnlySafeMethod = true)]
	string OptimizerGetPrioritiesUsingCustomFieldsGridJson(JsGridSerializerArguments gridSerializerArgs, Guid analysisUid, Guid[] addedCustomFieldUids, Guid[] removedCustomFieldUids, string changesJson);

	[BusinessObjectName("Optimizer", "QueueUpdateAnalysisPriorityDataJson")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("OptimizerQueueUpdateAnalysisPriorityDataJson", "ManagePortfolioAnalyses")]
	string OptimizerQueueUpdateAnalysisPriorityDataJson(Guid analysisUid, AnalysisPriorityData[] priorityData);

	[BusinessObjectName("TimeSheet", "ReadTimeSheetSettingsAndPeriod")]
	[PWAWebMethod("Reads the timesheet settings data and the period information", "LogOn", IsReadOnlySafeMethod = true)]
	TimeSheetSettingsAndPeriodDataSet TimeSheetReadTimeSheetSettingsAndPeriod(Guid? requestedTimeSheetUid, Guid? requestedTimePeriodUid, DateTime? requestedDate);

	[BusinessObjectName("DrilldownRouting", "GetProjectDrilldownInformation")]
	[PWAWebMethod("GetProjectDrilldownInformation", "CustomPermissions", IsReadOnlySafeMethod = true)]
	ProjectDrillDownInfo GetProjectDrilldownInformation(Guid projectUid, string userPropToClear, int returnLocationId, bool useProjectVisibilityMode);

	[BusinessObjectName("Workflow", "GetProjectFieldPartInformation")]
	[PWAWebMethod("WorkflowGetProjectFieldPartInformation", "CustomPermissions", IsReadOnlySafeMethod = true)]
	ProjectFieldInfo WorkflowGetProjectFieldPartInformation(Guid projectUid, Guid[] fieldUids, Guid pdpUid, Guid storageKey, int pageLCID);

	[BusinessObjectName("Workflow", "GetPDPFeatureInformation")]
	[PWAWebMethod("WorkflowGetPDPFeatureInformation", "CustomPermissions", IsReadOnlySafeMethod = true)]
	PDPFeatureInfo WorkflowGetPDPFeatureInformation(Guid projectUid);

	[BusinessObjectName("Security", "FilterUserObjectListPermission")]
	[PWAWebMethod("Returns the subset of objects having a category permission enabled out of a given set of securable objects.", "LogOn", IsReadOnlySafeMethod = true)]
	Guid[] SecurityFilterUserObjectListPermission(Guid categoryPermissionUid, Guid objectTypeUid, Guid[] objectUids);

	[BusinessObjectName("Workflow", "ReadProjectEntitiesForEPT")]
	[PWAWebMethod("Returns information about the default project entities associated with the EPT.", "NewProject", IsReadOnlySafeMethod = true)]
	ProjectDataSet WorkflowReadProjectEntitiesForEPT(Guid entepriseProjectTypeUid);

	[BusinessObjectName("Security", "ReadUserEffectiveRightsJson")]
	[PWAWebMethod("Returns the a list of effective permissions based on the current use and a set of criteria", "ManageUsersAndGroups", IsReadOnlySafeMethod = true)]
	string SecurityReadUserEffectiveRightsJson(int permissionType, Guid resUid, Guid securityObjectUid, int viewType);

	[BusinessObjectName("ResourcePlanUI", "GetResourcePlansForGridJson")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("Gets resource pans.", "CustomPermissions", IsReadOnlySafeMethod = true)]
	string ResourcePlanUIGetResourcePlansForGridJson(JsGridSerializerArguments gridSerializerArgs, Guid viewUid, Guid projUid, string dateRangeFrom, string dateRangeTo, int scaleUnits, int dateRangeUnits);

	[BusinessObjectName("ResourcePlanUI", "SaveResourcePlans")]
	[PWAWebMethod("Saves resource pans.", "CustomPermissions")]
	string ResourcePlanUISaveResourcePlans(string ChangesJson, Guid ProjUid, Guid ViewUid, int Utilization, string UtilizationDate, string dateRangeFrom, string dateRangeTo, int scaleUnits, int dateRangeUnits, bool publish);

	[BusinessObjectName("ResourcePlanUI", "WaitForAndCheckOutResourcePlan")]
	[PWAWebMethod("Checks/waits for stale resource plan and checks out", "CustomPermissions")]
	bool ResourcePlanUIWaitForAndCheckOutResourcePlan(Guid ProjUid);

	[BusinessObjectName("Driver", "UpdatePriorityValuesManual")]
	[PWAWebMethod("UpdatePriorityValuesManual", "ManagePrioritizations")]
	void DriverUpdatePriorityValuesManual(Guid prioritizationUid, Guid[] keyUids, double[] percentValues, string[] percentValuesLocalized);

	[BusinessObjectName("ResourcePlanUI", "ReadResourcePlansCalcData")]
	[PWAWebMethod("Reads calculated data from resource plans.", "CustomPermissions", IsReadOnlySafeMethod = true)]
	string ResourcePlanUIReadResourcePlansCalcData(Guid ProjUid, Guid ViewUid, string dateRangeFrom, string dateRangeTo, int scaleUnits, int dateRangeUnits);

	[BusinessObjectName("TimeSheet", "ProcessGridUpdates")]
	[PWAWebMethod("ProcessGridUpdates", "CustomPermissions", IsReadOnlySafeMethod = true)]
	void TimeSheetProcessGridUpdates(Guid prdUid, Guid tsUid, string changesJson, string viewOptionsJson, bool submit, Guid nextApproverUid, string comment, Guid[] submitLines, string tsName, string tsComment);

	[BusinessObjectName("Security", "ReadEffectiveCategoryPermissionsOnObjects")]
	[PWAWebMethod("ReadEffectiveCategoryPermissionsOnObjects", "LogOn", IsReadOnlySafeMethod = true)]
	DataSet SecurityReadEffectiveCategoryPermissionsOnObjects(Guid objTypeUid, Guid[] objUids);

	[BusinessObjectName("Admin", "ReadLineClassesForUser")]
	[PWAWebMethod("Get timesheet line classes for the calling user, filtered by department", "LogOn", IsReadOnlySafeMethod = true)]
	TimesheetLineClassDataSet AdminReadLineClassesForUser(Guid resourceUid, TimesheetEnum.LineClassType type, TimesheetEnum.LineClassState classState);

	[BusinessObjectName("Admin", "GetDatabaseReadOnlyState")]
	[PWAWebMethod("Checks if the service database is read only", "LogOn", IsReadOnlySafeMethod = true)]
	bool AdminGetDatabaseReadOnlyState();

	[BusinessObjectName("Project", "ReadServerTimelineDataForJSON")]
	[PWAWebMethod("Returns timeline formatting info.", "LogOn", IsReadOnlySafeMethod = true)]
	string ProjectReadServerTimelineDataForJSON(Guid projUid, DataStoreEnum storeId);

	[BusinessObjectName("Project", "ReadProjectListForTimeline")]
	[PWAWebMethod("ProjectReadProjectListForTimeline", "CustomPermissions", IsReadOnlySafeMethod = true)]
	ProjectDataSet ProjectReadProjectListForTimeline();

	[BusinessObjectName("Project", "ReadTasksForTimeline")]
	[PWAWebMethod("ProjectReadTasksForTimeline", "CustomPermissions", IsReadOnlySafeMethod = true)]
	DataSet ProjectReadTasksForTimeline(Guid projectUid, string viewName, int storeId);

	[BusinessObjectName("Project", "SaveTasksForTimeline")]
	[PWAWebMethod("ProjectSaveTasksForTimeline", "CustomPermissions")]
	void ProjectSaveTasksForTimeline(Guid projectUid, string viewName, string tlViewData);

	[BusinessObjectName("Security", "ReadSPGroupLinkInfo")]
	[PWAWebMethod("ReadSPGroupLinkInfo", "LogOn", IsReadOnlySafeMethod = true)]
	DataSet SecurityReadSPGroupLinkInfo();

	[BusinessObjectName("Admin", "DeleteUserPropertiesBasedOnPersistenceKey")]
	[PWAWebMethod("Delete UserProperties associated with the given persistence key", "ManageViews", IsReadOnlySafeMethod = false)]
	void AdminDeleteUserPropertiesBasedOnPersistenceKey(string persistkey);

	[BusinessObjectName("Statusing", "ReadTaskDataForAwiopJSON")]
	[PWAWebMethod("ReadTaskDataForAwiopJSON", "CustomPermissions", IsReadOnlySafeMethod = true)]
	string StatusingReadTaskDataForAwiopJSON(Guid assnUid);

	[BusinessObjectName("Admin", "GetUsedWorkspacesIds")]
	[PWAWebMethod("Retrieves the IDs of the webs that are already used as workspaces in the current site collection", "LogOn", IsReadOnlySafeMethod = true)]
	Guid[] AdminGetUsedWorkspacesIds();

	[BusinessObjectName("Admin", "ReadProjectSiteLocation")]
	[PWAWebMethod("Reads the wss admin settings and returns the location where Project Sites would be created", "NewProject", IsReadOnlySafeMethod = true)]
	string AdminReadProjectSiteLocation();

	[BusinessObjectName("Workflow", "ReadProjectSiteLocation")]
	[PWAWebMethod("Reads the EPT settings and returns the location where Project Sites would be created", "NewProject", IsReadOnlySafeMethod = true)]
	string WorkflowReadProjectSiteLocation(Guid eptUid);

	[BusinessObjectName("Workflow", "ReadProjectSiteCollectionDefaultSettings")]
	[PSIWebMethod("Returns the default site settings for an EPT", "CustomPermissions", IsReadOnlySafeMethod = true)]
	ProjectSiteCollectionDefaultSettings WorkflowReadProjectSiteCollectionDefaultSettings(Guid eptUid);

	[BusinessObjectName("Admin", "ResolveActiveDirectoryGroups")]
	[PWAWebMethod("Resolves an Active Directory group entity using encoded claims from the people picker or AD guids", "ManageActiveDirectorySettings", IsReadOnlySafeMethod = true)]
	ActiveDirectoryGroup[] AdminResolveActiveDirectoryGroups(string[] encodedClaims, Guid[] adGroupGuids);

	[BusinessObjectName("LookupTable", "ReadLookupTableByUidJSON")]
	[PWAWebMethod("LookupTableReadLookupTableByUidJSON", "LogOn")]
	string LookupTableReadLookupTableByUidJSON(Guid ltUid, int language, string currency, DateFormatType? format, Guid? projUid, int? requestId, string query);

	[BusinessObjectName("Project", "ReadProjectsForTimeline")]
	[PWAWebMethod("ProjectReadProjectsForTimeline", "CustomPermissions", IsReadOnlySafeMethod = true)]
	ProjectDataSet ProjectReadProjectsForTimeline(Guid[] projectsUid);

	[BusinessObjectName("Workflow", "IsWorkflow4Instance")]
	[PWAWebMethod("IsWorkflow4Instance", "LogOn", IsReadOnlySafeMethod = true)]
	bool WorkflowIsWorkflow4Instance(Guid instanceUid);

	[BusinessObjectName("WorkflowActivities", "CreateProjectFromListItem")]
	[PWAWebMethod("CreateProjectFromListItem", "NewProject")]
	CreateProjectFromListItemResultInfo CreateProjectFromListItem(Guid webId, Guid listId, int itemId, Guid eptId);

	[BusinessObjectName("WorkflowActivities", "UpdateIdeaListItemStatus")]
	[PWAWebMethod("UpdateIdeaListItemStatus", "CustomPermissions")]
	void UpdateIdeaListItemStatus(Guid projectId, string status);

	[BusinessObjectName("WorkflowActivities", "CompareProjectProperty")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("CompareProjectProperty", "CustomPermissions", IsReadOnlySafeMethod = true)]
	[ServiceKnownType(typeof(ProjectPropertyValues))]
	int CompareProjectProperty(Guid projectId, string propertyName, Guid mdPropUid, object propertyValue);

	[BusinessObjectName("WorkflowActivities", "ProjectPropertyContains")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("ProjectPropertyContains", "CustomPermissions", IsReadOnlySafeMethod = true)]
	[ServiceKnownType(typeof(ProjectPropertyValues))]
	bool ProjectPropertyContains(Guid projectId, string propertyName, Guid mdPropUid, object propertyValue);

	[BusinessObjectName("WorkflowActivities", "ReadProjectProperty")]
	[PWAWebMethod("ReadProjectProperty", "CustomPermissions", IsReadOnlySafeMethod = true)]
	[ServiceKnownType(typeof(object[]))]
	object ReadProjectProperty(Guid projectId, string propertyName, Guid mdPropUid);

	[BusinessObjectName("WorkflowActivities", "UpdateProjectProperty")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("UpdateProjectProperty", "CustomPermissions")]
	[ServiceKnownType(typeof(ProjectPropertyValues))]
	void UpdateProjectProperty(Guid projectId, string propertyName, Guid mdPropUid, object propertyValue, Guid jobUid);

	[BusinessObjectName("WorkflowActivities", "UpdateProjectStageStatus")]
	[PWAWebMethod("UpdateProjectStageStatus", "CustomPermissions")]
	void UpdateProjectStageStatus(Guid projectId, Guid stageId, string statusInformation, int stageStatusValue, bool append);

	[BusinessObjectName("WorkflowActivities", "ReadProjectSecurityGroupMembers")]
	[PWAWebMethod("ReadProjectSecurityGroupMembers", "ManageUsersAndGroups", IsReadOnlySafeMethod = true)]
	string[] ReadProjectSecurityGroupMembers(Guid projectId, Guid securityGroupUid, bool filterByDepartment);

	[BusinessObjectName("WorkflowActivities", "EnterProjectStage")]
	[PWAWebMethod("EnterProjectStage", "ManageWorkflow", InProcPermissions = new string[] { "CustomPermissions" })]
	void EnterProjectStage(Guid projectId, Guid stageId);

	[BusinessObjectName("WorkflowActivities", "ReadyToLeaveProjectStage")]
	[PWAWebMethod("ReadyToLeaveProjectStage", "ManageWorkflow", IsReadOnlySafeMethod = true, InProcPermissions = new string[] { "CustomPermissions" })]
	int ReadyToLeaveProjectStage(Guid projectId);

	[BusinessObjectName("WorkflowActivities", "LeaveProjectStage")]
	[PWAWebMethod("LeaveProjectStage", "ManageWorkflow", InProcPermissions = new string[] { "CustomPermissions" })]
	void LeaveProjectStage(Guid projectId, bool bUseWorkflowCompleted);

	[BusinessObjectName("Statusing", "ReadTaskDataForTaskDetails")]
	[PWAWebMethod("ReadTaskDataForTaskDetails", "CustomPermissions", IsReadOnlySafeMethod = true)]
	TaskDetailsData StatusingReadTaskDataForTaskDetails(Guid taskUid, Guid assnUid);

	[BusinessObjectName("Project", "MakeProjectNamesUnique")]
	[PWAWebMethod("MakeProjectNamesUnique", "NewProject", IsReadOnlySafeMethod = true)]
	string[] ProjectMakeProjectNamesUnique(string[] projectNames);

	[BusinessObjectName("Statusing", "ReadStatusForResourceIncremental")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("Gets incremental statusing data for a specified user. If the resUid parameter is null or Guid.Empty, the currently logged on user's account will be read.", "LogOn", IsReadOnlySafeMethod = true)]
	ReadStatusIncrementalResult ReadStatusForResourceIncremental(ReadStatusIncrementalQuery incrementalQuery);

	[BusinessObjectName("Admin", "SetSiteMap")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("Sets the site map", "ManageServerConfiguration")]
	void AdminSetSiteMap(SiteMapDataSet newSiteMap);

	[BusinessObjectName("Admin", "GetUserSyncConfigurations")]
	[PWAWebMethod("Gets the User Sync configuration dataset", "ManageWindowsSharePointServices", IsReadOnlySafeMethod = true)]
	DataSet AdminGetUserSyncConfigurations();

	[BusinessObjectName("RemoteTextConverter", "ValidateAndNormalizeFilter")]
	[PWAWebMethod("ValidateAndNormalizeFilter", "LogOn", IsReadOnlySafeMethod = true)]
	string RemoteTextConverterValidateAndNormalizeFilter(string filterRow, long utcOffsetTicks);

	[BusinessObjectName("Admin", "ReadDatabaseQuotaAndUsage")]
	[PWAWebMethod("Returns the amount of megabytes currently used by the project database.", "ManageServerConfiguration", IsReadOnlySafeMethod = true)]
	DatabaseQuotaAndUsage AdminReadDatabaseQuotaAndUsage();

	[BusinessObjectName("ProjectOlpDataTransform", "GetTaskItemLink")]
	[PWAWebMethod("GetTaskItemLink", "CustomPermissions", IsReadOnlySafeMethod = true)]
	string ProjectGetTaskItemLink(Guid projectUid, Guid taskUid);

	[BusinessObjectName("Security", "LinkResourceWithUser")]
	[PWAWebMethod("LinkResourceWithUser", "ManageUsersAndGroups")]
	void SecurityLinkResourceWithUser(Guid resUid, string account);

	[BusinessObjectName("Security", "EnsureUsersAreAssignableResources")]
	[PWAWebMethod("EnsureUsersAreAssignableResources", "ManageUsersAndGroups")]
	Guid[] SecurityEnsureUsersAreAssignableResources(string[] accounts, Microsoft.Office.Project.Server.Library.Resource.Type workResType);

	[BusinessObjectName("Security", "InvokeSharePointPermissionModeSync")]
	[PWAWebMethod("Synchronizes SharePoint users and permissions to Project Server in SharePoint Security Mode", "ManageSecurity")]
	void SecurityInvokeSharePointPermissionModeSync(SharePointPermissionModeSyncType syncType);

	[BusinessObjectName("Workflow", "ReadAvailableEnterpriseProjectTypesJsonString")]
	[PWAWebMethod("ReadAvailableEnterpriseProjectTypesJsonString", true, new string[] { "ManageWorkflow", "ChangeWorkflow", "NewProject" }, IsReadOnlySafeMethod = true)]
	string WorkflowReadAvailableEnterpriseProjectTypesJsonString();

	[BusinessObjectName("Statusing", "CreateNewAssignmentWithWork2")]
	[PWAWebMethod("Creates a new saved task for the specified resource with the given name, under the given project and summary task, with the given start/end dates or total amount of work.", "StatusBrokerPermission")]
	void StatusingCreateNewAssignmentWithWorkForResource(Guid resGuid, string sName, Guid projGuid, Guid taskGuid, Guid assnGuid, Guid sumTaskGuid, DateTime dtStart, DateTime dtFinish, double actWork, bool fMilestone, bool fAddToTimesheet, bool fSubmit, string sComment);

	[BusinessObjectName("Statusing", "ReadStatusForAssignments")]
	[PWAWebMethod("Gets statusing data for a specified set of assignments.", "LogOn", IsReadOnlySafeMethod = true)]
	DataSet StatusingReadStatusForAssignments(Guid[] assignmentUids);

	[BusinessObjectName("Admin", "EnqueueActiveMonitorCheckJob")]
	[PWAWebMethod("Probes the status of our active queue", "ManageQueue", IsReadOnlySafeMethod = true)]
	void AdminEnqueueActiveMonitorCheckJob(Guid jobUid);

	[BusinessObjectName("Project", "GetProjectInfoForCalloutJson")]
	[PWAWebMethod("Gets project information specific for the callout", "CustomPermissions", IsReadOnlySafeMethod = true)]
	string ProjectGetProjectInfoForCalloutJson(Guid projUid);

	[BusinessObjectName("Project", "GetLastCreatedProjectNameOwnedByCurrentUser")]
	[PWAWebMethod("Returns the name of the last project created by the current user", "LogOn", IsReadOnlySafeMethod = true)]
	string GetLastCreatedProjectNameOwnedByCurrentUser();

	[BusinessObjectName("Project", "ReadCustomFieldsForPDP")]
	[PWAWebMethod("Read Custom Fields for Project Details Pages", "CustomPermissions", IsReadOnlySafeMethod = true)]
	CustomFieldDataSet ReadCustomFieldsForPDP(Guid projectUid);

	[BusinessObjectName("Project", "HasMppInDocLib")]
	[PWAWebMethod("Determine if the selected project has an Mpp file in the doc lib", "CustomPermissions", IsReadOnlySafeMethod = true)]
	bool ProjectHasMppInDocLib(Guid projectUid);

	[BusinessObjectName("Project", "ReadWorkingProjectEntitiesForPDP")]
	[PWAWebMethod("Returns information about project entities from the working store. Optimized for PDP usage.", "CustomPermissions", IsReadOnlySafeMethod = true)]
	ProjectDataSet ReadWorkingProjectEntitiesForPDP(Guid projectUid);

	[BusinessObjectName("DrilldownRouting", "UpdatePDPInfo")]
	[PWAWebMethod("Updates the url associated with a pdp", "CustomPermissions", IsReadOnlySafeMethod = false)]
	void UpdatePDPInfo(Guid pdpUid, string pdpUrl, string pdpDisplayName);

	[BusinessObjectName("Engagement", "RejectResourceRequests")]
	[PWAWebMethod("Reject resource requests coming from a Project Manager.", "CustomPermissions")]
	string EngagementRejectResourceRequests(Guid[] engagementUids, string lastChangeNumber, int scaleUnits, string dateRangeFrom, string dateRangeTo, int dateRangeUnits, bool timephased, string comment);

	[BusinessObjectName("CapacityPlanningData", "GetCapacityPlanningForGridJson")]
	[PWAWebMethod("Get capacity planning for JS grid", "CustomPermissions", IsReadOnlySafeMethod = true)]
	string CapacityPlanningDataGetCapacityPlanningForGridJson(Guid[] resUIDs, int selectedViewType, string startDate, string endDate, int timeScale, int workUnit, bool includeProposedBookings);

	[BusinessObjectName("CapacityPlanningData", "GetCapacityPlanningJsGridGroupNodeValueList")]
	[PWAWebMethod("Get capacity planning for JS grid Group Node Value List", "CustomPermissions", IsReadOnlySafeMethod = true)]
	string CapacityPlanningGetCapacityPlanningJsGridGroupNodeValueList(Guid[] resUIDs, int selectedViewType, string startDate, string endDate, int timeScale, int workUnit, bool includeProposedBookings);

	[BusinessObjectName("Engagement", "ReadCommentsForEngagementsJson")]
	[PWAWebMethod("Retrieve comments for specific engagements", "CustomPermissions", IsReadOnlySafeMethod = true)]
	string EngagementReadCommentsForEngagementsJson(Guid[] engagementUids);

	[BusinessObjectName("Engagement", "GetProjectTeamJson")]
	[PWAWebMethod("Get team members of the project team for the new resource plan UI", "CustomPermissions", IsReadOnlySafeMethod = true)]
	string EngagementGetProjectTeamJson(Guid projectUid);

	[BusinessObjectName("Engagement", "GetResourcesAndProjectsCurrentUserCanManageFromResourceList")]
	[PWAWebMethod("Determine which resources the current user can manage requests for and find projects the user can add engagements onto", "CustomPermissions", IsReadOnlySafeMethod = true)]
	string EngagementGetResourcesAndProjectsCurrentUserCanManageFromResourceList(Guid[] resourceUids);

	[BusinessObjectName("Engagement", "CreateApprovedEngagement")]
	[PWAWebMethod("Create a new, approved engagement. Return the new engagement uid.", "CustomPermissions")]
	Guid EngagementCreateApprovedEngagement(string engagementDataJson);

	[BusinessObjectName("CapacityPlanningData", "GetCapacityPlanningHighChartsSeriesJson")]
	[PWAWebMethod("Get capacity planning for HighCharts", "CustomPermissions", IsReadOnlySafeMethod = true)]
	string CapacityPlanningDataGetCapacityPlanningHighChartsSeriesJson(Guid[] resUIDs, int selectedViewType, string startDate, string endDate, int timeScale, int workUnit, bool includeProposedBookings, bool rightToLeftLanguage);

	[BusinessObjectName("View", "GetAllPortfolioFieldsAndTypesTyped2")]
	[PWAWebMethod("GetAllPortfolioFieldsAndTypes2", "LogOn", IsReadOnlySafeMethod = true)]
	ViewFieldList ViewGetAllPortfolioFieldsAndTypesTyped2();

	[BusinessObjectName("View", "GetAllProjectFieldsAndTypesTyped2")]
	[PWAWebMethod("GetAllProjectFieldsAndTypes2", "LogOn", IsReadOnlySafeMethod = true)]
	ViewFieldList ViewGetAllProjectFieldsAndTypesTyped2(Guid table_uid);

	[BusinessObjectName("View", "GetAllResRegFieldsAndTypesTyped2")]
	[PWAWebMethod("GetAllResRegFieldsAndTypes2", "LogOn", IsReadOnlySafeMethod = true)]
	ViewFieldList ViewGetAllResRegFieldsAndTypesTyped2();

	[BusinessObjectName("View", "GetResourceAssignmentFieldsAndTypesTyped2")]
	[PWAWebMethod("GetResourceAssignmentFieldsAndTypes2", "LogOn", IsReadOnlySafeMethod = true)]
	ViewFieldList ViewGetResourceAssignmentFieldsAndTypesTyped2();

	[BusinessObjectName("Engagement", "SendResourceRequestsUpdate")]
	[PWAWebMethod("Process grid changes through node consistency", "CustomPermissions")]
	string EngagementSendResourceRequestsUpdate(string unvalidatedChangesJson, string validatedChangesJson, string clientEngagementPropertiesDictJson, int scaleUnits, string dateRangeFrom, string dateRangeTo, int dateRangeUnits, bool timephased, bool doAccept, string comment);

	[AuditInfo(/*Could not decode attribute arguments.*/)]
	[BusinessObjectName("TimeSheet", "GetTimesheetForGridJsonFromViewUid")]
	[PWAWebMethod("Get timesheet data for the specified timesheet", "CustomPermissions", IsReadOnlySafeMethod = true)]
	string TimeSheetGetTimesheetForGridJsonFromViewUid(JsGridSerializerArguments gridSerializerArgs, Guid tsUid, Guid viewUid, string changesJson, string viewOptionsJson);

	[BusinessObjectName("Project", "GetProjectCenterProjectsForGridJson")]
	[PWAWebMethod("Get projects for project center", "CustomPermissions", IsReadOnlySafeMethod = true)]
	string ProjectGetProjectCenterProjectsForGridJson(JsGridSerializerArguments gridSerializerArgs, Guid viewUid, int store, bool showInsertedProjects, bool clearPersistedProperties);

	[BusinessObjectName("Telemetry", "RecordClientPerformanceMetrics")]
	[PWAWebMethod("Records page performance for a given request to a Project Server page", "LogOn", IsReadOnlySafeMethod = true)]
	void ProjectRecordClientPerformanceMetrics(string userAgent, string hostName, string pathName, long navigationStart, long unloadEventStart, long unloadEventEnd, long redirectStart, long redirectEnd, long fetchStart, long domainLookupStart, long domainLookupEnd, long connectStart, long connectEnd, long requestStart, long responseStart, long responseEnd, long domLoading, long domInteractive, long domContentLoadedEventStart, long domContentLoadedEventEnd, long domComplete, long loadEventStart, long loadEventEnd, int redirectCount, int navigationType, int scriptResourceCount, long scriptResourceDownloadStart, long scriptResourceDownloadEnd, int themeResourceCount, long themeResourceDownloadStart, long themeResourceDownloadEnd, int imageResourceCount, long imageResourceDownloadStart, long imageResourceDownloadEnd, int estimatedNetworkLatency);

	[BusinessObjectName("Project", "ForceCloseProjectActiveSession")]
	[PWAWebMethod("Closes A projectActive session and removes its cache and recovery information", "LogOn", IsReadOnlySafeMethod = false)]
	void ProjectForceCloseProjectActiveSession(Guid projectUid);

	[BusinessObjectName("Project", "GetProjectDetailsForGridJson")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("Get tasks, assignments, and resources information for specified projects", "CustomPermissions", IsReadOnlySafeMethod = true)]
	string ProjectGetProjectDetailsForGridJson(string sessionIdToken, JsGridSerializerArguments gridSerializerArgs, Guid projUid, Guid[] subProjUids, int storeId, string changesJson, bool firstTaskViewLoad, bool showProjectSummaryTask, Guid viewUid, bool? expandSubprojects, bool clearPersistedProperties);

	[BusinessObjectName("Statusing", "ReadStatusApprovalPreviewForGridJson")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("Gets status approval preview data", "ViewApprovals", IsReadOnlySafeMethod = true)]
	string StatusingReadStatusApprovalPreviewForGridJson(JsGridSerializerArguments gridSerializerArgs, Guid viewUid, string acceptedAssignmentUidsText, bool includeSummaryTasks);

	[BusinessObjectName("Project", "OpenProject")]
	[PWAWebMethod("Opens the project inside the PCS Worker", "LogOn", IsReadOnlySafeMethod = true)]
	string ProjectOpenProject(Guid projectUid, Guid? pcsServerId, out OpenProjectState openProjectState);

	[BusinessObjectName("Project", "GetBaselineDataFromPcsWorker")]
	[PWAWebMethod("Get Project baseline data from Pcs worker", "LogOn", IsReadOnlySafeMethod = true)]
	string ProjectGetBaselineDataFromPcsWorker(string sessionIdToken, bool showTimeWithDates);

	[BusinessObjectName("Project", "GetProjectActiveSession")]
	[PWAWebMethod("Get Project session Info before routing to a particular endpoint", "LogOn", IsReadOnlySafeMethod = true)]
	string ProjectGetProjectActiveSession(Guid projectUid);

	[BusinessObjectName("Project", "CloseProject")]
	[PWAWebMethod("Closes the project inside the PCS Worker", "CustomPermissions")]
	void ProjectCloseProject(string sessionIdToken, Guid projectUid);

	[BusinessObjectName("Project", "ModifyProject")]
	[PWAWebMethod("ModifyProject", "CustomPermissions")]
	string ProjectModifyProject(string sessionIdToken, Guid projectUid, string changesJson, string keyTableTypeMapJson, string updatedAssnInfoMapJson, bool compressGuids, string serializedTextConverterConfiguration);

	[BusinessObjectName("Project", "SaveProject")]
	[PWAWebMethod("SaveProject", "CustomPermissions")]
	void ProjectSaveProject(string sessionIdToken, Guid projectUid, Guid jobGuid, Guid sessionUid);

	[BusinessObjectName("Project", "Undo")]
	[PWAWebMethod("Undo", "CustomPermissions")]
	void ProjectUndo(string sessionIdToken, Guid projectUid, int changeNumber);

	[BusinessObjectName("Project", "Redo")]
	[PWAWebMethod("Redo", "CustomPermissions")]
	void ProjectRedo(string sessionIdToken, Guid projectUid, int changeNumber);

	[BusinessObjectName("EngineAPI", "OpenProject")]
	[PWAWebMethod("OpenProject", "CustomPermissions")]
	string EngineAPIOpenProject(string sessionIdToken, Guid projectGuid, bool inVisibilitySyncMode);

	[BusinessObjectName("EngineAPI", "SaveProject")]
	[PWAWebMethod("SaveProject", "CustomPermissions")]
	void EngineAPISaveProject(string sessionIdToken, Guid projectGuid, Guid jobGuid, Guid sessionGuid);

	[BusinessObjectName("EngineAPI", "CloseProject")]
	[PWAWebMethod("CloseProject", "CustomPermissions")]
	void EngineAPICloseProject(string sessionIdToken, Guid projectGuid);

	[BusinessObjectName("EngineAPI", "CreateTask")]
	[PWAWebMethod("CreateTask", "CustomPermissions")]
	void EngineAPICreateTask(string sessionIdToken, Guid projectGuid, Guid newTaskGuid, Guid taskAfterGuid, int outlineLevel, int changeNumber);

	[BusinessObjectName("EngineAPI", "CreateAssignment")]
	[PWAWebMethod("CreateAssignment", "CustomPermissions")]
	void EngineAPICreateAssignment(string sessionIdToken, Guid projectGuid, Guid assignmentGuid, Guid taskGuid, Guid resourceGuid, int changeNumber);

	[BusinessObjectName("EngineAPI", "CreateResource")]
	[PWAWebMethod("CreateResource", "CustomPermissions")]
	void EngineAPICreateResource(string sessionIdToken, Guid projectGuid, Guid resourceGuid, int changeNumber);

	[BusinessObjectName("EngineAPI", "CreateLink")]
	[PWAWebMethod("CreateLink", "CustomPermissions")]
	void EngineAPICreateLink(string sessionIdToken, Guid projectGuid, Guid linkGuid, Guid predecessorTaskGuid, Guid successorTaskGuid, int changeNumber);

	[BusinessObjectName("EngineAPI", "DeleteData")]
	[PWAWebMethod("DeleteData", "CustomPermissions")]
	void EngineAPIDeleteData(string sessionIdToken, Guid projectGuid, EntityType entityType, Guid entityGuid, int changeNumber);

	[BusinessObjectName("EngineAPI", "Undo")]
	[PWAWebMethod("Undo", "CustomPermissions")]
	void EngineAPIUndo(string sessionIdToken, Guid projectGuid, int changeNumber);

	[BusinessObjectName("EngineAPI", "Redo")]
	[PWAWebMethod("Redo", "CustomPermissions")]
	void EngineAPIRedo(string sessionIdToken, Guid projectGuid, int changeNumber);

	[BusinessObjectName("EngineAPI", "IndentTask")]
	[PWAWebMethod("IndentTask", "CustomPermissions")]
	void EngineAPIIndentTask(string sessionIdToken, Guid projectGuid, Guid taskGuid, int changeNumber);

	[BusinessObjectName("EngineAPI", "OutdentTask")]
	[PWAWebMethod("OutdentTask", "CustomPermissions")]
	void EngineAPIOutdentTask(string sessionIdToken, Guid projectGuid, Guid taskGuid, int changeNumber);

	[BusinessObjectName("EngineAPI", "UpdateData")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("UpdateData", "CustomPermissions")]
	void EngineAPIUpdateData(string sessionIdToken, Guid projectGuid, EntityType entityType, Guid entityGuid, string propertyId, int winProjPid, object workerData, int changeNumber);

	[BusinessObjectName("EngineAPI", "ReadData")]
	[PWAWebMethod("ReadData", "CustomPermissions")]
	object EngineAPIReadData(string sessionIdToken, Guid projectGuid, EntityType entityType, Guid entityGuid, string propertyId, int winProjPid);

	[BusinessObjectName("Project", "SetOrClearBaseline")]
	[PWAWebMethod("SetOrClearBaseline", "CustomPermissions")]
	string ProjectSetOrClearBaseline(string sessionIdToken, Guid projectUid, string serializedTextConverterConfiguration, int changeNumber, int baselineNum, bool clear);

	[BusinessObjectName("EngineAPI", "SetBaseline")]
	[PWAWebMethod("SetBaseline", "CustomPermissions")]
	void EngineAPISetBaseline(string sessionIdToken, Guid projectGuid, int baselineNum, int changeNumber);

	[BusinessObjectName("EngineAPI", "ClearBaseline")]
	[PWAWebMethod("ClearBaseline", "CustomPermissions")]
	void EngineAPIClearBaseline(string sessionIdToken, Guid projectGuid, int baselineNum, int changeNumber);

	[BusinessObjectName("Project", "IsPCSSessionValid")]
	[PWAWebMethod("Gets the User Sync configuration dataset", "CustomPermissions", IsReadOnlySafeMethod = true)]
	bool ProjectIsPCSSessionValid(string sessionIdToken, Guid projectUid);

	[BusinessObjectName("Project", "CheckMissingRequiredCustomFields")]
	[PWAWebMethod("CheckMissingRequiredCustomFields", "CustomPermissions")]
	string ProjectCheckMissingRequiredCustomFields(string sessionIdToken, Guid projectUid);

	[BusinessObjectName("Project", "IsActiveMonitorProjectWorking")]
	[PWAWebMethod("Probes the status of our PCS Service", "CustomPermissions")]
	bool ProjectIsActiveMonitorProjectWorking();

	[BusinessObjectName("Statusing", "GetMyWorkForGridJson")]
	[PWAWebMethod("Get assignments for My Work webpart", "CustomPermissions", IsReadOnlySafeMethod = true)]
	string StatusingGetMyWorkForGridJson(JsGridSerializerArguments gridSerializerArgs, string gridChangesJson, string projectAssignmentsMap, Guid viewUid, string timephasedStart, string timephasedEnd, string currentTime, int durationType, int workType, int dateFormat, bool clearPersistedProperties, int? rowFilterType);

	[BusinessObjectName("Resource", "GetResourceCenterResourcesForGridJson")]
	[PWAWebMethod("GetResourceCenterResourcesForGridJson", "CustomPermissions", IsReadOnlySafeMethod = true)]
	string ResourceGetResourceCenterResourcesForGridJson(JsGridSerializerArguments gridSerializerArgs, Guid viewUid, int store, string webPartId, bool clearPersistedProperties);

	[BusinessObjectName("Engagement", "GetProjectEngagementsForGridJson")]
	[PWAWebMethod("Get engagemnts for project manager", "CustomPermissions", IsReadOnlySafeMethod = true)]
	string EngagementGetProjectEngagementsForGridJson(JsGridSerializerArguments gridSerializerArgs, Guid viewUid, Guid projectUid, int scaleUnits, int dateRangeUnits, bool clearPersistedProperties);

	[BusinessObjectName("Engagement", "GetResourceRequestsForGridJson")]
	[PWAWebMethod("Get engagements for resource manager", "CustomPermissions", IsReadOnlySafeMethod = true)]
	string EngagementGetResourceRequestsForGridJson(JsGridSerializerArguments gridSerializerArgs, Guid[] resourceUids, Guid viewUid, string dateRangeFrom, string dateRangeTo, int scaleUnits, int dateRangeUnits, bool timephased, int pageNumber, bool clearPersistedProperties, string gridChangesJson, string clientEngagementPropertiesDictJson);

	[AuditInfo(/*Could not decode attribute arguments.*/)]
	[BusinessObjectName("TimeSheet", "CreatePreviewTimesheetForGridJsonFromViewUid")]
	[PWAWebMethod("Create a preview of a timesheet and return the data set in Json format; does not actually write to the database", "CustomPermissions", IsReadOnlySafeMethod = true)]
	string TimesheetCreatePreviewTimesheetForGridJsonFromViewUid(Guid tsUid, Guid periodUid, byte preloadType, JsGridSerializerArguments gridSerializerArgs, Guid viewUid, string viewOptionsJson, string changesJson, string tsName, string tsComments);

	[BusinessObjectName("Engagement", "DeleteResourceRequests")]
	[PWAWebMethod("Delete engagements.", "CustomPermissions")]
	void EngagementDeleteResourceRequests(Guid[] engagementUids);

	[BusinessObjectName("Admin", "IsEmailNotificationEnabled")]
	[PWAWebMethod("Get Email Notification Enabled.", false, new string[] { "LogOn" }, IsReadOnlySafeMethod = true)]
	bool IsEmailNotificationEnabled();

	[BusinessObjectName("Engagement", "IsResourceEngagementsFeatureEnabled")]
	[PWAWebMethod("Check if engagements feature is enabled", false, new string[] { "LogOn" }, IsReadOnlySafeMethod = true)]
	bool IsResourceEngagementsFeatureEnabled();

	[BusinessObjectName("Notifications", "SubscribeToResources")]
	[PWAWebMethod("Subscribe to reminder for resources", "ManageResourceNotifications")]
	void NotificationsSubscribeToResources(Guid[] resources);

	[BusinessObjectName("Notifications", "UnsubscribeFromSelectedResources")]
	[PWAWebMethod("Unsubscribe from reminder for selected resources", "ManageResourceNotifications")]
	void NotificationsUnsubscribeFromSelectedResources(Guid[] resources);

	[BusinessObjectName("Notifications", "UnsubscribeFromAllResources")]
	[PWAWebMethod("Unsubscribe from reminder for all resources", "ManageResourceNotifications")]
	void NotificationsUnsubscribeFromAllResources();

	[BusinessObjectName("Project", "ReadDeletedAssignments")]
	[PWAWebMethod("Read all assignments deleted after a specified date", false, new string[] { "LogOn" }, IsReadOnlySafeMethod = true)]
	DeletedAssignmentsDataSet ReadDeletedAssignments(DateTime deletedDate);

	[BusinessObjectName("Project", "OpenProjectWithViewUid")]
	[PWAWebMethod("Opens the project inside the PCS Worker and selects specified view.", "LogOn", IsReadOnlySafeMethod = true)]
	string ProjectOpenProjectWithViewUid(Guid projectUid, Guid viewUid, Guid? pcsServerId, out OpenProjectState openProjectState);

	[BusinessObjectName("Statusing", "ReadAssignmentHistoryForResource")]
	[PWAWebMethod("Returns a dataset containing the transaction history of a given assignment, task, or transaction id.", "StatusBrokerPermission", IsReadOnlySafeMethod = true)]
	AssnHistoryDataSet ReadAssignmentHistoryForResource(Guid itemid, AssnHistoryItemType itemtype, Guid resourceId);

	[BusinessObjectName("Project", "GetProjectInfoForHeatmapCalloutJson")]
	[PWAWebMethod("Gets project information specific for the callout in heatmaps", "LogOn", IsReadOnlySafeMethod = true)]
	string ProjectGetProjectInfoForHeatmapCalloutJson(Guid projUid, double capacity, double totalEngagements, int workUnits);

	[BusinessObjectName("TimeSheet", "TimesheetExists")]
	[PWAWebMethod("Checks whether a timesheet exists.  DOES NOT CHECK SECURITY.", "LogOn", IsReadOnlySafeMethod = true)]
	bool TimesheetExists(Guid tsUid);

	[BusinessObjectName("Project", "QueuePublish")]
	[PWAWebMethod("Put a publish message in the queue", "CustomPermissions")]
	ProjectRelationsDataSet ProjectQueuePublish(Guid jobUid, Guid projectUid, bool fullPublish, string WssURL);

	[BusinessObjectName("Project", "QueuePublishSummary")]
	[PWAWebMethod("Put a summary publish message in the queue", "CustomPermissions")]
	ProjectRelationsDataSet ProjectQueuePublishSummary(Guid jobUid, Guid projectUid);

	[BusinessObjectName("Project", "CheckOutProject")]
	[PSIBlockedInVisibility("projectUid")]
	[PWAWebMethod("Check out project.", "CustomPermissions")]
	void ProjectCheckOutProject(Guid projectUid, Guid sessionUid, string sessionDescription);

	[BusinessObjectName("Project", "QueueCheckInProject")]
	[PWAWebMethod("Check in project.", "CustomPermissions")]
	void ProjectQueueCheckInProject(Guid jobUid, Guid projectUid, bool force, Guid sessionUid, string sessionDescription);

	[BusinessObjectName("Project", "GetProjectNameFromProjectUid")]
	[PWAWebMethod("Get the project name from the project uid in the working db", "CustomPermissions", IsReadOnlySafeMethod = true)]
	string ProjectGetProjectNameFromProjectUid(Guid projectUid, DataStoreEnum dataStore);

	[BusinessObjectName("Project", "QueueDeleteProjects")]
	[PWAWebMethod("Deletes the specified projects", "CustomPermissions")]
	void ProjectQueueDeleteProjects(Guid jobUid, bool deleteWSS, Guid[] projectUids, bool deleteBoth);

	[BusinessObjectName("Project", "QueueImportTaskLists")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("Import the given SPLists as new visibility-mode projects.", "NewProject", IsReadOnlySafeMethod = false)]
	ImportResult[] QueueImportTaskLists(TaskListImportInfo[] taskListImportInfo);

	[BusinessObjectName("Project", "QueueUpdatePDPProjectVisibilityMode")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("Updates project when in Visibility mode.", "CustomPermissions")]
	void QueueUpdatePDPProjectVisibilityMode(Guid jobUid, Guid projectUid, ProjectDataSet dataset);

	[BusinessObjectName("Project", "ReadProjectList")]
	[PWAWebMethod("Reads a list of all Projects.", true, new string[] { "ManageQueue", "ManageSecurity" }, IsReadOnlySafeMethod = true)]
	ProjectDataSet ProjectReadProjectList();

	[BusinessObjectName("Project", "ReadProjectSummaries")]
	[PWAWebMethod("Reads summaries for specified projects types from the specified store. The result is filtered by the calling user's permissions.", "LogOn", IsReadOnlySafeMethod = true)]
	ProjectDataSet ProjectReadProjectSummaries(Microsoft.Office.Project.Server.Library.Project.ProjectType[] projectTypes, DataStoreEnum store);

	[BusinessObjectName("Project", "UpdateServerTimelineData")]
	[PWAWebMethod("Saves timeline data to the server db.", "ManageViews")]
	void ProjectUpdateServerTimelineData(Guid timelineType, string tlData);

	[BusinessObjectName("Project", "ReadProjectEntities")]
	[PWAWebMethod("Returns information about a project entities.", "CustomPermissions", IsReadOnlySafeMethod = true)]
	ProjectDataSet ProjectReadProjectEntities(Guid projectUid, int ProjectEntityType, DataStoreEnum dataStore);

	[BusinessObjectName("Project", "QueueUpdateProject2")]
	[InProcessInvocationRequiresSerialization]
	[PSIBlockedInVisibility("dataset")]
	[PWAWebMethod("Update existing projects and related entities. Goes through the PCS for scheduling and DOES allow adding and removing entities.", "CustomPermissions")]
	void ProjectQueueUpdateProject2(Guid jobUid, Guid sessionUid, ProjectDataSet dataset, bool validateOnly);

	[BusinessObjectName("Project", "QueueCreateProjectAndCheckOut2_WithoutRequiredCF")]
	[InProcessInvocationRequiresSerialization]
	[PWAWebMethod("Creates a new Project with the option to publish the project; does not validate required custom fields", "CustomPermissions")]
	int ProjectQueueCreateProjectAndCheckOut2_WithoutRequiredCF(Guid jobUid, Guid sessionUid, string sessionDescription, ProjectDataSet dataset, bool validateOnly, bool publishProject);

	[BusinessObjectName("Admin", "IsReportingRollupFeatureEnabled")]
	[PWAWebMethod("Returns the state of the Reporting Timephased data feature state.", false, new string[] { "LogOn" }, IsReadOnlySafeMethod = true)]
	bool IsReportingRollupFeatureEnabled();

	[BusinessObjectName("Admin", "GetReportingTimephasedMode")]
	[PWAWebMethod("Returns the Reporting Timephased data mode value.", false, new string[] { "LogOn" }, IsReadOnlySafeMethod = true)]
	int GetReportingTimephasedMode();

	[BusinessObjectName("Admin", "SetReportingTimephasedMode")]
	[PWAWebMethod("Updates the Reporting Timephased data mode value.", false, new string[] { "ManageServerConfiguration" })]
	void SetReportingTimephasedMode(int timephasedMode);

	[BusinessObjectName("Project", "GetProjectCenterProjects_SecuritySprocsWithLogging")]
	[PWAWebMethod("Run security checks for ProjectGetProjectCenterProjectsForGridJson", "CustomPermissions", IsReadOnlySafeMethod = true)]
	void ProjectGetProjectCenterProjects_SecuritySprocsWithLogging(Guid viewUid);

	[BusinessObjectName("Project", "GetProjectInfoforTextConvertor")]
	[PWAWebMethod("Get the project info", "CustomPermissions", IsReadOnlySafeMethod = true)]
	string ProjectGetProjectInfoforTextConvertor(string projectUid);
}
