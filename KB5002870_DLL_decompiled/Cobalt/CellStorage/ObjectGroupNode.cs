using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Cobalt.Base;
using Cobalt.Base.Graphing;
using Cobalt.Base.IO;

namespace Cobalt.CellStorage;

public class ObjectGroupNode : DataElementNodeWithOriginalSerialNumer
{
	private abstract class InternalObject : ObjectPartitionBase
	{
		public abstract int CountOfCellReferences { get; }

		public abstract ulong StandardSerializedSize { get; }

		public virtual int CountOfChildNodes => 0;

		public virtual int CountOfLoadedChildNodes => 0;

		public static InternalObject CreateFromState(ObjectGroupNode objectGroupNode, ObjectStateInObjectGroup objectState, PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.NodeGetter nodeGetter)
		{
			if (objectState is ObjectStateInlinedData objectStateInlinedData)
			{
				if (!((IEnumerable<CellId>)objectStateInlinedData.CellRefs).Any())
				{
					return new InternalObjectInlinedData(objectStateInlinedData);
				}
				return new InternalObjectInlinedDataCellReferences(objectGroupNode, objectStateInlinedData, nodeGetter);
			}
			return new InternalObjectOdbData(objectGroupNode, (ObjectStateOdbData)objectState, nodeGetter);
		}

		public static InternalObject CreateFromObject(ObjectGroupNode objectGroupNode, ObjectPartition obj)
		{
			if (obj.TheData is ObjectPartition.InlineData)
			{
				if (!obj.CellReferences.Any())
				{
					return new InternalObjectInlinedData(obj);
				}
				return new InternalObjectInlinedDataCellReferences(objectGroupNode, obj);
			}
			return new InternalObjectOdbData(objectGroupNode, obj);
		}

		protected InternalObject(ObjectPartitionId objectPartitionId, ImmutableList<ObjectId> childObjectReferences, ObjectChangeFrequency objectChangeFrequency)
			: base(objectPartitionId, childObjectReferences, objectChangeFrequency)
		{
		}

		public abstract ObjectPartition GetObject();

		public abstract ObjectStateInObjectGroup GetObjectStateInObjectGroup();

		public virtual void ResolveDelayLoadedChildren(ObjectGroupNode owningNode, PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.NodeGetter nodeGetter)
		{
		}

		public virtual DataElementGraphNode GetChildNode(int index, bool onlyIfLoaded = false)
		{
			throw new ArgumentOutOfRangeException("index");
		}

		public virtual DataElementGraphNodeId GetChildId(ObjectGroupNode owningNode, int index)
		{
			throw new ArgumentOutOfRangeException("index");
		}

		public virtual string GetStringContent()
		{
			return null;
		}
	}

	private class InternalObjectInlinedData : InternalObject
	{
		public Atom Data { get; private set; }

		public override int CountOfCellReferences => 0;

		public override ulong StandardSerializedSize => checked(14 + ObjectId.StandardSerializedSize + 1 + UInt64BinarySerializer.GetBinarySerializedSize((ulong)Data.Length) + (ulong)Data.Length + 2 * ((base.ObjectReferences.Count < 127) ? 1 : UInt64BinarySerializer.GetBinarySerializedSize((ulong)base.ObjectReferences.Count)) + ((IEnumerable<ObjectId>)base.ObjectReferences).Aggregate(0uL, (ulong acc, ObjectId objectId) => acc + ObjectId.StandardSerializedSize));

		public InternalObjectInlinedData(ObjectStateInlinedData objectState)
			: base(objectState.ObjectPartitionId, objectState.ObjectRefs, objectState.ChangeFrequency)
		{
			if (((IEnumerable<CellId>)objectState.CellRefs).Any())
			{
				throw new ArgumentOutOfRangeException("objectState", "objectState must not contain any cell references");
			}
			Data = objectState.Data;
		}

		public InternalObjectInlinedData(ObjectPartition obj)
			: this(obj, allowCellReferences: false)
		{
		}

		protected InternalObjectInlinedData(ObjectPartition obj, bool allowCellReferences)
			: base(obj.ObjectPartitionId, obj.ObjectReferences, obj.ChangeFrequency)
		{
			if (!allowCellReferences && obj.CellReferences.Any())
			{
				throw new ArgumentOutOfRangeException("obj", "obj must not contain any cell references");
			}
			if (!(obj.TheData is ObjectPartition.InlineData inlineData))
			{
				throw new ArgumentOutOfRangeException("obj", "obj must contain inline data");
			}
			Data = inlineData.Data;
		}

