using System;
using System.Threading.Tasks;

namespace Microsoft.Office.Web.Common.Performance;

public class RetryableOperationResultTaskFactory<TInput, TOutput>
{
	private static RetryableOperationResultTaskFactory<TInput, TOutput> _instance = new RetryableOperationResultTaskFactory<TInput, TOutput>();

	public static RetryableOperationResultTaskFactory<TInput, TOutput> Instance => _instance;

	public Task<RetryableOperationResult<TInput, TOutput>> CreateRetryableFailure(TInput nextInput, TOutput result)
	{
		return Task.FromResult(RetryableOperationResultFactory<TInput, TOutput>.Instance.CreateRetryableFailure(nextInput, result));
	}

	public Task<RetryableOperationResult<TInput, TOutput>> CreateRetryableFailure(TInput nextInput, Func<TOutput> resultCallback)
	{
		return Task.FromResult(RetryableOperationResultFactory<TInput, TOutput>.Instance.CreateRetryableFailure(nextInput, resultCallback));
	}

	public Task<RetryableOperationResult<TInput, TOutput>> CreateFinalResult(TOutput result)
	{
		return Task.FromResult(RetryableOperationResultFactory<TInput, TOutput>.Instance.CreateFinalResult(result));
	}
}
