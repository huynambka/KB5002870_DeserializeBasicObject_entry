using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class ExecutionWarning : SqlDenaliExtendedEvent
{
	public ulong Duration { get; set; }

	public SqlserverExecutionWarningType WarningType { get; set; }

	public string ServerMemoryGrants { get; set; }

	public override string EventName => "sqlserver.execution_warning";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			WarningType = (SqlserverExecutionWarningType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			ServerMemoryGrants = value;
			break;
		}
	}
}
