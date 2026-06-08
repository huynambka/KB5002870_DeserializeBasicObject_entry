namespace Microsoft.Office.Web.Common.Telemetry;

public interface IAvailabilityMonitorSettings
{
	int ReportingIntervalSeconds { get; }

	bool IsRecorderEnabled { get; }
}
