using System;
using System.Security.Permissions;
using System.Security.Principal;
using System.ServiceModel;
using System.Threading;
using System.Web.Configuration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class SPThreadPool
{
	internal delegate bool QueueAsyncWorkItemDelegate(WaitCallback callback, object state);

	internal delegate bool QueueAsyncWorkItemWithUserTokenDelegate(WaitCallback callback, object state, SPUserToken userToken);

	private struct DiagnosticsStateCallbackParam
	{
		public WaitCallback Method;

		public object Param;

		public SPDiagnosticsState DiagnosticsState;
	}

	private struct ImpersonatedCallbackParam
	{
		public WaitCallback Method;

		public object Param;

		public SPUserToken Token;

		public WindowsIdentity Identity;
	}

	private class WrapperState
	{
		internal OperationContext OperationContext;

		internal SPServiceContext SPServiceContext;

		internal WaitCallback WaitCallback;

		internal object InnerState;

		internal IPrincipal ThreadPrincipal;
	}

	public static bool QueueUserWorkItemWithImpersonation(WaitCallback callback, object state)
	{
		if (callback == null)
		{
			throw new ArgumentNullException();
		}
		ImpersonatedCallbackParam impersonatedCallbackParam = default(ImpersonatedCallbackParam);
		impersonatedCallbackParam.Method = callback;
		impersonatedCallbackParam.Param = state;
		impersonatedCallbackParam.Token = null;
		impersonatedCallbackParam.Identity = ((SPSecurity.AuthenticationMode == AuthenticationMode.Windows) ? WindowsIdentity.GetCurrent() : null);
		return ThreadPool.QueueUserWorkItem(WaitCallbackWrapper, impersonatedCallbackParam);
	}

	internal static bool QueueServiceRequestWorkItem(WaitCallback callback, object state)
	{
		WrapperState serviceRequestWrapperState = GetServiceRequestWrapperState(callback, state);
		return QueueUserWorkItemWithImpersonation(SetContextAndDoWorkItem, serviceRequestWrapperState);
	}

	public static bool QueueUserWorkItemWithCurrentContext(WaitCallback callback, object state, SPUserToken userToken)
	{
		WrapperState serviceRequestWrapperState = GetServiceRequestWrapperState(callback, state);
		serviceRequestWrapperState.OperationContext = null;
		return QueueUserWorkItemWithUserToken(SetContextAndDoWorkItem, serviceRequestWrapperState, userToken);
	}

	public static bool QueueUserWorkItemWithUserToken(WaitCallback callback, object state, SPUserToken token)
	{
		if (callback == null)
		{
			throw new ArgumentNullException();
		}
		if (token == null)
		{
			throw new ArgumentNullException();
		}
		ImpersonatedCallbackParam impersonatedCallbackParam = default(ImpersonatedCallbackParam);
		impersonatedCallbackParam.Method = callback;
		impersonatedCallbackParam.Param = state;
		impersonatedCallbackParam.Token = token;
		impersonatedCallbackParam.Identity = null;
		return ThreadPool.QueueUserWorkItem(WaitCallbackWrapper, impersonatedCallbackParam);
	}

	internal static bool UnsafeQueueUserWorkItemWithUserToken(WaitCallback callback, object state, SPUserToken token)
	{
		if (callback == null)
		{
			throw new ArgumentNullException();
		}
		if (token == null)
		{
			throw new ArgumentNullException();
		}
		ImpersonatedCallbackParam impersonatedCallbackParam = default(ImpersonatedCallbackParam);
		impersonatedCallbackParam.Method = callback;
		impersonatedCallbackParam.Param = state;
		impersonatedCallbackParam.Token = token;
		impersonatedCallbackParam.Identity = null;
		return ThreadPool.UnsafeQueueUserWorkItem(WaitCallbackWrapper, impersonatedCallbackParam);
	}

	internal static void RunAsyncWorkItemWithImpersonation(WaitCallback workItemCallback, object workItemState, TimerCallback timerCallback, object timerState, int timerPeriod)
	{
		if (workItemCallback == null)
		{
			throw new ArgumentNullException();
		}
		ImpersonatedCallbackParam param = default(ImpersonatedCallbackParam);
		param.Method = workItemCallback;
		param.Param = workItemState;
		param.Token = null;
		param.Identity = ((SPSecurity.AuthenticationMode == AuthenticationMode.Windows) ? WindowsIdentity.GetCurrent() : null);
		RunAsyncWorkItem(param, timerCallback, timerState, timerPeriod);
	}

	internal static void RunAsyncWorkItemWithUserToken(WaitCallback workItemCallback, object workItemState, TimerCallback timerCallback, object timerState, int timerPeriod, SPUserToken token)
	{
		if (workItemCallback == null)
		{
			throw new ArgumentNullException();
		}
		if (token == null)
		{
			throw new ArgumentNullException();
		}
		ImpersonatedCallbackParam param = default(ImpersonatedCallbackParam);
		param.Method = workItemCallback;
		param.Param = workItemState;
		param.Token = token;
		param.Identity = null;
		RunAsyncWorkItem(param, timerCallback, timerState, timerPeriod);
	}

	internal static bool QueueUserWorkItemWithCurrentDiagnosticsState(QueueAsyncWorkItemDelegate chainedQueueDelegate, WaitCallback callback, object state)
	{
		if (callback == null)
		{
			throw new ArgumentNullException("callback");
		}
		if (chainedQueueDelegate == null)
		{
			throw new ArgumentNullException("chainedQueueDelegate");
		}
		DiagnosticsStateCallbackParam diagnosticsStateCallbackParam = default(DiagnosticsStateCallbackParam);
		diagnosticsStateCallbackParam.DiagnosticsState = SPDiagnosticsState.Current;
		diagnosticsStateCallbackParam.Method = callback;
		diagnosticsStateCallbackParam.Param = state;
		return chainedQueueDelegate(DoWorkItemWithDiagnosticsState, diagnosticsStateCallbackParam);
	}

	internal static bool QueueUserWorkItemWithCurrentDiagnosticsState(QueueAsyncWorkItemWithUserTokenDelegate chainedQueueDelegate, WaitCallback callback, object state, SPUserToken token)
	{
		if (callback == null)
		{
			throw new ArgumentNullException("callback");
		}
		if (chainedQueueDelegate == null)
		{
			throw new ArgumentNullException("chainedQueueDelegate");
		}
		DiagnosticsStateCallbackParam diagnosticsStateCallbackParam = default(DiagnosticsStateCallbackParam);
		diagnosticsStateCallbackParam.DiagnosticsState = SPDiagnosticsState.Current;
		diagnosticsStateCallbackParam.Method = callback;
		diagnosticsStateCallbackParam.Param = state;
		return chainedQueueDelegate(DoWorkItemWithDiagnosticsState, diagnosticsStateCallbackParam, token);
	}

	private static void DoWorkItemWithDiagnosticsState(object state)
	{
		SPAsyncThreadDiagnosticsContext sPAsyncThreadDiagnosticsContext = null;
		try
		{
			DiagnosticsStateCallbackParam diagnosticsStateCallbackParam = (DiagnosticsStateCallbackParam)state;
			if (diagnosticsStateCallbackParam.DiagnosticsState != null)
			{
				sPAsyncThreadDiagnosticsContext = new SPAsyncThreadDiagnosticsContext(diagnosticsStateCallbackParam.DiagnosticsState);
			}
			using (sPAsyncThreadDiagnosticsContext)
			{
				diagnosticsStateCallbackParam.Method(diagnosticsStateCallbackParam.Param);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17429378u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Monitorable, "Unhandled exception in workitem. Exception - " + ex.ToString());
		}
	}

	private static void RunAsyncWorkItem(ImpersonatedCallbackParam param, TimerCallback timerCallback, object timerState, int timerPeriod)
	{
		WaitCallback waitCallback = WaitCallbackWrapper;
		IAsyncResult asyncResult = null;
		try
		{
			asyncResult = waitCallback.BeginInvoke(param, null, null);
			if (timerCallback != null && timerPeriod > 0)
			{
				while (!asyncResult.AsyncWaitHandle.WaitOne(timerPeriod, exitContext: false))
				{
					timerCallback(timerState);
				}
			}
		}
		finally
		{
			if (waitCallback != null && asyncResult != null)
			{
				waitCallback.EndInvoke(asyncResult);
			}
		}
	}

	private static void WaitCallbackWrapper(object state)
	{
		ImpersonatedCallbackParam impersonatedCallbackParam = (ImpersonatedCallbackParam)state;
		try
		{
			if (impersonatedCallbackParam.Token != null)
			{
				SPSecurity.RunAsUser(impersonatedCallbackParam.Token, bResetContext: true, impersonatedCallbackParam.Method, impersonatedCallbackParam.Param);
				return;
			}
			if (impersonatedCallbackParam.Identity == null || WindowsIdentity.GetCurrent(ifImpersonating: true) != null)
			{
				impersonatedCallbackParam.Method(impersonatedCallbackParam.Param);
				return;
			}
			try
			{
				using (impersonatedCallbackParam.Identity.Impersonate())
				{
					impersonatedCallbackParam.Method(impersonatedCallbackParam.Param);
				}
			}
			catch
			{
				throw;
			}
		}
		finally
		{
			SPRequestManager.ForceDisposal();
		}
	}

	private static void SetContextAndDoWorkItem(object state)
	{
		WrapperState wrapperState = (WrapperState)state;
		OperationContext operationContext = wrapperState.OperationContext;
		SPServiceContext sPServiceContext = wrapperState.SPServiceContext;
		IPrincipal threadPrincipal = wrapperState.ThreadPrincipal;
		WaitCallback waitCallback = wrapperState.WaitCallback;
		object innerState = wrapperState.InnerState;
		OperationContext current = OperationContext.Current;
		OperationContext.Current = operationContext;
		try
		{
			IPrincipal currentPrincipal = Thread.CurrentPrincipal;
			Thread.CurrentPrincipal = threadPrincipal;
			try
			{
				using (new SPServiceContextScope(sPServiceContext))
				{
					waitCallback(innerState);
				}
			}
			finally
			{
				Thread.CurrentPrincipal = currentPrincipal;
			}
		}
		finally
		{
			OperationContext.Current = current;
		}
	}

	private static WrapperState GetServiceRequestWrapperState(WaitCallback callback, object state)
	{
		if (callback == null)
		{
			throw new ArgumentNullException("callback");
		}
		WrapperState wrapperState = new WrapperState();
		wrapperState.InnerState = state;
		wrapperState.WaitCallback = callback;
		wrapperState.OperationContext = OperationContext.Current;
		wrapperState.SPServiceContext = SPServiceContext.Current;
		wrapperState.ThreadPrincipal = Thread.CurrentPrincipal;
		return wrapperState;
	}
}
