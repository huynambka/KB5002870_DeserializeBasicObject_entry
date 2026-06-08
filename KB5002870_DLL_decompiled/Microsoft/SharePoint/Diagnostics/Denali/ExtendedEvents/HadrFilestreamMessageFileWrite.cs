using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrFilestreamMessageFileWrite : SqlDenaliExtendedEvent
{
	public ulong SequenceNumber { get; set; }

	public ulong ScanGeneration { get; set; }

	public uint MessageSize { get; set; }

	public int RootId { get; set; }

	public ulong DataOffset { get; set; }

	public ulong DataSize { get; set; }

	public ushort DataFlags { get; set; }

	public string TransactionId { get; set; }

	public string FilePath { get; set; }

	public override string EventName => "sqlserver.hadr_filestream_message_file_write";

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
			RootId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			DataOffset = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			DataSize = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			DataFlags = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			TransactionId = value;
			break;
		case 8:
			FilePath = value;
			break;
		}
	}
}
