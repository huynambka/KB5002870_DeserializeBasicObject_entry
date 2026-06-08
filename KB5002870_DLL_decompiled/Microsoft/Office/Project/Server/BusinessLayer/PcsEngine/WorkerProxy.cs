using System;
using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

internal class WorkerProxy : IPCSPipe
{
	private readonly IWorkerChannelFactory _workerChannelFactory;

	public WorkerProxy(IWorkerChannelFactory workerChannelFactory)
	{
		if (workerChannelFactory == null)
		{
			throw new ArgumentNullException("workerChannelFactory");
		}
		_workerChannelFactory = workerChannelFactory;
	}

	public UpdateResult ApplyChange(Guid ulsCorrelation, BaseChange change, int changeNumber)
	{
		using IWorkerChannel workerChannel = _workerChannelFactory.CreateChannel();
		return workerChannel.ApplyChange(ulsCorrelation, change, changeNumber);
	}

	public void CaptureViewState(Guid ulsCorrelation)
	{
		using IWorkerChannel workerChannel = _workerChannelFactory.CreateChannel();
		workerChannel.CaptureViewState(ulsCorrelation);
	}

	public IEnumerable<Guid> CheckMissingRequiredCustomFields(Guid ulsCorrelation)
	{
		using IWorkerChannel workerChannel = _workerChannelFactory.CreateChannel();
		return workerChannel.CheckMissingRequiredCustomFields(ulsCorrelation);
	}

	public void Close(Guid ulsCorrelation)
	{
		using IWorkerChannel workerChannel = _workerChannelFactory.CreateChannel();
		workerChannel.Close(ulsCorrelation);
	}

	public void CreateEnterpriseResource(Guid ulsCorrelation, Guid[] resGuids, EntResourceData resData, int changeNumber)
	{
		using IWorkerChannel workerChannel = _workerChannelFactory.CreateChannel();
		workerChannel.CreateEnterpriseResource(ulsCorrelation, resGuids, resData, changeNumber);
	}

	public UpdateResult DelegateAssignment(Guid ulsCorrelation, Guid assignmentUid, uint dtFrom, Guid newResourceUid, Guid newAssignmenUid, Guid submitterUid, int changeNumber)
	{
		using IWorkerChannel workerChannel = _workerChannelFactory.CreateChannel();
		return workerChannel.DelegateAssignment(ulsCorrelation, assignmentUid, dtFrom, newResourceUid, newAssignmenUid, submitterUid, changeNumber);
	}

	public UpdateResult EndBatchOperation(Guid ulsCorrelation)
	{
		using IWorkerChannel workerChannel = _workerChannelFactory.CreateChannel();
		return workerChannel.EndBatchOperation(ulsCorrelation);
	}

	public ICollection<TaskAssignmentInfo> GetAssignmentInfo(Guid ulsCorrelation)
	{
		using IWorkerChannel workerChannel = _workerChannelFactory.CreateChannel();
		return workerChannel.GetAssignmentInfo(ulsCorrelation);
	}

	public BaselineData GetBaselineData(Guid ulsCorrelation)
	{
		using IWorkerChannel workerChannel = _workerChannelFactory.CreateChannel();
		return workerChannel.GetBaselineData(ulsCorrelation);
	}

	public ChangesResult GetChanges(Guid ulsCorrelation, uint sinceChangeNumber)
	{
		using IWorkerChannel workerChannel = _workerChannelFactory.CreateChannel();
		return workerChannel.GetChanges(ulsCorrelation, sinceChangeNumber);
	}

	public ProjectData GetProjectCustomFieldData(Guid ulsCorrelation, Guid[] keys, uint[] pids)
	{
		using IWorkerChannel workerChannel = _workerChannelFactory.CreateChannel();
		return workerChannel.GetProjectCustomFieldData(ulsCorrelation, keys, pids);
	}

