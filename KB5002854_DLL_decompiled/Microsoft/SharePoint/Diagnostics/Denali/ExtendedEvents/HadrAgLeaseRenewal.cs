using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrAgLeaseRenewal : SqlDenaliExtendedEvent
{
	public ulong NewTimeout { get; set; }

	public string IdOrName { get; set; }

	public override string EventName => "sqlserver.hadr_ag_lease_renewal";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			NewTimeout = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			IdOrName = value;
			break;
		}
	}
}
