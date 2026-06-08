using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrDbManagerBackupSyncMsg : SqlDenaliExtendedEvent
{
	public SqlserverHadrMessageType MessageType { get; set; }

	public uint MessageSubType { get; set; }

	public Guid MessageLogId { get; set; }

	public override string EventName => "sqlserver.hadr_db_manager_backup_sync_msg";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			MessageType = (SqlserverHadrMessageType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			MessageSubType = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			MessageLogId = Guid.Parse(value);
			break;
		}
	}
}
