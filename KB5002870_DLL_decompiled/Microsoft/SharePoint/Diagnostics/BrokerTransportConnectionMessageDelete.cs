using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class BrokerTransportConnectionMessageDelete : SqlExtendedEvent
{
	public uint PendingMessages { get; set; }

	public Guid ConnectionId { get; set; }

	public override string EventName => "sqlserver.broker_transport_connection_message_delete";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			PendingMessages = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			ConnectionId = Guid.Parse(value);
			break;
		}
	}
}
