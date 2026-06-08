namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.1.0")]
internal class UpgradeToPersistedObjectWnsSettings : SPWebApplicationAction
{
	public override string Description => "Removes the serialized entry for WnsSettings in the serialized string of the SPWebApplication.";

	public override void Upgrade()
	{
	}
}
