using System;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;

internal class WinProjSynchronousSaveProcessor : IWinProjSaveProcessor
{
	private WinProjTraceContext _wpTraceContext;

	private DBChangeBatch _batch;

	private ChunkSerializer _serializer;

	internal WinProjSynchronousSaveProcessor(WinProjTraceContext wpTraceContext)
	{
		_batch = new DBChangeBatch();
		_wpTraceContext = wpTraceContext;
	}

	public void FailIfNotCheckedOut(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid)
	{
		ProjectMain.VerifyProjectCheckedOut(_wpTraceContext.Context, userGuid, projGuid, sessionGuid, store, ignoreUser: false, ignoreSession: false);
		if (_wpTraceContext.Context.Error.HasErrors)
		{
			PSErrorID lastError = _wpTraceContext.Context.Error.LastError;
			throw new WinProjException(_wpTraceContext, lastError.ToString(), lastError);
		}
	}

	public void StartProjectSave(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid, decimal winprojProjectVersion)
	{
		WinProjDal winProjDal = WinProjUtility.GetWinProjDal(_wpTraceContext, store);
		winProjDal.StartProjectSave(projGuid, modDate, revRank, modRevCounter);
	}

	public void SetProjectName(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid)
	{
		WinProjDal winProjDal = WinProjUtility.GetWinProjDal(_wpTraceContext, store);
		winProjDal.SetProjectName(projGuid, projName);
	}

	public void AcquireWriteLock(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid, bool getPendingLock)
	{
		Project project = new Project(_wpTraceContext.Context);
		project.AcquireWriteLock(projGuid, userGuid, sessionGuid, getPendingLock, store, ignoreCheckout: false);
	}

	public void UpdateWriteLock(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid)
	{
		Project project = new Project(_wpTraceContext.Context);
		project.UpdateWriteLock(projGuid, userGuid, sessionGuid, store, ignoreCheckout: false);
	}

	public void ReleaseWriteLock(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid)
	{
		Project project = new Project(_wpTraceContext.Context);
		project.ReleaseWriteLock(projGuid, userGuid, sessionGuid, store, ignoreCheckout: false);
	}

	public void AddRow(Row row, bool transactional)
	{
		_batch.AddRow(row, transactional);
	}

	public void AddItem(SProcCommand item, bool transactional)
	{
		_batch.AddItem(item, transactional);
	}

	public void NewBatch(DataStoreEnum store)
	{
		if (_serializer == null)
		{
			_serializer = new ChunkSerializer(_wpTraceContext, store, _wpTraceContext.ProjectGuid);
		}
		_batch.RunBatch(_serializer);
	}

	public void FlushChanges(string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid)
	{
		NewBatch(store);
		if (_serializer != null)
		{
			_serializer.FlushTVPChanges();
		}
	}

	public void StartEnterpriseGlobalProjectUpdate(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid, Guid backupProjGuid, DateTime backupDate, decimal winprojProjectVersion)
	{
		PSErrorID pSErrorID = _wpTraceContext.Context.Dal.Operational.WinProj.StartEnterpriseGlobalProjectUpdate(backupProjGuid, backupDate, revRank, modRevCounter, winprojProjectVersion);
		if (pSErrorID != PSErrorID.NoError)
		{
			throw new WinProjException(_wpTraceContext, "StartUpdateStatus", pSErrorID);
		}
	}

	public void FinishEnterpriseGlobalProjectUpdate(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid)
	{
		_wpTraceContext.Context.Dal.Operational.WinProj.FinishEnterpriseGlobalProjectUpdate(projGuid, revRank, modRevCounter, modDate, isNewProject);
		Admin admin = new Admin(_wpTraceContext.Context);
		Project project = new Project(_wpTraceContext.Context);
		Guid enterpriseGlobalProjectUID = project.GetEnterpriseGlobalProjectUID();
		string projectCurrency = _wpTraceContext.Context.Dal.Operational.Admin.GetProjectCurrency(enterpriseGlobalProjectUID);
		if (!string.IsNullOrEmpty(projectCurrency))
		{
			admin.SetServerCurrencyInWebAdmin(projectCurrency);
		}
	}

