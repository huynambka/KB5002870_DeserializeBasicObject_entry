using System;

namespace Microsoft.Office.Server.Search.Analytics;

[Flags]
public enum EventRollups
{
	SiteSubscriptionId = 1,
	SiteId = 2,
	ScopeId = 4
}
