using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class ScopeCache
{
	private Dictionary<Guid, ConsumerScopeCache> consumersByGuid = new Dictionary<Guid, ConsumerScopeCache>();

	private long lastChangeTimeStamp;

	private static readonly uint MinutesBetweenCleanings = 180u;

	private uint lastCleanTick;

	private static object cleaningLock = null;

	private ScopesManager scopesManager;

	private static SPAsyncCache<string, ScopeCache> scopeCaches;

	private static ScopesManager requestedScopeCacheManager;

	private static object cacheCreatorLock = null;

	private static object CleaningLock
	{
		get
		{
			if (cleaningLock == null)
			{
				object value = new object();
				Interlocked.CompareExchange(ref cleaningLock, value, null);
			}
			return cleaningLock;
		}
	}

	private static object CacheCreatorLock
	{
		get
		{
			if (cacheCreatorLock == null)
			{
				object value = new object();
				Interlocked.CompareExchange(ref cacheCreatorLock, value, null);
			}
			return cacheCreatorLock;
		}
	}

	public static ScopeCache Current => GetScopeCache(SPServiceContext.Current);

	public ScopesManager ScopesManager => scopesManager;

	private string LogPrefix => GetLogPrefix(scopesManager);

	private ScopeCache(ScopesManager scopesManager)
	{
		this.scopesManager = scopesManager;
		ULS.SendTraceTag(1684877935u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, LogPrefix + "creating");
	}

	private static ScopeCache RefreshScopeCache(string key)
	{
		ScopeCache scopeCache = scopeCaches.PeekValue(key);
		if (scopeCache == null && requestedScopeCacheManager != null)
		{
			return new ScopeCache(requestedScopeCacheManager);
		}
		if (scopeCache == null)
		{
			return scopeCache;
		}
		lock (CleaningLock)
		{
			PollForChanges(scopeCache);
			CleanUpIfNeeded(scopeCache);
			RefreshConsumerCaches(scopeCache);
			return scopeCache;
		}
	}

	private static void EnsureScopeAsyncCache()
	{
		if (scopeCaches == null)
		{
			scopeCaches = new SPAsyncCache<string, ScopeCache>("Scope Caches", RefreshScopeCache);
			scopeCaches.CacheDuration = new TimeSpan(0, 5, 0);
		}
	}

	public static ScopeCache GetScopeCache(SearchServiceApplication searchApplication)
	{
		if ((SPPersistedObject)(object)searchApplication == (SPPersistedObject)null)
		{
			return null;
		}
		ScopesManager scopesManager = new Scopes(searchApplication);
		lock (CacheCreatorLock)
		{
			try
			{
				EnsureScopeAsyncCache();
				requestedScopeCacheManager = scopesManager;
				ScopeCache value = scopeCaches.GetValue(scopesManager.SearchApplicationName, asynchronous: false);
				if (value == null)
				{
					value = scopeCaches.GetValue(scopesManager.SearchApplicationName, asynchronous: true);
				}
				return value;
			}
			finally
			{
				requestedScopeCacheManager = null;
			}
		}
	}

	public static ScopeCache GetScopeCache(SPServiceContext serviceContext)
	{
		if (serviceContext == (SPServiceContext)null)
		{
			return null;
		}
		ScopesManager scopesManager = null;
		try
		{
			scopesManager = new RemoteScopes(serviceContext);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684877936u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Exception while trying to create RemoteScopes. Returning scope cache as null. ex {0}", ex.ToString());
			return null;
		}
		lock (CacheCreatorLock)
		{
			try
			{
				EnsureScopeAsyncCache();
				requestedScopeCacheManager = scopesManager;
				ScopeCache value = scopeCaches.GetValue(scopesManager.SearchApplicationName, asynchronous: false);
				if (value == null)
				{
					value = scopeCaches.GetValue(scopesManager.SearchApplicationName, asynchronous: true);
				}
				return value;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1684877937u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Exception while trying to get scopecache for a given searchapplication. ex {0}", ex2.ToString());
				return null;
			}
			finally
			{
				requestedScopeCacheManager = null;
			}
		}
	}

	public bool TryGetScope(Guid siteGuid, string name, out ScopeInformation scope)
	{
		scope = null;
		ConsumerScopeCache consumerCache = null;
		if (!TryGetConsumerCache(siteGuid, out consumerCache))
		{
			return false;
		}
		bool flag = consumerCache.TryGetScope(name, out scope);
		if (!flag && siteGuid != Guid.Empty)
		{
			flag = TryGetSharedScope(name, out scope);
		}
		if (!flag)
		{
			ULS.SendTraceTag(1684877938u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, LogPrefix + "scope '{0}' (consumer '{1}') was not found; refreshing cache and retrying", name, siteGuid.ToString("D"));
			consumerCache.NeedsRefresh = true;
			flag = consumerCache.TryGetScope(name, out scope);
		}
		if (!flag)
		{
			ULS.SendTraceTag(1684877939u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, LogPrefix + "scope (consumer '{0}') was still not found", siteGuid.ToString("D"));
		}
		return flag;
	}

	public bool TryGetScope(Guid siteGuid, int id, out ScopeInformation scope)
	{
		scope = null;
		ConsumerScopeCache consumerCache = null;
		if (!TryGetConsumerCache(siteGuid, out consumerCache))
		{
			return false;
		}
		bool flag = consumerCache.TryGetScope(id, out scope);
		if (!flag && siteGuid != Guid.Empty)
		{
			flag = TryGetSharedScope(id, out scope);
		}
		if (!flag)
		{
			ULS.SendTraceTag(1684877940u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, LogPrefix + "scope '{0}' (consumer '{1}') was not found", id.ToString(), siteGuid.ToString("D"));
			consumerCache.NeedsRefresh = true;
			flag = consumerCache.TryGetScope(id, out scope);
		}
		if (!flag)
		{
			ULS.SendTraceTag(1684877941u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, LogPrefix + "scope '{0}' (consumer '{1}') was still not found", id.ToString(), siteGuid.ToString("D"));
		}
		return flag;
	}

	public bool TryGetSharedScope(string name, out ScopeInformation scope)
	{
		return TryGetScope(Guid.Empty, name, out scope);
	}

	public bool TryGetSharedScope(int id, out ScopeInformation scope)
	{
		return TryGetScope(Guid.Empty, id, out scope);
	}

	public IEnumerable<ScopeInformation> GetSharedScopes()
	{
		return GetScopes(Guid.Empty);
	}

	public IEnumerable<ScopeInformation> GetScopes(Guid siteGuid)
	{
		ConsumerScopeCache consumerCache = GetConsumerCache(siteGuid);
		return consumerCache.GetScopes();
	}

	public bool TryGetScopeDisplayGroup(Guid siteGuid, string name, out ScopeDisplayGroupInformation group)
	{
		group = null;
		ConsumerScopeCache consumerCache = null;
		if (!TryGetConsumerCache(siteGuid, out consumerCache))
		{
			return false;
		}
		if (!consumerCache.TryGetScopeDisplayGroup(name, out group))
		{
			ULS.SendTraceTag(1684877942u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, LogPrefix + "group (consumer '{0}') was not found", siteGuid.ToString("D"));
			consumerCache.NeedsRefresh = true;
			return consumerCache.TryGetScopeDisplayGroup(name, out group);
		}
		return true;
	}

	public bool TryGetRelatedSitesScope(Guid webGuid, out ScopeInformation relatedSitesScope)
	{
		relatedSitesScope = null;
		string name = webGuid.ToString("D", CultureInfo.InvariantCulture);
		ConsumerScopeCache consumerCache = null;
		if (!TryGetConsumerCache(webGuid, out consumerCache))
		{
			return false;
		}
		return consumerCache.TryGetScope(name, out relatedSitesScope);
	}

	private static void PollForChanges(ScopeCache scopeCache)
	{
		ULS.SendTraceTag(1684877943u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, scopeCache.LogPrefix + "polling for changed consumers since change ID {0}", scopeCache.lastChangeTimeStamp.ToString(CultureInfo.InvariantCulture));
		IList<string> consumerChanges = scopeCache.ScopesManager.GetConsumerChanges(ref scopeCache.lastChangeTimeStamp);
		foreach (string item in consumerChanges)
		{
			Guid guid = ((!(item == "shared")) ? new Guid(item) : Guid.Empty);
			if (scopeCache.consumersByGuid.TryGetValue(guid, out var value))
			{
				ULS.SendTraceTag(1684877944u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, scopeCache.LogPrefix + "consumer '{0}' needs refresh", guid.ToString("D"));
				value.NeedsRefresh = true;
			}
			if (!(guid == Guid.Empty))
			{
				continue;
			}
			foreach (ConsumerScopeCache value2 in scopeCache.consumersByGuid.Values)
			{
				value2.NeedsRefresh = true;
			}
		}
	}

	private static void RefreshConsumerCaches(ScopeCache scopeCache)
	{
		foreach (ConsumerScopeCache value in scopeCache.consumersByGuid.Values)
		{
			value.EnsureFresh();
		}
	}

	private static void CleanUpIfNeeded(ScopeCache scopeCache)
	{
		uint tick = scopeCache.lastCleanTick;
		if (SecondsSinceTick(tick) <= MinutesBetweenCleanings * 60)
		{
			return;
		}
		ULS.SendTraceTag(1684877945u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, scopeCache.LogPrefix + "removing unused consumer caches");
		List<Guid> list = new List<Guid>();
		foreach (KeyValuePair<Guid, ConsumerScopeCache> item in scopeCache.consumersByGuid)
		{
			if (item.Value.HasBeenUsed)
			{
				continue;
			}
			list.Add(item.Key);
			foreach (ScopeInformation scope in item.Value.GetScopes())
			{
				scopeCache.ScopesManager.AllScopes.RemoveById(scope.ID);
			}
		}
		foreach (Guid item2 in list)
		{
			ULS.SendTraceTag(1684877946u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, scopeCache.LogPrefix + "removing consumer cache for '{0}'", item2.ToString("D"));
			scopeCache.consumersByGuid.Remove(item2);
		}
		foreach (ConsumerScopeCache value in scopeCache.consumersByGuid.Values)
		{
			value.HasBeenUsed = false;
		}
		scopeCache.lastCleanTick = (uint)Environment.TickCount;
	}

	private static uint SecondsSinceTick(uint tick)
	{
		uint tickCount = (uint)Environment.TickCount;
		uint num = tickCount - tick;
		return num / 1000;
	}

	private ConsumerScopeCache GetConsumerCache(Guid consumerGuid)
	{
		if (consumerGuid != Guid.Empty)
		{
			scopesManager.Consumers.EnsureRegistered(consumerGuid.ToString("D", CultureInfo.InvariantCulture));
		}
		ConsumerScopeCache value;
		lock (CleaningLock)
		{
			if (!consumersByGuid.TryGetValue(consumerGuid, out value))
			{
				value = new ConsumerScopeCache(this, consumerGuid);
				consumersByGuid.Add(consumerGuid, value);
			}
		}
		return value;
	}

	public bool TryGetConsumerCache(Guid consumerGuid, out ConsumerScopeCache consumerCache)
	{
		consumerCache = null;
		try
		{
			consumerCache = GetConsumerCache(consumerGuid);
			return true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1855768u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Getting ConsumerScopeCache failed: {0}", ex);
		}
		return false;
	}

	private static string GetLogPrefix(ScopesManager scopesManager)
	{
		return $"'{scopesManager.SearchApplicationName}', scope cache: ";
	}
}
