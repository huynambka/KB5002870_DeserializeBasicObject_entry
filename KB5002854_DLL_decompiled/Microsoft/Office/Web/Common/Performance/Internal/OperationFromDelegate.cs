using System;
using System.Threading.Tasks;

namespace Microsoft.Office.Web.Common.Performance.Internal;

internal class OperationFromDelegate<T> : Operation<T>
{
	private readonly Func<IOperation, Task<T>> _function;

	public OperationFromDelegate(PerfMeasurementId measurementId, IOperation parent, Func<IOperation, Task<T>> function)
		: base(measurementId, parent)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		_function = function;
	}

	protected override async Task<T> Run()
	{
		return await _function(this);
	}
}
