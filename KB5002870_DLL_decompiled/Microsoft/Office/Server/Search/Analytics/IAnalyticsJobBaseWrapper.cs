using System;

namespace Microsoft.Office.Server.Search.Analytics;

internal interface IAnalyticsJobBaseWrapper
{
	DateTime ProvisionTime { get; }

	DateTime LastRunCompletedStartTime { get; }

	DateTime NextScheduledRun { get; set; }

	DateTime CurrentRunStartTime { get; }

	TimeSpan SchedulingInterval { get; set; }

	TimeSpan SchedulingStartTime { get; set; }
}
