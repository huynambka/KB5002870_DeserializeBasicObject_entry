using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.7.0")]
internal class EnsureUsageManagerInstance : SPServerAction
{
	public override string Description => "Ensuring that an instance of the Microsoft SharePoint Foundation Usage Manager is installed for upgrading farms.";

	public override void Upgrade()
	{
		base.Log.InfoTag(2458461u, "Getting upgraded SPServer object.");
		SPServer sPServer = base.UpgradableObject as SPServer;
		if (null == sPServer)
		{
			throw new SPUpgradeException("Can't create usage manager instance because SPServer is null.");
		}
		base.Log.InfoTag(2458462u, "Getting local SPFarm object.");
		SPFarm farm = sPServer.Farm;
		if (null == farm)
		{
			throw new SPUpgradeException("Can't create usage manager instance because SPServer.Farm is null.");
		}
		base.Log.InfoTag(2455234u, "Ensuring usage manager instance.");
		SPUsageManager sPUsageManager = farm.GetChild<SPUsageManager>();
		if (sPUsageManager == null)
		{
			base.Log.InfoTag(2455235u, "Creating Usage Manager instance...");
			sPUsageManager = new SPUsageManager(farm);
			base.Log.InfoTag(2455236u, "Setting default values for Usage Manager.");
			bool flag = false;
			string currentGenericSetupPath = Microsoft.SharePoint.Utilities.SPUtility.GetCurrentGenericSetupPath("Logs");
			base.Log.InfoTag(2455237u, "Initializing usage logging enabled to '{0}'.", flag);
			sPUsageManager.LoggingEnabled = flag;
			base.Log.InfoTag(2455238u, "Initializing usage log directory to '{0}'.", currentGenericSetupPath);
			sPUsageManager.UsageLogDir = currentGenericSetupPath;
			base.Log.InfoTag(2455239u, "Updating Usage Manager object...");
			sPUsageManager.Update(ensure: true);
		}
		base.Log.InfoTag(2455240u, "Provisioning Usage Manager locally...");
		sPUsageManager.Provision();
		base.Log.InfoTag(2455241u, "SPUsageManager has been provisioned in local server.");
	}
}
