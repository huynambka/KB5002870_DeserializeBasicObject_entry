namespace Microsoft.Office.Server.Search.Monitoring;

internal static class DataAccessConstants
{
	public const string NumberFormatting = "{0:N0}";

	public const int QueryTermsMaxLength = 4000;

	public const int QueryRuleNameMaxLength = 64;

	public const string GetCrawlPipeline = "Search_GetCrawlPipeline";

	public const string GetCrawlProcessingPerActivity = "Search_GetCrawlProcessingPerActivity";

	public const string GetCrawlProcessingPerComponent = "Search_GetCrawlProcessingPerComponent";

	public const string GetCrawlQueue = "Search_GetCrawlQueue";

	public const string GetCrawlLoad = "Search_GetCrawlLoad";

	public const string GetCrawlRatePerContentSource = "Search_GetCrawlRatePerContentSource";

	public const string GetCrawlRatePerContentSourceSummary = "Search_GetCrawlRatePerContentSourceSummary";

	public const string GetCrawlRatePerType = "Search_GetCrawlRatePerType";

	public const string GetCrawlRatePerTypeSummary = "Search_GetCrawlRatePerTypeSummary";

	public const string GetCrawlLatencySummary = "Search_GetCrawlLatencySummary";

	public const string GetQueryLatencyAggregated = "Search_GetQueryLatencyAggregated";

	public const string GetQueryLatencyVerbose = "Search_GetQueryLatencyVerbose";

	public const string GetQueryLatencyTrendAggregated = "Search_GetQueryLatencyTrendAggregated";

	public const string GetQueryLatencyTrendVerbose = "Search_GetQueryLatencyTrendVerbose";

	public const string GetFederationQueryLatencyAggregated = "Search_GetFederationQueryLatencyAggregated";

	public const string GetFederationQueryLatencyVerbose = "Search_GetFederationQueryLatencyVerbose";

	public const string GetSubFlowQueryLatencyAggregated = "Search_GetSubFlowLatencyAggregated";

	public const string GetSubFlowQueryLatencyVerbose = "Search_GetSubFlowLatencyVerbose";

	public const string GetIndexEngineQueryLatencyAggregated = "Search_GetIndexEngineQueryLatencyAggregated";

	public const string GetIndexEngineQueryLatencyVerbose = "Search_GetIndexEngineQueryLatencyVerbose";

	public const string GetDocumentProcessingActivity = "Search_GetDocumentProcessingActivity";

	public const string GetRecentStats = "Search_GetRecentStats";

	public const string GetSharePointBackendQueryLatency = "Search_GetSharePointBackendQueryLatency";

	public const string GetCrawlLatency = "Search_GetCrawlLatency";

	public const string GetHighPriorityTransactions = "Search_GetHighPriorityTransactions";

	public const string GetRepositoryTimePerCrawl = "Search_GetRepositoryTimePerCrawl";

	public const string GetCrawlFreshness = "Search_GetCrawlFreshness";

	public const string GetCrawlFreshnessSummary = "Search_GetCrawlFreshnessSummary";

	public const string GetQueryTags = "Search_GetQueryTags";

	public const string GetDictionaryManagementMonitoringData = "Search_GetDictionaryMonitoringPerFlowData";

	public const string GetDictionaryLastRunMonitoringData = "Search_GetDictionaryMonitoringLastRunData";

	public const string GetCPUUsage = "Search_GetCPUUsage";

	public const string GetMemoryUsage = "Search_GetMemoryUsage";

	public const string GetCPUMemoryCombinedUsage = "Search_GetCPUMemoryCombinedUsage";

	public const string ApplicationTypeTableType = "ApplicationTypeTableType";

	public const string ResultPageUrlTableType = "ResultPageUrlTableType";

	public const string ImsFlowTableType = "ImsFlowTableType";

	public const string MachineNameTableType = "MachineNameTableType";

	public const string FlowNameTableType = "FlowNameTableType";

	public const string TenantIdTableType = "TenantIdTableType";

	public const string ApplicationIdTagColumnName = "ApplicationId";

	public const string ApplicationTypeTagColumnName = "ApplicationType";

	public const string ResultPageUrlTagColumnName = "ResultPageUrl";

	public const string ImsFlowTagColumnName = "ImsFlow";

	public const string CustomTagsTagColumnName = "CustomTags";

	public const string DateTagColumnName = "LogTime";

	public const string MachineNameTagColumnName = "MachineName";

	public const string FlowNameColumnName = "FlowName";

	public const string TenantIdColumnName = "TenantId";

	public const string AvgGathererTimeColumnName = "AvgGathererTime";

	public const string AvgSQLTimeColumnName = "AvgSQLTime";

	public const string AvgCTSTimeColumnName = "AvgCTSTime";

	public const string AvgRepositoryTimeColumnName = "AvgRepositoryTime";

	public const string AvgHybridParserTimeColumnName = "AvgHybridParserTime";

	public const string AvgSPOTimeColumnName = "AvgSPOTime";

	public const string CrawlRateColumnName = "CrawlRate";

	public const string ItemsTotalColumnName = "ItemsTotal";

	public const string AddedModifiedTotalColumnName = "AddedModifiedTotal";

	public const string NotModifiedTotalColumnName = "NotModifiedTotal";

	public const string SecurityOnlyTotalColumnName = "SecurityOnlyTotal";

	public const string DeletedTotalColumnName = "DeletedTotal";

	public const string RetryTotalColumnName = "RetryTotal";

	public const string ErrorTotalColumnName = "ErrorTotal";

	public const string PerMinuteQueryTagsTable = "Search_PerMinuteQueryTags";

	public const string VerboseQueryTagsTable = "Search_VerboseQueryTags";

	public const string PerMinuteUIQueryLatencyTable = "Search_PerMinuteTotalUIQueryLatency";

	public const string VerboseUIQueryLatencyTable = "Search_VerboseUIQueryLatency";

	public const string PerMinuteOMQueryLatencyTable = "Search_PerMinuteTotalOMQueryLatency";

	public const string VerboseOMQueryLatencyTable = "Search_VerboseOMQueryLatency";

	public const string BucketedOMQueryLatencyTable = "Search_BucketedOMQueryLatency";

	public const string PerMinuteFlowLatencyTable = "Search_PerMinuteFlowLatency";

	public const string VerboseFlowLatencyTable = "Search_VerboseFlowLatency";

	public const string PerMinuteQuerySubFlowLatencyTable = "Search_PerMinuteQuerySubFlowTimings";

	public const string VerboseQuerySubFlowLatencyTable = "Search_VerboseQuerySubFlowTimings";

	public const string PerMinuteIndexLookupQueryLatencyTable = "Search_PerMinuteIndexLookupQueryLatency";

	public const string VerboseIndexLookupQueryLatencyTable = "Search_VerboseIndexLookupQueryLatency";

	public const string PerMinuteIndexEngineQueryLatencyTable = "Search_PerMinuteIndexEngineQueryLatency";

	public const string VerboseIndexEngineQueryLatencyTable = "Search_VerboseIndexEngineQueryLatency";

	public const string DiagnosticsCounterTable = "Search_DiagnosticsCounters";
}
