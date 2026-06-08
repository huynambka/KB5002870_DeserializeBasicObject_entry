using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrDumpPrimaryProgress : SqlDenaliExtendedEvent
{
	public ulong SendQueueSize { get; set; }

	public string CommonRedoLsn { get; set; }

	public string TruncationLsn { get; set; }

	public Guid MessageLogId { get; set; }

	public override string EventName => "sqlserver.hadr_dump_primary_progress";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			SendQueueSize = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			CommonRedoLsn = value;
			break;
		case 2:
			TruncationLsn = value;
			break;
		case 3:
			MessageLogId = Guid.Parse(value);
			break;
		}
	}
}
