using Cobalt.Base.Graphing;

namespace Cobalt;

public class ObjectGraphDepthFirst : DepthFirstTraverser<ObjectNode>
{
	public ObjectGraphDepthFirst(CellNode root, bool onlyDirtyTopology = false)
		: base((GraphIterator<ObjectNode>)new ObjectGraphIterator(root, onlyDirtyTopology), rootTraversalAtIteratorPosition: false)
	{
	}

	public ObjectGraphDepthFirst(ObjectNode root, bool onlyDirtyTopology = false)
		: base((GraphIterator<ObjectNode>)new ObjectGraphIterator(root, onlyDirtyTopology), rootTraversalAtIteratorPosition: false)
	{
	}
}
