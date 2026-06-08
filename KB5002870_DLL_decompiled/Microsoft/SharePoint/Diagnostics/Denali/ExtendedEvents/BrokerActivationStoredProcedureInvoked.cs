using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class BrokerActivationStoredProcedureInvoked : SqlDenaliExtendedEvent
{
	public ulong Count { get; set; }

	public uint DatabaseId { get; set; }

	public override string EventName => "sqlserver.broker_activation_stored_procedure_invoked";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
