using System;

namespace Microsoft.PerformancePoint.Scorecards;

[Flags]
public enum TimeIntelligenceCalculatedMemberConstructType
{
	None = 0,
	Simple = 1,
	Parallel = 2,
	Chain = 4,
	Full = 8
}
