using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class PageReferenceTracker : SqlDenaliExtendedEvent
{
	public uint PartitionId { get; set; }

	public uint CallerPartitionId { get; set; }

	public ushort FileId { get; set; }

	public uint PageId { get; set; }

	public ulong AllocationUnitId { get; set; }

	public ulong BufferId { get; set; }

	public SqlserverBstatsBits Status { get; set; }

	public SqlserverReadWriteMode AccessMode { get; set; }

	public SqlserverPageClass Class { get; set; }

	public SqlserverPageLocation Location { get; set; }

	public override string EventName => "sqlserver.page_reference_tracker";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			PartitionId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			CallerPartitionId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			FileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			PageId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			AllocationUnitId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			BufferId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			Status = (SqlserverBstatsBits)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			AccessMode = (SqlserverReadWriteMode)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			Class = (SqlserverPageClass)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 9:
			Location = (SqlserverPageLocation)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
