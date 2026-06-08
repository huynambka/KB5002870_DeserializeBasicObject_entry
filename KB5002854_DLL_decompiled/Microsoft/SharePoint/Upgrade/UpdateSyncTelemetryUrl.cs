namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.42.0")]
internal class UpdateSyncTelemetryUrl : SPWebApplicationAction
{
	public override string Description => "Updates sync TelemetryUrl setting.";

	public override void Upgrade()
	{
	}
}
