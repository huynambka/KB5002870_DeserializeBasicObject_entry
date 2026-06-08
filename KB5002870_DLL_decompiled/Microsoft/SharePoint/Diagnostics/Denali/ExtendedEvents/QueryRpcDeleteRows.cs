using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class QueryRpcDeleteRows : SqlDenaliExtendedEvent
{
	public bool UseLocalRowset { get; set; }

	public bool RowDeleted { get; set; }

	public override string EventName => "sqlserver.query_rpc_delete_rows";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			UseLocalRowset = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			RowDeleted = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
