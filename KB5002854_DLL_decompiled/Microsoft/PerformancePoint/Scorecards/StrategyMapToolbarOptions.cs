using System;

namespace Microsoft.PerformancePoint.Scorecards;

[Flags]
[Serializable]
public enum StrategyMapToolbarOptions
{
	None = 0,
	ShowToolbar = 1,
	ShowPage = 2,
	ShowScrollbars = 4,
	ShowPageTabs = 8
}
