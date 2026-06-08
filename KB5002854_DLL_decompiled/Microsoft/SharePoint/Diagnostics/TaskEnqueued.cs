using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class TaskEnqueued : SqlExtendedEvent
{
	public long TaskAddress { get; set; }

	public long WorkerAddress { get; set; }

	public uint SchedulerId { get; set; }

	public override string EventName => "sqlos.task_enqueued";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			TaskAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			WorkerAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			SchedulerId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
