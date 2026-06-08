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

namespace Microsoft.SharePoint.Administration;

[ClassInterface(ClassInterfaceType.None)]
[Guid("BDEADF23-C265-11d0-BCED-00A0C90AB50F")]
internal class SPTimerJobInvoke : MarshalByRefObject, ISPTimerJobInvoke
{
	private static bool s_wasServerBusy;

	public void Invoke(ref TimerJobExecuteData data, out int result)
	{
		result = 3;
		SPJobDefinition sPJobDefinition = SPFarm.Local.GetObject(data.jobDefinitionId) as SPJobDefinition;
		if (sPJobDefinition == null)
		{
			ULS.SendTraceTag(1647933547u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "Unable to load the job definition for execution. Id: {0}", data.jobDefinitionId.ToString());
			return;
		}
		IPrincipal principal = null;
		bool flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TS_StoreRestoreCurrentPrincipal);
		if (flag)
		{
			ULS.SendTraceTag(8425494u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Verbose, "Before invoking job name=({0}),defintion=({1}), Store the CurrentPrincipal to later Restore it & Clear thread context CurrentThreadUserLoginKey", sPJobDefinition.Name, sPJobDefinition.Id.ToString());
			principal = Thread.CurrentPrincipal;
			SPThreadContext.Items["SPThreadContext.UserLogin"] = null;
			if (principal != null && principal.Identity != null)
			{
				string name = principal.Identity.Name;
				if (!string.IsNullOrEmpty(name))
				{
					ULS.SendTraceTag(8425495u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "The Thread CurrentPrincipal name is not empty: <name>{0}</name>", name);
				}
			}
		}
		ULS.SendTraceTag(2109906u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Verbose, "Preparing to invoke job name=({0}),defintion=({1})", sPJobDefinition.Name, sPJobDefinition.Id.ToString());
		try
		{
			SPTimerJobInvokeInternal.Invoke(sPJobDefinition, data.targetInstanceId, isTimerService: true, out result);
		}
		finally
		{
			if (flag)
			{
				ULS.SendTraceTag(8425496u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Verbose, "Restoring The CurrentPrincipal. Invocation Of job name=({0}),defintion=({1}) is Completed.", sPJobDefinition.Name, sPJobDefinition.Id.ToString());
				Thread.CurrentPrincipal = principal;
			}
		}
	}

	public void InvokeConfigRefresh(ref TimerJobExecuteData data, ref long newestVersion, out int result, out bool invalidated, out object jobDefinitionsNew, out object objectsDeleted, out bool isServerBusy, out int recycleMode)
	{
		result = 3;
		invalidated = false;
		jobDefinitionsNew = null;
		objectsDeleted = null;
		Guid? resumeJobId = null;
		isServerBusy = SPServerPerformanceInspector.Local.IsServerBusy();
		if (isServerBusy)
		{
			ULS.SendTraceTag(21861475u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "The Current Server is Busy! isServerBusy: {0}. All Running Pausable Jobs will be Paused.", isServerBusy.ToString(CultureInfo.InvariantCulture));
			SPJobStateManager.PauseServerBusy();
		}
		else
		{
			if (s_wasServerBusy)
			{
				SPJobStateManager.AllowResumeServerNotBusy();
			}
			resumeJobId = SPJobStateManager.GetOnePausedJobIdToRun();
		}
		s_wasServerBusy = isServerBusy;
		ULS.SendTraceTag(930493489u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Verbose, "The current server busy status is {0}", isServerBusy.ToString(CultureInfo.InvariantCulture));
		recycleMode = (int)SPTimerRecycleJobDefinition.Mode;
		SPPersistedObject sPPersistedObject = SPConfigurationDatabase.Local.GetObject(data.jobDefinitionId);
		SPConfigurationRefreshJobDefinition sPConfigurationRefreshJobDefinition;
		if (sPPersistedObject == null || (sPConfigurationRefreshJobDefinition = sPPersistedObject as SPConfigurationRefreshJobDefinition) == null)
		{
			ULSEvent.eventULS3861.Send(SPResource.GetString("ConfigRefreshJobInternalError"));
			return;
		}
		try
		{
			sPConfigurationRefreshJobDefinition.Execute(ref newestVersion, resumeJobId, out invalidated, out jobDefinitionsNew, out objectsDeleted);
			result = 2;
		}
		catch (Exception ex)
		{
			ULSEvent.eventWSSJobExecutionFailed.Send(sPConfigurationRefreshJobDefinition.GetType().FullName, sPConfigurationRefreshJobDefinition.Id.ToString(), ex.Message);
			ULS.SendTraceTag(926048614u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "Exception stack trace: {0}", ex.StackTrace);
		}
	}
}
