using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Cobalt.Base;
using Cobalt.Base.Graphing;
using Cobalt.Base.IO;
using Cobalt.CellStorage;

namespace Cobalt;

public abstract class CellGraphObjectNode : CellGraphNodeNew
{
	private CellId _cellId;

	private bool _notYetAssociatedWithCell;

	private ObjectChangeFrequency _changeFrequency;

	private readonly DelayLoadedChildren<CellGraphObjectNode> _childObjects;

	private readonly DelayLoadedChildren<CellGraphCellNode> _childCells;

	public CellId CellId
	{
		get
		{
			if (_notYetAssociatedWithCell)
			{
				throw new InvalidOperationException("Object has not yet been associated with a containing cell");
			}
			return _cellId;
		}
	}

	public ObjectId ObjectId { get; private set; }

	public ObjectChangeFrequency ChangeFrequency
	{
		get
		{
			return _changeFrequency;
		}
		set
		{
			MarkDirty(DirtyReason.NodeContent);
			_changeFrequency = value;
		}
	}

	public override BinaryId Id => CellGraphNew.ObjectIdToBinaryId(CellId, ObjectId);

	public override int CountOfChildren => checked(_childObjects.CountOfChildren + _childCells.CountOfChildren);

	public override ChildEdgeEqualityType ChildEdgeEqualityType => ChildEdgeEqualityType.Ordered;

	protected CellGraphObjectNode()
		: this(ObjectId.New())
	{
	}

	protected CellGraphObjectNode(CellId cellId)
	{
		_cellId = cellId;
		ObjectId = ObjectId.New();
		_childObjects = new DelayLoadedChildren<CellGraphObjectNode>(this);
		_childCells = new DelayLoadedChildren<CellGraphCellNode>(this);
	}

	protected CellGraphObjectNode(ObjectId objectId)
	{
		_notYetAssociatedWithCell = true;
		ObjectId = objectId;
		_childObjects = new DelayLoadedChildren<CellGraphObjectNode>(this);
		_childCells = new DelayLoadedChildren<CellGraphCellNode>(this);
	}

	protected CellGraphObjectNode(CellId cellId, CellObject cellObject, int refCount = 10000)
		: base(refCount)
	{
		_cellId = cellId;
		ObjectId = cellObject.ObjectId;
		IEnumerable<ObjectId> objectReferences = cellObject.ObjectReferences;
		Func<ObjectId, BinaryId> selector = (ObjectId x) => CellGraphNew.ObjectIdToBinaryId(_cellId, x);
		_childObjects = new DelayLoadedChildren<CellGraphObjectNode>(this, objectReferences.Select(selector));
		_childCells = new DelayLoadedChildren<CellGraphCellNode>(this, cellObject.CellIdReferences.Select(CellGraphNew.CellIdToBinaryId));
	}

	public CellGraphCellNode GetContainingCell()
	{
		CellGraphNodeNew cellGraphNodeNew = this;
		do
		{
			cellGraphNodeNew = cellGraphNodeNew.Parents.FirstOrDefault();
			if (cellGraphNodeNew is CellGraphCellNode result)
			{
				return result;
			}
		}
		while (cellGraphNodeNew != null);
		return null;
	}

	public void AddChild(CellGraphObjectNode node)
	{
		_childObjects.Add(node);
	}

	public CellGraphObjectNode WithChild(CellGraphObjectNode node)
	{
		_childObjects.Add(node);
		return this;
	}

	public void AddChild(CellGraphCellNode node)
	{
		_childCells.Add(node);
	}

	public CellGraphObjectNode WithChild(CellGraphCellNode node)
	{
		_childCells.Add(node);
		return this;
	}

	public void RemoveChild(int index)
	{
		if (index < _childObjects.CountOfChildren)
		{
			_childObjects.RemoveAt(index);
			return;
		}
		index = checked(index - _childObjects.CountOfChildren);
		_childCells.RemoveAt(index);
	}

