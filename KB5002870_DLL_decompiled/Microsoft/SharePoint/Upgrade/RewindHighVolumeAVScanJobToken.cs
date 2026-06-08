using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.7.0")]
internal class RewindHighVolumeAVScanJobToken : SPContentDatabaseAction2
{
	public override string Description => "Rewinds the HighVolume AV Scan job token";

	public override void Upgrade()
	{
		SPDocumentChangeProcessingJob.RewindJobProgress(base.ContentDatabase, SPDocumentChangeProcessingJob.GetUniqueTokenName<SPHighVolumeWriteAntivirusIncJob>(), SPDocumentChangeProcessingJob.GetUniqueTokenName<SPAntivirusScanningChangeJob>());
	}
}
