using System;
using System.Diagnostics;
using System.Threading;

namespace Microsoft.Office.Web.Common;

public static class AspNetHealthMonitor
{
	private static long _lastTickVolatileUse;

	private static long _tickLoggingThreshold;

	private static Lazy<AspPerfCounterWatcher> _lazyWatcher;

	private static readonly long _processStartTick;

	private static bool Enabled => Config.GetValue("AspNetHealthMonitorEnabled", defaultValue: true);

	static AspNetHealthMonitor()
	{
		_lastTickVolatileUse = 0L;
		_lazyWatcher = new Lazy<AspPerfCounterWatcher>(() => new AspPerfCounterWatcher());
		checked
		{
			_tickLoggingThreshold = unchecked((long)Config.GetValue("AspNetHealthMonitorThresholdSeconds", 3)) * 10000000L;
			_processStartTick = Process.GetCurrentProcess().StartTime.ToUniversalTime().Ticks;
		}
	}

	public static void MarkRequest(string logNote)
	{
		if (Enabled)
		{
			long ticks = DateTime.UtcNow.Ticks;
			long num = Volatile.Read(ref _lastTickVolatileUse);
			Volatile.Write(ref _lastTickVolatileUse, ticks);
			long num2 = checked(ticks - num);
			if (num != 0L && num2 >= _tickLoggingThreshold)
			{
				string logString;
				bool flag = _lazyWatcher.Value.ShouldLogInfoString(out logString);
				Log.TraceTag(6111430u, (LogCategory)385, (!flag) ? Log.Level.Verbose : Log.Level.Info, "Long elapsed time since the last request processed elasped ms: [{0}] {1} uptime seconds: [{2}] note: [{3}]", num2 / 10000, logString, checked(ticks - _processStartTick) / 10000000, logNote ?? string.Empty);
			}
		}
	}
}
