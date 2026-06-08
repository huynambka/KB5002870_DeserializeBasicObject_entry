using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class BrokerTransportConnectionDelimitMessage : SqlExtendedEvent
{
	public uint RemainingBytes { get; set; }

	public SqlserverBrokerTransportConnectionDelimitResult Result { get; set; }

	public long ControlBlockAddress { get; set; }

	public Guid ConnectionId { get; set; }

	public override string EventName => "sqlserver.broker_transport_connection_delimit_message";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			RemainingBytes = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			Result = (SqlserverBrokerTransportConnectionDelimitResult)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			ControlBlockAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			ConnectionId = Guid.Parse(value);
			break;
		}
	}
}
