using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class ReadOnlyRouteComplete : SqlDenaliExtendedEvent
{
	public ushort RoutePort { get; set; }

	public string RouteServerName { get; set; }

	public override string EventName => "sqlserver.read_only_route_complete";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			RoutePort = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			RouteServerName = value;
			break;
		}
	}
}
