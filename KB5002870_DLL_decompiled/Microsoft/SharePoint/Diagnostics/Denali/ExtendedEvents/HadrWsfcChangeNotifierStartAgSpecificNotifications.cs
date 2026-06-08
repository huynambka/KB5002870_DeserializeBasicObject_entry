using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrWsfcChangeNotifierStartAgSpecificNotifications : SqlDenaliExtendedEvent
{
	public ulong NotificationKey { get; set; }

	public string AvailabilityGroupId { get; set; }

	public override string EventName => "sqlserver.hadr_wsfc_change_notifier_start_ag_specific_notifications";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			NotificationKey = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			AvailabilityGroupId = value;
			break;
		}
	}
}
