using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.3.0")]
internal class EnsureUsageServiceInstance : SPServerAction
{
	public override string Description => "Ensuring that an instance of the Microsoft SharePoint Foundation Usage service is installed for upgrading farms.";

	public override void Upgrade()
	{
		base.Log.InfoTag(2458446u, "Getting upgraded SPServer object.");
		SPServer sPServer = base.UpgradableObject as SPServer;
		if (null == sPServer)
		{
			throw new SPUpgradeException("Can't create usage service instance because SPServer is null.");
		}
		base.Log.InfoTag(2458447u, "Getting local SPFarm object.");
		SPFarm farm = sPServer.Farm;
		if (null == farm)
		{
			throw new SPUpgradeException("Can't create usage service instance because SPFarm.Local is null.");
		}
		base.Log.InfoTag(2458448u, "Getting SPUsageService object.");
		SPUsageService service = SPUsageService.GetService(farm);
		if (null == service)
		{
			throw new SPUpgradeException("Can't create usage service instance because there's no usage service in the farm.");
		}
		base.Log.InfoTag(2458449u, "Creating usage service instance.");
		SPUsageServiceInstance newObj = new SPUsageServiceInstance(sPServer, service);
		base.Log.InfoTag(2458450u, "Ensuring SPUsageServiceInstance object in farm.");
		sPServer.ServiceInstances.Ensure(newObj);
		base.Log.InfoTag(2458451u, "SPUsageServiceInstance has been added to farm.");
	}
}
