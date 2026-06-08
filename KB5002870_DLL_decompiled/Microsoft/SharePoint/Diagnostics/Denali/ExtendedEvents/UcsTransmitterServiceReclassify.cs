using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class UcsTransmitterServiceReclassify : SqlDenaliExtendedEvent
{
	public int NumSessions { get; set; }

	public ulong ServiceId { get; set; }

	public ulong LocalKey { get; set; }

	public string ServiceAddress { get; set; }

	public UcsEndpointType EndpointType { get; set; }

	public string ServiceName { get; set; }

	public string ServiceInstance { get; set; }

	public override string EventName => "ucs.ucs_transmitter_service_reclassify";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			NumSessions = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			ServiceId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			LocalKey = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			ServiceAddress = value;
			break;
		case 4:
			EndpointType = (UcsEndpointType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			ServiceName = value;
			break;
		case 6:
			ServiceInstance = value;
			break;
		}
	}
}
