namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class ReadOnlyRouteFail : SqlDenaliExtendedEvent
{
	public override string EventName => "sqlserver.read_only_route_fail";

	public override void SetData(int id, string value)
	{
	}
}
