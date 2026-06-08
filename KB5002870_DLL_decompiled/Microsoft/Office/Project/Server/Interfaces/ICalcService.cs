using System;
using System.Collections.Generic;
using System.ServiceModel;
using Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;
using Microsoft.Office.Project.Server.Errors;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Interfaces;

[ServiceContract(Namespace = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/", Name = "CalcService")]
internal interface ICalcService
{
	[FaultContract(typeof(CalcServiceFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/OpenProjectRemappedProject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/OpenProjectRemappedProjectResponse")]
	string OpenProjectRemappedProject(CalcServiceCallState callState, Guid realProjectGuid, Guid remappedProjectGuid, ref EngineSessionState sessionState, EngineSessionType sessionType, ref PSError psError, bool clearUndoStack = true);

	[FaultContract(typeof(CalcServiceFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/OpenProjectRemappedProjectWithViewSelection", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/OpenProjectRemappedProjectWithViewSelectionResponse")]
	string OpenProjectRemappedProjectWithViewSelection(CalcServiceCallState callState, Guid realProjectGuid, Guid remappedProjectGuid, GetProjectDataInfo getProjectInfo, ref EngineSessionState sessionState, EngineSessionType sessionType, ref PSError psError, bool clearUndoStack = true);

	[FaultContract(typeof(CalcServiceFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/OpenProjectForUpdate", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/OpenProjectForUpdateResponse")]
	string OpenProjectForUpdate(CalcServiceCallState callState, Guid projectUid, EngineSessionType sessionType, ref EngineSessionState sessionState, ref PSError psError);

	[FaultContract(typeof(CalcServiceFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/SaveProject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/SaveProjectResponse")]
	void SaveProject(CalcServiceCallState callState, string sessionIdToken, Guid jobGuid, Guid sessionGuid, bool saveSync, ref EngineSessionState sessionState, ref PSError psError);

	[FaultContract(typeof(CalcServiceFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/CloseProject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/CloseProjectResponse")]
	void CloseProject(CalcServiceCallState callState, string sessionIdToken, Guid projectUid, ref EngineSessionState sessionState, ref PSError psError);

	[FaultContract(typeof(CalcServiceFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/ForceCloseProjectActiveSession", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/ForceCloseProjectActiveSessionResponse")]
	void ForceCloseProjectActiveSession(CalcServiceCallState callState, Guid projectUid, ref PSError psError);

	[FaultContract(typeof(CalcServiceFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/GetProjectActiveSession", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/GetProjectActiveSessionResponse")]
	string GetProjectActiveSession(CalcServiceCallState callState, Guid projectGuid, ref PSError psError);

	[FaultContract(typeof(CalcServiceFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/IsPCSSessionValid", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/IsPCSSessionValidResponse")]
	bool IsPCSSessionValid(CalcServiceCallState callState, string sessionIdToken, ref PSError psError);

	[FaultContract(typeof(CalcServiceFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/ClearSessionIfInactive", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/ClearSessionIfInactiveResponse")]
	bool ClearSessionIfInactive(CalcServiceCallState callState, string sessionIdToken, ref PSError psError);

	[FaultContract(typeof(CalcServiceFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/LoadEnterpriseResources", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/LoadEnterpriseResourcesResponse")]
	void LoadEnterpriseResources(CalcServiceCallState callState, string sessionIdToken, Guid[] resourceGuids, int changeNumber, ref PSError psError);

	[FaultContract(typeof(CalcServiceFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/Undo", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/UndoResponse")]
	void Undo(CalcServiceCallState callState, string sessionIdToken, int changeNumber, ref PSError psError);

	[FaultContract(typeof(CalcServiceFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/Redo", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/RedoResponse")]
	void Redo(CalcServiceCallState callState, string sessionIdToken, int changeNumber, ref PSError psError);

	[FaultContract(typeof(CalcServiceFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/SetBaseline", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/SetBaselineResponse")]
	UpdateResult SetBaseline(CalcServiceCallState callState, string sessionIdToken, int baselineNum, int changeNumber, ref PSError psError);

	[FaultContract(typeof(CalcServiceFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/ClearBaseline", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/ClearBaselineResponse")]
	UpdateResult ClearBaseline(CalcServiceCallState callState, string sessionIdToken, int baselineNum, int changeNumber, ref PSError psError);

	[FaultContract(typeof(CalcServiceFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/UpdateData", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/UpdateDataResponse")]
	UpdateResult ApplyChange(CalcServiceCallState callState, string sessionIdToken, EntityType entityType, Guid entityGuid, BaseChange dataChanges, int changeNumber, ref PSError psError);

	[FaultContract(typeof(CalcServiceFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/SetFormulaCustomFieldResults", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/SetFormulaCustomFieldResultsResponse")]
	void SetFormulaCustomFieldResults(CalcServiceCallState callState, string sessionIdToken, List<SingleDataChange> listOfChanges, int changeNumber, ref PSError psError);

	[FaultContract(typeof(CalcServiceFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/DelegateAssignment", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/DelegateAssignmentResponse")]
	UpdateResult DelegateAssignment(CalcServiceCallState callState, string sessionToken, Guid assignmentUid, uint dtFrom, Guid newResourceUid, Guid newAssignmenUid, Guid submitterUid, int changeNumber, ref PSError psError);

	[FaultContract(typeof(CalcServiceFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/SyncTaskHierarchy", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/SyncTaskHierarchyResponse")]
	void SyncTaskHierarchy(CalcServiceCallState callState, string sessionIdToken, TaskHierarchyInfo hierarchyInfo, int changeNumber, ref PSError psError);

	[FaultContract(typeof(CalcServiceFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/StartBatchOperation", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/StartBatchOperationResponse")]
	void StartBatchOperation(CalcServiceCallState callState, string sessionIdToken, int changeNumber, ref PSError psError);

	[FaultContract(typeof(CalcServiceFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/EndBatchOperation", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/EndBatchOperationResponse")]
	UpdateResult EndBatchOperation(CalcServiceCallState callState, string sessionIdToken, ref PSError psError);

	[FaultContract(typeof(CalcServiceFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/UpdateProject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/UpdateProjectResponse")]
	void UpdateProject(CalcServiceCallState callState, string sessionIdToken, ProjectDataSet dataSet, Guid sessionUid, bool inVisibilitySyncMode, bool skipEventHandlers, bool skipPostSSPUpdate, ref ProjectDataSet sspChanges, ref PSError psError);

	[FaultContract(typeof(CalcServiceFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/ReadProjectData", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/ReadProjectDataResponse")]
	ProjectData ReadProjectData(CalcServiceCallState callState, string sessionIdToken, GetProjectDataInfo projectInfo, ref PSError psError);

	[FaultContract(typeof(CalcServiceFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/ReadProjectCustomFieldData", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/ReadProjectCustomFieldDataResponse")]
	ProjectData ReadProjectCustomFieldData(CalcServiceCallState callState, string sessionIdToken, Guid[] keys, int[] pids, EntityType viewType, ref PSError psError);

	[FaultContract(typeof(CalcServiceFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/CaptureViewState", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/ReadProjectDataResponse")]
	void CaptureViewState(CalcServiceCallState callState, string sessionIdToken, ref PSError psError);

	[FaultContract(typeof(CalcServiceFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/RestoreViewState", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/ReadProjectDataResponse")]
	void RestoreViewState(CalcServiceCallState callState, string sessionIdToken, ref PSError psError);

	[FaultContract(typeof(CalcServiceFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/GetAssignmentInfo", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/GetAssignmentInfoResponse")]
	IEnumerable<TaskAssignmentInfo> GetAssignmentInfo(CalcServiceCallState callState, string sessionIdToken, ref PSError psError);

	[FaultContract(typeof(CalcServiceFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/GetBaselineData", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/GetBaselineDataResponse")]
	BaselineData GetBaselineData(CalcServiceCallState callState, string sessionIdToken, ref PSError psError);

	[FaultContract(typeof(CalcServiceFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/CheckMissingRequiredCustomFields", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/CheckMissingRequiredCustomFieldsResponse")]
	Guid[] CheckMissingRequiredCustomFields(CalcServiceCallState callState, string sessionIdToken, ref PSError psError);

	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/GetAllActiveWorkers", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/GetAllActiveWorkersResponse")]
	PcsWorkerData[] GetAllActiveWorkers();

	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/SetWorkerInRecoveryMode", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/SetWorkerInRecoveryModeResponse")]
	void SetWorkerInRecoveryMode(Guid siteUid, Guid projectUid);

	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/GetWorkerActiveSession", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/GetWorkerActiveSessionResponse")]
	PcsWorkerData GetWorkerActiveSession(Guid workerUid);

	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/GetWorkerActiveSessionForProject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/GetWorkerActiveSessionForProjectResponse")]
	PcsWorkerData GetWorkerActiveSessionForProject(Guid siteUid, Guid projectGuid);

	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/DeleteWorkerCache", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/DeleteWorkerCacheResponse")]
	void DeleteWorkerCache(Guid siteUid, Guid projUid);

	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/GetTimedOutWorkers", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/GetTimedOutWorkers")]
	PcsWorkerData[] GetTimedOutWorkers();

	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/GetAssignedWorkersData", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/GetAssignedWorkersData")]
	PcsWorkerData[] GetAssignedWorkersData();

	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/SetWorkerGeneratesChangeNumbers", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/SetWorkerGeneratesChangeNumbers")]
	void SetWorkerGeneratesChangeNumbers(CalcServiceCallState callState, string sessionIdToken);

	[FaultContract(typeof(GetChangesFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/GetChanges", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/GetChanges")]
	ChangesResult GetChanges(CalcServiceCallState callState, string sessionIdToken, uint revision);

	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/SetViewColumns", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CalcService/SetViewColumns")]
	void SetViewColumns(CalcServiceCallState callState, string sessionIdToken, uint[] columns);
}
