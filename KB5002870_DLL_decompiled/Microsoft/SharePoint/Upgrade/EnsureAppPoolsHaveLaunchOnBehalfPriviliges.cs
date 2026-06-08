using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.13.0")]
internal class EnsureAppPoolsHaveLaunchOnBehalfPriviliges : SPServerAction
{
	public override string Description => "Ensure application pool accounts have launchonbehalf priviligese.";

	public override void Upgrade()
	{
		base.Log.InfoTag(2458499u, "Getting upgraded SPServer object.");
		SPServer sPServer = base.UpgradableObject as SPServer;
		base.Log.InfoTag(2458500u, "Getting local SPFarm object.");
		SPFarm farm = sPServer.Farm;
		base.Log.InfoTag(2458501u, "Getting all application pool accounts");
		SPWebServiceCollection sPWebServiceCollection = new SPWebServiceCollection(farm);
		foreach (SPWebService item in sPWebServiceCollection)
		{
			foreach (SPWebApplication webApplication in item.WebApplications)
			{
				SPApplicationPool applicationPool = webApplication.ApplicationPool;
				if (null != applicationPool)
				{
					base.Log.InfoTag(2458502u, "AddLaunchOnBehalfOfPrivileges to app pool {0}", applicationPool.Username);
					SPProvisioningAssistant.AddLaunchOnBehalfOfPrivileges(applicationPool.Username);
				}
			}
		}
		base.Log.InfoTag(2458503u, "End of EnsureAppPoolsHaveLaunchOnBehalfPriviliges");
	}
}
