using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class BrokerDialogTransmissionQueueEnqueue : SqlExtendedEvent
{
	public int DatabaseId { get; set; }

	public ulong MessageSequenceNumber { get; set; }

	public bool IsInitiator { get; set; }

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
			DatabaseId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			MessageSequenceNumber = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			IsInitiator = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			FromServiceName = value;
			break;
		case 4:
			ToServiceName = value;
			break;
		case 5:
			FromBrokerInstance = value;
			break;
		case 6:
			ToBrokerInstance = value;
			break;
		case 7:
			MessageType = value;
			break;
		case 8:
			DialogId = Guid.Parse(value);
			break;
		}
	}
}
