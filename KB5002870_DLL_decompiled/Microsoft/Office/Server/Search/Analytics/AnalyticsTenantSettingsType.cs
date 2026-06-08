using System;

namespace Microsoft.Office.Server.Search.Analytics;

[Flags]
internal enum AnalyticsTenantSettingsType
{
	None = 0,
	EventTypeDefinition = 1,
	Filters = 2,
	All = 3
}
