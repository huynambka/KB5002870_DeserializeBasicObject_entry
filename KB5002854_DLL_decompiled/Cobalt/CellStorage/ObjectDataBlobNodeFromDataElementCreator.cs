using System;
using Cobalt.Base.Graphing;

namespace Cobalt.CellStorage;

public class ObjectDataBlobNodeFromDataElementCreator : TopologyCreator.NodeFromDataElementCreator
{
	private readonly ObjectDataBlobNode _node;

	public override DataElementGraphNode Node => _node;

	public ObjectDataBlobNodeFromDataElementCreator(ObjectDataBlob objectDataBlob)
		: base(objectDataBlob)
	{
		if (!(objectDataBlob.State is ObjectDataBlobStateFullData objectDataBlobStateFullData))
		{
			throw new ArgumentException("ObjectDataBlob must contain complete data");
		}
		_node = new ObjectDataBlobNode(objectDataBlob.DataElementGraphNodeId)
		{
			Data = objectDataBlobStateFullData.Data
		};
	}

	protected override void OnFinish(PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.NodeGetter nodeGetter)
	{
	}
}
