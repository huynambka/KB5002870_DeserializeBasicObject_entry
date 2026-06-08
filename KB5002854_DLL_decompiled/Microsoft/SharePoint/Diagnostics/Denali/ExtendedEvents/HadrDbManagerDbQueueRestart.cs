using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrDbManagerDbQueueRestart : SqlDenaliExtendedEvent
{
	public uint DatabaseId { get; set; }

	public ulong FlushedLog { get; set; }

	public ulong EndOfLog { get; set; }

	public SqlserverHadrDbMgrShutdown CleanShutdown { get; set; }

	public SqlserverHadrDbMgrEnableDisable LogAccept { get; set; }

	public Guid GroupId { get; set; }

	public Guid ReplicaId { get; set; }

	public Guid AgDatabaseId { get; set; }

	public override string EventName => "sqlserver.hadr_db_manager_db_queue_restart";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			FlushedLog = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			EndOfLog = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			CleanShutdown = (SqlserverHadrDbMgrShutdown)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			LogAccept = (SqlserverHadrDbMgrEnableDisable)Convert.ToInt32(value, CultureInfo.InvariantCulture);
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
