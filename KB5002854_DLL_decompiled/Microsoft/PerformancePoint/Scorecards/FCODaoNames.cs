namespace Microsoft.PerformancePoint.Scorecards;

public static class FCODaoNames
{
	public const string SPScorecard = "ScorecardSPDao";

	public const string SPKpi = "KpiSPDao";

	public const string ReportView = "ReportViewDao";

	public const string SPReportView = "ReportViewSPDao";

	public const string SPDataSource = "DataSourceSPDao";

	public const string SPIndicator = "IndicatorSPDao";

	public const string SPFilter = "FilterSPDao";

	public const string SPDashboard = "DashboardSPDao";

	public const string TempReportView = "TempReportViewDao";

	public static FCOContentType GetContentType(string fcoContentType)
	{
		switch (fcoContentType)
		{
		case "DashboardSPDao":
			return FCOContentType.PpsDashboard;
		case "DataSourceSPDao":
			return FCOContentType.PpsDataSource;
		case "FilterSPDao":
			return FCOContentType.PpsFilter;
		case "IndicatorSPDao":
			return FCOContentType.PpsIndicator;
		case "KpiSPDao":
			return FCOContentType.PpsKpi;
		case "ReportViewDao":
		case "ReportViewSPDao":
		case "TempReportViewDao":
			return FCOContentType.PpsReportView;
		case "ScorecardSPDao":
			return FCOContentType.PpsScorecard;
		default:
			return FCOContentType.None;
		}
	}
}