		protected InternalObjectInlinedData(ObjectPartitionId objectPartitionId, ImmutableList<ObjectId> childObjectReferences, Atom data, ObjectChangeFrequency objectChangeFrequency = ObjectChangeFrequency.Unknown)
			: base(objectPartitionId, childObjectReferences, objectChangeFrequency)
		{
			Data = data;
		}

		public void SetData(ObjectGroupNode owningNode, Atom data)
		{
			owningNode.MarkDirty(DirtyReason.NodeContent);
			Data = data;
		}

		public override Atom GetData()
		{
			return Data;
		}

		public override IList<CellNodeX> GetCellReferences()
		{
			return new CellNodeX[0];
		}

		public override ObjectPartition GetObject()
		{
			return new ObjectPartition(base.ObjectPartitionId, base.ObjectReferences, new CellNodeX[0], new ObjectPartition.InlineData(Data));
		}

		public override ObjectStateInObjectGroup GetObjectStateInObjectGroup()
		{
			return new ObjectStateInlinedData(base.ObjectPartitionId.ObjectId, base.ObjectPartitionId.PartitionId, base.ChangeFrequency, base.ObjectReferences, ImmutableList<CellId>.Empty, Data);
		}

		public override int GetContentHash()
		{
			return Hashing.CombineHashes(base.GetContentHash(), Data.GetHashCode());
		}

		public override string GetStringContent()
		{
			if (Data.Length >= 512)
			{
				return null;
			}
			return Atom.StringFromAtom(Data);
		}
	}

	private class InternalObjectInlinedDataCellReferences : InternalObjectInlinedData
	{
		private readonly DelayLoadedChildren<CellNodeX> _cellReferences;

		public override int CountOfCellReferences => _cellReferences.Count;

		public override ulong StandardSerializedSize => checked(14 + ObjectId.StandardSerializedSize + 1 + UInt64BinarySerializer.GetBinarySerializedSize((ulong)base.Data.Length) + (ulong)base.Data.Length + 2 * ((base.ObjectReferences.Count < 127) ? 1 : UInt64BinarySerializer.GetBinarySerializedSize((ulong)base.ObjectReferences.Count)) + ((IEnumerable<ObjectId>)base.ObjectReferences).Aggregate(0uL, (ulong acc, ObjectId objectId) => acc + ObjectId.StandardSerializedSize) + 2 * ((_cellReferences.Count < 127) ? 1 : UInt64BinarySerializer.GetBinarySerializedSize((ulong)_cellReferences.Count)) + (ulong)_cellReferences.Count * CellId.StandardSerializedSize);

		public override int CountOfChildNodes => _cellReferences.Count;

		public override int CountOfLoadedChildNodes => _cellReferences.CountOfLoadedChildren;

		public InternalObjectInlinedDataCellReferences(ObjectGroupNode objectGroupNode, ObjectStateInlinedData objectState, PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.NodeGetter nodeGetter)
			: base(objectState.ObjectPartitionId, objectState.ObjectRefs, objectState.Data)
		{
			if (nodeGetter != null)
			{
				_cellReferences = new DelayLoadedChildren<CellNodeX>(objectGroupNode, ((IEnumerable<CellId>)objectState.CellRefs).Select((CellId x) => nodeGetter.GetNode<CellNodeX>(new DataElementGraphNodeId(x))));
			}
			else
			{
				_cellReferences = new DelayLoadedChildren<CellNodeX>(objectGroupNode, ((IEnumerable<CellId>)objectState.CellRefs).Select((CellId x) => new DataElementGraphNodeId(x)));
			}
		}

		public InternalObjectInlinedDataCellReferences(ObjectGroupNode objectGroupNode, ObjectPartition obj)
			: base(obj, allowCellReferences: true)
		{
			_cellReferences = new DelayLoadedChildren<CellNodeX>(objectGroupNode, obj.CellReferences);
		}

		public override IList<CellNodeX> GetCellReferences()
		{
			return _cellReferences.ToList();
		}

		public override ObjectPartition GetObject()
		{
			return new ObjectPartition(base.ObjectPartitionId, base.ObjectReferences, _cellReferences.ToList(), new ObjectPartition.InlineData(base.Data));
		}

