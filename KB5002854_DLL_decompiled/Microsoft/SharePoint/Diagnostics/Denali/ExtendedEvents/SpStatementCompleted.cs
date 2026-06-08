using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class SpStatementCompleted : SqlDenaliExtendedEvent
{
	public uint SourceDatabaseId { get; set; }

	public int ObjectId { get; set; }

	public SqlserverObjectType ObjectType { get; set; }

	public long Duration { get; set; }

	public ulong CpuTime { get; set; }

	public ulong PhysicalReads { get; set; }

	public ulong LogicalReads { get; set; }

	public ulong Writes { get; set; }

	public ulong RowCount { get; set; }

	public ulong LastRowCount { get; set; }

	public ushort NestLevel { get; set; }

	public int LineNumber { get; set; }

	public int Offset { get; set; }

	public int OffsetEnd { get; set; }

	public string ObjectName { get; set; }

	public string Statement { get; set; }

	public override string EventName => "sqlserver.sp_statement_completed";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			SourceDatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			ObjectId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			ObjectType = (SqlserverObjectType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			Duration = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			CpuTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			PhysicalReads = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			LogicalReads = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			Writes = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			RowCount = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 9:
			LastRowCount = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 10:
			NestLevel = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 11:
			LineNumber = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 12:
			Offset = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 13:
			OffsetEnd = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 14:
			ObjectName = value;
			break;
		case 15:
			Statement = value;
			break;
		}
	}
}
