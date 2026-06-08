using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class SchedulerMonitorSystemHealthRingBufferRecorded : SqlDenaliExtendedEvent
{
	public uint Id { get; set; }

	public ulong Timestamp { get; set; }

	public uint ProcessUtilization { get; set; }

	public uint SystemIdle { get; set; }

	public ulong UserModeTime { get; set; }

	public ulong KernelModeTime { get; set; }

	public uint PageFaults { get; set; }

	public ulong WorkingSetDelta { get; set; }

	public uint MemoryUtilization { get; set; }

	public long[] CallStack { get; set; }

	public override string EventName => "sqlos.scheduler_monitor_system_health_ring_buffer_recorded";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Id = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			Timestamp = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			ProcessUtilization = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			SystemIdle = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			UserModeTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			KernelModeTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			PageFaults = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			WorkingSetDelta = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			MemoryUtilization = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 9:
			CallStack = SqlExtendedEvent.ConvertStringInt64Array(value);
			break;
		}
	}
}
