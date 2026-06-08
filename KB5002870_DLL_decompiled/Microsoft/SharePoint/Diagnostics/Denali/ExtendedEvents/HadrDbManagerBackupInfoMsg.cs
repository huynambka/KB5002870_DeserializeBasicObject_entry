using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrDbManagerBackupInfoMsg : SqlDenaliExtendedEvent
{
	public SqlserverHadrMessageType MessageType { get; set; }

	public uint MessageSubType { get; set; }

	public uint Status { get; set; }

	public string BackupLsn { get; set; }

	public string OldestXactLsn { get; set; }

	public string MinSkipLsn { get; set; }

	public Guid MessageLogId { get; set; }

	public override string EventName => "sqlserver.hadr_db_manager_backup_info_msg";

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
			Status = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			BackupLsn = value;
			break;
		case 4:
			OldestXactLsn = value;
			break;
		case 5:
			MinSkipLsn = value;
			break;
		case 6:
			MessageLogId = Guid.Parse(value);
			break;
		}
	}
}
