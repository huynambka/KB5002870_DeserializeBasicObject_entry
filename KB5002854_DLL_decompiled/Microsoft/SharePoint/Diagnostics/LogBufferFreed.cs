using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class LogBufferFreed : SqlExtendedEvent
{
	public long Address { get; set; }

	public uint CurrentCount { get; set; }

	public override string EventName => "sqlserver.log_buffer_freed";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Address = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			CurrentCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
