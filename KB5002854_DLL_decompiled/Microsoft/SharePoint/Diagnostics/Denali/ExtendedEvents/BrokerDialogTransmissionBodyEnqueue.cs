using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class BrokerDialogTransmissionBodyEnqueue : SqlDenaliExtendedEvent
{
	public ulong MessageReference { get; set; }

	public uint MessageReferenceCount { get; set; }

	public override string EventName => "sqlserver.broker_dialog_transmission_body_enqueue";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			MessageReference = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			MessageReferenceCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
