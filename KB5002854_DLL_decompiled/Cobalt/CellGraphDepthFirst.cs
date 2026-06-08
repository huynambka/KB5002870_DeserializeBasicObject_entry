using System.Collections.Generic;
using Cobalt.Base.Graphing;

namespace Cobalt;

public class CellGraphDepthFirst : DepthFirstTraverser<CellNode>
{
	private readonly CellGraphIterator _iterator;

	public new CellGraphIterator Iterator => _iterator;

	public CellGraphDepthFirst(RootCellGraphNode root, bool onlyDirtyTopology = false, bool onlyLoaded = false)
		: base((GraphIterator<CellNode>)new CellGraphIterator(root, onlyDirtyTopology, onlyLoaded), rootTraversalAtIteratorPosition: false)
	{
		_iterator = (CellGraphIterator)base.Iterator;
	}

	public CellGraphDepthFirst(CellGraph root, bool onlyDirtyTopology = false, bool onlyLoaded = false)
		: base((GraphIterator<CellNode>)new CellGraphIterator(root, onlyDirtyTopology, onlyLoaded), rootTraversalAtIteratorPosition: false)
	{
		_iterator = (CellGraphIterator)base.Iterator;
	}

	public CellGraphDepthFirst(CellNode root, bool onlyDirtyTopology = false, bool onlyLoaded = false)
		: base((GraphIterator<CellNode>)new CellGraphIterator(root, onlyDirtyTopology, onlyLoaded), rootTraversalAtIteratorPosition: false)
	{
		_iterator = (CellGraphIterator)base.Iterator;
	}

	public CellGraphDepthFirst(IEnumerable<CellNode> roots, bool onlyDirtyTopology = false, bool onlyLoaded = false)
		: base((GraphIterator<CellNode>)new CellGraphIterator(roots, onlyDirtyTopology, onlyLoaded), rootTraversalAtIteratorPosition: false)
	{
		_iterator = (CellGraphIterator)base.Iterator;
	}
}
