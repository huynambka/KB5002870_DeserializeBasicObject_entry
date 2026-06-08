using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrTransportUcsConnectionInfo : SqlDenaliExtendedEvent
{
	public Guid AvailabilityGroupId { get; set; }

	public Guid LocalAvailabilityReplicaId { get; set; }

	public Guid TargetAvailabilityReplicaId { get; set; }

	public Guid UcsConnectionId { get; set; }

	public override string EventName => "sqlserver.hadr_transport_ucs_connection_info";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			AvailabilityGroupId = Guid.Parse(value);
			break;
		case 1:
			LocalAvailabilityReplicaId = Guid.Parse(value);
			break;
		case 2:
			TargetAvailabilityReplicaId = Guid.Parse(value);
			break;
		case 3:
			UcsConnectionId = Guid.Parse(value);
			break;
		}
	}
}
