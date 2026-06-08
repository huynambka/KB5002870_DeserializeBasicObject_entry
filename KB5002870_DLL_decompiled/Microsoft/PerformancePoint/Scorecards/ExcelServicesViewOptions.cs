using System;

namespace Microsoft.PerformancePoint.Scorecards;

[Flags]
public enum ExcelServicesViewOptions
{
	AllowInteractivity = 1,
	AllowParameterModification = 2,
	ShowWorkbookParameters = 4,
	AllowSorting = 8,
	AllowFiltering = 0x10,
	AllowHyperlinks = 0x20,
	AllowPivotSpecificOperations = 0x40,
	AllowPeriodicRefresh = 0x80,
	CloseWorkbookSessions = 0x100,
	AllowScratchPadMode = 0x200,
	DisplayFieldListTaskPane = 0x400
}
