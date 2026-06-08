using System;

namespace Microsoft.Online.ServiceExtensions.ExtensibilitySchema;

[Serializable]
public enum SeriesChartType
{
	AreaChart = 3,
	ColumnChart = 2,
	LineChart = 1,
	Table = 4,
	Unspecified = 0
}
