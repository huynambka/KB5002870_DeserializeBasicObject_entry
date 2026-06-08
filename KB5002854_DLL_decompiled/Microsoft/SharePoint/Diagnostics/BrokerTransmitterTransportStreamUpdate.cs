using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class BrokerTransmitterTransportStreamUpdate : SqlExtendedEvent
{
	public SqlserverBrokerTransportConnectionStreamUpdate TransportStreamUpdate { get; set; }

	public SqlserverBrokerTransportConnectionStreamStatus TransportStreamStatus { get; set; }

	public long StatusVersion { get; set; }

	public Guid ConnectionId { get; set; }

	public string Error { get; set; }

	public override string EventName => "sqlserver.broker_transmitter_transport_stream_update";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			TransportStreamUpdate = (SqlserverBrokerTransportConnectionStreamUpdate)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			TransportStreamStatus = (SqlserverBrokerTransportConnectionStreamStatus)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			StatusVersion = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			ConnectionId = Guid.Parse(value);
			break;
		case 4:
			Error = value;
			break;
		}
	}
}
