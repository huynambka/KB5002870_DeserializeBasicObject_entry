using System;
using System.Threading.Tasks;

namespace Microsoft.Office.Web.Common.Performance.Internal;

internal class RetryableOperation<TInput, TOutput> : Operation<TOutput>
{
	private readonly RetryableOperationCallback<TInput, TOutput> _function;

	private readonly TInput _initialInput;

	private readonly int _maxRetries;

	public RetryableOperation(PerfMeasurementId measurementId, IOperation parent, RetryableOperationCallback<TInput, TOutput> function, TInput initialInput, int maxRetries)
		: base(measurementId, parent)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		_function = function;
		_initialInput = initialInput;
		_maxRetries = maxRetries;
		if (_maxRetries <= 0)
		{
			throw new ArgumentException("maxRetries must be positive");
		}
	}

	protected override async Task<TOutput> Run()
	{
		TOutput lastResult = default(TOutput);
		TInput input = _initialInput;
		for (int iterationIndex = 1; iterationIndex <= _maxRetries; iterationIndex = checked(iterationIndex + 1))
		{
			RetryIteration iteration = new RetryIteration(this, iterationIndex);
			using (new PerfMeasurementScoper(iteration.Measurement))
			{
				try
				{
					RetryableOperationResult<TInput, TOutput> retryableOperationResult = await _function(iteration, input);
					if (!retryableOperationResult.ShouldRetry)
					{
						return retryableOperationResult.Result;
					}
					lastResult = retryableOperationResult.Result;
					input = retryableOperationResult.NextInput;
				}
				catch (Exception)
				{
					iteration.MarkAsFailed();
					throw;
				}
			}
		}
		return lastResult;
	}
}
