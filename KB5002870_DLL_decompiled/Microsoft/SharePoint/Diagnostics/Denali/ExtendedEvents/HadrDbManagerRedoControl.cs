using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrDbManagerRedoControl : SqlDenaliExtendedEvent
{
	public uint DatabaseId { get; set; }

	public SqlserverHadrDbMgrEnableDisable RedoStatus { get; set; }

	public SqlserverHadrDbMgrShutdown ShutdownType { get; set; }

	public string Stopat { get; set; }

	public Guid GroupId { get; set; }

	public Guid ReplicaId { get; set; }

	public Guid AgDatabaseId { get; set; }

	public override string EventName => "sqlserver.hadr_db_manager_redo_control";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			RedoStatus = (SqlserverHadrDbMgrEnableDisable)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			ShutdownType = (SqlserverHadrDbMgrShutdown)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			Stopat = value;
			break;
		case 4:
			GroupId = Guid.Parse(value);
			break;
		case 5:
			ReplicaId = Guid.Parse(value);
			break;
		case 6:
			AgDatabaseId = Guid.Parse(value);
			break;
		}
	}
}
