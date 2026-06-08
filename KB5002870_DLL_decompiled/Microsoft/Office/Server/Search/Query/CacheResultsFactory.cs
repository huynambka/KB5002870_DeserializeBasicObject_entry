using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Query;

internal static class CacheResultsFactory
{
	private static object cacheResultsFactoryLock = new object();

	private static ISearchResultsCache Cache = null;

	private static int retryCount = 0;

	private static DateTime lastTryTime = DateTime.MinValue;

	private static readonly TimeSpan MinimumTimeBetweenRetries = TimeSpan.FromMinutes(5.0);

	private static readonly TimeSpan DefaultTTL = TimeSpan.FromMinutes(15.0);

	internal static ISearchResultsCache GetSearchResultsCache(SPWebApplication webApp)
	{
		if (Cache == null)
		{
			if ((SPPersistedObject)(object)webApp != (SPPersistedObject)null)
			{
				lock (cacheResultsFactoryLock)
				{
					if (Cache == null)
					{
						try
						{
							if (CacheSettingsReader.IsEnabled(webApp))
							{
								DateTime utcNow = DateTime.UtcNow;
								if (utcNow.Subtract(lastTryTime) > MinimumTimeBetweenRetries)
								{
									TimeSpan timeSpan = CacheSettingsReader.TimeToLive(webApp);
									if (timeSpan == TimeSpan.MinValue)
									{
										timeSpan = DefaultTTL;
									}
									lastTryTime = utcNow;
									retryCount++;
									ISearchResultsCache searchResultsCache = new SearchResultsDistributedCache(timeSpan);
									if (searchResultsCache != null && searchResultsCache.IsValid)
									{
										Cache = searchResultsCache;
										ULS.SendTraceTag(1401373u, ULSCat.msoulscat_SEARCH_QueryCache, ULSTraceLevel.High, "CacheResultsFactory::SearchResultsCache - Initialized successfully. Current Retry Count = '{0}", retryCount);
									}
									else
									{
										ULS.SendTraceTag(1401374u, ULSCat.msoulscat_SEARCH_QueryCache, ULSTraceLevel.High, "CacheResultsFactory::SearchResultsCache - Initialization failed. Current Retry Count = '{0}", retryCount);
									}
								}
								else
								{
									ULS.SendTraceTag(1401375u, ULSCat.msoulscat_SEARCH_QueryCache, ULSTraceLevel.Verbose, "CacheResultsFactory::SearchResultsCache - Initialization failed. Will retry at : '{0}", lastTryTime.Add(MinimumTimeBetweenRetries).ToString());
								}
							}
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(1401376u, ULSCat.msoulscat_SEARCH_QueryCache, ULSTraceLevel.Unexpected, "CacheResultsFactory::SearchResultsCache - Retry '{0}' failed due to exception = '{1}'", retryCount, ex.ToString());
						}
					}
				}
			}
			else
			{
				ULS.SendTraceWithCallStackTag(1401377u, ULSCat.msoulscat_SEARCH_QueryCache, ULSTraceLevel.High, "CacheResultsFactory::Unable to initialze since webApp == null");
			}
		}
		return Cache;
	}
}
