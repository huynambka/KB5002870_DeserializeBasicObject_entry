using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class UcsTaskPeriodicWork : SqlDenaliExtendedEvent
{
	public UcsOperationStage Stage { get; set; }

	public uint NumHandlersStarted { get; set; }

	public override string EventName => "ucs.ucs_task_periodic_work";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Stage = (UcsOperationStage)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			NumHandlersStarted = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
