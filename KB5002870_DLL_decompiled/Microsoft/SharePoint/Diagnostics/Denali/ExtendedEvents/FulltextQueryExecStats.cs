namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class FulltextQueryExecStats : SqlDenaliExtendedEvent
{
	public string ExecutionStatsReport { get; set; }

	public override string EventName => "sqlserver.fulltext_query_exec_stats";

	public override void SetData(int id, string value)
	{
		if (id == 0)
		{
			ExecutionStatsReport = value;
		}
	}
}
