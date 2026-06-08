using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class UcsTransmitterStreamUpdate : SqlDenaliExtendedEvent
{
	public UcsConnectionStreamUpdate StreamUpdate { get; set; }

	public UcsConnectionStreamStatus StreamStatus { get; set; }

	public long StatusVersion { get; set; }

	public int ErrorCode { get; set; }

	public Guid ConnectionId { get; set; }

	public string ErrorMessage { get; set; }

	public override string EventName => "ucs.ucs_transmitter_stream_update";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			StreamUpdate = (UcsConnectionStreamUpdate)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			StreamStatus = (UcsConnectionStreamStatus)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			StatusVersion = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			ErrorCode = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			ConnectionId = Guid.Parse(value);
			break;
		case 5:
			ErrorMessage = value;
			break;
		}
	}
}
