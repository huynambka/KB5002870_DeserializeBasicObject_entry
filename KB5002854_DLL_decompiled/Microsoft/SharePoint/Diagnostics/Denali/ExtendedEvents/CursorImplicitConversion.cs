using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class CursorImplicitConversion : SqlDenaliExtendedEvent
{
	public SqlserverCursorType FinalCursorType { get; set; }

	public int ProtocolExecutionId { get; set; }

	public SqlserverCursorType InitialCursorType { get; set; }

	public override string EventName => "sqlserver.cursor_implicit_conversion";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			FinalCursorType = (SqlserverCursorType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			ProtocolExecutionId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			InitialCursorType = (SqlserverCursorType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
