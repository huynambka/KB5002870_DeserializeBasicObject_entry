namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class ThreadDetached : SqlDenaliExtendedEvent
{
	public override string EventName => "sqlos.thread_detached";

	public override void SetData(int id, string value)
	{
	}
}
