using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class EventLogHealthCheckAdapter : HealthCheckAdapterBase
{
	public override IEnumerable<BasicWatchdogHealthReport> GetAllWatchdogReports()
	{
		int value = Config.GetValue("WatchdogHealthTimeSpanInSeconds", 900);
		IEnumerable<AgentHealthStatus> fullHealthStatus = ((AEventHealthReportingAdapter)Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters.HostEnvironment.HealthReportingAdapter).GetFullHealthStatus(new TimeSpan(0, 0, value));
		if (fullHealthStatus == null)
		{
			return null;
		}
		List<BasicWatchdogHealthReport> list = new List<BasicWatchdogHealthReport>();
		foreach (AgentHealthStatus item in fullHealthStatus)
		{
			list.AddRange(item.AllReports.Select((AgentWatchdogReport watchdogHealthResult) => new BasicWatchdogHealthReport(watchdogHealthResult)));
		}
		return list;
	}
}
