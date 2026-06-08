using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class LogPoolMemoryStatus : SqlDenaliExtendedEvent
{
	public SqlserverResourceNotification MemoryStatus { get; set; }

	public ulong Stamp { get; set; }

	public override string EventName => "sqlserver.log_pool_memory_status";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			MemoryStatus = (SqlserverResourceNotification)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			Stamp = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
