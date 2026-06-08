using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Office.ServiceInfrastructure.Runtime;
using Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

namespace Microsoft.Office.Web.Common;

public class EventHealthReportingAdapter : AEventHealthReportingAdapter
{
	private bool _everAllHealthy;

	public override bool HealthyStateAttained
	{
		get
		{
			if (!_everAllHealthy)
			{
				FileInfo sentinelStats = SentinelManager.GetSentinelStats(OfficeServiceType.ServiceManager, "LoadBalancerReady");
				FileInfo sentinelStats2 = SentinelManager.GetSentinelStats(OfficeServiceType.ServiceManager);
				_everAllHealthy = sentinelStats.Exists && sentinelStats2.Exists && sentinelStats.LastWriteTimeUtc >= sentinelStats2.LastWriteTimeUtc;
			}
			return _everAllHealthy;
		}
	}

	public override DateTime GetSystemStartupTime()
	{
		FileInfo sentinelStats = SentinelManager.GetSentinelStats(OfficeServiceType.ServiceManager);
		if (sentinelStats.Exists)
		{
			return sentinelStats.LastWriteTimeUtc;
		}
		Log.TraceTag(17385041u, (LogCategory)392, Log.Level.Error, "Unable to locate agent controller sentinel, is it even running?");
		return DateTime.MinValue;
	}

	public static IEnumerable<AgentHealthStatus> GetServiceHealthStatus(string machineName)
	{
		EventHealthReportingAdapter eventHealthReportingAdapter = HostEnvironment.HealthReportingAdapter as EventHealthReportingAdapter;
		if (eventHealthReportingAdapter == null)
		{
			eventHealthReportingAdapter = new EventHealthReportingAdapter();
		}
		if (string.Compare(".", machineName, StringComparison.OrdinalIgnoreCase) == 0)
		{
			return eventHealthReportingAdapter.GetFullHealthStatus();
		}
		return eventHealthReportingAdapter.GetFullHealthStatus(machineName, DateTime.UtcNow - RuntimeSettings.Instance.WatchdogHealthTimeSpan.CurrentValue);
	}

	public static IEnumerable<AgentHealthStatus> GetServiceHealthStatus(string machineName, TimeSpan timeSpanBeforeNow)
	{
		EventHealthReportingAdapter eventHealthReportingAdapter = HostEnvironment.HealthReportingAdapter as EventHealthReportingAdapter;
		if (eventHealthReportingAdapter == null)
		{
			eventHealthReportingAdapter = new EventHealthReportingAdapter();
		}
		return eventHealthReportingAdapter.GetFullHealthStatus(machineName, DateTime.UtcNow.Subtract(timeSpanBeforeNow));
	}
}
