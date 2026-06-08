using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class PageHeapMemoryFreed : SqlDenaliExtendedEvent
{
	public string Address { get; set; }

	public string PmoAddress { get; set; }

	public SqlosMemoryObjectType PmoType { get; set; }

	public override string EventName => "sqlos.page_heap_memory_freed";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Address = value;
			break;
		case 1:
			PmoAddress = value;
			break;
		case 2:
			PmoType = (SqlosMemoryObjectType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
