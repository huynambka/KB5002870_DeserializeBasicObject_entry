namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.23.0", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
internal class EnableMultipleSiteBindings : SPWebConfigIisSiteAction
{
	public override string Description => "No-op action.";

	public override void Upgrade()
	{
	}
}
