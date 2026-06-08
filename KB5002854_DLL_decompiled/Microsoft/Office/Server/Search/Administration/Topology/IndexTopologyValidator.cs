using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.SearchCore.Admin;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Administration.Topology;

internal class IndexTopologyValidator
{
	private readonly ISearchTopology previousTopology;

	private readonly ISearchTopology newTopology;

	private readonly IIndexControllerManagementAgent agent;

	public IndexTopologyValidator(ISearchTopology previousTopology, ISearchTopology newTopology, IIndexControllerManagementAgent agent)
	{
		this.previousTopology = previousTopology;
		this.newTopology = newTopology;
		this.agent = agent;
	}

	private static bool IsRectangular(ISearchTopology topology)
	{
		Dictionary<int, int> partitionsMap = new Dictionary<int, int>();
		foreach (IndexComponent item in topology.GetComponents().OfType<IndexComponent>())
		{
			if (!partitionsMap.ContainsKey((int)item.IndexPartitionOrdinal))
			{
				partitionsMap.Add((int)item.IndexPartitionOrdinal, 0);
			}
			partitionsMap[(int)item.IndexPartitionOrdinal]++;
		}
		return partitionsMap.All((KeyValuePair<int, int> item) => item.Value == partitionsMap[0]);
	}

	private void ValidateRectangularTopologyChange()
	{
		if (!IsRectangular(previousTopology))
		{
			throw new InvalidTopologyException("It is not possible to repartition a non-rectangular topology");
		}
		if (!IsRectangular(newTopology))
		{
			throw new InvalidTopologyException("It is not possible to repartition the index into a non-rectangular topology");
		}
	}

	private void ValidateNoPartitionsRemoved(IEnumerable<uint> newPartitions)
	{
		foreach (uint newPartition in newPartitions)
		{
			uint partition = newPartition;
			Dictionary<string, Guid> dictionary = (from x in previousTopology.GetComponents().OfType<IndexComponent>()
				where x.IndexPartitionOrdinal == partition
				select x).ToDictionary((IndexComponent x) => x.Name, (IndexComponent x) => x.ServerId);
			Dictionary<string, Guid> dictionary2 = (from x in newTopology.GetComponents().OfType<IndexComponent>()
				where x.IndexPartitionOrdinal == partition
				select x).ToDictionary((IndexComponent x) => x.Name, (IndexComponent x) => x.ServerId);
			if (dictionary.Count > 0 && dictionary2.Count > 0)
			{
				IEnumerable<KeyValuePair<string, Guid>> source = dictionary2.Intersect(dictionary);
				if (!source.Any() && !IsEmptyIndex())
				{
					throw new InvalidTopologyException("Each partition must have at least one index component from the previous topology in the new topology, in the same host. Otherwise this change could cause document loss.");
				}
			}
		}
	}

	private void ValidateRepartitioning(List<uint> newPartitions)
	{
		ULS.SendTraceTag(4216653u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Validating topology change for non-empty index");
		List<uint> source = (from x in previousTopology.GetComponents().OfType<IndexComponent>()
			select x.IndexPartitionOrdinal).Distinct().ToList();
		if (source.Count() > newPartitions.Count() && !IsEmptyIndex())
		{
			throw new InvalidTopologyException("Removing index partitions from a non-empty is not supported.");
		}
		if (source.Count() < newPartitions.Count() && !IsEmptyIndex())
		{
			ValidateRectangularTopologyChange();
		}
		ValidateNoPartitionsRemoved(newPartitions);
	}

	private void ValidateAllPartitionsHaveComponents(List<uint> newPartitions)
	{
		if (newPartitions.Max() + 1 != newPartitions.Count)
		{
			throw new InvalidTopologyException("At least one index partition does not contain any components.");
		}
	}

	public void Validate()
	{
		List<IndexComponent> source = newTopology.GetComponents().OfType<IndexComponent>().ToList();
		List<uint> newPartitions = source.Select((IndexComponent x) => x.IndexPartitionOrdinal).Distinct().ToList();
		ValidateAllPartitionsHaveComponents(newPartitions);
		ValidateRepartitioning(newPartitions);
	}

	private bool IsEmptyIndex()
	{
		return ((IIndexManagement)agent).IndexSystemNames.All((Func<string, bool>)((IIndexRepartitioning)agent).IsEmptyIndex);
	}
}
