namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class NullEvent : SqlDenaliExtendedEvent
{
	public override string EventName => "package0.NullEvent";

	public override void SetData(int id, string value)
	{
	}
}
