using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class ServerStartStop : SqlDenaliExtendedEvent
{
	public SqlserverServerStartStopOperation Operation { get; set; }

	public bool Success { get; set; }

	public override string EventName => "sqlserver.server_start_stop";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Operation = (SqlserverServerStartStopOperation)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			Success = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
