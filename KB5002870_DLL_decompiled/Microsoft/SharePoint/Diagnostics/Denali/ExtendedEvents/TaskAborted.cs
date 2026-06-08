using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class TaskAborted : SqlDenaliExtendedEvent
{
	public string TaskAddress { get; set; }

	public SqlosTaskAbortState State { get; set; }

	public override string EventName => "sqlos.task_aborted";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			TaskAddress = value;
			break;
		case 1:
			State = (SqlosTaskAbortState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
