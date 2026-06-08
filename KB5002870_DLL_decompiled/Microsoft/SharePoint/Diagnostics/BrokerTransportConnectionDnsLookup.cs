using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class BrokerTransportConnectionDnsLookup : SqlExtendedEvent
{
	public SqlserverBrokerTransportConnectionDnsLookupResult Result { get; set; }

	public string Error { get; set; }

	public Guid ConnectionId { get; set; }

	public override string EventName => "sqlserver.broker_transport_connection_dns_lookup";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Result = (SqlserverBrokerTransportConnectionDnsLookupResult)Convert.ToInt32(value, CultureInfo.InvariantCulture);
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
