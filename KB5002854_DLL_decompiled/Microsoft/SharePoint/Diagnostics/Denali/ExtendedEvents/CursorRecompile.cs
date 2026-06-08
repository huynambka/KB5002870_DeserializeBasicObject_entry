namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class CursorRecompile : SqlDenaliExtendedEvent
{
	public override string EventName => "sqlserver.cursor_recompile";

	public override void SetData(int id, string value)
	{
	}
}
