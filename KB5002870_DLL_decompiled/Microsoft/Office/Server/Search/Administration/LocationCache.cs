using System;
using System.Threading;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class LocationCache
{
	private SearchServiceApplication _SearchApp;

	private FederationDatabase _FederationDatabase;

	private SearchServiceApplicationProxy _SearchAdmin;

	private object _RefreshLock;

	private bool _NeedsRefresh;

	private static readonly uint MinutesBetweenCleanings = 180u;

	private uint _LastRefreshTick;

	private SPAsyncCache<Guid, LocationConfigurationCollection> _LocationConfigurationsCache;

	private SqlSession _SqlSession;

	private object RefreshLock
	{
		get
		{
			if (_RefreshLock == null)
			{
				object value = new object();
				Interlocked.CompareExchange(ref _RefreshLock, value, null);
			}
			return _RefreshLock;
		}
	}

	internal LocationConfigurationCollection LocationConfigurations
	{
		get
		{
			if (_LocationConfigurationsCache == null)
			{
				ULS.SendTraceTag(1719022189u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, LogPrefix + " LocationConfigurationsCache is null so returning null.");
				return null;
			}
			if (AccessingRemoteFarm)
			{
				return _LocationConfigurationsCache.GetValue(((SPPersistedObject)_SearchAdmin).Id, asynchronous: true);
			}
			return _LocationConfigurationsCache.GetValue(((SPPersistedObject)_SearchApp).Id, asynchronous: true);
		}
	}

	internal bool NeedsRefresh
	{
		get
		{
			return _NeedsRefresh;
		}
		set
		{
			_NeedsRefresh = value;
		}
	}

	private SqlSession Sql
	{
		get
		{
			if (_SqlSession == null && (SPPersistedObject)(object)_SearchApp != (SPPersistedObject)null)
			{
				_SqlSession = new SqlSession(_SearchApp.SearchAdminDatabaseConnectionString);
			}
			return _SqlSession;
		}
	}

	private bool AccessingRemoteFarm => (SPPersistedObject)null != (SPPersistedObject)(object)_SearchAdmin;

	private string LogPrefix => GetLogPrefix(((SPPersistedObject)(object)_SearchAdmin != (SPPersistedObject)null) ? ((SPPersistedObject)_SearchAdmin).Name : (((SPPersistedObject)(object)_SearchApp != (SPPersistedObject)null) ? ((SPPersistedObject)_SearchApp).DisplayName : "null"));

	internal LocationCache(SearchServiceApplication searchApp)
	{
		if ((SPPersistedObject)(object)searchApp == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("searchApp");
		}
		_SearchApp = searchApp;
		_FederationDatabase = new FederationDatabase(searchApp);
		InitializeAsyncCache();
	}

	internal LocationCache(SearchServiceApplicationProxy searchAdmin)
	{
		if ((SPPersistedObject)(object)searchAdmin == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("searchAdmin");
		}
		_SearchAdmin = searchAdmin;
		InitializeAsyncCache();
	}

	private void InitializeAsyncCache()
	{
		_LocationConfigurationsCache = new SPAsyncCache<Guid, LocationConfigurationCollection>("Location Configuration Cache", RefreshCache);
		_LocationConfigurationsCache.CacheDuration = new TimeSpan(0, 2, 0);
		if (AccessingRemoteFarm)
		{
			_LocationConfigurationsCache.GetValue(((SPPersistedObject)_SearchAdmin).Id, asynchronous: false);
		}
		else
		{
			_LocationConfigurationsCache.GetValue(((SPPersistedObject)_SearchApp).Id, asynchronous: false);
		}
	}

	private LocationConfigurationCollection RefreshCache(Guid key)
	{
		if ((AccessingRemoteFarm && ((SPPersistedObject)_SearchAdmin).Id.Equals(key)) || (!AccessingRemoteFarm && ((SPPersistedObject)_SearchApp).Id.Equals(key)))
		{
			lock (RefreshLock)
			{
				ULS.SendTraceTag(1719022184u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, LogPrefix + " Refreshing location cache");
				LocationConfigurationCollection locationConfigurationCollection = _LocationConfigurationsCache.PeekValue(key);
				CheckForTimeout();
				if (!NeedsRefresh && locationConfigurationCollection != null)
				{
					CheckForUpdates(locationConfigurationCollection.LastUpdate);
				}
				else if (locationConfigurationCollection == null)
				{
					NeedsRefresh = true;
				}
				if (!NeedsRefresh)
				{
					ULS.SendTraceTag(1719022185u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, LogPrefix + " Didnt need an update. Is cachedLocConfigCollection null: {0}", locationConfigurationCollection == null);
					return locationConfigurationCollection;
				}
				LocationConfigurationCollection locationConfigurationCollection2 = FetchLocationConfigurationData();
				if (locationConfigurationCollection2 == null)
				{
					return locationConfigurationCollection;
				}
				return locationConfigurationCollection2;
			}
		}
		return null;
	}

	private void CheckForUpdates(long lastUpdateFromCache)
	{
		try
		{
			ULS.SendTraceTag(1719022186u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, LogPrefix + "polling for location changes since last update: {0}", lastUpdateFromCache);
			long newUpdateStamp = ((!AccessingRemoteFarm) ? _FederationDatabase.GetLastLocationConfigurationUpdate(lastUpdateFromCache) : _SearchAdmin.GetLastLocationConfigurationUpdate(lastUpdateFromCache));
			if (CheckIfNewUpdatesOccured(newUpdateStamp, lastUpdateFromCache))
			{
				_NeedsRefresh = true;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1719022187u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, LogPrefix + "Exception while checking for updates. StackTrace: {0}", ex.ToString());
		}
	}

	private LocationConfigurationCollection FetchLocationConfigurationData()
	{
		try
		{
			LocationConfigurationCollection result = ((!AccessingRemoteFarm) ? new LocationConfigurationCollection(_SearchApp) : new LocationConfigurationCollection(_SearchAdmin));
			_NeedsRefresh = false;
			_LastRefreshTick = (uint)Environment.TickCount;
			return result;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1719022188u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, LogPrefix + "Exception while fetching location configuration data. StackTrace: {0}", ex.ToString());
		}
		return null;
	}

	private bool CheckIfNewUpdatesOccured(long newUpdateStamp, long oldUpdateStamp)
	{
		long num = long.MaxValue - newUpdateStamp;
		long num2 = long.MaxValue - oldUpdateStamp;
		if (num > num2)
		{
			return true;
		}
		if (newUpdateStamp > oldUpdateStamp)
		{
			return true;
		}
		return false;
	}

	private void CheckForTimeout()
	{
		uint lastRefreshTick = _LastRefreshTick;
		if (SecondsSinceTick(lastRefreshTick) > MinutesBetweenCleanings * 60)
		{
			ULS.SendTraceTag(1684826418u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, LogPrefix + "Causing a refresh because of timeout. Last refresh tick: {0}, Second since: {1}", _LastRefreshTick.ToString(), SecondsSinceTick(lastRefreshTick).ToString());
			NeedsRefresh = true;
			_LastRefreshTick = (uint)Environment.TickCount;
		}
	}

	private static string GetLogPrefix(string appName)
	{
		return $"'{appName}', location cache: ";
	}

	private static uint SecondsSinceTick(uint tick)
	{
		uint tickCount = (uint)Environment.TickCount;
		uint num = tickCount - tick;
		return num / 1000;
	}
}
