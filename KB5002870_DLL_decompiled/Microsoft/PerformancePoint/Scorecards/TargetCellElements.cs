using System;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public enum TargetCellElements
{
	Actual,
	ActualDataBar,
	Target,
	TargetDataBar,
	Score,
	ScoreDataBar,
	Indicator,
	IndicatorText,
	Variance,
	VarianceDataBar,
	NoValue
}
