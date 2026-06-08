using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.26.8", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
internal class UpdatePermissionForWebConfig : SPWebConfigIisSiteAction
{
	public override string Description => "Update Permission List for file web.config.";

	public override void Upgrade()
	{
		SPApplicationPool applicationPool = base.WebApplication.ApplicationPool;
		if (null != base.WebApplication.Farm && !base.WebApplication.Farm.SkipUpdateWebConfigPermission)
		{
			SPUtility.UpdatePermissionForWebConfig(base.AppWebConfigPath, applicationPool);
		}
	}
}
