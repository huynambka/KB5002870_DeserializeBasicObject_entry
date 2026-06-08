using System;
using System.Threading;

namespace Microsoft.Office.Web.Common.Retry;

public sealed class PermanentFailureConditions : IPermanentFailureConditions, IPermanentFailureConditions<IReadOnlyFailureHistory>
{
	public static readonly PermanentFailureConditions Never = new PermanentFailureConditions(0, Timeout.InfiniteTimeSpan);

	private const int InfiniteAttempts = 0;

	private readonly int _maxRetryAttempts;

	private readonly TimeSpan? _maxRetryDuration;

	public PermanentFailureConditions(int maxRetryAttempts, TimeSpan maxRetryDuration)
	{
		if (maxRetryDuration.Ticks < 0 && maxRetryDuration != Timeout.InfiniteTimeSpan)
		{
			throw new ArgumentOutOfRangeException("maxRetryDuration");
		}
		_maxRetryAttempts = maxRetryAttempts;
		_maxRetryDuration = (IsEffectiveDuration(maxRetryDuration) ? new TimeSpan?(maxRetryDuration) : ((TimeSpan?)null));
	}

	public static IPermanentFailureConditions CreateCountBased(int maxRetryAttempts)
	{
		return new PermanentFailureConditions(maxRetryAttempts, Timeout.InfiniteTimeSpan);
	}

	public static IPermanentFailureConditions CreateTimeBased(TimeSpan maxRetryDuration)
	{
		return new PermanentFailureConditions(0, maxRetryDuration);
	}

	public bool IsFailurePermanent(IReadOnlyFailureHistory failureHistory)
	{
		if (failureHistory == null)
		{
			throw new ArgumentNullException("failureHistory");
		}
		if (failureHistory.LastSuccessTimeStamp == null)
		{
			throw new ArgumentNullException("LastSuccessTimeStamp");
		}
		bool flag = false;
		if (_maxRetryAttempts != 0)
		{
			flag |= failureHistory.ConsecutiveFailuresCount >= _maxRetryAttempts;
		}
		if (_maxRetryDuration.HasValue)
		{
			flag |= failureHistory.LastSuccessTimeStamp.HasExpiredMs(checked((int)_maxRetryDuration.Value.TotalMilliseconds));
		}
		return flag;
	}

	private static bool IsEffectiveDuration(TimeSpan duration)
	{
		if (duration != Timeout.InfiniteTimeSpan)
		{
			return duration != TimeSpan.Zero;
		}
		return false;
	}
}
