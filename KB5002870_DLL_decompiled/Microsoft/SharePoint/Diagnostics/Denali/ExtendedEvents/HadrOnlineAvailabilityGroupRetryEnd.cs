using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrOnlineAvailabilityGroupRetryEnd : SqlDenaliExtendedEvent
{
	public uint RetryIntervalMs { get; set; }

	public uint RetryCount { get; set; }

	public string IdOrName { get; set; }

	public override string EventName => "sqlserver.hadr_online_availability_group_retry_end";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			RetryIntervalMs = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			RetryCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			IdOrName = value;
			break;
		}
	}
}
