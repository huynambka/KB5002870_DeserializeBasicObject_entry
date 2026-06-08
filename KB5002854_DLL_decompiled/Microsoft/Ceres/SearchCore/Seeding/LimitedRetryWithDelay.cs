using System;
using System.Threading;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;

namespace Microsoft.Ceres.SearchCore.Seeding;

internal sealed class LimitedRetryWithDelay : IRetryStrategy
{
	private readonly TimeSpan delay;

	private readonly int limit;

	public LimitedRetryWithDelay(int limit, TimeSpan delay)
	{
		this.limit = limit;
		this.delay = delay;
	}

	public T WhileNull<T>(Func<T> func, LogContext log, string failureMessage) where T : class
	{
		return WhileDefault(func, log, failureMessage);
	}

	public bool WhileFalse(Func<bool> func, LogContext log, string failureMessage)
	{
		return WhileDefault(func, log, failureMessage);
	}

	private T WhileDefault<T>(Func<T> func, LogContext log, string failureMessage)
	{
		T val = func();
		int num = 1;
		while (object.Equals(val, default(T)) && num <= limit)
		{
			ULS.SendTraceTag(2401481u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, log.Format("{0} ({1}/{2}). Retrying in {3}.", new object[4]
			{
				failureMessage,
				num,
				limit + 1,
				delay
			}));
			Thread.Sleep(delay);
			val = func();
			num++;
		}
		if (object.Equals(val, default(T)))
		{
			ULS.SendTraceTag(2401482u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.Format("{0} ({1}/{1}). Giving up.", new object[2]
			{
				failureMessage,
				limit + 1
			}));
		}
		return val;
	}
}
