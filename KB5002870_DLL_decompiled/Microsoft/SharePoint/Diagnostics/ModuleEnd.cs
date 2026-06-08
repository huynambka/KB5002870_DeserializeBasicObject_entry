using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class ModuleEnd : SqlExtendedEvent
{
	public ushort SourceDatabaseId { get; set; }

	public int ObjectId { get; set; }

	public ulong Duration { get; set; }

	public ulong RowCount { get; set; }

	public string ObjectType { get; set; }

	public string ObjectName { get; set; }

	public override string EventName => "sqlserver.module_end";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			SourceDatabaseId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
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
			ObjectType = value;
			break;
		case 5:
			ObjectName = value;
			break;
		}
	}
}
