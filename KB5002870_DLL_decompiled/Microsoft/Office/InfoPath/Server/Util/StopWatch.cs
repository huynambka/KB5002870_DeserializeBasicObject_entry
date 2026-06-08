using System;

namespace Microsoft.Office.InfoPath.Server.Util;

[Serializable]
internal sealed class StopWatch
{
	private long _lastStartTime;

	private long _ticks;

	private int _running;

	private long TicksSinceLastStart
	{
		get
		{
			if (_running > 0)
			{
				return DateTime.UtcNow.Ticks - _lastStartTime;
			}
			return 0L;
		}
	}

	internal long CurrentTicks => _ticks + TicksSinceLastStart;

	internal long ElapsedMilliseconds => CurrentTicks / 10000;

	internal StopWatch()
	{
		Reset();
	}

	internal void Reset()
	{
		_ticks = 0L;
		_running = 0;
	}

	internal void Resume()
	{
		if (_running == 0)
		{
			_lastStartTime = DateTime.UtcNow.Ticks;
		}
		_running++;
	}

	internal void Pause()
	{
		if (_running != 0)
		{
			long ticksSinceLastStart = TicksSinceLastStart;
			_running--;
			if (_running == 0)
			{
				_ticks += ticksSinceLastStart;
			}
		}
	}
}
