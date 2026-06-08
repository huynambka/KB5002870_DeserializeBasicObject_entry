using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class BrokerTransmitterDestinationProcessSenderProcess : SqlExtendedEvent
{
	public long DestinationId { get; set; }

	public bool Processed { get; set; }

	public long SenderAddress { get; set; }

	public string TargetAddress { get; set; }

	public override string EventName => "sqlserver.broker_transmitter_destination_process_sender_process";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			DestinationId = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			Processed = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			SenderAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			TargetAddress = value;
			break;
		}
	}
}
