using System;
using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Administration.Topology;

internal sealed class PersistenceLayer : IPersistenceLayer
{
	private readonly ISearchServiceApplicationAccessor ssaAccessor;

	public SearchTopologyManager Manager { get; set; }

	public PersistenceLayer(ISearchServiceApplicationAccessor ssaAccessor)
	{
		this.ssaAccessor = ssaAccessor;
	}

	public PersistenceLayer(SearchTopologyManager manager)
		: this(manager.SearchApplicationAccessor)
	{
		Manager = manager;
	}

	public SearchTopology LoadTopology(Guid topologyId)
	{
		return new SearchTopologyDao(Manager).Load(topologyId);
	}

	public SearchTopology GetActiveTopology()
	{
		return new SearchTopologyDao(Manager).LoadActive();
	}

	public List<SearchTopology> GetActiveTopologies()
	{
		return new SearchTopologyDao(Manager).LoadAllActive();
	}

	private void StoreComponents(SearchTopology topology)
	{
		ComponentDao componentDao = new ComponentDao(ssaAccessor);
		List<Component> list = componentDao.LoadAllForParent(topology.TopologyId);
		foreach (Component component in topology.Components)
		{
			component.TopologyId = topology.TopologyId;
			componentDao.Store(component);
			Guid componentId = component.ComponentId;
			list.RemoveAll((Component x) => x.ComponentId == componentId);
		}
		foreach (Component item in list)
		{
			componentDao.Delete(item);
		}
	}

	public void StoreTopology(SearchTopology topology)
	{
		new SearchTopologyDao(Manager).Store(topology);
		StoreComponents(topology);
	}

	public bool DeleteTopology(SearchTopology searchTopology)
	{
		return new SearchTopologyDao(Manager).Delete(searchTopology);
	}

	public List<SearchTopology> LoadAllTopologies()
	{
		return new SearchTopologyDao(Manager).LoadAllForParent(Guid.Empty);
	}

	public List<string> LoadAllConstellationNames()
	{
		return new SearchTopologyDao(Manager).LoadAllConstellationNames();
	}

	public Component LoadComponent(Guid componentId)
	{
		return new ComponentDao(ssaAccessor).Load(componentId);
	}

	public void StoreComponent(Component component)
	{
		new ComponentDao(ssaAccessor).Store(component);
	}
}
