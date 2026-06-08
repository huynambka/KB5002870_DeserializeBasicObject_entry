using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class BrokerTransportSend : SqlExtendedEvent
{
	public int MessageClassId { get; set; }

	public int ProtocolId { get; set; }

	public uint ReservedMessageSize { get; set; }

	public SqlserverBrokerTransportConnectionStreamStatus TransportStreamStatus { get; set; }

	public long MessageReferenceAddress { get; set; }

	public long BoxcarAddress { get; set; }

	public Guid ConnectionId { get; set; }

	public override string EventName => "sqlserver.broker_transport_send";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			MessageClassId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			ProtocolId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			ReservedMessageSize = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			TransportStreamStatus = (SqlserverBrokerTransportConnectionStreamStatus)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			MessageReferenceAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			BoxcarAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			ConnectionId = Guid.Parse(value);
			break;
		}
	}
}
