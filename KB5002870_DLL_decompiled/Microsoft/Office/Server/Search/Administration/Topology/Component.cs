using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Server.Search.Administration.Topology;

public abstract class Component : ISearchComponent
{
	internal delegate Dictionary<string, string> PropertyValueProviderDelegate(Guid componentId);

	private string cachedServerName;

	private bool serverNameCacheExpired;

	internal PropertyValueProviderDelegate PropertyValueProvider;

	private bool isPropertyListCached;

	private Dictionary<string, string> propertyMap = new Dictionary<string, string>();

	internal abstract string AdminAgentName { get; }

	public Guid ComponentId { get; internal set; }

	public Guid TopologyId { get; internal set; }

	public Guid ServerId { get; internal set; }

	public string Name { get; internal set; }

	public string ServerName
	{
		get
		{
			if (cachedServerName == null || serverNameCacheExpired)
			{
				SPServer sPServer = SearchAdminUtils.GetSPServer(ServerId);
				cachedServerName = (((SPPersistedObject)(object)sPServer == (SPPersistedObject)null) ? null : ((SPPersistedObject)sPServer).Name);
			}
			serverNameCacheExpired = false;
			return cachedServerName;
		}
		internal set
		{
			SPServer sPServer = SearchAdminUtils.GetSPServer(value);
			if ((SPPersistedObject)(object)sPServer == (SPPersistedObject)null)
			{
				throw new InvalidTopologyException("Could not find a valid server in the farm with server name : " + value);
			}
			ServerId = ((SPPersistedObject)sPServer).Id;
			serverNameCacheExpired = true;
		}
	}

	public bool ExperimentalComponent
	{
		get
		{
			return false;
		}
		set
		{
			if (value)
			{
				throw new InvalidTopologyException("Setting ExperimentalComponent to true is not supported");
			}
		}
	}

	internal Dictionary<string, string> Properties
	{
		get
		{
			lock (propertyMap)
			{
				if (ComponentId != default(Guid) && PropertyValueProvider != null && !isPropertyListCached)
				{
					ULS.SendTraceTag(19416904u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LazyLoading properties for topology id={0}, component id={1}", TopologyId, ComponentId);
					foreach (KeyValuePair<string, string> item in PropertyValueProvider(ComponentId))
					{
						if (propertyMap.ContainsKey(item.Key))
						{
							propertyMap.Remove(item.Key);
						}
						propertyMap.Add(item.Key, item.Value);
					}
					isPropertyListCached = true;
				}
			}
			return propertyMap;
		}
		set
		{
			lock (propertyMap)
			{
				propertyMap = value;
				isPropertyListCached = true;
			}
		}
	}

	protected Component()
	{
	}

	protected Component(string serverName)
		: this()
	{
		SPServer sPServer = SearchAdminUtils.GetSPServer(serverName);
		if ((SPPersistedObject)(object)sPServer == (SPPersistedObject)null)
		{
			throw new InvalidTopologyException("Could not find a valid server in the farm with server name : " + serverName);
		}
		ServerId = ((SPPersistedObject)sPServer).Id;
	}

	protected Component(Guid serverId)
		: this()
	{
		ServerId = serverId;
	}

	public IEnumerable<KeyValuePair<string, string>> GetProperties()
	{
		foreach (KeyValuePair<string, string> property in Properties)
		{
			yield return property;
		}
	}

	internal virtual void Validate()
	{
		if (ServerId == Guid.Empty)
		{
			throw new InvalidTopologyException("A component needs to have a server id set.");
		}
		if (string.IsNullOrWhiteSpace(ServerName))
		{
			ULS.SendTraceTag(22320908u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Component {0} is missing ServerName", Name, ComponentId);
			if (SPKillSwitch.IsActivated(SearchTopology.TolerateOrphanKillSwitch, "6/3/2017", "TWSSBC_StrictComponentValidation"))
			{
				throw new InvalidTopologyException("A component needs to have a server name set.");
			}
		}
		if (string.IsNullOrWhiteSpace(Name))
		{
			throw new InvalidTopologyException("A component needs to have a name set.");
		}
		if (ComponentId == Guid.Empty)
		{
			throw new InvalidTopologyException("A component needs to have a component identifier set.");
		}
		if (TopologyId == Guid.Empty)
		{
			throw new InvalidTopologyException("A component needs to have a topology identifier set.");
		}
		if (!EqualsDeployment(this))
		{
			throw new InvalidTopologyException("Component does not have all deployment properties set to valid values");
		}
	}

	internal Component Clone()
	{
		Component component = (Component)MemberwiseClone();
		component.ComponentId = default(Guid);
		component.TopologyId = default(Guid);
		component.Properties = new Dictionary<string, string>(Properties);
		component.PropertyValueProvider = null;
		return component;
	}

	internal virtual bool EqualsDeployment(Component other)
	{
		if (other.GetType() == GetType() && string.Equals(other.Name, Name))
		{
			return other.ServerId.Equals(ServerId);
		}
		return false;
	}

	public override string ToString()
	{
		return $"{GetType().Name}[{Name}, {ComponentId}] part of {TopologyId} on {ServerName}.";
	}
}
