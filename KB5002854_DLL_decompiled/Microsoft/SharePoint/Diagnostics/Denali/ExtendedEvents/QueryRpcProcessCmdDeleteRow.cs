using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class QueryRpcProcessCmdDeleteRow : SqlDenaliExtendedEvent
{
	public ulong Accessor { get; set; }

	public ulong Row { get; set; }

	public override string EventName => "sqlserver.query_rpc_process_cmd_delete_row";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Accessor = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			Row = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
