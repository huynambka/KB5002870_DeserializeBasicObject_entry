namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.32.0")]
internal class AddHighVolumeAVJobAction : SPWebApplicationAction
{
	public override string Description => "Creates/updates the SPHighVolumeWriteAntivirusJob";

	public override void Upgrade()
	{
	}
}
