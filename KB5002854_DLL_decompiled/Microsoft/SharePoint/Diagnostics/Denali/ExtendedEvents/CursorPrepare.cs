using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class CursorPrepare : SqlDenaliExtendedEvent
{
	public int ProtocolExecutionId { get; set; }

	public override string EventName => "sqlserver.cursor_prepare";

	public override void SetData(int id, string value)
	{
		if (id == 0)
		{
			ProtocolExecutionId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
		}
	}
}
