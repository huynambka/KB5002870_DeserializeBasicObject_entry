using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class UcsTransmitterDestinationConnect : SqlDenaliExtendedEvent
{
	public long DestinationId { get; set; }

	public UcsConnectionStreamStatus StreamStatus { get; set; }

	public int ErrorCode { get; set; }

	public Guid ConnectionId { get; set; }

	public string TargetAddress { get; set; }

	public string ErrorMessage { get; set; }

	public override string EventName => "ucs.ucs_transmitter_destination_connect";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			DestinationId = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			StreamStatus = (UcsConnectionStreamStatus)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			ErrorCode = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			ConnectionId = Guid.Parse(value);
			break;
		case 4:
			TargetAddress = value;
			break;
		case 5:
			ErrorMessage = value;
			break;
		}
	}
}
