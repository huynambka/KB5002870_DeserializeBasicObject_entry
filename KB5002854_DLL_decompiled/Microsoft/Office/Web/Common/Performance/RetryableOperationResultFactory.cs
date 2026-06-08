using System;

namespace Microsoft.Office.Web.Common.Performance;

public class RetryableOperationResultFactory<TInput, TOutput>
{
	private static RetryableOperationResultFactory<TInput, TOutput> _instance = new RetryableOperationResultFactory<TInput, TOutput>();

	public static RetryableOperationResultFactory<TInput, TOutput> Instance => _instance;

	public RetryableOperationResult<TInput, TOutput> CreateRetryableFailure(TInput nextInput, TOutput result)
	{
		return new RetryableOperationResult<TInput, TOutput>(nextInput, () => result, shouldRetry: true);
	}

	public RetryableOperationResult<TInput, TOutput> CreateRetryableFailure(TInput nextInput, Func<TOutput> resultCallback)
	{
		return new RetryableOperationResult<TInput, TOutput>(nextInput, resultCallback, shouldRetry: true);
	}

	public RetryableOperationResult<TInput, TOutput> CreateFinalResult(TOutput result)
	{
		return new RetryableOperationResult<TInput, TOutput>(default(TInput), () => result, shouldRetry: false);
	}
}
