using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Query;

internal class SearchResultsDistributedCache : ISearchResultsCache
{
	private SearchDistributedCache distributedCacheForSearchResults;

	public bool IsValid
	{
		get
		{
			bool result = false;
			string key = "dummyKey";
			string text = "dummyValue";
			try
			{
				distributedCacheForSearchResults.Put(key, text);
				string text2 = distributedCacheForSearchResults.GetObject<string>(key);
				result = text == text2;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1401372u, ULSCat.msoulscat_SEARCH_QueryCache, ULSTraceLevel.Unexpected, "DistributedSearchResultsCache::IsValid - Failed due to exception = '{0}'", ex.ToString());
			}
			return result;
		}
	}

	internal SearchResultsDistributedCache(TimeSpan TTL)
	{
		distributedCacheForSearchResults = new SearchDistributedCache(TTL);
	}

	public void Put(string key, object value)
	{
		distributedCacheForSearchResults.PutAsynchronous(key, value);
	}

	public object Get(string key)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		object obj = null;
		try
		{
			SPMonitoredScope val = new SPMonitoredScope("DistributedSearchResultsCache::Get", 500u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
			try
			{
				return distributedCacheForSearchResults.GetObject<string>(key);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1401371u, ULSCat.msoulscat_SEARCH_QueryCache, ULSTraceLevel.Unexpected, "DistributedSearchResultsCache::Get() - Failed due to exception = '{0}'", ex.ToString());
			throw;
		}
	}
}
