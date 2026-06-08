using System;

namespace Microsoft.Office.Web.Common.Retry;

public sealed class PeriodBasedPermanentFailureConditions : IPermanentFailureConditions<IReadOnlyLongTermFailureHistory>
{
	private const int InfiniteAttempts = 0;

	private int _maxRetryAttemptsInPeriod;

	public PeriodBasedPermanentFailureConditions(int maxRetryAttemptsInPeriod)
	{
		_maxRetryAttemptsInPeriod = maxRetryAttemptsInPeriod;
	}

	public bool IsFailurePermanent(IReadOnlyLongTermFailureHistory failureHistory)
	{
		if (failureHistory == null)
		{
			throw new ArgumentNullException("failureHistory");
		}
		bool flag = false;
		if (_maxRetryAttemptsInPeriod != 0)
		{
			flag |= failureHistory.ConsecutiveFailuresCountInPeriod >= _maxRetryAttemptsInPeriod;
		}
		return flag;
	}
}
