using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class UcsTransmitterDestinationProcess : SqlDenaliExtendedEvent
{
	public long DestinationId { get; set; }

	public UcsOperationStage Stage { get; set; }

	public int NumMessages { get; set; }

	public string TargetAddress { get; set; }

	public override string EventName => "ucs.ucs_transmitter_destination_process";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			DestinationId = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			Stage = (UcsOperationStage)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			NumMessages = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			TargetAddress = value;
			break;
		}
	}
}
