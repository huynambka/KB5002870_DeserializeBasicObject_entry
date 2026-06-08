using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class BrokerTransportConnectionActionFire : SqlExtendedEvent
{
	public SqlserverBrokerTransportConnectionEvent Event { get; set; }

	public SqlserverBrokerTransportConnectionAction Action { get; set; }

	public Guid ConnectionId { get; set; }

	public override string EventName => "sqlserver.broker_transport_connection_action_fire";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Event = (SqlserverBrokerTransportConnectionEvent)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			Action = (SqlserverBrokerTransportConnectionAction)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			ConnectionId = Guid.Parse(value);
			break;
		}
	}
}
