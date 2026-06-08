using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class BrokerTransmitterServiceMatch : SqlExtendedEvent
{
	public long ServiceAddress { get; set; }

	public ulong ServiceId { get; set; }

	public ulong AsbId { get; set; }

	public uint DatabaseId { get; set; }

	public Guid DialogId { get; set; }

	public string ToServiceName { get; set; }

	public string ToBrokerInstance { get; set; }

	public override string EventName => "sqlserver.broker_transmitter_service_match";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			ServiceAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			ServiceId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			AsbId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			DialogId = Guid.Parse(value);
			break;
		case 5:
			ToServiceName = value;
			break;
		case 6:
			ToBrokerInstance = value;
			break;
		}
	}
}
