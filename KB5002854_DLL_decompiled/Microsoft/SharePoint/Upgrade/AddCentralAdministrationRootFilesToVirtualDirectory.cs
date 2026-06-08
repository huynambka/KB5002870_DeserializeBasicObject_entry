namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.25.0", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
internal class AddCentralAdministrationRootFilesToVirtualDirectory : SPWebConfigIisSiteAction
{
	public override string Description => "no-op action, do nothing.";

	public override void Upgrade()
	{
	}
}
