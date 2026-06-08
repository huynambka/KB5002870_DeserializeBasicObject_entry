using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032E3 RID: 13027
	[TargetSchemaVersion("15.0.1.0")]
	internal class EnsureReadAccessToSCManagerAndCryptSvc : SPServerAction
	{
		// Token: 0x17009E7C RID: 40572
		// (get) Token: 0x0601EAD1 RID: 125649 RVA: 0x00A8AB94 File Offset: 0x00A88D94
		public override string Description
		{
			get
			{
				return "Ensuring that WSS_WPG has read access to the cryptsvc windows service.";
			}
		}

		// Token: 0x0601EAD2 RID: 125650 RVA: 0x00A8AB9C File Offset: 0x00A88D9C
		public override void Upgrade()
		{
			base.Log.InfoTag(2458504U, "Getting upgraded SPServer object.");
			SPServer spserver = base.UpgradableObject as SPServer;
			if (null == spserver)
			{
				throw new SPUpgradeException("Can't configure cryptsvc DACL because SPServer is null.");
			}
			SPServer.EnsureReadAccessToSCManagerAndCryptSvc();
			base.Log.InfoTag(2458505U, "WSS_WPG has been granted read rights to cryptsvc.");
		}
	}
}
