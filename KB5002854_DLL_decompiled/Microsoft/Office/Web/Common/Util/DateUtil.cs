using System;
using System.Diagnostics;

namespace Microsoft.Office.Web.Common.Util;

public static class DateUtil
{
	private static readonly DateTime JSDateEpoch = new DateTime(1970, 1, 1);

	private static readonly long StopwatchTicksPerMilliSeconds = Stopwatch.Frequency / 1000;

	public static long ToJavaScriptUTCTime(DateTime dt)
	{
		TimeSpan timeSpan = new TimeSpan(checked(dt.ToUniversalTime().Ticks - JSDateEpoch.Ticks));
		return Math.Max(0L, Convert.ToInt64(Math.Floor(timeSpan.TotalMilliseconds)));
	}

	public static long StopwatchTicksToMilliSeconds(long stopwatchTicks)
	{
		return stopwatchTicks / StopwatchTicksPerMilliSeconds;
	}

	public static DateTime FromJavaScriptUTCTime(long milliseconds)
	{
		try
		{
			return JSDateEpoch.AddMilliseconds(milliseconds);
		}
		catch (ArgumentOutOfRangeException)
		{
			return JSDateEpoch;
		}
	}
}
