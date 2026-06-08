using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class BrokerTransportConnectionIncomingConnectAttempt : SqlExtendedEvent
{
	public SqlserverBrokerTransportConnectionEndpointType EndpointType { get; set; }

	public string Address { get; set; }

	public Guid ConnectionId { get; set; }

	public override string EventName => "sqlserver.broker_transport_connection_incoming_connect_attempt";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			EndpointType = (SqlserverBrokerTransportConnectionEndpointType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			Address = value;
			break;
		case 2:
			ConnectionId = Guid.Parse(value);
			break;
		}
	}
}
