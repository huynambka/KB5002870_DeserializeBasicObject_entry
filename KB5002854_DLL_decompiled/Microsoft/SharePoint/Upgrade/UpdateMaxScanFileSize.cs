namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.25.0")]
internal class UpdateMaxScanFileSize : SPWebServiceAction
{
	public override string Description => "Update MaxScanFileSize in Antivirus Settings.";

	public override void Upgrade()
	{
	}
}
