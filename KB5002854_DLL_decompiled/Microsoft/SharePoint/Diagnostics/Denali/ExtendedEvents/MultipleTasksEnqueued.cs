using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class MultipleTasksEnqueued : SqlDenaliExtendedEvent
{
	public uint TasksCount { get; set; }

	public uint ExecutionFlags { get; set; }

	public override string EventName => "sqlos.multiple_tasks_enqueued";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			TasksCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			ExecutionFlags = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
