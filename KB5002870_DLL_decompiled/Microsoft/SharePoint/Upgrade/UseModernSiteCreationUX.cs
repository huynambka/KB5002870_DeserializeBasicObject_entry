using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.18.0")]
internal sealed class UseModernSiteCreationUX : SPFarmAction
{
	public override string Description => "Update site creation user experience.";

	public override void Upgrade()
	{
		if (base.Farm == null)
		{
			throw new SPUpgradeException("Farm is null.");
		}
		base.Farm.SiteCreationUserExperienceVersion = SiteCreationUserExperienceVersion.Version2;
		base.Farm.Update();
		base.Log.InfoTag(25514526u, "Updated Site Creation user experience version to Version2");
	}
}
