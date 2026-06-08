namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.20.0")]
internal class UpgradeMaxClientMBTransferredPerDay : SPWebApplicationAction
{
	public override string Description => "Updates sync client policy settings.";

	public override void Upgrade()
	{
	}
}
