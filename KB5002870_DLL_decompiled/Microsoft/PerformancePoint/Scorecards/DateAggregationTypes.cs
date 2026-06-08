using System;

namespace Microsoft.PerformancePoint.Scorecards;

[Flags]
public enum DateAggregationTypes
{
	None = 0,
	Second = 1,
	Minute = 2,
	Hour = 4,
	Day = 8,
	Week = 0x10,
	Month = 0x20,
	Quarter = 0x40,
	Year = 0x80,
	Semester = 0x100
}
