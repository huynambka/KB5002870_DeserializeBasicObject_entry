using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

public class TaxonomyCacheStatisticsLog : SPSimpleUsageEvent
{
	internal string ItemType;

	internal long TotalLookups;

	internal long CacheHits;

	internal long CacheMisses;

	internal long TotalLookupMilliseconds;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("ItemType", ItemType);
			dictionary.Add("TotalLookups", TotalLookups);
			dictionary.Add("CacheHits", CacheHits);
			dictionary.Add("CacheMisses", CacheMisses);
			dictionary.Add("TotalLookupMilliseconds", TotalLookupMilliseconds);
			return dictionary;
		}
	}

	public TaxonomyCacheStatisticsLog(string pItemType, long pTotalLookups, long pCacheHits, long pCacheMisses, long pTotalLookupMilliseconds)
	{
		ItemType = pItemType;
		TotalLookups = pTotalLookups;
		CacheHits = pCacheHits;
		CacheMisses = pCacheMisses;
		TotalLookupMilliseconds = pTotalLookupMilliseconds;
	}

	internal TaxonomyCacheStatisticsLog()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("TaxonomyCacheStatisticsLog", PropertyDictionary);
	}

	public static void WriteLog(string pItemType, long pTotalLookups, long pCacheHits, long pCacheMisses, long pTotalLookupMilliseconds)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("ItemType", pItemType);
		dictionary.Add("TotalLookups", pTotalLookups);
		dictionary.Add("CacheHits", pCacheHits);
		dictionary.Add("CacheMisses", pCacheMisses);
		dictionary.Add("TotalLookupMilliseconds", pTotalLookupMilliseconds);
		SPSimpleUsageEventLog.WriteLog("TaxonomyCacheStatisticsLog", dictionary);
	}
}
