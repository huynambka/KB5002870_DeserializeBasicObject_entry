using Cobalt.Base.Graphing;

namespace Cobalt.CellStorage;

public class IndexNodeCreatorFromStorageIndex : TopologyCreator.NodeCreator
{
	private readonly IndexNode _indexNode;

	private readonly StorageIndex _storageIndex;

	public override DataElementGraphNode Node => _indexNode;

	public IndexNodeCreatorFromStorageIndex(DataElementGraphUpdate update, DataElementGraphNodeId id, StorageIndex storageIndex)
	{
		_indexNode = CellDataElementGraph.CreateIndexNode(update, id);
		_storageIndex = storageIndex;
	}

	public override void RequestChildren(TopologyCreator.ChildRequestor childRequestor)
	{
		foreach (IndexNodeEdge item in _storageIndex.GetEdgesEnumeration(_indexNode.Id))
		{
			childRequestor.RequestChild(item.TargetNodeId);
		}
	}

	protected override void OnFinish(PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.NodeGetter nodeGetter)
	{
		foreach (IndexNodeEdge item in _storageIndex.GetEdgesEnumeration(_indexNode.Id))
		{
			_indexNode.SetChild(item.EdgeId, nodeGetter.GetNode<DataElementNode>(item.TargetNodeId));
		}
	}
}
