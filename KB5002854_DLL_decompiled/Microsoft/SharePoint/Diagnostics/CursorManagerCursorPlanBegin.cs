using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class CursorManagerCursorPlanBegin : SqlExtendedEvent
{
	public ulong Count { get; set; }

	public uint CursorType { get; set; }

	public override string EventName => "sqlserver.cursor_manager_cursor_plan_begin";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			CursorType = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
