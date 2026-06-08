using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class BrokerDialogTransmissionBodyDequeue : SqlDenaliExtendedEvent
{
	public ulong MessageReference { get; set; }

	public override string EventName => "sqlserver.broker_dialog_transmission_body_dequeue";

	public override void SetData(int id, string value)
	{
		if (id == 0)
		{
			MessageReference = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
		}
	}
}
