using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class BrokerTransmissionDeliverysmEventBegin : SqlDenaliExtendedEvent
{
	public ulong AsbId { get; set; }

	public uint DatabaseId { get; set; }

	public bool InitiatorFlag { get; set; }

	public ulong UniqueId { get; set; }

	public SqlserverBrokerTransmissionDeliverysmEvent Event { get; set; }

	public SqlserverBrokerTransmissionDeliverysmState State { get; set; }

	public Guid DialogId { get; set; }

	public override string EventName => "sqlserver.broker_transmission_deliverysm_event_begin";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			AsbId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			InitiatorFlag = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			UniqueId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			Event = (SqlserverBrokerTransmissionDeliverysmEvent)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			State = (SqlserverBrokerTransmissionDeliverysmState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			DialogId = Guid.Parse(value);
			break;
		}
	}
}
