using System;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Analytics;

internal sealed class AnalyticsTimer : IDisposable
{
	private string _timerName;

	private TimerCallback _callback;

	private Timer _timer;

	internal AnalyticsTimer(string timerName, TimerCallback callback)
	{
		if (callback == null)
		{
			throw new ArgumentNullException("callback");
		}
		_timerName = timerName;
		_callback = callback;
		ULS.SendTraceTag(930458u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "AnalyticsTimer: Analytics Timer {0} created successfully.", _timerName);
	}

	~AnalyticsTimer()
	{
		Dispose(disposing: false);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool disposing)
	{
		if (disposing && _timer != null)
		{
			_timer.Dispose();
			_timer = null;
		}
	}

	internal void SetTimer(int msFromStart, int msBetweenCalls)
	{
		DateTime utcNow = DateTime.UtcNow;
		DateTime date = utcNow.Date;
		int num = (int)(utcNow - date).TotalMilliseconds - msFromStart;
		int num2 = num % msBetweenCalls;
		num2 = msBetweenCalls - num2;
		if (_timer != null)
		{
			_timer.Change(num2, msBetweenCalls);
		}
		else
		{
			_timer = new Timer(_callback, this, num2, msBetweenCalls);
		}
		ULS.SendTraceTag(930459u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "AnalyticsTimer: Analytics Timer {0} started successfully. It will run in {1} seconds", _timerName, num2 / 1000);
	}

	internal void StopTimer()
	{
		_timer.Change(-1, -1);
		ULS.SendTraceTag(930460u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "AnalyticsTimer: Analytics Timer {0} stopped successfully.", _timerName);
	}
}