	public ProjectData GetProjectData(Guid ulsCorrelation, GetProjectDataInfo projectInfo)
	{
		using IWorkerChannel workerChannel = _workerChannelFactory.CreateChannel();
		return workerChannel.GetProjectData(ulsCorrelation, projectInfo);
	}

	public string GetProjectVersion(Guid ulsCorrelation, Guid projUid)
	{
		using IWorkerChannel workerChannel = _workerChannelFactory.CreateChannel();
		return workerChannel.GetProjectVersion(ulsCorrelation, projUid);
	}

	public void GetSaveChunk(Guid ulsCorrelation, out byte[] data, out bool fMoreChunks)
	{
		using IWorkerChannel workerChannel = _workerChannelFactory.CreateChannel();
		workerChannel.GetSaveChunk(ulsCorrelation, out data, out fMoreChunks);
	}

	public SaveInfo GetSaveInfo2(Guid ulsCorrelation)
	{
		using IWorkerChannel workerChannel = _workerChannelFactory.CreateChannel();
		return workerChannel.GetSaveInfo2(ulsCorrelation);
	}

	public void SetSaveArgs(Guid ulsCorrelation, SaveArgs saveArgs)
	{
		using IWorkerChannel workerChannel = _workerChannelFactory.CreateChannel();
		workerChannel.SetSaveArgs(ulsCorrelation, saveArgs);
	}

	public WorkerStatus GetWorkerStatus(Guid ulsCorrelation)
	{
		using IWorkerChannel workerChannel = _workerChannelFactory.CreateChannel();
		return workerChannel.GetWorkerStatus(ulsCorrelation);
	}

	public bool[] HasEnterpriseResources(Guid ulsCorrelation, Guid[] resGuids)
	{
		using IWorkerChannel workerChannel = _workerChannelFactory.CreateChannel();
		return workerChannel.HasEnterpriseResources(ulsCorrelation, resGuids);
	}

	public void Init(Guid ulsCorrelation, Guid sessionGuid, bool fBCM, string cacheLocation, uint timeoutPeriodInMilliseconds, Guid globalGuid, string username, Guid userId, int ulsLogWatchLevel)
	{
		using IWorkerChannel workerChannel = _workerChannelFactory.CreateChannel();
		workerChannel.Init(ulsCorrelation, sessionGuid, fBCM, cacheLocation, timeoutPeriodInMilliseconds, globalGuid, username, userId, ulsLogWatchLevel);
	}

	public void Initialize(Guid ulsCorrelation, SessionSettings sessionSettings)
	{
		using IWorkerChannel workerChannel = _workerChannelFactory.CreateChannel();
		workerChannel.Initialize(ulsCorrelation, sessionSettings);
	}

	public bool IsDocumentDirty(Guid ulsCorrelation, bool clearUndoStack)
	{
		using IWorkerChannel workerChannel = _workerChannelFactory.CreateChannel();
		return workerChannel.IsDocumentDirty(ulsCorrelation, clearUndoStack);
	}

	public EntResourceRequest LoadProject(Guid ulsCorrelation, Guid projUid, string projectName, bool isOldVersion, ProjectAdminSettings adminSettings)
	{
		using IWorkerChannel workerChannel = _workerChannelFactory.CreateChannel();
		return workerChannel.LoadProject(ulsCorrelation, projUid, projectName, isOldVersion, adminSettings);
	}

	public void Redo(Guid ulsCorrelation, int changeNumber)
	{
		using IWorkerChannel workerChannel = _workerChannelFactory.CreateChannel();
		workerChannel.Redo(ulsCorrelation, changeNumber);
	}

	public void RestoreViewState(Guid ulsCorrelation)
	{
		using IWorkerChannel workerChannel = _workerChannelFactory.CreateChannel();
		workerChannel.RestoreViewState(ulsCorrelation);
	}

	public void Save(Guid ulsCorrelation, Guid jobGuid, string newVersion, int chunkSize)
	{
		using IWorkerChannel workerChannel = _workerChannelFactory.CreateChannel();
		workerChannel.Save(ulsCorrelation, jobGuid, newVersion, chunkSize);
	}

