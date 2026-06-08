namespace Microsoft.Office.Server.Search.Administration;

internal enum TopologyCommitJobStage : uint
{
	None,
	ProvisioningServiceInstances,
	InitializingAdminSettings,
	CleaningUpOldTopology,
	CreatingPropertyStores,
	ActivatingQueryTopology,
	DeletingPropertyStores,
	CreatingCrawlStores,
	CreatingLinksStores,
	ActivatingCrawlTopology,
	DeletingCrawlStores,
	DeletingLinksStores,
	CreatingAnalyticsReportingStores,
	DeletingAnalyticsReportingStores,
	Finished,
	CancelingQueryTopologyChanges,
	CancelingCrawlTopologyChanges,
	CancelFinished,
	InitializingSearchSettingsDatabase
}
