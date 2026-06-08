using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class IoaffScanWorkerStart : SqlDenaliExtendedEvent
{
	public ulong Timestamp { get; set; }

	public string RangeGenerator { get; set; }

	public string Worker { get; set; }

	public uint WorkerId { get; set; }

	public uint SchedulerId { get; set; }

	public uint NodeId { get; set; }

	public override string EventName => "sqlserver.ioaff_scan_worker_start";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Timestamp = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			RangeGenerator = value;
			break;
		case 2:
			Worker = value;
			break;
		case 3:
			WorkerId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			SchedulerId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			NodeId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
