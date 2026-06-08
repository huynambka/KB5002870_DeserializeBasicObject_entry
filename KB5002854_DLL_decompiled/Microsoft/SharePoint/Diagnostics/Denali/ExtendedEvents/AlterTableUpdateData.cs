using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class AlterTableUpdateData : SqlDenaliExtendedEvent
{
	public int ObjectId { get; set; }

	public SqlserverAlterTableUpdateDataReason Reason { get; set; }

	public override string EventName => "sqlserver.alter_table_update_data";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			ObjectId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			Reason = (SqlserverAlterTableUpdateDataReason)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
