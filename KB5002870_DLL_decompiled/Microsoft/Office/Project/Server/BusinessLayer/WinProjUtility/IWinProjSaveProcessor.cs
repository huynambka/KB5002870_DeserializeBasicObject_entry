using System;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;

internal interface IWinProjSaveProcessor
{
	void FailIfNotCheckedOut(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid);

	void StartProjectSave(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid, decimal winprojProjectVersion);

	void SetProjectName(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid);

	void AcquireWriteLock(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid, bool getPendingLock);

	void UpdateWriteLock(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid);

	void ReleaseWriteLock(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid);

	void AddRow(Row row, bool transactional);

	void AddItem(SProcCommand item, bool transactional);

	void NewBatch(DataStoreEnum store);

	void FireSwpProjectSaveFinish(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid);

	void FlushChanges(string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid);

	void StartEnterpriseGlobalProjectUpdate(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid, Guid backupProjGuid, DateTime backupDate, decimal winprojProjectVersion);

	void FinishEnterpriseGlobalProjectUpdate(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid);

	void ProcessCustomFieldValuesContainer(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid, byte[] cntrBytes, short dataFormatVersion, string winprojBuildNumber);

	void FireProjectSavedEvent(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid);

	void FireProjectCreatedEvent(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid);

	void FinishProjectSave(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid, int projFlags, decimal winprojProjectVersion);

	void FixupAssignmentTrackingMode(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid);

	void DeleteOldProjectCustomFields(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid);

	void DeleteOldProjectLookupTables(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid);

	void DeleteOldProjectLookupTableStructures(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid);

	void DeleteOldProjectLookupTableMasks(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid);

	void DeleteOldProjectProjectCustomFieldValues(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid);

	void DeleteOldTaskCustomFieldValues(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid);

	void DeleteOldAssignmentCustomFieldValues(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid);

	void DeleteOldProjectResourceCustomFieldValues(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid);

	void DeleteOldProjectAssignmentBaselines(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid);

	void DeleteOldProjectTaskBaselines(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid);

	void DeleteOldProjectResourceBaselines(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid);

	void DeleteOldProjectAssignments(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid);

	void DeleteOldProjectLinks(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid);

	void DeleteOldProjectResources(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid);

	void DeleteOldProjectTasks(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid);

	void DeleteOldProjectCalendars(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid);

	void DeleteOldProjectFrontEnds(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid);

	void FixupProjectHierarchies(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid);

	void FixupInsertedProjectTypes(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid);

	void UpdateProjectIdentifier(Guid projGuid, string projIdentifier, DataStoreEnum store);

	void RollupStaleFlagsToMaster(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid);

	void UpdateGhostTasksStaleFlags(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid);

	void ValidateProjectData(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid);

	void BreakLinkFromTaskListToDocLibMpp(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid);
}