	public FormulaRecalcRequest SetCustomFieldFormulaDependencies(Guid ulsCorrelation, FormulaCustomFieldData depData)
	{
		using IWorkerChannel workerChannel = _workerChannelFactory.CreateChannel();
		return workerChannel.SetCustomFieldFormulaDependencies(ulsCorrelation, depData);
	}

	public void SetCustomFieldFormulaResults(Guid ulsCorrelation, FormulaRecalcResult formulaResults, int changeNumber)
	{
		using IWorkerChannel workerChannel = _workerChannelFactory.CreateChannel();
		workerChannel.SetCustomFieldFormulaResults(ulsCorrelation, formulaResults, changeNumber);
	}

	public void SetEntResourceInformation(Guid ulsCorrelation, EntResourceData data)
	{
		using IWorkerChannel workerChannel = _workerChannelFactory.CreateChannel();
		workerChannel.SetEntResourceInformation(ulsCorrelation, data);
	}

	public UpdateResult SetOrClearBaseline(Guid ulsCorrelation, int baselineNum, bool fClear, int changeNumber)
	{
		using IWorkerChannel workerChannel = _workerChannelFactory.CreateChannel();
		return workerChannel.SetOrClearBaseline(ulsCorrelation, baselineNum, fClear, changeNumber);
	}

	public void SetProjectData(Guid ulsCorrelation, Guid projUid, int projType, byte[] coreData, byte[] nonCoreData, string serverVersion, bool canSaveProtectedBaseline)
	{
		using IWorkerChannel workerChannel = _workerChannelFactory.CreateChannel();
		workerChannel.SetProjectData(ulsCorrelation, projUid, projType, coreData, nonCoreData, serverVersion, canSaveProtectedBaseline);
	}

	public void SetViewColumns(Guid ulsCorrelation, uint[] pids)
	{
		using IWorkerChannel workerChannel = _workerChannelFactory.CreateChannel();
		workerChannel.SetViewColumns(ulsCorrelation, pids);
	}

	public void SetWorkerInRecoveryMode(Guid ulsCorrelation)
	{
		using IWorkerChannel workerChannel = _workerChannelFactory.CreateChannel();
		workerChannel.SetWorkerInRecoveryMode(ulsCorrelation);
	}

	public void SetWorkerReAssigned(Guid ulsCorrelation)
	{
		using IWorkerChannel workerChannel = _workerChannelFactory.CreateChannel();
		workerChannel.SetWorkerReAssigned(ulsCorrelation);
	}

	public void StartBatchOperation(Guid ulsCorrelation, int changeNumber)
	{
		using IWorkerChannel workerChannel = _workerChannelFactory.CreateChannel();
		workerChannel.StartBatchOperation(ulsCorrelation, changeNumber);
	}

	public void SyncTaskHierarchy(Guid ulsCorrelation, TaskHierarchyInfo hierarchyInfo, int changeNumber)
	{
		using IWorkerChannel workerChannel = _workerChannelFactory.CreateChannel();
		workerChannel.SyncTaskHierarchy(ulsCorrelation, hierarchyInfo, changeNumber);
	}

	public void Undo(Guid ulsCorrelation, int changeNumber)
	{
		using IWorkerChannel workerChannel = _workerChannelFactory.CreateChannel();
		workerChannel.Undo(ulsCorrelation, changeNumber);
	}

	public void WorkerGeneratesChangeNumbers(Guid ulsCorrelation)
	{
		using IWorkerChannel workerChannel = _workerChannelFactory.CreateChannel();
		workerChannel.WorkerGeneratesChangeNumbers(ulsCorrelation);
	}

	public void LoadProjectFile(Guid ulsCorrelation, string filename)
	{
		using IWorkerChannel workerChannel = _workerChannelFactory.CreateChannel();
		workerChannel.LoadProjectFile(ulsCorrelation, filename);
	}
}
