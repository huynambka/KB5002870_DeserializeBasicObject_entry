using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class SchedulerMonitorNonYieldingRmRingBufferRecorded : SqlExtendedEvent
{
	public uint Id { get; set; }

	public ulong Timestamp { get; set; }

	public SqlosEventOpcode Opcode { get; set; }

	public ushort NodeId { get; set; }

	public long Worker { get; set; }

	public ulong Yields { get; set; }

	public uint WorkerUtilization { get; set; }

	public uint ProcessUtilization { get; set; }

	public uint SystemIdle { get; set; }

	public ulong UserModeTime { get; set; }

	public ulong KernelModeTime { get; set; }

	public uint PageFaults { get; set; }

	public ulong WorkingSetDelta { get; set; }

	public uint MemoryUtilization { get; set; }

	public long MemoryAllocated { get; set; }

	public long[] CallStack { get; set; }

	public override string EventName => "sqlos.scheduler_monitor_non_yielding_rm_ring_buffer_recorded";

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
			Opcode = (SqlosEventOpcode)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			NodeId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			Worker = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			Yields = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			WorkerUtilization = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			ProcessUtilization = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			SystemIdle = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 9:
			UserModeTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 10:
			KernelModeTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 11:
			PageFaults = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 12:
			WorkingSetDelta = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 13:
			MemoryUtilization = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 14:
			MemoryAllocated = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 15:
			CallStack = SqlExtendedEvent.ConvertStringInt64Array(value);
			break;
		}
	}
}
