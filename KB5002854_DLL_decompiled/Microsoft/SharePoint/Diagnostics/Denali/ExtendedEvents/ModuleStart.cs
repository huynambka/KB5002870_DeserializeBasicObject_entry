using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class ModuleStart : SqlDenaliExtendedEvent
{
	public uint SourceDatabaseId { get; set; }

	public int ObjectId { get; set; }

	public int LineNumber { get; set; }

	public int Offset { get; set; }

	public int OffsetEnd { get; set; }

	public string ObjectType { get; set; }

	public string ObjectName { get; set; }

	public string Statement { get; set; }

	public override string EventName => "sqlserver.module_start";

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
			LineNumber = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			Offset = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			OffsetEnd = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			ObjectType = value;
			break;
		case 6:
			ObjectName = value;
			break;
		case 7:
			Statement = value;
			break;
		}
	}
}
