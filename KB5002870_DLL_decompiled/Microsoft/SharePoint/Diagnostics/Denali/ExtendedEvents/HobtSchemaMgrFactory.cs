using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HobtSchemaMgrFactory : SqlDenaliExtendedEvent
{
	public ushort SchemaMgrDatabaseId { get; set; }

	public uint Version { get; set; }

	public SqlserverHobtSchemaMgrOperation Operation { get; set; }

	public string SchemaMgrAddr { get; set; }

	public override string EventName => "sqlserver.hobt_schema_mgr_factory";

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
			SchemaMgrAddr = value;
			break;
		}
	}
}
