using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrFilestreamMessageDirCreate : SqlDenaliExtendedEvent
{
	public ulong SequenceNumber { get; set; }

	public ulong ScanGeneration { get; set; }

	public uint MessageSize { get; set; }

	public int RootId { get; set; }

	public string TransactionId { get; set; }

	public string DirectoryPath { get; set; }

	public override string EventName => "sqlserver.hadr_filestream_message_dir_create";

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
			TransactionId = value;
			break;
		case 5:
			DirectoryPath = value;
			break;
		}
	}
}
