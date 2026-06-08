using System;
using System.Security.Permissions;
using System.Security.Principal;
using System.ServiceModel;
using System.Threading;
using System.Web.Configuration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020E2 RID: 8418
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public static class SPThreadPool
	{
		// Token: 0x06014A61 RID: 84577 RVA: 0x007FD338 File Offset: 0x007FB538
		public static bool QueueUserWorkItemWithImpersonation(WaitCallback callback, object state)
		{
			if (callback == null)
			{
				throw new ArgumentNullException();
			}
			SPThreadPool.ImpersonatedCallbackParam impersonatedCallbackParam;
			impersonatedCallbackParam.Method = callback;
			impersonatedCallbackParam.Param = state;
			impersonatedCallbackParam.Token = null;
			impersonatedCallbackParam.Identity = ((SPSecurity.AuthenticationMode == AuthenticationMode.Windows) ? WindowsIdentity.GetCurrent() : null);
			return ThreadPool.QueueUserWorkItem(new WaitCallback(SPThreadPool.WaitCallbackWrapper), impersonatedCallbackParam);
		}

		// Token: 0x06014A62 RID: 84578 RVA: 0x007FD394 File Offset: 0x007FB594
		internal static bool QueueServiceRequestWorkItem(WaitCallback callback, object state)
		{
			SPThreadPool.WrapperState serviceRequestWrapperState = SPThreadPool.GetServiceRequestWrapperState(callback, state);
			return SPThreadPool.QueueUserWorkItemWithImpersonation(new WaitCallback(SPThreadPool.SetContextAndDoWorkItem), serviceRequestWrapperState);
		}

		// Token: 0x06014A63 RID: 84579 RVA: 0x007FD3BC File Offset: 0x007FB5BC
		public static bool QueueUserWorkItemWithCurrentContext(WaitCallback callback, object state, SPUserToken userToken)
		{
			SPThreadPool.WrapperState serviceRequestWrapperState = SPThreadPool.GetServiceRequestWrapperState(callback, state);
			serviceRequestWrapperState.OperationContext = null;
			return SPThreadPool.QueueUserWorkItemWithUserToken(new WaitCallback(SPThreadPool.SetContextAndDoWorkItem), serviceRequestWrapperState, userToken);
		}

		// Token: 0x06014A64 RID: 84580 RVA: 0x007FD3EC File Offset: 0x007FB5EC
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
			SPThreadPool.ImpersonatedCallbackParam impersonatedCallbackParam;
			impersonatedCallbackParam.Method = callback;
			impersonatedCallbackParam.Param = state;
			impersonatedCallbackParam.Token = token;
			impersonatedCallbackParam.Identity = null;
			return ThreadPool.QueueUserWorkItem(new WaitCallback(SPThreadPool.WaitCallbackWrapper), impersonatedCallbackParam);
		}

		// Token: 0x06014A65 RID: 84581 RVA: 0x007FD444 File Offset: 0x007FB644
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
			SPThreadPool.ImpersonatedCallbackParam impersonatedCallbackParam;
			impersonatedCallbackParam.Method = callback;
			impersonatedCallbackParam.Param = state;
			impersonatedCallbackParam.Token = token;
			impersonatedCallbackParam.Identity = null;
			return ThreadPool.UnsafeQueueUserWorkItem(new WaitCallback(SPThreadPool.WaitCallbackWrapper), impersonatedCallbackParam);
		}

		// Token: 0x06014A66 RID: 84582 RVA: 0x007FD49C File Offset: 0x007FB69C
		internal static void RunAsyncWorkItemWithImpersonation(WaitCallback workItemCallback, object workItemState, TimerCallback timerCallback, object timerState, int timerPeriod)
		{
			if (workItemCallback == null)
			{
				throw new ArgumentNullException();
			}
			SPThreadPool.ImpersonatedCallbackParam impersonatedCallbackParam;
			impersonatedCallbackParam.Method = workItemCallback;
			impersonatedCallbackParam.Param = workItemState;
			impersonatedCallbackParam.Token = null;
			impersonatedCallbackParam.Identity = ((SPSecurity.AuthenticationMode == AuthenticationMode.Windows) ? WindowsIdentity.GetCurrent() : null);
			SPThreadPool.RunAsyncWorkItem(impersonatedCallbackParam, timerCallback, timerState, timerPeriod);
		}

		// Token: 0x06014A67 RID: 84583 RVA: 0x007FD4EC File Offset: 0x007FB6EC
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
			SPThreadPool.ImpersonatedCallbackParam impersonatedCallbackParam;
			impersonatedCallbackParam.Method = workItemCallback;
			impersonatedCallbackParam.Param = workItemState;
			impersonatedCallbackParam.Token = token;
			impersonatedCallbackParam.Identity = null;
			SPThreadPool.RunAsyncWorkItem(impersonatedCallbackParam, timerCallback, timerState, timerPeriod);
		}

		// Token: 0x06014A68 RID: 84584 RVA: 0x007FD538 File Offset: 0x007FB738
		internal static bool QueueUserWorkItemWithCurrentDiagnosticsState(SPThreadPool.QueueAsyncWorkItemDelegate chainedQueueDelegate, WaitCallback callback, object state)
		{
			if (callback == null)
			{
				throw new ArgumentNullException("callback");
			}
			if (chainedQueueDelegate == null)
			{
				throw new ArgumentNullException("chainedQueueDelegate");
			}
			SPThreadPool.DiagnosticsStateCallbackParam diagnosticsStateCallbackParam;
			diagnosticsStateCallbackParam.DiagnosticsState = SPDiagnosticsState.Current;
			diagnosticsStateCallbackParam.Method = callback;
			diagnosticsStateCallbackParam.Param = state;
			return chainedQueueDelegate(new WaitCallback(SPThreadPool.DoWorkItemWithDiagnosticsState), diagnosticsStateCallbackParam);
		}

		// Token: 0x06014A69 RID: 84585 RVA: 0x007FD598 File Offset: 0x007FB798
		internal static bool QueueUserWorkItemWithCurrentDiagnosticsState(SPThreadPool.QueueAsyncWorkItemWithUserTokenDelegate chainedQueueDelegate, WaitCallback callback, object state, SPUserToken token)
		{
			if (callback == null)
			{
				throw new ArgumentNullException("callback");
			}
			if (chainedQueueDelegate == null)
			{
				throw new ArgumentNullException("chainedQueueDelegate");
			}
			SPThreadPool.DiagnosticsStateCallbackParam diagnosticsStateCallbackParam;
			diagnosticsStateCallbackParam.DiagnosticsState = SPDiagnosticsState.Current;
			diagnosticsStateCallbackParam.Method = callback;
			diagnosticsStateCallbackParam.Param = state;
			return chainedQueueDelegate(new WaitCallback(SPThreadPool.DoWorkItemWithDiagnosticsState), diagnosticsStateCallbackParam, token);
		}

		// Token: 0x06014A6A RID: 84586 RVA: 0x007FD5F8 File Offset: 0x007FB7F8
		private static void DoWorkItemWithDiagnosticsState(object state)
		{
			SPAsyncThreadDiagnosticsContext spasyncThreadDiagnosticsContext = null;
			try
			{
				SPThreadPool.DiagnosticsStateCallbackParam diagnosticsStateCallbackParam = (SPThreadPool.DiagnosticsStateCallbackParam)state;
				if (diagnosticsStateCallbackParam.DiagnosticsState != null)
				{
					spasyncThreadDiagnosticsContext = new SPAsyncThreadDiagnosticsContext(diagnosticsStateCallbackParam.DiagnosticsState);
				}
				using (spasyncThreadDiagnosticsContext)
				{
					diagnosticsStateCallbackParam.Method(diagnosticsStateCallbackParam.Param);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17429378U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Monitorable, "Unhandled exception in workitem. Exception - " + ex.ToString());
			}
		}

		// Token: 0x06014A6B RID: 84587 RVA: 0x007FD688 File Offset: 0x007FB888
		private static void RunAsyncWorkItem(SPThreadPool.ImpersonatedCallbackParam param, TimerCallback timerCallback, object timerState, int timerPeriod)
		{
			WaitCallback waitCallback = new WaitCallback(SPThreadPool.WaitCallbackWrapper);
			IAsyncResult asyncResult = null;
			try
			{
				asyncResult = waitCallback.BeginInvoke(param, null, null);
				if (timerCallback != null && timerPeriod > 0)
				{
					while (!asyncResult.AsyncWaitHandle.WaitOne(timerPeriod, false))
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

		// Token: 0x06014A6C RID: 84588 RVA: 0x007FD6F4 File Offset: 0x007FB8F4
		private static void WaitCallbackWrapper(object state)
		{
			SPThreadPool.ImpersonatedCallbackParam impersonatedCallbackParam = (SPThreadPool.ImpersonatedCallbackParam)state;
			try
			{
				if (impersonatedCallbackParam.Token != null)
				{
					SPSecurity.RunAsUser(impersonatedCallbackParam.Token, true, impersonatedCallbackParam.Method, impersonatedCallbackParam.Param);
				}
				else if (impersonatedCallbackParam.Identity == null || WindowsIdentity.GetCurrent(true) != null)
				{
					impersonatedCallbackParam.Method(impersonatedCallbackParam.Param);
				}
				else
				{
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
			}
			finally
			{
				SPRequestManager.ForceDisposal();
			}
		}

		// Token: 0x06014A6D RID: 84589 RVA: 0x007FD7B8 File Offset: 0x007FB9B8
		private static void SetContextAndDoWorkItem(object state)
		{
			SPThreadPool.WrapperState wrapperState = (SPThreadPool.WrapperState)state;
			OperationContext operationContext = wrapperState.OperationContext;
			SPServiceContext spserviceContext = wrapperState.SPServiceContext;
			IPrincipal threadPrincipal = wrapperState.ThreadPrincipal;
			WaitCallback waitCallback = wrapperState.WaitCallback;
			object innerState = wrapperState.InnerState;
			OperationContext operationContext2 = OperationContext.Current;
			OperationContext.Current = operationContext;
			try
			{
				IPrincipal currentPrincipal = Thread.CurrentPrincipal;
				Thread.CurrentPrincipal = threadPrincipal;
				try
				{
					using (new SPServiceContextScope(spserviceContext))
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
				OperationContext.Current = operationContext2;
			}
		}

		// Token: 0x06014A6E RID: 84590 RVA: 0x007FD868 File Offset: 0x007FBA68
		private static SPThreadPool.WrapperState GetServiceRequestWrapperState(WaitCallback callback, object state)
		{
			if (callback == null)
			{
				throw new ArgumentNullException("callback");
			}
			return new SPThreadPool.WrapperState
			{
				InnerState = state,
				WaitCallback = callback,
				OperationContext = OperationContext.Current,
				SPServiceContext = SPServiceContext.Current,
				ThreadPrincipal = Thread.CurrentPrincipal
			};
		}

		// Token: 0x020020E3 RID: 8419
		// (Invoke) Token: 0x06014A70 RID: 84592
		internal delegate bool QueueAsyncWorkItemDelegate(WaitCallback callback, object state);

		// Token: 0x020020E4 RID: 8420
		// (Invoke) Token: 0x06014A74 RID: 84596
		internal delegate bool QueueAsyncWorkItemWithUserTokenDelegate(WaitCallback callback, object state, SPUserToken userToken);

		// Token: 0x020020E5 RID: 8421
		private struct DiagnosticsStateCallbackParam
		{
			// Token: 0x0400D76C RID: 55148
			public WaitCallback Method;

			// Token: 0x0400D76D RID: 55149
			public object Param;

			// Token: 0x0400D76E RID: 55150
			public SPDiagnosticsState DiagnosticsState;
		}

		// Token: 0x020020E6 RID: 8422
		private struct ImpersonatedCallbackParam
		{
			// Token: 0x0400D76F RID: 55151
			public WaitCallback Method;

			// Token: 0x0400D770 RID: 55152
			public object Param;

			// Token: 0x0400D771 RID: 55153
			public SPUserToken Token;

			// Token: 0x0400D772 RID: 55154
			public WindowsIdentity Identity;
		}

		// Token: 0x020020E7 RID: 8423
		private class WrapperState
		{
			// Token: 0x0400D773 RID: 55155
			internal OperationContext OperationContext;

			// Token: 0x0400D774 RID: 55156
			internal SPServiceContext SPServiceContext;

			// Token: 0x0400D775 RID: 55157
			internal WaitCallback WaitCallback;

			// Token: 0x0400D776 RID: 55158
			internal object InnerState;

			// Token: 0x0400D777 RID: 55159
			internal IPrincipal ThreadPrincipal;
		}
	}
}
