using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrDatabaseReplicaDisjoinCompletion : SqlDenaliExtendedEvent
{
	public uint DatabaseId { get; set; }

	public string AvailabilityGroupName { get; set; }

	public string DatabaseName { get; set; }

	public override string EventName => "sqlserver.hadr_database_replica_disjoin_completion";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			AvailabilityGroupName = value;
			break;
		case 2:
			DatabaseName = value;
			break;
		}
	}
}
