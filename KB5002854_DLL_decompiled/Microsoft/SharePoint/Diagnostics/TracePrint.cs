namespace Microsoft.SharePoint.Diagnostics;

internal sealed class TracePrint : SqlExtendedEvent
{
	public string Message { get; set; }

	public override string EventName => "sqlserver.trace_print";

	public override void SetData(int id, string value)
	{
		if (id == 0)
		{
			Message = value;
		}
	}
}
