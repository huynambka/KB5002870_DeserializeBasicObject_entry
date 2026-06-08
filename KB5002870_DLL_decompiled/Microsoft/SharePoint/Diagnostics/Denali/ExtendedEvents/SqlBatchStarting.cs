namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class SqlBatchStarting : SqlDenaliExtendedEvent
{
	public string BatchText { get; set; }

	public override string EventName => "sqlserver.sql_batch_starting";

	public override void SetData(int id, string value)
	{
		if (id == 0)
		{
			BatchText = value;
		}
	}
}
