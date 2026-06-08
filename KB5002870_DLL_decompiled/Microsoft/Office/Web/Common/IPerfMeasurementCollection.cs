namespace Microsoft.Office.Web.Common;

public interface IPerfMeasurementCollection
{
	IPerfMeasurement this[PerfMeasurementId id] { get; set; }

	IPerfMeasurementScoper GetPerfScoper(PerfMeasurementId id);

	void LogPendingPerfMeasurements();
}
