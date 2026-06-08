using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class CursorOpen : SqlDenaliExtendedEvent
{
	public SqlserverCursorType CursorType { get; set; }

	public int ProtocolExecutionId { get; set; }

	public override string EventName => "sqlserver.cursor_open";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			CursorType = (SqlserverCursorType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			ProtocolExecutionId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
