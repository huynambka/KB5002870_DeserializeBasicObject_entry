using System;
using System.Data;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Webservice;

[WebServiceClass("WinProj")]
public interface IWinProj
{
	[BusinessObjectName("Admin")]
	[WinProjWebMethod("ValidateProjectWorkspacePath", "LogOn", IsReadOnlySafeMethod = true)]
	int ValidateProjectWorkspacePath(string wssWebUrl);

	[BusinessObjectName("Calendar")]
	[WinProjWebMethod("Checks in specified calendars", "CustomPermissions")]
	void CheckInCalendars(Guid[] array, bool force);

	[AuditInfo(/*Could not decode attribute arguments.*/)]
	[BusinessObjectName("Calendar")]
	[WinProjWebMethod("Reads the data for the given calendar", "ManageEnterpriseCalendars", IsReadOnlySafeMethod = true)]
	DataSet ReadCalendar(string calendarUniqueId, bool autoCheckOut);

	[BusinessObjectName("Calendar")]
	[InProcessInvocationRequiresSerialization]
	[WinProjWebMethod("Sets the data for the given calendar", "ManageEnterpriseCalendars")]
	void WriteCalendar(DataSet calendarTableDataSet, bool autoCheckIn);

	[BusinessObjectName("CustomFields")]
	[InProcessInvocationRequiresSerialization]
	[WinProjWebMethod("Can Create or Delete custom fields, as well as make certain modifications to existing custom fields", "ManageEnterpriseCustomFields")]
	void UpdateCustomFields(CustomFieldDataSet cfds, bool validateOnly, bool autoCheckIn);

	[BusinessObjectName("LookupTable")]
	[WinProjWebMethod("Checks out specified lookup tables", "ManageEnterpriseCustomFields")]
	void CheckOutLookupTables(Guid[] array);

	[BusinessObjectName("LookupTable")]
	[WinProjWebMethod("Checks in specified lookup tables", "CustomPermissions")]
	void CheckInLookupTables(Guid[] array, bool force);

	[BusinessObjectName("LookupTable")]
	[WinProjWebMethod("Allows Deletion of Entire Lookup Tables.", "ManageEnterpriseCustomFields")]
	void DeleteLookupTables(Guid[] ltGuids);

	[BusinessObjectName("LookupTable")]
	[InProcessInvocationRequiresSerialization]
	[WinProjWebMethod("Allows Creation, Updating and Deletion of LookupTables and their corresponding Code Masks.", "ManageEnterpriseCustomFields")]
	void UpdateLookupTables(LookupTableDataSet ltds, bool validateOnly, bool autoCheckIn, int language);

	[BusinessObjectName("ObjectLinkProvider")]
	[WinProjWebMethod("Gets all of the projects with provided deliverables.", "CustomPermissions", IsReadOnlySafeMethod = true)]
	string GetCommitmentProjects(Guid projectGuid, bool includeAllVisibleProjects);

	[BusinessObjectName("ObjectLinkProvider")]
	[WinProjWebMethod("ReadDeliverable", "CustomPermissions", IsReadOnlySafeMethod = true)]
	DataSet ReadDeliverable(Guid projectUid, Guid deliverableUid);

	[BusinessObjectName("ObjectLinkProvider")]
	[WinProjWebMethod("ReadProjectDeliverableSettings", "CustomPermissions", IsReadOnlySafeMethod = true)]
	DataSet ReadProjectDeliverableSettings(Guid projectUid);

	[BusinessObjectName("ObjectLinkProvider")]
	[WinProjWebMethod("ReadAllDeliverables", "CustomPermissions", IsReadOnlySafeMethod = true)]
	DataSet ReadAllDeliverables(Guid projectUid, long afterTimeStamp);

	[BusinessObjectName("ObjectLinkProvider")]
	[WinProjWebMethod("DeleteWebObjectLink deletes the link between two web objects", "CustomPermissions")]
	int DeleteWebObjectLink(Guid webObjectUid1, Guid webObjectUid2);

	[BusinessObjectName("ObjectLinkProvider")]
	[WinProjWebMethod("DeleteWebObject deletes not only the web object, but also severs any links to other web objects.", "CustomPermissions")]
	void DeleteWebObject(Guid webObjectUid);

