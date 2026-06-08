namespace Microsoft.Office.Web.Common;

public interface IPerfMeasurementFactory
{
	IPerfMeasurement Create(PerfMeasurementId id, string rootOperation = null);
}
