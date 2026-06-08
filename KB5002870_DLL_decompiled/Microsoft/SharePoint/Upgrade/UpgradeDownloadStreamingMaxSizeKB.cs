namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.25.0")]
internal class UpgradeDownloadStreamingMaxSizeKB : SPWebApplicationAction
{
	public override string Description => "Updates sync client policy settings.";

	public override void Upgrade()
	{
	}
}
