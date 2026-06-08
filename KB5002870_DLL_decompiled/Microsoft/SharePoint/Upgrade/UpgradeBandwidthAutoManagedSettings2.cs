namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.26.0")]
internal class UpgradeBandwidthAutoManagedSettings2 : SPWebApplicationAction
{
	public override string Description => "Updates sync client policy settings for bandwidth.";

	public override void Upgrade()
	{
	}
}
