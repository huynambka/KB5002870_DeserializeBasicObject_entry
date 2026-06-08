using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class SqlStatementCompleted : SqlExtendedEvent
{
	public ushort SourceDatabaseId { get; set; }

	public uint ObjectId { get; set; }

	public ushort ObjectType { get; set; }

	public uint Cpu { get; set; }

	public long Duration { get; set; }

	public ulong Reads { get; set; }

	public ulong Writes { get; set; }

	public override string EventName => "sqlserver.sql_statement_completed";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			SourceDatabaseId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			ObjectId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			ObjectType = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			Cpu = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			Duration = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			Reads = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			Writes = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
