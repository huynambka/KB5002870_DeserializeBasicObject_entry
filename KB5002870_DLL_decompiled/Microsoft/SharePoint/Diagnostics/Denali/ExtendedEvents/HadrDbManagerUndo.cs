using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrDbManagerUndo : SqlDenaliExtendedEvent
{
	public uint DatabaseId { get; set; }

	public ulong FlushedLog { get; set; }

	public ulong EndOfLog { get; set; }

	public ulong LogTruncationBlock { get; set; }

	public ulong HadrTruncationBlock { get; set; }

	public ulong RecoveryPoint { get; set; }

	public ulong UndoScan { get; set; }

	public ulong UndoSafeBlock { get; set; }

	public ulong UndoPageid { get; set; }

	public SqlserverHadrDbMgrUndoPhase UndoPhase { get; set; }

	public Guid GroupId { get; set; }

	public Guid ReplicaId { get; set; }

	public Guid AgDatabaseId { get; set; }

	public override string EventName => "sqlserver.hadr_db_manager_undo";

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
			LogTruncationBlock = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			HadrTruncationBlock = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			RecoveryPoint = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			UndoScan = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			UndoSafeBlock = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			UndoPageid = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 9:
			UndoPhase = (SqlserverHadrDbMgrUndoPhase)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 10:
			GroupId = Guid.Parse(value);
			break;
		case 11:
			ReplicaId = Guid.Parse(value);
			break;
		case 12:
			AgDatabaseId = Guid.Parse(value);
			break;
		}
	}
}
