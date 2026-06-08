using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class QueryRpcSetRange : SqlDenaliExtendedEvent
{
	public ulong Accessor { get; set; }

	public ulong AccessorBindings { get; set; }

	public uint AccessorBufferSize { get; set; }

	public SqlserverRangeOptions RangeOptions { get; set; }

	public bool UseLocalRowset { get; set; }

	public override string EventName => "sqlserver.query_rpc_set_range";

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
			RangeOptions = (SqlserverRangeOptions)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			UseLocalRowset = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
