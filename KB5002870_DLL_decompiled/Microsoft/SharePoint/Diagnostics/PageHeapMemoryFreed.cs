using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class PageHeapMemoryFreed : SqlExtendedEvent
{
	public long Address { get; set; }

	public long PmoAddress { get; set; }

	public SqlosMemoryObjectType PmoType { get; set; }

	public override string EventName => "sqlos.page_heap_memory_freed";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Address = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			PmoAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			PmoType = (SqlosMemoryObjectType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
