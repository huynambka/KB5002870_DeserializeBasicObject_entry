using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Packaging;
using Microsoft.SharePoint.RemoteApp;

namespace Microsoft.SharePoint.Lifecycle;

internal sealed class SPAppOnUninstallingCalloutTask : SPAppLifecycleEventCalloutTask
{
	public override SPRemoteEventType EventType => SPRemoteEventType.AppUninstalling;

	public override bool ShouldCalloutOnDeploy => false;

	public override bool ShouldCalloutOnRollback
	{
		get
		{
			SPAppInstance appInstanceById = SprocWrappers.GetAppInstanceById(TaskContext.Current.Session, base.SiteId, base.WebId, base.AppInstanceId, 0);
			ULS.SendTraceTag(7659907u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppOnUninstallingCalloutTask:ShouldCalloutOnRollback running for app instance {0} with status {1}", base.AppInstanceId, appInstanceById.Status.ToString());
			bool flag = true;
			if (appInstanceById.Status == SPAppInstanceStatus.Uninstalling)
			{
				string returnValue = null;
				Task task = new FinalFixupTask();
				task.AppInstanceId = base.AppInstanceId;
				task.SiteId = base.SiteId;
				if (SprocWrappers.TryGetAppInstallationProperty(TaskContext.Current.Session, task, "RecycleBinItemId", out returnValue) && !string.IsNullOrEmpty(returnValue))
				{
					ULS.SendTraceTag(7659908u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppOnUninstallingCalloutTask:ShouldCalloutOnRollback.  App is uninstalling and there's a recycle bin item. Not firing the call out.");
					flag = false;
				}
			}
			ULS.SendTraceTag(7659909u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppOnUninstallingCalloutTask:ShouldCalloutOnRollback: Returning: {0}", flag);
			return flag;
		}
	}

	protected override bool ShouldIgnoreEventReceiverException => true;

	public override Uri GetTokenizedUrl()
	{
		using SPAppPackage sPAppPackage = (SPAppPackage)SPPackageFactory.CreatePackage(GetAppPackageStream());
		return sPAppPackage.AppManifest.UninstallingEventEndpoint;
	}
}
