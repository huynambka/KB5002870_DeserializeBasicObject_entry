using System.Linq;
using Cobalt.Base.Graphing;

namespace Cobalt.StreamStorage;

public class CompositeStreamBlobNodeNodeFromDataElementCreator : TopologyCreator.NodeFromDataElementCreator
{
	private readonly CompositeStreamBlobNodeDataElement _dataElement;

	private readonly CompositeStreamBlobNode _node;

	public override DataElementGraphNode Node => _node;

	public CompositeStreamBlobNodeNodeFromDataElementCreator(CompositeStreamBlobNodeDataElement dataElement)
		: base(dataElement)
	{
		_dataElement = dataElement;
		_node = new CompositeStreamBlobNode(dataElement.DataElementGraphNodeId);
		_node.SetLength(dataElement.Length);
	}

	protected override void OnFinish(PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.NodeGetter nodeGetter)
	{
		foreach (DataElementGraphNode item in _dataElement.References.Select(nodeGetter.GetNode))
		{
			_node.AddChild(item);
		}
	}
}
