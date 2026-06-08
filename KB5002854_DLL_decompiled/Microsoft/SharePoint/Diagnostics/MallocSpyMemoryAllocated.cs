using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class MallocSpyMemoryAllocated : SqlExtendedEvent
{
	public long Address { get; set; }

	public ulong Size { get; set; }

	public byte Tag { get; set; }

	public uint AllocationStamp { get; set; }

	public long PmoAddress { get; set; }

	public SqlosMemoryObjectType PmoType { get; set; }

	public override string EventName => "sqlos.malloc_spy_memory_allocated";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Address = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			Size = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			Tag = Convert.ToByte(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			AllocationStamp = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			PmoAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			PmoType = (SqlosMemoryObjectType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
