using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class LogConsumerAct : SqlDenaliExtendedEvent
{
	public uint DatabaseId { get; set; }

	public ulong ConsumerId { get; set; }

	public SqlserverLogConsumptionHistory ActivityId { get; set; }

	public override string EventName => "sqlserver.log_consumer_act";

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
			ActivityId = (SqlserverLogConsumptionHistory)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
