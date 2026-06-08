using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class ProcessInvalidateCacheLogrec : SqlDenaliExtendedEvent
{
	public uint CacheType { get; set; }

	public string Keys { get; set; }

	public override string EventName => "sqlserver.process_invalidate_cache_logrec";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			CacheType = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			Keys = value;
			break;
		}
	}
}