	[BusinessObjectName("ObjectLinkProvider")]
	[WinProjWebMethod("UnlinkCommitmentFromProject", "CustomPermissions")]
	Guid UnlinkCommitmentFromProject(Guid projectUid, Guid commitmentGuid);

	[BusinessObjectName("ObjectLinkProvider")]
	[WinProjWebMethod("LinkWebObjectToProjectOrTask", "CustomPermissions")]
	Guid LinkWebObjectToProjectOrTask(Guid webObjectUid, Guid projectUid, Guid taskUid);

	[BusinessObjectName("ObjectLinkProvider")]
	[WinProjWebMethod("LinkCommitmentToProjectOrTask", "CustomPermissions")]
	Guid LinkCommitmentToProjectOrTask(Guid commitmentProjectUid, int commitmentTpId, Guid commitmentListName, Guid projectUid, Guid taskUid);

	[BusinessObjectName("Project")]
	[WinProjWebMethod("Returns int containing server tracking method information: (is locked) * 10 + (default method).", "LogOnToProjectServerFromProjectProfessional", IsReadOnlySafeMethod = true)]
	int GetServerTrackingMethodInfo();

	[BusinessObjectName("Project")]
	[WinProjWebMethod("Returns dataset containing WSS information of projects in the published store.", "CustomPermissions", IsReadOnlySafeMethod = true)]
	DataSet ReadProjectsWSSData();

	[BusinessObjectName("Project")]
	[WinProjWebMethod("Check a master/child relationship", "CustomPermissions", IsReadOnlySafeMethod = true)]
	ProjectRelationsDataSet CheckMaster(Guid masterprojectUid, Guid childprojectUid);

	[BusinessObjectName("Project", "QueuePublishWinProj")]
	[WinProjWebMethod("Put a publish message in the queue", "CustomPermissions")]
	ProjectRelationsDataSet QueuePublish(Guid jobUid, Guid projectUid, bool fullPublish, string WssURL);

	[BusinessObjectName("Resource")]
	[WinProjWebMethod("Returns a bare minimum list - just RES_UID, RES_TYPE, and RES_NAME - of those resources the user can assign", "CustomPermissions", IsReadOnlySafeMethod = true)]
	ResourceDataSet ListUserAssignableResources();

	[BusinessObjectName("Resource")]
	[WinProjWebMethod("Get resources matching the given array of resource names or resource guids.", "LogOnToProjectServerFromProjectProfessional", IsReadOnlySafeMethod = true)]
	DataSet GetMatchingResources(string[] resNames, Guid[] resGuids);

	[BusinessObjectName("Resource")]
	[WinProjWebMethod("Get enterprise resources and their availabilty for team builder", "CustomPermissions", IsReadOnlySafeMethod = true)]
	ResourceDataSet GetTeamBuilderEntResourcesAndAvailability(bool includeProposedBookings, bool getAvailability, string resName, int resTest, Guid[] customFieldGuids, int[] cfTests, string[] customFieldValues, int[] cfOps, int numResources, Guid projectUid, string filter, string projTeam, uint startDate, uint endDate);

	[BusinessObjectName("Resource")]
	[WinProjWebMethod("Converts RES_IDs to RES_UIDs", "LogOn", IsReadOnlySafeMethod = true)]
	Guid[] GetResourceUids(int[] resIDs);

	[BusinessObjectName("Resource")]
	[WinProjWebMethod("IsMemberOfGroup", "ManageUsersAndGroups", IsReadOnlySafeMethod = true)]
	bool IsMemberOfGroup(Guid groupGuid);

	[BusinessObjectName("Resource")]
	[Obsolete("No longer used")]
	[WinProjWebMethod("SetUserNTAccount", "CustomPermissions")]
	void SetUserNTAccount(Guid resGuid, string ntAccount);

	[BusinessObjectName("Resource")]
	[WinProjWebMethod("Checks out specified resources", "CustomPermissions")]
	void CheckOutResources(Guid[] array);

	[BusinessObjectName("Resource")]
	[WinProjWebMethod("Checks in specified resources", "CustomPermissions")]
	void CheckInResources(Guid[] array, bool force);

	[BusinessObjectName("Security")]
	[Obsolete("Remote calls to security bypass the caching mechanism.  Use the Security property on the context object instead.")]
	[WinProjWebMethod("Check if the current user has a given global permission", "LogOn", IsReadOnlySafeMethod = true)]
	bool CheckUserGlobalPermission(Guid globalPermissionUid);

