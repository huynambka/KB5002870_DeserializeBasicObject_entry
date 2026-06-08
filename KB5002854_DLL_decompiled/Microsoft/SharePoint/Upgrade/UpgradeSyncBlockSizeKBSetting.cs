namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.10.0")]
internal class UpgradeSyncBlockSizeKBSetting : SPWebApplicationAction
{
	public override string Description => "Sets Upload and Download BlockSizeKB to 4080.";

	public override void Upgrade()
	{
	}
}
