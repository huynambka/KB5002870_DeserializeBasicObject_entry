namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class PromoteTranStarting : SqlDenaliExtendedEvent
{
	public string Statement { get; set; }

	public override string EventName => "sqlserver.promote_tran_starting";

	public override void SetData(int id, string value)
	{
		if (id == 0)
		{
			Statement = value;
		}
	}
}
