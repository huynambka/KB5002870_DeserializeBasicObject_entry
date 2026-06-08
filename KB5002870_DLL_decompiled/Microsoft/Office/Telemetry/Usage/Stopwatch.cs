using System;
using System.Diagnostics;

namespace Microsoft.Office.Telemetry.Usage;

internal sealed class Stopwatch : IStopwatch
{
	private System.Diagnostics.Stopwatch _stopwatch = new System.Diagnostics.Stopwatch();

	public int AgeInMilliseconds => checked((int)_stopwatch.ElapsedMilliseconds);

	public string Id
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public Stopwatch(TelemetryOperation operation, string target)
	{
	}

	public string Start()
	{
		_stopwatch.Restart();
		return null;
	}

	public void Stop()
	{
		_stopwatch.Stop();
	}
}
