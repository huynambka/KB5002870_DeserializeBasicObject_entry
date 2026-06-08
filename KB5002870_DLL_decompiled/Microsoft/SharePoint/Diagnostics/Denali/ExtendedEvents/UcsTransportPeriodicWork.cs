using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class UcsTransportPeriodicWork : SqlDenaliExtendedEvent
{
	public UcsOperationStage Stage { get; set; }

	public uint NumConnectionsClosed { get; set; }

	public override string EventName => "ucs.ucs_transport_periodic_work";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Stage = (UcsOperationStage)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			NumConnectionsClosed = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
