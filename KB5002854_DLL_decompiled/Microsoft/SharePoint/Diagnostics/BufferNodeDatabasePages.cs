using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class BufferNodeDatabasePages : SqlExtendedEvent
{
	public ulong Count { get; set; }

	public uint NodeId { get; set; }

	public override string EventName => "sqlserver.buffer_node_database_pages";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			NodeId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
