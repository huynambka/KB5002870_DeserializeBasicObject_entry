using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class BrokerTransmitterServiceCreate : SqlExtendedEvent
{
	public long ServiceAddress { get; set; }

	public ulong ServiceId { get; set; }

	public int RouteType { get; set; }

	public ulong AsbId { get; set; }

	public uint DatabaseId { get; set; }

	public Guid DialogId { get; set; }

	public string ToServiceName { get; set; }

	public string ToBrokerInstance { get; set; }

	public override string EventName => "sqlserver.broker_transmitter_service_create";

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
			RouteType = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			AsbId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			DialogId = Guid.Parse(value);
			break;
		case 6:
			ToServiceName = value;
			break;
		case 7:
			ToBrokerInstance = value;
			break;
		}
	}
}
