using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class ColumnStoreRowgroupReadaheadIssued : SqlDenaliExtendedEvent
{
	public uint RowgroupId { get; set; }

	public ulong HobtId { get; set; }

	public ulong AccessorId { get; set; }

	public override string EventName => "sqlserver.column_store_rowgroup_readahead_issued";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			RowgroupId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			HobtId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			AccessorId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
