using System;
using System.Data;
using System.ServiceModel;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Interfaces;

[ServiceContract(Namespace = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/", Name = "WinProj")]
[XmlSerializerFormat(Style = OperationFormatStyle.Document)]
public interface IWinProj
{
	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/ValidateProjectWorkspacePath", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/ValidateProjectWorkspacePathResponse")]
	int ValidateProjectWorkspacePath(string wssWebUrl);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/CheckInCalendars", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/CheckInCalendarsResponse")]
	void CheckInCalendars(Guid[] array, bool force);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/ReadCalendar", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/ReadCalendarResponse")]
	DataSet ReadCalendar(string calendarUniqueId, bool autoCheckOut);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/WriteCalendar", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/WriteCalendarResponse")]
	void WriteCalendar(DataSet calendarTableDataSet, bool autoCheckIn);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/UpdateCustomFields", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/UpdateCustomFieldsResponse")]
	void UpdateCustomFields(CustomFieldDataSet cfds, bool validateOnly, bool autoCheckIn);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/CheckOutLookupTables", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/CheckOutLookupTablesResponse")]
	void CheckOutLookupTables(Guid[] array);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/CheckInLookupTables", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/CheckInLookupTablesResponse")]
	void CheckInLookupTables(Guid[] array, bool force);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/DeleteLookupTables", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/DeleteLookupTablesResponse")]
	void DeleteLookupTables(Guid[] ltGuids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/UpdateLookupTables", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/UpdateLookupTablesResponse")]
	void UpdateLookupTables(LookupTableDataSet ltds, bool validateOnly, bool autoCheckIn, int language);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/GetCommitmentProjects", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/GetCommitmentProjectsResponse")]
	string GetCommitmentProjects(Guid projectGuid, bool includeAllVisibleProjects);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/ReadDeliverable", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/ReadDeliverableResponse")]
	DataSet ReadDeliverable(Guid projectUid, Guid deliverableUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/ReadProjectDeliverableSettings", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/ReadProjectDeliverableSettingsResponse")]
	DataSet ReadProjectDeliverableSettings(Guid projectUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/ReadAllDeliverables", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/ReadAllDeliverablesResponse")]
	DataSet ReadAllDeliverables(Guid projectUid, long afterTimeStamp);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/DeleteWebObjectLink", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/DeleteWebObjectLinkResponse")]
	int DeleteWebObjectLink(Guid webObjectUid1, Guid webObjectUid2);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/DeleteWebObject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/DeleteWebObjectResponse")]
	void DeleteWebObject(Guid webObjectUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/UnlinkCommitmentFromProject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/UnlinkCommitmentFromProjectResponse")]
	Guid UnlinkCommitmentFromProject(Guid projectUid, Guid commitmentGuid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/LinkWebObjectToProjectOrTask", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/LinkWebObjectToProjectOrTaskResponse")]
	Guid LinkWebObjectToProjectOrTask(Guid webObjectUid, Guid projectUid, Guid taskUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/LinkCommitmentToProjectOrTask", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/LinkCommitmentToProjectOrTaskResponse")]
	Guid LinkCommitmentToProjectOrTask(Guid commitmentProjectUid, int commitmentTpId, Guid commitmentListName, Guid projectUid, Guid taskUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/GetServerTrackingMethodInfo", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/GetServerTrackingMethodInfoResponse")]
	int GetServerTrackingMethodInfo();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/ReadProjectsWSSData", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/ReadProjectsWSSDataResponse")]
	DataSet ReadProjectsWSSData();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/CheckMaster", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/CheckMasterResponse")]
	ProjectRelationsDataSet CheckMaster(Guid masterprojectUid, Guid childprojectUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/QueuePublish", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/QueuePublishResponse")]
	ProjectRelationsDataSet QueuePublish(Guid jobUid, Guid projectUid, bool fullPublish, string WssURL);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/ListUserAssignableResources", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/ListUserAssignableResourcesResponse")]
	ResourceDataSet ListUserAssignableResources();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/GetMatchingResources", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/GetMatchingResourcesResponse")]
	DataSet GetMatchingResources(string[] resNames, Guid[] resGuids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/GetTeamBuilderEntResourcesAndAvailability", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/GetTeamBuilderEntResourcesAndAvailabilityResponse")]
	ResourceDataSet GetTeamBuilderEntResourcesAndAvailability(bool includeProposedBookings, bool getAvailability, string resName, int resTest, Guid[] customFieldGuids, int[] cfTests, string[] customFieldValues, int[] cfOps, int numResources, Guid projectUid, string filter, string projTeam, uint startDate, uint endDate);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/GetResourceUids", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/GetResourceUidsResponse")]
	Guid[] GetResourceUids(int[] resIDs);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/IsMemberOfGroup", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/IsMemberOfGroupResponse")]
	bool IsMemberOfGroup(Guid groupGuid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[Obsolete("No longer used")]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/SetUserNTAccount", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/SetUserNTAccountResponse")]
	void SetUserNTAccount(Guid resGuid, string ntAccount);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/CheckOutResources", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/CheckOutResourcesResponse")]
	void CheckOutResources(Guid[] array);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/CheckInResources", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/CheckInResourcesResponse")]
	void CheckInResources(Guid[] array, bool force);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[Obsolete("Remote calls to security bypass the caching mechanism.  Use the Security property on the context object instead.")]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/CheckUserGlobalPermission", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/CheckUserGlobalPermissionResponse")]
	bool CheckUserGlobalPermission(Guid globalPermissionUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[Obsolete("The IsGlobalPermissionDeniedOnUser method has been deprecated.")]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/IsGlobalPermissionDeniedOnUser", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/IsGlobalPermissionDeniedOnUserResponse")]
	bool IsGlobalPermissionDeniedOnUser(Guid globalPermissionUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[Obsolete("Remote calls to security bypass the caching mechanism.  Use the Security property on the context object instead.")]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/CheckUserProjectPermissions", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/CheckUserProjectPermissionsResponse")]
	bool[] CheckUserProjectPermissions(Guid projectUid, Guid[] categoryPermissionUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/CheckSubmittedStatusApprovals", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/CheckSubmittedStatusApprovalsResponse")]
	bool CheckSubmittedStatusApprovals(Guid projectUid, out int submittedCount, out int processingCount);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/RequestProgressInformation", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/RequestProgressInformationResponse")]
	bool RequestProgressInformation(Guid[] assignmentID, string message);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/QueueApplyStatusApprovalsForProject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/QueueApplyStatusApprovalsForProjectResponse")]
	void QueueApplyStatusApprovalsForProject(Guid jobID, Guid projectID, string comment);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/Ping", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/PingResponse")]
	void Ping();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/GetSupportedDataFormatVersions", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/GetSupportedDataFormatVersionsResponse")]
	short[] GetSupportedDataFormatVersions();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/IsMyFailedSaveJobBlockingCorrelation", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/IsMyFailedSaveJobBlockingCorrelationResponse")]
	bool IsMyFailedSaveJobBlockingCorrelation(Guid projectGuid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/GetQueuedJobStatus", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/GetQueuedJobStatusResponse")]
	QueueStatusDataSet GetQueuedJobStatus(Guid[] jobGuids, Guid[] correlationGuids, bool includeWaitTime);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/GetEGlobalProjectGuid", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/GetEGlobalProjectGuidResponse")]
	Guid GetEGlobalProjectGuid();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/GetWinProjInitializationData", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/GetWinProjInitializationDataResponse")]
	DataSet GetWinProjInitializationData();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/GetProjectLookupTableValues", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/GetProjectLookupTableValuesResponse")]
	WinProjProjectLookupTableValuesDataSet GetProjectLookupTableValues(int customFieldPropId, int lcid, DataStoreEnum dataStore, Guid sessionGuid, string sessionDescr);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/GetProposedJobWaitTime", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/GetProposedJobWaitTimeResponse")]
	int GetProposedJobWaitTime(QueueConstants.QueueMsgType messageType);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/GetAllProjects", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/GetAllProjectsResponse")]
	ProjectDataSet GetAllProjects(DataStoreEnum dataStore);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/GetProjectServerSettings", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/GetProjectServerSettingsResponse")]
	DataSet GetProjectServerSettings(Guid projGuid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/PreReadProject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/PreReadProjectResponse")]
	string PreReadProject(Guid projGuid, int projType, int datastore, bool checkout, bool isCheckedOutEglobal, Guid sessionGuid, string sessionDescr, uint flags, int lcid, short dataFormatVersion, string winprojBuildNumber, out bool isCheckedOut);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/ReadProjectCoreData", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/ReadProjectCoreDataResponse")]
	byte[][] ReadProjectCoreData(Guid projGuid, int projType, int datastore, string oldVersionStampStr, short dataFormatVersion, ushort[] containerIds, int lcid, Guid sessionGuid, string sessionDescr, bool isDataCompressed, string winprojBuildNumber, bool forceSendAll);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/ReadProjectNonCoreData", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/ReadProjectNonCoreDataResponse")]
	byte[][] ReadProjectNonCoreData(Guid projGuid, int projType, int datastore, string oldVersionStampStr, short dataFormatVersion, ushort[] containerIds, int lcid, Guid sessionGuid, string sessionDescr, bool isDataCompressed, string winprojBuildNumber, bool forceSendAll);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/CheckInProject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/CheckInProjectResponse")]
	void CheckInProject(Guid projGuid, Guid sessionGuid, string sessionDescr, Guid jobGuid, int projType);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/UpdateResources", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/UpdateResourcesResponse")]
	ResourceDataSet UpdateResources(ResourceDataSet rds, bool validateOnly, bool autoCheckIn, bool isMigration);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/SyncReportingDBWithGlobalData", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/SyncReportingDBWithGlobalDataResponse")]
	void SyncReportingDBWithGlobalData(ReportingDBSynchronizationPhase syncPhase);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/GetWinprojURLs", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/GetWinprojURLsResponse")]
	WinprojURLsDataSet GetWinprojURLs();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/PreSaveProject2", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/PreSaveProject2Response")]
	void PreSaveProject2(ref Guid projGuid, string projName, int projType, bool isNewProj, Guid sessionGuid, string sessionDescr, string oldVersionStampStr, bool overwriteProject, bool isResubmit, Guid winprojJobGuid, short dataFormatVersion, string winprojBuildNumber, out Guid jobGuid, out string newVersionStampStr, out int chunkSize);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/PostSaveProject2", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/PostSaveProject2Response")]
	void PostSaveProject2(Guid projGuid, string projName, int projType, bool isNewProj, Guid jobGuid, Guid sessionGuid, string sessionDescr, string newVersionStamp, int projFlags, Guid[] insertedProjects, bool overwriteProject, short dataFormatVersion, string winprojBuildNumber);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/SaveProject2", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/SaveProject2Response")]
	void SaveProject2(Guid projGuid, string projName, int projType, bool isNewProj, Guid jobGuid, Guid sessionGuid, string sessionDescr, bool isFirstPacket, bool isLastPacket, string newVersionStamp, short dataFormatVersion, bool isDataCompressed, byte[] projectData, string winprojBuildNumber);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/ReadEnterpriseResourceAndSRAData2", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/ReadEnterpriseResourceAndSRAData2Response")]
	byte[] ReadEnterpriseResourceAndSRAData2(Guid projGuid, short dataFormatVersion, Guid sessionGuid, string sessionDescr, bool isDataCompressed, int flags, string winprojBuildNumber, ref ResourceRevCountersDataSet resCounters, out Guid[] projGuidsNoPermission, out Guid[] resGuidsRolledOver);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/PreReadProject2", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/PreReadProject2Response")]
	PreReadProjectDataSet PreReadProject2(Guid projGuid, int projType, int datastore, bool checkout, bool isCheckedOutEglobal, Guid sessionGuid, string sessionDescr, uint flags, int lcid, short dataFormatVersion, string winprojBuildNumber);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/PostReadProject2", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/PostReadProject2Response")]
	void PostReadProject2(Guid projGuid, int projType, int datastore, Guid sessionGuid, string sessionDescr, short dataFormatVersion, string winprojBuildNumber);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/ReadProjectCoreData2", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/ReadProjectCoreData2Response")]
	byte[] ReadProjectCoreData2(Guid projGuid, int projType, int datastore, string oldVersionStampStr, short dataFormatVersion, ushort[] containerIds, int lcid, Guid sessionGuid, string sessionDescr, bool isDataCompressed, string winprojBuildNumber, bool forceSendAll);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/ReadProjectNonCoreData2", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/ReadProjectNonCoreData2Response")]
	byte[] ReadProjectNonCoreData2(Guid projGuid, int projType, int datastore, string oldVersionStampStr, short dataFormatVersion, ushort[] containerIds, int lcid, Guid sessionGuid, string sessionDescr, bool isDataCompressed, string winprojBuildNumber, bool forceSendAll);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/GetWinprojURLs2", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/GetWinprojURLs2Response")]
	WinprojURLsDataSet GetWinprojURLs2(bool SimpleUI);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/ReadProjectStatus", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/ReadProjectStatusResponse")]
	ProjectDataSet ReadProjectStatus(Guid projGuid, DataStoreEnum dataStore, string projName, int projType);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/CheckOutProject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/CheckOutProjectResponse")]
	void CheckOutProject(Guid projectUid, Guid sessionUid, string sessionDescription);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/ReadSchedulingContext", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/ReadSchedulingContextResponse")]
	ProjectContextDataSet ReadSchedulingContext(Guid[] projectUids, Guid[] resourceUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/QueueDeleteProjects", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/QueueDeleteProjectsResponse")]
	void QueueDeleteProjects(Guid jobUid, bool deleteWSS, Guid[] projectUids, bool deleteBoth);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/QueueRenameProject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/QueueRenameProjectResponse")]
	void QueueRenameProject(Guid jobUid, Guid sessionUid, Guid projectUid, string name);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/ReadWssData", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/ReadWssDataResponse")]
	ProjectWSSInfoDataSet ReadWssData(Guid projectUID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/GetWSSVServerURLs", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/GetWSSVServerURLsResponse")]
	string[] GetWSSVServerURLs();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/GetWSSVServerURL", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/GetWSSVServerURLResponse")]
	string GetWSSVServerURL(Guid wssServerUID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[Obsolete("The ReadWssSettings method has been deprecated. Use ReadWssSettingsForProject instead.")]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/ReadWssSettings", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/ReadWssSettingsResponse")]
	WssSettingsDataSet ReadWssSettings();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/ReadWssSettingsForProject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/ReadWssSettingsForProjectResponse")]
	WssSettingsDataSet ReadWssSettingsForProject(Guid projUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/CancelCorrelation", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/CancelCorrelationResponse")]
	void CancelCorrelation(Guid correlationUID, bool cancelSendIncompleteJobs);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/CheckOutProject2", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/CheckOutProject2Response")]
	void CheckOutProject2(Guid projectUid, Guid sessionUid, string sessionDescription, bool ignoreDocLibMpps);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/GetWinprojURLs3", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/GetWinprojURLs3Response")]
	WinprojURLsDataSet GetWinprojURLs3(bool simpleUI, Guid projdUid);
}
