using System;
using System.Threading;

namespace Microsoft.Office.Web.Common.Util;

public class MinimumIntervalTimer
{
	private readonly long TicksBetweenRefreshes;

	private long _lastRefreshTimeInTicks;

	private int _lockState;

	private const int NOT_LOCKED = 0;

	private const int LOCKED = 1;

	public MinimumIntervalTimer(int refreshTimeInMilliseconds)
	{
		checked
		{
			TicksBetweenRefreshes = unchecked((long)refreshTimeInMilliseconds) * 10000L;
		}
	}

	public bool CheckAndRefresh()
	{
		if (Interlocked.CompareExchange(ref _lockState, 1, 0) == 1)
		{
			return false;
		}
		bool result = false;
		try
		{
			long ticks = DateTime.Now.Ticks;
			if (checked(ticks - _lastRefreshTimeInTicks) > TicksBetweenRefreshes)
			{
				_lastRefreshTimeInTicks = ticks;
				result = true;
			}
		}
		finally
		{
			_lockState = 0;
		}
		return result;
	}
}
