namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class MissingColumnStatistics : SqlDenaliExtendedEvent
{
	public string ColumnList { get; set; }

	public override string EventName => "sqlserver.missing_column_statistics";

	public override void SetData(int id, string value)
	{
		if (id == 0)
		{
			ColumnList = value;
		}
	}
}
