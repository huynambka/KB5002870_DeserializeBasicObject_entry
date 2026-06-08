using System;

namespace Microsoft.PerformancePoint.Scorecards.Extensions;

[Flags]
public enum CustomFCOType
{
	None = 0,
	DataSource = 1,
	Filter = 2,
	ReportView = 4,
	All = 7
}
