using System;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class BrokerTransportConnectionWinsockConnectSuccess : SqlExtendedEvent
{
	public string Address { get; set; }

	public Guid ConnectionId { get; set; }

	public override string EventName => "sqlserver.broker_transport_connection_winsock_connect_success";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Address = value;
			break;
		case 1:
			ConnectionId = Guid.Parse(value);
			break;
		}
	}
}
