using System;
using System.Collections.Concurrent;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy;

internal class TaxonomyDatabaseChangeCache
{
	private class CacheChangeInfo
	{
		public object Sync = new object();

		public string LatestChangesString;

		public DateTime LastSinceTime = DateTime.MinValue;

		public DateTime LatestAccessTime = DateTime.MinValue;

		public readonly Guid ContentDatabaseId;

		public CacheChangeInfo(Guid contentDatabaseId)
		{
			ContentDatabaseId = contentDatabaseId;
		}
	}

	private const int AccessSpan = 5;

	private const int CacheSizeLimit = 500;

	private TaxonomyDatabaseMapper taxonomyDatabaseMapper;

	private ConcurrentDictionary<Guid, CacheChangeInfo> contentDatabaseChangeInfoCache = new ConcurrentDictionary<Guid, CacheChangeInfo>();

	public TaxonomyDatabaseChangeCache(TaxonomyDatabaseMapper taxonomyDatabaseMapper)
	{
		this.taxonomyDatabaseMapper = taxonomyDatabaseMapper;
	}

	internal string GetCachedChanges(DateTime sinceTime, Guid contentDatabaseId)
	{
		DateTime utcNow = DateTime.UtcNow;
		bool flag = false;
		string result = null;
		ClearCacheIfFull();
		CacheChangeInfo cacheChangeInfo = contentDatabaseChangeInfoCache.GetOrAdd(contentDatabaseId, (Guid key) => new CacheChangeInfo(key));
		lock (cacheChangeInfo.Sync)
		{
			if (utcNow >= cacheChangeInfo.LatestAccessTime.AddSeconds(5.0))
			{
				ULS.SendTraceTag(6842210u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Monitorable, "Taxonomy database change cache miss - expired. ContentDB:{0}; SinceTime:{1}", cacheChangeInfo.ContentDatabaseId.ToString(), sinceTime.ToString());
				RefreshCachedChanges(sinceTime, cacheChangeInfo);
				cacheChangeInfo.LatestAccessTime = utcNow;
				contentDatabaseChangeInfoCache.AddOrUpdate(contentDatabaseId, cacheChangeInfo, (Guid key, CacheChangeInfo value) => cacheChangeInfo);
				result = cacheChangeInfo.LatestChangesString;
			}
			else if (sinceTime == cacheChangeInfo.LastSinceTime)
			{
				ULS.SendTraceTag(6842211u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Monitorable, "Taxonomy database change cache hit. ContentDB:{0}; SinceTime:{1}", cacheChangeInfo.ContentDatabaseId.ToString(), sinceTime.ToString());
				result = cacheChangeInfo.LatestChangesString;
			}
			else
			{
				ULS.SendTraceTag(6842240u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Monitorable, "Taxonomy database change cache miss - different sinceTime. ContentDB:{0}; SinceTime:{1}", cacheChangeInfo.ContentDatabaseId.ToString(), sinceTime.ToString());
			}
		}
		return result;
	}

	internal void ClearLocalCache()
	{
		contentDatabaseChangeInfoCache.Clear();
	}

	private void RefreshCachedChanges(DateTime sinceTime, CacheChangeInfo cacheChangeInfo)
	{
		ULS.SendTraceTag(1702114682u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Getting changes from taxonomy database");
		TaxonomyDatabaseAdapter adapterForDatabase = taxonomyDatabaseMapper.GetAdapterForDatabase(cacheChangeInfo.ContentDatabaseId);
		cacheChangeInfo.LatestChangesString = adapterForDatabase.GetChanges(null, sinceTime, null, null, null, null);
		cacheChangeInfo.LastSinceTime = sinceTime;
	}

	private void ClearCacheIfFull()
	{
		if (contentDatabaseChangeInfoCache.Count >= 500)
		{
			ULS.SendTraceTag(6842241u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Monitorable, "Taxonomy Database Change cache is full and will be cleared.");
			ClearLocalCache();
		}
	}
}
