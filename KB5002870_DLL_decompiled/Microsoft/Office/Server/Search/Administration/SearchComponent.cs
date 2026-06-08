using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SearchComponent
{
	internal SearchServiceApplication application;

	private Guid serverId;

	private string serverNameInTable;

	private string name;

	private bool settingsInRegistry;

	private DateTime lastRefresh = DateTime.MinValue;

	private TimeSpan refreshInterval = new TimeSpan(0, 0, 5);

	internal SearchServiceApplication SearchApplication => application;

	internal abstract ComponentRole ComponentRole { get; }

	public string Name => name;

	internal string ServerNameInTable => serverNameInTable;

	public string ServerName
	{
		get
		{
			EnsureRefresh();
			SPServer sPServer = GetSPServer(serverId);
			if ((SPPersistedObject)(object)sPServer == (SPPersistedObject)null)
			{
				return ServerNameInTable;
			}
			return ((SPPersistedObject)sPServer).Name;
		}
	}

	public Guid ServerId
	{
		get
		{
			EnsureRefresh();
			return serverId;
		}
	}

	internal bool SettingsInRegistry
	{
		get
		{
			EnsureRefresh();
			return settingsInRegistry;
		}
	}

	public SearchServiceInstance Server
	{
		get
		{
			EnsureRefresh();
			return GetSearchServiceInstance(serverId);
		}
	}

	internal SearchComponent(SearchServiceApplication application, Guid serverId)
	{
		this.application = application;
		RefreshServerId(serverId);
	}

	internal SearchComponent(SearchServiceApplication application)
	{
		this.application = application;
	}

	protected void RefreshName(string name)
	{
		this.name = name;
	}

	protected void RefreshServerNameInTable(string serverName)
	{
		serverNameInTable = serverName;
	}

	protected void RefreshSettingsInRegistry(bool settingsInRegistry)
	{
		this.settingsInRegistry = settingsInRegistry;
	}

	protected void RefreshServerId(Guid serverid)
	{
		serverId = serverid;
	}

	protected virtual void Refresh()
	{
	}

	protected virtual void EnsureRefresh()
	{
		DateTime now = DateTime.Now;
		if (now - lastRefresh >= refreshInterval)
		{
			lastRefresh = now;
			Refresh();
		}
	}

	internal void ForceRefresh()
	{
		lastRefresh = DateTime.MinValue;
		EnsureRefresh();
	}

	protected void Refreshed()
	{
		lastRefresh = DateTime.Now;
	}

	protected SearchServiceInstance GetSearchServiceInstance(Guid serverid)
	{
		SPServer sPServer = GetSPServer(serverid);
		if ((SPPersistedObject)(object)sPServer == (SPPersistedObject)null)
		{
			return null;
		}
		return ((SPPersistedObjectCollection<SPServiceInstance>)(object)sPServer.ServiceInstances).GetValue<SearchServiceInstance>("");
	}

	protected SPServer GetSPServer(Guid serverid)
	{
		if (serverid == Guid.Empty)
		{
			return null;
		}
		SPServer value = ((SPPersistedObjectCollection<SPServer>)(object)((SPPersistedObject)application).Farm.Servers).GetValue<SPServer>(serverid);
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1717922865u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Unable to find server {0}", serverid);
			return null;
		}
		return value;
	}
}
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SearchComponent<StateType> : SearchComponent
{
	protected StateType state;

	protected StateType desiredState;

	public StateType State
	{
		get
		{
			EnsureRefresh();
			return state;
		}
	}

	public StateType DesiredState
	{
		get
		{
			EnsureRefresh();
			return desiredState;
		}
	}

	internal SearchComponent(SearchServiceApplication application, Guid serverId)
		: base(application, serverId)
	{
	}

	internal SearchComponent(SearchServiceApplication application, Guid serverId, StateType state, StateType desiredState)
		: this(application, serverId)
	{
		RefreshState(state, desiredState);
	}

	protected void RefreshState(StateType state, StateType desiredState)
	{
		this.state = state;
		this.desiredState = desiredState;
	}
}
