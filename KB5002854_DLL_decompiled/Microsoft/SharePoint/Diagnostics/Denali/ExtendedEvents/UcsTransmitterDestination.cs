using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class UcsTransmitterDestination : SqlDenaliExtendedEvent
{
	public long DestinationId { get; set; }

	public UcsTransmitterDestinationEvent Event { get; set; }

	public UcsTransmitterDestinationState StateOld { get; set; }

	public UcsTransmitterDestinationState StateNew { get; set; }

	public UcsConnectionStreamStatus StreamStatus { get; set; }

	public Guid ConnectionId { get; set; }

	public string TargetAddress { get; set; }

	public override string EventName => "ucs.ucs_transmitter_destination_event";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			DestinationId = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			Event = (UcsTransmitterDestinationEvent)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			StateOld = (UcsTransmitterDestinationState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			StateNew = (UcsTransmitterDestinationState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			StreamStatus = (UcsConnectionStreamStatus)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			ConnectionId = Guid.Parse(value);
			break;
		case 6:
			TargetAddress = value;
			break;
		}
	}
}