		public override ObjectStateInObjectGroup GetObjectStateInObjectGroup()
		{
			return new ObjectStateInlinedData(base.ObjectPartitionId.ObjectId, base.ObjectPartitionId.PartitionId, base.ChangeFrequency, base.ObjectReferences, ImmutableList.CreateRange<CellId>(_cellReferences.NodeIds.Select((DataElementGraphNodeId x) => x.AsIndexNodeId.AsCellId())), base.Data);
		}

		public override DataElementGraphNode GetChildNode(int index, bool onlyIfLoaded = false)
		{
			return _cellReferences.GetChild(index, onlyIfLoaded);
		}

		public override DataElementGraphNodeId GetChildId(ObjectGroupNode owningNode, int index)
		{
			return _cellReferences.GetChildId(index);
		}

		public override void ResolveDelayLoadedChildren(ObjectGroupNode owningNode, PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.NodeGetter nodeGetter)
		{
			_cellReferences.ResolveDelayLoadedChildren(nodeGetter);
		}
	}

	private class InternalObjectOdbData : InternalObject
	{
		private readonly ObjectGroupNode _owningNode;

		private readonly ByTypeDelayLoadedChildren<ObjectDataBlobNode> _child;

		private readonly DelayLoadedChildren<CellNodeX> _cellReferences;

		public override int CountOfCellReferences => _cellReferences.Count;

		public override ulong StandardSerializedSize => checked(14 + ObjectId.StandardSerializedSize + 1 + 8 + 2 * ((base.ObjectReferences.Count < 127) ? 1 : UInt64BinarySerializer.GetBinarySerializedSize((ulong)base.ObjectReferences.Count)) + ((IEnumerable<ObjectId>)base.ObjectReferences).Aggregate(0uL, (ulong acc, ObjectId objectId) => acc + ObjectId.StandardSerializedSize) + 2 * ((_cellReferences.Count < 127) ? 1 : UInt64BinarySerializer.GetBinarySerializedSize((ulong)_cellReferences.Count)) + (ulong)_cellReferences.Count * CellId.StandardSerializedSize);

		public override int CountOfChildNodes => checked(_child.Count + _cellReferences.Count);

		public override int CountOfLoadedChildNodes => checked(_child.CountOfLoadedChildren + _cellReferences.CountOfLoadedChildren);

		public InternalObjectOdbData(ObjectGroupNode objectGroupNode, ObjectStateOdbData objectState, PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.NodeGetter nodeGetter)
			: base(objectState.ObjectPartitionId, objectState.ObjectRefs, objectState.ChangeFrequency)
		{
			_owningNode = objectGroupNode;
			if (nodeGetter != null)
			{
				_child = new ByTypeDelayLoadedChildren<ObjectDataBlobNode>(objectGroupNode, nodeGetter.GetNode<ObjectDataBlobNode>(new DataElementGraphNodeId(objectState.OdbId)));
				_cellReferences = new DelayLoadedChildren<CellNodeX>(objectGroupNode, ((IEnumerable<CellId>)objectState.CellRefs).Select((CellId x) => nodeGetter.GetNode<CellNodeX>(new DataElementGraphNodeId(x))));
			}
			else
			{
				_child = new ByTypeDelayLoadedChildren<ObjectDataBlobNode>(objectGroupNode, new DataElementGraphNodeId(objectState.OdbId));
				_cellReferences = new DelayLoadedChildren<CellNodeX>(objectGroupNode, ((IEnumerable<CellId>)objectState.CellRefs).Select((CellId x) => new DataElementGraphNodeId(x)));
			}
		}

		public InternalObjectOdbData(ObjectGroupNode objectGroupNode, ObjectPartition obj)
			: base(obj.ObjectPartitionId, obj.ObjectReferences, obj.ChangeFrequency)
		{
			if (!(obj.TheData is ObjectPartition.OdbData odbData))
			{
				throw new ArgumentOutOfRangeException("obj", "obj must contain odb data");
			}
			_child = new ByTypeDelayLoadedChildren<ObjectDataBlobNode>(objectGroupNode, odbData.Node);
			_cellReferences = new DelayLoadedChildren<CellNodeX>(objectGroupNode, obj.CellReferences);
		}

		public override Atom GetData()
		{
			return _child.GetChild(onlyIfLoaded: false, nullIfNotExist: false).Data;
		}

