using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class TaskEnqueued : SqlDenaliExtendedEvent
{
	public string TaskAddress { get; set; }

	public string WorkerAddress { get; set; }

	public uint SchedulerId { get; set; }

	public override string EventName => "sqlos.task_enqueued";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			TaskAddress = value;
			break;
		case 1:
			WorkerAddress = value;
			break;
		case 2:
			SchedulerId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
