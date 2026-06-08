using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class QueryRpcEndUpdate : SqlDenaliExtendedEvent
{
	public bool UseLocalRowset { get; set; }

	public override string EventName => "sqlserver.query_rpc_end_update";

	public override void SetData(int id, string value)
	{
		if (id == 0)
		{
			UseLocalRowset = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
		}
	}
}
