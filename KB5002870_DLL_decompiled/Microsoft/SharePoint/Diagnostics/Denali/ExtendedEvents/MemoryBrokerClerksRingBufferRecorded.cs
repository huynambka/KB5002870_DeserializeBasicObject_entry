using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class MemoryBrokerClerksRingBufferRecorded : SqlDenaliExtendedEvent
{
	public uint Id { get; set; }

	public ulong Timestamp { get; set; }

	public long TotalPages { get; set; }

	public long SimulatedPages { get; set; }

	public double SimulationBenefit { get; set; }

	public double InternalBenefit { get; set; }

	public double ExternalBenefit { get; set; }

	public double ValueOfMemory { get; set; }

	public long PeriodicFreedPages { get; set; }

	public long InternalFreedPages { get; set; }

	public string ClerkName { get; set; }

	public long[] CallStack { get; set; }

	public override string EventName => "sqlos.memory_broker_clerks_ring_buffer_recorded";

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
			TotalPages = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			SimulatedPages = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			SimulationBenefit = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			InternalBenefit = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			ExternalBenefit = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			ValueOfMemory = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			PeriodicFreedPages = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 9:
			InternalFreedPages = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 10:
			ClerkName = value;
			break;
		case 11:
			CallStack = SqlExtendedEvent.ConvertStringInt64Array(value);
			break;
		}
	}
}
