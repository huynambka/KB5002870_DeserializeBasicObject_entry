using System.Collections.Generic;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class LocationCacheManager
{
	private static IDictionary<string, LocationCache> _LocationCaches = new Dictionary<string, LocationCache>();

	private static object _CacheCreatorLock = null;

	private static object CacheCreatorLock
	{
		get
		{
			if (_CacheCreatorLock == null)
			{
				object value = new object();
				Interlocked.CompareExchange(ref _CacheCreatorLock, value, null);
			}
			return _CacheCreatorLock;
		}
	}

	internal static LocationCache GetLocationCache(SearchServiceApplication searchApp)
	{
		return GetLocationCache(searchApp, forceRefresh: false);
	}

	internal static LocationCache GetLocationCache(SearchServiceApplication searchApp, bool forceRefresh)
	{
		if ((SPPersistedObject)(object)searchApp == (SPPersistedObject)null)
		{
			return null;
		}
		lock (CacheCreatorLock)
		{
			if (!_LocationCaches.TryGetValue(((SPPersistedObject)searchApp).Name, out var value))
			{
				ULS.SendTraceTag(1684826419u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, GetLogPrefix(((SPPersistedObject)searchApp).DisplayName) + "Creating new Location cache");
				value = new LocationCache(searchApp);
				_LocationCaches.Add(((SPPersistedObject)searchApp).Name, value);
			}
			else if (forceRefresh)
			{
				ULS.SendTraceTag(1684826420u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, GetLogPrefix(((SPPersistedObject)searchApp).DisplayName) + "Force refreshing the Location cache");
				if (_LocationCaches.ContainsKey(((SPPersistedObject)searchApp).Name))
				{
					ULS.SendTraceTag(1684826421u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, GetLogPrefix(((SPPersistedObject)searchApp).DisplayName) + "Deleting the Location cache");
					_LocationCaches.Remove(((SPPersistedObject)searchApp).Name);
				}
				ULS.SendTraceTag(1684826422u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, GetLogPrefix(((SPPersistedObject)searchApp).DisplayName) + "ForceRefresh: Creating new Location cache");
				value = new LocationCache(searchApp);
				_LocationCaches.Add(((SPPersistedObject)searchApp).Name, value);
			}
			return value;
		}
	}

	internal static LocationCache GetLocationCache(SearchServiceApplicationProxy searchProxy, bool forceRefresh)
	{
		if ((SPPersistedObject)(object)searchProxy == (SPPersistedObject)null)
		{
			return null;
		}
		lock (CacheCreatorLock)
		{
			if (!_LocationCaches.TryGetValue(((SPPersistedObject)searchProxy).Name, out var value))
			{
				ULS.SendTraceTag(1684826423u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, GetLogPrefix(((SPPersistedObject)searchProxy).Name) + "Creating new Location cache");
				value = new LocationCache(searchProxy);
				_LocationCaches.Add(((SPPersistedObject)searchProxy).Name, value);
			}
			else if (forceRefresh)
			{
				ULS.SendTraceTag(1684826424u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, GetLogPrefix(((SPPersistedObject)searchProxy).Name) + "Force refreshing the Location cache");
				if (_LocationCaches.ContainsKey(((SPPersistedObject)searchProxy).Name))
				{
					ULS.SendTraceTag(1684826425u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, GetLogPrefix(((SPPersistedObject)searchProxy).Name) + "Deleting the Location cache");
					_LocationCaches.Remove(((SPPersistedObject)searchProxy).Name);
				}
				ULS.SendTraceTag(1684826672u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, GetLogPrefix(((SPPersistedObject)searchProxy).Name) + "ForceRefresh: Creating new Location cache");
				value = new LocationCache(searchProxy);
				_LocationCaches.Add(((SPPersistedObject)searchProxy).Name, value);
			}
			return value;
		}
	}

	private static string GetLogPrefix(string appName)
	{
		return $"'{appName}', location cache manager: ";
	}
}
