using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class UcsTransmitterPeriodicWork : SqlDenaliExtendedEvent
{
	public UcsOperationStage Stage { get; set; }

	public uint NumDestinationsUnsuppressed { get; set; }

	public uint NumServicesDeleted { get; set; }

	public bool DidReclassify { get; set; }

	public override string EventName => "ucs.ucs_transmitter_periodic_work";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Stage = (UcsOperationStage)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			NumDestinationsUnsuppressed = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			NumServicesDeleted = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			DidReclassify = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
