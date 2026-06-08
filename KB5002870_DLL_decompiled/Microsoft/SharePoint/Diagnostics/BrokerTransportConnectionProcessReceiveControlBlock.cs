using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class BrokerTransportConnectionProcessReceiveControlBlock : SqlExtendedEvent
{
	public long ControlBlockAddress { get; set; }

	public Guid ConnectionId { get; set; }

	public override string EventName => "sqlserver.broker_transport_connection_process_receive_control_block";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			ControlBlockAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			ConnectionId = Guid.Parse(value);
			break;
		}
	}
}
