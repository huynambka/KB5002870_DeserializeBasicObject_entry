namespace Microsoft.Office.Web.Common.Retry;

public interface IPermanentFailureConditions<in TFailureHistory> where TFailureHistory : IReadOnlyFailureHistory
{
	bool IsFailurePermanent(TFailureHistory failureHistory);
}
public interface IPermanentFailureConditions : IPermanentFailureConditions<IReadOnlyFailureHistory>
{
}
