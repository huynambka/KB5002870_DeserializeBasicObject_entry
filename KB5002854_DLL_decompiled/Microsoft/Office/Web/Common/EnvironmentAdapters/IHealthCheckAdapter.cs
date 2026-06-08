using System;
using System.Collections.Generic;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public interface IHealthCheckAdapter
{
	bool IsWacRunning();

	bool IsWacRunning(out DateTime wacServicesStartTime);

	IEnumerable<BasicWatchdogHealthReport> GetAllWatchdogReports();

	bool IsWatchdogReportHealthy(OfficeServiceType serviceType);

	string GetMachineStatus();
}
