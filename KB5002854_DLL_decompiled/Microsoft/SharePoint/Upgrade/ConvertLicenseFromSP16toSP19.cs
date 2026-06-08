namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.23.0")]
internal sealed class ConvertLicenseFromSP16toSP19 : SPFarmAction
{
	public override string Description => "No-op";

	public override void Upgrade()
	{
	}
}
