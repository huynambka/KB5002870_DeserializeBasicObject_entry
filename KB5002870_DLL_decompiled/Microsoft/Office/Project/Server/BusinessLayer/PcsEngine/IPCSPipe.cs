using System;
using System.Collections.Generic;
using System.ServiceModel;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[ServiceContract]
public interface IPCSPipe
{
	[OperationContract]
	void Init(Guid ulsCorrelation, Guid sessionGuid, bool fBCM, string cacheLocation, uint timeoutPeriodInMilliseconds, Guid globalGuid, string username, Guid userId, int ulsLogWatchLevel);

	[OperationContract]
	void Initialize(Guid ulsCorrelation, SessionSettings sessionSettings);

	[OperationContract]
	WorkerStatus GetWorkerStatus(Guid ulsCorrelation);

	[OperationContract]
	bool IsDocumentDirty(Guid ulsCorrelation, bool clearUndoStack);

	[OperationContract]
	void SetWorkerInRecoveryMode(Guid ulsCorrelation);

	[OperationContract]
	void SetWorkerReAssigned(Guid ulsCorrelation);

	[OperationContract]
	void WorkerGeneratesChangeNumbers(Guid ulsCorrelation);

	[OperationContract]
	void SetViewColumns(Guid ulsCorrelation, uint[] pids);

	[OperationContract]
	void CaptureViewState(Guid ulsCorrelation);

	[OperationContract]
	void RestoreViewState(Guid ulsCorrelation);

	[OperationContract]
	void Close(Guid ulsCorrelation);

	[OperationContract]
	ProjectData GetProjectData(Guid ulsCorrelation, GetProjectDataInfo projectInfo);

	[OperationContract]
	ProjectData GetProjectCustomFieldData(Guid ulsCorrelation, Guid[] keys, uint[] pids);

	[OperationContract]
	ICollection<TaskAssignmentInfo> GetAssignmentInfo(Guid ulsCorrelation);

	[OperationContract]
	BaselineData GetBaselineData(Guid ulsCorrelation);

	[OperationContract]
	string GetProjectVersion(Guid ulsCorrelation, Guid projUid);

	[OperationContract]
	IEnumerable<Guid> CheckMissingRequiredCustomFields(Guid ulsCorrelation);

	[FaultContract(typeof(EditingFault))]
	[OperationContract]
	UpdateResult ApplyChange(Guid ulsCorrelation, BaseChange change, int changeNumber);

	[FaultContract(typeof(GetChangesFault))]
	[OperationContract]
	ChangesResult GetChanges(Guid ulsCorrelation, uint sinceChangeNumber);

	[OperationContract]
	void StartBatchOperation(Guid ulsCorrelation, int changeNumber);

	[OperationContract]
	UpdateResult EndBatchOperation(Guid ulsCorrelation);

	[OperationContract]
	UpdateResult SetOrClearBaseline(Guid ulsCorrelation, int baselineNum, bool fClear, int changeNumber);

	[OperationContract]
	void Undo(Guid ulsCorrelation, int changeNumber);

	[OperationContract]
	void Redo(Guid ulsCorrelation, int changeNumber);

	[OperationContract]
	FormulaRecalcRequest SetCustomFieldFormulaDependencies(Guid ulsCorrelation, FormulaCustomFieldData depData);

	[OperationContract]
	void SetCustomFieldFormulaResults(Guid ulsCorrelation, FormulaRecalcResult formulaResults, int changeNumber);

	[OperationContract]
	void SyncTaskHierarchy(Guid ulsCorrelation, TaskHierarchyInfo hierarchyInfo, int changeNumber);

	[OperationContract]
	UpdateResult DelegateAssignment(Guid ulsCorrelation, Guid assignmentUid, uint dtFrom, Guid newResourceUid, Guid newAssignmenUid, Guid submitterUid, int changeNumber);

	[OperationContract]
	SaveInfo GetSaveInfo2(Guid ulsCorrelation);

	[OperationContract]
	void SetSaveArgs(Guid ulsCorrelation, SaveArgs saveArgs);

	[OperationContract]
	void Save(Guid ulsCorrelation, Guid jobGuid, string newVersion, int chunkSize);

	[OperationContract]
	void GetSaveChunk(Guid ulsCorrelation, out byte[] data, out bool fMoreChunks);

	[OperationContract]
	void SetProjectData(Guid ulsCorrelation, Guid projUid, int projType, byte[] coreData, byte[] nonCoreData, string serverVersion, bool canSaveProtectedBaseline);

	[OperationContract]
	EntResourceRequest LoadProject(Guid ulsCorrelation, Guid projUid, string projectName, bool isOldVersion, ProjectAdminSettings projectAdminSettings);

	[OperationContract]
	void SetEntResourceInformation(Guid ulsCorrelation, EntResourceData data);

	[OperationContract]
	void CreateEnterpriseResource(Guid ulsCorrelation, Guid[] resGuids, EntResourceData resData, int changeNumber);

	[OperationContract]
	bool[] HasEnterpriseResources(Guid ulsCorrelation, Guid[] resGuids);

	[OperationContract]
	void LoadProjectFile(Guid ulsCorrelation, string filename);
}