	public void ProcessCustomFieldValuesContainer(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid, byte[] cntrBytes, short dataFormatVersion, string winprojBuildNumber)
	{
		Project project = new Project(_wpTraceContext.Context);
		project.UpdateWriteLock(projGuid, userGuid, sessionGuid, store, ignoreCheckout: false);
		CustomFieldValues customFieldValues = new CustomFieldValues(_wpTraceContext);
		customFieldValues.ProcessCustomFieldValues(projGuid, projName, store, jobGuid, modDate, revRank, modRevCounter, cntrBytes, projType, sessionGuid, userGuid, sessionDescription, isNewProject, projectOwnerGuid, dataFormatVersion, winprojBuildNumber);
	}

	public void FireProjectSavedEvent(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid)
	{
		WinProjUtility.FireProjectSavedEvent(_wpTraceContext, projGuid, projName);
	}

	public void FireProjectCreatedEvent(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid)
	{
		WinProjUtility.FireProjectCreatedEvent(_wpTraceContext, projGuid, projName);
	}

	public void FinishProjectSave(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid, int projFlags, decimal winprojProjectVersion)
	{
		WinProjUtility.FinishProjectSave(_wpTraceContext, projGuid, projName, store, projType, projFlags, revRank, modRevCounter, modDate, isOverwriteSave, winprojProjectVersion);
	}

	public void FixupAssignmentTrackingMode(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid)
	{
		WinProjUtility.FixupAssignmentTrackingMode(_wpTraceContext, projGuid, store, modRevCounter, modDate);
	}

	public void DeleteOldProjectCustomFields(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid)
	{
		WinProjDal winProjDal = WinProjUtility.GetWinProjDal(_wpTraceContext, store);
		winProjDal.DeleteOldProjectCustomFields(projGuid, modDate, modRevCounter);
	}

	public void DeleteOldProjectLookupTables(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid)
	{
		WinProjDal winProjDal = WinProjUtility.GetWinProjDal(_wpTraceContext, store);
		winProjDal.DeleteOldProjectLookupTables(projGuid, modDate, modRevCounter);
	}

	public void DeleteOldProjectLookupTableStructures(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid)
	{
		WinProjDal winProjDal = WinProjUtility.GetWinProjDal(_wpTraceContext, store);
		winProjDal.DeleteOldProjectLookupTableStructures(projGuid, modDate, modRevCounter);
	}

	public void DeleteOldProjectLookupTableMasks(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid)
	{
		WinProjDal winProjDal = WinProjUtility.GetWinProjDal(_wpTraceContext, store);
		winProjDal.DeleteOldProjectLookupTableMasks(projGuid, modDate, modRevCounter);
	}

	public void DeleteOldProjectProjectCustomFieldValues(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid)
	{
		WinProjDal winProjDal = WinProjUtility.GetWinProjDal(_wpTraceContext, store);
		winProjDal.DeleteOldProjectProjectCustomFieldValues(projGuid, modDate, modRevCounter);
	}

	public void DeleteOldTaskCustomFieldValues(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid)
	{
		WinProjDal winProjDal = WinProjUtility.GetWinProjDal(_wpTraceContext, store);
		winProjDal.DeleteOldTaskCustomFieldValues(projGuid, modDate, modRevCounter);
	}

	public void DeleteOldAssignmentCustomFieldValues(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid)
	{
		WinProjDal winProjDal = WinProjUtility.GetWinProjDal(_wpTraceContext, store);
		winProjDal.DeleteOldAssignmentCustomFieldValues(projGuid, modDate, modRevCounter);
	}

	public void DeleteOldProjectResourceCustomFieldValues(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid)
	{
		WinProjDal winProjDal = WinProjUtility.GetWinProjDal(_wpTraceContext, store);
		winProjDal.DeleteOldProjectResourceCustomFieldValues(projGuid, modDate, modRevCounter);
	}

	public void DeleteOldProjectAssignmentBaselines(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid)
	{
		WinProjDal winProjDal = WinProjUtility.GetWinProjDal(_wpTraceContext, store);
		winProjDal.DeleteOldProjectAssignmentBaselines(projGuid, modDate, modRevCounter);
	}

