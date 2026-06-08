using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class BufferManagerTargetPages : SqlDenaliExtendedEvent
{
	public ulong Count { get; set; }

	public override string EventName => "sqlserver.buffer_manager_target_pages";

	public override void SetData(int id, string value)
	{
		if (id == 0)
		{
			Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
		}
	}
}
