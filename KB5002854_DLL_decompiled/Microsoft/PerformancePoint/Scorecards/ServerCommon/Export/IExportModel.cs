using System.Collections;
using Microsoft.PerformancePoint.Scorecards.Indicators;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon.Export;

public abstract class IExportModel
{
	public abstract bool SuccessfullyInitialized { get; }

	public abstract ScorecardCollection GetScorecards();

	public abstract IndicatorCollection GetIndicators();

	public abstract KpiCollection GetKpis();

	public abstract Hashtable GetGridViews();

	public abstract Hashtable GetReportViews();
}
