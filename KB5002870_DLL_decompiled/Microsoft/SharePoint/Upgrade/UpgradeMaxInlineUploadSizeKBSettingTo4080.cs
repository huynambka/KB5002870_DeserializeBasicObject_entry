namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.18.0")]
internal class UpgradeMaxInlineUploadSizeKBSettingTo4080 : SPWebApplicationAction
{
	public override string Description => "Sets MaxInlineUploadSizeKB to 4080.";

	public override void Upgrade()
	{
	}
}
