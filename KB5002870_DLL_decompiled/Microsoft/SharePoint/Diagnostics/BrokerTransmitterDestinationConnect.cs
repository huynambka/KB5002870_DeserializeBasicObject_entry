using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class BrokerTransmitterDestinationConnect : SqlExtendedEvent
{
	public long DestinationId { get; set; }

	public SqlserverBrokerTransportConnectionStreamStatus TransportStreamStatus { get; set; }

	public Guid ConnectionId { get; set; }

	public string TargetAddress { get; set; }

	public string Error { get; set; }

	public override string EventName => "sqlserver.broker_transmitter_destination_connect";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			DestinationId = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			TransportStreamStatus = (SqlserverBrokerTransportConnectionStreamStatus)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			ConnectionId = Guid.Parse(value);
			break;
		case 3:
			TargetAddress = value;
			break;
		case 4:
			Error = value;
			break;
		}
	}
}
