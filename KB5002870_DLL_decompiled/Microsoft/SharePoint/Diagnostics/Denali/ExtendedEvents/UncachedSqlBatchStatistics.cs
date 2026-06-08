namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class UncachedSqlBatchStatistics : SqlDenaliExtendedEvent
{
	public string Statement { get; set; }

	public override string EventName => "sqlserver.uncached_sql_batch_statistics";

	public override void SetData(int id, string value)
	{
		if (id == 0)
		{
			Statement = value;
		}
	}
}
