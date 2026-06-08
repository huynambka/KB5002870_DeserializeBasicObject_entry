using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrDbPartnerSetSyncState : SqlDenaliExtendedEvent
{
	public uint DatabaseId { get; set; }

	public SqlserverHadrCommitPolicy CommitPolicy { get; set; }

	public SqlserverHadrCommitPolicy CommitPolicyTarget { get; set; }

	public SqlserverHadrSyncState SyncState { get; set; }

	public ulong SyncLogBlock { get; set; }

	public Guid GroupId { get; set; }

	public Guid ReplicaId { get; set; }

	public Guid AgDatabaseId { get; set; }

	public override string EventName => "sqlserver.hadr_db_partner_set_sync_state";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			CommitPolicy = (SqlserverHadrCommitPolicy)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			CommitPolicyTarget = (SqlserverHadrCommitPolicy)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			SyncState = (SqlserverHadrSyncState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			SyncLogBlock = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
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
