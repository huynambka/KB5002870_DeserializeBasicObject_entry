using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class ScanStopped : SqlDenaliExtendedEvent
{
	public uint DatabaseId { get; set; }

	public int ObjectId { get; set; }

	public uint IndexId { get; set; }

	public ulong HobtId { get; set; }

	public ulong LogicalReads { get; set; }

	public ulong PhysicalReads { get; set; }

	public string DatabaseName { get; set; }

	public override string EventName => "sqlserver.scan_stopped";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			ObjectId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			IndexId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			HobtId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			LogicalReads = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			PhysicalReads = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			DatabaseName = value;
			break;
		}
	}
}
