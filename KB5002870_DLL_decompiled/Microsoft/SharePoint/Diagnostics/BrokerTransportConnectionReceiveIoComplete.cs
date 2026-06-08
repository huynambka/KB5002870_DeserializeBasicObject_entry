using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class BrokerTransportConnectionReceiveIoComplete : SqlExtendedEvent
{
	public uint ReceivePostCount { get; set; }

	public uint FillFactor { get; set; }

	public uint BytesReceived { get; set; }

	public long ControlBlockAddress { get; set; }

	public Guid ConnectionId { get; set; }

	public override string EventName => "sqlserver.broker_transport_connection_receive_io_complete";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			ReceivePostCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			FillFactor = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			BytesReceived = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			ControlBlockAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			ConnectionId = Guid.Parse(value);
			break;
		}
	}
}
