using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class ModuleStart : SqlExtendedEvent
{
	public ushort SourceDatabaseId { get; set; }

	public int ObjectId { get; set; }

	public string ObjectType { get; set; }

	public string ObjectName { get; set; }

	public override string EventName => "sqlserver.module_start";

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
			ObjectType = value;
			break;
		case 3:
			ObjectName = value;
			break;
		}
	}
}
