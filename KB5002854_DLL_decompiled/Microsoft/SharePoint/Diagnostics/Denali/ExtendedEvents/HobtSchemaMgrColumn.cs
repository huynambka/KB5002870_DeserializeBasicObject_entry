using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HobtSchemaMgrColumn : SqlDenaliExtendedEvent
{
	public ushort SchemaMgrDatabaseId { get; set; }

	public uint Version { get; set; }

	public SqlserverHobtSchemaMgrOperation Operation { get; set; }

	public ulong HobtId { get; set; }

	public SqlserverHobtSchemaMgrDdlOperation DdlOperation { get; set; }

	public uint ColumnId { get; set; }

	public override string EventName => "sqlserver.hobt_schema_mgr_column";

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
			DdlOperation = (SqlserverHobtSchemaMgrDdlOperation)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			ColumnId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
