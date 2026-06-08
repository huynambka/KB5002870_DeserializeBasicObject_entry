using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base.Collections;
using Cobalt.Base.IO;
using Cobalt.Serialization;
using Cobalt.SerializationElements.AdvancedObjectNode;

namespace Cobalt;

public abstract class AdvancedObjectNode : ObjectNode
{
	private static readonly IdNamespace IdNamespace = new IdNamespace { 
	{
		typeof(ObjectSerializationElement),
		1
	} };

	private ulong _cachedClassId;

	private readonly List<ValueTuple<ObjectNode, ulong>> _childObjects;

	private readonly List<CellNode> _childCells;

	public override IList<CellGraphNode> ChildList => ((IList<ValueTuple<ObjectNode, ulong>>)_childObjects).SelectList((Func<ValueTuple<ObjectNode, ulong>, CellGraphNode>)((ValueTuple<ObjectNode, ulong> x) => x.Item1)).ConcatList(((IList<CellNode>)_childCells).SelectList((Func<CellNode, CellGraphNode>)((CellNode x) => x)));

	public sealed override ICollection<ObjectNode> ChildObjects => _childObjects.SelectList((ValueTuple<ObjectNode, ulong> t) => t.Item1);

	public sealed override int CountOfChildObjects => _childObjects.Count;

	public sealed override ICollection<CellNode> ChildCells => _childCells;

	public sealed override int CountOfChildCells => _childCells.Count;

	public override IList<CellGraphNode> ChildrenNoLoad => ((IList<ValueTuple<ObjectNode, ulong>>)_childObjects).SelectList((Func<ValueTuple<ObjectNode, ulong>, CellGraphNode>)((ValueTuple<ObjectNode, ulong> x) => x.Item1)).ConcatList(((IList<CellNode>)_childCells).SelectList((Func<CellNode, CellGraphNode>)((CellNode x) => x)));

	protected virtual ulong ClassId
	{
		get
		{
			if (_cachedClassId == 0 && !GetClassIdTableForChildren(fromParent: true).LookupByItem1(GetType(), out _cachedClassId))
			{
				throw new ErrorExceptionTag(23659840u, base.TheCellGraph.SchemaError);
			}
			return _cachedClassId;
		}
	}

	protected AdvancedObjectNode()
	{
		_childObjects = new List<ValueTuple<ObjectNode, ulong>>();
		_childCells = new List<CellNode>();
	}

	protected AdvancedObjectNode(ObjectId objectId)
		: base(objectId)
	{
		_childObjects = new List<ValueTuple<ObjectNode, ulong>>();
		_childCells = new List<CellNode>();
	}

	public void AddChild(ObjectNode objectNode, ulong objectChildId = 0uL)
	{
		OnDerivedBeforeAddChild(objectNode);
		_childObjects.Add(new TrackDirty<ValueTuple<ObjectNode, ulong>>(new ValueTuple<ObjectNode, ulong>(objectNode, objectChildId), dirty: true));
		OnDerivedAfterAddChild(objectNode);
	}

	public void AddChild(CellNode cellNode)
	{
		OnDerivedBeforeAddChild(cellNode);
		_childCells.Add(new TrackDirty<CellNode>(cellNode, dirty: true));
		OnDerivedAfterAddChild(cellNode);
	}

	public void UpdateChildren(IEnumerable<ValueTuple<ObjectNode, ulong>> desiredChildObjects, IEnumerable<CellNode> desiredChildCells)
	{
		UpdateChildrenCore(desiredChildObjects.Select((ValueTuple<ObjectNode, ulong> t) => t.Item1), desiredChildCells, delegate
		{
			_childObjects.Clear();
			_childCells.Clear();
			_childObjects.AddRange(desiredChildObjects);
			_childCells.AddRange(desiredChildCells);
		});
	}

	public void UpdateChildren(IEnumerable<ObjectNode> desiredChildObjects, IEnumerable<CellNode> desiredChildCells)
	{
		UpdateChildren(desiredChildObjects.Select((ObjectNode n) => new ValueTuple<ObjectNode, ulong>(n, 0uL)), desiredChildCells);
	}

	public ObjectNode GetChildObjectWithId(ulong childId)
	{
		return _childObjects.SingleOrDefault((ValueTuple<ObjectNode, ulong> t) => t.Item2 == childId).Item1;
	}

