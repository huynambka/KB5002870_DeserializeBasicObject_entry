namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class BeginTranStarting : SqlDenaliExtendedEvent
{
	public string Statement { get; set; }

	public override string EventName => "sqlserver.begin_tran_starting";

	public override void SetData(int id, string value)
	{
		if (id == 0)
		{
			Statement = value;
		}
	}
}
