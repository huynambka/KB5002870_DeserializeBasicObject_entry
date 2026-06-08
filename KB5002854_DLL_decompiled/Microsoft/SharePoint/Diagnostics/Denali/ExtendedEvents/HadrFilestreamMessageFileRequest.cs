using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrFilestreamMessageFileRequest : SqlDenaliExtendedEvent
{
	public ulong SequenceNumber { get; set; }

	public ulong ScanGeneration { get; set; }

	public uint MessageSize { get; set; }

	public int RootId { get; set; }

	public bool EolRequested { get; set; }

	public string FilePath { get; set; }

	public override string EventName => "sqlserver.hadr_filestream_message_file_request";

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
			EolRequested = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			FilePath = value;
			break;
		}
	}
}
