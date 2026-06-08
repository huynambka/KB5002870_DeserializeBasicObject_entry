using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class QueryRpcPrepareCmdSetRangeWithCachedKeys : SqlDenaliExtendedEvent
{
	public ulong Accessor { get; set; }

	public ulong AccessorBindings { get; set; }

	public uint AccessorBufferSize { get; set; }

	public bool OneRow { get; set; }

	public override string EventName => "sqlserver.query_rpc_prepare_cmd_set_range_with_cached_keys";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Accessor = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			AccessorBindings = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			AccessorBufferSize = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			OneRow = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
