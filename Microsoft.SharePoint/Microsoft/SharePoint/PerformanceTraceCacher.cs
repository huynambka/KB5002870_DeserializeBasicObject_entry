using System;
using Cobalt;
using Cobalt.Base.IO;
using Cobalt.PerformanceTracing;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200114C RID: 4428
	internal sealed class PerformanceTraceCacher
	{
		// Token: 0x0600B198 RID: 45464 RVA: 0x0047A021 File Offset: 0x00478221
		public static Atom CreateKey()
		{
			return CobaltVelocityCaches.PerformanceTraceCache.GetPerformanceTraceKey();
		}

		// Token: 0x0600B199 RID: 45465 RVA: 0x0047A028 File Offset: 0x00478228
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
			catch (Exception ex)
			{
				Log.WriteObject(ComponentId.SharePoint, Log.Level.Error, "Failed to cache PerformanceTrace. Exception: ", ex);
			}
		}
	}
}
