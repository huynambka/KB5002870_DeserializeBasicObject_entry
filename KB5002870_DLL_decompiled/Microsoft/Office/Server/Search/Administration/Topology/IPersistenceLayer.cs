using System;
using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Administration.Topology;

internal interface IPersistenceLayer
{
	SearchTopology LoadTopology(Guid topologyId);

	void StoreTopology(SearchTopology topology);

	bool DeleteTopology(SearchTopology searchTopology);

	List<SearchTopology> LoadAllTopologies();

	List<string> LoadAllConstellationNames();

	Component LoadComponent(Guid componentId);

	void StoreComponent(Component component);

	SearchTopology GetActiveTopology();

	List<SearchTopology> GetActiveTopologies();
}
