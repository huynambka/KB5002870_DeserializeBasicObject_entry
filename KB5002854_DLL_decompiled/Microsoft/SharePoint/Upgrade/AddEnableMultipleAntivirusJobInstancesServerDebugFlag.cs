using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.2.0")]
internal sealed class AddEnableMultipleAntivirusJobInstancesServerDebugFlag : SPFarmAction
{
	public override string Description => "Upgrade action to add EnableMultipleAntivirusJobInstances server debug flag";

	public override void Upgrade()
	{
		base.Log.DebugTag(8935426u, "Starting AddEnableMultipleAntivirusJobInstancesServerDebugFlag upgrade action");
		SPFarm farm = base.Farm;
		if (null == farm)
		{
			throw new SPUpgradeException("Farm is null.");
		}
		if (SPGlobal.IsSPO && !farm.ServerDebugFlags.Contains(25035))
		{
			farm.ServerDebugFlags.Add(25035);
			farm.Update();
			base.Log.DebugTag(8935427u, "Set EnableMultipleAntivirusJobInstances server debug flag");
		}
		base.Log.DebugTag(8935428u, "Finished AddEnableMultipleAntivirusJobInstancesServerDebugFlag Upgrade");
	}
}
