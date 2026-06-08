using System;

namespace Microsoft.Office.Web.Common.Telemetry;

public sealed class MetricScope : IDisposable
{
	private Action _completionCallback;

	public MetricScope(Action completionCallback)
	{
		_completionCallback = completionCallback;
	}

	public void Dispose()
	{
		_completionCallback();
	}
}
