using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class SortStateChangeTracing : SqlDenaliExtendedEvent
{
	public ulong RowsetId { get; set; }

	public ulong AllocationUnitId { get; set; }

	public uint DatabaseId { get; set; }

	public ushort FilegroupId { get; set; }

	public SqlserverSortSubevents EventId { get; set; }

	public override string EventName => "sqlserver.sort_state_change_tracing";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			RowsetId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			AllocationUnitId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			FilegroupId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			EventId = (SqlserverSortSubevents)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
