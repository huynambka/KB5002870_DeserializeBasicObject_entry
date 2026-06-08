using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class AllocationRingBufferRecorded : SqlDenaliExtendedEvent
{
	public uint Id { get; set; }

	public ulong Timestamp { get; set; }

	public byte Event { get; set; }

	public short SessionId { get; set; }

	public byte EcId { get; set; }

	public short FileId { get; set; }

	public int PageId { get; set; }

	public int AuIdLong { get; set; }

	public short AuIdShort { get; set; }

	public ulong LsWsId { get; set; }

	public uint LsSubId { get; set; }

	public uint LsNestId { get; set; }

	public long[] CallStack { get; set; }

	public override string EventName => "sqlserver.allocation_ring_buffer_recorded";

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
			Event = Convert.ToByte(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			SessionId = Convert.ToInt16(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			EcId = Convert.ToByte(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			FileId = Convert.ToInt16(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			PageId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			AuIdLong = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			AuIdShort = Convert.ToInt16(value, CultureInfo.InvariantCulture);
			break;
		case 9:
			LsWsId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 10:
			LsSubId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 11:
			LsNestId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 12:
			CallStack = SqlExtendedEvent.ConvertStringInt64Array(value);
			break;
		}
	}
}
