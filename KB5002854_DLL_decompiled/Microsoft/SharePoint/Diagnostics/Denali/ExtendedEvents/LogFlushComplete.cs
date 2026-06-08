using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class LogFlushComplete : SqlDenaliExtendedEvent
{
	public uint DatabaseId { get; set; }

	public uint FileId { get; set; }

	public ulong LogBlockId { get; set; }

	public ulong Duration { get; set; }

	public uint WriteSize { get; set; }

	public uint Rows { get; set; }

	public uint PendingWrites { get; set; }

	public uint PendingBytes { get; set; }

	public override string EventName => "sqlserver.log_flush_complete";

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
			Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			WriteSize = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			Rows = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			PendingWrites = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			PendingBytes = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
