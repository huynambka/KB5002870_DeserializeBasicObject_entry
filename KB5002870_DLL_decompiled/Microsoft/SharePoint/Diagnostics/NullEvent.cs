namespace Microsoft.SharePoint.Diagnostics;

internal sealed class NullEvent : SqlExtendedEvent
{
	public override string EventName => "package0.NullEvent";

	public override void SetData(int id, string value)
	{
	}
}
