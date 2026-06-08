namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.36.0")]
internal class UpgradeQosCollectionEnabled : SPWebApplicationAction
{
	public override string Description => "Updates sync client policy settings.";

	public override void Upgrade()
	{
	}
}
