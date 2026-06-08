using System.Diagnostics;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Visio.Server;

internal sealed class PerfmonDuration
{
	private PCID durationPCID;

	private PCID durationBasePCID;

	private Stopwatch stopwatch;

	internal void Start(PCID paramDurationPCID, PCID paramDurationBasePCID)
	{
		durationPCID = paramDurationPCID;
		durationBasePCID = paramDurationBasePCID;
		stopwatch = new Stopwatch();
		stopwatch.Start();
	}

	internal void End()
	{
		ULS.PerfmonIncrement(durationPCID, checked(1000 * stopwatch.ElapsedTicks));
		ULS.PerfmonIncrement(durationBasePCID, 1L);
		stopwatch = null;
	}
}
