using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class LogBufferAllocated : SqlDenaliExtendedEvent
{
	public string Address { get; set; }

	public uint Size { get; set; }

	public SqlserverLogBlockAllocationType Type { get; set; }

	public uint CurrentCount { get; set; }

	public override string EventName => "sqlserver.log_buffer_allocated";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Address = value;
			break;
		case 1:
			Size = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			Type = (SqlserverLogBlockAllocationType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			CurrentCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
