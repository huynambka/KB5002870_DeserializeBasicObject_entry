using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrDbManagerSuspendResume : SqlDenaliExtendedEvent
{
	public uint DatabaseId { get; set; }

	public SqlserverHadrSuspendResume SuspendStatus { get; set; }

	public SqlserverHadrSuspendResumeSource SuspendSource { get; set; }

	public Guid GroupId { get; set; }

	public Guid ReplicaId { get; set; }

	public Guid AgDatabaseId { get; set; }

	public override string EventName => "sqlserver.hadr_db_manager_suspend_resume";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			SuspendStatus = (SqlserverHadrSuspendResume)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			SuspendSource = (SqlserverHadrSuspendResumeSource)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			GroupId = Guid.Parse(value);
			break;
		case 4:
			ReplicaId = Guid.Parse(value);
			break;
		case 5:
			AgDatabaseId = Guid.Parse(value);
			break;
		}
	}
}
