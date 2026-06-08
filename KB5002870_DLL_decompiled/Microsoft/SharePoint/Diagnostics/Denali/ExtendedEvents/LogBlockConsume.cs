using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class LogBlockConsume : SqlDenaliExtendedEvent
{
	public uint DatabaseId { get; set; }

	public ulong LogBlockId { get; set; }

	public ulong ConsumerId { get; set; }

	public ushort LogBlockSize { get; set; }

	public override string EventName => "sqlserver.log_block_consume";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			LogBlockId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			ConsumerId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			LogBlockSize = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