	[BusinessObjectName("Security")]
	[Obsolete("The IsGlobalPermissionDeniedOnUser method has been deprecated.")]
	[WinProjWebMethod("Check if a given global permission is explicitly denied on the current user", "LogOn", IsReadOnlySafeMethod = true)]
	bool IsGlobalPermissionDeniedOnUser(Guid globalPermissionUid);

	[BusinessObjectName("Security")]
	[Obsolete("Remote calls to security bypass the caching mechanism.  Use the Security property on the context object instead.")]
	[WinProjWebMethod("Check if the current user has a list of given project permissions for the given project", "LogOn", IsReadOnlySafeMethod = true)]
	bool[] CheckUserProjectPermissions(Guid projectUid, Guid[] categoryPermissionUids);

	[BusinessObjectName("Statusing")]
	[WinProjWebMethod("Check to see if there are submitted updates for a project.", "ViewApprovals", IsReadOnlySafeMethod = true)]
	bool CheckSubmittedStatusApprovals(Guid projectUid, out int submittedCount, out int processingCount);

	[BusinessObjectName("Statusing")]
	[WinProjWebMethod("Request progress information for published assignments.", "ViewApprovals", IsReadOnlySafeMethod = true)]
	bool RequestProgressInformation(Guid[] assignmentID, string message);

	[BusinessObjectName("Statusing")]
	[WinProjWebMethod("Apply accepted/rejected status updates for a project to the draft store.", "CustomPermissions")]
	void QueueApplyStatusApprovalsForProject(Guid jobID, Guid projectID, string comment);

	[WinProjWebMethod("Ping the server to see if it is alive", "LogOn", IsReadOnlySafeMethod = true)]
	void Ping();

	[WinProjWebMethod("GetSupportedDataFormatVersions", "LogOnToProjectServerFromProjectProfessional", IsReadOnlySafeMethod = true)]
	short[] GetSupportedDataFormatVersions();

	[WinProjWebMethod("IsMyFailedSaveJobBlockingCorrelation", "CustomPermissions", IsReadOnlySafeMethod = true)]
	bool IsMyFailedSaveJobBlockingCorrelation(Guid projectGuid);

	[WinProjWebMethod("GetQueuedJobStatus", "CustomPermissions", IsReadOnlySafeMethod = true)]
	QueueStatusDataSet GetQueuedJobStatus(Guid[] jobGuids, Guid[] correlationGuids, bool includeWaitTime);

	[WinProjWebMethod("GetEGlobalProjectGuid", "LogOnToProjectServerFromProjectProfessional", IsReadOnlySafeMethod = true)]
	Guid GetEGlobalProjectGuid();

	[WinProjWebMethod("Gets the winproj initialization data", "LogOnToProjectServerFromProjectProfessional", IsReadOnlySafeMethod = true)]
	DataSet GetWinProjInitializationData();

	[WinProjWebMethod("GetProjectLookupTableValues", "LogOnToProjectServerFromProjectProfessional", IsReadOnlySafeMethod = true)]
	WinProjProjectLookupTableValuesDataSet GetProjectLookupTableValues(int customFieldPropId, int lcid, DataStoreEnum dataStore, Guid sessionGuid, string sessionDescr);

	[WinProjWebMethod("GetProposedJobWaitTime", "LogOn", IsReadOnlySafeMethod = true)]
	int GetProposedJobWaitTime(QueueConstants.QueueMsgType messageType);

	[WinProjWebMethod("Gets projects for winproj file open dialog", "ViewProjectCenter", IsReadOnlySafeMethod = true)]
	ProjectDataSet GetAllProjects(DataStoreEnum dataStore);

	[WinProjWebMethod("ReadProjectSettings", "LogOnToProjectServerFromProjectProfessional", IsReadOnlySafeMethod = true)]
	DataSet GetProjectServerSettings(Guid projGuid);

	[WinProjWebMethod("PreReadProject", "CustomPermissions", IsReadOnlySafeMethod = true)]
	string PreReadProject(Guid projGuid, int projType, int datastore, bool checkout, bool isCheckedOutEglobal, Guid sessionGuid, string sessionDescr, uint flags, int lcid, short dataFormatVersion, string winprojBuildNumber, out bool isCheckedOut);

