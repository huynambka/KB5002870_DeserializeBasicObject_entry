using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrTransportFlowControlAction : SqlDenaliExtendedEvent
{
	public SqlserverDbmFlowControlAction ControlAction { get; set; }

	public ulong Duration { get; set; }

	public Guid AvailabilityGroupId { get; set; }

	public Guid LocalAvailabilityReplicaId { get; set; }

	public Guid TargetAvailabilityReplicaId { get; set; }

	public override string EventName => "sqlserver.hadr_transport_flow_control_action";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			ControlAction = (SqlserverDbmFlowControlAction)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			AvailabilityGroupId = Guid.Parse(value);
			break;
		case 3:
			LocalAvailabilityReplicaId = Guid.Parse(value);
			break;
		case 4:
			TargetAvailabilityReplicaId = Guid.Parse(value);
			break;
		}
	}
}
