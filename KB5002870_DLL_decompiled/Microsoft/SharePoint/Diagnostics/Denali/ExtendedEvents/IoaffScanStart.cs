using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class IoaffScanStart : SqlDenaliExtendedEvent
{
	public ulong Timestamp { get; set; }

	public string RangeGenerator { get; set; }

	public uint Dop { get; set; }

	public uint FileCount { get; set; }

	public uint MaxRangeLength { get; set; }

	public override string EventName => "sqlserver.ioaff_scan_start";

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
			Dop = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			FileCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			MaxRangeLength = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
