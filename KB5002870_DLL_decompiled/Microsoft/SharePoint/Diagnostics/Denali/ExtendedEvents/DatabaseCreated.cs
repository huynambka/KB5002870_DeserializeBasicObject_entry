namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class DatabaseCreated : SqlDenaliExtendedEvent
{
	public string DatabaseName { get; set; }

	public override string EventName => "sqlserver.database_created";

	public override void SetData(int id, string value)
	{
		if (id == 0)
		{
			DatabaseName = value;
		}
	}
}
