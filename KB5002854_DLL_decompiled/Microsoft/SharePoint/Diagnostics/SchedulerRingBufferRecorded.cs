using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class SchedulerRingBufferRecorded : SqlExtendedEvent
{
	public uint Id { get; set; }

	public ulong Timestamp { get; set; }

	public long SchedulerAddress { get; set; }

	public ulong Ticks { get; set; }

	public long SourceWorker { get; set; }

	public long TargetWorker { get; set; }

	public ulong WorkerSignalTime { get; set; }

	public uint DiskIoCompleted { get; set; }

	public uint TimerExpired { get; set; }

	public string Action { get; set; }

	public long[] CallStack { get; set; }

	public override string EventName => "sqlos.scheduler_ring_buffer_recorded";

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
			SchedulerAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			Ticks = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			SourceWorker = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			TargetWorker = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			WorkerSignalTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			DiskIoCompleted = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			TimerExpired = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 9:
			Action = value;
			break;
		case 10:
			CallStack = SqlExtendedEvent.ConvertStringInt64Array(value);
			break;
		}
	}
}
