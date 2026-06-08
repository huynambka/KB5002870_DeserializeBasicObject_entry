using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class PlanCacheCacheAttempt : SqlDenaliExtendedEvent
{
	public ulong Count { get; set; }

	public ulong CacheEntryType { get; set; }

	public override string EventName => "sqlserver.plan_cache_cache_attempt";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			CacheEntryType = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
