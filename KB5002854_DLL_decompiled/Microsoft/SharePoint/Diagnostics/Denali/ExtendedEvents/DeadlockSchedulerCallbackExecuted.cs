using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class DeadlockSchedulerCallbackExecuted : SqlDenaliExtendedEvent
{
	public SqlosEventOpcode Opcode { get; set; }

	public ushort NodeId { get; set; }

	public SqlosWaitTypes WaitedResource { get; set; }

	public override string EventName => "sqlos.deadlock_scheduler_callback_executed";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Opcode = (SqlosEventOpcode)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			NodeId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			WaitedResource = (SqlosWaitTypes)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
