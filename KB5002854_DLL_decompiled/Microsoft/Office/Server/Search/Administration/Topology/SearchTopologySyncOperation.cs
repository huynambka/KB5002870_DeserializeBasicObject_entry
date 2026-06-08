using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration.Topology;

internal sealed class SearchTopologySyncOperation : SearchTopologyOperation
{
	public SearchTopologySyncOperation(ISearchTopology topology, string hostname)
		: base(topology, ResolveHostnameForSync(hostname, topology), JobOperationType.TopologySynchronization)
	{
	}

	public SearchTopologySyncOperation()
	{
	}

	public override bool TryCreateJob(SearchServiceApplication application, out SearchTopologyMainJobDefinition job)
	{
		SearchTopology topology = (SearchTopology)application.GetTopology(base.TopologyId);
		SPServer server = ((IEnumerable<SPServer>)SPFarm.Local.Servers).First((SPServer s) => s.Address.Equals(base.Hostname, StringComparison.OrdinalIgnoreCase));
		return SearchTopologyMainJobDefinition.TryCreate<SearchTopologyMainSynchronizationJob>(application, server, topology, this, out job);
	}

	public override SearchTopologyOperation CloneWithNewIdentifiedHost(SearchServiceApplication application)
	{
		SearchTopology topology = (SearchTopology)application.GetTopology(base.TopologyId);
		return new SearchTopologySyncOperation(topology, string.Empty);
	}

	private static string ResolveHostnameForSync(string hostname, ISearchTopology topology)
	{
		if (!string.IsNullOrWhiteSpace(hostname) || topology.ComponentCount != 0)
		{
			return hostname;
		}
		return SPServer.Local.Address;
	}
}
