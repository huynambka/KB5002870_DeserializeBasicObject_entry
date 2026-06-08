using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class DeadlockMonitorSerializedLocalWaitForGraph : SqlDenaliExtendedEvent
{
	public ulong CountCycles { get; set; }

	public ushort Id { get; set; }

	public byte[] Obj { get; set; }

	public override string EventName => "sqlserver.deadlock_monitor_serialized_local_wait_for_graph";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			CountCycles = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			Id = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			Obj = SqlExtendedEvent.ConvertStringToByteArray(value);
			break;
		}
	}
}
