using System;
using System.Threading;

namespace Microsoft.Office.Web.Common;

public class WrappedTimer : ITimer, IDisposable
{
	private readonly Timer _timer;

	public WrappedTimer(Timer timer)
	{
		_timer = timer;
	}

	public void Change(int newDueTime, int newPeriod)
	{
		_timer.Change(newDueTime, newPeriod);
	}

	public void Dispose()
	{
		_timer.Dispose();
		GC.SuppressFinalize(this);
	}

	public static WrappedTimer Create(TimerCallback action, int delay)
	{
		return new WrappedTimer(new Timer(action, null, delay, -1));
	}
}
