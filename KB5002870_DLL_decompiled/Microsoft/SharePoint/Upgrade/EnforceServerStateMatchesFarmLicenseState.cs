using System.Text;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.6.0")]
internal class EnforceServerStateMatchesFarmLicenseState : SPServerAction
{
	public override string Description => "Enforeces that the products installed on local server match those installed in the farm.";

	public override void Upgrade()
	{
		SPServer sPServer = base.UpgradableObject as SPServer;
		try
		{
			sPServer.Farm.EnsureCurrentServerProductsMatchFarmProducts();
		}
		catch (SPException ex)
		{
			StringBuilder stringBuilder = new StringBuilder("Upgrade cannot continue because the list of products installed on the current server doesn't match the products installed in the farm. Ensure this server has the same set of products as installed in the farm, and then join this server to the farm\n\n");
			stringBuilder.Append(ex.Message);
			throw new SPUpgradeException(stringBuilder.ToString());
		}
	}
}
