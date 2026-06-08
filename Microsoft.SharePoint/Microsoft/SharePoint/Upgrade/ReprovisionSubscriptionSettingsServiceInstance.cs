using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032E0 RID: 13024
	[TargetSchemaVersion("4.0.11.0")]
	internal class ReprovisionSubscriptionSettingsServiceInstance : SPServerAction
	{
		// Token: 0x17009E79 RID: 40569
		// (get) Token: 0x0601EAC8 RID: 125640 RVA: 0x00A8A8F0 File Offset: 0x00A88AF0
		public override string Description
		{
			get
			{
				return "Re-provision the subscription settings service instance.";
			}
		}

		// Token: 0x0601EAC9 RID: 125641 RVA: 0x00A8A8F8 File Offset: 0x00A88AF8
		public override void Upgrade()
		{
			SPServer spserver = base.UpgradableObject as SPServer;
			if (null == spserver)
			{
				return;
			}
			SPSubscriptionSettingsServiceInstance value = spserver.ServiceInstances.GetValue<SPSubscriptionSettingsServiceInstance>();
			if (null == value)
			{
				base.Log.WarningTag(2458465U, "Unable to find the service instance for the current server.");
				return;
			}
			if (value.Status == SPObjectStatus.Online)
			{
				try
				{
					value.Provision();
					base.Log.InfoTag(2458466U, "Successfully re-provisioned the service instance.");
				}
				catch (Exception ex)
				{
					base.Log.WarningTag(2458467U, "An error occurred while re-provisioning the service instance.", ex);
				}
			}
		}
	}
}
