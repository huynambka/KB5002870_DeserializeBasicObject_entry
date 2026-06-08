using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class SortStatisticsTracing : SqlDenaliExtendedEvent
{
	public ulong RowsetId { get; set; }

	public ulong AllocationUnitId { get; set; }

	public uint DatabaseId { get; set; }

	public ushort FilegroupId { get; set; }

	public uint InputPhaseMaxBuffers { get; set; }

	public uint InputPhaseMaxFanout { get; set; }

	public uint InputPhaseMaxIo { get; set; }

	public uint InputPhaseBobs { get; set; }

	public uint MergePhaseMaxBuffers { get; set; }

	public uint MergePhaseMaxFanout { get; set; }

	public uint MergePhaseBobs { get; set; }

	public uint MaxMemoryGrant { get; set; }

	public ulong EstimateTotalRows { get; set; }

	public bool IsFastKeyOptimized { get; set; }

	public bool IsUnique { get; set; }

	public bool IsPartitioned { get; set; }

	public bool IsManual { get; set; }

	public override string EventName => "sqlserver.sort_statistics_tracing";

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
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			FilegroupId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			InputPhaseMaxBuffers = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			InputPhaseMaxFanout = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			InputPhaseMaxIo = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			InputPhaseBobs = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			MergePhaseMaxBuffers = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 9:
			MergePhaseMaxFanout = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 10:
			MergePhaseBobs = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 11:
			MaxMemoryGrant = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 12:
			EstimateTotalRows = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 13:
			IsFastKeyOptimized = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 14:
			IsUnique = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 15:
			IsPartitioned = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 16:
			IsManual = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
