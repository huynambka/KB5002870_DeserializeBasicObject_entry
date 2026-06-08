using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class QueryRpcProcessCmdGetData : SqlDenaliExtendedEvent
{
	public ulong Accessor { get; set; }

	public override string EventName => "sqlserver.query_rpc_process_cmd_get_data";

	public override void SetData(int id, string value)
	{
		if (id == 0)
		{
			Accessor = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
		}
	}
}
