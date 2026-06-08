using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class BrokerTransmitterDestinationEventFire : SqlExtendedEvent
{
	public long DestinationId { get; set; }

	public SqlserverBrokerTransmitterDestinationEvent Event { get; set; }

	public SqlserverBrokerTransmitterDestinationState StateOld { get; set; }

	public SqlserverBrokerTransmitterDestinationState StateNew { get; set; }

	public SqlserverBrokerTransportConnectionStreamStatus TransportStreamStatus { get; set; }

	public string TargetAddress { get; set; }

	public override string EventName => "sqlserver.broker_transmitter_destination_event_fire";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			DestinationId = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			Event = (SqlserverBrokerTransmitterDestinationEvent)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			StateOld = (SqlserverBrokerTransmitterDestinationState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			StateNew = (SqlserverBrokerTransmitterDestinationState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			TransportStreamStatus = (SqlserverBrokerTransportConnectionStreamStatus)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			TargetAddress = value;
			break;
		}
	}
}
