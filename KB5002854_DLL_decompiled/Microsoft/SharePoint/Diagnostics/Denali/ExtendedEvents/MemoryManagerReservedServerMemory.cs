using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class MemoryManagerReservedServerMemory : SqlDenaliExtendedEvent
{
	public ulong Count { get; set; }

	public override string EventName => "sqlserver.memory_manager_reserved_server_memory";

	public override void SetData(int id, string value)
	{
		if (id == 0)
		{
			Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
		}
	}
}
