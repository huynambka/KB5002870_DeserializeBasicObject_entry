using System.Collections.Generic;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public interface IHealthReportingAdapter3 : IHealthReportingAdapter2, IHealthReportingAdapter
{
	void ReportHealthProperties(OfficeServiceType watchdogService, IEnumerable<HealthResult> resultsToReport, ServiceInstance serviceInstance);
}
