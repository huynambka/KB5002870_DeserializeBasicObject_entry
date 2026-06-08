namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class ThreadAttached : SqlDenaliExtendedEvent
{
	public override string EventName => "sqlos.thread_attached";

	public override void SetData(int id, string value)
	{
	}
}
