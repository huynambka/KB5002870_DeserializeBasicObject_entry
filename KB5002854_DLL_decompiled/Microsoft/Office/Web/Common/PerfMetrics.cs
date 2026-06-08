using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Threading;

namespace Microsoft.Office.Web.Common;

public static class PerfMetrics
{
	private enum State
	{
		NotStarted,
		Activated,
		Deactivated,
		Finished
	}

	private static State state = State.NotStarted;

	private static bool EmitPerfHostCodeMarkers = false;

	private static Dictionary<string, PerfCounterAverageTimer> activeTimingCounters = new Dictionary<string, PerfCounterAverageTimer>();

	private static object perfMetricsLock = new object();

	private static Random randomCorrelationId = new Random();

	public static bool IsStarted
	{
		get
		{
			if (state != State.NotStarted)
			{
				return state != State.Finished;
			}
			return false;
		}
	}

	public static bool IsActive => state == State.Activated;

	[DllImport("Microsoft.Office.Web.PerfHost.dll")]
	private static extern void PerfHost_Init(int AppID);

	[DllImport("Microsoft.Office.Web.PerfHost.dll")]
	private static extern void PerfHost_CodeMarkerStatus(int codeMarker);

	[DllImport("Microsoft.Office.Web.PerfHost.dll")]
	private static extern void PerfHost_CodeMarker(int codeMarker);

	[DllImport("Microsoft.Office.Web.PerfHost.dll")]
	private static extern void PerfHost_UnInit(int AppID);

	public static void Start()
	{
		if (state != State.NotStarted)
		{
			return;
		}
		state = State.Deactivated;
		Log.TraceTag(1986621037u, (LogCategory)393, Log.Level.Verbose, "PerfMetrics Started");
		if (Config.TryGetValue<bool>("EmitPerfHostCodeMarkers", out EmitPerfHostCodeMarkers) && EmitPerfHostCodeMarkers)
		{
			try
			{
				PerfHost_Init(20);
				Log.TraceTag(1986621038u, (LogCategory)393, Log.Level.Verbose, "PerfHost dll loaded");
			}
			catch (DllNotFoundException)
			{
				Log.TraceTag(1986621039u, (LogCategory)393, Log.Level.Verbose, "Failed to load PerfHost dll");
				EmitPerfHostCodeMarkers = false;
			}
		}
		else
		{
			Log.TraceTag(1986621040u, (LogCategory)393, Log.Level.Verbose, "By configuration choice: PerfHost dll was not loaded");
		}
		if (EmitPerfHostCodeMarkers)
		{
			PerfHost_CodeMarkerStatus(0);
		}
		bool value = false;
		if (Config.TryGetValue<bool>("CodeMarkersOnByDefault", out value) && value)
		{
			Activate();
		}
	}

	public static void Activate()
	{
		if (!IsStarted)
		{
			Start();
		}
		if (!IsActive)
		{
			Log.TraceTag(1986621042u, (LogCategory)393, Log.Level.Verbose, "PerfMetrics Activated");
			if (EmitPerfHostCodeMarkers)
			{
				PerfHost_CodeMarkerStatus(1);
			}
			state = State.Activated;
		}
	}

	public static long Mark(PerfMarker marker)
	{
		return Mark(marker, "ThreadId" + Thread.CurrentThread.ManagedThreadId.ToString(CultureInfo.InvariantCulture));
	}

	public static long Mark(PerfMarker marker, long minElapsedTimeToRecord)
	{
		return Mark(marker, "ThreadId" + Thread.CurrentThread.ManagedThreadId.ToString(CultureInfo.InvariantCulture), minElapsedTimeToRecord);
	}

	public static long Mark(PerfMarker marker, string correlationId)
	{
		return Mark(marker, correlationId, 0L);
	}

	public static long Mark(PerfMarker marker, string correlationId, long minElapsedTimeToRecord)
	{
		long result = -1L;
		string text = marker.ToString();
		string key = text + correlationId;
		if (text.EndsWith("start", StringComparison.OrdinalIgnoreCase))
		{
			lock (perfMetricsLock)
			{
				if (!activeTimingCounters.ContainsKey(key))
				{
					PerfCounterAverageTimer perfCounterAverageTimer = new PerfCounterAverageTimer();
					if (perfCounterAverageTimer.Start(text))
					{
						activeTimingCounters.Add(key, perfCounterAverageTimer);
					}
				}
				else
				{
					activeTimingCounters[key].Restart();
				}
			}
		}
		else if (text.EndsWith("End", StringComparison.OrdinalIgnoreCase))
		{
			lock (perfMetricsLock)
			{
				key = string.Concat(text.Remove(text.LastIndexOf("end", StringComparison.OrdinalIgnoreCase)) + "Start", correlationId);
				if (activeTimingCounters.ContainsKey(key))
				{
					result = activeTimingCounters[key].End(minElapsedTimeToRecord);
					activeTimingCounters.Remove(key);
				}
			}
		}
		else
		{
			Log.TraceTag(1630812471u, (LogCategory)393, Log.Level.Warning, "Code marker couldn't be transitioned to a average timer perf counter: {0}", text);
		}
		if (!IsStarted)
		{
			Start();
		}
		if (!IsActive)
		{
			return result;
		}
		Log.TraceTag(1986621045u, (LogCategory)393, Log.Level.Info, "Mark: {0}, time = {1}", marker.ToString(), DateTime.Now.ToString());
		if (EmitPerfHostCodeMarkers)
		{
			PerfHost_CodeMarker((int)marker);
		}
		return result;
	}

	public static string GetNewCorrelationId()
	{
		lock (randomCorrelationId)
		{
			return new Random(randomCorrelationId.Next()).Next().ToString(CultureInfo.InvariantCulture);
		}
	}

	public static void Deactivate()
	{
		if (!IsStarted)
		{
			Start();
		}
		if (IsActive)
		{
			Log.TraceTag(1986621047u, (LogCategory)393, Log.Level.Verbose, "PerfMetrics Deactivated");
			state = State.Deactivated;
			if (EmitPerfHostCodeMarkers)
			{
				PerfHost_CodeMarkerStatus(0);
			}
		}
	}

	public static void Stop()
	{
		Log.TraceTag(1986621049u, (LogCategory)393, Log.Level.Verbose, "PerfMetrics Stopped");
		state = State.Finished;
		if (EmitPerfHostCodeMarkers)
		{
			PerfHost_UnInit(20);
		}
	}
}
