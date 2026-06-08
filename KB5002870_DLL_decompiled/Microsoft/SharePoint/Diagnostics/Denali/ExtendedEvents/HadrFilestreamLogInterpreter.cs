using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrFilestreamLogInterpreter : SqlDenaliExtendedEvent
{
	public uint DatabaseId { get; set; }

	public ushort TotalRecords { get; set; }

	public uint FilestreamChunkRecords { get; set; }

	public uint TransactionAbortRecords { get; set; }

	public string LogBlockId { get; set; }

	public override string EventName => "sqlserver.hadr_filestream_log_interpreter";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			TotalRecords = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			FilestreamChunkRecords = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			TransactionAbortRecords = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			LogBlockId = value;
			break;
		}
	}
}
