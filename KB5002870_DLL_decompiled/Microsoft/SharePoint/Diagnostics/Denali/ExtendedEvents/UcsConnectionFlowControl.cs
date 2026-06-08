using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class UcsConnectionFlowControl : SqlDenaliExtendedEvent
{
	public UcsConnectionFlowControlEvent FlowControlEvent { get; set; }

	public UcsEndpointType EndpointType { get; set; }

	public int PendingSendBoxcars { get; set; }

	public int PendingRecvMessages { get; set; }

	public Guid ConnectionId { get; set; }

	public string Address { get; set; }

	public override string EventName => "ucs.ucs_connection_flow_control";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			FlowControlEvent = (UcsConnectionFlowControlEvent)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			EndpointType = (UcsEndpointType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			PendingSendBoxcars = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			PendingRecvMessages = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			ConnectionId = Guid.Parse(value);
			break;
		case 5:
			Address = value;
			break;
		}
	}
}
