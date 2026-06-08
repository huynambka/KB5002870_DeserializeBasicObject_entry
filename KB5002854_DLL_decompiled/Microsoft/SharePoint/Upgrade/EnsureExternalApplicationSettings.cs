namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.4.0")]
internal class EnsureExternalApplicationSettings : SPWebServiceAction
{
	public override string Description => "Ensure that ExternalApplicationSettings are created.";

	public override void Upgrade()
	{
		base.WebService.EnsureExternalApplicationSettings();
		base.WebService.Update();
	}
}
