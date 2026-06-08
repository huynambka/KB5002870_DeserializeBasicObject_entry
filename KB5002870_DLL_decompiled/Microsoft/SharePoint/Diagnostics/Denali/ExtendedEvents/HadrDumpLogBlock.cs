using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrDumpLogBlock : SqlDenaliExtendedEvent
{
	public ulong LogBlockId { get; set; }

	public uint LogBlockSize { get; set; }

	public uint LogBufferSize { get; set; }

	public ulong FcSequence { get; set; }

	public ulong ScanGeneration { get; set; }

	public Guid MessageLogId { get; set; }

	public byte[] LogBuffer { get; set; }

	public override string EventName => "sqlserver.hadr_dump_log_block";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			LogBlockId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			LogBlockSize = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			LogBufferSize = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			FcSequence = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			ScanGeneration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			MessageLogId = Guid.Parse(value);
			break;
		case 6:
			LogBuffer = SqlExtendedEvent.ConvertStringToByteArray(value);
			break;
		}
	}
}
