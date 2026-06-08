using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.SharedService;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032E1 RID: 13025
	[TargetSchemaVersion("4.0.12.0")]
	internal class ReprovisionBdcServiceInstance : SPServerAction
	{
		// Token: 0x17009E7A RID: 40570
		// (get) Token: 0x0601EACB RID: 125643 RVA: 0x00A8A99C File Offset: 0x00A88B9C
		public override string Description
		{
			get
			{
				return "Re-provision the Bdc service instance.";
			}
		}

		// Token: 0x0601EACC RID: 125644 RVA: 0x00A8A9A4 File Offset: 0x00A88BA4
		public override void Upgrade()
		{
			SPServer spserver = base.UpgradableObject as SPServer;
			if (null == spserver)
			{
				return;
			}
			BdcServiceInstance value = spserver.ServiceInstances.GetValue<BdcServiceInstance>();
			if (null == value)
			{
				base.Log.WarningTag(2458496U, "Unable to find the Bdc service instance for the current server.");
				return;
			}
			if (value.Status == SPObjectStatus.Online)
			{
				try
				{
					value.Provision();
					base.Log.InfoTag(2458497U, "Successfully re-provisioned the Bdc service instance.");
				}
				catch (Exception ex)
				{
					base.Log.WarningTag(2458498U, "An error occurred while re-provisioning the Bdc service instance.", ex);
				}
			}
		}
	}
}
