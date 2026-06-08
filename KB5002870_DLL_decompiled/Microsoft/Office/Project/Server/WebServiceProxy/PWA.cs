using System;
using System.Data;
using System.Security.Permissions;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;
using Microsoft.Office.Project.Server.Interfaces;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.Office.Project.Server.Utility.JsGrid;
using Microsoft.Office.Project.Server.Wcf.Implementation;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.Server.WebServiceProxy;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class PWA : WcfWorkflowProxyBase<IPWA>
{
	private IPlatformContext _context;

	private IPWA Impl => new PWAImpl(_context, FaultExceptionFactory.ConvertContextErrorsIntoFaultException);

	public void EngineAPIClearBaseline(string sessionIdToken, Guid projectGuid, int baselineNum, int changeNumber)
	{
		Impl.EngineAPIClearBaseline(sessionIdToken, projectGuid, baselineNum, changeNumber);
	}

	public bool ProjectIsPCSSessionValid(string sessionIdToken, Guid projectUid)
	{
		return Impl.ProjectIsPCSSessionValid(sessionIdToken, projectUid);
	}

	public string ProjectCheckMissingRequiredCustomFields(string sessionIdToken, Guid projectUid)
	{
		return Impl.ProjectCheckMissingRequiredCustomFields(sessionIdToken, projectUid);
	}

	public bool ProjectIsActiveMonitorProjectWorking()
	{
		return Impl.ProjectIsActiveMonitorProjectWorking();
	}

	public string StatusingGetMyWorkForGridJson(JsGridSerializerArguments gridSerializerArgs, string gridChangesJson, string projectAssignmentsMap, Guid viewUid, string timephasedStart, string timephasedEnd, string currentTime, int durationType, int workType, int dateFormat, bool clearPersistedProperties, int? rowFilterType)
	{
		return Impl.StatusingGetMyWorkForGridJson(gridSerializerArgs, gridChangesJson, projectAssignmentsMap, viewUid, timephasedStart, timephasedEnd, currentTime, durationType, workType, dateFormat, clearPersistedProperties, rowFilterType);
	}

	public string ResourceGetResourceCenterResourcesForGridJson(JsGridSerializerArguments gridSerializerArgs, Guid viewUid, int store, string webPartId, bool clearPersistedProperties)
	{
		return Impl.ResourceGetResourceCenterResourcesForGridJson(gridSerializerArgs, viewUid, store, webPartId, clearPersistedProperties);
	}

	public string EngagementGetProjectEngagementsForGridJson(JsGridSerializerArguments gridSerializerArgs, Guid viewUid, Guid projectUid, int scaleUnits, int dateRangeUnits, bool clearPersistedProperties)
	{
		return Impl.EngagementGetProjectEngagementsForGridJson(gridSerializerArgs, viewUid, projectUid, scaleUnits, dateRangeUnits, clearPersistedProperties);
	}

	public string EngagementGetResourceRequestsForGridJson(JsGridSerializerArguments gridSerializerArgs, Guid[] resourceUids, Guid viewUid, string dateRangeFrom, string dateRangeTo, int scaleUnits, int dateRangeUnits, bool timephased, int pageNumber, bool clearPersistedProperties, string gridChangesJson, string clientEngagementPropertiesDictJson)
	{
		return Impl.EngagementGetResourceRequestsForGridJson(gridSerializerArgs, resourceUids, viewUid, dateRangeFrom, dateRangeTo, scaleUnits, dateRangeUnits, timephased, pageNumber, clearPersistedProperties, gridChangesJson, clientEngagementPropertiesDictJson);
	}

	public string TimesheetCreatePreviewTimesheetForGridJsonFromViewUid(Guid tsUid, Guid periodUid, byte preloadType, JsGridSerializerArguments gridSerializerArgs, Guid viewUid, string viewOptionsJson, string changesJson, string tsName, string tsComments)
	{
		return Impl.TimesheetCreatePreviewTimesheetForGridJsonFromViewUid(tsUid, periodUid, preloadType, gridSerializerArgs, viewUid, viewOptionsJson, changesJson, tsName, tsComments);
	}

	public void EngagementDeleteResourceRequests(Guid[] engagementUids)
	{
		Impl.EngagementDeleteResourceRequests(engagementUids);
	}

	public bool IsEmailNotificationEnabled()
	{
		return Impl.IsEmailNotificationEnabled();
	}

	public bool IsResourceEngagementsFeatureEnabled()
	{
		return Impl.IsResourceEngagementsFeatureEnabled();
	}

	public void NotificationsSubscribeToResources(Guid[] resources)
	{
		Impl.NotificationsSubscribeToResources(resources);
	}

	public void NotificationsUnsubscribeFromSelectedResources(Guid[] resources)
	{
		Impl.NotificationsUnsubscribeFromSelectedResources(resources);
	}

	public void NotificationsUnsubscribeFromAllResources()
	{
		Impl.NotificationsUnsubscribeFromAllResources();
	}

	public DeletedAssignmentsDataSet ReadDeletedAssignments(DateTime deletedDate)
	{
		return Impl.ReadDeletedAssignments(deletedDate);
	}

	public string ProjectOpenProjectWithViewUid(Guid projectUid, Guid viewUid, Guid? pcsServerId, out OpenProjectState openProjectState)
	{
		return Impl.ProjectOpenProjectWithViewUid(projectUid, viewUid, pcsServerId, out openProjectState);
	}

	public AssnHistoryDataSet ReadAssignmentHistoryForResource(Guid itemid, AssnHistoryItemType itemtype, Guid resourceId)
	{
		return Impl.ReadAssignmentHistoryForResource(itemid, itemtype, resourceId);
	}

	public string ProjectGetProjectInfoForHeatmapCalloutJson(Guid projUid, double capacity, double totalEngagements, int workUnits)
	{
		return Impl.ProjectGetProjectInfoForHeatmapCalloutJson(projUid, capacity, totalEngagements, workUnits);
	}

	public bool TimesheetExists(Guid tsUid)
	{
		return Impl.TimesheetExists(tsUid);
	}

	public ProjectRelationsDataSet ProjectQueuePublish(Guid jobUid, Guid projectUid, bool fullPublish, string WssURL)
	{
		return Impl.ProjectQueuePublish(jobUid, projectUid, fullPublish, WssURL);
	}

	public ProjectRelationsDataSet ProjectQueuePublishSummary(Guid jobUid, Guid projectUid)
	{
		return Impl.ProjectQueuePublishSummary(jobUid, projectUid);
	}

	public void ProjectCheckOutProject(Guid projectUid, Guid sessionUid, string sessionDescription)
	{
		Impl.ProjectCheckOutProject(projectUid, sessionUid, sessionDescription);
	}

	public void ProjectQueueCheckInProject(Guid jobUid, Guid projectUid, bool force, Guid sessionUid, string sessionDescription)
	{
		Impl.ProjectQueueCheckInProject(jobUid, projectUid, force, sessionUid, sessionDescription);
	}

	public string ProjectGetProjectNameFromProjectUid(Guid projectUid, DataStoreEnum dataStore)
	{
		return Impl.ProjectGetProjectNameFromProjectUid(projectUid, dataStore);
	}

	public void ProjectQueueDeleteProjects(Guid jobUid, bool deleteWSS, Guid[] projectUids, bool deleteBoth)
	{
		Impl.ProjectQueueDeleteProjects(jobUid, deleteWSS, projectUids, deleteBoth);
	}

	public ImportResult[] QueueImportTaskLists(TaskListImportInfo[] taskListImportInfo)
	{
		return Impl.QueueImportTaskLists(taskListImportInfo);
	}

	public void QueueUpdatePDPProjectVisibilityMode(Guid jobUid, Guid projectUid, ProjectDataSet dataset)
	{
		Impl.QueueUpdatePDPProjectVisibilityMode(jobUid, projectUid, dataset);
	}

	public ProjectDataSet ProjectReadProjectList()
	{
		return Impl.ProjectReadProjectList();
	}

	public ProjectDataSet ProjectReadProjectSummaries(Microsoft.Office.Project.Server.Library.Project.ProjectType[] projectTypes, DataStoreEnum store)
	{
		return Impl.ProjectReadProjectSummaries(projectTypes, store);
	}

	public void ProjectUpdateServerTimelineData(Guid timelineType, string tlData)
	{
		Impl.ProjectUpdateServerTimelineData(timelineType, tlData);
	}

	public ProjectDataSet ProjectReadProjectEntities(Guid projectUid, int ProjectEntityType, DataStoreEnum dataStore)
	{
		return Impl.ProjectReadProjectEntities(projectUid, ProjectEntityType, dataStore);
	}

	public void ProjectQueueUpdateProject2(Guid jobUid, Guid sessionUid, ProjectDataSet dataset, bool validateOnly)
	{
		Impl.ProjectQueueUpdateProject2(jobUid, sessionUid, dataset, validateOnly);
	}

	public int ProjectQueueCreateProjectAndCheckOut2_WithoutRequiredCF(Guid jobUid, Guid sessionUid, string sessionDescription, ProjectDataSet dataset, bool validateOnly, bool publishProject)
	{
		return Impl.ProjectQueueCreateProjectAndCheckOut2_WithoutRequiredCF(jobUid, sessionUid, sessionDescription, dataset, validateOnly, publishProject);
	}

	public bool IsReportingRollupFeatureEnabled()
	{
		return Impl.IsReportingRollupFeatureEnabled();
	}

	public int GetReportingTimephasedMode()
	{
		return Impl.GetReportingTimephasedMode();
	}

	public void SetReportingTimephasedMode(int timephasedMode)
	{
		Impl.SetReportingTimephasedMode(timephasedMode);
	}

	public void ProjectGetProjectCenterProjects_SecuritySprocsWithLogging(Guid viewUid)
	{
		Impl.ProjectGetProjectCenterProjects_SecuritySprocsWithLogging(viewUid);
	}

	public string ProjectGetProjectInfoforTextConvertor(string projectUid)
	{
		return Impl.ProjectGetProjectInfoforTextConvertor(projectUid);
	}

	public void AdminDeleteUserPropertiesBasedOnPersistenceKey(string persistkey)
	{
		Impl.AdminDeleteUserPropertiesBasedOnPersistenceKey(persistkey);
	}

	public string StatusingReadTaskDataForAwiopJSON(Guid assnUid)
	{
		return Impl.StatusingReadTaskDataForAwiopJSON(assnUid);
	}

	public Guid[] AdminGetUsedWorkspacesIds()
	{
		return Impl.AdminGetUsedWorkspacesIds();
	}

	public string AdminReadProjectSiteLocation()
	{
		return Impl.AdminReadProjectSiteLocation();
	}

	public string WorkflowReadProjectSiteLocation(Guid eptUid)
	{
		return Impl.WorkflowReadProjectSiteLocation(eptUid);
	}

	public ProjectSiteCollectionDefaultSettings WorkflowReadProjectSiteCollectionDefaultSettings(Guid eptUid)
	{
		return Impl.WorkflowReadProjectSiteCollectionDefaultSettings(eptUid);
	}

	public ActiveDirectoryGroup[] AdminResolveActiveDirectoryGroups(string[] encodedClaims, Guid[] adGroupGuids)
	{
		return Impl.AdminResolveActiveDirectoryGroups(encodedClaims, adGroupGuids);
	}

	public string LookupTableReadLookupTableByUidJSON(Guid ltUid, int language, string currency, DateFormatType? format, Guid? projUid, int? requestId, string query)
	{
		return Impl.LookupTableReadLookupTableByUidJSON(ltUid, language, currency, format, projUid, requestId, query);
	}

	public ProjectDataSet ProjectReadProjectsForTimeline(Guid[] projectsUid)
	{
		return Impl.ProjectReadProjectsForTimeline(projectsUid);
	}

	public bool WorkflowIsWorkflow4Instance(Guid instanceUid)
	{
		return Impl.WorkflowIsWorkflow4Instance(instanceUid);
	}

	public CreateProjectFromListItemResultInfo CreateProjectFromListItem(Guid webId, Guid listId, int itemId, Guid eptId)
	{
		return Impl.CreateProjectFromListItem(webId, listId, itemId, eptId);
	}

	public void UpdateIdeaListItemStatus(Guid projectId, string status)
	{
		Impl.UpdateIdeaListItemStatus(projectId, status);
	}

	public int CompareProjectProperty(Guid projectId, string propertyName, Guid mdPropUid, object propertyValue)
	{
		return Impl.CompareProjectProperty(projectId, propertyName, mdPropUid, propertyValue);
	}

	public bool ProjectPropertyContains(Guid projectId, string propertyName, Guid mdPropUid, object propertyValue)
	{
		return Impl.ProjectPropertyContains(projectId, propertyName, mdPropUid, propertyValue);
	}

	public object ReadProjectProperty(Guid projectId, string propertyName, Guid mdPropUid)
	{
		return Impl.ReadProjectProperty(projectId, propertyName, mdPropUid);
	}

	public void UpdateProjectProperty(Guid projectId, string propertyName, Guid mdPropUid, object propertyValue, Guid jobUid)
	{
		Impl.UpdateProjectProperty(projectId, propertyName, mdPropUid, propertyValue, jobUid);
	}

	public void UpdateProjectStageStatus(Guid projectId, Guid stageId, string statusInformation, int stageStatusValue, bool append)
	{
		Impl.UpdateProjectStageStatus(projectId, stageId, statusInformation, stageStatusValue, append);
	}

	public string[] ReadProjectSecurityGroupMembers(Guid projectId, Guid securityGroupUid, bool filterByDepartment)
	{
		return Impl.ReadProjectSecurityGroupMembers(projectId, securityGroupUid, filterByDepartment);
	}

	public void EnterProjectStage(Guid projectId, Guid stageId)
	{
		Impl.EnterProjectStage(projectId, stageId);
	}

	public int ReadyToLeaveProjectStage(Guid projectId)
	{
		return Impl.ReadyToLeaveProjectStage(projectId);
	}

	public void LeaveProjectStage(Guid projectId, bool bUseWorkflowCompleted)
	{
		Impl.LeaveProjectStage(projectId, bUseWorkflowCompleted);
	}

	public TaskDetailsData StatusingReadTaskDataForTaskDetails(Guid taskUid, Guid assnUid)
	{
		return Impl.StatusingReadTaskDataForTaskDetails(taskUid, assnUid);
	}

	public string[] ProjectMakeProjectNamesUnique(string[] projectNames)
	{
		return Impl.ProjectMakeProjectNamesUnique(projectNames);
	}

	public ReadStatusIncrementalResult ReadStatusForResourceIncremental(ReadStatusIncrementalQuery incrementalQuery)
	{
		return Impl.ReadStatusForResourceIncremental(incrementalQuery);
	}

	public void AdminSetSiteMap(SiteMapDataSet newSiteMap)
	{
		Impl.AdminSetSiteMap(newSiteMap);
	}

	public DataSet AdminGetUserSyncConfigurations()
	{
		return Impl.AdminGetUserSyncConfigurations();
	}

	public string RemoteTextConverterValidateAndNormalizeFilter(string filterRow, long utcOffsetTicks)
	{
		return Impl.RemoteTextConverterValidateAndNormalizeFilter(filterRow, utcOffsetTicks);
	}

	public DatabaseQuotaAndUsage AdminReadDatabaseQuotaAndUsage()
	{
		return Impl.AdminReadDatabaseQuotaAndUsage();
	}

	public string ProjectGetTaskItemLink(Guid projectUid, Guid taskUid)
	{
		return Impl.ProjectGetTaskItemLink(projectUid, taskUid);
	}

	public void SecurityLinkResourceWithUser(Guid resUid, string account)
	{
		Impl.SecurityLinkResourceWithUser(resUid, account);
	}

	public Guid[] SecurityEnsureUsersAreAssignableResources(string[] accounts, Microsoft.Office.Project.Server.Library.Resource.Type workResType)
	{
		return Impl.SecurityEnsureUsersAreAssignableResources(accounts, workResType);
	}

	public void SecurityInvokeSharePointPermissionModeSync(SharePointPermissionModeSyncType syncType)
	{
		Impl.SecurityInvokeSharePointPermissionModeSync(syncType);
	}

	public string WorkflowReadAvailableEnterpriseProjectTypesJsonString()
	{
		return Impl.WorkflowReadAvailableEnterpriseProjectTypesJsonString();
	}

	public void StatusingCreateNewAssignmentWithWorkForResource(Guid resGuid, string sName, Guid projGuid, Guid taskGuid, Guid assnGuid, Guid sumTaskGuid, DateTime dtStart, DateTime dtFinish, double actWork, bool fMilestone, bool fAddToTimesheet, bool fSubmit, string sComment)
	{
		Impl.StatusingCreateNewAssignmentWithWorkForResource(resGuid, sName, projGuid, taskGuid, assnGuid, sumTaskGuid, dtStart, dtFinish, actWork, fMilestone, fAddToTimesheet, fSubmit, sComment);
	}

	public DataSet StatusingReadStatusForAssignments(Guid[] assignmentUids)
	{
		return Impl.StatusingReadStatusForAssignments(assignmentUids);
	}

	public void AdminEnqueueActiveMonitorCheckJob(Guid jobUid)
	{
		Impl.AdminEnqueueActiveMonitorCheckJob(jobUid);
	}

	public string ProjectGetProjectInfoForCalloutJson(Guid projUid)
	{
		return Impl.ProjectGetProjectInfoForCalloutJson(projUid);
	}

	public string GetLastCreatedProjectNameOwnedByCurrentUser()
	{
		return Impl.GetLastCreatedProjectNameOwnedByCurrentUser();
	}

	public CustomFieldDataSet ReadCustomFieldsForPDP(Guid projectUid)
	{
		return Impl.ReadCustomFieldsForPDP(projectUid);
	}

	public bool ProjectHasMppInDocLib(Guid projectUid)
	{
		return Impl.ProjectHasMppInDocLib(projectUid);
	}

	public ProjectDataSet ReadWorkingProjectEntitiesForPDP(Guid projectUid)
	{
		return Impl.ReadWorkingProjectEntitiesForPDP(projectUid);
	}

	public void UpdatePDPInfo(Guid pdpUid, string pdpUrl, string pdpDisplayName)
	{
		Impl.UpdatePDPInfo(pdpUid, pdpUrl, pdpDisplayName);
	}

	public string EngagementRejectResourceRequests(Guid[] engagementUids, string lastChangeNumber, int scaleUnits, string dateRangeFrom, string dateRangeTo, int dateRangeUnits, bool timephased, string comment)
	{
		return Impl.EngagementRejectResourceRequests(engagementUids, lastChangeNumber, scaleUnits, dateRangeFrom, dateRangeTo, dateRangeUnits, timephased, comment);
	}

	public string CapacityPlanningDataGetCapacityPlanningForGridJson(Guid[] resUIDs, int selectedViewType, string startDate, string endDate, int timeScale, int workUnit, bool includeProposedBookings)
	{
		return Impl.CapacityPlanningDataGetCapacityPlanningForGridJson(resUIDs, selectedViewType, startDate, endDate, timeScale, workUnit, includeProposedBookings);
	}

	public string CapacityPlanningGetCapacityPlanningJsGridGroupNodeValueList(Guid[] resUIDs, int selectedViewType, string startDate, string endDate, int timeScale, int workUnit, bool includeProposedBookings)
	{
		return Impl.CapacityPlanningGetCapacityPlanningJsGridGroupNodeValueList(resUIDs, selectedViewType, startDate, endDate, timeScale, workUnit, includeProposedBookings);
	}

	public string EngagementReadCommentsForEngagementsJson(Guid[] engagementUids)
	{
		return Impl.EngagementReadCommentsForEngagementsJson(engagementUids);
	}

	public string EngagementGetProjectTeamJson(Guid projectUid)
	{
		return Impl.EngagementGetProjectTeamJson(projectUid);
	}

	public string EngagementGetResourcesAndProjectsCurrentUserCanManageFromResourceList(Guid[] resourceUids)
	{
		return Impl.EngagementGetResourcesAndProjectsCurrentUserCanManageFromResourceList(resourceUids);
	}

	public Guid EngagementCreateApprovedEngagement(string engagementDataJson)
	{
		return Impl.EngagementCreateApprovedEngagement(engagementDataJson);
	}

	public string CapacityPlanningDataGetCapacityPlanningHighChartsSeriesJson(Guid[] resUIDs, int selectedViewType, string startDate, string endDate, int timeScale, int workUnit, bool includeProposedBookings, bool rightToLeftLanguage)
	{
		return Impl.CapacityPlanningDataGetCapacityPlanningHighChartsSeriesJson(resUIDs, selectedViewType, startDate, endDate, timeScale, workUnit, includeProposedBookings, rightToLeftLanguage);
	}

	public ViewFieldList ViewGetAllPortfolioFieldsAndTypesTyped2()
	{
		return Impl.ViewGetAllPortfolioFieldsAndTypesTyped2();
	}

	public ViewFieldList ViewGetAllProjectFieldsAndTypesTyped2(Guid table_uid)
	{
		return Impl.ViewGetAllProjectFieldsAndTypesTyped2(table_uid);
	}

	public ViewFieldList ViewGetAllResRegFieldsAndTypesTyped2()
	{
		return Impl.ViewGetAllResRegFieldsAndTypesTyped2();
	}

	public ViewFieldList ViewGetResourceAssignmentFieldsAndTypesTyped2()
	{
		return Impl.ViewGetResourceAssignmentFieldsAndTypesTyped2();
	}

	public string EngagementSendResourceRequestsUpdate(string unvalidatedChangesJson, string validatedChangesJson, string clientEngagementPropertiesDictJson, int scaleUnits, string dateRangeFrom, string dateRangeTo, int dateRangeUnits, bool timephased, bool doAccept, string comment)
	{
		return Impl.EngagementSendResourceRequestsUpdate(unvalidatedChangesJson, validatedChangesJson, clientEngagementPropertiesDictJson, scaleUnits, dateRangeFrom, dateRangeTo, dateRangeUnits, timephased, doAccept, comment);
	}

	public string TimeSheetGetTimesheetForGridJsonFromViewUid(JsGridSerializerArguments gridSerializerArgs, Guid tsUid, Guid viewUid, string changesJson, string viewOptionsJson)
	{
		return Impl.TimeSheetGetTimesheetForGridJsonFromViewUid(gridSerializerArgs, tsUid, viewUid, changesJson, viewOptionsJson);
	}

	public string ProjectGetProjectCenterProjectsForGridJson(JsGridSerializerArguments gridSerializerArgs, Guid viewUid, int store, bool showInsertedProjects, bool clearPersistedProperties)
	{
		return Impl.ProjectGetProjectCenterProjectsForGridJson(gridSerializerArgs, viewUid, store, showInsertedProjects, clearPersistedProperties);
	}

	public void ProjectRecordClientPerformanceMetrics(string userAgent, string hostName, string pathName, long navigationStart, long unloadEventStart, long unloadEventEnd, long redirectStart, long redirectEnd, long fetchStart, long domainLookupStart, long domainLookupEnd, long connectStart, long connectEnd, long requestStart, long responseStart, long responseEnd, long domLoading, long domInteractive, long domContentLoadedEventStart, long domContentLoadedEventEnd, long domComplete, long loadEventStart, long loadEventEnd, int redirectCount, int navigationType, int scriptResourceCount, long scriptResourceDownloadStart, long scriptResourceDownloadEnd, int themeResourceCount, long themeResourceDownloadStart, long themeResourceDownloadEnd, int imageResourceCount, long imageResourceDownloadStart, long imageResourceDownloadEnd, int estimatedNetworkLatency)
	{
		Impl.ProjectRecordClientPerformanceMetrics(userAgent, hostName, pathName, navigationStart, unloadEventStart, unloadEventEnd, redirectStart, redirectEnd, fetchStart, domainLookupStart, domainLookupEnd, connectStart, connectEnd, requestStart, responseStart, responseEnd, domLoading, domInteractive, domContentLoadedEventStart, domContentLoadedEventEnd, domComplete, loadEventStart, loadEventEnd, redirectCount, navigationType, scriptResourceCount, scriptResourceDownloadStart, scriptResourceDownloadEnd, themeResourceCount, themeResourceDownloadStart, themeResourceDownloadEnd, imageResourceCount, imageResourceDownloadStart, imageResourceDownloadEnd, estimatedNetworkLatency);
	}

	public void ProjectForceCloseProjectActiveSession(Guid projectUid)
	{
		Impl.ProjectForceCloseProjectActiveSession(projectUid);
	}

	public string ProjectGetProjectDetailsForGridJson(string sessionIdToken, JsGridSerializerArguments gridSerializerArgs, Guid projUid, Guid[] subProjUids, int storeId, string changesJson, bool firstTaskViewLoad, bool showProjectSummaryTask, Guid viewUid, bool? expandSubprojects, bool clearPersistedProperties)
	{
		return Impl.ProjectGetProjectDetailsForGridJson(sessionIdToken, gridSerializerArgs, projUid, subProjUids, storeId, changesJson, firstTaskViewLoad, showProjectSummaryTask, viewUid, expandSubprojects, clearPersistedProperties);
	}

	public string StatusingReadStatusApprovalPreviewForGridJson(JsGridSerializerArguments gridSerializerArgs, Guid viewUid, string acceptedAssignmentUidsText, bool includeSummaryTasks)
	{
		return Impl.StatusingReadStatusApprovalPreviewForGridJson(gridSerializerArgs, viewUid, acceptedAssignmentUidsText, includeSummaryTasks);
	}

	public string ProjectOpenProject(Guid projectUid, Guid? pcsServerId, out OpenProjectState openProjectState)
	{
		return Impl.ProjectOpenProject(projectUid, pcsServerId, out openProjectState);
	}

	public string ProjectGetBaselineDataFromPcsWorker(string sessionIdToken, bool showTimeWithDates)
	{
		return Impl.ProjectGetBaselineDataFromPcsWorker(sessionIdToken, showTimeWithDates);
	}

	public string ProjectGetProjectActiveSession(Guid projectUid)
	{
		return Impl.ProjectGetProjectActiveSession(projectUid);
	}

	public void ProjectCloseProject(string sessionIdToken, Guid projectUid)
	{
		Impl.ProjectCloseProject(sessionIdToken, projectUid);
	}

	public string ProjectModifyProject(string sessionIdToken, Guid projectUid, string changesJson, string keyTableTypeMapJson, string updatedAssnInfoMapJson, bool compressGuids, string serializedTextConverterConfiguration)
	{
		return Impl.ProjectModifyProject(sessionIdToken, projectUid, changesJson, keyTableTypeMapJson, updatedAssnInfoMapJson, compressGuids, serializedTextConverterConfiguration);
	}

	public void ProjectSaveProject(string sessionIdToken, Guid projectUid, Guid jobGuid, Guid sessionUid)
	{
		Impl.ProjectSaveProject(sessionIdToken, projectUid, jobGuid, sessionUid);
	}

	public void ProjectUndo(string sessionIdToken, Guid projectUid, int changeNumber)
	{
		Impl.ProjectUndo(sessionIdToken, projectUid, changeNumber);
	}

	public void ProjectRedo(string sessionIdToken, Guid projectUid, int changeNumber)
	{
		Impl.ProjectRedo(sessionIdToken, projectUid, changeNumber);
	}

	public string EngineAPIOpenProject(string sessionIdToken, Guid projectGuid, bool inVisibilitySyncMode)
	{
		return Impl.EngineAPIOpenProject(sessionIdToken, projectGuid, inVisibilitySyncMode);
	}

	public void EngineAPISaveProject(string sessionIdToken, Guid projectGuid, Guid jobGuid, Guid sessionGuid)
	{
		Impl.EngineAPISaveProject(sessionIdToken, projectGuid, jobGuid, sessionGuid);
	}

	public void EngineAPICloseProject(string sessionIdToken, Guid projectGuid)
	{
		Impl.EngineAPICloseProject(sessionIdToken, projectGuid);
	}

	public void EngineAPICreateTask(string sessionIdToken, Guid projectGuid, Guid newTaskGuid, Guid taskAfterGuid, int outlineLevel, int changeNumber)
	{
		Impl.EngineAPICreateTask(sessionIdToken, projectGuid, newTaskGuid, taskAfterGuid, outlineLevel, changeNumber);
	}

	public void EngineAPICreateAssignment(string sessionIdToken, Guid projectGuid, Guid assignmentGuid, Guid taskGuid, Guid resourceGuid, int changeNumber)
	{
		Impl.EngineAPICreateAssignment(sessionIdToken, projectGuid, assignmentGuid, taskGuid, resourceGuid, changeNumber);
	}

	public void EngineAPICreateResource(string sessionIdToken, Guid projectGuid, Guid resourceGuid, int changeNumber)
	{
		Impl.EngineAPICreateResource(sessionIdToken, projectGuid, resourceGuid, changeNumber);
	}

	public void EngineAPICreateLink(string sessionIdToken, Guid projectGuid, Guid linkGuid, Guid predecessorTaskGuid, Guid successorTaskGuid, int changeNumber)
	{
		Impl.EngineAPICreateLink(sessionIdToken, projectGuid, linkGuid, predecessorTaskGuid, successorTaskGuid, changeNumber);
	}

	public void EngineAPIDeleteData(string sessionIdToken, Guid projectGuid, EntityType entityType, Guid entityGuid, int changeNumber)
	{
		Impl.EngineAPIDeleteData(sessionIdToken, projectGuid, entityType, entityGuid, changeNumber);
	}

	public void EngineAPIUndo(string sessionIdToken, Guid projectGuid, int changeNumber)
	{
		Impl.EngineAPIUndo(sessionIdToken, projectGuid, changeNumber);
	}

	public void EngineAPIRedo(string sessionIdToken, Guid projectGuid, int changeNumber)
	{
		Impl.EngineAPIRedo(sessionIdToken, projectGuid, changeNumber);
	}

	public void EngineAPIIndentTask(string sessionIdToken, Guid projectGuid, Guid taskGuid, int changeNumber)
	{
		Impl.EngineAPIIndentTask(sessionIdToken, projectGuid, taskGuid, changeNumber);
	}

	public void EngineAPIOutdentTask(string sessionIdToken, Guid projectGuid, Guid taskGuid, int changeNumber)
	{
		Impl.EngineAPIOutdentTask(sessionIdToken, projectGuid, taskGuid, changeNumber);
	}

	public void EngineAPIUpdateData(string sessionIdToken, Guid projectGuid, EntityType entityType, Guid entityGuid, string propertyId, int winProjPid, object workerData, int changeNumber)
	{
		Impl.EngineAPIUpdateData(sessionIdToken, projectGuid, entityType, entityGuid, propertyId, winProjPid, workerData, changeNumber);
	}

	public object EngineAPIReadData(string sessionIdToken, Guid projectGuid, EntityType entityType, Guid entityGuid, string propertyId, int winProjPid)
	{
		return Impl.EngineAPIReadData(sessionIdToken, projectGuid, entityType, entityGuid, propertyId, winProjPid);
	}

	public string ProjectSetOrClearBaseline(string sessionIdToken, Guid projectUid, string serializedTextConverterConfiguration, int changeNumber, int baselineNum, bool clear)
	{
		return Impl.ProjectSetOrClearBaseline(sessionIdToken, projectUid, serializedTextConverterConfiguration, changeNumber, baselineNum, clear);
	}

	public void EngineAPISetBaseline(string sessionIdToken, Guid projectGuid, int baselineNum, int changeNumber)
	{
		Impl.EngineAPISetBaseline(sessionIdToken, projectGuid, baselineNum, changeNumber);
	}

	public ViewFieldsDataSet ViewGetAllProjectFieldsAndTypesTyped(Guid table_uid)
	{
		return Impl.ViewGetAllProjectFieldsAndTypesTyped(table_uid);
	}

	public ViewFieldsDataSet ViewGetAllResRegFieldsAndTypesTyped()
	{
		return Impl.ViewGetAllResRegFieldsAndTypesTyped();
	}

	public DataSet ViewGetViewReportsByType(ViewConstants.ViewType viewType, Guid tsUID)
	{
		return Impl.ViewGetViewReportsByType(viewType, tsUID);
	}

	public Guid WinProjGetEGlobalProjectGuid()
	{
		return Impl.WinProjGetEGlobalProjectGuid();
	}

	public string PlannerQueueCreateBaselineOrTemporarySolution(Guid analysisUid, Guid optimizerSolutionUid, Guid oldSolutionUid, string[] solutionOptions, string solutionGridChangesJson, string[] costPerRoleValues)
	{
		return Impl.PlannerQueueCreateBaselineOrTemporarySolution(analysisUid, optimizerSolutionUid, oldSolutionUid, solutionOptions, solutionGridChangesJson, costPerRoleValues);
	}

	public string OptimizerGetPlannerSolutionReportJSON(int reportType, Guid analysisUid, Guid solutionUid, string[] sortColNames, bool[] sortColOrders, Guid[] projUids, Guid[] roleUids, string fromDate, string toDate)
	{
		return Impl.OptimizerGetPlannerSolutionReportJSON(reportType, analysisUid, solutionUid, sortColNames, sortColOrders, projUids, roleUids, fromDate, toDate);
	}

	public string OptimizerGetPlannerRequestAvailabilityReportJSON(Guid analysisUid, Guid solutionUid, Guid[] projUids, Guid[] roleUids, string fromDate, string toDate, Guid viewUid, string[] sortColNames, bool[] sortColOrders, int sortGridType, long utcOffsetTicks)
	{
		return Impl.OptimizerGetPlannerRequestAvailabilityReportJSON(analysisUid, solutionUid, projUids, roleUids, fromDate, toDate, viewUid, sortColNames, sortColOrders, sortGridType, utcOffsetTicks);
	}

	public void PlannerUpdateSolutionProperties(Guid solutionUid, string solutionName, bool temporary)
	{
		Impl.PlannerUpdateSolutionProperties(solutionUid, solutionName, temporary);
	}

	public Guid PlannerGetTemporarySolutionUid(Guid optimizerSolutionUid)
	{
		return Impl.PlannerGetTemporarySolutionUid(optimizerSolutionUid);
	}

	public OptimizerSolutionDataSet OptimizerReadOptimizerSolutions(Guid analysisUid, Guid[] solutionUids)
	{
		return Impl.OptimizerReadOptimizerSolutions(analysisUid, solutionUids);
	}

	public Guid OptimizerGetTemporaryOptimizerSolutionUid(Guid analysisUid)
	{
		return Impl.OptimizerGetTemporaryOptimizerSolutionUid(analysisUid);
	}

	public PlannerSolutionDataSet PlannerReadSolutions(Guid optimizerSolutionUid, Guid[] solutionUids)
	{
		return Impl.PlannerReadSolutions(optimizerSolutionUid, solutionUids);
	}

	public OptimizerMetricValue[] OptimizerReadMetricsValuesForOptimizerSolutions(Guid analysisUid, Guid[] solutionUIDs)
	{
		return Impl.OptimizerReadMetricsValuesForOptimizerSolutions(analysisUid, solutionUIDs);
	}

	public OptimizerMetricValue[] OptimizerReadMetricsValuesForPlannerSolutions(Guid analysisUid, Guid[] solutionUIDs)
	{
		return Impl.OptimizerReadMetricsValuesForPlannerSolutions(analysisUid, solutionUIDs);
	}

	public PDPItem[] WorkflowReadPDPsForProject(Guid proj_uid)
	{
		return Impl.WorkflowReadPDPsForProject(proj_uid);
	}

	public DataTable ProjectReadIssueAndRiskDataFromReportingStore(PWSListTemplateType templateType)
	{
		return Impl.ProjectReadIssueAndRiskDataFromReportingStore(templateType);
	}

	public void ProjectQueueSynchronizeSPList(Guid jobUid, Guid projectUid, PWSListTemplateType templateType)
	{
		Impl.ProjectQueueSynchronizeSPList(jobUid, projectUid, templateType);
	}

	public string OptimizerQueueCreateOptimizerSolutionJSON(Guid analysisUid, Guid oldSolutionUid, string solutionName, Guid[] constraintUids, string[] constraintLimits, OptimizerSolutionUpdate[] solutionUpdates, bool useDependencies, bool reloadConstraints, bool isTemporary, bool isBaseline)
	{
		return Impl.OptimizerQueueCreateOptimizerSolutionJSON(analysisUid, oldSolutionUid, solutionName, constraintUids, constraintLimits, solutionUpdates, useDependencies, reloadConstraints, isTemporary, isBaseline);
	}

	public string OptimizerGetOptimizerSolutionDashboardJSON(Guid solutionUid, Guid[] constraintUids, bool refreshConstraints, string[] sortColNames, bool[] sortColOrders, Guid[] compareToProjUids, int[] compareToProjStatuses, Guid viewUid, long utcOffsetTicks)
	{
		return Impl.OptimizerGetOptimizerSolutionDashboardJSON(solutionUid, constraintUids, refreshConstraints, sortColNames, sortColOrders, compareToProjUids, compareToProjStatuses, viewUid, utcOffsetTicks);
	}

	public string OptimizerGetPlannerSolutionDashboardJSON(Guid solutionUid, Guid viewUid, string[] sortColNames, bool[] sortColOrders, string compareToProjectStatusesJson, string unchangedStartDatesJson, long utcOffsetTicks)
	{
		return Impl.OptimizerGetPlannerSolutionDashboardJSON(solutionUid, viewUid, sortColNames, sortColOrders, compareToProjectStatusesJson, unchangedStartDatesJson, utcOffsetTicks);
	}

	public ProjectImpactDataSet ProjectReadProjectImpactsForPWA(Guid projectUid, Guid pdpUid, Guid webPartUid)
	{
		return Impl.ProjectReadProjectImpactsForPWA(projectUid, pdpUid, webPartUid);
	}

	public void ProjectQueueUpdateProjectImpactsForPWA(Guid jobUid, Guid sessionUid, ProjectImpactDataSet projectImpactDataSet, Guid pdpUid, Guid webPartUid)
	{
		Impl.ProjectQueueUpdateProjectImpactsForPWA(jobUid, sessionUid, projectImpactDataSet, pdpUid, webPartUid);
	}

	public bool OptimizerUpdateOptimizerAnalysisMetrics(Guid analysisUid, Guid[] metricUIDs, int metricType, int metricUsage)
	{
		return Impl.OptimizerUpdateOptimizerAnalysisMetrics(analysisUid, metricUIDs, metricType, metricUsage);
	}

	public string OptimizerGetOptimizerSolutionTotalsMetricJSON(Guid analysisUid, Guid solutionUid, bool forOptimizer)
	{
		return Impl.OptimizerGetOptimizerSolutionTotalsMetricJSON(analysisUid, solutionUid, forOptimizer);
	}

	public DataTable OptimizerReadOptimizerAnalysisMetrics(Guid analysisUid, int metricType, int metricUsage)
	{
		return Impl.OptimizerReadOptimizerAnalysisMetrics(analysisUid, metricType, metricUsage);
	}

	public DataSet ProjectValidateRequiredProjectSummaryData(Guid projectUid, int validationLevel)
	{
		return Impl.ProjectValidateRequiredProjectSummaryData(projectUid, validationLevel);
	}

	public void WorkflowUpdateWorkflowStatus(WorkflowDataSet workflowDS)
	{
		Impl.WorkflowUpdateWorkflowStatus(workflowDS);
	}

	public void WorkflowRegisterForEvent(Guid instanceUid, string eventName, Guid correlationId, Guid subscriptionUid)
	{
		Impl.WorkflowRegisterForEvent(instanceUid, eventName, correlationId, subscriptionUid);
	}

	public void WorkflowUnregisterForEvent(Guid subscriptionUid)
	{
		Impl.WorkflowUnregisterForEvent(subscriptionUid);
	}

	public int WorkflowGetEventSubscriptionCount(Guid instanceUid, string eventName, Guid correlationId)
	{
		return Impl.WorkflowGetEventSubscriptionCount(instanceUid, eventName, correlationId);
	}

	public string WorkflowReadCurrentWorkflowStage(Guid projectUid)
	{
		return Impl.WorkflowReadCurrentWorkflowStage(projectUid);
	}

	public void UserDelegationActivateDelegation(Guid delegationUid)
	{
		Impl.UserDelegationActivateDelegation(delegationUid);
	}

	public void UserDelegationDeactivateDelegation(Guid resUid)
	{
		Impl.UserDelegationDeactivateDelegation(resUid);
	}

	public ResourceDataSet UserDelegationReadDelegableResources()
	{
		return Impl.UserDelegationReadDelegableResources();
	}

	public void UserDelegationDeleteDelegationsBefore(DateTime endDate)
	{
		Impl.UserDelegationDeleteDelegationsBefore(endDate);
	}

	public ResourceDataSet UserDelegationReadManageableResources()
	{
		return Impl.UserDelegationReadManageableResources();
	}

	public string OptimizerGetOptimizerAnalysisSelectedProjectsJSON(Guid[] projectUids, Guid viewUid, string[] sortColumnNames, bool[] sortColumnOrders, long utcOffsetTicks)
	{
		return Impl.OptimizerGetOptimizerAnalysisSelectedProjectsJSON(projectUids, viewUid, sortColumnNames, sortColumnOrders, utcOffsetTicks);
	}

	public PlannerSolutionDataSet OptimizerReadPlannerEfficientFrontier(Guid analysisUid, Guid selectedSolutionUid)
	{
		return Impl.OptimizerReadPlannerEfficientFrontier(analysisUid, selectedSolutionUid);
	}

	public QueueStatusDataSet QueueSystemReadAllJobStatusForCorrelation(Guid correlationUid)
	{
		return Impl.QueueSystemReadAllJobStatusForCorrelation(correlationUid);
	}

	public Guid[] DriverGetDriverUidsWithProjectImpactValues()
	{
		return Impl.DriverGetDriverUidsWithProjectImpactValues();
	}

	public string WorkflowReadProjectListByEnterpriseProjectTypeJSON(Guid enterpriseProjectTypeUid, string[] sortColumnNames, bool[] sortColumnOrders)
	{
		return Impl.WorkflowReadProjectListByEnterpriseProjectTypeJSON(enterpriseProjectTypeUid, sortColumnNames, sortColumnOrders);
	}

	public OptimizerSolutionDataSet OptimizerReadEfficientFrontier(Guid analysisUid, Guid selectedSolutionUid)
	{
		return Impl.OptimizerReadEfficientFrontier(analysisUid, selectedSolutionUid);
	}

	public string DriverNormalizePriorityValuesJSON(Guid prioritizationUid, Guid[] keyUids, double[] percentValues, string[] percentValuesLocalized)
	{
		return Impl.DriverNormalizePriorityValuesJSON(prioritizationUid, keyUids, percentValues, percentValuesLocalized);
	}

	public string OptimizerQueueRefreshPlannerData(Guid analysisUid)
	{
		return Impl.OptimizerQueueRefreshPlannerData(analysisUid);
	}

	public DataSet WorkflowReadDependenciesOnPDP(Guid pdpUid)
	{
		return Impl.WorkflowReadDependenciesOnPDP(pdpUid);
	}

	public string StatusingReadStatusApprovalHistoryForGridJson(JsGridSerializerArguments gridSerializerArgs, string filter, string fromDate, string toDate)
	{
		return Impl.StatusingReadStatusApprovalHistoryForGridJson(gridSerializerArgs, filter, fromDate, toDate);
	}

	public void StatusingDeleteStatusApprovalHistories(Guid[] historyUids)
	{
		Impl.StatusingDeleteStatusApprovalHistories(historyUids);
	}

	public LookupTableDataSet LookupTableReadLocalLookupTablesByUids(Guid projUid, Guid[] ltUidList)
	{
		return Impl.LookupTableReadLocalLookupTablesByUids(projUid, ltUidList);
	}

	public string[] ProjectProcessProjectsToOpenFromProjectCenter(Guid[] projectUids, bool openReadOnly)
	{
		return Impl.ProjectProcessProjectsToOpenFromProjectCenter(projectUids, openReadOnly);
	}

	public DataSet StatusReportsReadUsersForStatusReports()
	{
		return Impl.StatusReportsReadUsersForStatusReports();
	}

	public void WorkflowCleanUpDeletedPDPUsage(Guid pdpUid)
	{
		Impl.WorkflowCleanUpDeletedPDPUsage(pdpUid);
	}

	public DriverDataSet DriverReadDriverImpactStatements(Guid[] driverUidList)
	{
		return Impl.DriverReadDriverImpactStatements(driverUidList);
	}

	public string ResourceGetTeamBuilderTeamForGridJson(string queryInfoClassName, Guid projectUid, int store)
	{
		return Impl.ResourceGetTeamBuilderTeamForGridJson(queryInfoClassName, projectUid, store);
	}

	public DataSet AdminReadSubwebNames(Guid[] webAppUids)
	{
		return Impl.AdminReadSubwebNames(webAppUids);
	}

	public string StatusingReadTeamTasksForGridJson(JsGridSerializerArguments gridSerializerArgs, Guid viewUid)
	{
		return Impl.StatusingReadTeamTasksForGridJson(gridSerializerArgs, viewUid);
	}

	public void StatusingUpdateTeamTasks(string updateXml)
	{
		Impl.StatusingUpdateTeamTasks(updateXml);
	}

	public int PlannerGetAnalysisResourceCount(Guid roleCustomFieldGuid, string projUids, Guid deptGuid, Guid rbsGuid)
	{
		return Impl.PlannerGetAnalysisResourceCount(roleCustomFieldGuid, projUids, deptGuid, rbsGuid);
	}

	public ViewFieldsDataSet ViewGetResourceAssignmentFieldsAndTypesTyped()
	{
		return Impl.ViewGetResourceAssignmentFieldsAndTypesTyped();
	}

	public Guid ProjectGetEnterpriseStandardCalendarUid()
	{
		return Impl.ProjectGetEnterpriseStandardCalendarUid();
	}

	public string ResourceGetResourceCenterResourceSelectionDataJson(string resUids)
	{
		return Impl.ResourceGetResourceCenterResourceSelectionDataJson(resUids);
	}

	public bool ProjectIsMasterProject(Guid projectUid)
	{
		return Impl.ProjectIsMasterProject(projectUid);
	}

	public string WorkflowReadEptForGridJson(JsGridSerializerArguments gridSerializerArgs, string filter)
	{
		return Impl.WorkflowReadEptForGridJson(gridSerializerArgs, filter);
	}

	public string OptimizerGetPrioritiesUsingCustomFieldsGridJson(JsGridSerializerArguments gridSerializerArgs, Guid analysisUid, Guid[] addedCustomFieldUids, Guid[] removedCustomFieldUids, string changesJson)
	{
		return Impl.OptimizerGetPrioritiesUsingCustomFieldsGridJson(gridSerializerArgs, analysisUid, addedCustomFieldUids, removedCustomFieldUids, changesJson);
	}

	public string OptimizerQueueUpdateAnalysisPriorityDataJson(Guid analysisUid, AnalysisPriorityData[] priorityData)
	{
		return Impl.OptimizerQueueUpdateAnalysisPriorityDataJson(analysisUid, priorityData);
	}

	public TimeSheetSettingsAndPeriodDataSet TimeSheetReadTimeSheetSettingsAndPeriod(Guid? requestedTimeSheetUid, Guid? requestedTimePeriodUid, DateTime? requestedDate)
	{
		return Impl.TimeSheetReadTimeSheetSettingsAndPeriod(requestedTimeSheetUid, requestedTimePeriodUid, requestedDate);
	}

	public ProjectDrillDownInfo GetProjectDrilldownInformation(Guid projectUid, string userPropToClear, int returnLocationId, bool useProjectVisibilityMode)
	{
		return Impl.GetProjectDrilldownInformation(projectUid, userPropToClear, returnLocationId, useProjectVisibilityMode);
	}

	public ProjectFieldInfo WorkflowGetProjectFieldPartInformation(Guid projectUid, Guid[] fieldUids, Guid pdpUid, Guid storageKey, int pageLCID)
	{
		return Impl.WorkflowGetProjectFieldPartInformation(projectUid, fieldUids, pdpUid, storageKey, pageLCID);
	}

	public PDPFeatureInfo WorkflowGetPDPFeatureInformation(Guid projectUid)
	{
		return Impl.WorkflowGetPDPFeatureInformation(projectUid);
	}

	public Guid[] SecurityFilterUserObjectListPermission(Guid categoryPermissionUid, Guid objectTypeUid, Guid[] objectUids)
	{
		return Impl.SecurityFilterUserObjectListPermission(categoryPermissionUid, objectTypeUid, objectUids);
	}

	public ProjectDataSet WorkflowReadProjectEntitiesForEPT(Guid entepriseProjectTypeUid)
	{
		return Impl.WorkflowReadProjectEntitiesForEPT(entepriseProjectTypeUid);
	}

	public string SecurityReadUserEffectiveRightsJson(int permissionType, Guid resUid, Guid securityObjectUid, int viewType)
	{
		return Impl.SecurityReadUserEffectiveRightsJson(permissionType, resUid, securityObjectUid, viewType);
	}

	public string ResourcePlanUIGetResourcePlansForGridJson(JsGridSerializerArguments gridSerializerArgs, Guid viewUid, Guid projUid, string dateRangeFrom, string dateRangeTo, int scaleUnits, int dateRangeUnits)
	{
		return Impl.ResourcePlanUIGetResourcePlansForGridJson(gridSerializerArgs, viewUid, projUid, dateRangeFrom, dateRangeTo, scaleUnits, dateRangeUnits);
	}

	public string ResourcePlanUISaveResourcePlans(string ChangesJson, Guid ProjUid, Guid ViewUid, int Utilization, string UtilizationDate, string dateRangeFrom, string dateRangeTo, int scaleUnits, int dateRangeUnits, bool publish)
	{
		return Impl.ResourcePlanUISaveResourcePlans(ChangesJson, ProjUid, ViewUid, Utilization, UtilizationDate, dateRangeFrom, dateRangeTo, scaleUnits, dateRangeUnits, publish);
	}

	public bool ResourcePlanUIWaitForAndCheckOutResourcePlan(Guid ProjUid)
	{
		return Impl.ResourcePlanUIWaitForAndCheckOutResourcePlan(ProjUid);
	}

	public void DriverUpdatePriorityValuesManual(Guid prioritizationUid, Guid[] keyUids, double[] percentValues, string[] percentValuesLocalized)
	{
		Impl.DriverUpdatePriorityValuesManual(prioritizationUid, keyUids, percentValues, percentValuesLocalized);
	}

	public string ResourcePlanUIReadResourcePlansCalcData(Guid ProjUid, Guid ViewUid, string dateRangeFrom, string dateRangeTo, int scaleUnits, int dateRangeUnits)
	{
		return Impl.ResourcePlanUIReadResourcePlansCalcData(ProjUid, ViewUid, dateRangeFrom, dateRangeTo, scaleUnits, dateRangeUnits);
	}

	public void TimeSheetProcessGridUpdates(Guid prdUid, Guid tsUid, string changesJson, string viewOptionsJson, bool submit, Guid nextApproverUid, string comment, Guid[] submitLines, string tsName, string tsComment)
	{
		Impl.TimeSheetProcessGridUpdates(prdUid, tsUid, changesJson, viewOptionsJson, submit, nextApproverUid, comment, submitLines, tsName, tsComment);
	}

	public DataSet SecurityReadEffectiveCategoryPermissionsOnObjects(Guid objTypeUid, Guid[] objUids)
	{
		return Impl.SecurityReadEffectiveCategoryPermissionsOnObjects(objTypeUid, objUids);
	}

	public TimesheetLineClassDataSet AdminReadLineClassesForUser(Guid resourceUid, TimesheetEnum.LineClassType type, TimesheetEnum.LineClassState classState)
	{
		return Impl.AdminReadLineClassesForUser(resourceUid, type, classState);
	}

	public bool AdminGetDatabaseReadOnlyState()
	{
		return Impl.AdminGetDatabaseReadOnlyState();
	}

	public string ProjectReadServerTimelineDataForJSON(Guid projUid, DataStoreEnum storeId)
	{
		return Impl.ProjectReadServerTimelineDataForJSON(projUid, storeId);
	}

	public ProjectDataSet ProjectReadProjectListForTimeline()
	{
		return Impl.ProjectReadProjectListForTimeline();
	}

	public DataSet ProjectReadTasksForTimeline(Guid projectUid, string viewName, int storeId)
	{
		return Impl.ProjectReadTasksForTimeline(projectUid, viewName, storeId);
	}

	public void ProjectSaveTasksForTimeline(Guid projectUid, string viewName, string tlViewData)
	{
		Impl.ProjectSaveTasksForTimeline(projectUid, viewName, tlViewData);
	}

	public DataSet SecurityReadSPGroupLinkInfo()
	{
		return Impl.SecurityReadSPGroupLinkInfo();
	}

	public QueueStatusDataSet QueueSystemReadAllJobStatusUI(QueueConstants.JobState[] jobStates, QueueConstants.QueueMsgType[] messageTypes, DateTime fromDate, DateTime toDate, int maxRows, bool includeWaitTime, string defaultProjName, string defaultOwnerName, QueueConstants.SortColumn sortColumn, QueueConstants.SortOrder sortOrder)
	{
		return Impl.QueueSystemReadAllJobStatusUI(jobStates, messageTypes, fromDate, toDate, maxRows, includeWaitTime, defaultProjName, defaultOwnerName, sortColumn, sortOrder);
	}

	public QueueStatusDataSet QueueSystemReadProjectJobStatusUI(Guid[] projectGUIDs, QueueConstants.QueueMsgType[] messageTypes, QueueConstants.JobState[] JobCompletionStates, DateTime fromDate, DateTime toDate, int maxRows, bool includeWaitTime, string defaultProjName, string defaultOwnerName, QueueConstants.SortColumn sortColumn, QueueConstants.SortOrder sortOrder)
	{
		return Impl.QueueSystemReadProjectJobStatusUI(projectGUIDs, messageTypes, JobCompletionStates, fromDate, toDate, maxRows, includeWaitTime, defaultProjName, defaultOwnerName, sortColumn, sortOrder);
	}

	public QueueStatusDataSet QueueSystemReadMyJobStatusUI(QueueConstants.QueueMsgType[] messageTypes, QueueConstants.JobState[] JobCompletionState, DateTime fromDate, DateTime toDate, int maxRows, bool includeWaitTime, string defaultProjName, string defaultOwnerName, QueueConstants.SortColumn sortColumn, QueueConstants.SortOrder sortOrder)
	{
		return Impl.QueueSystemReadMyJobStatusUI(messageTypes, JobCompletionState, fromDate, toDate, maxRows, includeWaitTime, defaultProjName, defaultOwnerName, sortColumn, sortOrder);
	}

	public string ResourceGetTeamBuilderResourcesForGridJson(JsGridSerializerArguments gridSerializerArgs, string queryInfoClassName, Guid matchFilterResourceUid, Guid viewUid, int store, bool clearPersistedProperties)
	{
		return Impl.ResourceGetTeamBuilderResourcesForGridJson(gridSerializerArgs, queryInfoClassName, matchFilterResourceUid, viewUid, store, clearPersistedProperties);
	}

	public bool ResourceCheckResourceHasAssignResourcesPermission()
	{
		return Impl.ResourceCheckResourceHasAssignResourcesPermission();
	}

	public DataSet ResourceFindValidDefaultAssignmentOwnerResources(string query)
	{
		return Impl.ResourceFindValidDefaultAssignmentOwnerResources(query);
	}

	public DataSet ResourceFindValidTimesheetManagerResources(string query, Guid timesheetSubject)
	{
		return Impl.ResourceFindValidTimesheetManagerResources(query, timesheetSubject);
	}

	public string ResourceGetResourceAssignmentsForGridJson(JsGridSerializerArguments gridSerializerArgs, bool includeSummaryTasks, bool timephased, Guid[] resourceUids, Guid viewUid, int store, string serializedDateEarliest, string serializedDateLatest, bool clearPersistedProperties, bool isOvertimeWorkEnabled, bool isScheduledWorkEnabled)
	{
		return Impl.ResourceGetResourceAssignmentsForGridJson(gridSerializerArgs, includeSummaryTasks, timephased, resourceUids, viewUid, store, serializedDateEarliest, serializedDateLatest, clearPersistedProperties, isOvertimeWorkEnabled, isScheduledWorkEnabled);
	}

	public int ResourceReadResourceCount(int resourceFilter)
	{
		return Impl.ResourceReadResourceCount(resourceFilter);
	}

	public ResourceDataSet ResourceReadResourceListAll()
	{
		return Impl.ResourceReadResourceListAll();
	}

	public ResourceDataSet ResourceReadUserListAll()
	{
		return Impl.ResourceReadUserListAll();
	}

	public ResourceDataSet ResourceReadUserSummary(Guid resourceUid)
	{
		return Impl.ResourceReadUserSummary(resourceUid);
	}

	public ResourceDataSet ResourceReadCurrentUserSummary()
	{
		return Impl.ResourceReadCurrentUserSummary();
	}

	public ResourceDataSet ResourceReadUserSummariesFilterByNameOrEmail(string filter)
	{
		return Impl.ResourceReadUserSummariesFilterByNameOrEmail(filter);
	}

	public ResourceDataSet ResourceReadUserSummariesAll()
	{
		return Impl.ResourceReadUserSummariesAll();
	}

	public ResourceDataSet ResourceUserGuidsToNames(Guid[] resGuids)
	{
		return Impl.ResourceUserGuidsToNames(resGuids);
	}

	public DataSet ResourceGuidsToNames(Guid[] resGuids)
	{
		return Impl.ResourceGuidsToNames(resGuids);
	}

	public DataSet ResourceUserNamesToGuids(string[] resNames)
	{
		return Impl.ResourceUserNamesToGuids(resNames);
	}

	public int ResourceReadResourceCountUsingCategoryPermissionCheck(bool usersOnly, Guid[] projUids)
	{
		return Impl.ResourceReadResourceCountUsingCategoryPermissionCheck(usersOnly, projUids);
	}

	public ResourceDataSet ResourceReadUserListUsingCategoryPermissionCheck(ResourceActiveFilter filter, Guid[] projUids)
	{
		return Impl.ResourceReadUserListUsingCategoryPermissionCheck(filter, projUids);
	}

	public DataSet ResourceGuidsToNamesUsingCategoryPermissionCheck(Guid[] resGuids, Guid[] projUids)
	{
		return Impl.ResourceGuidsToNamesUsingCategoryPermissionCheck(resGuids, projUids);
	}

	public DataSet ResourceUserNamesToGuidsForTimesheet(string[] resNames, Guid tsUID)
	{
		return Impl.ResourceUserNamesToGuidsForTimesheet(resNames, tsUID);
	}

	public void ResourceUpdateResourceAndAuthorization(ResourceDataSet resources, ResourceAuthorizationDataSet users, bool validateOnly)
	{
		Impl.ResourceUpdateResourceAndAuthorization(resources, users, validateOnly);
	}

	public void ResourceDeleteResourcesCleanup(Guid[] rscsList)
	{
		Impl.ResourceDeleteResourcesCleanup(rscsList);
	}

	public string ResourcePlanUpdateResourcePlan(string newResourcesJson, string removedResourcesJson, Guid projUid)
	{
		return Impl.ResourcePlanUpdateResourcePlan(newResourcesJson, removedResourcesJson, projUid);
	}

	public ResourcePlanDataSet ResourcePlanGetResourcesInPlan(Guid projectUid)
	{
		return Impl.ResourcePlanGetResourcesInPlan(projectUid);
	}

	public DataSet RulesGetProjectsForOwner()
	{
		return Impl.RulesGetProjectsForOwner();
	}

	public DataSet RulesGetMgrResourcesOrderByName()
	{
		return Impl.RulesGetMgrResourcesOrderByName();
	}

	public DataSet RulesReadRulesSummaryForMgr()
	{
		return Impl.RulesReadRulesSummaryForMgr();
	}

	public DataSet RulesReadProjectsForRule(Guid ruleUID)
	{
		return Impl.RulesReadProjectsForRule(ruleUID);
	}

	public DataSet RulesReadRevertedProjectsForRule(Guid ruleUID)
	{
		return Impl.RulesReadRevertedProjectsForRule(ruleUID);
	}

	public DataSet RulesReadResourcesForRule(Guid ruleUID)
	{
		return Impl.RulesReadResourcesForRule(ruleUID);
	}

	public DataSet RulesReadRevertedResourcesForRule(Guid ruleUID)
	{
		return Impl.RulesReadRevertedResourcesForRule(ruleUID);
	}

	public DataSet RulesReadDelegToResourcesForRule(Guid ruleUID)
	{
		return Impl.RulesReadDelegToResourcesForRule(ruleUID);
	}

	public DataSet RulesReadRevertedDelegToResourcesForRule(Guid ruleUID)
	{
		return Impl.RulesReadRevertedDelegToResourcesForRule(ruleUID);
	}

	public void RulesReplaceRule(Guid ruleUID, RulesDataSet ds)
	{
		Impl.RulesReplaceRule(ruleUID, ds);
	}

	public void RulesCopyRule(Guid ruleUID)
	{
		Impl.RulesCopyRule(ruleUID);
	}

	public RulesDataSet RulesReadRule(Guid ruleUID)
	{
		return Impl.RulesReadRule(ruleUID);
	}

	public RulesFieldListDataSet RulesReadRulesFieldList(int lcid)
	{
		return Impl.RulesReadRulesFieldList(lcid);
	}

	public void RulesCreateRules(RulesDataSet ds)
	{
		Impl.RulesCreateRules(ds);
	}

	public void RulesDeleteRules(Guid[] ruleUIDs)
	{
		Impl.RulesDeleteRules(ruleUIDs);
	}

	public void RulesQueueProcessRule(Guid jobUID, Guid ruleUID)
	{
		Impl.RulesQueueProcessRule(jobUID, ruleUID);
	}

	public void RulesQueueProcessAllRules(Guid jobUID)
	{
		Impl.RulesQueueProcessAllRules(jobUID);
	}

	public DataSet SecurityReadUserGrantedGlobalPermissions()
	{
		return Impl.SecurityReadUserGrantedGlobalPermissions();
	}

	public SecurityGroupsDataSet SecurityReadGroupSummariesAll()
	{
		return Impl.SecurityReadGroupSummariesAll();
	}

	public SecurityCategoriesDataSet SecurityReadCategorySummariesAll()
	{
		return Impl.SecurityReadCategorySummariesAll();
	}

	public SecurityGroupsDataSet SecurityReadGroupListUsingCategoryPermissionCheck(Guid[] projUids)
	{
		return Impl.SecurityReadGroupListUsingCategoryPermissionCheck(projUids);
	}

	public SecurityTemplatesDataSet SecurityReadTemplateGlobalPermissions(Guid templateUid)
	{
		return Impl.SecurityReadTemplateGlobalPermissions(templateUid);
	}

	public SecurityTemplatesDataSet SecurityReadTemplateCategoryPermissions(Guid templateUid)
	{
		return Impl.SecurityReadTemplateCategoryPermissions(templateUid);
	}

	public SecurityTemplatesDataSet SecurityReadTemplateSummariesAll()
	{
		return Impl.SecurityReadTemplateSummariesAll();
	}

	public void SecuritySetPermissionMode(Microsoft.Office.Project.Server.Library.Security.PermissionMode newMode)
	{
		Impl.SecuritySetPermissionMode(newMode);
	}

	public string StatusingReadStatusApprovalsForProjectForGridJson(JsGridSerializerArguments gridSerializerArgs, string fromDate, string toDate)
	{
		return Impl.StatusingReadStatusApprovalsForProjectForGridJson(gridSerializerArgs, fromDate, toDate);
	}

	public string StatusingReadStatusApprovalsForProjectForGridJson2(JsGridSerializerArguments gridSerializerArgs, string fromDate, string toDate, int durationFormat, int workFormat, int filter)
	{
		return Impl.StatusingReadStatusApprovalsForProjectForGridJson2(gridSerializerArgs, fromDate, toDate, durationFormat, workFormat, filter);
	}

	public void StatusingUpdateApprovalCenterItems(string approvals, bool accept, Guid nextApprover, string comment)
	{
		Impl.StatusingUpdateApprovalCenterItems(approvals, accept, nextApprover, comment);
	}

	public StatusingTaskContactDataSet StatusingReadTaskContacts(Guid taskGuid, Guid assnGuid)
	{
		return Impl.StatusingReadTaskContacts(taskGuid, assnGuid);
	}

	public StatusingDataSet StatusingReadStatusForStatusingViews(Guid assnid, DateTime mindate, DateTime maxdate)
	{
		return Impl.StatusingReadStatusForStatusingViews(assnid, mindate, maxdate);
	}

	public StatusingDataSet StatusingReadTeamStatusForStatusingViews(DateTime mindate, DateTime maxdate)
	{
		return Impl.StatusingReadTeamStatusForStatusingViews(mindate, maxdate);
	}

	public StatusingTaskLinksDataSet StatusingReadWssLinksForTask(Guid projectUid, Guid taskUid)
	{
		return Impl.StatusingReadWssLinksForTask(projectUid, taskUid);
	}

	public DataSet StatusingReadTaskDataForAddTask(Guid projguid, Guid taskguid)
	{
		return Impl.StatusingReadTaskDataForAddTask(projguid, taskguid);
	}

	public LookupTableDataSet StatusingReadLookupTableForProjectCustomField(Guid projGuid, Guid cfGuid)
	{
		return Impl.StatusingReadLookupTableForProjectCustomField(projGuid, cfGuid);
	}

	public LookupTableDataSet StatusingReadLookupTableForEnterpriseCustomField(Guid projGuid, Guid cfGuid, int lcid)
	{
		return Impl.StatusingReadLookupTableForEnterpriseCustomField(projGuid, cfGuid, lcid);
	}

	public string StatusingSendGridUpdatesForNodeConsistency(string unvalidatedChangesJson, string validatedChangesJson, string projectAssignmentsMap, bool compressGuids, string timephasedStart, string timephasedEnd, int durationType, int workType, int dateFormat, bool doSave)
	{
		return Impl.StatusingSendGridUpdatesForNodeConsistency(unvalidatedChangesJson, validatedChangesJson, projectAssignmentsMap, compressGuids, timephasedStart, timephasedEnd, durationType, workType, dateFormat, doSave);
	}

	public string StatusingSubmitStatusJson(Guid[] updateGuids, string comment)
	{
		return Impl.StatusingSubmitStatusJson(updateGuids, comment);
	}

	public bool StatusingCheckSubmittedStatusApprovals(Guid projUid, out int submittedTransactions, out int processingTransactions)
	{
		return Impl.StatusingCheckSubmittedStatusApprovals(projUid, out submittedTransactions, out processingTransactions);
	}

	public void StatusReportsCreateRequest(StatusReportsDataSet ds)
	{
		Impl.StatusReportsCreateRequest(ds);
	}

	public StatusReportsDataSet StatusReportsReadRequests(Guid[] srUid, SRConstants.ReadMode readMode, bool ReadInactive)
	{
		return Impl.StatusReportsReadRequests(srUid, readMode, ReadInactive);
	}

	public StatusReportsDataSet StatusReportsReadRequestSummaries(SRConstants.ReadMode readMode)
	{
		return Impl.StatusReportsReadRequestSummaries(readMode);
	}

	public void StatusReportsUpdateRequest(StatusReportsDataSet dsNew)
	{
		Impl.StatusReportsUpdateRequest(dsNew);
	}

	public void StatusReportsCreateResponse(StatusReportsDataSet ds)
	{
		Impl.StatusReportsCreateResponse(ds);
	}

	public StatusReportsDataSet StatusReportsReadResponses(Guid[] srRespUid)
	{
		return Impl.StatusReportsReadResponses(srRespUid);
	}

	public void StatusReportsUpdateResponse(StatusReportsDataSet ds)
	{
		Impl.StatusReportsUpdateResponse(ds);
	}

	public StatusReportsDataSet StatusReportsReadAvailablePeriods(Guid srUid, Guid resUid)
	{
		return Impl.StatusReportsReadAvailablePeriods(srUid, resUid);
	}

	public DataSet StatusReportsReadMergedResponses(string csvRespUid)
	{
		return Impl.StatusReportsReadMergedResponses(csvRespUid);
	}

	public DataSet StatusReportsReadMatchingResponses(Guid srUid)
	{
		return Impl.StatusReportsReadMatchingResponses(srUid);
	}

	public DataSet StatusReportsReadUnmatchedResponses(Guid srUid)
	{
		return Impl.StatusReportsReadUnmatchedResponses(srUid);
	}

	public void StatusReportsMatchResponses(StatusReportsDataSet dsMatched)
	{
		Impl.StatusReportsMatchResponses(dsMatched);
	}

	public StatusReportsDataSet StatusReportsReadArchivePageData()
	{
		return Impl.StatusReportsReadArchivePageData();
	}

	public DataSet StatusReportsReadDefaultSections()
	{
		return Impl.StatusReportsReadDefaultSections();
	}

	public DataSet StatusReportsReadMiscResponses()
	{
		return Impl.StatusReportsReadMiscResponses();
	}

	public void StatusReportsDeleteStatusReportsOlderThan(DateTime olderThanDate)
	{
		Impl.StatusReportsDeleteStatusReportsOlderThan(olderThanDate);
	}

	public DataSet TimeSheetReadCurrentAssignments(Guid tsUID)
	{
		return Impl.TimeSheetReadCurrentAssignments(tsUID);
	}

	public DataSet TimeSheetGetResourceTimesheetMgr(Guid resUID)
	{
		return Impl.TimeSheetGetResourceTimesheetMgr(resUID);
	}

	public PWAViewReportsDataSet ViewManagerReadView(Guid view_uid)
	{
		return Impl.ViewManagerReadView(view_uid);
	}

	public bool ViewCheckDuplicateViewName(int viewType, string viewName)
	{
		return Impl.ViewCheckDuplicateViewName(viewType, viewName);
	}

	public ViewFieldsDataSet ViewGetAllPortfolioFieldsAndTypesTyped()
	{
		return Impl.ViewGetAllPortfolioFieldsAndTypesTyped();
	}

	public void AdminQueueDeleteArchivedProjects(Guid[] projectUIDs, Guid[] archiveUIDs)
	{
		Impl.AdminQueueDeleteArchivedProjects(projectUIDs, archiveUIDs);
	}

	public AdminCheckedOutCalendarsDataSet AdminReadCheckedOutCalendars()
	{
		return Impl.AdminReadCheckedOutCalendars();
	}

	public AdminCheckedOutCustomFieldsDataSet AdminReadCheckedOutCustomFields()
	{
		return Impl.AdminReadCheckedOutCustomFields();
	}

	public AdminCheckedOutLookupTablesDataSet AdminReadCheckedOutLookupTables()
	{
		return Impl.AdminReadCheckedOutLookupTables();
	}

	public AdminCheckedOutProjectsDataSet AdminReadCheckedOutEnterpriseProjects()
	{
		return Impl.AdminReadCheckedOutEnterpriseProjects();
	}

	public AdminCheckedOutResourcesDataSet AdminReadCheckedOutEnterpriseResources()
	{
		return Impl.AdminReadCheckedOutEnterpriseResources();
	}

	public AdminCheckedOutResourcePlansDataSet AdminReadCheckedOutEnterpriseResourcePlans()
	{
		return Impl.AdminReadCheckedOutEnterpriseResourcePlans();
	}

	public string AdminReadFilteredProjects(Guid[] previouslyEnteredItems, string filter)
	{
		return Impl.AdminReadFilteredProjects(previouslyEnteredItems, filter);
	}

	public string AdminReadFilteredResources(Guid[] previouslyEnteredItems, string filter)
	{
		return Impl.AdminReadFilteredResources(previouslyEnteredItems, filter);
	}

	public string AdminReadFilteredUsersAndGroups(Guid[] previouslyEnteredItems, string filter)
	{
		return Impl.AdminReadFilteredUsersAndGroups(previouslyEnteredItems, filter);
	}

	public string AdminReadFilteredUsers(Guid[] previouslyEnteredItems, string filter)
	{
		return Impl.AdminReadFilteredUsers(previouslyEnteredItems, filter);
	}

	public void AdminDeleteFiscalYears(int[] fiscalYears)
	{
		Impl.AdminDeleteFiscalYears(fiscalYears);
	}

	public GanttSettingsDataSet AdminGetGanttSettingsForGridTyped()
	{
		return Impl.AdminGetGanttSettingsForGridTyped();
	}

	public GanttSchemesDataSet AdminReadGanttSchemes()
	{
		return Impl.AdminReadGanttSchemes();
	}

	public void AdminRenameGanttScheme(Guid GanttSchemeUID, string NewName)
	{
		Impl.AdminRenameGanttScheme(GanttSchemeUID, NewName);
	}

	public int AdminUpdateGanttSettings(GanttSettingsDataSet dsDelta)
	{
		return Impl.AdminUpdateGanttSettings(dsDelta);
	}

	public GroupSettingsDataSet AdminGetGroupSettingsForGridTyped()
	{
		return Impl.AdminGetGroupSettingsForGridTyped();
	}

	public GroupSchemesDataSet AdminReadGroupSchemes()
	{
		return Impl.AdminReadGroupSchemes();
	}

	public void AdminRenameGroupScheme(Guid GroupSchemeUID, string NewName)
	{
		Impl.AdminRenameGroupScheme(GroupSchemeUID, NewName);
	}

	public int AdminUpdateGroupSettings(GroupSettingsDataSet dsDelta)
	{
		return Impl.AdminUpdateGroupSettings(dsDelta);
	}

	public DataSet AdminGetAllProjectsAndWorkspaces()
	{
		return Impl.AdminGetAllProjectsAndWorkspaces();
	}

	public DataSet AdminGetAllProjectsAndWorkspacesExtended()
	{
		return Impl.AdminGetAllProjectsAndWorkspacesExtended();
	}

	public DataSet AdminReadWssInstalledLanguagesAndWebTempalates()
	{
		return Impl.AdminReadWssInstalledLanguagesAndWebTempalates();
	}

	public void AdminSynchronizeMembershipForWssSites(Guid[] projectUids)
	{
		Impl.AdminSynchronizeMembershipForWssSites(projectUids);
	}

	public void AdminUpdateFiscalPeriods(FiscalPeriodDataSet dsDelta)
	{
		Impl.AdminUpdateFiscalPeriods(dsDelta);
	}

	public DataSet AdminReadDBCleanableProjects(bool fFromWorking)
	{
		return Impl.AdminReadDBCleanableProjects(fFromWorking);
	}

	public ResourceDataSet AdminGetDBCleanableResources(string filter)
	{
		return Impl.AdminGetDBCleanableResources(filter);
	}

	public WebAdminDataSet AdminReadServerConfigSettings()
	{
		return Impl.AdminReadServerConfigSettings();
	}

	public void AdminUpdateServerConfigSettings(WebAdminDataSet settings)
	{
		Impl.AdminUpdateServerConfigSettings(settings);
	}

	public DataTable AdminReadConflictingProjects(string sCurrency)
	{
		return Impl.AdminReadConflictingProjects(sCurrency);
	}

	public void AdminSetServerCurrency(string sCurrency)
	{
		Impl.AdminSetServerCurrency(sCurrency);
	}

	public bool AdminReadActualsProtected()
	{
		return Impl.AdminReadActualsProtected();
	}

	public void AdminSetResourceEmailLanguage(int emailLcid)
	{
		Impl.AdminSetResourceEmailLanguage(emailLcid);
	}

	public int AdminGetResourceEmailLanguage()
	{
		return Impl.AdminGetResourceEmailLanguage();
	}

	public object AdminGetUserProperty(string propname)
	{
		return Impl.AdminGetUserProperty(propname);
	}

	public void AdminSetUserProperty(string propname, string propstring, object propdata)
	{
		Impl.AdminSetUserProperty(propname, propstring, propdata);
	}

	public void AdminPersistUserWebpartProperties(string webpartId, string[] propnames, string[] propstrings, object[] propobjects)
	{
		Impl.AdminPersistUserWebpartProperties(webpartId, propnames, propstrings, propobjects);
	}

	public DataSet AdminGetUserWebpartProperties(string webpartId)
	{
		return Impl.AdminGetUserWebpartProperties(webpartId);
	}

	public SiteMapDataSet AdminReadSiteMapTyped()
	{
		return Impl.AdminReadSiteMapTyped();
	}

	public int[] AdminGetAllRemindersCount(bool getCountOfTasks, bool getCountOfResourceLateTimesheets, bool getCountOfLateTimesheets, bool getCountOfAdminTaskUpdatesToApprove, bool getCountOfAdminTimesheetsPendingApproval, bool getCountOfAdminTimeOffRequestsToApprove, bool getCountOfStatusReports, bool getCountOfIssues, bool getCountOfRisks, bool getCountOfProjectTimesheetLinesPendingApproval)
	{
		return Impl.AdminGetAllRemindersCount(getCountOfTasks, getCountOfResourceLateTimesheets, getCountOfLateTimesheets, getCountOfAdminTaskUpdatesToApprove, getCountOfAdminTimesheetsPendingApproval, getCountOfAdminTimeOffRequestsToApprove, getCountOfStatusReports, getCountOfIssues, getCountOfRisks, getCountOfProjectTimesheetLinesPendingApproval);
	}

	public bool AdminSystemValidate(string validationContext, ValidationStore store, ValidationItemType item)
	{
		return Impl.AdminSystemValidate(validationContext, store, item);
	}

	public DataSet AdminGetSpecifiedGanttSettingsForGridDS(Guid GanttSchemeUID)
	{
		return Impl.AdminGetSpecifiedGanttSettingsForGridDS(GanttSchemeUID);
	}

	public bool AdminSpecificItemValidate(string validationContext, ValidationStore store, ValidationItemType item, Guid itemUid)
	{
		return Impl.AdminSpecificItemValidate(validationContext, store, item, itemUid);
	}

	public DataSet CubeAdminGetASCubeSetting()
	{
		return Impl.CubeAdminGetASCubeSetting();
	}

	public DataSet CubeAdminGetCubeBuildStatus(Guid cubeGuid)
	{
		return Impl.CubeAdminGetCubeBuildStatus(cubeGuid);
	}

	public DataSet CubeAdminGetLastStatus(Guid cubeGuid)
	{
		return Impl.CubeAdminGetLastStatus(cubeGuid);
	}

	public DataSet CubeAdminGetTimeRange(Guid cubeGuid)
	{
		return Impl.CubeAdminGetTimeRange(cubeGuid);
	}

	public void UpdateOlapDatabaseAssocFields(Guid olapDatabaseGuid, FieldsAssocSettingsDataSet fieldsAssocSettingsDataSet)
	{
		Impl.UpdateOlapDatabaseAssocFields(olapDatabaseGuid, fieldsAssocSettingsDataSet);
	}

	public FieldsAssocSettingsDataSet ReadOlapDatabaseAssocFields(Guid olapDatabaseGuid)
	{
		return Impl.ReadOlapDatabaseAssocFields(olapDatabaseGuid);
	}

	public CubeSettingsDataSet SetCubeFieldsSettingsFromListForGroupMeasure(Guid olapDatabaseGuid, BuiltInFieldsGroup[] fieldsGrouping, CubeSettingsDataSet cubesettingsCurrent)
	{
		return Impl.SetCubeFieldsSettingsFromListForGroupMeasure(olapDatabaseGuid, fieldsGrouping, cubesettingsCurrent);
	}

	public CubeSettingsDataSet SetCubeFieldsSettingsFromListForDimension(Guid olapDatabaseGuid, CubeSettingsDataSet cubeSettingsDataSet, Guid[] Dim_Project_PropUID_Add, Guid[] Dim_Project_PropUID_Del, Guid[] Dim_Resource_PropUID_Add, Guid[] Dim_Resource_PropUID_Del, Guid[] Dim_Task_PropUID_Add, Guid[] Dim_Task_PropUID_Del, Guid[] Dim_Assignment_PropUID_Add, Guid[] Dim_Assignment_PropUID_Del)
	{
		return Impl.SetCubeFieldsSettingsFromListForDimension(olapDatabaseGuid, cubeSettingsDataSet, Dim_Project_PropUID_Add, Dim_Project_PropUID_Del, Dim_Resource_PropUID_Add, Dim_Resource_PropUID_Del, Dim_Task_PropUID_Add, Dim_Task_PropUID_Del, Dim_Assignment_PropUID_Add, Dim_Assignment_PropUID_Del);
	}

	public CubeSettingsDataSet SetCubeFieldsSettingsFromListForMeasure(Guid olapDatabaseGuid, CubeSettingsDataSet cubeSettingsDataSet, Guid[] Measure_Project_PropUID_Add, Guid[] Measure_Project_PropUID_Del, Guid[] Measure_Resource_PropUID_Add, Guid[] Measure_Resource_PropUID_Del, Guid[] Measure_Task_PropUID_Add, Guid[] Measure_Task_PropUID_Del, Guid[] Measure_Assignment_PropUID_Add, Guid[] Measure_Assignment_PropUID_Del)
	{
		return Impl.SetCubeFieldsSettingsFromListForMeasure(olapDatabaseGuid, cubeSettingsDataSet, Measure_Project_PropUID_Add, Measure_Project_PropUID_Del, Measure_Resource_PropUID_Add, Measure_Resource_PropUID_Del, Measure_Task_PropUID_Add, Measure_Task_PropUID_Del, Measure_Assignment_PropUID_Add, Measure_Assignment_PropUID_Del);
	}

	public void ObjectLinkProviderUpdateItemLinks(ObjectLinkProviderDataSet dsOlp, PWSLinkDataSet dsPws)
	{
		Impl.ObjectLinkProviderUpdateItemLinks(dsOlp, dsPws);
	}

	public bool OptimizerUpdateOptimizerSolutionProperties(Guid analysisUid, Guid solutionUid, string solutionName, bool isTemporary)
	{
		return Impl.OptimizerUpdateOptimizerSolutionProperties(analysisUid, solutionUid, solutionName, isTemporary);
	}

	public ProjectDataSet ProjectReadProjectOnlyInfo(Guid projectUid)
	{
		return Impl.ProjectReadProjectOnlyInfo(projectUid);
	}

	public ProjectTeamDataSet ProjectReadSyncProjectTeam(Guid projectUid)
	{
		return Impl.ProjectReadSyncProjectTeam(projectUid);
	}

	public bool ProjectCheckProjectExistsInWorkingStore(Guid projectUid)
	{
		return Impl.ProjectCheckProjectExistsInWorkingStore(projectUid);
	}

	public string ProjectGetProjectCurrency(Guid projectUid)
	{
		return Impl.ProjectGetProjectCurrency(projectUid);
	}

	public ProjectDataSet ProjectReadProjectSet(DataStoreEnum dataStore)
	{
		return Impl.ProjectReadProjectSet(dataStore);
	}

	public DataSet ProjectReadProjectsForAddTask()
	{
		return Impl.ProjectReadProjectsForAddTask();
	}

	public DataSet ProjectReadTopLevelSummaryTasksForProject(Guid projectUid, DataStoreEnum dataStore)
	{
		return Impl.ProjectReadTopLevelSummaryTasksForProject(projectUid, dataStore);
	}

	public DataSet ProjectReadMyAvailableTasksByProject(Guid projectUid, Guid taskID)
	{
		return Impl.ProjectReadMyAvailableTasksByProject(projectUid, taskID);
	}

	public string ProjectGenerateGuids(uint count)
	{
		return Impl.ProjectGenerateGuids(count);
	}

	public string RemoteTextConverterConvertGroup(int[] conversionTypes, string[] newValues, bool[] newValuesLocalized, int[] formatTypes, string[] serializedTextConverterConfigurations)
	{
		return Impl.RemoteTextConverterConvertGroup(conversionTypes, newValues, newValuesLocalized, formatTypes, serializedTextConverterConfigurations);
	}

	public string RemoteTextConverterConvert(int conversionType, string newValue, bool newValueLocalized, int formatType, string serializedTextConverterConfiguration)
	{
		return Impl.RemoteTextConverterConvert(conversionType, newValue, newValueLocalized, formatType, serializedTextConverterConfiguration);
	}

	public bool ProjectCheckOutProjectWithResult(Guid projectUid, Guid sessionUid, string sessionDescription)
	{
		return Impl.ProjectCheckOutProjectWithResult(projectUid, sessionUid, sessionDescription);
	}

	public string ProjectUpdateTeam(string updatesJson, Guid projUid, Guid sessionUid, bool checkInProject)
	{
		return Impl.ProjectUpdateTeam(updatesJson, projUid, sessionUid, checkInProject);
	}

	public string ProjectSyncTeamWithResourcePlan(Guid projUid, Guid sessionUid, bool checkInProject)
	{
		return Impl.ProjectSyncTeamWithResourcePlan(projUid, sessionUid, checkInProject);
	}

	public int ProjectGetProjectIsPublished(Guid projectUid)
	{
		return Impl.ProjectGetProjectIsPublished(projectUid);
	}

	public void ProjectForceCheckInEnterpriseGlobalProject()
	{
		Impl.ProjectForceCheckInEnterpriseGlobalProject();
	}

	public DataSet ProjectGetDataForPWSWebPart(PWSWebPartViewType viewType)
	{
		return Impl.ProjectGetDataForPWSWebPart(viewType);
	}

	public DataSet ProjectPWSGetAllTasks(Guid projectUid)
	{
		return Impl.ProjectPWSGetAllTasks(projectUid);
	}

	public DataSet ProjectPWSGetMyTasks(Guid projectUid)
	{
		return Impl.ProjectPWSGetMyTasks(projectUid);
	}

	public DataSet ProjectPWSGetTaskDetails(Guid projectUid, Guid taskUid)
	{
		return Impl.ProjectPWSGetTaskDetails(projectUid, taskUid);
	}

	public string ProjectPWSReadTaskName(Guid projectUid, Guid taskUid)
	{
		return Impl.ProjectPWSReadTaskName(projectUid, taskUid);
	}

	public ProjectDataSet ProjectReadPublishableProjectList()
	{
		return Impl.ProjectReadPublishableProjectList();
	}

	public ProjectCenterDataSet ProjectReadPDPIntrinsicAndCustomFieldsForProject(Guid projectUid, Guid[] propUids, Guid pdpUid, Guid webPartUid)
	{
		return Impl.ProjectReadPDPIntrinsicAndCustomFieldsForProject(projectUid, propUids, pdpUid, webPartUid);
	}

	public void ProjectQueueUpdatePDPProjectCF(ProjectDataSet inDataSet, Guid pdpUid, Guid webPartUid)
	{
		Impl.ProjectQueueUpdatePDPProjectCF(inDataSet, pdpUid, webPartUid);
	}

	public void ProjectUpdateLastPDPSaved(Guid projectUid, Guid pdpUid)
	{
		Impl.ProjectUpdateLastPDPSaved(projectUid, pdpUid);
	}

	public DataSet ProjectReadLastPdpSavedAndCheckinStatus(Guid projectUid, bool includePDPStatus)
	{
		return Impl.ProjectReadLastPdpSavedAndCheckinStatus(projectUid, includePDPStatus);
	}

	public int ProjectReadProjectCount()
	{
		return Impl.ProjectReadProjectCount();
	}

	public DataSet ProjectReadProjectsFiltered(string filter)
	{
		return Impl.ProjectReadProjectsFiltered(filter);
	}

	public DataSet ProjectGuidsToNames(Guid[] resGuids)
	{
		return Impl.ProjectGuidsToNames(resGuids);
	}

	public int QueueCreateProjectAndCheckOut2(Guid jobUid, Guid sessionUid, string sessionDescription, ProjectDataSet dataset, bool validateOnly, bool publishProject)
	{
		return Impl.QueueCreateProjectAndCheckOut2(jobUid, sessionUid, sessionDescription, dataset, validateOnly, publishProject);
	}

	public QueueStatusDataSet QueueSystemReadJobStatusUI(QueueStatusRequestDataSet qsrDS, bool includeWaitTime, string defaultProjName, string defaultOwnerName, QueueConstants.SortColumn sortColumn, QueueConstants.SortOrder sortOrder)
	{
		return Impl.QueueSystemReadJobStatusUI(qsrDS, includeWaitTime, defaultProjName, defaultOwnerName, sortColumn, sortOrder);
	}

	internal PWA(IPlatformContext context)
	{
		_context = context;
	}
}
