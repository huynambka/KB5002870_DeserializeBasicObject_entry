using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.3.0")]
internal class FixDbIdInAVScanJobToken : SPContentDatabaseAction2
{
	public override string Description => "Fixes the DB Id in the AV Scan job token";

	public override void Upgrade()
	{
		SPDocumentChangeProcessingJob.FixChangeToken<SPAntivirusScanningChangeJob>(base.ContentDatabase);
	}
}
