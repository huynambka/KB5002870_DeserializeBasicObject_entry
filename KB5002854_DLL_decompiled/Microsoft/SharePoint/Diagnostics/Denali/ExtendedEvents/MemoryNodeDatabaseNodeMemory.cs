using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class MemoryNodeDatabaseNodeMemory : SqlDenaliExtendedEvent
{
	public ulong Count { get; set; }

	public ushort NodeId { get; set; }

	public override string EventName => "sqlserver.memory_node_database_node_memory";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			NodeId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
