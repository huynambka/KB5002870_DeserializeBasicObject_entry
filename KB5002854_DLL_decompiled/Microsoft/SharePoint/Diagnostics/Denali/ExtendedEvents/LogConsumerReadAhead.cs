using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class LogConsumerReadAhead : SqlDenaliExtendedEvent
{
	public uint DatabaseId { get; set; }

	public ulong ConsumerId { get; set; }

	public ulong LogBlockId { get; set; }

	public override string EventName => "sqlserver.log_consumer_read_ahead";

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
			LogBlockId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
