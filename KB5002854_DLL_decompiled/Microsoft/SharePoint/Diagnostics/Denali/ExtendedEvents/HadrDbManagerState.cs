using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrDbManagerState : SqlDenaliExtendedEvent
{
	public bool Success { get; set; }

	public SqlserverHadrDbMgrState CurrentState { get; set; }

	public SqlserverHadrDbMgrState ProposedState { get; set; }

	public SqlserverHadrDbMgrState TargetState { get; set; }

	public SqlserverHadrDbMgrObjectType DbmgrObjectType { get; set; }

	public Guid GroupId { get; set; }

	public Guid ReplicaId { get; set; }

	public Guid AgDatabaseId { get; set; }

	public override string EventName => "sqlserver.hadr_db_manager_state";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Success = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			CurrentState = (SqlserverHadrDbMgrState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			ProposedState = (SqlserverHadrDbMgrState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			TargetState = (SqlserverHadrDbMgrState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			DbmgrObjectType = (SqlserverHadrDbMgrObjectType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			GroupId = Guid.Parse(value);
			break;
		case 6:
			ReplicaId = Guid.Parse(value);
			break;
		case 7:
			AgDatabaseId = Guid.Parse(value);
			break;
		}
	}
}
