using System;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public enum RollupTypes
{
	None,
	AverageWeighted,
	WorstChild,
	IndicatorCount
}
