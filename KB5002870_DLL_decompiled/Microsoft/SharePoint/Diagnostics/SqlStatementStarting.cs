using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class SqlStatementStarting : SqlExtendedEvent
{
	public ushort SourceDatabaseId { get; set; }

	public uint ObjectId { get; set; }

	public ushort ObjectType { get; set; }

	public SqlserverStatementState State { get; set; }

	public int Offset { get; set; }

	public int OffsetEnd { get; set; }

	public int NestLevel { get; set; }

	public override string EventName => "sqlserver.sql_statement_starting";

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
			State = (SqlserverStatementState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			Offset = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			OffsetEnd = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			NestLevel = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
