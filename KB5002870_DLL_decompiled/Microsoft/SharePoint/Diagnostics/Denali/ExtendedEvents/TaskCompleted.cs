using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class TaskCompleted : SqlDenaliExtendedEvent
{
	public string TaskAddress { get; set; }

	public ulong CpuTime { get; set; }

	public ulong Duration { get; set; }

	public override string EventName => "sqlos.task_completed";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			TaskAddress = value;
			break;
		case 1:
			CpuTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
