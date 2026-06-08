using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class SqlExitInvoked : SqlDenaliExtendedEvent
{
	public uint ExitCode { get; set; }

	public SqlserverSqlShutdownOption ShutdownOption { get; set; }

	public override string EventName => "sqlserver.sql_exit_invoked";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			ExitCode = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			ShutdownOption = (SqlserverSqlShutdownOption)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