		public override IList<CellNodeX> GetCellReferences()
		{
			return _cellReferences.ToList();
		}

		public override ObjectPartition GetObject()
		{
			return new ObjectPartition(base.ObjectPartitionId, base.ObjectReferences, _cellReferences.ToList(), new ObjectPartition.OdbData(_child.GetChild(onlyIfLoaded: false, nullIfNotExist: true)));
		}

		public override ObjectStateInObjectGroup GetObjectStateInObjectGroup()
		{
			return new ObjectStateOdbData(base.ObjectPartitionId.ObjectId, base.ObjectPartitionId.PartitionId, base.ChangeFrequency, base.ObjectReferences, ImmutableList.CreateRange<CellId>(_cellReferences.NodeIds.Select((DataElementGraphNodeId x) => x.AsIndexNodeId.AsCellId())), _child.GetChildId().AsDataElementId);
		}

		public override DataElementGraphNode GetChildNode(int index, bool onlyIfLoaded = false)
		{
			if (index < _child.Count)
			{
				return _child.GetChild(0, onlyIfLoaded);
			}
			index = checked(index - _child.Count);
			return _cellReferences.GetChild(index, onlyIfLoaded);
		}

		public override DataElementGraphNodeId GetChildId(ObjectGroupNode owningNode, int index)
		{
			if (index < _child.Count)
			{
				return _child.GetChildId(index);
			}
			index = checked(index - _child.Count);
			return _cellReferences.GetChildId(index);
		}

		public override void ResolveDelayLoadedChildren(ObjectGroupNode owningNode, PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.NodeGetter nodeGetter)
		{
			_child.ResolveDelayLoadedChildren(nodeGetter);
			_cellReferences.ResolveDelayLoadedChildren(nodeGetter);
		}
	}

	private Dictionary<ObjectPartitionId, InternalObject> _objects;

	public IEnumerable<ObjectPartition> Objects
	{
		get
		{
			LoadObjectStates();
			return _objects.Select((KeyValuePair<ObjectPartitionId, InternalObject> x) => x.Value.GetObject());
		}
	}

	public int CountOfObjects
	{
		get
		{
			LoadObjectStates();
			return _objects.Count;
		}
	}

	public IEnumerable<ObjectPartitionId> ObjectPartitionIds => InternalObjects.Select((InternalObject x) => x.ObjectPartitionId);

	public override int CountOfChildren => InternalObjects.Aggregate(0, (int acc, InternalObject x) => checked(acc + x.CountOfChildNodes));

	public override int CountOfLoadedChildren => _objects.Values.Aggregate(0, (int acc, InternalObject x) => checked(acc + x.CountOfLoadedChildNodes));

	public override ChildEdgeEqualityType ChildEdgeEqualityType => ChildEdgeEqualityType.Unordered;

	public override DataElementGraphNodeType NodeType => new DataElementGraphNodeType(IdSpace.Core, 15u);

	public override ulong SerializedSize
	{
		get
		{
			checked
			{
				ulong num = 20 + InternalObjects.Aggregate(0uL, (ulong acc, InternalObject x) => acc + x.StandardSerializedSize);
				if (InternalObjects.Any((InternalObject obj) => obj.ChangeFrequency != ObjectChangeFrequency.Unknown))
				{
					num += 4 + (ulong)CountOfObjects * 7;
				}
				return base.SerializedSize + num;
			}
		}
	}

	private IEnumerable<InternalObject> InternalObjects
	{
		get
		{
			LoadObjectStates();
			return _objects.Values;
		}
	}

	public ObjectGroupNode(NewArgs newArgs = null)
		: base(newArgs)
	{
		_objects = new Dictionary<ObjectPartitionId, InternalObject>();
	}

	public ObjectGroupNode(ObjectGroup objectGroup, int refCount)
		: base(objectGroup, refCount)
	{
		SetLoadedObjectStates((IEnumerable<ObjectStateInObjectGroup>)objectGroup.ObjectStates);
		SetLoadedOriginalRevisionSerialNumber(objectGroup.OriginalRevisionSerialNumber);
	}

	protected ObjectGroupNode(DataElementGraphNodeId id, SerialNumber serialNumber, int refCount)
		: base(id, serialNumber, refCount)
	{
		_objects = new Dictionary<ObjectPartitionId, InternalObject>();
	}

	public IEnumerable<ObjectStateInObjectGroup> GetObjectStates()
	{
		throw new NotImplementedException();
	}

