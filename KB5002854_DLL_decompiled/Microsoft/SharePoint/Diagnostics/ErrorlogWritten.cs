namespace Microsoft.SharePoint.Diagnostics;

internal sealed class ErrorlogWritten : SqlExtendedEvent
{
	public string Message { get; set; }

	public override string EventName => "sqlserver.errorlog_written";

	public override void SetData(int id, string value)
	{
		if (id == 0)
		{
			Message = value;
		}
	}
}
