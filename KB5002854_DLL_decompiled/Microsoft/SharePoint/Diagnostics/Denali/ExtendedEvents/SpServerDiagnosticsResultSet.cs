using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class SpServerDiagnosticsResultSet : SqlDenaliExtendedEvent
{
	public SqlserverEventOpcode Opcode { get; set; }

	public ulong IntervalTime { get; set; }

	public override string EventName => "sqlserver.sp_server_diagnostics_result_set";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Opcode = (SqlserverEventOpcode)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			IntervalTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
