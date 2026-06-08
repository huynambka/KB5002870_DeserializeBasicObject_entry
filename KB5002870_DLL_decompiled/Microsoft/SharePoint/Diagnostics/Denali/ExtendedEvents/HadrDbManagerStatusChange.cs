using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrDbManagerStatusChange : SqlDenaliExtendedEvent
{
	public SqlserverHadrDatabaseReplicaStatusChange Reason { get; set; }

	public Guid MessageLogId { get; set; }

	public override string EventName => "sqlserver.hadr_db_manager_status_change";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Reason = (SqlserverHadrDatabaseReplicaStatusChange)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			MessageLogId = Guid.Parse(value);
			break;
		}
	}
}
