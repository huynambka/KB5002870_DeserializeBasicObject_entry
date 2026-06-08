using System;

namespace Microsoft.PerformancePoint.Scorecards;

[Flags]
public enum ScorecardNodeTypes
{
	None = 0,
	Member = 1,
	Kpi = 8,
	KpiActual = 0x20,
	KpiTarget = 0x40,
	ScorecardDetails = 0x80,
	DocumentLinks = 0x100,
	NamedSet = 0x200,
	Aggregate = 0x400
}
