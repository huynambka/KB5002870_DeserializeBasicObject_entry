using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrDbCommitMgrUpdateHarden : SqlDenaliExtendedEvent
{
	public uint DatabaseId { get; set; }

	public SqlserverHadrCommitPolicy CommitPolicy { get; set; }

	public uint Delay { get; set; }

	public ulong PriorHardenedLogBlock { get; set; }

	public ulong NewHardenedLogBlock { get; set; }

	public Guid GroupId { get; set; }

	public Guid ReplicaId { get; set; }

	public Guid AgDatabaseId { get; set; }

	public override string EventName => "sqlserver.hadr_db_commit_mgr_update_harden";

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
			Delay = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			PriorHardenedLogBlock = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			NewHardenedLogBlock = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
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
