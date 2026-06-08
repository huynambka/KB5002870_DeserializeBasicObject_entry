using System;
using System.ServiceModel;
using System.ServiceModel.Activation;
using System.Threading;
using Microsoft.Office.Access.Services.DataServer.Operations;
using Microsoft.Office.Access.Services.WebService;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.DataServer;

[AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
[CLSCompliant(false)]
[ServiceContract(Namespace = "http://schemas.microsoft.com/office/Access/2010/11/Server/WebServices/AccessServerInternalService2/")]
[XmlSerializerFormat]
public sealed class ExcelServiceSoap : ExcelServiceBase
{
	[FaultContract(typeof(AccessServerMessage))]
	[OperationContract(AsyncPattern = true)]
	public IAsyncResult BeginOpenWorkbook(CommandParameter parameter, OpenWorkbookInParameters inParameters, AsyncCallback callback, object state)
	{
		IAsyncResult asyncResult = null;
		OpenWorkbookFlags flags = inParameters.Flags;
		string subscriberId = inParameters.SubscriberId;
		CultureCommandParameter cultureCommandParameter = inParameters.CultureCommandParameter;
		bool flag = (flags & OpenWorkbookFlags.EditMode) == OpenWorkbookFlags.EditMode;
		bool flag2 = (flags & OpenWorkbookFlags.NewWorkbook) == OpenWorkbookFlags.NewWorkbook;
		bool value = (flags & OpenWorkbookFlags.DisableUndo) != OpenWorkbookFlags.DisableUndo;
		bool flag3 = (flags & OpenWorkbookFlags.Recyclable) == OpenWorkbookFlags.Recyclable;
		bool flag4 = (flags & OpenWorkbookFlags.InternalWorkbook) == OpenWorkbookFlags.InternalWorkbook;
		if (DebugManager.IsBehaviorOverridden(DebugManager.BehaviorChange.SleepOnOpenWorkbook))
		{
			Thread.Sleep(10000);
		}
		try
		{
			ExcelServiceBase.VerifyCultureCommandParameter(cultureCommandParameter);
			ExcelServiceBase.VerifyExcelApp();
			base.CultureLogState = ExcelServerRegionalSettings.SafeSetCurrentCulturesAndTimeZone(cultureCommandParameter.UICultureName, cultureCommandParameter.DataCultureName, cultureCommandParameter.TimeZoneSerialization);
			if (flag2 && flag)
			{
				throw ExcelServiceBase.NewArgumentException("newWorkbook and editMode are mutually exclusive flags.");
			}
			if (flag3 && flag)
			{
				throw ExcelServiceBase.NewArgumentException("Edit mode and Recyclable are mutually exclusive flags.");
			}
			if (flag4 && (flag2 || flag))
			{
				throw ExcelServiceBase.NewArgumentException("InternalWorkbook cannot be specified with NewWorkbook or EditMode flags.");
			}
			ExcelServiceBase.VerifyArgumentNonNull(subscriberId, "subscriberId");
			base.SubscriberId = subscriberId;
			UserOperation operation;
			if (string.IsNullOrEmpty(parameter.RequestId))
			{
				base.NewWorkbook = flag2;
				base.EditModeOpenWorkbook = flag;
				base.OpenWorkbookUndoEnabled = value;
				base.OpenWorkbookRecyclable = flag3;
				operation = new OpenWorkbookOperation(inParameters);
				return BeginProcessOperation(parameter, WebMethodType.OpenSession, callback, state, operation);
			}
			operation = ExcelServiceBase.CreateNewJoiningUserOperation(out var webMethodBehavior);
			return BeginProcessOperation(parameter, webMethodBehavior, WebMethodType.OpenSession, callback, state, operation);
		}
		catch (Exception ex)
		{
			SetWebMethodInformation(WebMethodType.OpenSession);
			PostProcessRequest(null, ex);
			return new SimpleSyncAsyncResult(state, completedSync: true);
		}
	}

	public CommandResult EndOpenWorkbook(out string workbookId, out OpenWorkbookOutFlags outFlags, out OpenWorkbookOutParameters outParameters, IAsyncResult asyncResult)
	{
		ULS.SendTraceTag(78415u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "ExcelServiceSoap.EndOpenWorkbook: Called.");
		workbookId = null;
		outFlags = OpenWorkbookOutFlags.None;
		outParameters = new OpenWorkbookOutParameters();
		OpenWorkbookOperation openWorkbookOperation = (OpenWorkbookOperation)ExcelServiceBase.GetOriginalOperation(base.UserOperation);
		if (openWorkbookOperation != null)
		{
			workbookId = openWorkbookOperation.WorkbookId;
			outFlags = (OpenWorkbookOutFlags)((openWorkbookOperation.HasPermissionsToSaveFile ? 4 : 0) | (openWorkbookOperation.OpenItemPermission ? 2 : 0) | (openWorkbookOperation.ViewOnly ? 1 : 0) | (openWorkbookOperation.SupportsEditing ? 1024 : 0));
			SessionSite sessionSite = openWorkbookOperation.SessionSite;
			if (sessionSite != null && sessionSite.Session != null && sessionSite.Session.SessionWorkbook != null && sessionSite.IsNewWorkbookMode)
			{
			}
		}
		else
		{
			workbookId = openWorkbookOperation.WorkbookId;
		}
		return EndProcessOperation();
	}

	[FaultContract(typeof(AccessServerMessage))]
	[OperationContract(AsyncPattern = true)]
	public IAsyncResult BeginCloseWorkbook(CommandParameter parameter, bool forceSync, AsyncCallback callback, object state)
	{
		base.ForceSyncCloseWorkbook = forceSync;
		CloseWorkbookOperation closeWorkbookOperation = new CloseWorkbookOperation();
		IAsyncResult result = BeginProcessOperation(parameter, WebMethodType.CloseSession, callback, state, closeWorkbookOperation);
		closeWorkbookOperation.SessionSite.Session.SetUnresponsive();
		return result;
	}

	public CommandResult EndCloseWorkbook(IAsyncResult asyncResult)
	{
		return EndProcessOperation();
	}

	[FaultContract(typeof(AccessServerMessage))]
	[OperationContract(AsyncPattern = true)]
	public IAsyncResult BeginGetHealthScore(AsyncCallback callback, object asyncState)
	{
		EmptyOperation operation = new EmptyOperation();
		return BeginProcessOperation(null, WebMethodType.GetHealthScore, callback, asyncState, operation);
	}

	public CommandResult EndGetHealthScore(IAsyncResult asyncResult)
	{
		return EndProcessOperation();
	}

	internal IAsyncResult BeginGetSynchronousHealthScore(AsyncCallback callback, object asyncState)
	{
		EmptyOperation operation = new EmptyOperation();
		return BeginProcessOperation(null, WebMethodType.GetSynchronousHealthScore, callback, asyncState, operation);
	}

	internal CommandResult EndGetSynchronousHealthScore(IAsyncResult asyncResult)
	{
		return EndProcessOperation();
	}

	internal IAsyncResult BeginSetSessionAttachedObject(CommandParameter parameter, Type key, object opaqueObject, AsyncCallback callback, object state)
	{
		SynchronousDelegateHandler handler = delegate(Operation op)
		{
			op.SessionSite.SetAttachedObject(key, opaqueObject);
			return (object)null;
		};
		SynchronousDelegateUserOperation operation = new PartnerMethodSynchronousDelegateUserOperation(handler);
		return BeginProcessOperation(parameter, new WebMethodBehaviorAttribute(), WebMethodType.PartnerMethod, callback, state, operation);
	}

	internal CommandResult EndSetSessionAttachedObject(IAsyncResult asyncResult)
	{
		return EndProcessOperation();
	}

	internal IAsyncResult BeginGetSessionAttachedObject(CommandParameter parameter, Type key, AsyncCallback callback, object state)
	{
		SynchronousDelegateHandler handler = delegate(Operation op)
		{
			object o = null;
			op.SessionSite.TryGetAttachedObject(key, out o);
			return o;
		};
		SynchronousDelegateUserOperation operation = new PartnerMethodSynchronousDelegateUserOperation(handler);
		return BeginProcessOperation(parameter, new WebMethodBehaviorAttribute(), WebMethodType.PartnerMethod, callback, state, operation);
	}

	internal CommandResult EndGetSessionAttachedObject(IAsyncResult asyncResult, out object result)
	{
		result = null;
		if (base.UserOperation.Exception == null)
		{
			SynchronousDelegateUserOperation synchronousDelegateUserOperation = (SynchronousDelegateUserOperation)base.UserOperation;
			result = synchronousDelegateUserOperation.ReturnedObject;
		}
		return EndProcessOperation();
	}
}
