using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;

namespace Microsoft.Office.Server.Search.Query.Http;

internal class QueryTimer
{
	private Stopwatch stopWatch = new Stopwatch();

	private List<string> recordedTimes = new List<string>();

	private long totalTime;

	internal QueryTimer()
	{
		stopWatch.Start();
	}

	internal void Sample()
	{
		stopWatch.Stop();
		recordedTimes.Add(stopWatch.ElapsedMilliseconds.ToString(CultureInfo.InvariantCulture));
		totalTime += stopWatch.ElapsedMilliseconds;
		stopWatch.Restart();
	}

	internal void Sample(string tag)
	{
		stopWatch.Stop();
		recordedTimes.Add(tag + ":" + stopWatch.ElapsedMilliseconds.ToString(CultureInfo.InvariantCulture));
		totalTime += stopWatch.ElapsedMilliseconds;
		stopWatch.Restart();
	}

	internal string GetResults()
	{
		return totalTime.ToString(CultureInfo.InvariantCulture) + "/" + string.Join("/", recordedTimes);
	}
}
