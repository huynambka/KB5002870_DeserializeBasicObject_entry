using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrFilestreamMessageBlockEnd : SqlDenaliExtendedEvent
{
	public ulong SequenceNumber { get; set; }

	public ulong ScanGeneration { get; set; }

	public uint MessageSize { get; set; }

	public SqlserverHadrFilestreamXmitType TransferType { get; set; }

	public string LogBlockId { get; set; }

	public override string EventName => "sqlserver.hadr_filestream_message_block_end";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			SequenceNumber = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			ScanGeneration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			MessageSize = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			TransferType = (SqlserverHadrFilestreamXmitType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			LogBlockId = value;
			break;
		}
	}
}
