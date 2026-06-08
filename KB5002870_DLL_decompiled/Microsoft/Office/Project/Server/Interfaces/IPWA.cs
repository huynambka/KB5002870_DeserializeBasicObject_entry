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

namespace Microsoft.Office.Project.Server.Interfaces;

[ServiceContract(Namespace = "http://schemas.microsoft.com/office/project/server/webservices/PWA/", Name = "PWA")]
[XmlSerializerFormat(Style = OperationFormatStyle.Document)]
public interface IPWA
{
	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/EngineAPIClearBaseline", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/EngineAPIClearBaselineResponse")]
	void EngineAPIClearBaseline(string sessionIdToken, Guid projectGuid, int baselineNum, int changeNumber);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectIsPCSSessionValid", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectIsPCSSessionValidResponse")]
	bool ProjectIsPCSSessionValid(string sessionIdToken, Guid projectUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectCheckMissingRequiredCustomFields", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectCheckMissingRequiredCustomFieldsResponse")]
	string ProjectCheckMissingRequiredCustomFields(string sessionIdToken, Guid projectUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectIsActiveMonitorProjectWorking", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectIsActiveMonitorProjectWorkingResponse")]
	bool ProjectIsActiveMonitorProjectWorking();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusingGetMyWorkForGridJson", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusingGetMyWorkForGridJsonResponse")]
	string StatusingGetMyWorkForGridJson(JsGridSerializerArguments gridSerializerArgs, string gridChangesJson, string projectAssignmentsMap, Guid viewUid, string timephasedStart, string timephasedEnd, string currentTime, int durationType, int workType, int dateFormat, bool clearPersistedProperties, int? rowFilterType);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourceGetResourceCenterResourcesForGridJson", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourceGetResourceCenterResourcesForGridJsonResponse")]
	string ResourceGetResourceCenterResourcesForGridJson(JsGridSerializerArguments gridSerializerArgs, Guid viewUid, int store, string webPartId, bool clearPersistedProperties);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/EngagementGetProjectEngagementsForGridJson", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/EngagementGetProjectEngagementsForGridJsonResponse")]
	string EngagementGetProjectEngagementsForGridJson(JsGridSerializerArguments gridSerializerArgs, Guid viewUid, Guid projectUid, int scaleUnits, int dateRangeUnits, bool clearPersistedProperties);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/EngagementGetResourceRequestsForGridJson", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/EngagementGetResourceRequestsForGridJsonResponse")]
	string EngagementGetResourceRequestsForGridJson(JsGridSerializerArguments gridSerializerArgs, Guid[] resourceUids, Guid viewUid, string dateRangeFrom, string dateRangeTo, int scaleUnits, int dateRangeUnits, bool timephased, int pageNumber, bool clearPersistedProperties, string gridChangesJson, string clientEngagementPropertiesDictJson);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/TimesheetCreatePreviewTimesheetForGridJsonFromViewUid", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/TimesheetCreatePreviewTimesheetForGridJsonFromViewUidResponse")]
	string TimesheetCreatePreviewTimesheetForGridJsonFromViewUid(Guid tsUid, Guid periodUid, byte preloadType, JsGridSerializerArguments gridSerializerArgs, Guid viewUid, string viewOptionsJson, string changesJson, string tsName, string tsComments);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/EngagementDeleteResourceRequests", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/EngagementDeleteResourceRequestsResponse")]
	void EngagementDeleteResourceRequests(Guid[] engagementUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/IsEmailNotificationEnabled", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/IsEmailNotificationEnabledResponse")]
	bool IsEmailNotificationEnabled();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/IsResourceEngagementsFeatureEnabled", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/IsResourceEngagementsFeatureEnabledResponse")]
	bool IsResourceEngagementsFeatureEnabled();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/NotificationsSubscribeToResources", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/NotificationsSubscribeToResourcesResponse")]
	void NotificationsSubscribeToResources(Guid[] resources);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/NotificationsUnsubscribeFromSelectedResources", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/NotificationsUnsubscribeFromSelectedResourcesResponse")]
	void NotificationsUnsubscribeFromSelectedResources(Guid[] resources);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/NotificationsUnsubscribeFromAllResources", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/NotificationsUnsubscribeFromAllResourcesResponse")]
	void NotificationsUnsubscribeFromAllResources();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ReadDeletedAssignments", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ReadDeletedAssignmentsResponse")]
	DeletedAssignmentsDataSet ReadDeletedAssignments(DateTime deletedDate);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectOpenProjectWithViewUid", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectOpenProjectWithViewUidResponse")]
	string ProjectOpenProjectWithViewUid(Guid projectUid, Guid viewUid, Guid? pcsServerId, out OpenProjectState openProjectState);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ReadAssignmentHistoryForResource", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ReadAssignmentHistoryForResourceResponse")]
	AssnHistoryDataSet ReadAssignmentHistoryForResource(Guid itemid, AssnHistoryItemType itemtype, Guid resourceId);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectGetProjectInfoForHeatmapCalloutJson", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectGetProjectInfoForHeatmapCalloutJsonResponse")]
	string ProjectGetProjectInfoForHeatmapCalloutJson(Guid projUid, double capacity, double totalEngagements, int workUnits);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/TimesheetExists", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/TimesheetExistsResponse")]
	bool TimesheetExists(Guid tsUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectQueuePublish", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectQueuePublishResponse")]
	ProjectRelationsDataSet ProjectQueuePublish(Guid jobUid, Guid projectUid, bool fullPublish, string WssURL);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectQueuePublishSummary", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectQueuePublishSummaryResponse")]
	ProjectRelationsDataSet ProjectQueuePublishSummary(Guid jobUid, Guid projectUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectCheckOutProject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectCheckOutProjectResponse")]
	void ProjectCheckOutProject(Guid projectUid, Guid sessionUid, string sessionDescription);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectQueueCheckInProject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectQueueCheckInProjectResponse")]
	void ProjectQueueCheckInProject(Guid jobUid, Guid projectUid, bool force, Guid sessionUid, string sessionDescription);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectGetProjectNameFromProjectUid", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectGetProjectNameFromProjectUidResponse")]
	string ProjectGetProjectNameFromProjectUid(Guid projectUid, DataStoreEnum dataStore);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectQueueDeleteProjects", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectQueueDeleteProjectsResponse")]
	void ProjectQueueDeleteProjects(Guid jobUid, bool deleteWSS, Guid[] projectUids, bool deleteBoth);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/QueueImportTaskLists", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/QueueImportTaskListsResponse")]
	ImportResult[] QueueImportTaskLists(TaskListImportInfo[] taskListImportInfo);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/QueueUpdatePDPProjectVisibilityMode", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/QueueUpdatePDPProjectVisibilityModeResponse")]
	void QueueUpdatePDPProjectVisibilityMode(Guid jobUid, Guid projectUid, ProjectDataSet dataset);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectReadProjectList", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectReadProjectListResponse")]
	ProjectDataSet ProjectReadProjectList();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectReadProjectSummaries", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectReadProjectSummariesResponse")]
	ProjectDataSet ProjectReadProjectSummaries(Microsoft.Office.Project.Server.Library.Project.ProjectType[] projectTypes, DataStoreEnum store);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectUpdateServerTimelineData", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectUpdateServerTimelineDataResponse")]
	void ProjectUpdateServerTimelineData(Guid timelineType, string tlData);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectReadProjectEntities", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectReadProjectEntitiesResponse")]
	ProjectDataSet ProjectReadProjectEntities(Guid projectUid, int ProjectEntityType, DataStoreEnum dataStore);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectQueueUpdateProject2", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectQueueUpdateProject2Response")]
	void ProjectQueueUpdateProject2(Guid jobUid, Guid sessionUid, ProjectDataSet dataset, bool validateOnly);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectQueueCreateProjectAndCheckOut2_WithoutRequiredCF", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectQueueCreateProjectAndCheckOut2_WithoutRequiredCFResponse")]
	int ProjectQueueCreateProjectAndCheckOut2_WithoutRequiredCF(Guid jobUid, Guid sessionUid, string sessionDescription, ProjectDataSet dataset, bool validateOnly, bool publishProject);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/IsReportingRollupFeatureEnabled", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/IsReportingRollupFeatureEnabledResponse")]
	bool IsReportingRollupFeatureEnabled();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/GetReportingTimephasedMode", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/GetReportingTimephasedModeResponse")]
	int GetReportingTimephasedMode();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/SetReportingTimephasedMode", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/SetReportingTimephasedModeResponse")]
	void SetReportingTimephasedMode(int timephasedMode);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectGetProjectCenterProjects_SecuritySprocsWithLogging", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectGetProjectCenterProjects_SecuritySprocsWithLoggingResponse")]
	void ProjectGetProjectCenterProjects_SecuritySprocsWithLogging(Guid viewUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectGetProjectInfoforTextConvertor", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectGetProjectInfoforTextConvertorResponse")]
	string ProjectGetProjectInfoforTextConvertor(string projectUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminDeleteUserPropertiesBasedOnPersistenceKey", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminDeleteUserPropertiesBasedOnPersistenceKeyResponse")]
	void AdminDeleteUserPropertiesBasedOnPersistenceKey(string persistkey);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusingReadTaskDataForAwiopJSON", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusingReadTaskDataForAwiopJSONResponse")]
	string StatusingReadTaskDataForAwiopJSON(Guid assnUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminGetUsedWorkspacesIds", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminGetUsedWorkspacesIdsResponse")]
	Guid[] AdminGetUsedWorkspacesIds();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminReadProjectSiteLocation", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminReadProjectSiteLocationResponse")]
	string AdminReadProjectSiteLocation();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/WorkflowReadProjectSiteLocation", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/WorkflowReadProjectSiteLocationResponse")]
	string WorkflowReadProjectSiteLocation(Guid eptUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/WorkflowReadProjectSiteCollectionDefaultSettings", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/WorkflowReadProjectSiteCollectionDefaultSettingsResponse")]
	ProjectSiteCollectionDefaultSettings WorkflowReadProjectSiteCollectionDefaultSettings(Guid eptUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminResolveActiveDirectoryGroups", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminResolveActiveDirectoryGroupsResponse")]
	ActiveDirectoryGroup[] AdminResolveActiveDirectoryGroups(string[] encodedClaims, Guid[] adGroupGuids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/LookupTableReadLookupTableByUidJSON", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/LookupTableReadLookupTableByUidJSONResponse")]
	string LookupTableReadLookupTableByUidJSON(Guid ltUid, int language, string currency, DateFormatType? format, Guid? projUid, int? requestId, string query);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectReadProjectsForTimeline", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectReadProjectsForTimelineResponse")]
	ProjectDataSet ProjectReadProjectsForTimeline(Guid[] projectsUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/WorkflowIsWorkflow4Instance", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/WorkflowIsWorkflow4InstanceResponse")]
	bool WorkflowIsWorkflow4Instance(Guid instanceUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/CreateProjectFromListItem", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/CreateProjectFromListItemResponse")]
	CreateProjectFromListItemResultInfo CreateProjectFromListItem(Guid webId, Guid listId, int itemId, Guid eptId);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/UpdateIdeaListItemStatus", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/UpdateIdeaListItemStatusResponse")]
	void UpdateIdeaListItemStatus(Guid projectId, string status);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/CompareProjectProperty", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/CompareProjectPropertyResponse")]
	[ServiceKnownType(typeof(ProjectPropertyValues))]
	int CompareProjectProperty(Guid projectId, string propertyName, Guid mdPropUid, object propertyValue);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectPropertyContains", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectPropertyContainsResponse")]
	[ServiceKnownType(typeof(ProjectPropertyValues))]
	bool ProjectPropertyContains(Guid projectId, string propertyName, Guid mdPropUid, object propertyValue);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ReadProjectProperty", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ReadProjectPropertyResponse")]
	[ServiceKnownType(typeof(object[]))]
	object ReadProjectProperty(Guid projectId, string propertyName, Guid mdPropUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/UpdateProjectProperty", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/UpdateProjectPropertyResponse")]
	[ServiceKnownType(typeof(ProjectPropertyValues))]
	void UpdateProjectProperty(Guid projectId, string propertyName, Guid mdPropUid, object propertyValue, Guid jobUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/UpdateProjectStageStatus", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/UpdateProjectStageStatusResponse")]
	void UpdateProjectStageStatus(Guid projectId, Guid stageId, string statusInformation, int stageStatusValue, bool append);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ReadProjectSecurityGroupMembers", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ReadProjectSecurityGroupMembersResponse")]
	string[] ReadProjectSecurityGroupMembers(Guid projectId, Guid securityGroupUid, bool filterByDepartment);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/EnterProjectStage", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/EnterProjectStageResponse")]
	void EnterProjectStage(Guid projectId, Guid stageId);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ReadyToLeaveProjectStage", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ReadyToLeaveProjectStageResponse")]
	int ReadyToLeaveProjectStage(Guid projectId);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/LeaveProjectStage", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/LeaveProjectStageResponse")]
	void LeaveProjectStage(Guid projectId, bool bUseWorkflowCompleted);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusingReadTaskDataForTaskDetails", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusingReadTaskDataForTaskDetailsResponse")]
	TaskDetailsData StatusingReadTaskDataForTaskDetails(Guid taskUid, Guid assnUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectMakeProjectNamesUnique", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectMakeProjectNamesUniqueResponse")]
	string[] ProjectMakeProjectNamesUnique(string[] projectNames);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ReadStatusForResourceIncremental", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ReadStatusForResourceIncrementalResponse")]
	ReadStatusIncrementalResult ReadStatusForResourceIncremental(ReadStatusIncrementalQuery incrementalQuery);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminSetSiteMap", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminSetSiteMapResponse")]
	void AdminSetSiteMap(SiteMapDataSet newSiteMap);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminGetUserSyncConfigurations", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminGetUserSyncConfigurationsResponse")]
	DataSet AdminGetUserSyncConfigurations();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/RemoteTextConverterValidateAndNormalizeFilter", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/RemoteTextConverterValidateAndNormalizeFilterResponse")]
	string RemoteTextConverterValidateAndNormalizeFilter(string filterRow, long utcOffsetTicks);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminReadDatabaseQuotaAndUsage", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminReadDatabaseQuotaAndUsageResponse")]
	DatabaseQuotaAndUsage AdminReadDatabaseQuotaAndUsage();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectGetTaskItemLink", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectGetTaskItemLinkResponse")]
	string ProjectGetTaskItemLink(Guid projectUid, Guid taskUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/SecurityLinkResourceWithUser", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/SecurityLinkResourceWithUserResponse")]
	void SecurityLinkResourceWithUser(Guid resUid, string account);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/SecurityEnsureUsersAreAssignableResources", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/SecurityEnsureUsersAreAssignableResourcesResponse")]
	Guid[] SecurityEnsureUsersAreAssignableResources(string[] accounts, Microsoft.Office.Project.Server.Library.Resource.Type workResType);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/SecurityInvokeSharePointPermissionModeSync", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/SecurityInvokeSharePointPermissionModeSyncResponse")]
	void SecurityInvokeSharePointPermissionModeSync(SharePointPermissionModeSyncType syncType);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/WorkflowReadAvailableEnterpriseProjectTypesJsonString", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/WorkflowReadAvailableEnterpriseProjectTypesJsonStringResponse")]
	string WorkflowReadAvailableEnterpriseProjectTypesJsonString();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusingCreateNewAssignmentWithWorkForResource", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusingCreateNewAssignmentWithWorkForResourceResponse")]
	void StatusingCreateNewAssignmentWithWorkForResource(Guid resGuid, string sName, Guid projGuid, Guid taskGuid, Guid assnGuid, Guid sumTaskGuid, DateTime dtStart, DateTime dtFinish, double actWork, bool fMilestone, bool fAddToTimesheet, bool fSubmit, string sComment);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusingReadStatusForAssignments", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusingReadStatusForAssignmentsResponse")]
	DataSet StatusingReadStatusForAssignments(Guid[] assignmentUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminEnqueueActiveMonitorCheckJob", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminEnqueueActiveMonitorCheckJobResponse")]
	void AdminEnqueueActiveMonitorCheckJob(Guid jobUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectGetProjectInfoForCalloutJson", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectGetProjectInfoForCalloutJsonResponse")]
	string ProjectGetProjectInfoForCalloutJson(Guid projUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/GetLastCreatedProjectNameOwnedByCurrentUser", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/GetLastCreatedProjectNameOwnedByCurrentUserResponse")]
	string GetLastCreatedProjectNameOwnedByCurrentUser();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ReadCustomFieldsForPDP", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ReadCustomFieldsForPDPResponse")]
	CustomFieldDataSet ReadCustomFieldsForPDP(Guid projectUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectHasMppInDocLib", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectHasMppInDocLibResponse")]
	bool ProjectHasMppInDocLib(Guid projectUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ReadWorkingProjectEntitiesForPDP", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ReadWorkingProjectEntitiesForPDPResponse")]
	ProjectDataSet ReadWorkingProjectEntitiesForPDP(Guid projectUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/UpdatePDPInfo", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/UpdatePDPInfoResponse")]
	void UpdatePDPInfo(Guid pdpUid, string pdpUrl, string pdpDisplayName);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/EngagementRejectResourceRequests", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/EngagementRejectResourceRequestsResponse")]
	string EngagementRejectResourceRequests(Guid[] engagementUids, string lastChangeNumber, int scaleUnits, string dateRangeFrom, string dateRangeTo, int dateRangeUnits, bool timephased, string comment);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/CapacityPlanningDataGetCapacityPlanningForGridJson", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/CapacityPlanningDataGetCapacityPlanningForGridJsonResponse")]
	string CapacityPlanningDataGetCapacityPlanningForGridJson(Guid[] resUIDs, int selectedViewType, string startDate, string endDate, int timeScale, int workUnit, bool includeProposedBookings);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/CapacityPlanningGetCapacityPlanningJsGridGroupNodeValueList", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/CapacityPlanningGetCapacityPlanningJsGridGroupNodeValueListResponse")]
	string CapacityPlanningGetCapacityPlanningJsGridGroupNodeValueList(Guid[] resUIDs, int selectedViewType, string startDate, string endDate, int timeScale, int workUnit, bool includeProposedBookings);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/EngagementReadCommentsForEngagementsJson", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/EngagementReadCommentsForEngagementsJsonResponse")]
	string EngagementReadCommentsForEngagementsJson(Guid[] engagementUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/EngagementGetProjectTeamJson", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/EngagementGetProjectTeamJsonResponse")]
	string EngagementGetProjectTeamJson(Guid projectUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/EngagementGetResourcesAndProjectsCurrentUserCanManageFromResourceList", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/EngagementGetResourcesAndProjectsCurrentUserCanManageFromResourceListResponse")]
	string EngagementGetResourcesAndProjectsCurrentUserCanManageFromResourceList(Guid[] resourceUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/EngagementCreateApprovedEngagement", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/EngagementCreateApprovedEngagementResponse")]
	Guid EngagementCreateApprovedEngagement(string engagementDataJson);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/CapacityPlanningDataGetCapacityPlanningHighChartsSeriesJson", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/CapacityPlanningDataGetCapacityPlanningHighChartsSeriesJsonResponse")]
	string CapacityPlanningDataGetCapacityPlanningHighChartsSeriesJson(Guid[] resUIDs, int selectedViewType, string startDate, string endDate, int timeScale, int workUnit, bool includeProposedBookings, bool rightToLeftLanguage);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ViewGetAllPortfolioFieldsAndTypesTyped2", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ViewGetAllPortfolioFieldsAndTypesTyped2Response")]
	ViewFieldList ViewGetAllPortfolioFieldsAndTypesTyped2();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ViewGetAllProjectFieldsAndTypesTyped2", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ViewGetAllProjectFieldsAndTypesTyped2Response")]
	ViewFieldList ViewGetAllProjectFieldsAndTypesTyped2(Guid table_uid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ViewGetAllResRegFieldsAndTypesTyped2", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ViewGetAllResRegFieldsAndTypesTyped2Response")]
	ViewFieldList ViewGetAllResRegFieldsAndTypesTyped2();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ViewGetResourceAssignmentFieldsAndTypesTyped2", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ViewGetResourceAssignmentFieldsAndTypesTyped2Response")]
	ViewFieldList ViewGetResourceAssignmentFieldsAndTypesTyped2();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/EngagementSendResourceRequestsUpdate", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/EngagementSendResourceRequestsUpdateResponse")]
	string EngagementSendResourceRequestsUpdate(string unvalidatedChangesJson, string validatedChangesJson, string clientEngagementPropertiesDictJson, int scaleUnits, string dateRangeFrom, string dateRangeTo, int dateRangeUnits, bool timephased, bool doAccept, string comment);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/TimeSheetGetTimesheetForGridJsonFromViewUid", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/TimeSheetGetTimesheetForGridJsonFromViewUidResponse")]
	string TimeSheetGetTimesheetForGridJsonFromViewUid(JsGridSerializerArguments gridSerializerArgs, Guid tsUid, Guid viewUid, string changesJson, string viewOptionsJson);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectGetProjectCenterProjectsForGridJson", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectGetProjectCenterProjectsForGridJsonResponse")]
	string ProjectGetProjectCenterProjectsForGridJson(JsGridSerializerArguments gridSerializerArgs, Guid viewUid, int store, bool showInsertedProjects, bool clearPersistedProperties);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectRecordClientPerformanceMetrics", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectRecordClientPerformanceMetricsResponse")]
	void ProjectRecordClientPerformanceMetrics(string userAgent, string hostName, string pathName, long navigationStart, long unloadEventStart, long unloadEventEnd, long redirectStart, long redirectEnd, long fetchStart, long domainLookupStart, long domainLookupEnd, long connectStart, long connectEnd, long requestStart, long responseStart, long responseEnd, long domLoading, long domInteractive, long domContentLoadedEventStart, long domContentLoadedEventEnd, long domComplete, long loadEventStart, long loadEventEnd, int redirectCount, int navigationType, int scriptResourceCount, long scriptResourceDownloadStart, long scriptResourceDownloadEnd, int themeResourceCount, long themeResourceDownloadStart, long themeResourceDownloadEnd, int imageResourceCount, long imageResourceDownloadStart, long imageResourceDownloadEnd, int estimatedNetworkLatency);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectForceCloseProjectActiveSession", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectForceCloseProjectActiveSessionResponse")]
	void ProjectForceCloseProjectActiveSession(Guid projectUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectGetProjectDetailsForGridJson", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectGetProjectDetailsForGridJsonResponse")]
	string ProjectGetProjectDetailsForGridJson(string sessionIdToken, JsGridSerializerArguments gridSerializerArgs, Guid projUid, Guid[] subProjUids, int storeId, string changesJson, bool firstTaskViewLoad, bool showProjectSummaryTask, Guid viewUid, bool? expandSubprojects, bool clearPersistedProperties);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusingReadStatusApprovalPreviewForGridJson", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusingReadStatusApprovalPreviewForGridJsonResponse")]
	string StatusingReadStatusApprovalPreviewForGridJson(JsGridSerializerArguments gridSerializerArgs, Guid viewUid, string acceptedAssignmentUidsText, bool includeSummaryTasks);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectOpenProject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectOpenProjectResponse")]
	string ProjectOpenProject(Guid projectUid, Guid? pcsServerId, out OpenProjectState openProjectState);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectGetBaselineDataFromPcsWorker", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectGetBaselineDataFromPcsWorkerResponse")]
	string ProjectGetBaselineDataFromPcsWorker(string sessionIdToken, bool showTimeWithDates);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectGetProjectActiveSession", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectGetProjectActiveSessionResponse")]
	string ProjectGetProjectActiveSession(Guid projectUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectCloseProject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectCloseProjectResponse")]
	void ProjectCloseProject(string sessionIdToken, Guid projectUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectModifyProject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectModifyProjectResponse")]
	string ProjectModifyProject(string sessionIdToken, Guid projectUid, string changesJson, string keyTableTypeMapJson, string updatedAssnInfoMapJson, bool compressGuids, string serializedTextConverterConfiguration);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectSaveProject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectSaveProjectResponse")]
	void ProjectSaveProject(string sessionIdToken, Guid projectUid, Guid jobGuid, Guid sessionUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectUndo", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectUndoResponse")]
	void ProjectUndo(string sessionIdToken, Guid projectUid, int changeNumber);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectRedo", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectRedoResponse")]
	void ProjectRedo(string sessionIdToken, Guid projectUid, int changeNumber);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/EngineAPIOpenProject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/EngineAPIOpenProjectResponse")]
	string EngineAPIOpenProject(string sessionIdToken, Guid projectGuid, bool inVisibilitySyncMode);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/EngineAPISaveProject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/EngineAPISaveProjectResponse")]
	void EngineAPISaveProject(string sessionIdToken, Guid projectGuid, Guid jobGuid, Guid sessionGuid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/EngineAPICloseProject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/EngineAPICloseProjectResponse")]
	void EngineAPICloseProject(string sessionIdToken, Guid projectGuid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/EngineAPICreateTask", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/EngineAPICreateTaskResponse")]
	void EngineAPICreateTask(string sessionIdToken, Guid projectGuid, Guid newTaskGuid, Guid taskAfterGuid, int outlineLevel, int changeNumber);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/EngineAPICreateAssignment", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/EngineAPICreateAssignmentResponse")]
	void EngineAPICreateAssignment(string sessionIdToken, Guid projectGuid, Guid assignmentGuid, Guid taskGuid, Guid resourceGuid, int changeNumber);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/EngineAPICreateResource", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/EngineAPICreateResourceResponse")]
	void EngineAPICreateResource(string sessionIdToken, Guid projectGuid, Guid resourceGuid, int changeNumber);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/EngineAPICreateLink", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/EngineAPICreateLinkResponse")]
	void EngineAPICreateLink(string sessionIdToken, Guid projectGuid, Guid linkGuid, Guid predecessorTaskGuid, Guid successorTaskGuid, int changeNumber);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/EngineAPIDeleteData", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/EngineAPIDeleteDataResponse")]
	void EngineAPIDeleteData(string sessionIdToken, Guid projectGuid, EntityType entityType, Guid entityGuid, int changeNumber);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/EngineAPIUndo", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/EngineAPIUndoResponse")]
	void EngineAPIUndo(string sessionIdToken, Guid projectGuid, int changeNumber);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/EngineAPIRedo", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/EngineAPIRedoResponse")]
	void EngineAPIRedo(string sessionIdToken, Guid projectGuid, int changeNumber);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/EngineAPIIndentTask", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/EngineAPIIndentTaskResponse")]
	void EngineAPIIndentTask(string sessionIdToken, Guid projectGuid, Guid taskGuid, int changeNumber);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/EngineAPIOutdentTask", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/EngineAPIOutdentTaskResponse")]
	void EngineAPIOutdentTask(string sessionIdToken, Guid projectGuid, Guid taskGuid, int changeNumber);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/EngineAPIUpdateData", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/EngineAPIUpdateDataResponse")]
	void EngineAPIUpdateData(string sessionIdToken, Guid projectGuid, EntityType entityType, Guid entityGuid, string propertyId, int winProjPid, object workerData, int changeNumber);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/EngineAPIReadData", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/EngineAPIReadDataResponse")]
	object EngineAPIReadData(string sessionIdToken, Guid projectGuid, EntityType entityType, Guid entityGuid, string propertyId, int winProjPid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectSetOrClearBaseline", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectSetOrClearBaselineResponse")]
	string ProjectSetOrClearBaseline(string sessionIdToken, Guid projectUid, string serializedTextConverterConfiguration, int changeNumber, int baselineNum, bool clear);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/EngineAPISetBaseline", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/EngineAPISetBaselineResponse")]
	void EngineAPISetBaseline(string sessionIdToken, Guid projectGuid, int baselineNum, int changeNumber);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ViewGetAllProjectFieldsAndTypesTyped", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ViewGetAllProjectFieldsAndTypesTypedResponse")]
	ViewFieldsDataSet ViewGetAllProjectFieldsAndTypesTyped(Guid table_uid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ViewGetAllResRegFieldsAndTypesTyped", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ViewGetAllResRegFieldsAndTypesTypedResponse")]
	ViewFieldsDataSet ViewGetAllResRegFieldsAndTypesTyped();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ViewGetViewReportsByType", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ViewGetViewReportsByTypeResponse")]
	DataSet ViewGetViewReportsByType(ViewConstants.ViewType viewType, Guid tsUID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/WinProjGetEGlobalProjectGuid", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/WinProjGetEGlobalProjectGuidResponse")]
	Guid WinProjGetEGlobalProjectGuid();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/PlannerQueueCreateBaselineOrTemporarySolution", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/PlannerQueueCreateBaselineOrTemporarySolutionResponse")]
	string PlannerQueueCreateBaselineOrTemporarySolution(Guid analysisUid, Guid optimizerSolutionUid, Guid oldSolutionUid, string[] solutionOptions, string solutionGridChangesJson, string[] costPerRoleValues);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/OptimizerGetPlannerSolutionReportJSON", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/OptimizerGetPlannerSolutionReportJSONResponse")]
	string OptimizerGetPlannerSolutionReportJSON(int reportType, Guid analysisUid, Guid solutionUid, string[] sortColNames, bool[] sortColOrders, Guid[] projUids, Guid[] roleUids, string fromDate, string toDate);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/OptimizerGetPlannerRequestAvailabilityReportJSON", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/OptimizerGetPlannerRequestAvailabilityReportJSONResponse")]
	string OptimizerGetPlannerRequestAvailabilityReportJSON(Guid analysisUid, Guid solutionUid, Guid[] projUids, Guid[] roleUids, string fromDate, string toDate, Guid viewUid, string[] sortColNames, bool[] sortColOrders, int sortGridType, long utcOffsetTicks);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/PlannerUpdateSolutionProperties", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/PlannerUpdateSolutionPropertiesResponse")]
	void PlannerUpdateSolutionProperties(Guid solutionUid, string solutionName, bool temporary);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/PlannerGetTemporarySolutionUid", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/PlannerGetTemporarySolutionUidResponse")]
	Guid PlannerGetTemporarySolutionUid(Guid optimizerSolutionUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/OptimizerReadOptimizerSolutions", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/OptimizerReadOptimizerSolutionsResponse")]
	OptimizerSolutionDataSet OptimizerReadOptimizerSolutions(Guid analysisUid, Guid[] solutionUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/OptimizerGetTemporaryOptimizerSolutionUid", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/OptimizerGetTemporaryOptimizerSolutionUidResponse")]
	Guid OptimizerGetTemporaryOptimizerSolutionUid(Guid analysisUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/PlannerReadSolutions", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/PlannerReadSolutionsResponse")]
	PlannerSolutionDataSet PlannerReadSolutions(Guid optimizerSolutionUid, Guid[] solutionUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/OptimizerReadMetricsValuesForOptimizerSolutions", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/OptimizerReadMetricsValuesForOptimizerSolutionsResponse")]
	OptimizerMetricValue[] OptimizerReadMetricsValuesForOptimizerSolutions(Guid analysisUid, Guid[] solutionUIDs);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/OptimizerReadMetricsValuesForPlannerSolutions", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/OptimizerReadMetricsValuesForPlannerSolutionsResponse")]
	OptimizerMetricValue[] OptimizerReadMetricsValuesForPlannerSolutions(Guid analysisUid, Guid[] solutionUIDs);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/WorkflowReadPDPsForProject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/WorkflowReadPDPsForProjectResponse")]
	PDPItem[] WorkflowReadPDPsForProject(Guid proj_uid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectReadIssueAndRiskDataFromReportingStore", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectReadIssueAndRiskDataFromReportingStoreResponse")]
	DataTable ProjectReadIssueAndRiskDataFromReportingStore(PWSListTemplateType templateType);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectQueueSynchronizeSPList", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectQueueSynchronizeSPListResponse")]
	void ProjectQueueSynchronizeSPList(Guid jobUid, Guid projectUid, PWSListTemplateType templateType);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/OptimizerQueueCreateOptimizerSolutionJSON", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/OptimizerQueueCreateOptimizerSolutionJSONResponse")]
	string OptimizerQueueCreateOptimizerSolutionJSON(Guid analysisUid, Guid oldSolutionUid, string solutionName, Guid[] constraintUids, string[] constraintLimits, OptimizerSolutionUpdate[] solutionUpdates, bool useDependencies, bool reloadConstraints, bool isTemporary, bool isBaseline);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/OptimizerGetOptimizerSolutionDashboardJSON", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/OptimizerGetOptimizerSolutionDashboardJSONResponse")]
	string OptimizerGetOptimizerSolutionDashboardJSON(Guid solutionUid, Guid[] constraintUids, bool refreshConstraints, string[] sortColNames, bool[] sortColOrders, Guid[] compareToProjUids, int[] compareToProjStatuses, Guid viewUid, long utcOffsetTicks);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/OptimizerGetPlannerSolutionDashboardJSON", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/OptimizerGetPlannerSolutionDashboardJSONResponse")]
	string OptimizerGetPlannerSolutionDashboardJSON(Guid solutionUid, Guid viewUid, string[] sortColNames, bool[] sortColOrders, string compareToProjectStatusesJson, string unchangedStartDatesJson, long utcOffsetTicks);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectReadProjectImpactsForPWA", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectReadProjectImpactsForPWAResponse")]
	ProjectImpactDataSet ProjectReadProjectImpactsForPWA(Guid projectUid, Guid pdpUid, Guid webPartUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectQueueUpdateProjectImpactsForPWA", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectQueueUpdateProjectImpactsForPWAResponse")]
	void ProjectQueueUpdateProjectImpactsForPWA(Guid jobUid, Guid sessionUid, ProjectImpactDataSet projectImpactDataSet, Guid pdpUid, Guid webPartUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/OptimizerUpdateOptimizerAnalysisMetrics", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/OptimizerUpdateOptimizerAnalysisMetricsResponse")]
	bool OptimizerUpdateOptimizerAnalysisMetrics(Guid analysisUid, Guid[] metricUIDs, int metricType, int metricUsage);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/OptimizerGetOptimizerSolutionTotalsMetricJSON", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/OptimizerGetOptimizerSolutionTotalsMetricJSONResponse")]
	string OptimizerGetOptimizerSolutionTotalsMetricJSON(Guid analysisUid, Guid solutionUid, bool forOptimizer);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/OptimizerReadOptimizerAnalysisMetrics", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/OptimizerReadOptimizerAnalysisMetricsResponse")]
	DataTable OptimizerReadOptimizerAnalysisMetrics(Guid analysisUid, int metricType, int metricUsage);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectValidateRequiredProjectSummaryData", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectValidateRequiredProjectSummaryDataResponse")]
	DataSet ProjectValidateRequiredProjectSummaryData(Guid projectUid, int validationLevel);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/WorkflowUpdateWorkflowStatus", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/WorkflowUpdateWorkflowStatusResponse")]
	void WorkflowUpdateWorkflowStatus(WorkflowDataSet workflowDS);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/WorkflowRegisterForEvent", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/WorkflowRegisterForEventResponse")]
	void WorkflowRegisterForEvent(Guid instanceUid, string eventName, Guid correlationId, Guid subscriptionUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/WorkflowUnregisterForEvent", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/WorkflowUnregisterForEventResponse")]
	void WorkflowUnregisterForEvent(Guid subscriptionUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/WorkflowGetEventSubscriptionCount", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/WorkflowGetEventSubscriptionCountResponse")]
	int WorkflowGetEventSubscriptionCount(Guid instanceUid, string eventName, Guid correlationId);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/WorkflowReadCurrentWorkflowStage", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/WorkflowReadCurrentWorkflowStageResponse")]
	string WorkflowReadCurrentWorkflowStage(Guid projectUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/UserDelegationActivateDelegation", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/UserDelegationActivateDelegationResponse")]
	void UserDelegationActivateDelegation(Guid delegationUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/UserDelegationDeactivateDelegation", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/UserDelegationDeactivateDelegationResponse")]
	void UserDelegationDeactivateDelegation(Guid resUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/UserDelegationReadDelegableResources", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/UserDelegationReadDelegableResourcesResponse")]
	ResourceDataSet UserDelegationReadDelegableResources();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/UserDelegationDeleteDelegationsBefore", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/UserDelegationDeleteDelegationsBeforeResponse")]
	void UserDelegationDeleteDelegationsBefore(DateTime endDate);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/UserDelegationReadManageableResources", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/UserDelegationReadManageableResourcesResponse")]
	ResourceDataSet UserDelegationReadManageableResources();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/OptimizerGetOptimizerAnalysisSelectedProjectsJSON", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/OptimizerGetOptimizerAnalysisSelectedProjectsJSONResponse")]
	string OptimizerGetOptimizerAnalysisSelectedProjectsJSON(Guid[] projectUids, Guid viewUid, string[] sortColumnNames, bool[] sortColumnOrders, long utcOffsetTicks);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/OptimizerReadPlannerEfficientFrontier", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/OptimizerReadPlannerEfficientFrontierResponse")]
	PlannerSolutionDataSet OptimizerReadPlannerEfficientFrontier(Guid analysisUid, Guid selectedSolutionUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/QueueSystemReadAllJobStatusForCorrelation", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/QueueSystemReadAllJobStatusForCorrelationResponse")]
	QueueStatusDataSet QueueSystemReadAllJobStatusForCorrelation(Guid correlationUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/DriverGetDriverUidsWithProjectImpactValues", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/DriverGetDriverUidsWithProjectImpactValuesResponse")]
	Guid[] DriverGetDriverUidsWithProjectImpactValues();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/WorkflowReadProjectListByEnterpriseProjectTypeJSON", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/WorkflowReadProjectListByEnterpriseProjectTypeJSONResponse")]
	string WorkflowReadProjectListByEnterpriseProjectTypeJSON(Guid enterpriseProjectTypeUid, string[] sortColumnNames, bool[] sortColumnOrders);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/OptimizerReadEfficientFrontier", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/OptimizerReadEfficientFrontierResponse")]
	OptimizerSolutionDataSet OptimizerReadEfficientFrontier(Guid analysisUid, Guid selectedSolutionUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/DriverNormalizePriorityValuesJSON", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/DriverNormalizePriorityValuesJSONResponse")]
	string DriverNormalizePriorityValuesJSON(Guid prioritizationUid, Guid[] keyUids, double[] percentValues, string[] percentValuesLocalized);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/OptimizerQueueRefreshPlannerData", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/OptimizerQueueRefreshPlannerDataResponse")]
	string OptimizerQueueRefreshPlannerData(Guid analysisUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/WorkflowReadDependenciesOnPDP", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/WorkflowReadDependenciesOnPDPResponse")]
	DataSet WorkflowReadDependenciesOnPDP(Guid pdpUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusingReadStatusApprovalHistoryForGridJson", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusingReadStatusApprovalHistoryForGridJsonResponse")]
	string StatusingReadStatusApprovalHistoryForGridJson(JsGridSerializerArguments gridSerializerArgs, string filter, string fromDate, string toDate);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusingDeleteStatusApprovalHistories", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusingDeleteStatusApprovalHistoriesResponse")]
	void StatusingDeleteStatusApprovalHistories(Guid[] historyUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/LookupTableReadLocalLookupTablesByUids", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/LookupTableReadLocalLookupTablesByUidsResponse")]
	LookupTableDataSet LookupTableReadLocalLookupTablesByUids(Guid projUid, Guid[] ltUidList);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectProcessProjectsToOpenFromProjectCenter", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectProcessProjectsToOpenFromProjectCenterResponse")]
	string[] ProjectProcessProjectsToOpenFromProjectCenter(Guid[] projectUids, bool openReadOnly);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusReportsReadUsersForStatusReports", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusReportsReadUsersForStatusReportsResponse")]
	DataSet StatusReportsReadUsersForStatusReports();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/WorkflowCleanUpDeletedPDPUsage", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/WorkflowCleanUpDeletedPDPUsageResponse")]
	void WorkflowCleanUpDeletedPDPUsage(Guid pdpUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/DriverReadDriverImpactStatements", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/DriverReadDriverImpactStatementsResponse")]
	DriverDataSet DriverReadDriverImpactStatements(Guid[] driverUidList);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourceGetTeamBuilderTeamForGridJson", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourceGetTeamBuilderTeamForGridJsonResponse")]
	string ResourceGetTeamBuilderTeamForGridJson(string queryInfoClassName, Guid projectUid, int store);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminReadSubwebNames", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminReadSubwebNamesResponse")]
	DataSet AdminReadSubwebNames(Guid[] webAppUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusingReadTeamTasksForGridJson", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusingReadTeamTasksForGridJsonResponse")]
	string StatusingReadTeamTasksForGridJson(JsGridSerializerArguments gridSerializerArgs, Guid viewUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusingUpdateTeamTasks", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusingUpdateTeamTasksResponse")]
	void StatusingUpdateTeamTasks(string updateXml);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/PlannerGetAnalysisResourceCount", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/PlannerGetAnalysisResourceCountResponse")]
	int PlannerGetAnalysisResourceCount(Guid roleCustomFieldGuid, string projUids, Guid deptGuid, Guid rbsGuid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ViewGetResourceAssignmentFieldsAndTypesTyped", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ViewGetResourceAssignmentFieldsAndTypesTypedResponse")]
	ViewFieldsDataSet ViewGetResourceAssignmentFieldsAndTypesTyped();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectGetEnterpriseStandardCalendarUid", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectGetEnterpriseStandardCalendarUidResponse")]
	Guid ProjectGetEnterpriseStandardCalendarUid();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourceGetResourceCenterResourceSelectionDataJson", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourceGetResourceCenterResourceSelectionDataJsonResponse")]
	string ResourceGetResourceCenterResourceSelectionDataJson(string resUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectIsMasterProject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectIsMasterProjectResponse")]
	bool ProjectIsMasterProject(Guid projectUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/WorkflowReadEptForGridJson", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/WorkflowReadEptForGridJsonResponse")]
	string WorkflowReadEptForGridJson(JsGridSerializerArguments gridSerializerArgs, string filter);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/OptimizerGetPrioritiesUsingCustomFieldsGridJson", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/OptimizerGetPrioritiesUsingCustomFieldsGridJsonResponse")]
	string OptimizerGetPrioritiesUsingCustomFieldsGridJson(JsGridSerializerArguments gridSerializerArgs, Guid analysisUid, Guid[] addedCustomFieldUids, Guid[] removedCustomFieldUids, string changesJson);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/OptimizerQueueUpdateAnalysisPriorityDataJson", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/OptimizerQueueUpdateAnalysisPriorityDataJsonResponse")]
	string OptimizerQueueUpdateAnalysisPriorityDataJson(Guid analysisUid, AnalysisPriorityData[] priorityData);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/TimeSheetReadTimeSheetSettingsAndPeriod", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/TimeSheetReadTimeSheetSettingsAndPeriodResponse")]
	TimeSheetSettingsAndPeriodDataSet TimeSheetReadTimeSheetSettingsAndPeriod(Guid? requestedTimeSheetUid, Guid? requestedTimePeriodUid, DateTime? requestedDate);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/GetProjectDrilldownInformation", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/GetProjectDrilldownInformationResponse")]
	ProjectDrillDownInfo GetProjectDrilldownInformation(Guid projectUid, string userPropToClear, int returnLocationId, bool useProjectVisibilityMode);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/WorkflowGetProjectFieldPartInformation", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/WorkflowGetProjectFieldPartInformationResponse")]
	ProjectFieldInfo WorkflowGetProjectFieldPartInformation(Guid projectUid, Guid[] fieldUids, Guid pdpUid, Guid storageKey, int pageLCID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/WorkflowGetPDPFeatureInformation", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/WorkflowGetPDPFeatureInformationResponse")]
	PDPFeatureInfo WorkflowGetPDPFeatureInformation(Guid projectUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/SecurityFilterUserObjectListPermission", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/SecurityFilterUserObjectListPermissionResponse")]
	Guid[] SecurityFilterUserObjectListPermission(Guid categoryPermissionUid, Guid objectTypeUid, Guid[] objectUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/WorkflowReadProjectEntitiesForEPT", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/WorkflowReadProjectEntitiesForEPTResponse")]
	ProjectDataSet WorkflowReadProjectEntitiesForEPT(Guid entepriseProjectTypeUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/SecurityReadUserEffectiveRightsJson", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/SecurityReadUserEffectiveRightsJsonResponse")]
	string SecurityReadUserEffectiveRightsJson(int permissionType, Guid resUid, Guid securityObjectUid, int viewType);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourcePlanUIGetResourcePlansForGridJson", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourcePlanUIGetResourcePlansForGridJsonResponse")]
	string ResourcePlanUIGetResourcePlansForGridJson(JsGridSerializerArguments gridSerializerArgs, Guid viewUid, Guid projUid, string dateRangeFrom, string dateRangeTo, int scaleUnits, int dateRangeUnits);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourcePlanUISaveResourcePlans", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourcePlanUISaveResourcePlansResponse")]
	string ResourcePlanUISaveResourcePlans(string ChangesJson, Guid ProjUid, Guid ViewUid, int Utilization, string UtilizationDate, string dateRangeFrom, string dateRangeTo, int scaleUnits, int dateRangeUnits, bool publish);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourcePlanUIWaitForAndCheckOutResourcePlan", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourcePlanUIWaitForAndCheckOutResourcePlanResponse")]
	bool ResourcePlanUIWaitForAndCheckOutResourcePlan(Guid ProjUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/DriverUpdatePriorityValuesManual", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/DriverUpdatePriorityValuesManualResponse")]
	void DriverUpdatePriorityValuesManual(Guid prioritizationUid, Guid[] keyUids, double[] percentValues, string[] percentValuesLocalized);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourcePlanUIReadResourcePlansCalcData", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourcePlanUIReadResourcePlansCalcDataResponse")]
	string ResourcePlanUIReadResourcePlansCalcData(Guid ProjUid, Guid ViewUid, string dateRangeFrom, string dateRangeTo, int scaleUnits, int dateRangeUnits);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/TimeSheetProcessGridUpdates", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/TimeSheetProcessGridUpdatesResponse")]
	void TimeSheetProcessGridUpdates(Guid prdUid, Guid tsUid, string changesJson, string viewOptionsJson, bool submit, Guid nextApproverUid, string comment, Guid[] submitLines, string tsName, string tsComment);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/SecurityReadEffectiveCategoryPermissionsOnObjects", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/SecurityReadEffectiveCategoryPermissionsOnObjectsResponse")]
	DataSet SecurityReadEffectiveCategoryPermissionsOnObjects(Guid objTypeUid, Guid[] objUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminReadLineClassesForUser", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminReadLineClassesForUserResponse")]
	TimesheetLineClassDataSet AdminReadLineClassesForUser(Guid resourceUid, TimesheetEnum.LineClassType type, TimesheetEnum.LineClassState classState);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminGetDatabaseReadOnlyState", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminGetDatabaseReadOnlyStateResponse")]
	bool AdminGetDatabaseReadOnlyState();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectReadServerTimelineDataForJSON", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectReadServerTimelineDataForJSONResponse")]
	string ProjectReadServerTimelineDataForJSON(Guid projUid, DataStoreEnum storeId);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectReadProjectListForTimeline", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectReadProjectListForTimelineResponse")]
	ProjectDataSet ProjectReadProjectListForTimeline();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectReadTasksForTimeline", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectReadTasksForTimelineResponse")]
	DataSet ProjectReadTasksForTimeline(Guid projectUid, string viewName, int storeId);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectSaveTasksForTimeline", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectSaveTasksForTimelineResponse")]
	void ProjectSaveTasksForTimeline(Guid projectUid, string viewName, string tlViewData);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/SecurityReadSPGroupLinkInfo", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/SecurityReadSPGroupLinkInfoResponse")]
	DataSet SecurityReadSPGroupLinkInfo();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/QueueSystemReadAllJobStatusUI", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/QueueSystemReadAllJobStatusUIResponse")]
	QueueStatusDataSet QueueSystemReadAllJobStatusUI(QueueConstants.JobState[] jobStates, QueueConstants.QueueMsgType[] messageTypes, DateTime fromDate, DateTime toDate, int maxRows, bool includeWaitTime, string defaultProjName, string defaultOwnerName, QueueConstants.SortColumn sortColumn, QueueConstants.SortOrder sortOrder);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/QueueSystemReadProjectJobStatusUI", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/QueueSystemReadProjectJobStatusUIResponse")]
	QueueStatusDataSet QueueSystemReadProjectJobStatusUI(Guid[] projectGUIDs, QueueConstants.QueueMsgType[] messageTypes, QueueConstants.JobState[] JobCompletionStates, DateTime fromDate, DateTime toDate, int maxRows, bool includeWaitTime, string defaultProjName, string defaultOwnerName, QueueConstants.SortColumn sortColumn, QueueConstants.SortOrder sortOrder);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/QueueSystemReadMyJobStatusUI", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/QueueSystemReadMyJobStatusUIResponse")]
	QueueStatusDataSet QueueSystemReadMyJobStatusUI(QueueConstants.QueueMsgType[] messageTypes, QueueConstants.JobState[] JobCompletionState, DateTime fromDate, DateTime toDate, int maxRows, bool includeWaitTime, string defaultProjName, string defaultOwnerName, QueueConstants.SortColumn sortColumn, QueueConstants.SortOrder sortOrder);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourceGetTeamBuilderResourcesForGridJson", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourceGetTeamBuilderResourcesForGridJsonResponse")]
	string ResourceGetTeamBuilderResourcesForGridJson(JsGridSerializerArguments gridSerializerArgs, string queryInfoClassName, Guid matchFilterResourceUid, Guid viewUid, int store, bool clearPersistedProperties);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourceCheckResourceHasAssignResourcesPermission", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourceCheckResourceHasAssignResourcesPermissionResponse")]
	bool ResourceCheckResourceHasAssignResourcesPermission();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourceFindValidDefaultAssignmentOwnerResources", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourceFindValidDefaultAssignmentOwnerResourcesResponse")]
	DataSet ResourceFindValidDefaultAssignmentOwnerResources(string query);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourceFindValidTimesheetManagerResources", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourceFindValidTimesheetManagerResourcesResponse")]
	DataSet ResourceFindValidTimesheetManagerResources(string query, Guid timesheetSubject);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourceGetResourceAssignmentsForGridJson", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourceGetResourceAssignmentsForGridJsonResponse")]
	string ResourceGetResourceAssignmentsForGridJson(JsGridSerializerArguments gridSerializerArgs, bool includeSummaryTasks, bool timephased, Guid[] resourceUids, Guid viewUid, int store, string serializedDateEarliest, string serializedDateLatest, bool clearPersistedProperties, bool isOvertimeWorkEnabled, bool isScheduledWorkEnabled);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourceReadResourceCount", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourceReadResourceCountResponse")]
	int ResourceReadResourceCount(int resourceFilter);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourceReadResourceListAll", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourceReadResourceListAllResponse")]
	ResourceDataSet ResourceReadResourceListAll();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourceReadUserListAll", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourceReadUserListAllResponse")]
	ResourceDataSet ResourceReadUserListAll();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourceReadUserSummary", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourceReadUserSummaryResponse")]
	ResourceDataSet ResourceReadUserSummary(Guid resourceUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourceReadCurrentUserSummary", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourceReadCurrentUserSummaryResponse")]
	ResourceDataSet ResourceReadCurrentUserSummary();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourceReadUserSummariesFilterByNameOrEmail", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourceReadUserSummariesFilterByNameOrEmailResponse")]
	ResourceDataSet ResourceReadUserSummariesFilterByNameOrEmail(string filter);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourceReadUserSummariesAll", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourceReadUserSummariesAllResponse")]
	ResourceDataSet ResourceReadUserSummariesAll();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourceUserGuidsToNames", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourceUserGuidsToNamesResponse")]
	ResourceDataSet ResourceUserGuidsToNames(Guid[] resGuids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourceGuidsToNames", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourceGuidsToNamesResponse")]
	DataSet ResourceGuidsToNames(Guid[] resGuids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourceUserNamesToGuids", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourceUserNamesToGuidsResponse")]
	DataSet ResourceUserNamesToGuids(string[] resNames);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourceReadResourceCountUsingCategoryPermissionCheck", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourceReadResourceCountUsingCategoryPermissionCheckResponse")]
	int ResourceReadResourceCountUsingCategoryPermissionCheck(bool usersOnly, Guid[] projUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourceReadUserListUsingCategoryPermissionCheck", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourceReadUserListUsingCategoryPermissionCheckResponse")]
	ResourceDataSet ResourceReadUserListUsingCategoryPermissionCheck(ResourceActiveFilter filter, Guid[] projUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourceGuidsToNamesUsingCategoryPermissionCheck", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourceGuidsToNamesUsingCategoryPermissionCheckResponse")]
	DataSet ResourceGuidsToNamesUsingCategoryPermissionCheck(Guid[] resGuids, Guid[] projUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourceUserNamesToGuidsForTimesheet", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourceUserNamesToGuidsForTimesheetResponse")]
	DataSet ResourceUserNamesToGuidsForTimesheet(string[] resNames, Guid tsUID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourceUpdateResourceAndAuthorization", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourceUpdateResourceAndAuthorizationResponse")]
	void ResourceUpdateResourceAndAuthorization(ResourceDataSet resources, ResourceAuthorizationDataSet users, bool validateOnly);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourceDeleteResourcesCleanup", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourceDeleteResourcesCleanupResponse")]
	void ResourceDeleteResourcesCleanup(Guid[] rscsList);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourcePlanUpdateResourcePlan", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourcePlanUpdateResourcePlanResponse")]
	string ResourcePlanUpdateResourcePlan(string newResourcesJson, string removedResourcesJson, Guid projUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourcePlanGetResourcesInPlan", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ResourcePlanGetResourcesInPlanResponse")]
	ResourcePlanDataSet ResourcePlanGetResourcesInPlan(Guid projectUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/RulesGetProjectsForOwner", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/RulesGetProjectsForOwnerResponse")]
	DataSet RulesGetProjectsForOwner();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/RulesGetMgrResourcesOrderByName", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/RulesGetMgrResourcesOrderByNameResponse")]
	DataSet RulesGetMgrResourcesOrderByName();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/RulesReadRulesSummaryForMgr", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/RulesReadRulesSummaryForMgrResponse")]
	DataSet RulesReadRulesSummaryForMgr();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/RulesReadProjectsForRule", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/RulesReadProjectsForRuleResponse")]
	DataSet RulesReadProjectsForRule(Guid ruleUID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/RulesReadRevertedProjectsForRule", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/RulesReadRevertedProjectsForRuleResponse")]
	DataSet RulesReadRevertedProjectsForRule(Guid ruleUID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/RulesReadResourcesForRule", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/RulesReadResourcesForRuleResponse")]
	DataSet RulesReadResourcesForRule(Guid ruleUID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/RulesReadRevertedResourcesForRule", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/RulesReadRevertedResourcesForRuleResponse")]
	DataSet RulesReadRevertedResourcesForRule(Guid ruleUID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/RulesReadDelegToResourcesForRule", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/RulesReadDelegToResourcesForRuleResponse")]
	DataSet RulesReadDelegToResourcesForRule(Guid ruleUID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/RulesReadRevertedDelegToResourcesForRule", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/RulesReadRevertedDelegToResourcesForRuleResponse")]
	DataSet RulesReadRevertedDelegToResourcesForRule(Guid ruleUID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/RulesReplaceRule", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/RulesReplaceRuleResponse")]
	void RulesReplaceRule(Guid ruleUID, RulesDataSet ds);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/RulesCopyRule", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/RulesCopyRuleResponse")]
	void RulesCopyRule(Guid ruleUID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/RulesReadRule", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/RulesReadRuleResponse")]
	RulesDataSet RulesReadRule(Guid ruleUID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/RulesReadRulesFieldList", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/RulesReadRulesFieldListResponse")]
	RulesFieldListDataSet RulesReadRulesFieldList(int lcid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/RulesCreateRules", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/RulesCreateRulesResponse")]
	void RulesCreateRules(RulesDataSet ds);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/RulesDeleteRules", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/RulesDeleteRulesResponse")]
	void RulesDeleteRules(Guid[] ruleUIDs);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/RulesQueueProcessRule", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/RulesQueueProcessRuleResponse")]
	void RulesQueueProcessRule(Guid jobUID, Guid ruleUID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/RulesQueueProcessAllRules", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/RulesQueueProcessAllRulesResponse")]
	void RulesQueueProcessAllRules(Guid jobUID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/SecurityReadUserGrantedGlobalPermissions", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/SecurityReadUserGrantedGlobalPermissionsResponse")]
	DataSet SecurityReadUserGrantedGlobalPermissions();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/SecurityReadGroupSummariesAll", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/SecurityReadGroupSummariesAllResponse")]
	SecurityGroupsDataSet SecurityReadGroupSummariesAll();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/SecurityReadCategorySummariesAll", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/SecurityReadCategorySummariesAllResponse")]
	SecurityCategoriesDataSet SecurityReadCategorySummariesAll();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/SecurityReadGroupListUsingCategoryPermissionCheck", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/SecurityReadGroupListUsingCategoryPermissionCheckResponse")]
	SecurityGroupsDataSet SecurityReadGroupListUsingCategoryPermissionCheck(Guid[] projUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/SecurityReadTemplateGlobalPermissions", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/SecurityReadTemplateGlobalPermissionsResponse")]
	SecurityTemplatesDataSet SecurityReadTemplateGlobalPermissions(Guid templateUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/SecurityReadTemplateCategoryPermissions", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/SecurityReadTemplateCategoryPermissionsResponse")]
	SecurityTemplatesDataSet SecurityReadTemplateCategoryPermissions(Guid templateUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/SecurityReadTemplateSummariesAll", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/SecurityReadTemplateSummariesAllResponse")]
	SecurityTemplatesDataSet SecurityReadTemplateSummariesAll();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/SecuritySetPermissionMode", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/SecuritySetPermissionModeResponse")]
	void SecuritySetPermissionMode(Microsoft.Office.Project.Server.Library.Security.PermissionMode newMode);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusingReadStatusApprovalsForProjectForGridJson", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusingReadStatusApprovalsForProjectForGridJsonResponse")]
	string StatusingReadStatusApprovalsForProjectForGridJson(JsGridSerializerArguments gridSerializerArgs, string fromDate, string toDate);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusingReadStatusApprovalsForProjectForGridJson2", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusingReadStatusApprovalsForProjectForGridJson2Response")]
	string StatusingReadStatusApprovalsForProjectForGridJson2(JsGridSerializerArguments gridSerializerArgs, string fromDate, string toDate, int durationFormat, int workFormat, int filter);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusingUpdateApprovalCenterItems", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusingUpdateApprovalCenterItemsResponse")]
	void StatusingUpdateApprovalCenterItems(string approvals, bool accept, Guid nextApprover, string comment);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusingReadTaskContacts", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusingReadTaskContactsResponse")]
	StatusingTaskContactDataSet StatusingReadTaskContacts(Guid taskGuid, Guid assnGuid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusingReadStatusForStatusingViews", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusingReadStatusForStatusingViewsResponse")]
	StatusingDataSet StatusingReadStatusForStatusingViews(Guid assnid, DateTime mindate, DateTime maxdate);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusingReadTeamStatusForStatusingViews", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusingReadTeamStatusForStatusingViewsResponse")]
	StatusingDataSet StatusingReadTeamStatusForStatusingViews(DateTime mindate, DateTime maxdate);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusingReadWssLinksForTask", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusingReadWssLinksForTaskResponse")]
	StatusingTaskLinksDataSet StatusingReadWssLinksForTask(Guid projectUid, Guid taskUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusingReadTaskDataForAddTask", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusingReadTaskDataForAddTaskResponse")]
	DataSet StatusingReadTaskDataForAddTask(Guid projguid, Guid taskguid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusingReadLookupTableForProjectCustomField", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusingReadLookupTableForProjectCustomFieldResponse")]
	LookupTableDataSet StatusingReadLookupTableForProjectCustomField(Guid projGuid, Guid cfGuid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusingReadLookupTableForEnterpriseCustomField", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusingReadLookupTableForEnterpriseCustomFieldResponse")]
	LookupTableDataSet StatusingReadLookupTableForEnterpriseCustomField(Guid projGuid, Guid cfGuid, int lcid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusingSendGridUpdatesForNodeConsistency", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusingSendGridUpdatesForNodeConsistencyResponse")]
	string StatusingSendGridUpdatesForNodeConsistency(string unvalidatedChangesJson, string validatedChangesJson, string projectAssignmentsMap, bool compressGuids, string timephasedStart, string timephasedEnd, int durationType, int workType, int dateFormat, bool doSave);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusingSubmitStatusJson", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusingSubmitStatusJsonResponse")]
	string StatusingSubmitStatusJson(Guid[] updateGuids, string comment);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusingCheckSubmittedStatusApprovals", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusingCheckSubmittedStatusApprovalsResponse")]
	bool StatusingCheckSubmittedStatusApprovals(Guid projUid, out int submittedTransactions, out int processingTransactions);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusReportsCreateRequest", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusReportsCreateRequestResponse")]
	void StatusReportsCreateRequest(StatusReportsDataSet ds);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusReportsReadRequests", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusReportsReadRequestsResponse")]
	StatusReportsDataSet StatusReportsReadRequests(Guid[] srUid, SRConstants.ReadMode readMode, bool ReadInactive);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusReportsReadRequestSummaries", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusReportsReadRequestSummariesResponse")]
	StatusReportsDataSet StatusReportsReadRequestSummaries(SRConstants.ReadMode readMode);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusReportsUpdateRequest", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusReportsUpdateRequestResponse")]
	void StatusReportsUpdateRequest(StatusReportsDataSet dsNew);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusReportsCreateResponse", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusReportsCreateResponseResponse")]
	void StatusReportsCreateResponse(StatusReportsDataSet ds);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusReportsReadResponses", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusReportsReadResponsesResponse")]
	StatusReportsDataSet StatusReportsReadResponses(Guid[] srRespUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusReportsUpdateResponse", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusReportsUpdateResponseResponse")]
	void StatusReportsUpdateResponse(StatusReportsDataSet ds);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusReportsReadAvailablePeriods", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusReportsReadAvailablePeriodsResponse")]
	StatusReportsDataSet StatusReportsReadAvailablePeriods(Guid srUid, Guid resUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusReportsReadMergedResponses", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusReportsReadMergedResponsesResponse")]
	DataSet StatusReportsReadMergedResponses(string csvRespUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusReportsReadMatchingResponses", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusReportsReadMatchingResponsesResponse")]
	DataSet StatusReportsReadMatchingResponses(Guid srUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusReportsReadUnmatchedResponses", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusReportsReadUnmatchedResponsesResponse")]
	DataSet StatusReportsReadUnmatchedResponses(Guid srUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusReportsMatchResponses", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusReportsMatchResponsesResponse")]
	void StatusReportsMatchResponses(StatusReportsDataSet dsMatched);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusReportsReadArchivePageData", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusReportsReadArchivePageDataResponse")]
	StatusReportsDataSet StatusReportsReadArchivePageData();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusReportsReadDefaultSections", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusReportsReadDefaultSectionsResponse")]
	DataSet StatusReportsReadDefaultSections();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusReportsReadMiscResponses", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusReportsReadMiscResponsesResponse")]
	DataSet StatusReportsReadMiscResponses();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusReportsDeleteStatusReportsOlderThan", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/StatusReportsDeleteStatusReportsOlderThanResponse")]
	void StatusReportsDeleteStatusReportsOlderThan(DateTime olderThanDate);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/TimeSheetReadCurrentAssignments", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/TimeSheetReadCurrentAssignmentsResponse")]
	DataSet TimeSheetReadCurrentAssignments(Guid tsUID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/TimeSheetGetResourceTimesheetMgr", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/TimeSheetGetResourceTimesheetMgrResponse")]
	DataSet TimeSheetGetResourceTimesheetMgr(Guid resUID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ViewManagerReadView", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ViewManagerReadViewResponse")]
	PWAViewReportsDataSet ViewManagerReadView(Guid view_uid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ViewCheckDuplicateViewName", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ViewCheckDuplicateViewNameResponse")]
	bool ViewCheckDuplicateViewName(int viewType, string viewName);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ViewGetAllPortfolioFieldsAndTypesTyped", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ViewGetAllPortfolioFieldsAndTypesTypedResponse")]
	ViewFieldsDataSet ViewGetAllPortfolioFieldsAndTypesTyped();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminQueueDeleteArchivedProjects", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminQueueDeleteArchivedProjectsResponse")]
	void AdminQueueDeleteArchivedProjects(Guid[] projectUIDs, Guid[] archiveUIDs);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminReadCheckedOutCalendars", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminReadCheckedOutCalendarsResponse")]
	AdminCheckedOutCalendarsDataSet AdminReadCheckedOutCalendars();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminReadCheckedOutCustomFields", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminReadCheckedOutCustomFieldsResponse")]
	AdminCheckedOutCustomFieldsDataSet AdminReadCheckedOutCustomFields();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminReadCheckedOutLookupTables", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminReadCheckedOutLookupTablesResponse")]
	AdminCheckedOutLookupTablesDataSet AdminReadCheckedOutLookupTables();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminReadCheckedOutEnterpriseProjects", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminReadCheckedOutEnterpriseProjectsResponse")]
	AdminCheckedOutProjectsDataSet AdminReadCheckedOutEnterpriseProjects();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminReadCheckedOutEnterpriseResources", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminReadCheckedOutEnterpriseResourcesResponse")]
	AdminCheckedOutResourcesDataSet AdminReadCheckedOutEnterpriseResources();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminReadCheckedOutEnterpriseResourcePlans", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminReadCheckedOutEnterpriseResourcePlansResponse")]
	AdminCheckedOutResourcePlansDataSet AdminReadCheckedOutEnterpriseResourcePlans();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminReadFilteredProjects", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminReadFilteredProjectsResponse")]
	string AdminReadFilteredProjects(Guid[] previouslyEnteredItems, string filter);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminReadFilteredResources", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminReadFilteredResourcesResponse")]
	string AdminReadFilteredResources(Guid[] previouslyEnteredItems, string filter);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminReadFilteredUsersAndGroups", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminReadFilteredUsersAndGroupsResponse")]
	string AdminReadFilteredUsersAndGroups(Guid[] previouslyEnteredItems, string filter);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminReadFilteredUsers", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminReadFilteredUsersResponse")]
	string AdminReadFilteredUsers(Guid[] previouslyEnteredItems, string filter);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminDeleteFiscalYears", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminDeleteFiscalYearsResponse")]
	void AdminDeleteFiscalYears(int[] fiscalYears);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminGetGanttSettingsForGridTyped", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminGetGanttSettingsForGridTypedResponse")]
	GanttSettingsDataSet AdminGetGanttSettingsForGridTyped();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminReadGanttSchemes", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminReadGanttSchemesResponse")]
	GanttSchemesDataSet AdminReadGanttSchemes();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminRenameGanttScheme", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminRenameGanttSchemeResponse")]
	void AdminRenameGanttScheme(Guid GanttSchemeUID, string NewName);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminUpdateGanttSettings", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminUpdateGanttSettingsResponse")]
	int AdminUpdateGanttSettings(GanttSettingsDataSet dsDelta);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminGetGroupSettingsForGridTyped", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminGetGroupSettingsForGridTypedResponse")]
	GroupSettingsDataSet AdminGetGroupSettingsForGridTyped();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminReadGroupSchemes", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminReadGroupSchemesResponse")]
	GroupSchemesDataSet AdminReadGroupSchemes();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminRenameGroupScheme", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminRenameGroupSchemeResponse")]
	void AdminRenameGroupScheme(Guid GroupSchemeUID, string NewName);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminUpdateGroupSettings", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminUpdateGroupSettingsResponse")]
	int AdminUpdateGroupSettings(GroupSettingsDataSet dsDelta);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminGetAllProjectsAndWorkspaces", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminGetAllProjectsAndWorkspacesResponse")]
	DataSet AdminGetAllProjectsAndWorkspaces();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminGetAllProjectsAndWorkspacesExtended", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminGetAllProjectsAndWorkspacesExtendedResponse")]
	DataSet AdminGetAllProjectsAndWorkspacesExtended();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminReadWssInstalledLanguagesAndWebTempalates", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminReadWssInstalledLanguagesAndWebTempalatesResponse")]
	DataSet AdminReadWssInstalledLanguagesAndWebTempalates();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminSynchronizeMembershipForWssSites", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminSynchronizeMembershipForWssSitesResponse")]
	void AdminSynchronizeMembershipForWssSites(Guid[] projectUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminUpdateFiscalPeriods", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminUpdateFiscalPeriodsResponse")]
	void AdminUpdateFiscalPeriods(FiscalPeriodDataSet dsDelta);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminReadDBCleanableProjects", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminReadDBCleanableProjectsResponse")]
	DataSet AdminReadDBCleanableProjects(bool fFromWorking);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminGetDBCleanableResources", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminGetDBCleanableResourcesResponse")]
	ResourceDataSet AdminGetDBCleanableResources(string filter);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminReadServerConfigSettings", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminReadServerConfigSettingsResponse")]
	WebAdminDataSet AdminReadServerConfigSettings();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminUpdateServerConfigSettings", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminUpdateServerConfigSettingsResponse")]
	void AdminUpdateServerConfigSettings(WebAdminDataSet settings);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminReadConflictingProjects", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminReadConflictingProjectsResponse")]
	DataTable AdminReadConflictingProjects(string sCurrency);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminSetServerCurrency", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminSetServerCurrencyResponse")]
	void AdminSetServerCurrency(string sCurrency);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminReadActualsProtected", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminReadActualsProtectedResponse")]
	bool AdminReadActualsProtected();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminSetResourceEmailLanguage", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminSetResourceEmailLanguageResponse")]
	void AdminSetResourceEmailLanguage(int emailLcid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminGetResourceEmailLanguage", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminGetResourceEmailLanguageResponse")]
	int AdminGetResourceEmailLanguage();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminGetUserProperty", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminGetUserPropertyResponse")]
	object AdminGetUserProperty(string propname);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminSetUserProperty", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminSetUserPropertyResponse")]
	void AdminSetUserProperty(string propname, string propstring, object propdata);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminPersistUserWebpartProperties", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminPersistUserWebpartPropertiesResponse")]
	void AdminPersistUserWebpartProperties(string webpartId, string[] propnames, string[] propstrings, object[] propobjects);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminGetUserWebpartProperties", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminGetUserWebpartPropertiesResponse")]
	DataSet AdminGetUserWebpartProperties(string webpartId);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminReadSiteMapTyped", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminReadSiteMapTypedResponse")]
	SiteMapDataSet AdminReadSiteMapTyped();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminGetAllRemindersCount", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminGetAllRemindersCountResponse")]
	int[] AdminGetAllRemindersCount(bool getCountOfTasks, bool getCountOfResourceLateTimesheets, bool getCountOfLateTimesheets, bool getCountOfAdminTaskUpdatesToApprove, bool getCountOfAdminTimesheetsPendingApproval, bool getCountOfAdminTimeOffRequestsToApprove, bool getCountOfStatusReports, bool getCountOfIssues, bool getCountOfRisks, bool getCountOfProjectTimesheetLinesPendingApproval);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminSystemValidate", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminSystemValidateResponse")]
	bool AdminSystemValidate(string validationContext, ValidationStore store, ValidationItemType item);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminGetSpecifiedGanttSettingsForGridDS", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminGetSpecifiedGanttSettingsForGridDSResponse")]
	DataSet AdminGetSpecifiedGanttSettingsForGridDS(Guid GanttSchemeUID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminSpecificItemValidate", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/AdminSpecificItemValidateResponse")]
	bool AdminSpecificItemValidate(string validationContext, ValidationStore store, ValidationItemType item, Guid itemUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/CubeAdminGetASCubeSetting", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/CubeAdminGetASCubeSettingResponse")]
	DataSet CubeAdminGetASCubeSetting();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/CubeAdminGetCubeBuildStatus", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/CubeAdminGetCubeBuildStatusResponse")]
	DataSet CubeAdminGetCubeBuildStatus(Guid cubeGuid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/CubeAdminGetLastStatus", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/CubeAdminGetLastStatusResponse")]
	DataSet CubeAdminGetLastStatus(Guid cubeGuid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/CubeAdminGetTimeRange", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/CubeAdminGetTimeRangeResponse")]
	DataSet CubeAdminGetTimeRange(Guid cubeGuid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/UpdateOlapDatabaseAssocFields", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/UpdateOlapDatabaseAssocFieldsResponse")]
	void UpdateOlapDatabaseAssocFields(Guid olapDatabaseGuid, FieldsAssocSettingsDataSet fieldsAssocSettingsDataSet);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ReadOlapDatabaseAssocFields", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ReadOlapDatabaseAssocFieldsResponse")]
	FieldsAssocSettingsDataSet ReadOlapDatabaseAssocFields(Guid olapDatabaseGuid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/SetCubeFieldsSettingsFromListForGroupMeasure", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/SetCubeFieldsSettingsFromListForGroupMeasureResponse")]
	CubeSettingsDataSet SetCubeFieldsSettingsFromListForGroupMeasure(Guid olapDatabaseGuid, BuiltInFieldsGroup[] fieldsGrouping, CubeSettingsDataSet cubesettingsCurrent);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/SetCubeFieldsSettingsFromListForDimension", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/SetCubeFieldsSettingsFromListForDimensionResponse")]
	CubeSettingsDataSet SetCubeFieldsSettingsFromListForDimension(Guid olapDatabaseGuid, CubeSettingsDataSet cubeSettingsDataSet, Guid[] Dim_Project_PropUID_Add, Guid[] Dim_Project_PropUID_Del, Guid[] Dim_Resource_PropUID_Add, Guid[] Dim_Resource_PropUID_Del, Guid[] Dim_Task_PropUID_Add, Guid[] Dim_Task_PropUID_Del, Guid[] Dim_Assignment_PropUID_Add, Guid[] Dim_Assignment_PropUID_Del);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/SetCubeFieldsSettingsFromListForMeasure", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/SetCubeFieldsSettingsFromListForMeasureResponse")]
	CubeSettingsDataSet SetCubeFieldsSettingsFromListForMeasure(Guid olapDatabaseGuid, CubeSettingsDataSet cubeSettingsDataSet, Guid[] Measure_Project_PropUID_Add, Guid[] Measure_Project_PropUID_Del, Guid[] Measure_Resource_PropUID_Add, Guid[] Measure_Resource_PropUID_Del, Guid[] Measure_Task_PropUID_Add, Guid[] Measure_Task_PropUID_Del, Guid[] Measure_Assignment_PropUID_Add, Guid[] Measure_Assignment_PropUID_Del);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ObjectLinkProviderUpdateItemLinks", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ObjectLinkProviderUpdateItemLinksResponse")]
	void ObjectLinkProviderUpdateItemLinks(ObjectLinkProviderDataSet dsOlp, PWSLinkDataSet dsPws);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/OptimizerUpdateOptimizerSolutionProperties", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/OptimizerUpdateOptimizerSolutionPropertiesResponse")]
	bool OptimizerUpdateOptimizerSolutionProperties(Guid analysisUid, Guid solutionUid, string solutionName, bool isTemporary);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectReadProjectOnlyInfo", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectReadProjectOnlyInfoResponse")]
	ProjectDataSet ProjectReadProjectOnlyInfo(Guid projectUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectReadSyncProjectTeam", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectReadSyncProjectTeamResponse")]
	ProjectTeamDataSet ProjectReadSyncProjectTeam(Guid projectUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectCheckProjectExistsInWorkingStore", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectCheckProjectExistsInWorkingStoreResponse")]
	bool ProjectCheckProjectExistsInWorkingStore(Guid projectUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectGetProjectCurrency", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectGetProjectCurrencyResponse")]
	string ProjectGetProjectCurrency(Guid projectUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectReadProjectSet", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectReadProjectSetResponse")]
	ProjectDataSet ProjectReadProjectSet(DataStoreEnum dataStore);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectReadProjectsForAddTask", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectReadProjectsForAddTaskResponse")]
	DataSet ProjectReadProjectsForAddTask();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectReadTopLevelSummaryTasksForProject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectReadTopLevelSummaryTasksForProjectResponse")]
	DataSet ProjectReadTopLevelSummaryTasksForProject(Guid projectUid, DataStoreEnum dataStore);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectReadMyAvailableTasksByProject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectReadMyAvailableTasksByProjectResponse")]
	DataSet ProjectReadMyAvailableTasksByProject(Guid projectUid, Guid taskID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectGenerateGuids", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectGenerateGuidsResponse")]
	string ProjectGenerateGuids(uint count);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/RemoteTextConverterConvertGroup", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/RemoteTextConverterConvertGroupResponse")]
	string RemoteTextConverterConvertGroup(int[] conversionTypes, string[] newValues, bool[] newValuesLocalized, int[] formatTypes, string[] serializedTextConverterConfigurations);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/RemoteTextConverterConvert", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/RemoteTextConverterConvertResponse")]
	string RemoteTextConverterConvert(int conversionType, string newValue, bool newValueLocalized, int formatType, string serializedTextConverterConfiguration);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectCheckOutProjectWithResult", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectCheckOutProjectWithResultResponse")]
	bool ProjectCheckOutProjectWithResult(Guid projectUid, Guid sessionUid, string sessionDescription);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectUpdateTeam", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectUpdateTeamResponse")]
	string ProjectUpdateTeam(string updatesJson, Guid projUid, Guid sessionUid, bool checkInProject);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectSyncTeamWithResourcePlan", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectSyncTeamWithResourcePlanResponse")]
	string ProjectSyncTeamWithResourcePlan(Guid projUid, Guid sessionUid, bool checkInProject);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectGetProjectIsPublished", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectGetProjectIsPublishedResponse")]
	int ProjectGetProjectIsPublished(Guid projectUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectForceCheckInEnterpriseGlobalProject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectForceCheckInEnterpriseGlobalProjectResponse")]
	void ProjectForceCheckInEnterpriseGlobalProject();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectGetDataForPWSWebPart", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectGetDataForPWSWebPartResponse")]
	DataSet ProjectGetDataForPWSWebPart(PWSWebPartViewType viewType);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectPWSGetAllTasks", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectPWSGetAllTasksResponse")]
	DataSet ProjectPWSGetAllTasks(Guid projectUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectPWSGetMyTasks", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectPWSGetMyTasksResponse")]
	DataSet ProjectPWSGetMyTasks(Guid projectUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectPWSGetTaskDetails", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectPWSGetTaskDetailsResponse")]
	DataSet ProjectPWSGetTaskDetails(Guid projectUid, Guid taskUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectPWSReadTaskName", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectPWSReadTaskNameResponse")]
	string ProjectPWSReadTaskName(Guid projectUid, Guid taskUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectReadPublishableProjectList", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectReadPublishableProjectListResponse")]
	ProjectDataSet ProjectReadPublishableProjectList();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectReadPDPIntrinsicAndCustomFieldsForProject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectReadPDPIntrinsicAndCustomFieldsForProjectResponse")]
	ProjectCenterDataSet ProjectReadPDPIntrinsicAndCustomFieldsForProject(Guid projectUid, Guid[] propUids, Guid pdpUid, Guid webPartUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectQueueUpdatePDPProjectCF", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectQueueUpdatePDPProjectCFResponse")]
	void ProjectQueueUpdatePDPProjectCF(ProjectDataSet inDataSet, Guid pdpUid, Guid webPartUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectUpdateLastPDPSaved", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectUpdateLastPDPSavedResponse")]
	void ProjectUpdateLastPDPSaved(Guid projectUid, Guid pdpUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectReadLastPdpSavedAndCheckinStatus", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectReadLastPdpSavedAndCheckinStatusResponse")]
	DataSet ProjectReadLastPdpSavedAndCheckinStatus(Guid projectUid, bool includePDPStatus);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectReadProjectCount", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectReadProjectCountResponse")]
	int ProjectReadProjectCount();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectReadProjectsFiltered", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectReadProjectsFilteredResponse")]
	DataSet ProjectReadProjectsFiltered(string filter);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectGuidsToNames", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/ProjectGuidsToNamesResponse")]
	DataSet ProjectGuidsToNames(Guid[] resGuids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/QueueCreateProjectAndCheckOut2", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/QueueCreateProjectAndCheckOut2Response")]
	int QueueCreateProjectAndCheckOut2(Guid jobUid, Guid sessionUid, string sessionDescription, ProjectDataSet dataset, bool validateOnly, bool publishProject);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PWA/QueueSystemReadJobStatusUI", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PWA/QueueSystemReadJobStatusUIResponse")]
	QueueStatusDataSet QueueSystemReadJobStatusUI(QueueStatusRequestDataSet qsrDS, bool includeWaitTime, string defaultProjName, string defaultOwnerName, QueueConstants.SortColumn sortColumn, QueueConstants.SortOrder sortOrder);
}
