using System;

namespace Microsoft.Office.Web.Common;

public class PerfCounterAverageTimedScope : IDisposable
{
	private PerfCounterAverageTimer _timer;

	private bool _isDisposed;

	public PerfCounterAverageTimedScope(PerfCounterId averageCounter, PerfCounterId baseCounter)
	{
		StartTimer(averageCounter, baseCounter);
	}

	~PerfCounterAverageTimedScope()
	{
		Dispose(disposing: false);
	}

	protected virtual void StartTimer(PerfCounterId averageTimer, PerfCounterId baseTimer)
	{
		_timer = PerfCounterAverageTimer.CreateAndStart(averageTimer, baseTimer);
	}

	protected virtual void EndTimer()
	{
		_timer.End();
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposing && !_isDisposed)
		{
			_isDisposed = true;
			EndTimer();
		}
	}
}