	public ObjectStateInObjectGroup GetObjectState(ObjectPartitionId objectPartitionId)
	{
		throw new NotImplementedException();
	}

	public ObjectPartition GetObject(ObjectPartitionId objectPartitionId)
	{
		LoadObjectStates();
		if (!_objects.TryGetValue(objectPartitionId, out var value))
		{
			throw new ErrorExceptionTag(23659781u, ErrorValue.InvalidObject);
		}
		return value.GetObject();
	}

	public bool HaveObject(ObjectPartitionId objectPartitionId)
	{
		LoadObjectStates();
		return _objects.ContainsKey(objectPartitionId);
	}

	public void AddObject(ObjectPartition obj)
	{
		if (_objects.ContainsKey(obj.ObjectPartitionId))
		{
			throw new ErrorExceptionTag(23659782u, ErrorValue.ObjectGroupDuplicateObjects);
		}
		MarkDirty(DirtyReason.NodeContent);
		_objects.Add(obj.ObjectPartitionId, InternalObject.CreateFromObject(this, obj));
	}

	public void AddObject(ObjectStateInObjectGroup objectState, PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.NodeGetter nodeGetter)
	{
		if (_objects.ContainsKey(objectState.ObjectPartitionId))
		{
			throw new ErrorExceptionTag(23659783u, ErrorValue.ObjectGroupDuplicateObjects);
		}
		MarkDirty(DirtyReason.NodeContent);
		_objects.Add(objectState.ObjectPartitionId, InternalObject.CreateFromState(this, objectState, nodeGetter));
	}

	public ObjectGroupNode WithObject(ObjectPartition obj)
	{
		AddObject(obj);
		return this;
	}

	public override string ToString()
	{
		LoadObjectStates();
		if (_objects != null && _objects.Count == 1)
		{
			InternalObject value = _objects.Single().Value;
			string stringContent = value.GetStringContent();
			if (!string.IsNullOrEmpty(stringContent))
			{
				return $"{base.ToString()}, String:{stringContent}";
			}
		}
		return base.ToString();
	}

	public override DataElementGraphNode GetChild(int index, bool onlyIfLoaded = false)
	{
		foreach (InternalObject internalObject in InternalObjects)
		{
			if (index < internalObject.CountOfChildNodes)
			{
				return internalObject.GetChildNode(index, onlyIfLoaded);
			}
			index = checked(index - internalObject.CountOfChildNodes);
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
		}
		throw new ArgumentOutOfRangeException("index");
	}

	public override DataElementGraphNodeId GetChildId(int index)
	{
		foreach (InternalObject internalObject in InternalObjects)
		{
			if (index < internalObject.CountOfChildNodes)
			{
				return internalObject.GetChildId(this, index);
			}
			index = checked(index - internalObject.CountOfChildNodes);
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
		}
		throw new ArgumentOutOfRangeException("index");
	}

	public override int GetContentHash()
	{
		return Hashing.CombineHashes(base.OriginalRevisionSerialNumber.GetHashCode(), InternalObjects.Aggregate(0, (int acc, InternalObject x) => Hashing.CombineHashes(acc, x.GetContentHash())));
	}

	public override bool AreNodeContentsEqual(DataElementGraphNode other)
	{
		if (!(other is ObjectGroupNode objectGroupNode))
		{
			return false;
		}
		return _objects.Equals(objectGroupNode._objects);
	}

	internal override void ResolveDelayLoadedChildren(PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.NodeGetter nodeGetter)
	{
		foreach (InternalObject internalObject in InternalObjects)
		{
			internalObject.ResolveDelayLoadedChildren(this, nodeGetter);
		}
	}

	protected override void OnDiagnosticDump(DiagnosticDumpTable table)
	{
		table.AddRow("Objects", Objects);
	}

	protected override DataElement OnGetDataElement()
	{
		ObjectGroup.Builder builder = new ObjectGroup.Builder(Id.AsDataElementId, base.SerialNumber);
		if (!base.OriginalRevisionSerialNumber.IsNil)
		{
			builder.SetOriginalRevisionSerialNumber(base.OriginalRevisionSerialNumber);
		}
		foreach (InternalObject internalObject in InternalObjects)
		{
			builder.AddObject(internalObject.GetObjectStateInObjectGroup());
		}
		return builder.FinishBuild();
	}

