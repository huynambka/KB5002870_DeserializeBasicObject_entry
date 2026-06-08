using System.Reflection;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;

namespace Microsoft.SharePoint.Publishing.Internal;

[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class ThreadSafeCache<K, V> : Microsoft.Office.Server.Utilities.ThreadSafeCache<K, V>
{
	protected int perfHandle;

	protected override void UpdatePerfCounterForRead(bool hit)
	{
		base.UpdatePerfCounterForRead(hit);
		if (perfHandle > 0)
		{
			ULS.PerfmonInstanceIncrement(perfHandle, PCID.CmsInstanceCacheHitRatio_RawBase, 1L);
			if (hit)
			{
				ULS.PerfmonInstanceIncrement(perfHandle, PCID.CmsInstanceCacheHit_Rate, 1L);
				ULS.PerfmonInstanceIncrement(perfHandle, PCID.CmsInstanceCacheHit_Count, 1L);
				ULS.PerfmonInstanceIncrement(perfHandle, PCID.CmsInstanceCacheHit_Ratio, 1L);
			}
			else
			{
				ULS.PerfmonInstanceIncrement(perfHandle, PCID.CmsInstanceCacheMiss_Rate, 1L);
				ULS.PerfmonInstanceIncrement(perfHandle, PCID.CmsInstanceCacheMiss_Count, 1L);
			}
		}
	}

	protected override void UpdatePerfCounterForNewEntry()
	{
		base.UpdatePerfCounterForNewEntry();
		if (perfHandle > 0)
		{
			ULS.PerfmonInstanceSet(perfHandle, PCID.CmsInstanceCache_Count, CacheSize);
			ULS.PerfmonInstanceIncrement(perfHandle, PCID.CmsInstanceCacheTotalAdds_Count, 1L);
		}
	}

	protected override void UpdatePerfCounterForRemovedEntry()
	{
		base.UpdatePerfCounterForRemovedEntry();
		if (perfHandle > 0)
		{
			ULS.PerfmonInstanceSet(perfHandle, PCID.CmsInstanceCache_Count, CacheSize);
			ULS.PerfmonInstanceIncrement(perfHandle, PCID.CmsInstanceCacheTotalDiscards_Count, 1L);
		}
	}

	protected override void UpdatePerfCounterForFlush(int previousSize)
	{
		base.UpdatePerfCounterForFlush(previousSize);
		if (perfHandle > 0)
		{
			ULS.PerfmonInstanceIncrement(perfHandle, PCID.CmsInstanceCacheTotalFlushes_Count, 1L);
			ULS.PerfmonInstanceIncrement(perfHandle, PCID.CmsInstanceCacheTotalDiscards_Count, previousSize);
			ULS.PerfmonInstanceIncrement(perfHandle, PCID.CmsInstanceCacheFlush_Rate, 1L);
			ULS.PerfmonInstanceSet(perfHandle, PCID.CmsInstanceCache_Count, CacheSize);
		}
	}
}
