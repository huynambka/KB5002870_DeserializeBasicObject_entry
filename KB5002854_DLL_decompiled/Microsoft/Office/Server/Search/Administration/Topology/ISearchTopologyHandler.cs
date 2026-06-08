using System;
using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Administration.Topology;

internal interface ISearchTopologyHandler
{
	Type ComponentType { get; }

	string ConstellationName { get; }

	void Validate(SearchTopology previousTopology, SearchTopology newTopology);

	bool AddComponent(Component component);

	bool RemoveComponent(Component component);

	IEnumerable<Component> GetComponents();

	void ReadyComponents(IEnumerable<Component> components);

	void RedistributeData(SearchTopology previousTopology, SearchTopology newTopology);

	void ActivateTopology(SearchTopology topology);
}