	[AuditInfo(/*Could not decode attribute arguments.*/)]
	[WinProjWebMethod("ReadProjectCoreData", "CustomPermissions", IsReadOnlySafeMethod = true)]
	byte[][] ReadProjectCoreData(Guid projGuid, int projType, int datastore, string oldVersionStampStr, short dataFormatVersion, ushort[] containerIds, int lcid, Guid sessionGuid, string sessionDescr, bool isDataCompressed, string winprojBuildNumber, bool forceSendAll);

	[WinProjWebMethod("ReadProjectNonCoreData", "CustomPermissions", IsReadOnlySafeMethod = true)]
	byte[][] ReadProjectNonCoreData(Guid projGuid, int projType, int datastore, string oldVersionStampStr, short dataFormatVersion, ushort[] containerIds, int lcid, Guid sessionGuid, string sessionDescr, bool isDataCompressed, string winprojBuildNumber, bool forceSendAll);

	[WinProjWebMethod("Check in a project", "CustomPermissions")]
	void CheckInProject(Guid projGuid, Guid sessionGuid, string sessionDescr, Guid jobGuid, int projType);

	[InProcessInvocationRequiresSerialization]
	[WinProjWebMethod("Allows updating and deleting existing resources/users, as well as creation of new ones.", "CustomPermissions")]
	ResourceDataSet UpdateResources(ResourceDataSet rds, bool validateOnly, bool autoCheckIn, bool isMigration);

	[WinProjWebMethod("SyncReportingDBWithGlobalData", false, new string[] { "ManageEnterpriseCustomFields", "ManageUsersAndGroups" })]
	void SyncReportingDBWithGlobalData(ReportingDBSynchronizationPhase syncPhase);

	[WinProjWebMethod("Gets the URLs for the collaborate menu", "LogOnToProjectServerFromProjectProfessional", IsReadOnlySafeMethod = true)]
	WinprojURLsDataSet GetWinprojURLs();

	[WinProjWebMethod("Pre Save Project", "CustomPermissions")]
	void PreSaveProject2(ref Guid projGuid, string projName, int projType, bool isNewProj, Guid sessionGuid, string sessionDescr, string oldVersionStampStr, bool overwriteProject, bool isResubmit, Guid winprojJobGuid, short dataFormatVersion, string winprojBuildNumber, out Guid jobGuid, out string newVersionStampStr, out int chunkSize);

	[WinProjWebMethod("Post Save Project", "CustomPermissions")]
	void PostSaveProject2(Guid projGuid, string projName, int projType, bool isNewProj, Guid jobGuid, Guid sessionGuid, string sessionDescr, string newVersionStamp, int projFlags, Guid[] insertedProjects, bool overwriteProject, short dataFormatVersion, string winprojBuildNumber);

	[WinProjWebMethod("Save Project", "CustomPermissions")]
	void SaveProject2(Guid projGuid, string projName, int projType, bool isNewProj, Guid jobGuid, Guid sessionGuid, string sessionDescr, bool isFirstPacket, bool isLastPacket, string newVersionStamp, short dataFormatVersion, bool isDataCompressed, byte[] projectData, string winprojBuildNumber);

	[WinProjWebMethod("ReadEnterpriseResourceAndSRAData", "CustomPermissions", IsReadOnlySafeMethod = true)]
	byte[] ReadEnterpriseResourceAndSRAData2(Guid projGuid, short dataFormatVersion, Guid sessionGuid, string sessionDescr, bool isDataCompressed, int flags, string winprojBuildNumber, ref ResourceRevCountersDataSet resCounters, out Guid[] projGuidsNoPermission, out Guid[] resGuidsRolledOver);

	[WinProjWebMethod("PreReadProject", "CustomPermissions", IsReadOnlySafeMethod = true)]
	PreReadProjectDataSet PreReadProject2(Guid projGuid, int projType, int datastore, bool checkout, bool isCheckedOutEglobal, Guid sessionGuid, string sessionDescr, uint flags, int lcid, short dataFormatVersion, string winprojBuildNumber);

	[WinProjWebMethod("PostReadProject", "CustomPermissions", IsReadOnlySafeMethod = true)]
	void PostReadProject2(Guid projGuid, int projType, int datastore, Guid sessionGuid, string sessionDescr, short dataFormatVersion, string winprojBuildNumber);

