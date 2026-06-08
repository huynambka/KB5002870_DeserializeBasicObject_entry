using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class BrokerTransmitterDestinationSubscribe : SqlExtendedEvent
{
	public ulong DestinationId { get; set; }

	public long SenderAddress { get; set; }

	public string TargetAddress { get; set; }

	public override string EventName => "sqlserver.broker_transmitter_destination_subscribe";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			DestinationId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			SenderAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			TargetAddress = value;
			break;
		}
	}
}
