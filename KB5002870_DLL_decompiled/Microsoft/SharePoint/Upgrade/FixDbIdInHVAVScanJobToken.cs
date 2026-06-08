using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.6.0")]
internal class FixDbIdInHVAVScanJobToken : SPContentDatabaseAction2
{
	public override string Description => "Fixes the DB Id in the HighVolume AV Scan job token";

	public override void Upgrade()
	{
		SPDocumentChangeProcessingJob.FixChangeToken<SPHighVolumeWriteAntivirusIncJob>(base.ContentDatabase);
	}
}
