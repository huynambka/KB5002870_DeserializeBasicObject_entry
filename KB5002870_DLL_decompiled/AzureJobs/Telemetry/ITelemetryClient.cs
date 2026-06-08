using System;
using System.Collections.Generic;

namespace AzureJobs.Telemetry;

public interface ITelemetryClient
{
	void TrackEvent(string name, Dictionary<string, string> properties, Dictionary<string, double> metrics);

	void TrackMetric(string name, double value, Dictionary<string, string> properties);

	void TrackException(Exception exception, Dictionary<string, string> properties, Dictionary<string, double> metrics);

	void TrackTrace(string message, TelemetryTraceLevel level, Dictionary<string, string> properties);

	void TrackDependency(string dependency, string call, DateTimeOffset start, TimeSpan end, bool success);

	void Flush();

	void Enable();

	void Disable();
}
