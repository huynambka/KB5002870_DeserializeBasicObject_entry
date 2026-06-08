namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.24.0")]
internal class ConvertLicenseFromSP16toSP192 : SPFarmAction
{
	public override string Description => "No-op";

	public override void Upgrade()
	{
	}
}
