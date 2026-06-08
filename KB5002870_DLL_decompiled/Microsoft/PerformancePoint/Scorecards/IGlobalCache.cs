using System;
using Microsoft.PerformancePoint.Scorecards.Indicators;

namespace Microsoft.PerformancePoint.Scorecards;

public interface IGlobalCache
{
	Kpi GetKpi(RepositoryLocation location);

	KpiMeasure GetKpiMeasure(RepositoryLocation kpiLocation, Guid kpiMeasureGuid);

	Scorecard GetScorecard(RepositoryLocation location);

	DataSource GetDataSource(RepositoryLocation location);

	Indicator GetIndicator(RepositoryLocation location);

	Filter GetFilter(RepositoryLocation location);

	ReportView GetReportView(RepositoryLocation location);

	Dashboard GetDashboard(RepositoryLocation location);
}
