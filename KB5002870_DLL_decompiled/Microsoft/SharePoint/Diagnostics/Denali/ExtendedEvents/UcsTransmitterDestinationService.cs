using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class UcsTransmitterDestinationService : SqlDenaliExtendedEvent
{
	public UcsTransmitterDestinationServiceOperation Operation { get; set; }

	public ulong DestinationId { get; set; }

	public string ServiceAddress { get; set; }

	public int NumMessages { get; set; }

	public string TargetAddress { get; set; }

	public override string EventName => "ucs.ucs_transmitter_destination_service";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Operation = (UcsTransmitterDestinationServiceOperation)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			DestinationId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			ServiceAddress = value;
			break;
		case 3:
			NumMessages = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			TargetAddress = value;
			break;
		}
	}
}
