using System;
using Microsoft.SharePoint.Packaging;
using Microsoft.SharePoint.RemoteApp;

namespace Microsoft.SharePoint.Lifecycle
{
	// Token: 0x020006EB RID: 1771
	internal sealed class SPAppOnUpgradedCalloutTask : SPAppLifecycleEventCalloutTask
	{
		// Token: 0x060044FD RID: 17661 RVA: 0x00220988 File Offset: 0x0021EB88
		public override Uri GetTokenizedUrl()
		{
			Uri upgradedEventEndpoint;
			using (SPAppPackage spappPackage = (SPAppPackage)SPPackageFactory.CreatePackage(base.GetAppPackageStream()))
			{
				upgradedEventEndpoint = spappPackage.AppManifest.UpgradedEventEndpoint;
			}
			return upgradedEventEndpoint;
		}

		// Token: 0x170012ED RID: 4845
		// (get) Token: 0x060044FE RID: 17662 RVA: 0x002209D0 File Offset: 0x0021EBD0
		public override SPRemoteEventType EventType
		{
			get
			{
				return SPRemoteEventType.AppUpgraded;
			}
		}

		// Token: 0x170012EE RID: 4846
		// (get) Token: 0x060044FF RID: 17663 RVA: 0x002209D7 File Offset: 0x0021EBD7
		public override bool ShouldCalloutOnDeploy
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170012EF RID: 4847
		// (get) Token: 0x06004500 RID: 17664 RVA: 0x002209DA File Offset: 0x0021EBDA
		public override bool ShouldCalloutOnRollback
		{
			get
			{
				return false;
			}
		}
	}
}
