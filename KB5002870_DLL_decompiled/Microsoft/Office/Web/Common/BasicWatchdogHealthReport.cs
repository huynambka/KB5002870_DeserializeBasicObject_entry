using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.Office.Web.Common;

public class BasicWatchdogHealthReport
{
	public DateTime ReportTime { get; private set; }

	public string ServiceName { get; private set; }

	public string WatchdogName { get; private set; }

	public string HealthTestName { get; private set; }

	public HealthStatus HealthResult { get; private set; }

	public BasicWatchdogHealthReport()
	{
	}

	public BasicWatchdogHealthReport(DateTime reportTime, string service, string watchdog, string watchdogTest, HealthStatus healthReportLevel)
	{
		ReportTime = reportTime;
		ServiceName = service;
		WatchdogName = watchdog;
		HealthTestName = watchdogTest;
		HealthResult = healthReportLevel;
	}

	public BasicWatchdogHealthReport(DateTime reportTime, string service, string watchdog, string watchdogTest, bool triggerRollbackSetting, bool passed)
	{
		ReportTime = reportTime;
		ServiceName = service;
		WatchdogName = watchdog;
		HealthTestName = watchdogTest;
		HealthResult = GetHealthStatus(triggerRollbackSetting, passed);
	}

	public BasicWatchdogHealthReport(AgentWatchdogReport agentWatchdogReport)
	{
		ReportTime = agentWatchdogReport.LastUpdate;
		ServiceName = agentWatchdogReport.AgentType.Name;
		WatchdogName = string.Empty;
		HealthTestName = agentWatchdogReport.CategoryId.ToString();
		HealthResult = agentWatchdogReport.Health;
	}

	public void UpdateLatestStatus(DateTime reportTime, bool triggerRollbackSetting, bool passed)
	{
		ReportTime = reportTime;
		HealthResult = GetHealthStatus(triggerRollbackSetting, passed);
	}

	public void UpdateLatestStatus(BasicWatchdogHealthReport latestReport)
	{
		ReportTime = latestReport.ReportTime;
		HealthResult = latestReport.HealthResult;
	}

	public string Print()
	{
		return DataMiningLoggingUtils.FormatValues("BasicWatchdogHealthReport", new Dictionary<string, object>
		{
			{
				"ReportTime",
				ReportTime.ToString(CultureInfo.InvariantCulture)
			},
			{ "ServiceName", ServiceName },
			{ "WatchdogName", WatchdogName },
			{ "HealthTestName", HealthTestName },
			{
				"HealthResult",
				HealthResult.ToString()
			}
		});
	}

	private static HealthStatus GetHealthStatus(bool triggerRollbackSetting, bool passed)
	{
		if (!passed)
		{
			if (!triggerRollbackSetting)
			{
				return HealthStatus.Warning;
			}
			return HealthStatus.Error;
		}
		return HealthStatus.Okay;
	}
}
