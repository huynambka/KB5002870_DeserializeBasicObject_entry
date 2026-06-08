using System;

namespace Microsoft.AnalysisServices.BackEnd.Telemetry;

public interface ITelemetryScope : IDisposable
{
	void SetError(int errorCode);
}
