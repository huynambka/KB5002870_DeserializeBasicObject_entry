namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class FilestreamFileIoRequest : SqlDenaliExtendedEvent
{
	public string WorkitemDescription { get; set; }

	public byte[] TransactionId { get; set; }

	public string CorrelationIds { get; set; }

	public string LogicalPath { get; set; }

	public string PhysicalPath { get; set; }

	public string OriginalPath { get; set; }

	public override string EventName => "sqlserver.filestream_file_io_request";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			WorkitemDescription = value;
			break;
		case 1:
			TransactionId = SqlExtendedEvent.ConvertStringToByteArray(value);
			break;
		case 2:
			CorrelationIds = value;
			break;
		case 3:
			LogicalPath = value;
			break;
		case 4:
			PhysicalPath = value;
			break;
		case 5:
			OriginalPath = value;
			break;
		}
	}
}
