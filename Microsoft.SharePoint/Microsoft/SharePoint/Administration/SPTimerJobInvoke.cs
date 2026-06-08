using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A2A RID: 2602
	[ClassInterface(ClassInterfaceType.None)]
	[Guid("BDEADF23-C265-11d0-BCED-00A0C90AB50F")]
	internal class SPTimerJobInvoke : MarshalByRefObject, ISPTimerJobInvoke
	{
		// Token: 0x06006CD7 RID: 27863 RVA: 0x0032FB8C File Offset: 0x0032DD8C
		public void Invoke(ref TimerJobExecuteData data, out int result)
		{
			result = 3;
			SPJobDefinition spjobDefinition = SPFarm.Local.GetObject(data.jobDefinitionId) as SPJobDefinition;
			if (spjobDefinition == null)
			{
				ULS.SendTraceTag(1647933547U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "Unable to load the job definition for execution. Id: {0}", new object[] { data.jobDefinitionId.ToString() });
				return;
			}
			IPrincipal principal = null;
			bool flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TS_StoreRestoreCurrentPrincipal);
			if (flag)
			{
				ULS.SendTraceTag(8425494U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Verbose, "Before invoking job name=({0}),defintion=({1}), Store the CurrentPrincipal to later Restore it & Clear thread context CurrentThreadUserLoginKey", new object[]
				{
					spjobDefinition.Name,
					spjobDefinition.Id.ToString()
				});
				principal = Thread.CurrentPrincipal;
				SPThreadContext.Items["SPThreadContext.UserLogin"] = null;
				if (principal != null && principal.Identity != null)
				{
					string name = principal.Identity.Name;
					if (!string.IsNullOrEmpty(name))
					{
						ULS.SendTraceTag(8425495U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "The Thread CurrentPrincipal name is not empty: <name>{0}</name>", new object[] { name });
					}
				}
			}
			ULS.SendTraceTag(2109906U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Verbose, "Preparing to invoke job name=({0}),defintion=({1})", new object[]
			{
				spjobDefinition.Name,
				spjobDefinition.Id.ToString()
			});
			try
			{
				SPTimerJobInvokeInternal.Invoke(spjobDefinition, data.targetInstanceId, true, out result);
			}
			finally
			{
				if (flag)
				{
					ULS.SendTraceTag(8425496U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Verbose, "Restoring The CurrentPrincipal. Invocation Of job name=({0}),defintion=({1}) is Completed.", new object[]
					{
						spjobDefinition.Name,
						spjobDefinition.Id.ToString()
					});
					Thread.CurrentPrincipal = principal;
				}
			}
		}

		// Token: 0x06006CD8 RID: 27864 RVA: 0x0032FD54 File Offset: 0x0032DF54
		public void InvokeConfigRefresh(ref TimerJobExecuteData data, ref long newestVersion, out int result, out bool invalidated, out object jobDefinitionsNew, out object objectsDeleted, out bool isServerBusy, out int recycleMode)
		{
			result = 3;
			invalidated = false;
			jobDefinitionsNew = null;
			objectsDeleted = null;
			Guid? guid = null;
			isServerBusy = SPServerPerformanceInspector.Local.IsServerBusy();
			if (isServerBusy)
			{
				ULS.SendTraceTag(21861475U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "The Current Server is Busy! isServerBusy: {0}. All Running Pausable Jobs will be Paused.", new object[] { isServerBusy.ToString(CultureInfo.InvariantCulture) });
				SPJobStateManager.PauseServerBusy();
			}
			else
			{
				if (SPTimerJobInvoke.s_wasServerBusy)
				{
					SPJobStateManager.AllowResumeServerNotBusy();
				}
				guid = SPJobStateManager.GetOnePausedJobIdToRun();
			}
			SPTimerJobInvoke.s_wasServerBusy = isServerBusy;
			ULS.SendTraceTag(930493489U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Verbose, "The current server busy status is {0}", new object[] { isServerBusy.ToString(CultureInfo.InvariantCulture) });
			recycleMode = (int)SPTimerRecycleJobDefinition.Mode;
			SPPersistedObject @object = SPConfigurationDatabase.Local.GetObject(data.jobDefinitionId);
			SPConfigurationRefreshJobDefinition spconfigurationRefreshJobDefinition;
			if (@object == null || (spconfigurationRefreshJobDefinition = @object as SPConfigurationRefreshJobDefinition) == null)
			{
				ULSEvent.eventULS3861.Send(SPResource.GetString("ConfigRefreshJobInternalError", new object[0]));
				return;
			}
			try
			{
				spconfigurationRefreshJobDefinition.Execute(ref newestVersion, guid, out invalidated, out jobDefinitionsNew, out objectsDeleted);
				result = 2;
			}
			catch (Exception ex)
			{
				ULSEvent.eventWSSJobExecutionFailed.Send(spconfigurationRefreshJobDefinition.GetType().FullName, spconfigurationRefreshJobDefinition.Id.ToString(), ex.Message);
				ULS.SendTraceTag(926048614U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "Exception stack trace: {0}", new object[] { ex.StackTrace });
			}
		}

		// Token: 0x04003FE3 RID: 16355
		private static bool s_wasServerBusy;
	}
}
