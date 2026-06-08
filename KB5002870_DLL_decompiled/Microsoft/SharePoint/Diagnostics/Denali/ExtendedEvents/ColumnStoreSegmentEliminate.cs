using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class ColumnStoreSegmentEliminate : SqlDenaliExtendedEvent
{
	public ushort TransactionIdHigh { get; set; }

	public uint TransactionIdLow { get; set; }

	public ulong RowsetId { get; set; }

	public uint RowgroupId { get; set; }

	public override string EventName => "sqlserver.column_store_segment_eliminate";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			TransactionIdHigh = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			TransactionIdLow = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			RowsetId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			RowgroupId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
