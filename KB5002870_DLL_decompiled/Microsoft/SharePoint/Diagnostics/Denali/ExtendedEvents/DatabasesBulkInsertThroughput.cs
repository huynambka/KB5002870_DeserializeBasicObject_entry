using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class DatabasesBulkInsertThroughput : SqlDenaliExtendedEvent
{
	public ulong Count { get; set; }

	public long Increment { get; set; }

	public uint DatabaseId { get; set; }

	public override string EventName => "sqlserver.databases_bulk_insert_throughput";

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
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
