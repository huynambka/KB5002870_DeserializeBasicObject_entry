using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class QueryRpcWakeUp : SqlDenaliExtendedEvent
{
	public bool InCloneLoop { get; set; }

	public bool UseLocalRowset { get; set; }

	public override string EventName => "sqlserver.query_rpc_wake_up";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			InCloneLoop = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			UseLocalRowset = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
