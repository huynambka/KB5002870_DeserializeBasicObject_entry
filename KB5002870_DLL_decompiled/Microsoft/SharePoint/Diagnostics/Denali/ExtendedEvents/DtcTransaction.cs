using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class DtcTransaction : SqlDenaliExtendedEvent
{
	public SqlserverTransactionIsolationLevel IsolationLevel { get; set; }

	public SqlserverDtcTransactionActivity TransactionState { get; set; }

	public long TransactionId { get; set; }

	public Guid UnitOfWorkId { get; set; }

	public override string EventName => "sqlserver.dtc_transaction";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			IsolationLevel = (SqlserverTransactionIsolationLevel)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			TransactionState = (SqlserverDtcTransactionActivity)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			TransactionId = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			UnitOfWorkId = Guid.Parse(value);
			break;
		}
	}
}
