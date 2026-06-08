using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class BrokerTransmitterDestinationReference : SqlExtendedEvent
{
	public long DestinationId { get; set; }

	public bool IsSuccessful { get; set; }

	public string TargetAddress { get; set; }

	public override string EventName => "sqlserver.broker_transmitter_destination_reference";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			DestinationId = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			IsSuccessful = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			TargetAddress = value;
			break;
		}
	}
}
