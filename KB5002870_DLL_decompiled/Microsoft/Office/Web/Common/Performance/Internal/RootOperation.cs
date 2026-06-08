namespace Microsoft.Office.Web.Common.Performance.Internal;

internal sealed class RootOperation : IOperation
{
	private const PerfMeasurementId RootId = (PerfMeasurementId)235;

	private readonly PerfMeasurement _measurement = new PerfMeasurement((PerfMeasurementId)235);

	public string Name => ((object)(PerfMeasurementId)235/*cast due to .constrained prefix*/).ToString();

	public PerfMeasurement Measurement => _measurement;
}
