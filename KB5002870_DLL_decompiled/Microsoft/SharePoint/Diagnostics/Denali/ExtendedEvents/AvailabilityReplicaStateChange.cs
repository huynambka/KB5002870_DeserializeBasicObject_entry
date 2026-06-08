using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class AvailabilityReplicaStateChange : SqlDenaliExtendedEvent
{
	public SqlserverAvailabilityReplicaState PreviousState { get; set; }

	public SqlserverAvailabilityReplicaState CurrentState { get; set; }

	public Guid AvailabilityGroupId { get; set; }

	public string AvailabilityGroupName { get; set; }

	public Guid AvailabilityReplicaId { get; set; }

	public override string EventName => "sqlserver.availability_replica_state_change";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			PreviousState = (SqlserverAvailabilityReplicaState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			CurrentState = (SqlserverAvailabilityReplicaState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			AvailabilityGroupId = Guid.Parse(value);
			break;
		case 3:
			AvailabilityGroupName = value;
			break;
		case 4:
			AvailabilityReplicaId = Guid.Parse(value);
			break;
		}
	}
}
