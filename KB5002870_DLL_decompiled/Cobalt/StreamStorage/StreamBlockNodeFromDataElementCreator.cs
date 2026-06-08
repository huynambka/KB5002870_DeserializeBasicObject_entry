using Cobalt.Base.Graphing;

namespace Cobalt.StreamStorage;

public class StreamBlockNodeFromDataElementCreator : TopologyCreator.NodeFromDataElementCreator
{
	private readonly DataStreamBlobNode _node;

	public override DataElementGraphNode Node => _node;

	public StreamBlockNodeFromDataElementCreator(StreamBlockDataElement dataElement)
		: base(dataElement)
	{
		_node = new DataStreamBlobNodeUsingAtom(dataElement, 0);
	}

	protected override void OnFinish(PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.NodeGetter nodeGetter)
	{
	}
}
