using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class BufferManagerPageLifeExpectancy : SqlExtendedEvent
{
	public ulong Count { get; set; }

	public override string EventName => "sqlserver.buffer_manager_page_life_expectancy";

	public override void SetData(int id, string value)
	{
		if (id == 0)
		{
			Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
		}
	}
}
