using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class SecEkmProviderCalled : SqlDenaliExtendedEvent
{
	public int CredProvResult { get; set; }

	public string CredProvName { get; set; }

	public string CredProvApi { get; set; }

	public override string EventName => "sqlserver.sec_ekm_provider_called";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			CredProvResult = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			CredProvName = value;
			break;
		case 2:
			CredProvApi = value;
			break;
		}
	}
}
