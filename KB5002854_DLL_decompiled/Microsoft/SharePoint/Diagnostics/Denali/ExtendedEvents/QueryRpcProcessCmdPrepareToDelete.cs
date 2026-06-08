using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class QueryRpcProcessCmdPrepareToDelete : SqlDenaliExtendedEvent
{
	public ulong Accessor { get; set; }

	public ulong Row { get; set; }

	public override string EventName => "sqlserver.query_rpc_process_cmd_prepare_to_delete";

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
