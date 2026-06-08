using System;
using System.Diagnostics;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Visio.Server;

internal static class PerfmonMemoryCounter
{
	private static PerformanceCounter AvailableMemCounter;

	private static bool TriedInit;

	private static object AvailableMemCounterLock = new object();

	internal static float AvailableMemoryInMB()
	{
		float result = -1f;
		try
		{
			InitMemoryCounter();
			if (AvailableMemCounter != null)
			{
				result = AvailableMemCounter.NextValue();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8004549u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Medium, "Exception while invoking PerformanceCounter object:={0}", ex.ToString());
		}
		return result;
	}

	private static void InitMemoryCounter()
	{
		if (TriedInit)
		{
			return;
		}
		lock (AvailableMemCounterLock)
		{
			if (!TriedInit)
			{
				TriedInit = true;
				AvailableMemCounter = new PerformanceCounter("Memory", "Available MBytes");
			}
		}
	}
}
