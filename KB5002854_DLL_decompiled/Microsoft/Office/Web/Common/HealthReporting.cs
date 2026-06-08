using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

namespace Microsoft.Office.Web.Common;

public static class HealthReporting
{
	public static bool HealthyStateAttained => HostEnvironment.HealthReportingAdapter.HealthyStateAttained;

	public static void ReportHealthProperties(OfficeServiceType watchdogService, IEnumerable<HealthResult> resultsToReport)
	{
		HostEnvironment.HealthReportingAdapter.ReportHealthProperties(watchdogService, resultsToReport);
	}

	public static IEnumerable<AgentHealthStatus> GetFullHealthStatus()
	{
		return HostEnvironment.HealthReportingAdapter.GetFullHealthStatus();
	}

	public static Task<bool> RecordNote(string message)
	{
		return (HostEnvironment.HealthReportingAdapter as IHealthReportingAdapter2)?.RecordNoteAsync(message);
	}
}
