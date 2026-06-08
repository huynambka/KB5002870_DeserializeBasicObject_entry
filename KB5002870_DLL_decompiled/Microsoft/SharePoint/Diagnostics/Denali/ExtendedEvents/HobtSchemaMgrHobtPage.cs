using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HobtSchemaMgrHobtPage : SqlDenaliExtendedEvent
{
	public ushort SchemaMgrDatabaseId { get; set; }

	public uint Version { get; set; }

	public SqlserverHobtSchemaMgrOperation Operation { get; set; }

	public ulong HobtId { get; set; }

	public SqlserverHobtSchemaMgrAllocationUnit AllocationUnit { get; set; }

	public SqlserverHobtSchemaMgrHobtAllocationPage HobtAllocationPage { get; set; }

	public uint PageId { get; set; }

	public ushort FileId { get; set; }

	public override string EventName => "sqlserver.hobt_schema_mgr_hobt_page";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			SchemaMgrDatabaseId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			Version = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			Operation = (SqlserverHobtSchemaMgrOperation)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			HobtId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			AllocationUnit = (SqlserverHobtSchemaMgrAllocationUnit)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			HobtAllocationPage = (SqlserverHobtSchemaMgrHobtAllocationPage)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			PageId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			FileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
