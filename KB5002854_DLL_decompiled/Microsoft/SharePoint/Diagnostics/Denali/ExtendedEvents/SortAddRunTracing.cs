using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class SortAddRunTracing : SqlDenaliExtendedEvent
{
	public ulong RowsetId { get; set; }

	public ulong AllocationUnitId { get; set; }

	public uint DatabaseId { get; set; }

	public ushort FilegroupId { get; set; }

	public uint RunId { get; set; }

	public uint RunLengthInPages { get; set; }

	public ushort RunFirstPageFileId { get; set; }

	public uint RunFirstPagePageId { get; set; }

	public override string EventName => "sqlserver.sort_add_run_tracing";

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
			RunId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			RunLengthInPages = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			RunFirstPageFileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			RunFirstPagePageId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
