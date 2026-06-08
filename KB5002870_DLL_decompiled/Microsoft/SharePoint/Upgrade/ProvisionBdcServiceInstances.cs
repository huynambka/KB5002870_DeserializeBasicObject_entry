using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.SharedService;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.10.0")]
internal class ProvisionBdcServiceInstances : SPServerAction
{
	public override string Description => "Starts BDC Service.";

	public override void Upgrade()
	{
		BdcService value = SPFarm.Local.Services.GetValue<BdcService>();
		if (value == null)
		{
			base.Log.InfoTag(2455252u, "BDC Service is not found on farm.");
			return;
		}
		if (value.Applications.Count == 0)
		{
			base.Log.InfoTag(2458463u, "There are no BDC Service Applications on farm. BDC service will not be started.");
			return;
		}
		SPServer sPServer = base.UpgradableObject as SPServer;
		try
		{
			BdcServiceInstance value2 = sPServer.ServiceInstances.GetValue<BdcServiceInstance>();
			if (value2 != null && value2.Status == SPObjectStatus.Offline)
			{
				value2.Provision();
			}
		}
		catch (Exception exception)
		{
			base.Log.ErrorTag(2458464u, "An error was encountered when starting Business Data Connectivity services on Server '{0}'. The services must be started manually.", exception, sPServer.Name);
		}
	}
}
