using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrDbCommitMgrHarden : SqlDenaliExtendedEvent
{
	public uint DatabaseId { get; set; }

	public SqlserverHadrCommitPolicy CommitPolicy { get; set; }

	public uint Delay { get; set; }

	public ulong TimeToCommit { get; set; }

	public uint Result { get; set; }

	public uint ValidLease { get; set; }

	public ulong WaitLogBlock { get; set; }

	public ulong HardenedLogBlock { get; set; }

	public Guid GroupId { get; set; }

	public Guid ReplicaId { get; set; }

	public Guid AgDatabaseId { get; set; }

	public override string EventName => "sqlserver.hadr_db_commit_mgr_harden";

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
			TimeToCommit = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			Result = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			ValidLease = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			WaitLogBlock = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			HardenedLogBlock = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			GroupId = Guid.Parse(value);
			break;
		case 9:
			ReplicaId = Guid.Parse(value);
			break;
		case 10:
			AgDatabaseId = Guid.Parse(value);
			break;
		}
	}
}
