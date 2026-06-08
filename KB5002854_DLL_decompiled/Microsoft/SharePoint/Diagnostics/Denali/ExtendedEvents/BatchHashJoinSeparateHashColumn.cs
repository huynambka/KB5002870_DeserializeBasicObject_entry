using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class BatchHashJoinSeparateHashColumn : SqlDenaliExtendedEvent
{
	public int NodeId { get; set; }

	public override string EventName => "sqlserver.batch_hash_join_separate_hash_column";

	public override void SetData(int id, string value)
	{
		if (id == 0)
		{
			NodeId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
		}
	}
}
