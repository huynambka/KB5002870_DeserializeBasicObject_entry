using System;

namespace Microsoft.PerformancePoint.Scorecards;

[Flags]
public enum ScorecardNamedSetType
{
	None = 0,
	NamedSet = 1,
	CustomFormula = 2,
	TimeFormula = 4
}
