using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class UcsConnectionSetup : SqlDenaliExtendedEvent
{
	public UcsConnectionSetupEvent SetupEvent { get; set; }

	public UcsEndpointType EndpointType { get; set; }

	public UcsConnectionStreamStatus StreamStatus { get; set; }

	public uint ErrorNumber { get; set; }

	public Guid ConnectionId { get; set; }

	public string ErrorMessage { get; set; }

	public string Address { get; set; }

	public override string EventName => "ucs.ucs_connection_setup";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			SetupEvent = (UcsConnectionSetupEvent)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			EndpointType = (UcsEndpointType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			StreamStatus = (UcsConnectionStreamStatus)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			ErrorNumber = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			ConnectionId = Guid.Parse(value);
			break;
		case 5:
			ErrorMessage = value;
			break;
		case 6:
			Address = value;
			break;
		}
	}
}
