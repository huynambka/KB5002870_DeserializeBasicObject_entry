using System;

namespace Microsoft.PerformancePoint.Scorecards.OlapReportViews;

[Serializable]
public enum AnalyticChartType
{
	None,
	Column,
	ColumnStacked,
	ColumnStacked100,
	Line,
	Pie,
	Bar,
	BarStacked,
	BarStacked100
}
