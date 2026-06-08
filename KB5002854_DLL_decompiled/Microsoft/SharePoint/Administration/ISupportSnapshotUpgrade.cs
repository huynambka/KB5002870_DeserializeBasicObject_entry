namespace Microsoft.SharePoint.Administration;

internal interface ISupportSnapshotUpgrade
{
	bool SupportsSnapshotUpgrade { get; set; }

	void CreateUpgradeSnapshot();

	void DrainConnections();

	void CreateUpgradeSnapshotAndDrainConnections();

	void RevertFromUpgradeSnapshot();

	void DeleteUpgradeSnapshot();
}
