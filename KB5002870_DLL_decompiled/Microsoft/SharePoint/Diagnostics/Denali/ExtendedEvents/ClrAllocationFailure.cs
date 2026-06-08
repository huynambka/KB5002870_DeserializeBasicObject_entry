using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class ClrAllocationFailure : SqlDenaliExtendedEvent
{
	public ulong AllocationSize { get; set; }

	public SqlclrCriticalLevelMap CriticalLevel { get; set; }

	public override string EventName => "sqlclr.clr_allocation_failure";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			AllocationSize = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			CriticalLevel = (SqlclrCriticalLevelMap)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
