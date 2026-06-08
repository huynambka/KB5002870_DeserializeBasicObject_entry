namespace Microsoft.Office.Web.Common.Retry;

public interface IRetryPolicy<in TReadOnlyFailureHistory> where TReadOnlyFailureHistory : IReadOnlyFailureHistory
{
	bool ShouldAttempt(TReadOnlyFailureHistory failureHistory);
}
public interface IRetryPolicy : IRetryPolicy<IReadOnlyFailureHistory>
{
}
