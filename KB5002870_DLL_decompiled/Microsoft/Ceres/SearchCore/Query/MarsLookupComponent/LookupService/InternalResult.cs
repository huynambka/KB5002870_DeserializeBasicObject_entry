using System;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;

internal class InternalResult<T>
{
	public T Result { get; private set; }

	public bool QueryFailed { get; private set; }

	public bool PermanentFailure { get; private set; }

	public string FailMessage { get; private set; }

	public Exception Failure { get; private set; }

	public InternalResult(Exception failure)
		: this(default(T), failure)
	{
	}

	public InternalResult(T result, Exception failure = null)
	{
		Result = result;
		Failure = failure;
		if (failure != null)
		{
			QueryFailed = true;
			FailMessage = failure.Message;
			PermanentFailure = QueryExecutorUtils.IsPermanentFailure(failure);
		}
	}
}
