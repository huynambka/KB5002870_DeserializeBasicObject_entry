using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class BufferPoolPageFreed : SqlDenaliExtendedEvent
{
	public string WorkerAddress { get; set; }

	public ulong NumberPages { get; set; }

	public ulong PageSize { get; set; }

	public ulong PageLocation { get; set; }

	public uint NumaNodeId { get; set; }

	public SqlserverStealOption StealOptions { get; set; }

	public override string EventName => "sqlserver.buffer_pool_page_freed";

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
			NumaNodeId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			StealOptions = (SqlserverStealOption)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
