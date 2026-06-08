using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.ServiceProcess;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class HealthCheckAdapterBase : IHealthCheckAdapter
{
	private const int WatchdogReportsReloadTimeInMinutes = 3;

	private IEnumerable<BasicWatchdogHealthReport> _cachedWatchdogReports;

	private DateTime _watchdogReportsLastLoadTime = DateTime.MinValue;

	private readonly object _lockObject = new object();

	public virtual bool IsWacRunning()
	{
		ServiceControllerStatus status;
		try
		{
			using ServiceController serviceController = new ServiceController("wacsm");
			status = serviceController.Status;
		}
		catch (InvalidOperationException)
		{
			Log.TraceTag(9049561u, (LogCategory)689, Log.Level.Warning, "WACSM does not exist");
			return false;
		}
		switch (status)
		{
		case ServiceControllerStatus.Running:
			Log.TraceTag(9049562u, (LogCategory)689, Log.Level.Verbose, "WACSM is running");
			return true;
		case ServiceControllerStatus.Stopped:
			Log.TraceTag(4768919u, (LogCategory)689, Log.Level.Warning, "WACSM status is stopped");
			return false;
		default:
			Log.TraceTag(9049563u, (LogCategory)689, Log.Level.Info, "WACSM status is not running, wacsm status: {0}", status);
			return false;
		}
	}

	public virtual bool IsWacRunning(out DateTime wacServicesStartTimeUtc)
	{
		if (IsWacRunning() && GetSentinelLastWriteTime(OfficeServiceType.ServiceManager, out wacServicesStartTimeUtc))
		{
			return true;
		}
		wacServicesStartTimeUtc = DateTime.MaxValue.ToUniversalTime();
		return false;
	}

	public virtual IEnumerable<BasicWatchdogHealthReport> GetAllWatchdogReports()
	{
		throw new NotImplementedException();
	}

	public bool IsWatchdogReportHealthy(OfficeServiceType serviceType)
	{
		LoadWatchdogReportsIfNeeded();
		if (_cachedWatchdogReports == null)
		{
			return true;
		}
		return !_cachedWatchdogReports.Any((BasicWatchdogHealthReport report) => report.ServiceName.Equals(serviceType.Name, StringComparison.OrdinalIgnoreCase) && report.HealthResult == HealthStatus.Error);
	}

	private void LoadWatchdogReportsIfNeeded()
	{
		if (_watchdogReportsLastLoadTime.AddMinutes(3.0) >= DateTime.UtcNow)
		{
			return;
		}
		lock (_lockObject)
		{
			if (!(_watchdogReportsLastLoadTime.AddMinutes(3.0) >= DateTime.UtcNow))
			{
				_cachedWatchdogReports = GetAllWatchdogReports();
				_watchdogReportsLastLoadTime = DateTime.UtcNow;
				Log.TraceTag(20026888u, (LogCategory)392, Log.Level.Info, $"Watchdog reports refreshed at {_watchdogReportsLastLoadTime}");
			}
		}
	}

	protected static bool GetSentinelLastWriteTime(OfficeServiceType ownerAgent, out DateTime sentinelLastWriteTimeUtc)
	{
		FileInfo sentinelStats = SentinelManager.GetSentinelStats(ownerAgent);
		if (sentinelStats.Exists)
		{
			sentinelLastWriteTimeUtc = sentinelStats.LastWriteTimeUtc;
			return true;
		}
		sentinelLastWriteTimeUtc = DateTime.MaxValue.ToUniversalTime();
		return false;
	}

	public virtual string GetMachineStatus()
	{
		throw new NotImplementedException();
	}
}
