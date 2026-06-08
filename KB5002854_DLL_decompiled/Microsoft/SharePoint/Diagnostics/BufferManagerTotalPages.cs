using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class BufferManagerTotalPages : SqlExtendedEvent
{
	public ulong Count { get; set; }

	public override string EventName => "sqlserver.buffer_manager_total_pages";

	public override void SetData(int id, string value)
	{
		if (id == 0)
		{
			Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
		}
	}
}
