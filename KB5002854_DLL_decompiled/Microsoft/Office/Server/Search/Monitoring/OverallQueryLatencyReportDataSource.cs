namespace Microsoft.Office.Server.Search.Monitoring;

public class OverallQueryLatencyReportDataSource : QueryReportDataSource
{
	internal override string ReportingComponentName => "Overall";

	protected override string GetSprocName()
	{
		if (AreAllAggregatedFiltersAvailable())
		{
			return "Search_GetQueryLatencyAggregated";
		}
		return "Search_GetQueryLatencyVerbose";
	}
}
