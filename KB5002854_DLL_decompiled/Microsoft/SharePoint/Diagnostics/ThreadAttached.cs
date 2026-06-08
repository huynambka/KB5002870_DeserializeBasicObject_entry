namespace Microsoft.SharePoint.Diagnostics;

internal sealed class ThreadAttached : SqlExtendedEvent
{
	public override string EventName => "sqlos.thread_attached";

	public override void SetData(int id, string value)
	{
	}
}
