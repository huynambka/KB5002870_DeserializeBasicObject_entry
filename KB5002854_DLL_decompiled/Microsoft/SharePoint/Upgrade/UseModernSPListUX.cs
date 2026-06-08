using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.19.0")]
internal sealed class UseModernSPListUX : SPFarmAction
{
	public override string Description => "Update SP List user experience.";

	public override void Upgrade()
	{
		if (base.Farm == null)
		{
			throw new SPUpgradeException("Farm is null.");
		}
		base.Farm.SPListUserExperienceVersion = SPListUserExperienceVersion.Version2;
		base.Farm.Update();
		base.Log.InfoTag(25514527u, "Updated SP List user experience version to Version2");
	}
}
