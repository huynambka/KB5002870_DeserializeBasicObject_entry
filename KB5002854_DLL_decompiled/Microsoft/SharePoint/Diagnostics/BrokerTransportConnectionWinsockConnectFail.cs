using System;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class BrokerTransportConnectionWinsockConnectFail : SqlExtendedEvent
{
	public string Error { get; set; }

	public string Address { get; set; }

	public Guid ConnectionId { get; set; }

	public override string EventName => "sqlserver.broker_transport_connection_winsock_connect_fail";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Error = value;
			break;
		case 1:
			Address = value;
			break;
		case 2:
			ConnectionId = Guid.Parse(value);
			break;
		}
	}
}
