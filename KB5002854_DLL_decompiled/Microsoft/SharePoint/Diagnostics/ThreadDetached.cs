namespace Microsoft.SharePoint.Diagnostics;

internal sealed class ThreadDetached : SqlExtendedEvent
{
	public override string EventName => "sqlos.thread_detached";

	public override void SetData(int id, string value)
	{
	}
}
