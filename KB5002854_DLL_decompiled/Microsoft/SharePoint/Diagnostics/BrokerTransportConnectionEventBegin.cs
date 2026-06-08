using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class BrokerTransportConnectionEventBegin : SqlExtendedEvent
{
	public SqlserverBrokerTransportConnectionEvent Event { get; set; }

	public SqlserverBrokerTransportConnectionState State { get; set; }

	public Guid ConnectionId { get; set; }

	public override string EventName => "sqlserver.broker_transport_connection_event_begin";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Event = (SqlserverBrokerTransportConnectionEvent)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			State = (SqlserverBrokerTransportConnectionState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			ConnectionId = Guid.Parse(value);
			break;
		}
	}
}
