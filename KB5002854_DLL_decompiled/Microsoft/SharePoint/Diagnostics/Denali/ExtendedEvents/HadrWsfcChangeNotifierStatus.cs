using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrWsfcChangeNotifierStatus : SqlDenaliExtendedEvent
{
	public SqlserverHadrWsfcChangeNotifierStatus CurrentStatus { get; set; }

	public override string EventName => "sqlserver.hadr_wsfc_change_notifier_status";

	public override void SetData(int id, string value)
	{
		if (id == 0)
		{
			CurrentStatus = (SqlserverHadrWsfcChangeNotifierStatus)Convert.ToInt32(value, CultureInfo.InvariantCulture);
		}
	}
}
