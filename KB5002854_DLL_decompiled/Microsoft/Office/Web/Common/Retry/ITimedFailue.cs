namespace Microsoft.Office.Web.Common.Retry;

public interface ITimedFailue<out TImmutableFailure>
{
	IReadOnlyTimeStamp TimeStamp { get; }

	TImmutableFailure Failure { get; }
}
