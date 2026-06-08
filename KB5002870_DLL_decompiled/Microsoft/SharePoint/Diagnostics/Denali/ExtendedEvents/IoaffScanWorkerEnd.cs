using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class IoaffScanWorkerEnd : SqlDenaliExtendedEvent
{
	public ulong Timestamp { get; set; }

	public string RangeGenerator { get; set; }

	public uint WorkerId { get; set; }

	public long TotalPagesRead { get; set; }

	public long TotalPagesProcessed { get; set; }

	public long TotalRangesProcessed { get; set; }

	public long TotalRangesGeneratedForLocal { get; set; }

	public long TotalRangesGeneratedForRemote { get; set; }

	public long TotalRangesLocalRebalancedToThis { get; set; }

	public long TotalRangesRemoteRebalancedToThis { get; set; }

	public long TotalPagesLocalRebalancedToThis { get; set; }

	public long TotalPagesRemoteRebalancedToThis { get; set; }

	public long TotalRangesLocalRebalancedFromThis { get; set; }

	public long TotalRangesRemoteRebalancedFromThis { get; set; }

	public long TotalPagesLocalRebalancedFromThis { get; set; }

	public long TotalPagesRemoteRebalancedFromThis { get; set; }

	public ulong TotalTimeMs { get; set; }

	public override string EventName => "sqlserver.ioaff_scan_worker_end";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Timestamp = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			RangeGenerator = value;
			break;
		case 2:
			WorkerId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			TotalPagesRead = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			TotalPagesProcessed = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			TotalRangesProcessed = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			TotalRangesGeneratedForLocal = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			TotalRangesGeneratedForRemote = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			TotalRangesLocalRebalancedToThis = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 9:
			TotalRangesRemoteRebalancedToThis = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 10:
			TotalPagesLocalRebalancedToThis = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 11:
			TotalPagesRemoteRebalancedToThis = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 12:
			TotalRangesLocalRebalancedFromThis = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 13:
			TotalRangesRemoteRebalancedFromThis = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 14:
			TotalPagesLocalRebalancedFromThis = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 15:
			TotalPagesRemoteRebalancedFromThis = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 16:
			TotalTimeMs = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
