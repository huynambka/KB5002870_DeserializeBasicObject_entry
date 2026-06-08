using System.Collections.Generic;

namespace Microsoft.Office.Web.Common.Retry;

public interface IReadOnlyLongTermFailureHistory : IReadOnlyFailureHistory
{
	IEnumerable<IReadOnlyTimeStamp> ConsecutiveFailureTimeStampsInPeriod { get; }

	int ConsecutiveFailuresCountInPeriod { get; }
}
public interface IReadOnlyLongTermFailureHistory<out TImmutableFailure> : IReadOnlyFailureHistory<TImmutableFailure>, IReadOnlyFailureHistory
{
	IEnumerable<ITimedFailue<TImmutableFailure>> ConsecutiveFailuresInPeriod { get; }

	int ConsecutiveFailuresCountInPeriod { get; }
}
