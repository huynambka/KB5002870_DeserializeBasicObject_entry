using System;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public enum KpiPattern
{
	IncreasingIsBetter,
	DecreasingIsBetter,
	CloserToTargetIsBetter
}
