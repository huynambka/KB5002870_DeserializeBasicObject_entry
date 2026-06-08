using System.Diagnostics;

namespace Microsoft.Office.Server.Search.Administration.Topology;

internal class StepwiseTimer
{
	private const int defaultTimeout = 60;

	private int[] timeouts;

	private Stopwatch timeoutClock;

	private Stopwatch totalTimeClock;

	private int nextTimeout;

	private int offset;

	private bool hadTimeout;

	private int finalTimeout;

	internal bool HadTimeout => hadTimeout;

	public StepwiseTimer(int[] timeouts, int finalTimeout)
	{
		this.timeouts = timeouts;
		this.finalTimeout = finalTimeout;
		timeoutClock = new Stopwatch();
		timeoutClock.Start();
		totalTimeClock = new Stopwatch();
		totalTimeClock.Start();
		if (timeouts.Length > 0)
		{
			nextTimeout = timeouts[offset];
		}
		else
		{
			nextTimeout = 60;
		}
	}

	internal bool Timeout()
	{
		if (timeoutClock.ElapsedMilliseconds >= nextTimeout * 1000)
		{
			timeoutClock.Restart();
			if (offset < timeouts.Length - 1)
			{
				offset++;
				nextTimeout = timeouts[offset];
			}
			hadTimeout = true;
			return true;
		}
		return false;
	}

	internal bool FinalTimeout()
	{
		return totalTimeClock.ElapsedMilliseconds / 1000 >= finalTimeout;
	}
}
