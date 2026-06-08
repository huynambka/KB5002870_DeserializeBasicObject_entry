using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class SortMemoryGrantAdjustment : SqlExtendedEvent
{
	public ulong RowsetId { get; set; }

	public ulong AllocationUnitId { get; set; }

	public ushort DatabaseId { get; set; }

	public ushort FilegroupId { get; set; }

	public uint PreviousGrantInPages { get; set; }

	public uint RequestedGrantInPages { get; set; }

	public uint GrantDeltaInPages { get; set; }

	public uint NewGrantInPages { get; set; }

	public override string EventName => "sqlserver.sort_memory_grant_adjustment";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			RowsetId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			AllocationUnitId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			DatabaseId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			FilegroupId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			PreviousGrantInPages = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			RequestedGrantInPages = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			GrantDeltaInPages = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			NewGrantInPages = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
