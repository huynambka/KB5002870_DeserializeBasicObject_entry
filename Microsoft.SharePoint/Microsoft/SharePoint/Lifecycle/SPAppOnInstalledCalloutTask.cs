using System;
using Microsoft.SharePoint.Packaging;
using Microsoft.SharePoint.RemoteApp;

namespace Microsoft.SharePoint.Lifecycle
{
	// Token: 0x020006EA RID: 1770
	internal sealed class SPAppOnInstalledCalloutTask : SPAppLifecycleEventCalloutTask
	{
		// Token: 0x060044F8 RID: 17656 RVA: 0x00220928 File Offset: 0x0021EB28
		public override Uri GetTokenizedUrl()
		{
			Uri installedEventEndpoint;
			using (SPAppPackage spappPackage = (SPAppPackage)SPPackageFactory.CreatePackage(base.GetAppPackageStream()))
			{
				installedEventEndpoint = spappPackage.AppManifest.InstalledEventEndpoint;
			}
			return installedEventEndpoint;
		}

		// Token: 0x170012EA RID: 4842
		// (get) Token: 0x060044F9 RID: 17657 RVA: 0x00220970 File Offset: 0x0021EB70
		public override SPRemoteEventType EventType
		{
			get
			{
				return SPRemoteEventType.AppInstalled;
			}
		}

		// Token: 0x170012EB RID: 4843
		// (get) Token: 0x060044FA RID: 17658 RVA: 0x00220977 File Offset: 0x0021EB77
		public override bool ShouldCalloutOnDeploy
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170012EC RID: 4844
		// (get) Token: 0x060044FB RID: 17659 RVA: 0x0022097A File Offset: 0x0021EB7A
		public override bool ShouldCalloutOnRollback
		{
			get
			{
				return false;
			}
		}
	}
}
