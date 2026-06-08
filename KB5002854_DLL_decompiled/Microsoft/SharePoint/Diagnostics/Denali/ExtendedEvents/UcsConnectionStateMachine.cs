using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class UcsConnectionStateMachine : SqlDenaliExtendedEvent
{
	public UcsConnectionOperation Operation { get; set; }

	public UcsEndpointType EndpointType { get; set; }

	public UcsConnectionEvent Event { get; set; }

	public UcsConnectionState State { get; set; }

	public UcsConnectionAction Action { get; set; }

	public Guid ConnectionId { get; set; }

	public string Address { get; set; }

	public override string EventName => "ucs.ucs_connection_state_machine";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Operation = (UcsConnectionOperation)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			EndpointType = (UcsEndpointType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			Event = (UcsConnectionEvent)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			State = (UcsConnectionState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			Action = (UcsConnectionAction)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			ConnectionId = Guid.Parse(value);
			break;
		case 6:
			Address = value;
			break;
		}
	}
}
