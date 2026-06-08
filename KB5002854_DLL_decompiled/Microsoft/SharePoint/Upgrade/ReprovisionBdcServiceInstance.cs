using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.SharedService;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.12.0")]
internal class ReprovisionBdcServiceInstance : SPServerAction
{
	public override string Description => "Re-provision the Bdc service instance.";

	public override void Upgrade()
	{
		SPServer sPServer = base.UpgradableObject as SPServer;
		if (null == sPServer)
		{
			return;
		}
		BdcServiceInstance value = sPServer.ServiceInstances.GetValue<BdcServiceInstance>();
		if (null == value)
		{
			base.Log.WarningTag(2458496u, "Unable to find the Bdc service instance for the current server.");
		}
		else if (value.Status == SPObjectStatus.Online)
		{
			try
			{
				value.Provision();
				base.Log.InfoTag(2458497u, "Successfully re-provisioned the Bdc service instance.");
			}
			catch (Exception exception)
			{
				base.Log.WarningTag(2458498u, "An error occurred while re-provisioning the Bdc service instance.", exception);
			}
		}
	}
}
