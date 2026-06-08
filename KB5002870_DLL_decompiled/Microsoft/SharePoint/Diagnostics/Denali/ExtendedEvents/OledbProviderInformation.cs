namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class OledbProviderInformation : SqlDenaliExtendedEvent
{
	public string LinkedServerName { get; set; }

	public string ProviderName { get; set; }

	public string Properties { get; set; }

	public override string EventName => "sqlserver.oledb_provider_information";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			LinkedServerName = value;
			break;
		case 1:
			ProviderName = value;
			break;
		case 2:
			Properties = value;
			break;
		}
	}
}
