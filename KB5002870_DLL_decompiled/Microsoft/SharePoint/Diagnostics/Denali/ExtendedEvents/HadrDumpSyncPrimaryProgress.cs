using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrDumpSyncPrimaryProgress : SqlDenaliExtendedEvent
{
	public ulong HardenedLogBlockId { get; set; }

	public string HardenedLsn { get; set; }

	public Guid MessageLogId { get; set; }

	public override string EventName => "sqlserver.hadr_dump_sync_primary_progress";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			HardenedLogBlockId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			HardenedLsn = value;
			break;
		case 2:
			MessageLogId = Guid.Parse(value);
			break;
		}
	}
}
