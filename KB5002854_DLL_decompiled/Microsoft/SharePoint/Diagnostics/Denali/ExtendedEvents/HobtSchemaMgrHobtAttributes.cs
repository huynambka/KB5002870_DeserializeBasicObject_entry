using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HobtSchemaMgrHobtAttributes : SqlDenaliExtendedEvent
{
	public ushort SchemaMgrDatabaseId { get; set; }

	public uint Version { get; set; }

	public SqlserverHobtSchemaMgrOperation Operation { get; set; }

	public ulong HobtId { get; set; }

	public ulong RowCount { get; set; }

	public ushort FileStreamFileGroupId { get; set; }

	public SqlserverHobtSchemaMgrHobtCompressLevel CompressLevel { get; set; }

	public SqlserverHobtSchemaMgrHobtLobStatus LobStatus { get; set; }

	public bool Unique { get; set; }

	public bool Replicated { get; set; }

	public bool LogOffRowsForReplication { get; set; }

	public bool ColumnStore { get; set; }

	public bool SeReplicated { get; set; }

	public override string EventName => "sqlserver.hobt_schema_mgr_hobt_attributes";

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
			RowCount = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			FileStreamFileGroupId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			CompressLevel = (SqlserverHobtSchemaMgrHobtCompressLevel)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			LobStatus = (SqlserverHobtSchemaMgrHobtLobStatus)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			Unique = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 9:
			Replicated = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 10:
			LogOffRowsForReplication = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 11:
			ColumnStore = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 12:
			SeReplicated = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
