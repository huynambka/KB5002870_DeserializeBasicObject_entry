using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class TraceFlagChanged : SqlDenaliExtendedEvent
{
	public uint Flag { get; set; }

	public SqlserverTraceFlagType Type { get; set; }

	public uint NewValue { get; set; }

	public override string EventName => "sqlserver.trace_flag_changed";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Flag = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			Type = (SqlserverTraceFlagType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			NewValue = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
