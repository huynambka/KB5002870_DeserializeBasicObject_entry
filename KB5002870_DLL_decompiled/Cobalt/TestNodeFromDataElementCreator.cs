using System.Linq;
using Cobalt.Base.Graphing;

namespace Cobalt;

public class TestNodeFromDataElementCreator : TopologyCreator.NodeFromDataElementCreator
{
	private readonly TestDataElement _dataElement;

	private readonly TestDataElementNode _node;

	public override DataElementGraphNode Node => _node;

	public TestNodeFromDataElementCreator(TestDataElement dataElement)
		: base(dataElement)
	{
		_dataElement = dataElement;
		_node = new TestDataElementNode(dataElement.DataElementGraphNodeId)
		{
			Text = dataElement.Text
		};
	}

	protected override void OnFinish(PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.NodeGetter nodeGetter)
	{
		foreach (DataElementGraphNode item in _dataElement.References.Select(nodeGetter.GetNode))
		{
			_node.AddChild(item);
		}
	}
}
