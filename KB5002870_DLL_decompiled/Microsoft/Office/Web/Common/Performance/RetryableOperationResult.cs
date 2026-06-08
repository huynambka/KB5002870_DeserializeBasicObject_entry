using System;

namespace Microsoft.Office.Web.Common.Performance;

public class RetryableOperationResult<TInput, TOutput>
{
	private Func<TOutput> _resultCallback;

	public bool ShouldRetry { get; }

	public TInput NextInput { get; }

	public TOutput Result => _resultCallback();

	internal RetryableOperationResult(TInput nextInput, Func<TOutput> resultCallback, bool shouldRetry)
	{
		ShouldRetry = shouldRetry;
		NextInput = nextInput;
		_resultCallback = resultCallback;
	}
}
