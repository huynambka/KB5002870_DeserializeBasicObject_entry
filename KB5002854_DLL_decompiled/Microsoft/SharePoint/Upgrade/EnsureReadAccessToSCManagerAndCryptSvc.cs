using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.1.0")]
internal class EnsureReadAccessToSCManagerAndCryptSvc : SPServerAction
{
	public override string Description => "Ensuring that WSS_WPG has read access to the cryptsvc windows service.";

	public override void Upgrade()
	{
		base.Log.InfoTag(2458504u, "Getting upgraded SPServer object.");
		SPServer sPServer = base.UpgradableObject as SPServer;
		if (null == sPServer)
		{
			throw new SPUpgradeException("Can't configure cryptsvc DACL because SPServer is null.");
		}
		SPServer.EnsureReadAccessToSCManagerAndCryptSvc();
		base.Log.InfoTag(2458505u, "WSS_WPG has been granted read rights to cryptsvc.");
	}
}
