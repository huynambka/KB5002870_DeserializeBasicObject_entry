namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class MissingJoinPredicate : SqlDenaliExtendedEvent
{
	public override string EventName => "sqlserver.missing_join_predicate";

	public override void SetData(int id, string value)
	{
	}
}
