using System;

namespace Microsoft.Office.Telemetry.Usage;

public interface IStopwatchBuilder
{
	IStopwatch MakeStopwatch(TelemetryOperation operation, string target);

	IStopwatch MakeAndStartStopwatch(TelemetryOperation operation, string target);

	void BindStopwatchBuilderFactory(Func<IStopwatchBuilder> factory);
}
