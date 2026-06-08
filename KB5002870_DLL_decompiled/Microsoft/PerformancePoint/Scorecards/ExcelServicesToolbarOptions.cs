using System;

namespace Microsoft.PerformancePoint.Scorecards;

[Flags]
public enum ExcelServicesToolbarOptions
{
	AllowInExcelOperations = 1,
	AllowRefreshConnections = 2,
	AllowRecalculation = 4,
	ShowVisibleItemButton = 8
}
