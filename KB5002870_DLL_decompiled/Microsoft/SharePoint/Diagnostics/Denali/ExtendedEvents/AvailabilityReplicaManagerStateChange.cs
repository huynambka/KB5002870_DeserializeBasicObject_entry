using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class AvailabilityReplicaManagerStateChange : SqlDenaliExtendedEvent
{
	public SqlserverAvailabilityReplicaManagerState CurrentState { get; set; }

	public override string EventName => "sqlserver.availability_replica_manager_state_change";

	public override void SetData(int id, string value)
	{
		if (id == 0)
		{
			CurrentState = (SqlserverAvailabilityReplicaManagerState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
		}
	}
}
