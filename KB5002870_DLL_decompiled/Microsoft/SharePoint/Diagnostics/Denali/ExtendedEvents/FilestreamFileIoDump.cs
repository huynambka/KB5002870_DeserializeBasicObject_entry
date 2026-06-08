namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class FilestreamFileIoDump : SqlDenaliExtendedEvent
{
	public string Description { get; set; }

	public byte[] Data { get; set; }

	public override string EventName => "sqlserver.filestream_file_io_dump";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Description = value;
			break;
		case 1:
			Data = SqlExtendedEvent.ConvertStringToByteArray(value);
			break;
		}
	}
}
