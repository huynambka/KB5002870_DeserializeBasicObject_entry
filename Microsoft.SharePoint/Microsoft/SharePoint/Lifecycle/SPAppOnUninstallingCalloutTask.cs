using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Packaging;
using Microsoft.SharePoint.RemoteApp;

namespace Microsoft.SharePoint.Lifecycle
{
	// Token: 0x020006EC RID: 1772
	internal sealed class SPAppOnUninstallingCalloutTask : SPAppLifecycleEventCalloutTask
	{
		// Token: 0x06004502 RID: 17666 RVA: 0x002209E8 File Offset: 0x0021EBE8
		public override Uri GetTokenizedUrl()
		{
			Uri uninstallingEventEndpoint;
			using (SPAppPackage spappPackage = (SPAppPackage)SPPackageFactory.CreatePackage(base.GetAppPackageStream()))
			{
				uninstallingEventEndpoint = spappPackage.AppManifest.UninstallingEventEndpoint;
			}
			return uninstallingEventEndpoint;
		}

		// Token: 0x170012F0 RID: 4848
		// (get) Token: 0x06004503 RID: 17667 RVA: 0x00220A30 File Offset: 0x0021EC30
		public override SPRemoteEventType EventType
		{
			get
			{
				return SPRemoteEventType.AppUninstalling;
			}
		}

		// Token: 0x170012F1 RID: 4849
		// (get) Token: 0x06004504 RID: 17668 RVA: 0x00220A37 File Offset: 0x0021EC37
		public override bool ShouldCalloutOnDeploy
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170012F2 RID: 4850
		// (get) Token: 0x06004505 RID: 17669 RVA: 0x00220A3C File Offset: 0x0021EC3C
		public override bool ShouldCalloutOnRollback
		{
			get
			{
				SPAppInstance appInstanceById = SprocWrappers.GetAppInstanceById(TaskContext.Current.Session, base.SiteId, base.WebId, base.AppInstanceId, 0);
				ULS.SendTraceTag(7659907U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppOnUninstallingCalloutTask:ShouldCalloutOnRollback running for app instance {0} with status {1}", new object[]
				{
					base.AppInstanceId,
					appInstanceById.Status.ToString()
				});
				bool flag = true;
				if (appInstanceById.Status == SPAppInstanceStatus.Uninstalling)
				{
					string text = null;
					Task task = new FinalFixupTask();
					task.AppInstanceId = base.AppInstanceId;
					task.SiteId = base.SiteId;
					if (SprocWrappers.TryGetAppInstallationProperty(TaskContext.Current.Session, task, "RecycleBinItemId", out text) && !string.IsNullOrEmpty(text))
					{
						ULS.SendTraceTag(7659908U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppOnUninstallingCalloutTask:ShouldCalloutOnRollback.  App is uninstalling and there's a recycle bin item. Not firing the call out.");
						flag = false;
					}
				}
				ULS.SendTraceTag(7659909U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppOnUninstallingCalloutTask:ShouldCalloutOnRollback: Returning: {0}", new object[] { flag });
				return flag;
			}
		}

		// Token: 0x170012F3 RID: 4851
		// (get) Token: 0x06004506 RID: 17670 RVA: 0x00220B3E File Offset: 0x0021ED3E
		protected override bool ShouldIgnoreEventReceiverException
		{
			get
			{
				return true;
			}
		}
	}
}
