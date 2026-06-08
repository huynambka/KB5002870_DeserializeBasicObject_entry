using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class BrokerTransmitterServiceReclassify : SqlExtendedEvent
{
	public ulong ServiceId { get; set; }

	public string ToServiceName { get; set; }

	public string ToBrokerInstance { get; set; }

	public override string EventName => "sqlserver.broker_transmitter_service_reclassify";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			ServiceId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			ToServiceName = value;
			break;
		case 2:
			ToBrokerInstance = value;
			break;
		}
	}
}
