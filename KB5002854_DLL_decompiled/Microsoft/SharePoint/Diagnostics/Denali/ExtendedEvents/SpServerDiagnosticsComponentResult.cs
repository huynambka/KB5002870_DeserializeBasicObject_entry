using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class SpServerDiagnosticsComponentResult : SqlDenaliExtendedEvent
{
	public SqlserverSpServerDiagnosticsComponent Component { get; set; }

	public SqlserverSpServerDiagnosticsState State { get; set; }

	public string Data { get; set; }

	public override string EventName => "sqlserver.sp_server_diagnostics_component_result";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Component = (SqlserverSpServerDiagnosticsComponent)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			State = (SqlserverSpServerDiagnosticsState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			Data = value;
			break;
		}
	}
}
