using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrOnlineAvailabilityGroupFirstAttemptFailure : SqlDenaliExtendedEvent
{
	public uint RetryIntervalMs { get; set; }

	public uint MaxRetryCount { get; set; }

	public string IdOrName { get; set; }

	public override string EventName => "sqlserver.hadr_online_availability_group_first_attempt_failure";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			RetryIntervalMs = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			MaxRetryCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			IdOrName = value;
			break;
		}
	}
}
