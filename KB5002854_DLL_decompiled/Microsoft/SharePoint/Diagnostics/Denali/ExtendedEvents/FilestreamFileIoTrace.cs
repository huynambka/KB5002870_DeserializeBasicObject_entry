using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class FilestreamFileIoTrace : SqlDenaliExtendedEvent
{
	public byte Verbosity { get; set; }

	public uint Component { get; set; }

	public Guid Location { get; set; }

	public string Message { get; set; }

	public string WorkitemDescription { get; set; }

	public byte[] TransactionId { get; set; }

	public string CorrelationIds { get; set; }

	public string LogicalPath { get; set; }

	public string PhysicalPath { get; set; }

	public string OriginalPath { get; set; }

	public override string EventName => "sqlserver.filestream_file_io_trace";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Verbosity = Convert.ToByte(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			Component = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			Location = Guid.Parse(value);
			break;
		case 3:
			Message = value;
			break;
		case 4:
			WorkitemDescription = value;
			break;
		case 5:
			TransactionId = SqlExtendedEvent.ConvertStringToByteArray(value);
			break;
		case 6:
			CorrelationIds = value;
			break;
		case 7:
			LogicalPath = value;
			break;
		case 8:
			PhysicalPath = value;
			break;
		case 9:
			OriginalPath = value;
			break;
		}
	}
}
