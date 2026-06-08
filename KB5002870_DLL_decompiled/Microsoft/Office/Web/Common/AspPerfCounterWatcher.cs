using System;
using System.Diagnostics;

namespace Microsoft.Office.Web.Common;

internal class AspPerfCounterWatcher : IDisposable
{
	private bool _disposed;

	private readonly PerformanceCounter _requestsQueuedCounter;

	private readonly PerformanceCounter _requestsCurrentCounter;

	private readonly bool _perfCountersInitalized;

	public AspPerfCounterWatcher()
	{
		try
		{
			_requestsQueuedCounter = new PerformanceCounter("ASP.NET", "Requests Queued", "");
			_requestsQueuedCounter.NextValue();
			_requestsCurrentCounter = new PerformanceCounter("ASP.NET", "Requests Current", "");
			_requestsCurrentCounter.NextValue();
			_perfCountersInitalized = true;
		}
		catch (Exception ex)
		{
			Log.TraceTag(6111429u, (LogCategory)385, Log.Level.Warning, "Failed to initalize performance counters [e: {0}]", ex);
		}
	}

	public bool ShouldLogInfoString(out string logString)
	{
		logString = "Perf Counters Not Initialized";
		if (!_perfCountersInitalized)
		{
			return false;
		}
		float num = _requestsQueuedCounter.NextValue();
		float num2 = _requestsCurrentCounter.NextValue();
		logString = $"Requests Queued: [{num}] Requests Current: [{num2}]";
		if (!((double)num > 0.0))
		{
			return (double)num2 > 2.0;
		}
		return true;
	}

	protected virtual void Dispose(bool disposing)
	{
		if (_disposed)
		{
			return;
		}
		if (disposing)
		{
			if (_requestsQueuedCounter != null)
			{
				_requestsQueuedCounter.Dispose();
			}
			if (_requestsCurrentCounter != null)
			{
				_requestsCurrentCounter.Dispose();
			}
		}
		_disposed = true;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}
}
