using System.Collections.Generic;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public class NoOpHealthReportingAdapter : HealthReportingAdapterBase
{
	public override void ReportHealthProperties(OfficeServiceType watchdogService, IEnumerable<HealthResult> resultsToReport)
	{
	}

	public override void ReportWatchdogDisabledState(OfficeServiceType watchdogService)
	{
	}

	public override IEnumerable<AgentHealthStatus> GetFullHealthStatus()
	{
		return new AgentHealthStatus[0];
	}
}
