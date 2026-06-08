using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class LogBufferFreed : SqlDenaliExtendedEvent
{
	public string Address { get; set; }

	public uint CurrentCount { get; set; }

	public override string EventName => "sqlserver.log_buffer_freed";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Address = value;
			break;
		case 1:
			CurrentCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
