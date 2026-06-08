using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.ServiceModel;
using System.Threading;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class ConsumerScopeCache
{
	private ScopeCache scopeCache;

	private Guid consumerGuid;

	private Dictionary<int, ScopeInformation> scopesByID;

	private Dictionary<string, ScopeInformation> scopesByName;

	private Dictionary<string, ScopeDisplayGroupInformation> groupsByName;

	private object refreshLock;

	private long lastRefreshTimeStamp;

	private bool needsRefresh = true;

	private bool hasBeenUsed = true;

	private bool errorOnLastRefresh;

	private uint lastRefreshTick;

	private static readonly uint MinutesBetweenRefresh = 15u;

	private object RefreshLock
	{
		get
		{
			if (refreshLock == null)
			{
				object value = new object();
				Interlocked.CompareExchange(ref refreshLock, value, null);
			}
			return refreshLock;
		}
	}

	internal bool NeedsRefresh
	{
		get
		{
			return needsRefresh;
		}
		set
		{
			needsRefresh = value;
		}
	}

	internal bool HasBeenUsed
	{
		get
		{
			return hasBeenUsed;
		}
		set
		{
			hasBeenUsed = value;
		}
	}

	private string LogPrefix => string.Format("'{0}', consumer scope cache '{1}': ", scopeCache.ScopesManager.SearchApplicationDisplayName, consumerGuid.ToString("D"));

	internal ConsumerScopeCache(ScopeCache scopeCache, Guid consumerGuid)
	{
		this.scopeCache = scopeCache;
		this.consumerGuid = consumerGuid;
		ULS.SendTraceTag(1684877684u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, LogPrefix + "creating");
	}

	internal bool TryGetScope(string name, out ScopeInformation scope)
	{
		hasBeenUsed = true;
		EnsureFresh();
		if (scopesByName == null)
		{
			scope = null;
			return false;
		}
		return scopesByName.TryGetValue(name, out scope);
	}

	internal bool TryGetScope(int id, out ScopeInformation scope)
	{
		hasBeenUsed = true;
		EnsureFresh();
		return scopesByID.TryGetValue(id, out scope);
	}

	internal IEnumerable<ScopeInformation> GetScopes()
	{
		hasBeenUsed = true;
		EnsureFresh();
		Dictionary<int, ScopeInformation> dictionary = scopesByID;
		ScopeInformation[] array = new ScopeInformation[dictionary.Count];
		dictionary.Values.CopyTo(array, 0);
		return array;
	}

	internal bool TryGetScopeDisplayGroup(string name, out ScopeDisplayGroupInformation group)
	{
		hasBeenUsed = true;
		EnsureFresh();
		return groupsByName.TryGetValue(name, out group);
	}

	internal void EnsureFresh()
	{
		if (!NeedsRefresh)
		{
			return;
		}
		IEnumerable<ScopeInformation> sharedScopes = null;
		if (consumerGuid != Guid.Empty)
		{
			sharedScopes = scopeCache.GetSharedScopes();
		}
		lock (RefreshLock)
		{
			if (NeedsRefresh && (!errorOnLastRefresh || SecondsSinceTick(lastRefreshTick) > MinutesBetweenRefresh * 60))
			{
				Refresh(sharedScopes);
			}
		}
	}

	private void Refresh(IEnumerable<ScopeInformation> sharedScopes)
	{
		ULS.SendTraceTag(1684877685u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, LogPrefix + "refreshing (current change ID {0})", lastRefreshTimeStamp.ToString(CultureInfo.InvariantCulture));
		try
		{
			Dictionary<int, ScopeInformation> dictionary = new Dictionary<int, ScopeInformation>();
			if (consumerGuid != Guid.Empty && sharedScopes != null)
			{
				foreach (ScopeInformation sharedScope in sharedScopes)
				{
					dictionary.Add(sharedScope.ID, sharedScope);
				}
			}
			Dictionary<int, ScopeInformation> dictionary2 = new Dictionary<int, ScopeInformation>();
			Dictionary<string, ScopeInformation> dictionary3 = new Dictionary<string, ScopeInformation>(StringComparer.OrdinalIgnoreCase);
			Dictionary<int, ScopeDisplayGroupInformation> dictionary4 = new Dictionary<int, ScopeDisplayGroupInformation>();
			Dictionary<string, ScopeDisplayGroupInformation> dictionary5 = new Dictionary<string, ScopeDisplayGroupInformation>(StringComparer.OrdinalIgnoreCase);
			string consumerName = ((!(consumerGuid == Guid.Empty)) ? consumerGuid.ToString("D", CultureInfo.InvariantCulture) : "shared");
			ConsumerInfo consumerInformation = scopeCache.ScopesManager.GetConsumerInformation(consumerName);
			foreach (ScopeInfo consumerScope in consumerInformation.ConsumerScopes)
			{
				ScopeInformation scopeInformation = new ScopeInformation(consumerScope.Id, consumerScope.Name, consumerScope.Description, consumerScope.AlternateResultsPage, consumerScope.CompilationState, consumerScope.Filter);
				ULS.SendTraceTag(1684877686u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, LogPrefix + "adding scope '{0}' ({1})", scopeInformation.Name, scopeInformation.IsReady ? "ready" : "not ready");
				dictionary2.Add(scopeInformation.ID, scopeInformation);
				dictionary3.Add(scopeInformation.Name, scopeInformation);
				scopeCache.ScopesManager.AllScopes.RemoveById(scopeInformation.ID);
			}
			foreach (DisplayGroupInfo consumerDisplayGroup in consumerInformation.ConsumerDisplayGroups)
			{
				ScopeDisplayGroupInformation scopeDisplayGroupInformation = new ScopeDisplayGroupInformation(consumerDisplayGroup.Name, consumerDisplayGroup.DefaultScopeID);
				ULS.SendTraceTag(1684877687u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, LogPrefix + "adding group '{0}' (default {1})", scopeDisplayGroupInformation.Name, (scopeDisplayGroupInformation.DefaultScope == null) ? "null" : ("'" + scopeDisplayGroupInformation.DefaultScope.Name + "'"));
				dictionary5.Add(scopeDisplayGroupInformation.Name, scopeDisplayGroupInformation);
				dictionary4.Add(consumerDisplayGroup.Id, scopeDisplayGroupInformation);
			}
			foreach (DisplayGroupMembership displayGroupMembership in consumerInformation.DisplayGroupMemberships)
			{
				if (!dictionary4.TryGetValue(displayGroupMembership.DisplayGroupId, out var value))
				{
					continue;
				}
				int scopeId = displayGroupMembership.ScopeId;
				if (dictionary2.TryGetValue(scopeId, out var value2) || dictionary.TryGetValue(scopeId, out value2))
				{
					if (SearchHelper.IsSearchSKU && scopeId == 0)
					{
						ULS.SendTraceTag(1684877688u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, LogPrefix + "Not adding scope for group because this is the Search SKU");
						continue;
					}
					ULS.SendTraceTag(1684877689u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, LogPrefix + "adding scope to group");
					value.Add(value2);
				}
			}
			lastRefreshTimeStamp = consumerInformation.LastRefreshTimeStamp;
			scopesByID = dictionary2;
			scopesByName = dictionary3;
			groupsByName = dictionary5;
			errorOnLastRefresh = false;
			needsRefresh = false;
		}
		catch (CommunicationException ex)
		{
			ULS.SendTraceTag(1684877690u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, LogPrefix + "Error refreshing consumerscopecache: {0}'", ex.ToString());
			errorOnLastRefresh = true;
		}
		lastRefreshTick = (uint)Environment.TickCount;
	}

	private static uint SecondsSinceTick(uint tick)
	{
		uint tickCount = (uint)Environment.TickCount;
		uint num = tickCount - tick;
		return num / 1000;
	}
}
