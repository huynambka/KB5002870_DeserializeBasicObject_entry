using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class LogFlushStart : SqlDenaliExtendedEvent
{
	public uint DatabaseId { get; set; }

	public uint FileId { get; set; }

	public ulong LogBlockId { get; set; }

	public uint WriteSize { get; set; }

	public uint Rows { get; set; }

	public uint PendingWrites { get; set; }

	public uint PendingBytes { get; set; }

	public override string EventName => "sqlserver.log_flush_start";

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
			Rows = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			PendingWrites = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			PendingBytes = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
