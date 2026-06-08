namespace Microsoft.Office.Server.Search.Monitoring;

public enum Metric
{
	Unspecified,
	CrawlProcessingPerActivity,
	CrawlProcessingPerComponent,
	CrawlLatency,
	HighPriorityTransactions,
	CrawlQueue,
	CrawlRatePerContentSource,
	CrawlRatePerContentSourceSummary,
	CrawlRatePerType,
	CrawlRatePerTypeSummary,
	CrawlLoad,
	CrawlLatencySummary,
	SharePointBackendQueryLatency,
	QueryLatency,
	QueryLatencyTrend,
	FederationQueryLatency,
	SubFlowQueryLatency,
	DocumentProcessingActivity,
	IndexEngineQueryLatency,
	DefaultSharePointFlowQueryLatency,
	LocalSharePointFlowQueryLatency,
	PeopleSearchFlowQueryLatency,
	CrawlFreshness,
	CPUUsage,
	MemoryUsage,
	CPUMemoryCombinedUsage,
	CrawlFreshnessSummary
}
