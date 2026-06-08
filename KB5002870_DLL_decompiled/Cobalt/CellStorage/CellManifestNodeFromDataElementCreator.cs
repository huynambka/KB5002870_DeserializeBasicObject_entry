using Cobalt.Base.Graphing;

namespace Cobalt.CellStorage;

public class CellManifestNodeFromDataElementCreator : TopologyCreator.NodeFromDataElementCreator
{
	private readonly CellManifest _cellManifest;

	private readonly CellManifestNode _node;

	public override DataElementGraphNode Node => _node;

	public CellManifestNodeFromDataElementCreator(CellManifest cellManifest)
		: base(cellManifest)
	{
		_cellManifest = cellManifest;
		_node = new CellManifestNode(cellManifest.DataElementGraphNodeId);
	}

	protected override void OnFinish(PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.NodeGetter nodeGetter)
	{
		_node.Revision = (_cellManifest.CurrentRevisionId.IsNil ? null : nodeGetter.GetNode<RevisionNode>(new DataElementGraphNodeId(_cellManifest.CurrentRevisionId)));
	}
}
