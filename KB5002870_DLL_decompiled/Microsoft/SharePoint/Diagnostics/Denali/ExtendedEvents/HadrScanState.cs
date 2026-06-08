using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrScanState : SqlDenaliExtendedEvent
{
	public bool Success { get; set; }

	public SqlserverHadrDbrScanState CurrentState { get; set; }

	public SqlserverHadrDbrScanState TargetState { get; set; }

	public Guid HadrDatabaseId { get; set; }

	public Guid AvailabilityReplicaId { get; set; }

	public string AvailabilityGroupResourceId { get; set; }

	public override string EventName => "sqlserver.hadr_scan_state";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Success = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			CurrentState = (SqlserverHadrDbrScanState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			TargetState = (SqlserverHadrDbrScanState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			HadrDatabaseId = Guid.Parse(value);
			break;
		case 4:
			AvailabilityReplicaId = Guid.Parse(value);
			break;
		case 5:
			AvailabilityGroupResourceId = value;
			break;
		}
	}
}
