using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class UcsTransmitterReclassify : SqlDenaliExtendedEvent
{
	public UcsOperationStage Stage { get; set; }

	public UcsTransmitterReclassificationPhase Phase { get; set; }

	public override string EventName => "ucs.ucs_transmitter_reclassify";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Stage = (UcsOperationStage)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			Phase = (UcsTransmitterReclassificationPhase)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
