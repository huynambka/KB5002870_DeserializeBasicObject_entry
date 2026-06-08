using System;
using System.Collections.Generic;
using System.ServiceModel;
using System.ServiceModel.Description;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;
using Microsoft.Office.Project.Server.Errors;
using Microsoft.Office.Project.Server.Interfaces;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Services;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class CalcServiceProxy : IDisposable
{
	private delegate void CalcServiceOperation(ICalcService client);

	private delegate T CalcServiceOperation<T>(ICalcService client);

	private delegate void CalcServiceOperation2(ICalcService client, ref PSError psError);

	private delegate T CalcServiceOperation2<T>(ICalcService client, ref PSError psError);

	private delegate void CalcServiceOperation3(ICalcService client, ref PSError psError, ref EngineSessionState sessionState);

	private delegate T CalcServiceOperation3<T>(ICalcService client, ref PSError psError, ref EngineSessionState sessionState);

	private static Lazy<ChannelFactory<ICalcService>> s_channelFactory = new Lazy<ChannelFactory<ICalcService>>(delegate
	{
		ChannelFactory<ICalcService> channelFactory = ServiceWCFUtility.CreateChannelFactoryForServiceCalls<ICalcService>("Calc", CalcServiceManager.CreateCalcServiceChannelCustomBinding(ProjectCalcService.Local.Settings.ResponseSizeLimits, ProjectCalcService.Local.Settings.RequestTimeLimits, SecurityMode.Transport), new IEndpointBehavior[1] { ContextInfoWithClaimsHeaderTransportBehavior.GetInstance() });
		foreach (OperationDescription operation in channelFactory.Endpoint.Contract.Operations)
		{
			DataContractSerializerOperationBehavior dataContractSerializerOperationBehavior = operation.Behaviors.Find<DataContractSerializerOperationBehavior>();
			if (dataContractSerializerOperationBehavior != null)
			{
				dataContractSerializerOperationBehavior.MaxItemsInObjectGraph = int.MaxValue;
			}
		}
		return channelFactory;
	});

	private static EndpointIdentity s_endpointIdentity = ServiceWCFUtility.CreateEndpointIdentityForService(((SPWindowsService)ProjectCalcService.Local).ProcessIdentity);

	private IPlatformContext _context;

	private ICalcService _client;

	private IDisposable _withContextInfoWithClaimsHeaderMonitor;

	public static void WarmUp()
	{
		_ = s_channelFactory.Value;
	}

	public static CalcServiceProxy GetInstance(IPlatformContext context, string pcsSessionToken)
	{
		Guid? pcsServerId = null;
		if (!string.IsNullOrWhiteSpace(pcsSessionToken) && string.CompareOrdinal(pcsSessionToken, PcsSessionInfo.SessionIdForInitialView) != 0)
		{
			pcsServerId = new PcsSessionInfo(pcsSessionToken).ServerUid;
		}
		return GetInstance(context, pcsServerId);
	}

	public static CalcServiceProxy GetInstance(IPlatformContext context, Guid? pcsServerId)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		return new CalcServiceProxy(context, ServiceWCFUtility.GetClientChannelForService("Calc", s_channelFactory.Value, s_endpointIdentity, ProjectCalcService.Local.Settings.NetTcpPort, pcsServerId));
	}

	private CalcServiceProxy(IPlatformContext context, ICalcService client)
	{
		_context = context;
		_client = client;
		_withContextInfoWithClaimsHeaderMonitor = ContextInfoWithClaimsHeaderTransportBehavior.WithContextInfoWithClaims(context.ContextInfo, context.EncodedClaims, (IClientChannel)client);
	}

	private CalcServiceCallState GetCallState()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		CalcServiceCallState calcServiceCallState = new CalcServiceCallState();
		calcServiceCallState.CallingUserUid = _context.ResId;
		calcServiceCallState.SiteUid = _context.Site.ID;
		calcServiceCallState.UrlZone = _context.UrlZone;
		return calcServiceCallState;
	}

	public string OpenProjectRemappedProject(Guid realProjectGuid, Guid remappedProjectGuid, ref EngineSessionState sessionState, EngineSessionType sessionType, bool clearUndoStack = true)
	{
		string text = RunCalcServiceOperation(delegate(ICalcService client, ref PSError localPsError, ref EngineSessionState localSessionState)
		{
			return client.OpenProjectRemappedProject(GetCallState(), realProjectGuid, remappedProjectGuid, ref localSessionState, sessionType, ref localPsError, clearUndoStack);
		}, ref sessionState, "OpenProjectRemappedProject");
		if (text == null)
		{
			return string.Empty;
		}
		return text;
	}

	public string OpenProjectRemappedProjectWithViewSelection(Guid realProjectGuid, Guid remappedProjectGuid, GetProjectDataInfo getProjectInfo, ref EngineSessionState sessionState, EngineSessionType sessionType, bool clearUndoStack = true)
	{
		string text = RunCalcServiceOperation(delegate(ICalcService client, ref PSError localPsError, ref EngineSessionState localSessionState)
		{
			return client.OpenProjectRemappedProjectWithViewSelection(GetCallState(), realProjectGuid, remappedProjectGuid, getProjectInfo, ref localSessionState, sessionType, ref localPsError, clearUndoStack);
		}, ref sessionState, "OpenProjectRemappedProjectWithViewSelection");
		if (text == null)
		{
			return string.Empty;
		}
		return text;
	}

	public string OpenProjectForUpdate(Guid projectUid, ref EngineSessionState sessionState, EngineSessionType sessionType)
	{
		string text = RunCalcServiceOperation(delegate(ICalcService client, ref PSError localPsError, ref EngineSessionState localSessionState)
		{
			return client.OpenProjectForUpdate(GetCallState(), projectUid, sessionType, ref localSessionState, ref localPsError);
		}, ref sessionState, "OpenProjectForUpdate");
		if (text == null)
		{
			return string.Empty;
		}
		return text;
	}

	public void SaveProject(string sessionIdToken, Guid jobGuid, Guid sessionGuid, bool saveSync, ref EngineSessionState sessionState)
	{
		RunCalcServiceOperation(delegate(ICalcService client, ref PSError localPsError, ref EngineSessionState localSessionState)
		{
			client.SaveProject(GetCallState(), sessionIdToken, jobGuid, sessionGuid, saveSync, ref localSessionState, ref localPsError);
		}, ref sessionState, "SaveProject");
	}

	public void CloseProject(string sessionIdToken, Guid projectUid, ref EngineSessionState sessionState)
	{
		RunCalcServiceOperation(delegate(ICalcService client, ref PSError localPsError, ref EngineSessionState localSessionState)
		{
			client.CloseProject(GetCallState(), sessionIdToken, projectUid, ref localSessionState, ref localPsError);
		}, ref sessionState, "CloseProject");
	}

	public void ForceCloseProjectActiveSession(Guid projectUid)
	{
		RunCalcServiceOperation(delegate(ICalcService client, ref PSError localPsError)
		{
			client.ForceCloseProjectActiveSession(GetCallState(), projectUid, ref localPsError);
		}, "ForceCloseProjectActiveSession");
	}

	public string GetProjectActiveSession(Guid projectGuid)
	{
		string text = RunCalcServiceOperation(delegate(ICalcService client, ref PSError localPsError)
		{
			return client.GetProjectActiveSession(GetCallState(), projectGuid, ref localPsError);
		}, "GetProjectActiveSession");
		if (text == null)
		{
			return string.Empty;
		}
		return text;
	}

	public bool IsPCSSessionValid(string sessionIdToken)
	{
		return RunCalcServiceOperation(delegate(ICalcService client, ref PSError localPsError)
		{
			return client.IsPCSSessionValid(GetCallState(), sessionIdToken, ref localPsError);
		}, "IsPCSSessionValid");
	}

	public bool ClearSessionIfInactive(string sessionIdToken)
	{
		return RunCalcServiceOperation(delegate(ICalcService client, ref PSError localPsError)
		{
			return client.ClearSessionIfInactive(GetCallState(), sessionIdToken, ref localPsError);
		}, "ClearSessionIfInactive");
	}

	public void LoadEnterpriseResources(string sessionIdToken, Guid[] resourceGuids, int changeNumber)
	{
		RunCalcServiceOperation(delegate(ICalcService client, ref PSError localPsError)
		{
			client.LoadEnterpriseResources(GetCallState(), sessionIdToken, resourceGuids, changeNumber, ref localPsError);
		}, "LoadEnterpriseResources");
	}

	public void Undo(string sessionIdToken, int changeNumber)
	{
		RunCalcServiceOperation(delegate(ICalcService client, ref PSError localPsError)
		{
			client.Undo(GetCallState(), sessionIdToken, changeNumber, ref localPsError);
		}, "Undo");
	}

	public void Redo(string sessionIdToken, int changeNumber)
	{
		RunCalcServiceOperation(delegate(ICalcService client, ref PSError localPsError)
		{
			client.Redo(GetCallState(), sessionIdToken, changeNumber, ref localPsError);
		}, "Redo");
	}

	public UpdateResult SetBaseline(string sessionIdToken, int baselineNum, int changeNumber)
	{
		return RunCalcServiceOperation(delegate(ICalcService client, ref PSError localPsError)
		{
			return client.SetBaseline(GetCallState(), sessionIdToken, baselineNum, changeNumber, ref localPsError);
		}, "SetBaseline");
	}

	public UpdateResult ClearBaseline(string sessionIdToken, int baselineNum, int changeNumber)
	{
		return RunCalcServiceOperation(delegate(ICalcService client, ref PSError localPsError)
		{
			return client.ClearBaseline(GetCallState(), sessionIdToken, baselineNum, changeNumber, ref localPsError);
		}, "ClearBaseline");
	}

	public UpdateResult ApplyChange(string sessionIdToken, EntityType entityType, Guid entityGuid, BaseChange dataChanges, int changeNumber)
	{
		return RunCalcServiceOperation(delegate(ICalcService client, ref PSError localPsError)
		{
			return client.ApplyChange(GetCallState(), sessionIdToken, entityType, entityGuid, dataChanges, changeNumber, ref localPsError);
		}, "UpdateData");
	}

	public void SetFormulaCustomFieldResults(string sessionIdToken, List<SingleDataChange> listOfChanges, int changeNumber)
	{
		RunCalcServiceOperation(delegate(ICalcService client, ref PSError localPsError)
		{
			client.SetFormulaCustomFieldResults(GetCallState(), sessionIdToken, listOfChanges, changeNumber, ref localPsError);
		}, "SetFormulaCustomFieldResults");
	}

	public UpdateResult DelegateAssignment(string sessionToken, Guid assignmentUid, uint dtFrom, Guid newResourceUid, Guid newAssignmenUid, Guid submitterUid, int changeNumber)
	{
		return RunCalcServiceOperation(delegate(ICalcService client, ref PSError localPsError)
		{
			return client.DelegateAssignment(GetCallState(), sessionToken, assignmentUid, dtFrom, newResourceUid, newAssignmenUid, submitterUid, changeNumber, ref localPsError);
		}, "DelegateAssignment");
	}

	public void StartBatchOperation(string sessionIdToken, int changeNumber)
	{
		RunCalcServiceOperation(delegate(ICalcService client, ref PSError localPsError)
		{
			client.StartBatchOperation(GetCallState(), sessionIdToken, changeNumber, ref localPsError);
		}, "StartBatchOperation");
	}

	public UpdateResult EndBatchOperation(string sessionIdToken)
	{
		return RunCalcServiceOperation(delegate(ICalcService client, ref PSError localPsError)
		{
			return client.EndBatchOperation(GetCallState(), sessionIdToken, ref localPsError);
		}, "EndBatchOperation");
	}

	public ProjectData ReadProjectData(string sessionIdToken, GetProjectDataInfo projectInfo)
	{
		return RunCalcServiceOperation(delegate(ICalcService client, ref PSError localPsError)
		{
			return client.ReadProjectData(GetCallState(), sessionIdToken, projectInfo, ref localPsError);
		}, "ReadProjectData");
	}

	public void CaptureViewState(string sessionIdToken)
	{
		RunCalcServiceOperation(delegate(ICalcService client, ref PSError localPsError)
		{
			client.CaptureViewState(GetCallState(), sessionIdToken, ref localPsError);
		}, "CaptureViewState");
	}

	public void RestoreViewState(string sessionIdToken)
	{
		RunCalcServiceOperation(delegate(ICalcService client, ref PSError localPsError)
		{
			client.RestoreViewState(GetCallState(), sessionIdToken, ref localPsError);
		}, "RestoreViewState");
	}

	public ProjectData ReadProjectCustomFieldData(string sessionIdToken, Guid[] keys, int[] pids, EntityType viewType)
	{
		return RunCalcServiceOperation(delegate(ICalcService client, ref PSError localPsError)
		{
			return client.ReadProjectCustomFieldData(GetCallState(), sessionIdToken, keys, pids, viewType, ref localPsError);
		}, "ReadProjectCustomFieldData");
	}

	public IEnumerable<TaskAssignmentInfo> GetAssignmentInfo(string sessionIdToken)
	{
		return RunCalcServiceOperation(delegate(ICalcService client, ref PSError localPsError)
		{
			return client.GetAssignmentInfo(GetCallState(), sessionIdToken, ref localPsError);
		}, "GetAssignmentInfo");
	}

	public BaselineData GetBaselineData(string sessionIdToken)
	{
		return RunCalcServiceOperation(delegate(ICalcService client, ref PSError localPsError)
		{
			return client.GetBaselineData(GetCallState(), sessionIdToken, ref localPsError);
		}, "GetBaselineData");
	}

	public Guid[] CheckMissingRequiredCustomFields(string sessionIdToken)
	{
		return RunCalcServiceOperation(delegate(ICalcService client, ref PSError localPsError)
		{
			return client.CheckMissingRequiredCustomFields(GetCallState(), sessionIdToken, ref localPsError);
		}, "CheckMissingRequiredCustomFields");
	}

	public void SyncTaskHierarchy(string sessionIdToken, TaskHierarchyInfo hierarchyInfo, int changeNumber)
	{
		RunCalcServiceOperation(delegate(ICalcService client, ref PSError localPsError)
		{
			client.SyncTaskHierarchy(GetCallState(), sessionIdToken, hierarchyInfo, changeNumber, ref localPsError);
		}, "SyncTaskHierarchy");
	}

	public void UpdateProject(string sessionIdToken, ProjectDataSet dataSet, Guid sessionUid, bool inVisibilitySyncMode, bool skipEventHandlers, bool skipPostSSPUpdate, ref ProjectDataSet sspChanges)
	{
		ProjectDataSet localSspChanges = sspChanges;
		RunCalcServiceOperation(delegate(ICalcService client, ref PSError localPsError)
		{
			client.UpdateProject(GetCallState(), sessionIdToken, dataSet, sessionUid, inVisibilitySyncMode, skipEventHandlers, skipPostSSPUpdate, ref localSspChanges, ref localPsError);
		}, "UpdateProject");
		sspChanges = localSspChanges;
	}

	public PcsWorkerData[] GetAllActiveWorkers()
	{
		return RunCalcServiceOperation((ICalcService client) => client.GetAllActiveWorkers(), "GetAllActiveWorkers");
	}

	public PcsWorkerData[] GetAssignedWorkersData()
	{
		return RunCalcServiceOperation((ICalcService client) => client.GetAssignedWorkersData(), "GetAssignedWorkersData");
	}

	public void SetWorkerInRecoveryMode(Guid projectUid)
	{
		RunCalcServiceOperation(delegate(ICalcService client)
		{
			client.SetWorkerInRecoveryMode(_context.Site.ID, projectUid);
		}, "SetWorkerInRecoveryMode");
	}

	public PcsWorkerData GetWorkerActiveSession(Guid workerUid)
	{
		return RunCalcServiceOperation((ICalcService client) => client.GetWorkerActiveSession(workerUid), "GetWorkerActiveSession");
	}

	public PcsWorkerData GetWorkerActiveSessionForProject(Guid projectGuid)
	{
		return RunCalcServiceOperation((ICalcService client) => client.GetWorkerActiveSessionForProject(_context.Site.ID, projectGuid), "GetWorkerActiveSessionForProject");
	}

	public void DeleteWorkerCache(Guid projUid)
	{
		RunCalcServiceOperation(delegate(ICalcService client)
		{
			client.DeleteWorkerCache(_context.Site.ID, projUid);
		}, "DeleteWorkerCache");
	}

	public PcsWorkerData[] GetTimedOutWorkers()
	{
		return RunCalcServiceOperation((ICalcService client) => client.GetTimedOutWorkers(), "GetTimedOutWorkers");
	}

	public void SetWorkerGeneratesChangeNumbers(string sessionIdToken)
	{
		RunCalcServiceOperation(delegate(ICalcService client)
		{
			client.SetWorkerGeneratesChangeNumbers(GetCallState(), sessionIdToken);
		}, "SetWorkerGeneratesChangeNumbers");
	}

	public ChangesResult GetChanges(string sessionIdToken, uint revision)
	{
		return RunCalcServiceOperation((ICalcService client) => client.GetChanges(GetCallState(), sessionIdToken, revision), "GetChanges");
	}

	public void SetViewColumns(string sessionIdToken, uint[] pids)
	{
		RunCalcServiceOperation(delegate(ICalcService client)
		{
			client.SetViewColumns(GetCallState(), sessionIdToken, pids);
		}, "SetViewColumns");
	}

	private void RunCalcServiceOperation(CalcServiceOperation action, string scopeName)
	{
		RunCalcServiceOperation(delegate(ICalcService client, ref PSError localPsError)
		{
			action(client);
		}, scopeName);
	}

	private T RunCalcServiceOperation<T>(CalcServiceOperation<T> func, string scopeName)
	{
		return RunCalcServiceOperation(delegate(ICalcService client, ref PSError localPsError)
		{
			return func(client);
		}, scopeName);
	}

	private void RunCalcServiceOperation(CalcServiceOperation2 action, string scopeName)
	{
		EngineSessionState sessionState = EngineSessionState.Initialized;
		RunCalcServiceOperation(delegate(ICalcService client, ref PSError localPsError, ref EngineSessionState localSessionState)
		{
			action(client, ref localPsError);
		}, ref sessionState, scopeName);
	}

	private T RunCalcServiceOperation<T>(CalcServiceOperation2<T> func, string scopeName)
	{
		EngineSessionState sessionState = EngineSessionState.Initialized;
		return RunCalcServiceOperation(delegate(ICalcService client, ref PSError localPsError, ref EngineSessionState localSessionState)
		{
			return func(client, ref localPsError);
		}, ref sessionState, scopeName);
	}

	private T RunCalcServiceOperation<T>(CalcServiceOperation3<T> func, ref EngineSessionState sessionState, string scopeName)
	{
		T result = default(T);
		RunCalcServiceOperation(delegate(ICalcService client, ref PSError localPsError, ref EngineSessionState localSessionState)
		{
			result = func(client, ref localPsError, ref localSessionState);
		}, ref sessionState, scopeName);
		return result;
	}

	private void RunCalcServiceOperation(CalcServiceOperation3 action, ref EngineSessionState sessionState, string scopeName)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		PSError psError = (PSError)_context.Error.Clone();
		EngineSessionState sessionState2 = sessionState;
		try
		{
			SPMonitoredScope val = new SPMonitoredScope("CalcServiceProxy - " + scopeName);
			try
			{
				action(_client, ref psError, ref sessionState2);
				sessionState = sessionState2;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (FaultException<CalcServiceFault> ex)
		{
			Exception innerException;
			switch (ex.Detail.Type)
			{
			case CalcServiceFaultType.NoAvailableWorkers:
				innerException = new NoAvailableWorkersException(ex.Detail.ExceptionMessage);
				break;
			case CalcServiceFaultType.InvalidSession:
				innerException = new InvalidSessionException(ex.Detail.ExceptionMessage);
				break;
			case CalcServiceFaultType.Communication:
				innerException = new CommunicationException(ex.Detail.ExceptionMessage);
				break;
			case CalcServiceFaultType.Timeout:
				innerException = new TimeoutException(ex.Detail.ExceptionMessage);
				break;
			case CalcServiceFaultType.SqlException:
				innerException = new SqlServerPcsException(ex.Detail.ExceptionMessage);
				break;
			case CalcServiceFaultType.ProjectTooLarge:
				innerException = new WorkerLoadFailedException(ex.Detail.ExceptionMessage, PSErrorID.ProjectTooLarge);
				break;
			case CalcServiceFaultType.UnsupportedDataFormatVersion:
				innerException = new WorkerLoadFailedException(ex.Detail.ExceptionMessage, PSErrorID.ActiveCacheUnsupportedDataFormatVersion);
				break;
			case CalcServiceFaultType.WorkerLoadFailed:
				innerException = new WorkerLoadFailedException(ex.Detail.ExceptionMessage, PSErrorID.ProjectPCSWorkerLoadFailed);
				break;
			case CalcServiceFaultType.DeniedByEventHandler:
				innerException = new DeniedByEventHandlerException(ex.Detail.ExceptionMessage);
				break;
			case CalcServiceFaultType.SessionAlreadyExists:
				innerException = new SessionAlreadyExistsException(ex.Detail.ExceptionMessage);
				break;
			case CalcServiceFaultType.ProjectEngineUpdateFailed:
				innerException = new ProjectEngineUpdateException(ex.Detail.ExceptionMessage);
				break;
			default:
				throw;
			}
			throw new PcsManagerException(scopeName + " - Exception", innerException);
		}
		finally
		{
			if (psError != null)
			{
				_context.Error.CopyErrorInfo(psError);
				psError = null;
			}
		}
	}

	public void Dispose()
	{
		PSUtility.SafeDispose(ref _withContextInfoWithClaimsHeaderMonitor);
		IClientChannel clientChannel = (IClientChannel)_client;
		if (clientChannel != null)
		{
			clientChannel.Close();
			clientChannel.Dispose();
		}
	}
}
