using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class AvailabilityReplicaAutomaticFailoverValidation : SqlDenaliExtendedEvent
{
	public bool ForcedQuorum { get; set; }

	public bool JoinedAndSynchronized { get; set; }

	public bool PreviousPrimaryOrAutomaticFailoverTarget { get; set; }

	public Guid AvailabilityGroupId { get; set; }

	public string AvailabilityGroupName { get; set; }

	public Guid AvailabilityReplicaId { get; set; }

	public override string EventName => "sqlserver.availability_replica_automatic_failover_validation";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			ForcedQuorum = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			JoinedAndSynchronized = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			PreviousPrimaryOrAutomaticFailoverTarget = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			AvailabilityGroupId = Guid.Parse(value);
			break;
		case 4:
			AvailabilityGroupName = value;
			break;
		case 5:
			AvailabilityReplicaId = Guid.Parse(value);
			break;
		}
	}
}
