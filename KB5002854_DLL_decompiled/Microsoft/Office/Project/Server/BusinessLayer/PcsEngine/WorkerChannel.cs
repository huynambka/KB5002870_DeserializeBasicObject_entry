using System;
using System.Collections.Generic;
using System.ServiceModel;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

internal class WorkerChannel : IWorkerChannel, IPCSPipe, IDisposable
{
	private IPCSPipe _channel;

	private CommunicationObjectCloseWrapper _channelCloseWrapper;

	private bool _disposed;

	public WorkerChannel(IPCSPipe channel)
	{
		_channel = channel;
		_channelCloseWrapper = new CommunicationObjectCloseWrapper((ICommunicationObject)_channel);
	}

	public UpdateResult ApplyChange(Guid ulsCorrelation, BaseChange change, int changeNumber)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "WorkerChannel");
		return _channel.ApplyChange(ulsCorrelation, change, changeNumber);
	}

	public void CaptureViewState(Guid ulsCorrelation)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "WorkerChannel");
		_channel.CaptureViewState(ulsCorrelation);
	}

	public IEnumerable<Guid> CheckMissingRequiredCustomFields(Guid ulsCorrelation)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "WorkerChannel");
		return _channel.CheckMissingRequiredCustomFields(ulsCorrelation);
	}

	public void Close(Guid ulsCorrelation)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "WorkerChannel");
		_channel.Close(ulsCorrelation);
	}

	public void CreateEnterpriseResource(Guid ulsCorrelation, Guid[] resGuids, EntResourceData resData, int changeNumber)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "WorkerChannel");
		_channel.CreateEnterpriseResource(ulsCorrelation, resGuids, resData, changeNumber);
	}

	public UpdateResult DelegateAssignment(Guid ulsCorrelation, Guid assignmentUid, uint dtFrom, Guid newResourceUid, Guid newAssignmenUid, Guid submitterUid, int changeNumber)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "WorkerChannel");
		return _channel.DelegateAssignment(ulsCorrelation, assignmentUid, dtFrom, newResourceUid, newAssignmenUid, submitterUid, changeNumber);
	}

	public UpdateResult EndBatchOperation(Guid ulsCorrelation)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "WorkerChannel");
		return _channel.EndBatchOperation(ulsCorrelation);
	}

	public ICollection<TaskAssignmentInfo> GetAssignmentInfo(Guid ulsCorrelation)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "WorkerChannel");
		return _channel.GetAssignmentInfo(ulsCorrelation);
	}

	public BaselineData GetBaselineData(Guid ulsCorrelation)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "WorkerChannel");
		return _channel.GetBaselineData(ulsCorrelation);
	}

	public ChangesResult GetChanges(Guid ulsCorrelation, uint sinceChangeNumber)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "WorkerChannel");
		return _channel.GetChanges(ulsCorrelation, sinceChangeNumber);
	}

	public ProjectData GetProjectCustomFieldData(Guid ulsCorrelation, Guid[] keys, uint[] pids)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "WorkerChannel");
		return _channel.GetProjectCustomFieldData(ulsCorrelation, keys, pids);
	}

	public ProjectData GetProjectData(Guid ulsCorrelation, GetProjectDataInfo projectInfo)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "WorkerChannel");
		return _channel.GetProjectData(ulsCorrelation, projectInfo);
	}

	public string GetProjectVersion(Guid ulsCorrelation, Guid projUid)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "WorkerChannel");
		return _channel.GetProjectVersion(ulsCorrelation, projUid);
	}

	public void GetSaveChunk(Guid ulsCorrelation, out byte[] data, out bool fMoreChunks)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "WorkerChannel");
		_channel.GetSaveChunk(ulsCorrelation, out data, out fMoreChunks);
	}

	public SaveInfo GetSaveInfo2(Guid ulsCorrelation)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "WorkerChannel");
		return _channel.GetSaveInfo2(ulsCorrelation);
	}

	public void SetSaveArgs(Guid ulsCorrelation, SaveArgs saveArgs)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "WorkerChannel");
		_channel.SetSaveArgs(ulsCorrelation, saveArgs);
	}

	public WorkerStatus GetWorkerStatus(Guid ulsCorrelation)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "WorkerChannel");
		return _channel.GetWorkerStatus(ulsCorrelation);
	}

	public bool[] HasEnterpriseResources(Guid ulsCorrelation, Guid[] resGuids)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "WorkerChannel");
		return _channel.HasEnterpriseResources(ulsCorrelation, resGuids);
	}

	public void Init(Guid ulsCorrelation, Guid sessionGuid, bool fBCM, string cacheLocation, uint timeoutPeriodInMilliseconds, Guid globalGuid, string username, Guid userId, int ulsLogWatchLevel)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "WorkerChannel");
		_channel.Init(ulsCorrelation, sessionGuid, fBCM, cacheLocation, timeoutPeriodInMilliseconds, globalGuid, username, userId, ulsLogWatchLevel);
	}

	public void Initialize(Guid ulsCorrelation, SessionSettings sessionSettings)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "WorkerChannel");
		_channel.Initialize(ulsCorrelation, sessionSettings);
	}

	public bool IsDocumentDirty(Guid ulsCorrelation, bool clearUndoStack)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "WorkerChannel");
		return _channel.IsDocumentDirty(ulsCorrelation, clearUndoStack);
	}

	public EntResourceRequest LoadProject(Guid ulsCorrelation, Guid projUid, string projectName, bool isOldVersion, ProjectAdminSettings adminSettings)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "WorkerChannel");
		return _channel.LoadProject(ulsCorrelation, projUid, projectName, isOldVersion, adminSettings);
	}

	public void Redo(Guid ulsCorrelation, int changeNumber)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "WorkerChannel");
		_channel.Redo(ulsCorrelation, changeNumber);
	}

	public void RestoreViewState(Guid ulsCorrelation)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "WorkerChannel");
		_channel.RestoreViewState(ulsCorrelation);
	}

	public void Save(Guid ulsCorrelation, Guid jobGuid, string newVersion, int chunkSize)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "WorkerChannel");
		_channel.Save(ulsCorrelation, jobGuid, newVersion, chunkSize);
	}

	public FormulaRecalcRequest SetCustomFieldFormulaDependencies(Guid ulsCorrelation, FormulaCustomFieldData depData)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "WorkerChannel");
		return _channel.SetCustomFieldFormulaDependencies(ulsCorrelation, depData);
	}

	public void SetCustomFieldFormulaResults(Guid ulsCorrelation, FormulaRecalcResult formulaResults, int changeNumber)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "WorkerChannel");
		_channel.SetCustomFieldFormulaResults(ulsCorrelation, formulaResults, changeNumber);
	}

	public void SetEntResourceInformation(Guid ulsCorrelation, EntResourceData data)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "WorkerChannel");
		_channel.SetEntResourceInformation(ulsCorrelation, data);
	}

	public UpdateResult SetOrClearBaseline(Guid ulsCorrelation, int baselineNum, bool fClear, int changeNumber)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "WorkerChannel");
		return _channel.SetOrClearBaseline(ulsCorrelation, baselineNum, fClear, changeNumber);
	}

	public void SetProjectData(Guid ulsCorrelation, Guid projUid, int projType, byte[] coreData, byte[] nonCoreData, string serverVersion, bool canSaveProtectedBaseline)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "WorkerChannel");
		_channel.SetProjectData(ulsCorrelation, projUid, projType, coreData, nonCoreData, serverVersion, canSaveProtectedBaseline);
	}

	public void SetViewColumns(Guid ulsCorrelation, uint[] pids)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "WorkerChannel");
		_channel.SetViewColumns(ulsCorrelation, pids);
	}

	public void SetWorkerInRecoveryMode(Guid ulsCorrelation)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "WorkerChannel");
		_channel.SetWorkerInRecoveryMode(ulsCorrelation);
	}

	public void SetWorkerReAssigned(Guid ulsCorrelation)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "WorkerChannel");
		_channel.SetWorkerReAssigned(ulsCorrelation);
	}

	public void StartBatchOperation(Guid ulsCorrelation, int changeNumber)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "WorkerChannel");
		_channel.StartBatchOperation(ulsCorrelation, changeNumber);
	}

	public void SyncTaskHierarchy(Guid ulsCorrelation, TaskHierarchyInfo hierarchyInfo, int changeNumber)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "WorkerChannel");
		_channel.SyncTaskHierarchy(ulsCorrelation, hierarchyInfo, changeNumber);
	}

	public void Undo(Guid ulsCorrelation, int changeNumber)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "WorkerChannel");
		_channel.Undo(ulsCorrelation, changeNumber);
	}

	public void WorkerGeneratesChangeNumbers(Guid ulsCorrelation)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "WorkerChannel");
		_channel.WorkerGeneratesChangeNumbers(ulsCorrelation);
	}

	public void LoadProjectFile(Guid ulsCorrelation, string filename)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "WorkerChannel");
		_channel.LoadProjectFile(ulsCorrelation, filename);
	}

	private void Dispose(bool disposing)
	{
		if (!_disposed)
		{
			_disposed = true;
			if (disposing)
			{
				PSUtility.SafeDispose(ref _channelCloseWrapper);
			}
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}
}
