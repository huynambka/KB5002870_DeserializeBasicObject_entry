using System;
using Cobalt;
using Cobalt.Base.IO;
using Cobalt.PerformanceTracing;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal sealed class PerformanceTraceCacher
{
	public static Atom CreateKey()
	{
		return CobaltVelocityCaches.PerformanceTraceCache.GetPerformanceTraceKey();
	}

	public static void CacheTrace(PerformanceTrace performanceTrace, Atom performanceTraceKey)
	{
		if (performanceTrace == null)
		{
			return;
		}
		try
		{
			CobaltVelocityCaches.PerformanceTraceCache performanceTraceCache = CobaltVelocityCaches.PerformanceTraceCache.Create();
			performanceTraceCache.Put(performanceTrace, performanceTraceKey);
		}
		catch (Exception obj)
		{
			Log.WriteObject(ComponentId.SharePoint, Log.Level.Error, "Failed to cache PerformanceTrace. Exception: ", obj);
		}
	}
}
