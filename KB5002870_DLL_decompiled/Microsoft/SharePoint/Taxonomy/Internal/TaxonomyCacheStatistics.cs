using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Taxonomy.Internal;

internal class TaxonomyCacheStatistics : IDisposable
{
	internal ItemType cacheType;

	private Stopwatch watch;

	private Dictionary<ItemType, TaxonomyCacheCounters> statsPerItemType;

	private static object initializationLock = new object();

	internal TaxonomyCacheStatistics(ItemType cacheType)
	{
		this.cacheType = cacheType;
		watch = Stopwatch.StartNew();
		statsPerItemType = GetCountersFromContext();
		if (statsPerItemType != null)
		{
			Interlocked.Increment(ref statsPerItemType[cacheType].totalLookups);
		}
		else
		{
			ULS.SendTraceTag(6902941u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "HttpContext.Current is not available. Skipping taxonomy cache statistics collection.");
		}
	}

	public void Dispose()
	{
		watch.Stop();
		long elapsedMilliseconds = watch.ElapsedMilliseconds;
		if (statsPerItemType != null)
		{
			Interlocked.Add(ref statsPerItemType[cacheType].totalLookupTime, elapsedMilliseconds);
		}
	}

	internal void IncrementCacheHits()
	{
		if (statsPerItemType != null)
		{
			Interlocked.Increment(ref statsPerItemType[cacheType].cacheHits);
		}
	}

	internal void IncrementCacheMisses()
	{
		if (statsPerItemType != null)
		{
			Interlocked.Increment(ref statsPerItemType[cacheType].cacheMisses);
		}
	}

	internal static void LogCollectedData()
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		try
		{
			Dictionary<ItemType, TaxonomyCacheCounters> countersFromContext = GetCountersFromContext();
			if (countersFromContext == null)
			{
				return;
			}
			foreach (KeyValuePair<ItemType, TaxonomyCacheCounters> item in GetCountersFromContext())
			{
				if (item.Value.totalLookups > 0)
				{
					TaxonomyCacheStatisticsLog val = new TaxonomyCacheStatisticsLog(item.Key.ToString(), item.Value.totalLookups, item.Value.cacheHits, item.Value.cacheMisses, item.Value.totalLookupTime);
					((SPSimpleUsageEvent)val).WriteLog();
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(6902942u, ULSCat.msoulscat_OSRV_Taxonomy, ex, "Error when logging taxonomy cache statistics.");
		}
	}

	private static Dictionary<ItemType, TaxonomyCacheCounters> GetCountersFromContext()
	{
		HttpContext current = HttpContext.Current;
		if (current == null)
		{
			return null;
		}
		lock (initializationLock)
		{
			if (!current.Items.Contains("taxonomy_cache_counters"))
			{
				Dictionary<ItemType, TaxonomyCacheCounters> dictionary = new Dictionary<ItemType, TaxonomyCacheCounters>();
				dictionary[ItemType.Group] = new TaxonomyCacheCounters();
				dictionary[ItemType.TermSet] = new TaxonomyCacheCounters();
				dictionary[ItemType.Term] = new TaxonomyCacheCounters();
				current.Items["taxonomy_cache_counters"] = dictionary;
			}
		}
		return (Dictionary<ItemType, TaxonomyCacheCounters>)current.Items["taxonomy_cache_counters"];
	}
}
