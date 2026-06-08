using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class TaskStarted : SqlDenaliExtendedEvent
{
	public string TaskAddress { get; set; }

	public string EntryPoint { get; set; }

	public ulong PendingTime { get; set; }

	public override string EventName => "sqlos.task_started";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			TaskAddress = value;
			break;
		case 1:
			EntryPoint = value;
			break;
		case 2:
			PendingTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
