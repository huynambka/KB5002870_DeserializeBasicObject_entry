namespace Microsoft.Office.Server.Search.Monitoring;

public class QueryLatencyTrendReportDataSource : QueryReportDataSource
{
	internal override string ReportingComponentName => "Overall";

	protected override string GetSprocName()
	{
		if ((base.Settings.LatencyTrendUseAggregation && AreAllAggregatedFiltersAvailable()) || !base.Settings.VerboseQueryMonitoring)
		{
			return "Search_GetQueryLatencyTrendAggregated";
		}
		return "Search_GetQueryLatencyTrendVerbose";
	}
}
