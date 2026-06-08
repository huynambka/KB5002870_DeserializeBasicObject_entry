using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration.Topology;

internal sealed class SearchTopologyRemovalOperation : SearchTopologyOperation
{
	public SearchTopologyRemovalOperation(ISearchTopology topology, string hostname)
		: base(topology, hostname, JobOperationType.TopologyRemoveAllNodes)
	{
	}

	public SearchTopologyRemovalOperation()
	{
	}

	public override bool TryCreateJob(SearchServiceApplication application, out SearchTopologyMainJobDefinition job)
	{
		SearchTopology topology = (SearchTopology)application.GetTopology(base.TopologyId);
		SPServer server = ((IEnumerable<SPServer>)SPFarm.Local.Servers).First((SPServer s) => s.Address.Equals(base.Hostname, StringComparison.OrdinalIgnoreCase));
		return SearchTopologyMainJobDefinition.TryCreate<SearchTopologyMainRemoveAllNodesJob>(application, server, topology, this, out job);
	}

	public override SearchTopologyOperation CloneWithNewIdentifiedHost(SearchServiceApplication application)
	{
		SearchTopology topology = (SearchTopology)application.GetTopology(base.TopologyId);
		return new SearchTopologyRemovalOperation(topology, string.Empty);
	}
}
