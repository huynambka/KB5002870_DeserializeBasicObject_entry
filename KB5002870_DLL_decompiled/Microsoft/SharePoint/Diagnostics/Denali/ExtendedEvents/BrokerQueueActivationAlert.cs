using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class BrokerQueueActivationAlert : SqlDenaliExtendedEvent
{
	public int QueueId { get; set; }

	public uint DatabaseId { get; set; }

	public ulong TimeSinceReceiveSecs { get; set; }

	public string DatabaseName { get; set; }

	public override string EventName => "sqlserver.broker_queue_activation_alert";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			QueueId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			TimeSinceReceiveSecs = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			DatabaseName = value;
			break;
		}
	}
}
