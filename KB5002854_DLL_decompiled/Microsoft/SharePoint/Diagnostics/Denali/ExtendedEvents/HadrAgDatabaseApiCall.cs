using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrAgDatabaseApiCall : SqlDenaliExtendedEvent
{
	public bool IsEntering { get; set; }

	public string ApiName { get; set; }

	public string AgName { get; set; }

	public string DbName { get; set; }

	public override string EventName => "sqlserver.hadr_ag_database_api_call";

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
			AgName = value;
			break;
		case 3:
			DbName = value;
			break;
		}
	}
}
