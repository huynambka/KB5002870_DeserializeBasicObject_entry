using System;

namespace Microsoft.PerformancePoint.Scorecards;

[Flags]
[Serializable]
public enum FCOContentType
{
	None = 0,
	PpsDashboard = 2,
	PpsScorecard = 8,
	PpsKpi = 0x20,
	PpsReportView = 0x40,
	PpsIndicator = 0x100,
	PpsDataSource = 0x200,
	PpsFilter = 0x400
}
