using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class HostTaskRingBufferRecorded : SqlExtendedEvent
{
	public uint Id { get; set; }

	public ulong Timestamp { get; set; }

	public long HostTaskAddress { get; set; }

	public int ThreadAffinityCount { get; set; }

	public int LeaveRuntimeCount { get; set; }

	public int NonYieldingCount { get; set; }

	public string Action { get; set; }

	public string State { get; set; }

	public string AbortState { get; set; }

	public long[] CallStack { get; set; }

	public override string EventName => "sqlserver.host_task_ring_buffer_recorded";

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
			HostTaskAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			ThreadAffinityCount = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			LeaveRuntimeCount = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			NonYieldingCount = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			Action = value;
			break;
		case 7:
			State = value;
			break;
		case 8:
			AbortState = value;
			break;
		case 9:
			CallStack = SqlExtendedEvent.ConvertStringInt64Array(value);
			break;
		}
	}
}
