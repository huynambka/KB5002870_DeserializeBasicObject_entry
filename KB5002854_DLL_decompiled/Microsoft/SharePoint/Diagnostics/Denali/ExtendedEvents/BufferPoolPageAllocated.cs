using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class BufferPoolPageAllocated : SqlDenaliExtendedEvent
{
	public string WorkerAddress { get; set; }

	public ulong NumberPages { get; set; }

	public ulong PageSize { get; set; }

	public ulong PageLocation { get; set; }

	public SqlserverPageAllocatorType AllocatorType { get; set; }

	public uint NumaNodeId { get; set; }

	public SqlserverStealOption StealOptions { get; set; }

	public uint PoolId { get; set; }

	public override string EventName => "sqlserver.buffer_pool_page_allocated";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			WorkerAddress = value;
			break;
		case 1:
			NumberPages = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			PageSize = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			PageLocation = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			AllocatorType = (SqlserverPageAllocatorType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			NumaNodeId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			StealOptions = (SqlserverStealOption)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			PoolId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
