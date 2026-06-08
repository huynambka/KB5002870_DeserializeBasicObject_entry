using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Microsoft.Office.Web.Common;

public class PerfCounterAverageTimer
{
	private Stopwatch _stopwatch;

	private PerfCounterId _perfCounter;

	private PerfCounterId _perfCounterBase;

	public PerfCounterAverageTimer()
	{
	}

	public PerfCounterAverageTimer(PerfCounterId perfCounterId, PerfCounterId perfCounterBaseId)
	{
		_perfCounter = perfCounterId;
		_perfCounterBase = perfCounterBaseId;
	}

	public static PerfCounterAverageTimer CreateAndStart(PerfCounterId perfCounterId, PerfCounterId perfCounterBaseId)
	{
		PerfCounterAverageTimer perfCounterAverageTimer = new PerfCounterAverageTimer();
		perfCounterAverageTimer.Start(perfCounterId, perfCounterBaseId);
		return perfCounterAverageTimer;
	}

	public void Start()
	{
		if (_perfCounter == null)
		{
			throw new InvalidOperationException("The perf counter was not specified in the constructor");
		}
		if (_perfCounterBase == null)
		{
			throw new InvalidOperationException("The base perf counter was not specified in the constructor");
		}
		_stopwatch = new Stopwatch();
		_stopwatch.Start();
		Log.TraceTag(5886855u, (LogCategory)393, Log.Level.Verbose, "PerfCounterAverageTimer started: {0}", ((object)_perfCounter).ToString());
	}

	public bool Start(string startMarker)
	{
		if (string.IsNullOrEmpty(startMarker))
		{
			Log.TraceTag(5886856u, (LogCategory)393, Log.Level.Verbose, "PerfCounterAverageTimer.Start was called with a null or empty startMarker");
			return false;
		}
		if (startMarker.EndsWith("start", StringComparison.OrdinalIgnoreCase))
		{
			string text = startMarker.Remove(startMarker.LastIndexOf("start", StringComparison.OrdinalIgnoreCase));
			text += "Time";
			if (text.StartsWith("perf", StringComparison.OrdinalIgnoreCase))
			{
				text = text.Substring(4);
			}
			try
			{
				_perfCounter = PerfCounterId.GetPerfCounterByName(text);
			}
			catch (KeyNotFoundException)
			{
				Log.TraceTag(5886857u, (LogCategory)393, Log.Level.Verbose, "PerfCounterAverageTimer encountered a start marker that doesn't match a perf counter: {0}", text);
				return false;
			}
			try
			{
				_perfCounterBase = PerfCounterId.GetPerfCounterByName(text + "Base");
			}
			catch (KeyNotFoundException)
			{
				Log.TraceTag(5886858u, (LogCategory)393, Log.Level.Verbose, "PerfCounterAverageTimer encountered a marker that doesn't match an average timer perf counter: {0}", text);
				return false;
			}
			_stopwatch = new Stopwatch();
			_stopwatch.Reset();
			_stopwatch.Start();
			Log.TraceTag(5886859u, (LogCategory)393, Log.Level.Verbose, "PerfCounterAverageTimer started: {0}", text);
			return true;
		}
		Log.TraceTag(5886860u, (LogCategory)393, Log.Level.Verbose, "PerfCounterAverageTimer encountered a marker that doesn't end with 'Start': {0}", startMarker);
		return false;
	}

	public bool Start(PerfCounterId perfCounterId)
	{
		try
		{
			_perfCounterBase = PerfCounterId.GetPerfCounterByName(((object)perfCounterId).ToString() + "Base");
			_perfCounter = perfCounterId;
		}
		catch (KeyNotFoundException)
		{
			Log.TraceTag(5886861u, (LogCategory)393, Log.Level.Verbose, "PerfCounterAverageTimer encountered a counter that doesn't match an average timer perf counter: {0}", ((object)perfCounterId).ToString());
			return false;
		}
		_stopwatch = new Stopwatch();
		_stopwatch.Start();
		Log.TraceTag(5886862u, (LogCategory)393, Log.Level.Verbose, "PerfCounterAverageTimer started: {0}", ((object)perfCounterId).ToString());
		return true;
	}

	public void Start(PerfCounterId perfCounterId, PerfCounterId perfCounterBaseId)
	{
		_perfCounterBase = perfCounterBaseId;
		_perfCounter = perfCounterId;
		Start();
	}

	public void Restart()
	{
		Log.TraceTag(5886863u, (LogCategory)393, Log.Level.Verbose, "Restarting PerfCounterAverageTimer: {0}", ((object)_perfCounter).ToString());
		_stopwatch = new Stopwatch();
		_stopwatch.Start();
	}

	public long End()
	{
		return End(0L, 0L);
	}

	public long End(long minElapsedTimeToRecord)
	{
		return End(minElapsedTimeToRecord, 0L);
	}

	public long End(long minElapsedTimeToRecord, long offsetTimeInTicks)
	{
		long num = 0L;
		if (_stopwatch != null)
		{
			if (minElapsedTimeToRecord < 0)
			{
				Log.TraceTag(5886864u, (LogCategory)393, Log.Level.Warning, "minElapsedTimeToRecord cannot be a negative value ({0}) for {1}.", minElapsedTimeToRecord, ((object)_perfCounter).ToString());
			}
			else
			{
				long num2 = checked(_stopwatch.ElapsedTicks + offsetTimeInTicks);
				num = _stopwatch.ElapsedMilliseconds;
				if (Log.ShouldTrace((LogCategory)393, Log.Level.Verbose))
				{
					Log.TraceTag(5886865u, (LogCategory)393, Log.Level.Verbose, "PerfCounterAverageTimer stopped: {0}, elapsed time = {1} milliseconds.", ((object)_perfCounter).ToString(), num);
				}
				if (num2 >= minElapsedTimeToRecord)
				{
					PerfCounter.Add(_perfCounter, num2);
					PerfCounter.Increment(_perfCounterBase);
				}
			}
			_stopwatch = null;
		}
		else
		{
			Log.TraceTag(5886866u, (LogCategory)393, Log.Level.Warning, "PerfCounterAverageTimer {0} End was invoked while it was not started.", (_perfCounter != null) ? ((object)_perfCounter).ToString() : "null");
		}
		return num;
	}
}
