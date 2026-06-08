namespace Microsoft.Office.Web.Common.Telemetry;

public interface IAvailabilityMonitor
{
	bool Register(IAvailabilityAnalyser analyser);
}
