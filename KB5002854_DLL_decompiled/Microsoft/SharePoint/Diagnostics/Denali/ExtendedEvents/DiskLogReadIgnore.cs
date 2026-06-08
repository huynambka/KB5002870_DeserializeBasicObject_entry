using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class DiskLogReadIgnore : SqlDenaliExtendedEvent
{
	public uint DatabaseId { get; set; }

	public ulong StartLogBlockId { get; set; }

	public bool IsReadAhead { get; set; }

	public ulong PrivateConsumerId { get; set; }

	public override string EventName => "sqlserver.disk_log_read_ignore";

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
			IsReadAhead = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			PrivateConsumerId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
