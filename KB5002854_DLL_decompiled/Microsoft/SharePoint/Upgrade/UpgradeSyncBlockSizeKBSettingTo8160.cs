namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.11.0")]
internal class UpgradeSyncBlockSizeKBSettingTo8160 : SPWebApplicationAction
{
	public override string Description => "Sets Upload and Download BlockSizeKB to 8160.";

	public override void Upgrade()
	{
	}
}
