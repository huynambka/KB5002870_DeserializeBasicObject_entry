using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class BrokerQueueDisabled : SqlDenaliExtendedEvent
{
	public int QueueId { get; set; }

	public uint DatabaseId { get; set; }

	public string DatabaseName { get; set; }

	public override string EventName => "sqlserver.broker_queue_disabled";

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
			DatabaseName = value;
			break;
		}
	}
}
