using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class LongIoDetected : SqlDenaliExtendedEvent
{
	public uint Occurrences { get; set; }

	public ulong LongerThanSec { get; set; }

	public uint DatabaseId { get; set; }

	public string FileHandle { get; set; }

	public ulong LastLongIoOffset { get; set; }

	public string FilePath { get; set; }

	public override string EventName => "sqlserver.long_io_detected";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Occurrences = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			LongerThanSec = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			FileHandle = value;
			break;
		case 4:
			LastLongIoOffset = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			FilePath = value;
			break;
		}
	}
}