	public void DeleteOldProjectTaskBaselines(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid)
	{
		WinProjDal winProjDal = WinProjUtility.GetWinProjDal(_wpTraceContext, store);
		winProjDal.DeleteOldProjectTaskBaselines(projGuid, modDate, modRevCounter);
	}

	public void DeleteOldProjectResourceBaselines(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid)
	{
		WinProjDal winProjDal = WinProjUtility.GetWinProjDal(_wpTraceContext, store);
		winProjDal.DeleteOldProjectResourceBaselines(projGuid, modDate, modRevCounter);
	}

	public void DeleteOldProjectAssignments(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid)
	{
		WinProjDal winProjDal = WinProjUtility.GetWinProjDal(_wpTraceContext, store);
		winProjDal.DeleteOldProjectAssignments(projGuid, modDate, modRevCounter);
	}

	public void DeleteOldProjectLinks(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid)
	{
		WinProjDal winProjDal = WinProjUtility.GetWinProjDal(_wpTraceContext, store);
		winProjDal.DeleteOldProjectLinks(projGuid, modDate, modRevCounter);
	}

	public void DeleteOldProjectResources(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid)
	{
		WinProjDal winProjDal = WinProjUtility.GetWinProjDal(_wpTraceContext, store);
		winProjDal.DeleteOldProjectResources(projGuid, modDate, modRevCounter);
	}

	public void DeleteOldProjectTasks(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid)
	{
		WinProjDal winProjDal = WinProjUtility.GetWinProjDal(_wpTraceContext, store);
		winProjDal.DeleteOldProjectTasks(projGuid, modDate, modRevCounter);
	}

	public void DeleteOldProjectCalendars(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid)
	{
		WinProjDal winProjDal = WinProjUtility.GetWinProjDal(_wpTraceContext, store);
		winProjDal.DeleteOldProjectCalendars(projGuid, modDate, modRevCounter);
	}

	public void DeleteOldProjectFrontEnds(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid)
	{
		WinProjDal winProjDal = WinProjUtility.GetWinProjDal(_wpTraceContext, store);
		winProjDal.DeleteOldProjectFrontEnds(projGuid, modDate, modRevCounter);
	}

	public void FixupProjectHierarchies(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid)
	{
		WinProjDal winProjDal = WinProjUtility.GetWinProjDal(_wpTraceContext, store);
		winProjDal.FixupProjectHierarchies(projGuid, modDate, modRevCounter);
	}

	public void FixupInsertedProjectTypes(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid)
	{
		WinProjDal winProjDal = WinProjUtility.GetWinProjDal(_wpTraceContext, store);
		winProjDal.FixupInsertedProjectTypes(projGuid);
	}

	public void UpdateProjectIdentifier(Guid projGuid, string projIdentifier, DataStoreEnum store)
	{
		WinProjDal winProjDal = WinProjUtility.GetWinProjDal(_wpTraceContext, store);
		winProjDal.UpdateProjectIdentifier(projGuid, projIdentifier);
	}

	public void RollupStaleFlagsToMaster(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid)
	{
		WinProjDal winProjDal = WinProjUtility.GetWinProjDal(_wpTraceContext, store);
		winProjDal.RollupStaleFlagsToMaster(projGuid);
	}

	public void UpdateGhostTasksStaleFlags(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid)
	{
		WinProjUtility.UpdateGhostTasksStaleFlags(_wpTraceContext, projGuid, store);
	}

	public void ValidateProjectData(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid)
	{
		WinProjUtility.ValidateProjectData(_wpTraceContext, projGuid, store, modRevCounter);
	}

	public void FireSwpProjectSaveFinish(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid)
	{
		WinProjUtility.FireSwpProjectSaveFinish(_wpTraceContext, projGuid);
	}

	public void BreakLinkFromTaskListToDocLibMpp(Guid projGuid, string projName, DataStoreEnum store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid)
	{
		Project.TryRunActionWithProjectWorkspaceWeb(_wpTraceContext.Context, projGuid, delegate(SPWeb web)
		{
			AdminProjectSiteAllocator.BreakLinkFromTaskListToDocLibMpp(web);
		});
	}
}
