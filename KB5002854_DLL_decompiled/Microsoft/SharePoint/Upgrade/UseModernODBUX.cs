using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.12.0")]
internal sealed class UseModernODBUX : SPFarmAction
{
	public override string Description => "Update OneDrive for Business user experience.";

	public override void Upgrade()
	{
		if (base.Farm == null)
		{
			throw new SPUpgradeException("Farm is null.");
		}
		base.Farm.OneDriveUserExperienceVersion = OneDriveUserExperienceVersion.Version2;
		base.Farm.Update();
		base.Log.InfoTag(20046593u, "Updated OneDrive for Business user experience version to Version2");
	}
}
