using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.5.0", FromBuild = "12.0.0.4518", ToBuild = "16.0.0.0")]
internal class EnsureOutOfBoxFeaturesInstalledOnUpgrade : SPFarmAction
{
	public override string Description => "Ensure that OOB features are installed on upgrade.";

	public override void Upgrade()
	{
		SPFarmFactory.EnsureOutOfBoxFeaturesInstalled(base.Farm);
	}
}
