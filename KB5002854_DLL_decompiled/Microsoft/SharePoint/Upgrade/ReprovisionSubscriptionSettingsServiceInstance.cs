using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.11.0")]
internal class ReprovisionSubscriptionSettingsServiceInstance : SPServerAction
{
	public override string Description => "Re-provision the subscription settings service instance.";

	public override void Upgrade()
	{
		SPServer sPServer = base.UpgradableObject as SPServer;
		if (null == sPServer)
		{
			return;
		}
		SPSubscriptionSettingsServiceInstance value = sPServer.ServiceInstances.GetValue<SPSubscriptionSettingsServiceInstance>();
		if (null == value)
		{
			base.Log.WarningTag(2458465u, "Unable to find the service instance for the current server.");
		}
		else if (value.Status == SPObjectStatus.Online)
		{
			try
			{
				value.Provision();
				base.Log.InfoTag(2458466u, "Successfully re-provisioned the service instance.");
			}
			catch (Exception exception)
			{
				base.Log.WarningTag(2458467u, "An error occurred while re-provisioning the service instance.", exception);
			}
		}
	}
}
