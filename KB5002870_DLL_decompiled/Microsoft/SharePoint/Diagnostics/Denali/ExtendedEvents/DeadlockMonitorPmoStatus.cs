using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class DeadlockMonitorPmoStatus : SqlDenaliExtendedEvent
{
	public ulong CountCycles { get; set; }

	public ushort Checkpoint { get; set; }

	public string PmoMark { get; set; }

	public uint PmoPagesAlloc { get; set; }

	public uint RingbufferPmoPagesAlloc { get; set; }

	public uint XmlDeadlockReportPmoPagesAlloc { get; set; }

	public override string EventName => "sqlserver.deadlock_monitor_pmo_status";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			CountCycles = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			Checkpoint = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			PmoMark = value;
			break;
		case 3:
			PmoPagesAlloc = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			RingbufferPmoPagesAlloc = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			XmlDeadlockReportPmoPagesAlloc = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
