using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class LogFlushRetry : SqlDenaliExtendedEvent
{
	public uint DatabaseId { get; set; }

	public uint FileId { get; set; }

	public ulong LogBlockId { get; set; }

	public uint WriteSize { get; set; }

	public uint Error { get; set; }

	public override string EventName => "sqlserver.log_flush_retry";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			FileId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			LogBlockId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			WriteSize = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			Error = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