	protected void UpdateChildren(IEnumerable<CellGraphObjectNode> desiredChildObjects, IEnumerable<CellGraphCellNode> desiredChildCells)
	{
		_childObjects.UpdateChildren(desiredChildObjects);
		_childCells.UpdateChildren(desiredChildCells);
	}

	protected Atom LoadData(PartitionId partitionId)
	{
		RevisionObjectGraph revisionObjectGraph = base.TheGraph.GetRevisionObjectGraph(CellId);
		CellObjectFromObjectGroups cellObjectFromObjectGroups = revisionObjectGraph.GetObject(ObjectId);
		ObjectPartition objectPartition = cellObjectFromObjectGroups.GetObjectPartition(partitionId);
		return objectPartition.GetData();
	}

	public IList<ObjectPartition> SaveToObjectPartitions()
	{
		return new ObjectPartition[1]
		{
			new ObjectPartition(new ObjectPartitionId(ObjectId, PartitionId.Default), ImmutableList.ToImmutableList<ObjectId>(_childObjects.NodeIds.Select((BinaryId x) => CellGraphNew.ObjectIdFromBinaryId(x).Item2)), _childCells.ChildrenForceLoad.Select(base.TheGraph.GetUpdateThrowIfNull().GetCellNodeCreateIfNotExist).ToList(), new ObjectPartition.InlineData(SaveData()), ChangeFrequency)
		};
	}

	protected abstract Atom SaveData();

	protected override void OnBeforeConnect(NodeParent nodeParent)
	{
		base.OnBeforeConnect(nodeParent);
		switch (nodeParent.TheKind)
		{
		case NodeParent.Kind.Graph:
			throw new ErrorExceptionTag(34939781u, ErrorValue.CellGraphSchemaInvalid, "Object node cannot be a graph root");
		case NodeParent.Kind.Node:
		{
			CellGraphNodeNew node = nodeParent.Node;
			CellGraphCellNode cellGraphCellNode = node as CellGraphCellNode;
			if (cellGraphCellNode == null)
			{
				if (!(node is CellGraphObjectNode cellGraphObjectNode))
				{
					throw new ShipAssertFailedException();
				}
				cellGraphCellNode = cellGraphObjectNode.GetContainingCell();
			}
			if (cellGraphCellNode != null)
			{
				if (_notYetAssociatedWithCell)
				{
					_cellId = cellGraphCellNode.CellId;
					_notYetAssociatedWithCell = false;
				}
				if (_cellId != cellGraphCellNode.CellId)
				{
					throw new ErrorExceptionTag(34939782u, ErrorValue.CellGraphSchemaInvalid);
				}
			}
			break;
		}
		default:
			throw new ShipAssertFailedException();
		}
	}

	public override CellGraphNodeNew GetChild(int index, bool onlyIfLoaded = false)
	{
		if (index < _childObjects.CountOfChildren)
		{
			return _childObjects.GetChild(index, onlyIfLoaded);
		}
		index = checked(index - _childObjects.CountOfChildren);
		return _childCells.GetChild(index, onlyIfLoaded);
	}

	public override BinaryId GetChildId(int index)
	{
		if (index < _childObjects.CountOfChildren)
		{
			return _childObjects.GetChildId(index);
		}
		index = checked(index - _childObjects.CountOfChildren);
		return _childCells.GetChildId(index);
	}

	public override PersistedGraph<BinaryId, CellGraphNodeNew, CellGraphNew, CellGraphCellNode, RootId, CellGraphUpdate>.NodeContents GetContents()
	{
		return GetContents2();
	}

	public override void MarkDirty(DirtyReason dirtyReason)
	{
		base.MarkDirty(dirtyReason);
		GetContainingCell()?.BumpChangeCount();
	}

	protected abstract PersistedGraph<BinaryId, CellGraphNodeNew, CellGraphNew, CellGraphCellNode, RootId, CellGraphUpdate>.NodeContents GetContents2();
}