	public override ObjectNode OnCreateChildObjectForLoad(ObjectId childObjectId, ObjectLoadState objectLoadState, int iChild)
	{
		Type childClassType = GetChildClassType(GetClassIdFromLoadState(objectLoadState));
		return (ObjectNode)Activator.CreateInstance(childClassType, childObjectId);
	}

	public sealed override void OnSaveObject(ObjectSaveState objectSaveState)
	{
		using (new PushIdNamespace(IdNamespace))
		{
			AtomBuilder atomBuilder = new AtomBuilder();
			BinarySerializationWriter binarySerializationWriter = new BinarySerializationWriter(atomBuilder);
			ObjectSerializationElement objectSerializationElement = new ObjectSerializationElement();
			objectSerializationElement.ClassId = ClassId;
			objectSerializationElement.ChildIds = (_childObjects.All((ValueTuple<ObjectNode, ulong> t) => t.Item2 == 0) ? new List<ulong>(0) : new List<ulong>(_childObjects.Select((ValueTuple<ObjectNode, ulong> t) => t.Item2)));
			ObjectSerializationElement element = objectSerializationElement;
			binarySerializationWriter.WriteStart(element);
			OnDerivedSave(binarySerializationWriter);
			binarySerializationWriter.WriteEnd(element);
			binarySerializationWriter.Flush();
			objectSaveState.SetDataForPartition(PartitionId.Default, atomBuilder.FinishBuild());
		}
	}

	internal sealed override void OnLoadChildEdges(ICollection<ObjectNode> childObjects, ICollection<CellNode> childCells)
	{
		using (new PushIdNamespace(IdNamespace))
		{
			ObjectSerializationElement objectSerializationElement = ObjectSerializationElement.Read(base.PersistedObjectLoadState.GetDataForPartition(PartitionId.Default), 0uL);
			if (objectSerializationElement.ClassId != ClassId)
			{
				throw new ErrorExceptionTag(23659809u, ErrorValue.InternalImplementationFailure16, "AdvancedObjectNode deserialization type failure");
			}
			if (objectSerializationElement.ChildIds.Count > 0 && objectSerializationElement.ChildIds.Count != childObjects.Count)
			{
				throw new ErrorExceptionTag(23659810u, base.TheCellGraph.SchemaError);
			}
			UpdateChildren((objectSerializationElement.ChildIds.Count > 0) ? childObjects.Zip(objectSerializationElement.ChildIds, (ObjectNode node, ulong tag) => new ValueTuple<ObjectNode, ulong>(node, tag)) : childObjects.Select((ObjectNode node) => new ValueTuple<ObjectNode, ulong>(node, 0uL)), childCells);
		}
		base.OnLoadChildEdges(childObjects, childCells);
	}

	protected sealed override void OnLoadNodeState()
	{
		using (new PushIdNamespace(IdNamespace))
		{
			if (base.PersistedObjectLoadState != null)
			{
				ObjectSerializationElement objectSerializationElement = ObjectSerializationElement.Read(base.PersistedObjectLoadState.GetDataForPartition(PartitionId.Default), 0uL);
				if (objectSerializationElement.ClassId != ClassId)
				{
					throw new ErrorExceptionTag(23659811u, ErrorValue.InternalImplementationFailure17, "AdvancedObjectNode deserialization type failure");
				}
				OnDerivedLoadNodeState(objectSerializationElement.Children);
			}
		}
	}

	protected sealed override void InternalRemoveChildObjectFromChildList(ObjectNode objectNode)
	{
		_childObjects.Remove((ValueTuple<ObjectNode, ulong> t) => t.Item1 == objectNode);
	}

	protected sealed override void InternalRemoveChildCellFromChildList(CellNode cellNode)
	{
		_childCells.Remove(cellNode);
	}

	public static ulong GetClassIdFromLoadState(ObjectLoadState objectLoadState)
	{
		using (new PushIdNamespace(IdNamespace))
		{
			Atom dataForPartition = objectLoadState.GetDataForPartition(PartitionId.Default);
			ObjectSerializationElement objectSerializationElement = ObjectSerializationElement.Read(dataForPartition, 0uL);
			return objectSerializationElement.ClassId;
		}
	}

	protected virtual void OnDerivedLoadNodeState(IEnumerable<SerializationElement> elements)
	{
		OnDerivedLoadNodeState(elements.GetEnumerator());
	}

	protected virtual void OnDerivedLoadNodeState(IEnumerator<SerializationElement> elements)
	{
		throw new NotImplementedException();
	}

	protected abstract void OnDerivedSave(SerializationWriter serializationWriter);
}
