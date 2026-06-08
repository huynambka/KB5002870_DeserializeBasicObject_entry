using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base.Graphing;

namespace Cobalt;

public class CellGraphIterator : GraphIterator<CellNode>
{
	public CellId CurrentCellId
	{
		get
		{
			if (base.CurrentNode == null)
			{
				return CellId.Nil;
			}
			return base.CurrentNode.CellId;
		}
	}

	public CellId ParentCellId => base.ParentNode?.CellId ?? CellId.Nil;

	public CellGraphIterator(RootCellGraphNode root, bool onlyDirtyTopology = false, bool onlyLoaded = false)
		: base((Func<CellNode, IEnumerable<CellNode>>)((CellNode node) => GetCellChildren(node, onlyDirtyTopology, onlyLoaded)), (Action<CellNode, CellNode>)null, root.Children.Cast<CellNode>(), iterateAllPaths: false, includeFirstCycleNode: false)
	{
	}

	public CellGraphIterator(CellGraph root, bool onlyDirtyTopology = false, bool onlyLoaded = false)
		: base((Func<CellNode, IEnumerable<CellNode>>)((CellNode node) => GetCellChildren(node, onlyDirtyTopology, onlyLoaded)), (Action<CellNode, CellNode>)null, root.Root.Children.Cast<CellNode>(), iterateAllPaths: false, includeFirstCycleNode: false)
	{
	}

	public CellGraphIterator(CellNode root, bool onlyDirtyTopology = false, bool onlyLoaded = false)
		: base((Func<CellNode, IEnumerable<CellNode>>)((CellNode node) => GetCellChildren(node, onlyDirtyTopology, onlyLoaded)), (Action<CellNode, CellNode>)null, root, iterateAllPaths: false, includeFirstCycleNode: false)
	{
	}

	public CellGraphIterator(IEnumerable<CellNode> roots, bool onlyDirtyTopology = false, bool onlyLoaded = false)
		: base((Func<CellNode, IEnumerable<CellNode>>)((CellNode node) => GetCellChildren(node, onlyDirtyTopology, onlyLoaded)), (Action<CellNode, CellNode>)null, roots, iterateAllPaths: false, includeFirstCycleNode: false)
	{
	}

	public static IEnumerable<CellNode> GetCellChildren(CellNode cellNode, bool onlyDirtyTopology, bool onlyLoaded = false)
	{
		CellGraphDepthFirst2 traverser = new CellGraphDepthFirst2(cellNode, onlyDirtyTopology, onlyLoaded);
		traverser.Next();
		while (true)
		{
			CellGraphNode nextNode = traverser.Next();
			if (nextNode != null && !(nextNode is CellNode))
			{
				continue;
			}
			if (nextNode != null)
			{
				traverser.SkipChildren();
				CellNode cellNodeNext = (CellNode)nextNode;
				if (!onlyLoaded || cellNodeNext.IsLoaded)
				{
					yield return cellNodeNext;
				}
			}
			if (nextNode == null)
			{
				break;
			}
		}
	}
}
