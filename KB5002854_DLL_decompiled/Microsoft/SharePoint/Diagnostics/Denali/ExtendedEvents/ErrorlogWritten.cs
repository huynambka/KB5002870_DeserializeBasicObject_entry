namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class ErrorlogWritten : SqlDenaliExtendedEvent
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
