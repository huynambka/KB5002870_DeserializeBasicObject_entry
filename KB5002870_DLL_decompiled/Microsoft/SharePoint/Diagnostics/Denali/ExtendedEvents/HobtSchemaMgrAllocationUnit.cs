using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HobtSchemaMgrAllocationUnit : SqlDenaliExtendedEvent
{
	public ushort SchemaMgrDatabaseId { get; set; }

	public uint Version { get; set; }

	public SqlserverHobtSchemaMgrOperation Operation { get; set; }

	public ulong HobtId { get; set; }

	public SqlserverHobtSchemaMgrAllocationUnit AllocationUnit { get; set; }

	public ushort AuFgId { get; set; }

	public ushort AuFirstFileId { get; set; }

	public uint AuFirstPageId { get; set; }

	public ushort AuRootFileId { get; set; }

	public uint AuRootPageId { get; set; }

	public ushort AuIamFileId { get; set; }

	public uint AuIamPageId { get; set; }

	public ulong PageCountLeaf { get; set; }

	public ulong PageCountUsed { get; set; }

	public ulong PageCountReserved { get; set; }

	public override string EventName => "sqlserver.hobt_schema_mgr_allocation_unit";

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
			AuFgId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			AuFirstFileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			AuFirstPageId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			AuRootFileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 9:
			AuRootPageId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 10:
			AuIamFileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 11:
			AuIamPageId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 12:
			PageCountLeaf = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 13:
			PageCountUsed = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 14:
			PageCountReserved = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
