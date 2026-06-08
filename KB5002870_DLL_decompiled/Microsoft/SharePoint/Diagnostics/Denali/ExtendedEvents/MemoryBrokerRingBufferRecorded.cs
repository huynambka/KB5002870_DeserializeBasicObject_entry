using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class MemoryBrokerRingBufferRecorded : SqlDenaliExtendedEvent
{
	public uint Id { get; set; }

	public ulong Timestamp { get; set; }

	public uint DeltaTime { get; set; }

	public long MemoryRatio { get; set; }

	public long NewTarget { get; set; }

	public long Overall { get; set; }

	public long Rate { get; set; }

	public long CurrentlyPredicated { get; set; }

	public long CurrentlyAllocated { get; set; }

	public long PreviouslyAllocated { get; set; }

	public string Broker { get; set; }

	public string Notification { get; set; }

	public long[] CallStack { get; set; }

	public override string EventName => "sqlos.memory_broker_ring_buffer_recorded";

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
			DeltaTime = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			MemoryRatio = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			NewTarget = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			Overall = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			Rate = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			CurrentlyPredicated = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			CurrentlyAllocated = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 9:
			PreviouslyAllocated = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 10:
			Broker = value;
			break;
		case 11:
			Notification = value;
			break;
		case 12:
			CallStack = SqlExtendedEvent.ConvertStringInt64Array(value);
			break;
		}
	}
}
