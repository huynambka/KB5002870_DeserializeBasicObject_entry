using System;
using System.Threading.Tasks;
using Microsoft.Office.Web.Common.Performance.Internal;

namespace Microsoft.Office.Web.Common.Performance;

public abstract class Operation<T> : IOperation
{
	private readonly PerfMeasurementId _measurementId;

	private readonly IOperation _parent;

	private readonly PerfMeasurement _measurement;

	public string Name => ((object)_measurementId/*cast due to .constrained prefix*/).ToString();

	public PerfMeasurement Measurement => _measurement;

	protected abstract Task<T> Run();

	protected Operation(PerfMeasurementId measurementId, IOperation parent)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		_measurementId = measurementId;
		_parent = parent;
		_measurement = new PerfMeasurement(_measurementId, isSuccessfulDefault: true, _parent.Name);
	}

	public async Task<T> Start()
	{
		return await StartInternal();
	}

	private async Task<T> StartInternal()
	{
		_measurement.Start();
		try
		{
			return await Run();
		}
		catch (Exception)
		{
			_measurement.SetLogExtras(isSuccessful: false, 0L);
			throw;
		}
		finally
		{
			_measurement.End();
		}
	}
}
public static class Operation
{
	public static IOperation NewRoot => new RootOperation();

	public static Task<T> CreateChildFromDelegate<T>(this IOperation parent, PerfMeasurementId measurementId, Func<IOperation, Task<T>> function)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return new OperationFromDelegate<T>(measurementId, parent, function).Start();
	}

	public static Task<TOutput> CreateRetryableChild<TInput, TOutput>(this IOperation parent, PerfMeasurementId measurementId, RetryableOperationCallback<TInput, TOutput> function, TInput initialInput, int maxRetries)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return new RetryableOperation<TInput, TOutput>(measurementId, parent, function, initialInput, maxRetries).Start();
	}
}
