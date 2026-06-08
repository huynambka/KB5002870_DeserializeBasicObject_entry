using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrAgWsfcResourceState : SqlDenaliExtendedEvent
{
	public SqlserverHadrClusterResourceState ResourceState { get; set; }

	public string IdOrName { get; set; }

	public override string EventName => "sqlserver.hadr_ag_wsfc_resource_state";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			ResourceState = (SqlserverHadrClusterResourceState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			IdOrName = value;
			break;
		}
	}
}
