namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.33.0")]
internal class UpgradeLogUploadV2MaxLogsInQueue : SPWebApplicationAction
{
	public override string Description => "Updates sync client policy settings for LogUploadV2MaxLogsInQueue.";

	public override void Upgrade()
	{
	}
}
