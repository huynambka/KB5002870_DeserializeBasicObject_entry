using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class TransactionLog : SqlDenaliExtendedEvent
{
	public uint DatabaseId { get; set; }

	public long TransactionId { get; set; }

	public uint LogRecordSize { get; set; }

	public SqlserverLogOp Operation { get; set; }

	public SqlserverLogContext Context { get; set; }

	public uint ReplicationCommand { get; set; }

	public DateTime TransactionStartTime { get; set; }

	public ulong AllocUnitId { get; set; }

	public string DatabaseName { get; set; }

	public override string EventName => "sqlserver.transaction_log";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			TransactionId = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			LogRecordSize = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			Operation = (SqlserverLogOp)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			Context = (SqlserverLogContext)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			ReplicationCommand = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			TransactionStartTime = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			AllocUnitId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			DatabaseName = value;
			break;
		}
	}
}
