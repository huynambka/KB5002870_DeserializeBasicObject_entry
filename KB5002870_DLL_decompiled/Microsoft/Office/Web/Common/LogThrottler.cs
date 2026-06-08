using System;
using System.Collections.Generic;

namespace Microsoft.Office.Web.Common;

public class LogThrottler
{
	private class LogItemInfo
	{
		internal string Id;

		internal DateTime LastTimeChange;

		internal string LastValue;
	}

	private readonly Dictionary<string, LogItemInfo> _logItems = new Dictionary<string, LogItemInfo>();

	private readonly Func<TimeSpan> _timeToLogWithSameValue;

	public LogThrottler(Func<TimeSpan> timeToWaitBeforeLoggingWithTheSameValue)
	{
		_timeToLogWithSameValue = timeToWaitBeforeLoggingWithTheSameValue;
	}

	public void LogItem(string logItemId, string logItemValue, DateTime utcNow, Action logDelegate)
	{
		if (ShouldLog(logItemId, logItemValue, utcNow))
		{
			_logItems[logItemId] = new LogItemInfo
			{
				Id = logItemId,
				LastTimeChange = utcNow,
				LastValue = logItemValue
			};
			logDelegate();
		}
	}

	private bool ShouldLog(string logItemId, string logItemValue, DateTime utcNow)
	{
		if (_logItems.TryGetValue(logItemId, out var value))
		{
			if (!(value.LastValue != logItemValue))
			{
				return value.LastTimeChange + _timeToLogWithSameValue() < utcNow;
			}
			return true;
		}
		return true;
	}
}
