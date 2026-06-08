using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.AllMetrics;

namespace Cobalt;

public class TwoPhaseJobQueueMetrics
{
	public IEnumerable<TwoPhaseJobMetrics> JobTimings;

	public override string ToString()
	{
		return string.Join("/", JobTimings.Select((TwoPhaseJobMetrics t) => checked($"{(int)Math.Round(t.Phase1StartTime.TotalMilliseconds)},{(int)Math.Round(t.Phase1FinishTime.TotalMilliseconds)},{(int)Math.Round(t.Phase2StartTime.TotalMilliseconds)},{(int)Math.Round(t.Phase2FinishTime.TotalMilliseconds)}")));
	}
}
