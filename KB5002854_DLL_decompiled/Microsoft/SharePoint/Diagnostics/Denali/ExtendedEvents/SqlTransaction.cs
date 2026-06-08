using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class SqlTransaction : SqlDenaliExtendedEvent
{
	public ulong Duration { get; set; }

	public SqlserverTranState TransactionState { get; set; }

	public SqlserverTranType TransactionType { get; set; }

	public long TransactionId { get; set; }

	public string ObjectName { get; set; }

	public string SavepointName { get; set; }

	public override string EventName => "sqlserver.sql_transaction";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			TransactionState = (SqlserverTranState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			TransactionType = (SqlserverTranType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			TransactionId = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			ObjectName = value;
			break;
		case 5:
			SavepointName = value;
			break;
		}
	}
}
