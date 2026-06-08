using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class LogConsumerLife : SqlDenaliExtendedEvent
{
	public uint DatabaseId { get; set; }

	public ulong ConsumerId { get; set; }

	public bool IsAlive { get; set; }

	public string ConsumerName { get; set; }

	public override string EventName => "sqlserver.log_consumer_life";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			ConsumerId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			IsAlive = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			ConsumerName = value;
			break;
		}
	}
}
