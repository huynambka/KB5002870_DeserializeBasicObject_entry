using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class BrokerTransportFlowControl : SqlExtendedEvent
{
	public bool IsFlowControlled { get; set; }

	public Guid ConnectionId { get; set; }

	public override string EventName => "sqlserver.broker_transport_flow_control";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			IsFlowControlled = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			ConnectionId = Guid.Parse(value);
			break;
		}
	}
}
