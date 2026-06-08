using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrDbManagerEstablishDbMsg : SqlDenaliExtendedEvent
{
	public SqlserverHadrDbMgrRoles MsgSource { get; set; }

	public Guid MessageLogId { get; set; }

	public string FlushedLog { get; set; }

	public string EndOfLog { get; set; }

	public string RecoveryPoint { get; set; }

	public string LogTruncationBlock { get; set; }

	public string HadrTruncationBlock { get; set; }

	public string LogBackupLsn { get; set; }

	public string MinimumSkipLsn { get; set; }

	public string RedoPoint { get; set; }

	public string RedoTime { get; set; }

	public override string EventName => "sqlserver.hadr_db_manager_establish_db_msg";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			MsgSource = (SqlserverHadrDbMgrRoles)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			MessageLogId = Guid.Parse(value);
			break;
		case 2:
			FlushedLog = value;
			break;
		case 3:
			EndOfLog = value;
			break;
		case 4:
			RecoveryPoint = value;
			break;
		case 5:
			LogTruncationBlock = value;
			break;
		case 6:
			HadrTruncationBlock = value;
			break;
		case 7:
			LogBackupLsn = value;
			break;
		case 8:
			MinimumSkipLsn = value;
			break;
		case 9:
			RedoPoint = value;
			break;
		case 10:
			RedoTime = value;
			break;
		}
	}
}
