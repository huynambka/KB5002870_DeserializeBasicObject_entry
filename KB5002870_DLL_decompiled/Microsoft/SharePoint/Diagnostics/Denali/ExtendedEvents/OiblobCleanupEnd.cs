using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class OiblobCleanupEnd : SqlDenaliExtendedEvent
{
	public ulong DatabaseId { get; set; }

	public ulong OwnerRowset { get; set; }

	public ulong TrackingTableRowset { get; set; }

	public ulong SecondaryRowset { get; set; }

	public SqlserverOibLobCleanupResult CleanupResult { get; set; }

	public override string EventName => "sqlserver.oiblob_cleanup_end";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			DatabaseId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			OwnerRowset = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			TrackingTableRowset = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			SecondaryRowset = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			CleanupResult = (SqlserverOibLobCleanupResult)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
