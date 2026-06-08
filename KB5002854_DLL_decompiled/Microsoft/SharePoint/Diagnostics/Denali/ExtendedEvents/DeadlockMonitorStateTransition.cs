using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class DeadlockMonitorStateTransition : SqlDenaliExtendedEvent
{
	public ulong CountCycles { get; set; }

	public ushort PrevState { get; set; }

	public ushort NewState { get; set; }

	public override string EventName => "sqlserver.deadlock_monitor_state_transition";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			CountCycles = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			PrevState = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			NewState = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
