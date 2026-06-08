namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.16.0")]
internal class UpgradeOutboundMailSettings2 : SPWebApplicationAction
{
	public override string Description => "Updates outbound mail settings on the SPWebApplication.";

	public override void Upgrade()
	{
	}
}
