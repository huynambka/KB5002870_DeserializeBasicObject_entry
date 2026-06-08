using System;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services;

internal sealed class PerfmonUtilities
{
	internal static void SetDurationMilliseconds(PCID durationPCID, PCID durationBasePCID, long startTicks)
	{
		ULS.PerfmonIncrement(durationPCID, (DateTime.Now.Ticks - startTicks) / 10000);
		ULS.PerfmonIncrement(durationBasePCID, 1L);
	}

	internal static void SetDurationTicks(PCID durationPCID, PCID durationBasePCID, long startTicks)
	{
		ULS.PerfmonIncrement(durationPCID, DateTime.Now.Ticks - startTicks);
		ULS.PerfmonIncrement(durationBasePCID, 1L);
	}
}
