using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrTransportSessionState : SqlDenaliExtendedEvent
{
	public bool Success { get; set; }

	public SqlserverHadrSessionState CurrentState { get; set; }

	public SqlserverHadrSessionState TargetState { get; set; }

	public Guid AvailabilityGroupId { get; set; }

	public Guid LocalAvailabilityReplicaId { get; set; }

	public Guid TargetAvailabilityReplicaId { get; set; }

	public override string EventName => "sqlserver.hadr_transport_session_state";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Success = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			CurrentState = (SqlserverHadrSessionState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			TargetState = (SqlserverHadrSessionState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			AvailabilityGroupId = Guid.Parse(value);
			break;
		case 4:
			LocalAvailabilityReplicaId = Guid.Parse(value);
			break;
		case 5:
			TargetAvailabilityReplicaId = Guid.Parse(value);
			break;
		}
	}
}
