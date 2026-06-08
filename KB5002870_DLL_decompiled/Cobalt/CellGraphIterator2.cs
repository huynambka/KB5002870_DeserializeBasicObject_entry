using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base.Graphing;

namespace Cobalt;

public class CellGraphIterator2 : GraphIterator<CellGraphNode>
{
	public static CellGraphIterator2 Create(CellGraphNode root, bool onlyDirtyTopology, bool onlyLoaded = false)
	{
		if (onlyDirtyTopology)
		{
			return new CellGraphIterator2((CellGraphNode node) => node.ChildrenNoLoad.Where((CellGraphNode n) => n.IsTopologyDirty), null, root);
		}
		if (onlyLoaded)
		{
			return new CellGraphIterator2((CellGraphNode node) => node.ChildrenNoLoad, delegate(CellGraphNode parent, CellGraphNode child)
			{
				parent.ChildList.Remove(child);
			}, root);
		}
		return new CellGraphIterator2((CellGraphNode node) => node.ChildList, delegate(CellGraphNode parent, CellGraphNode child)
		{
			parent.ChildList.Remove(child);
		}, root);
	}

	private CellGraphIterator2(Func<CellGraphNode, IEnumerable<CellGraphNode>> getChildrenOfNode, Action<CellGraphNode, CellGraphNode> disconnectChild, CellGraphNode root, bool iterateAllPaths = false)
		: base(getChildrenOfNode, disconnectChild, root, iterateAllPaths, includeFirstCycleNode: false)
	{
	}

	private CellGraphIterator2(Func<CellGraphNode, IEnumerable<CellGraphNode>> getChildrenOfNode, Action<CellGraphNode, CellGraphNode> disconnectChild, IEnumerable<CellGraphNode> roots, bool iterateAllPaths = false)
		: base(getChildrenOfNode, disconnectChild, roots, iterateAllPaths, includeFirstCycleNode: false)
	{
	}
}
