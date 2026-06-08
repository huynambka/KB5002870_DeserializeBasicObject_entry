using System;

namespace Microsoft.AnalysisServices.BackEnd.Telemetry;

internal class DummyTelemetryScope : ITelemetryScope, IDisposable
{
	public void SetError(int errorCode)
	{
	}

	public void Dispose()
	{
	}
}
