using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.26.2")]
internal sealed class UpdateSPFarmAllowedSafeDomain : SPFarmAction
{
	public override string Description => "Initilize SPFarm Allowed Safe Domain.";

	public override void Upgrade()
	{
		SPFarm farm = base.Farm;
		if (farm == null)
		{
			throw new SPUpgradeException("Farm is null.");
		}
		_ = farm.AllowedSafeDomain;
	}
}
