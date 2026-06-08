namespace Microsoft.Office.Web.Common.Retry;

public interface IFailureHistory<TImmutableFailure> : IInternalFailureHistoryShared, IReadOnlyFailureHistory<TImmutableFailure>, IReadOnlyFailureHistory
{
	void NotifyFailure(TImmutableFailure failure);
}
public interface IFailureHistory : IInternalFailureHistoryShared, IReadOnlyFailureHistory
{
	void NotifyFailure();
}
