using System;
using System.Diagnostics;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

public static class TelemetryHelper
{
	public static long RunWithStopWatch(Action action)
	{
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		action();
		stopwatch.Stop();
		return stopwatch.ElapsedMilliseconds;
	}
}
