using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class SpStatementStarting : SqlDenaliExtendedEvent
{
	public uint SourceDatabaseId { get; set; }

	public int ObjectId { get; set; }

	public SqlserverObjectType ObjectType { get; set; }

	public SqlserverStatementStartingState State { get; set; }

	public ushort NestLevel { get; set; }

	public int LineNumber { get; set; }

	public int Offset { get; set; }

	public int OffsetEnd { get; set; }

	public string ObjectName { get; set; }

	public string Statement { get; set; }

	public override string EventName => "sqlserver.sp_statement_starting";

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
			State = (SqlserverStatementStartingState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			NestLevel = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			LineNumber = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			Offset = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			OffsetEnd = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			ObjectName = value;
			break;
		case 9:
			Statement = value;
			break;
		}
	}
}
