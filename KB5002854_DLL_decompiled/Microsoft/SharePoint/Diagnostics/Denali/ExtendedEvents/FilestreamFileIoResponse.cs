using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class FilestreamFileIoResponse : SqlDenaliExtendedEvent
{
	public uint Status { get; set; }

	public bool Satisfied { get; set; }

	public string WorkitemDescription { get; set; }

	public byte[] TransactionId { get; set; }

	public string CorrelationIds { get; set; }

	public string LogicalPath { get; set; }

	public string PhysicalPath { get; set; }

	public string OriginalPath { get; set; }

	public override string EventName => "sqlserver.filestream_file_io_response";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Status = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			Satisfied = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			WorkitemDescription = value;
			break;
		case 3:
			TransactionId = SqlExtendedEvent.ConvertStringToByteArray(value);
			break;
		case 4:
			CorrelationIds = value;
			break;
		case 5:
			LogicalPath = value;
			break;
		case 6:
			PhysicalPath = value;
			break;
		case 7:
			OriginalPath = value;
			break;
		}
	}
}
