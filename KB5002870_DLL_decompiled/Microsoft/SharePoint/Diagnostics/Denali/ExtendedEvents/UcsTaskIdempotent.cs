using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class UcsTaskIdempotent : SqlDenaliExtendedEvent
{
	public string TaskAddress { get; set; }

	public UcsTaskIdempotentType TaskType { get; set; }

	public UcsTaskIdempotentEvent TaskEvent { get; set; }

	public UcsTaskIdempotentState TaskStateOld { get; set; }

	public string TaskDescription { get; set; }

	public override string EventName => "ucs.ucs_task_idempotent";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			TaskAddress = value;
			break;
		case 1:
			TaskType = (UcsTaskIdempotentType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			TaskEvent = (UcsTaskIdempotentEvent)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			TaskStateOld = (UcsTaskIdempotentState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			TaskDescription = value;
			break;
		}
	}
}
