using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class LogCacheBufferRefcounterChange : SqlDenaliExtendedEvent
{
	public uint DatabaseId { get; set; }

	public ulong StartLogBlockId { get; set; }

	public ulong LastLogBlockId { get; set; }

	public ulong PrivateConsumerId { get; set; }

	public byte ChangeType { get; set; }

	public override string EventName => "sqlserver.log_cache_buffer_refcounter_change";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			StartLogBlockId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			LastLogBlockId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			PrivateConsumerId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			ChangeType = Convert.ToByte(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
