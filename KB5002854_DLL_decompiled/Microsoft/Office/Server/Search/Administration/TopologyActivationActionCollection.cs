using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class TopologyActivationActionCollection : UpdatableCollection<int, TopologyActivationAction>
{
	private Guid topologyId;

	private SearchServiceApplication application;

	private Dictionary<string, TopologyActivationAction> actionsByName;

	internal SearchServiceApplication SearchApplication => application;

	public TopologyActivationAction this[string name]
	{
		get
		{
			EnsureRefresh();
			return actionsByName[name];
		}
	}

	internal TopologyActivationActionCollection(SearchServiceApplication application, Guid topologyId)
	{
		this.application = application;
		this.topologyId = topologyId;
	}

	public bool Contains(string name)
	{
		EnsureRefresh();
		return actionsByName.ContainsKey(name);
	}

	public bool TryGetValue(string name, out TopologyActivationAction value)
	{
		return actionsByName.TryGetValue(name, out value);
	}

	public TopologyActivationAction Create(string name)
	{
		SearchApi.TopologyActivationActionInfo source = application.SettingsSearchApi.CreateTopologyActivationAction(name, topologyId);
		TopologyActivationAction topologyActivationAction = new TopologyActivationAction(this, source);
		values.Add(topologyActivationAction.Id, topologyActivationAction);
		actionsByName.Add(topologyActivationAction.Name, topologyActivationAction);
		return topologyActivationAction;
	}

	public TopologyActivationAction EnsureAction(string name)
	{
		EnsureRefresh();
		if (TryGetValue(name, out var value))
		{
			return value;
		}
		return Create(name);
	}

	public void DeleteAll()
	{
		application.SettingsSearchApi.DeleteTopologyActivationActions(topologyId);
		values = new Dictionary<int, TopologyActivationAction>();
		actionsByName = new Dictionary<string, TopologyActivationAction>();
	}

	protected override void Refresh()
	{
		Dictionary<int, TopologyActivationAction> dictionary = new Dictionary<int, TopologyActivationAction>();
		Dictionary<string, TopologyActivationAction> dictionary2 = new Dictionary<string, TopologyActivationAction>();
		foreach (SearchApi.TopologyActivationActionInfo topologyActivationAction in application.SettingsSearchApi.GetTopologyActivationActions(topologyId))
		{
			if (values != null && values.TryGetValue(topologyActivationAction.id, out var value))
			{
				value.Refresh(topologyActivationAction);
			}
			else
			{
				value = new TopologyActivationAction(this, topologyActivationAction);
			}
			dictionary.Add(topologyActivationAction.id, value);
			dictionary2.Add(topologyActivationAction.name, value);
		}
		values = dictionary;
		actionsByName = dictionary2;
	}
}
