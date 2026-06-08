using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class BrokerTransportConnectionWriteComplete : SqlExtendedEvent
{
	public long BoxcarAddress { get; set; }

	public string Error { get; set; }

	public Guid ConnectionId { get; set; }

	public override string EventName => "sqlserver.broker_transport_connection_write_complete";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			BoxcarAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			Error = value;
			break;
		case 2:
			ConnectionId = Guid.Parse(value);
			break;
		}
	}
}
