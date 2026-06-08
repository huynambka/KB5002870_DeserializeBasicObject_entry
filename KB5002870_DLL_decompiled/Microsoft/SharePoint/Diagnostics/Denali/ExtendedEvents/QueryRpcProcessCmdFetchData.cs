using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class QueryRpcProcessCmdFetchData : SqlDenaliExtendedEvent
{
	public ulong Accessor { get; set; }

	public override string EventName => "sqlserver.query_rpc_process_cmd_fetch_data";

	public override void SetData(int id, string value)
	{
		if (id == 0)
		{
			Accessor = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
		}
	}
}
