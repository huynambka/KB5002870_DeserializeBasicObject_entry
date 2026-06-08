using System;
using System.Collections.Generic;
using Cobalt.Base.Collections;

namespace Cobalt;

public abstract class BasicObjectNode : ObjectNode
{
	private readonly List<ObjectNode> _childObjects;

	private readonly SingleValueOptimizedList<CellNode> _childCells;

	public override IList<CellGraphNode> ChildList => ((IList<ObjectNode>)_childObjects).SelectList((Func<ObjectNode, CellGraphNode>)((ObjectNode x) => x)).ConcatList(((IList<CellNode>)_childCells).SelectList((Func<CellNode, CellGraphNode>)((CellNode x) => x)));

	public sealed override ICollection<ObjectNode> ChildObjects => _childObjects;

	public sealed override int CountOfChildObjects => _childObjects.Count;

	public sealed override ICollection<CellNode> ChildCells => _childCells;

	public sealed override int CountOfChildCells => _childCells.Count;

	public override IList<CellGraphNode> ChildrenNoLoad => ((IList<ObjectNode>)_childObjects).SelectList((Func<ObjectNode, CellGraphNode>)((ObjectNode x) => x)).ConcatList(((IList<CellNode>)_childCells).SelectList((Func<CellNode, CellGraphNode>)((CellNode x) => x)));

	protected BasicObjectNode()
	{
		_childObjects = new List<ObjectNode>();
		_childCells = new SingleValueOptimizedList<CellNode>();
	}

	protected BasicObjectNode(ObjectId objectId)
		: base(objectId)
	{
		_childObjects = new List<ObjectNode>();
		_childCells = new SingleValueOptimizedList<CellNode>();
	}

	public void AddChild(ObjectNode objectNode)
	{
		OnDerivedBeforeAddChild(objectNode);
		_childObjects.Add(new TrackDirty<ObjectNode>(objectNode, dirty: true));
		OnDerivedAfterAddChild(objectNode);
	}

	public void AddChild(CellNode cellNode)
	{
		OnDerivedBeforeAddChild(cellNode);
		_childCells.Add(new TrackDirty<CellNode>(cellNode, dirty: true));
		OnDerivedAfterAddChild(cellNode);
	}

	protected void UpdateChildren(IEnumerable<ObjectNode> desiredChildObjects, IEnumerable<CellNode> desiredChildCells)
	{
		UpdateChildrenCore(desiredChildObjects, desiredChildCells, delegate
		{
			_childObjects.Clear();
			_childCells.Clear();
			_childObjects.AddRange(desiredChildObjects);
			_childCells.AddRange(desiredChildCells);
		});
	}

	internal sealed override void OnLoadChildEdges(ICollection<ObjectNode> childObjects, ICollection<CellNode> childCells)
	{
		UpdateChildren(childObjects, childCells);
		base.OnLoadChildEdges(childObjects, childCells);
	}

	protected sealed override void OnLoadNodeState()
	{
		OnLoadObject(base.PersistedObjectLoadState);
	}

	protected sealed override void InternalRemoveChildObjectFromChildList(ObjectNode objectNode)
	{
		_childObjects.Remove(objectNode);
	}

	protected sealed override void InternalRemoveChildCellFromChildList(CellNode cellNode)
	{
		_childCells.Remove(cellNode);
	}

	public abstract void OnLoadObject(ObjectLoadState objectLoadState);
}
