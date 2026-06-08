using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrArApiCall : SqlDenaliExtendedEvent
{
	public bool IsEntering { get; set; }

	public string ApiName { get; set; }

	public string IdOrName { get; set; }

	public override string EventName => "sqlserver.hadr_ar_api_call";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			IsEntering = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			ApiName = value;
			break;
		case 2:
			IdOrName = value;
			break;
		}
	}
}
