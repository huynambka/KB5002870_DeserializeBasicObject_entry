using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class ServerMemoryChange : SqlDenaliExtendedEvent
{
	public SqlserverMemoryChangeType MemoryChange { get; set; }

	public uint NewMemorySizeMb { get; set; }

	public override string EventName => "sqlserver.server_memory_change";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			MemoryChange = (SqlserverMemoryChangeType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			NewMemorySizeMb = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
