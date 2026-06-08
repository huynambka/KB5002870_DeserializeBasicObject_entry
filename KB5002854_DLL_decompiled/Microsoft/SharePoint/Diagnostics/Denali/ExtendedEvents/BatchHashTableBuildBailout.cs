using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class BatchHashTableBuildBailout : SqlDenaliExtendedEvent
{
	public int NodeId { get; set; }

	public long MemoryLimitKb { get; set; }

	public override string EventName => "sqlserver.batch_hash_table_build_bailout";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			NodeId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			MemoryLimitKb = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
