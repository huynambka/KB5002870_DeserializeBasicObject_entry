using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class BufferPartitionFreeListRequests : SqlExtendedEvent
{
	public ulong Count { get; set; }

	public long Increment { get; set; }

	public uint PartitionId { get; set; }

	public override string EventName => "sqlserver.buffer_partition_free_list_requests";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			Increment = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			PartitionId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
