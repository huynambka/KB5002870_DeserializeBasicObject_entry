using Cobalt.Base.Graphing;

namespace Cobalt;

public class CellGraphDepthFirst2 : DepthFirstTraverser<CellGraphNode>
{
	public CellGraphDepthFirst2(CellGraphNode root, bool onlyDirtyTopology = false, bool onlyLoaded = false)
		: base((GraphIterator<CellGraphNode>)CellGraphIterator2.Create(root, onlyDirtyTopology, onlyLoaded), rootTraversalAtIteratorPosition: false)
	{
	}
}
