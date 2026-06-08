using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class MemoryNodeOomRingBufferRecorded : SqlDenaliExtendedEvent
{
	public uint Id { get; set; }

	public ulong Timestamp { get; set; }

	public uint MemoryUtilizationPct { get; set; }

	public ulong TotalPhysicalMemoryKb { get; set; }

	public ulong AvailablePhysicalMemoryKb { get; set; }

	public ulong TotalPageFileKb { get; set; }

	public ulong AvailablePageFileKb { get; set; }

	public ulong TotalVirtualAddressSpaceKb { get; set; }

	public ulong AvailableVirtualAddressSpaceKb { get; set; }

	public ulong AvailableExtendedVirtualAddressSpaceKb { get; set; }

	public int MemoryNodeId { get; set; }

	public ulong TargetKb { get; set; }

	public ulong ReservedKb { get; set; }

	public ulong CommittedKb { get; set; }

	public ulong SharedCommittedKb { get; set; }

	public ulong AweKb { get; set; }

	public ulong PagesKb { get; set; }

	public SqlosMemoryAllocationType Failure { get; set; }

	public ulong Resources { get; set; }

	public SqlosOomFactor Factor { get; set; }

	public uint LastError { get; set; }

	public string Task { get; set; }

	public uint PoolMetadataId { get; set; }

	public long[] CallStack { get; set; }

	public override string EventName => "sqlos.memory_node_oom_ring_buffer_recorded";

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
			MemoryUtilizationPct = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			TotalPhysicalMemoryKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			AvailablePhysicalMemoryKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			TotalPageFileKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			AvailablePageFileKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			TotalVirtualAddressSpaceKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			AvailableVirtualAddressSpaceKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 9:
			AvailableExtendedVirtualAddressSpaceKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 10:
			MemoryNodeId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 11:
			TargetKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 12:
			ReservedKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 13:
			CommittedKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 14:
			SharedCommittedKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 15:
			AweKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 16:
			PagesKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 17:
			Failure = (SqlosMemoryAllocationType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 18:
			Resources = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 19:
			Factor = (SqlosOomFactor)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 20:
			LastError = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 21:
			Task = value;
			break;
		case 22:
			PoolMetadataId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 23:
			CallStack = SqlExtendedEvent.ConvertStringInt64Array(value);
			break;
		}
	}
}
