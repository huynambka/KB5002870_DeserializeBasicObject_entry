namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.30.0")]
internal class UpgradeLogUploadV2MaxSecondsBetweenBatches : SPWebApplicationAction
{
	public override string Description => "Updates sync client policy settings for LogUploadV2MaxSecondsBetweenBatches.";

	public override void Upgrade()
	{
	}
}
