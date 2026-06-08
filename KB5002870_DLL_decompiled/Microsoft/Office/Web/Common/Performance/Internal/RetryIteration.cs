using System.Globalization;

namespace Microsoft.Office.Web.Common.Performance.Internal;

internal class RetryIteration : IOperation
{
	private readonly IOperation _parent;

	private readonly int _iteration;

	private readonly PerfMeasurement _measurement;

	public string Name => string.Format(CultureInfo.InvariantCulture, "{0},{1}", new object[2] { _parent.Name, _iteration });

	public PerfMeasurement Measurement => _measurement;

	public RetryIteration(IOperation parent, int iteration)
	{
		_parent = parent;
		_iteration = iteration;
		_measurement = new PerfMeasurement((PerfMeasurementId)234, isSuccessfulDefault: true, _parent.Name);
		_measurement.SetLogExtras(isSuccessful: true, 0L, _iteration.ToString(CultureInfo.InvariantCulture));
	}

	public void MarkAsFailed()
	{
		_measurement.SetLogExtras(isSuccessful: false, 0L, _iteration.ToString(CultureInfo.InvariantCulture));
	}
}