	[AuditInfo(/*Could not decode attribute arguments.*/)]
	[WinProjWebMethod("ReadProjectCoreData", "CustomPermissions", IsReadOnlySafeMethod = true)]
	byte[] ReadProjectCoreData2(Guid projGuid, int projType, int datastore, string oldVersionStampStr, short dataFormatVersion, ushort[] containerIds, int lcid, Guid sessionGuid, string sessionDescr, bool isDataCompressed, string winprojBuildNumber, bool forceSendAll);

	[WinProjWebMethod("ReadProjectNonCoreData", "CustomPermissions", IsReadOnlySafeMethod = true)]
	byte[] ReadProjectNonCoreData2(Guid projGuid, int projType, int datastore, string oldVersionStampStr, short dataFormatVersion, ushort[] containerIds, int lcid, Guid sessionGuid, string sessionDescr, bool isDataCompressed, string winprojBuildNumber, bool forceSendAll);

	[WinProjWebMethod("Gets the URLs for the collaborate menu", "LogOnToProjectServerFromProjectProfessional", IsReadOnlySafeMethod = true)]
	WinprojURLsDataSet GetWinprojURLs2(bool SimpleUI);

	[BusinessObjectName("WinProj")]
	[WinProjWebMethod("Gets the project status", "CustomPermissions", IsReadOnlySafeMethod = true)]
	ProjectDataSet ReadProjectStatus(Guid projGuid, DataStoreEnum dataStore, string projName, int projType);

	[BusinessObjectName("Project")]
	[WinProjWebMethod("Check out project.", "CustomPermissions")]
	void CheckOutProject(Guid projectUid, Guid sessionUid, string sessionDescription);

	[BusinessObjectName("Project")]
	[WinProjWebMethod("Determine the context based on a set of projects and resources.", "CustomPermissions", IsReadOnlySafeMethod = true)]
	ProjectContextDataSet ReadSchedulingContext(Guid[] projectUids, Guid[] resourceUids);

	[BusinessObjectName("Project")]
	[WinProjWebMethod("Deletes the specified projects", "CustomPermissions")]
	void QueueDeleteProjects(Guid jobUid, bool deleteWSS, Guid[] projectUids, bool deleteBoth);

	[BusinessObjectName("Project")]
	[WinProjWebMethod("Rename project.", "CustomPermissions")]
	void QueueRenameProject(Guid jobUid, Guid sessionUid, Guid projectUid, string name);

	[BusinessObjectName("Admin")]
	[WinProjWebMethod("ReadWssData", "CustomPermissions", IsReadOnlySafeMethod = true)]
	ProjectWSSInfoDataSet ReadWssData(Guid projectUID);

	[BusinessObjectName("Admin")]
	[WinProjWebMethod("Get list of WSS servers", "LogOn", IsReadOnlySafeMethod = true)]
	string[] GetWSSVServerURLs();

	[BusinessObjectName("Admin")]
	[WinProjWebMethod("Get URL of WSS server by its guid", "LogOn", IsReadOnlySafeMethod = true)]
	string GetWSSVServerURL(Guid wssServerUID);

	[BusinessObjectName("Admin", "ReadWssSettingsWinProj")]
	[Obsolete("The ReadWssSettings method has been deprecated. Use ReadWssSettingsForProject instead.")]
	[WinProjWebMethod("Call returns default EPT settings for Project Site settings", "LogOn", IsReadOnlySafeMethod = true)]
	WssSettingsDataSet ReadWssSettings();

	[BusinessObjectName("Admin", "ReadWssSettingsWinProj")]
	[WinProjWebMethod("Call returns selected project's EPT settings for Project Site settings", "LogOn", IsReadOnlySafeMethod = true)]
	WssSettingsDataSet ReadWssSettingsForProject(Guid projUid);

	[BusinessObjectName("QueueSystem")]
	[WinProjWebMethod("CancelCorrelation", "LogOn")]
	void CancelCorrelation(Guid correlationUID, bool cancelSendIncompleteJobs);

	[BusinessObjectName("Project")]
	[WinProjWebMethod("Check out project.", "CustomPermissions")]
	void CheckOutProject2(Guid projectUid, Guid sessionUid, string sessionDescription, bool ignoreDocLibMpps);

	[WinProjWebMethod("Gets the URLs for the collaborate menu", "LogOnToProjectServerFromProjectProfessional", IsReadOnlySafeMethod = true)]
	WinprojURLsDataSet GetWinprojURLs3(bool simpleUI, Guid projdUid);
}
