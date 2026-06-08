namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.12.0", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
internal class AddOwinWebApiAssemblyBindingRedirect : SPWebConfigIisSiteAction
{
	public override string Description => "Stub action";

	public override void Upgrade()
	{
		base.Log.InfoTag(20448725u, Description + " {0}", base.AppWebConfigPath);
	}
}
