namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.41.0")]
internal class UpdateHighWriteVolumeClassificationJobSettings : SPWebApplicationAction
{
	public override string Description => "Updates the settings for high volume classification job.";

	public override void Upgrade()
	{
	}
}
