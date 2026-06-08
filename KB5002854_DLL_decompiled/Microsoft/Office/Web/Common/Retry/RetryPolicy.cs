using System;

namespace Microsoft.Office.Web.Common.Retry;

public class RetryPolicy : IRetryPolicy, IRetryPolicy<IReadOnlyFailureHistory>
{
	public static readonly RetryPolicy Always = new RetryPolicy(TimeSpan.Zero);

	private readonly TimeSpan _minDurationBetweenOperations;

	private readonly TimeSpan _minDurationAfterFailure;

	public RetryPolicy(TimeSpan minDurationBetweenOperations)
		: this(minDurationBetweenOperations, TimeSpan.Zero)
	{
	}

	public RetryPolicy(TimeSpan minDurationBetweenOperations, TimeSpan minDurationAfterFailure)
	{
		if (minDurationBetweenOperations.Ticks < 0)
		{
			throw new ArgumentOutOfRangeException("minDurationBetweenOperations");
		}
		if (minDurationAfterFailure.Ticks < 0)
		{
			throw new ArgumentOutOfRangeException("minDurationAfterFailure");
		}
		_minDurationBetweenOperations = minDurationBetweenOperations;
		_minDurationAfterFailure = minDurationAfterFailure;
	}

	public bool ShouldAttempt(IReadOnlyFailureHistory failureHistory)
	{
		if (failureHistory == null)
		{
			throw new ArgumentNullException("failureHistory");
		}
		bool flag = true;
		checked
		{
			if (failureHistory.LastOperationTimeStamp.Stamped && IsEffectiveDuration(_minDurationBetweenOperations))
			{
				flag &= failureHistory.LastOperationTimeStamp.HasExpiredMs((int)_minDurationBetweenOperations.TotalMilliseconds);
			}
			if (failureHistory.LastFailureTimeStamp.Stamped && IsEffectiveDuration(_minDurationAfterFailure))
			{
				flag &= failureHistory.LastFailureTimeStamp.HasExpiredMs((int)_minDurationAfterFailure.TotalMilliseconds);
			}
			return flag;
		}
	}

	private static bool IsEffectiveDuration(TimeSpan duration)
	{
		return duration != TimeSpan.Zero;
	}
}
