using System;

namespace Microsoft.Office.Web.Common.Retry;

public interface IReadOnlyFailureHistory
{
	bool LastOperationSucceeded { get; }

	int ConsecutiveFailuresCount { get; }

	IReadOnlyTimeStamp LastOperationTimeStamp { get; }

	IReadOnlyTimeStamp LastSuccessTimeStamp { get; }

	IReadOnlyTimeStamp LastFailureTimeStamp { get; }

	Guid LastFailedCorrelation { get; }
}
public interface IReadOnlyFailureHistory<out TImmutableFailure> : IReadOnlyFailureHistory
{
	TImmutableFailure LastFailure { get; }
}
