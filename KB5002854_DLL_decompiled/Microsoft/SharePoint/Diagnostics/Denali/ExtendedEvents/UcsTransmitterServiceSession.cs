using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class UcsTransmitterServiceSession : SqlDenaliExtendedEvent
{
	public UcsTransmitterServiceSessionOperation Operation { get; set; }

	public string ServiceAddress { get; set; }

	public ulong ServiceId { get; set; }

	public ulong LocalKey { get; set; }

	public string SessionAddress { get; set; }

	public bool SessionInitiator { get; set; }

	public int NumMessages { get; set; }

	public int NumSessions { get; set; }

	public UcsEndpointType EndpointType { get; set; }

	public Guid SessionId { get; set; }

	public string ServiceName { get; set; }

	public string ServiceInstance { get; set; }

	public override string EventName => "ucs.ucs_transmitter_service_session";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Operation = (UcsTransmitterServiceSessionOperation)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			ServiceAddress = value;
			break;
		case 2:
			ServiceId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			LocalKey = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			SessionAddress = value;
			break;
		case 5:
			SessionInitiator = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			NumMessages = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			NumSessions = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			EndpointType = (UcsEndpointType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 9:
			SessionId = Guid.Parse(value);
			break;
		case 10:
			ServiceName = value;
			break;
		case 11:
			ServiceInstance = value;
			break;
		}
	}
}
