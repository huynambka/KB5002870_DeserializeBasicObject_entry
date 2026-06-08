using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.4.0")]
internal class EnsureUserCodeServiceInstance : SPServerAction
{
	public override string Description => "Ensure SharePoint Sandboxed Code service instance exists.";

	public override void Upgrade()
	{
		base.Log.InfoTag(2458436u, "Getting upgraded SPServer object.");
		SPServer sPServer = base.UpgradableObject as SPServer;
		base.Log.InfoTag(2458437u, "Got upgraded SPServer object.");
		if (null == sPServer)
		{
			base.Log.InfoTag(2458438u, "Upgraded SPServer object was NULL, throwing.");
			throw new SPUpgradeException("Can't create sandboxed code service instance because SPServer is null.");
		}
		base.Log.InfoTag(2458439u, "Getting local SPFarm object.");
		SPFarm farm = sPServer.Farm;
		base.Log.InfoTag(2458440u, "Got local SPFarm object.");
		if (null == farm)
		{
			base.Log.InfoTag(2458441u, "Local SPFarm object was NULL, throwning.");
			throw new SPUpgradeException("Can't create sandboxed code service instance because SPFarm.Local is null.");
		}
		base.Log.InfoTag(2458442u, "Ensuring UserCodeServiceInstance.");
		try
		{
			SPUserCodeServiceInstance.EnsureServiceInstance(farm, sPServer, SPServer.LocalServerRole);
		}
		catch (InvalidOperationException ex)
		{
			base.Log.InfoTag(2458443u, "Exception ensuring usercode service instance", ex);
			throw new SPUpgradeException(ex.Message, ex);
		}
		base.Log.InfoTag(2458444u, "Ensured UserCodeServiceInstance.");
		base.Log.InfoTag(2458445u, "SPUserCodeServiceInstance has been added to farm.");
	}
}
