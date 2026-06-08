using System.Collections.Generic;
using System.Linq;
using Cobalt.Base.Graphing;

namespace Cobalt;

public sealed class DataElementGraphUpdate : PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.PersistedGraphUpdateUsingLoadRevert
{
	public DataElementGraphNew Graph { get; private set; }

	public DataElementGraphStoreUpdate StoreUpdate { get; private set; }

	public ExtendedGuid.Allocator GuidAllocator => StoreUpdate.GuidAllocator;

	public DataElementGraphUpdate(DataElementGraphNew graph, DataElementGraphStoreUpdate dataElementGraphStoreUpdate)
		: base((PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>)graph)
	{
		Graph = graph;
		StoreUpdate = dataElementGraphStoreUpdate;
	}

	protected override void OnBeforeCommit(object commitArgs, IEnumerable<ValueTuple<DataElementGraphNode, DirtyReason>> nodes, IDictionary<SingleRootId, DataElementGraphNode> updatedRoots)
	{
		DataElementNode[] array = (from x in nodes.Select((ValueTuple<DataElementGraphNode, DirtyReason> x) => x.Item1).OfType<DataElementNode>()
			where x.IsUnderConstruction
			select x).ToArray();
		foreach (DataElementNode dataElementNode in array)
		{
			dataElementNode.FinishConstruction();
		}
		foreach (ValueTuple<DataElementGraphNode, DirtyReason> node in nodes)
		{
			node.Item1.ValidateForCommit();
		}
		base.OnBeforeCommit(commitArgs, nodes, updatedRoots);
	}

	protected override void OnPerformCommit(object commitArgs, IEnumerable<ValueTuple<DataElementGraphNode, DirtyReason>> nodes, IDictionary<SingleRootId, DataElementGraphNode> updatedRoots)
	{
		DataElementGraphNode value;
		DataElementGraphStoreUpdate.RootUpdate rootUpdate = ((!updatedRoots.TryGetValue(default(SingleRootId), out value)) ? DataElementGraphStoreUpdate.RootUpdate.NoUpdate : new DataElementGraphStoreUpdate.RootUpdate(value));
		StoreUpdate.Commit(Graph, commitArgs, rootUpdate, GetNodeCommitInfos(nodes));
	}

	private IEnumerable<DataElementGraphStoreUpdate.NodeCommitInfo> GetNodeCommitInfos(IEnumerable<ValueTuple<DataElementGraphNode, DirtyReason>> nodes)
	{
		foreach (ValueTuple<DataElementGraphNode, DirtyReason> tuple in nodes)
		{
			int previousRefCount = PreviousRefCount(tuple.Item1);
			if (tuple.Item1.RefCount != 0 || previousRefCount != 0)
			{
				yield return new DataElementGraphStoreUpdate.NodeCommitInfo(tuple.Item1, previousRefCount);
			}
		}
	}
}
