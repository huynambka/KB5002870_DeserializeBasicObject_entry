using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrDbPartnerSetPolicy : SqlDenaliExtendedEvent
{
	public uint DatabaseId { get; set; }

	public SqlserverHadrCommitPolicy CommitPolicy { get; set; }

	public SqlserverHadrCommitPolicy CommitPolicyTarget { get; set; }

	public uint Delay { get; set; }

	public Guid GroupId { get; set; }

	public Guid ReplicaId { get; set; }

	public Guid AgDatabaseId { get; set; }

	public override string EventName => "sqlserver.hadr_db_partner_set_policy";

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
			Delay = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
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
