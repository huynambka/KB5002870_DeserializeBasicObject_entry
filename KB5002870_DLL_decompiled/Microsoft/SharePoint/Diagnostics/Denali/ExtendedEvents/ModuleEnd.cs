using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class ModuleEnd : SqlDenaliExtendedEvent
{
	public uint SourceDatabaseId { get; set; }

	public int ObjectId { get; set; }

	public ulong Duration { get; set; }

	public ulong RowCount { get; set; }

	public int LineNumber { get; set; }

	public int Offset { get; set; }

	public int OffsetEnd { get; set; }

	public string ObjectType { get; set; }

	public string ObjectName { get; set; }

	public string Statement { get; set; }

	public override string EventName => "sqlserver.module_end";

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
			Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			RowCount = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			LineNumber = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			Offset = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			OffsetEnd = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			ObjectType = value;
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
