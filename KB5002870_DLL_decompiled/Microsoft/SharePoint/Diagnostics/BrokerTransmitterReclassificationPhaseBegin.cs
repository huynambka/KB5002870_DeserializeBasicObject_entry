using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class BrokerTransmitterReclassificationPhaseBegin : SqlExtendedEvent
{
	public SqlserverBrokerTransmitterReclassificationPhase Phase { get; set; }

	public override string EventName => "sqlserver.broker_transmitter_reclassification_phase_begin";

	public override void SetData(int id, string value)
	{
		if (id == 0)
		{
			Phase = (SqlserverBrokerTransmitterReclassificationPhase)Convert.ToInt32(value, CultureInfo.InvariantCulture);
		}
	}
}
