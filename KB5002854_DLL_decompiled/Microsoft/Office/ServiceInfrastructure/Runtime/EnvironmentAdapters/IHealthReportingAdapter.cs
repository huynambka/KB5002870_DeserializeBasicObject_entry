using System.Collections.Generic;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public interface IHealthReportingAdapter
{
	bool HealthyStateAttained { get; }

	void ReportHealthProperties(OfficeServiceType watchdogService, IEnumerable<HealthResult> resultsToReport);

	void ReportWatchdogDisabledState(OfficeServiceType watchdogService);

	IEnumerable<AgentHealthStatus> GetFullHealthStatus();
}
