using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class RollbackTranStarting : SqlDenaliExtendedEvent
{
	public bool NewTransactionStarted { get; set; }

	public string Statement { get; set; }

	public override string EventName => "sqlserver.rollback_tran_starting";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			NewTransactionStarted = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			Statement = value;
			break;
		}
	}
}
