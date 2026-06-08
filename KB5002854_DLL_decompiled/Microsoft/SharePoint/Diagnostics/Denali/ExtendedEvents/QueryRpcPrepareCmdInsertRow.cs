using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class QueryRpcPrepareCmdInsertRow : SqlDenaliExtendedEvent
{
	public ulong Accessor { get; set; }

	public ulong AccessorBindings { get; set; }

	public uint AccessorBufferSize { get; set; }

	public bool UseLocateOrInsert { get; set; }

	public override string EventName => "sqlserver.query_rpc_prepare_cmd_insert_row";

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
			UseLocateOrInsert = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
