using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrDbManagerDbStartdb : SqlDenaliExtendedEvent
{
	public uint DatabaseId { get; set; }

	public SqlserverHadrDbMgrEnableDisable LogAccept { get; set; }

	public Guid GroupId { get; set; }

	public Guid ReplicaId { get; set; }

	public Guid AgDatabaseId { get; set; }

	public override string EventName => "sqlserver.hadr_db_manager_db_startdb";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			LogAccept = (SqlserverHadrDbMgrEnableDisable)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			GroupId = Guid.Parse(value);
			break;
		case 3:
			ReplicaId = Guid.Parse(value);
			break;
		case 4:
			AgDatabaseId = Guid.Parse(value);
			break;
		}
	}
}
