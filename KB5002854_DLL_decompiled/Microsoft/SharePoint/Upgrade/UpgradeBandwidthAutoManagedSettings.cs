namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.21.0")]
internal class UpgradeBandwidthAutoManagedSettings : SPWebApplicationAction
{
	public override string Description => "Updates sync client policy settings for bandwidth.";

	public override void Upgrade()
	{
	}
}