	public void RewriteOneNoteCompactGuids()
	{
		if (!base.IsUnderConstruction)
		{
			throw new InvalidOperationException("ObjectGroup must be under construction");
		}
		List<KeyValuePair<ArrayGuid, uint>> list = new List<KeyValuePair<ArrayGuid, uint>>();
		checked
		{
			foreach (InternalObjectInlinedData item4 in from x in InternalObjects.OfType<InternalObjectInlinedData>()
				where x.ObjectPartitionId.PartitionId == PartitionId.Default && (x.ObjectReferences.Count > 0 || x.CountOfCellReferences > 0)
				select x)
			{
				IList<CellNodeX> cellReferences = item4.GetCellReferences();
				ImmutableList<CellId> val = ImmutableList.CreateRange<CellId>(cellReferences.Select((CellNodeX x) => x.CellId));
				OneNoteCompactIds.ParseCompactIds(item4.GetData(), item4.ObjectReferences, val, out var compactObjectRefs, out var compactCellRefs, out var compactContextRefs);
				if (compactObjectRefs.Length != item4.ObjectReferences.Count)
				{
					throw new ErrorExceptionTag(23659784u, ErrorValue.OneNoteCompactGuidError, "RewriteCompactGuids: Compact objects refs doesn't match cobalt object refs");
				}
				for (int num = 0; num < compactObjectRefs.Length; num++)
				{
					KeyValuePair<ArrayGuid, uint> item = new KeyValuePair<ArrayGuid, uint>(item4.ObjectReferences[num].Value.Guid, compactObjectRefs[num]);
					if (!list.Contains(item))
					{
						list.Add(item);
					}
				}
				if (compactCellRefs.Length != 0)
				{
					for (int num2 = 0; num2 < compactCellRefs.Length; num2++)
					{
						KeyValuePair<ArrayGuid, uint> item2 = new KeyValuePair<ArrayGuid, uint>(val[num2].Value.Guid, compactCellRefs[num2]);
						if (!list.Contains(item2))
						{
							list.Add(item2);
						}
					}
				}
				if (compactContextRefs.Length == 0)
				{
					continue;
				}
				for (int num3 = 0; num3 < compactContextRefs.Length; num3++)
				{
					KeyValuePair<ArrayGuid, uint> item3 = new KeyValuePair<ArrayGuid, uint>(val[compactCellRefs.Length + num3].Context.Guid, compactContextRefs[num3]);
					if (!list.Contains(item3))
					{
						list.Add(item3);
					}
				}
			}
			if (list.Select((KeyValuePair<ArrayGuid, uint> keyvalue) => keyvalue.Key).Distinct().Count() == list.Count() && list.Select((KeyValuePair<ArrayGuid, uint> keyvalue) => keyvalue.Value).Distinct().Count() == list.Count())
			{
				return;
			}
			Dictionary<ArrayGuid, uint> dictionary = new Dictionary<ArrayGuid, uint>();
			foreach (KeyValuePair<ArrayGuid, uint> item5 in list)
			{
				ArrayGuid key = item5.Key;
				if (!dictionary.ContainsKey(key))
				{
					dictionary.Add(key, (uint)dictionary.Count);
				}
			}
			foreach (InternalObjectInlinedData item6 in from x in InternalObjects.OfType<InternalObjectInlinedData>()
				where x.ObjectPartitionId.PartitionId == PartitionId.Default && (x.ObjectReferences.Count > 0 || x.CountOfCellReferences > 0)
				select x)
			{
				IList<CellNodeX> cellReferences2 = item6.GetCellReferences();
				ImmutableList<CellId> cellRefs = ImmutableList.CreateRange<CellId>(cellReferences2.Select((CellNodeX x) => x.CellId));
				item6.SetData(this, OneNoteCompactIds.UpdateObject(item6.GetData(), item6.ObjectReferences, cellRefs, dictionary));
			}
		}
	}

	protected virtual void LoadObjectStates()
	{
	}

	protected virtual void LoadOriginalRevisionSerialNumber()
	{
	}

	protected void SetLoadedObjectStates(IEnumerable<ObjectStateInObjectGroup> objectStates)
	{
		_objects = objectStates.Select((ObjectStateInObjectGroup x) => InternalObject.CreateFromState(this, x, null)).ToDictionary((InternalObject x) => x.ObjectPartitionId, (InternalObject x) => x);
	}
}
