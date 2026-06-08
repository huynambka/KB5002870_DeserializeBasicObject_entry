using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrWsfcChangeNotifierNodeNotOnline : SqlDenaliExtendedEvent
{
	public SqlserverHadrAgccClusterNodeState LocalNodeState { get; set; }

	public override string EventName => "sqlserver.hadr_wsfc_change_notifier_node_not_online";

	public override void SetData(int id, string value)
	{
		if (id == 0)
		{
			LocalNodeState = (SqlserverHadrAgccClusterNodeState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
		}
	}
}
