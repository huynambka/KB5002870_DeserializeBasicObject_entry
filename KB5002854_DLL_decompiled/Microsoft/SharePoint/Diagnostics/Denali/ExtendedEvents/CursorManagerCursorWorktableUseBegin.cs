using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class CursorManagerCursorWorktableUseBegin : SqlDenaliExtendedEvent
{
	public ulong Count { get; set; }

	public uint CursorType { get; set; }

	public override string EventName => "sqlserver.cursor_manager_cursor_worktable_use_begin";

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
