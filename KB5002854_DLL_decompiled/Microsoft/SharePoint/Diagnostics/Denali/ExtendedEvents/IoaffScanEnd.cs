using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class IoaffScanEnd : SqlDenaliExtendedEvent
{
	public ulong Timestamp { get; set; }

	public string RangeGenerator { get; set; }

	public uint RangesTotal { get; set; }

	public ulong PagesTotal { get; set; }

	public ulong UpperLevelPagesTotal { get; set; }

	public ulong TotalTimeMs { get; set; }

	public override string EventName => "sqlserver.ioaff_scan_end";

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
			RangesTotal = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			PagesTotal = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			UpperLevelPagesTotal = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			TotalTimeMs = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
