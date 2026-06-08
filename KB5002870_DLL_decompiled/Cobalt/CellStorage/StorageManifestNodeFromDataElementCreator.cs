using System.Collections.Generic;
using Cobalt.Base.Graphing;

namespace Cobalt.CellStorage;

public class StorageManifestNodeFromDataElementCreator : TopologyCreator.NodeFromDataElementCreator
{
	private readonly StorageManifest _storageManifest;

	private readonly StorageManifestNode _node;

	public override DataElementGraphNode Node => _node;

	public StorageManifestNodeFromDataElementCreator(StorageManifest storageManifest)
		: base(storageManifest)
	{
		_storageManifest = storageManifest;
		_node = new StorageManifestNode(storageManifest.DataElementGraphNodeId)
		{
			SchemaId = storageManifest.SchemaId
		};
	}

	protected override void OnFinish(PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.NodeGetter nodeGetter)
	{
		foreach (KeyValuePair<RootId, CellId> rootCell in _storageManifest.RootCells)
		{
			_node.AddRootCell(rootCell.Key, nodeGetter.GetNode<CellNodeX>(new DataElementGraphNodeId(rootCell.Value)));
		}
	}
}
