using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class LogFlushRequested : SqlDenaliExtendedEvent
{
	public uint DatabaseId { get; set; }

	public SqlserverGroupCommitFlushReason Reason { get; set; }

	public uint Waiters { get; set; }

	public ulong LogBlockId { get; set; }

	public override string EventName => "sqlserver.log_flush_requested";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			Reason = (SqlserverGroupCommitFlushReason)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			Waiters = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			LogBlockId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
