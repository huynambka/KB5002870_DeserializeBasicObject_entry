using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class DatabaseTransactionBegin : SqlDenaliExtendedEvent
{
	public ulong Count { get; set; }

	public override string EventName => "sqlserver.database_transaction_begin";

	public override void SetData(int id, string value)
	{
		if (id == 0)
		{
			Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
		}
	}
}
