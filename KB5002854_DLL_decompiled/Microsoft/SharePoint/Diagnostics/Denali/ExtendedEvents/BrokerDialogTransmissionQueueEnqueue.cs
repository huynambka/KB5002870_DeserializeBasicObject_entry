using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class BrokerDialogTransmissionQueueEnqueue : SqlDenaliExtendedEvent
{
	public ulong MessageSequenceNumber { get; set; }

	public bool IsInitiator { get; set; }

	public uint MessageSize { get; set; }

	public ulong MessageReference { get; set; }

	public string FromServiceName { get; set; }

	public string ToServiceName { get; set; }

	public string FromBrokerInstance { get; set; }

	public string ToBrokerInstance { get; set; }

	public string MessageType { get; set; }

	public Guid DialogId { get; set; }

	public override string EventName => "sqlserver.broker_dialog_transmission_queue_enqueue";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			MessageSequenceNumber = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			IsInitiator = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			MessageSize = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			MessageReference = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			FromServiceName = value;
			break;
		case 5:
			ToServiceName = value;
			break;
		case 6:
			FromBrokerInstance = value;
			break;
		case 7:
			ToBrokerInstance = value;
			break;
		case 8:
			MessageType = value;
			break;
		case 9:
			DialogId = Guid.Parse(value);
			break;
		}
	}
}
