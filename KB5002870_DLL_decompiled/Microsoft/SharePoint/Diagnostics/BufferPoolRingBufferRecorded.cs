using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class BufferPoolRingBufferRecorded : SqlExtendedEvent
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

	public SqlserverBufferPoolFailureType FailureType { get; set; }

	public long Task { get; set; }

	public uint CommittedCount { get; set; }

	public uint CommittedTarget { get; set; }

	public uint FreeCount { get; set; }

	public uint HashedCount { get; set; }

	public uint StolenCount { get; set; }

	public uint ReservedCount { get; set; }

	public long[] CallStack { get; set; }

	public override string EventName => "sqlserver.buffer_pool_ring_buffer_recorded";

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
			FailureType = (SqlserverBufferPoolFailureType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 11:
			Task = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 12:
			CommittedCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 13:
			CommittedTarget = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 14:
			FreeCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 15:
			HashedCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 16:
			StolenCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 17:
			ReservedCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 18:
			CallStack = SqlExtendedEvent.ConvertStringInt64Array(value);
			break;
		}
	}
}
