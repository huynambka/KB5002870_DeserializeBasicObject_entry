using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Utilities;

internal class MonitoredScopeWrapper
{
	public const uint DefaultMaxExecutionTime = 1000u;

	private readonly string scopeName;

	private readonly uint maxExecutionTime;

	private readonly int maxQueries;

	private readonly int maxRequests;

	public string ScopeName => scopeName;

	public MonitoredScopeWrapper(string scopeName)
		: this(scopeName, -1)
	{
	}

	public MonitoredScopeWrapper(string scopeName, int maxQueries)
		: this(scopeName, 1000u, maxQueries, -1)
	{
	}

	public MonitoredScopeWrapper(string scopeName, uint maxExecutionTime, int maxQueries, int maxRequests)
	{
		this.scopeName = scopeName;
		this.maxExecutionTime = maxExecutionTime;
		this.maxQueries = maxQueries;
		this.maxRequests = maxRequests;
	}

	public SPMonitoredScope CreateScope()
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected O, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected O, but got Unknown
		ISPScopedPerformanceMonitor[] array = null;
		checked
		{
			int num = ((maxQueries >= 0) ? 1 : 0) + ((maxRequests >= 0) ? 1 : 0);
			if (num > 0)
			{
				array = (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[num];
				if (maxQueries >= 0)
				{
					num--;
					array[num] = (ISPScopedPerformanceMonitor)new SPSqlQueryCounter(maxQueries);
				}
				if (maxRequests >= 0)
				{
					num--;
					array[num] = (ISPScopedPerformanceMonitor)new SPRequestUsageCounter(maxRequests);
				}
			}
			return new SPMonitoredScope(scopeName, maxExecutionTime, array);
		}
	}

	public static void RunWithMonitoredScope(string scopeName, int maxQueries, Action code)
	{
		MonitoredScopeWrapper monitoredScopeWrapper = new MonitoredScopeWrapper(scopeName, maxQueries);
		monitoredScopeWrapper.RunWithMonitoredScope(code);
	}

	public static void RunWithMonitoredScope(MonitoredScopeWrapper monitoredScopeWrapper, Action code)
	{
		if (monitoredScopeWrapper == null)
		{
			throw new ArgumentNullException("monitoredScopeWrapper");
		}
		monitoredScopeWrapper.RunWithMonitoredScope(code);
	}

	public void RunWithMonitoredScope(Action code)
	{
		if (code == null)
		{
			throw new ArgumentNullException("code");
		}
		SPMonitoredScope val = CreateScope();
		try
		{
			code();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
