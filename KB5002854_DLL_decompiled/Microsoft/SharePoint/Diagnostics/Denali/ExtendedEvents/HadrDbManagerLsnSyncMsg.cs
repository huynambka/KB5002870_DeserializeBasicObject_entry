using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrDbManagerLsnSyncMsg : SqlDenaliExtendedEvent
{
	public Guid MessageLogId { get; set; }

	public string FlushedLog { get; set; }

	public string EndOfLog { get; set; }

	public string RedoPoint { get; set; }

	public string LogTruncationBlock { get; set; }

	public string HadrTruncationBlock { get; set; }

	public string RecoveryPoint { get; set; }

	public string SyncHardenedPoint { get; set; }

	public string MinimumSkipLsn { get; set; }

	public string HardenedSkipLsn { get; set; }

	public override string EventName => "sqlserver.hadr_db_manager_lsn_sync_msg";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			MessageLogId = Guid.Parse(value);
			break;
		case 1:
			FlushedLog = value;
			break;
		case 2:
			EndOfLog = value;
			break;
		case 3:
			RedoPoint = value;
			break;
		case 4:
			LogTruncationBlock = value;
			break;
		case 5:
			HadrTruncationBlock = value;
			break;
		case 6:
			RecoveryPoint = value;
			break;
		case 7:
			SyncHardenedPoint = value;
			break;
		case 8:
			MinimumSkipLsn = value;
			break;
		case 9:
			HardenedSkipLsn = value;
			break;
		}
	}
}
