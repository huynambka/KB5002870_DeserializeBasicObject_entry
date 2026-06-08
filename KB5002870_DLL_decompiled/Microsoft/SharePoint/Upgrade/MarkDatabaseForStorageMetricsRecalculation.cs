using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.4.0")]
internal class MarkDatabaseForStorageMetricsRecalculation : SPContentDatabaseAction2
{
	public override string Description => "Marks database for storage metrics recalculation";

	public override void Upgrade()
	{
		SPContentDatabase sPContentDatabase = base.UpgradableObject as SPContentDatabase;
		sPContentDatabase.SetDatabaseInformation("StorageMetricsJobLastProcessedTime", "0");
	}
}
