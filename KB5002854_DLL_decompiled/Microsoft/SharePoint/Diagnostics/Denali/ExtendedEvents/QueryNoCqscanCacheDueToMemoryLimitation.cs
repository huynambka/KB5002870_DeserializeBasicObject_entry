using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class QueryNoCqscanCacheDueToMemoryLimitation : SqlDenaliExtendedEvent
{
	public uint CacheThresholdKb { get; set; }

	public ulong RequestedMemoryKb { get; set; }

	public override string EventName => "sqlserver.query_no_cqscan_cache_due_to_memory_limitation";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			CacheThresholdKb = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			RequestedMemoryKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
