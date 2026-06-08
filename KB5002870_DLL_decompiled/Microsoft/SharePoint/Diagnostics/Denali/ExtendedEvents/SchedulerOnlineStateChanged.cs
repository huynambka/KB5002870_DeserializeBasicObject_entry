using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class SchedulerOnlineStateChanged : SqlDenaliExtendedEvent
{
	public uint Id { get; set; }

	public bool IsOnline { get; set; }

	public override string EventName => "sqlos.scheduler_online_state_changed";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Id = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			IsOnline = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
