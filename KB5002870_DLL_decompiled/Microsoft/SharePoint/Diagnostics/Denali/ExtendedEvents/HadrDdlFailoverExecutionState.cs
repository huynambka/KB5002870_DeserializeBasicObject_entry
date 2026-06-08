using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrDdlFailoverExecutionState : SqlDenaliExtendedEvent
{
	public SqlserverHadrDdlFailoverExecutionState CurrentState { get; set; }

	public string AgName { get; set; }

	public override string EventName => "sqlserver.hadr_ddl_failover_execution_state";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			CurrentState = (SqlserverHadrDdlFailoverExecutionState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			AgName = value;
			break;
		}
	}
}
