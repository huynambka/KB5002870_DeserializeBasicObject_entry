using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using Cobalt.Base;
using Cobalt.Base.Collections;
using Cobalt.Base.IO;
using Cobalt.CellStorage;
using Cobalt.Serialization;
using Cobalt.SerializationElements.DataElementElements;

namespace Cobalt;

[DataElement("Object Group")]
[Serializable]
public class ObjectGroup : DataElement
{
	public class Builder : BuilderBase
	{
		private List<ObjectStateInObjectGroup> _objectStates;

		private HashSet<ObjectPartitionId> _objectsAdded;

		private readonly DataElementHashes _hashes;

		private ulong _size;

		private readonly bool _modifyCompactIds;

		public DataElementHashes Hashes => _hashes;

		public Builder(DataElementId id, SerialNumber serialNumber, bool modifyCompactIds = false, bool highConfidenceIntegrity = false, int estimatedObjectStateCount = 0)
			: base(id, serialNumber)
		{
			_objectStates = ((estimatedObjectStateCount > 0) ? new List<ObjectStateInObjectGroup>(estimatedObjectStateCount) : new List<ObjectStateInObjectGroup>());
			if (!highConfidenceIntegrity)
			{
				_objectsAdded = new HashSet<ObjectPartitionId>();
			}
			_hashes = new DataElementHashes();
			_size = 20uL;
			_modifyCompactIds = modifyCompactIds;
		}

		public Builder(DataElementGraphNodeId id, SerialNumber serialNumber, bool modifyCompactIds = false, bool highConfidenceIntegrity = false, int estimatedObjectStateCount = 0)
			: this(id.AsDataElementId, serialNumber, modifyCompactIds, highConfidenceIntegrity, estimatedObjectStateCount)
		{
		}

		public Builder()
			: this(DataElementId.New(), SerialNumber.New())
		{
		}

		public ObjectGroup FinishBuild()
		{
			if (_modifyCompactIds)
			{
				RewriteCompactGuids();
			}
			checked
			{
				if (_objectStates.Any((ObjectStateInObjectGroup obj) => obj.ChangeFrequency != ObjectChangeFrequency.Unknown))
				{
					_size += 4 + (ulong)_objectStates.Count * 7;
				}
				ObjectGroup objectGroup = new ObjectGroup(base.Id, SerialNumber, OriginalRevisionSerialNumber, _size, sizeIncludesBaseOverhead: false, ImmutableList.CreateRange<ObjectStateInObjectGroup>((IEnumerable<ObjectStateInObjectGroup>)_objectStates));
				_objectStates = null;
				_objectsAdded = null;
				objectGroup.Hashes.Merge(_hashes);
				SetFinished();
				return objectGroup;
			}
		}

		public void AddObject(ObjectStateInObjectGroup objectState)
		{
			if (_objectsAdded != null && _objectsAdded.Contains(objectState.ObjectPartitionId))
			{
				throw new ErrorExceptionTag(23660255u, ErrorValue.ObjectGroupDuplicateObjects);
			}
			_objectStates.Add(objectState);
			if (_objectsAdded != null)
			{
				_objectsAdded.Add(objectState.ObjectPartitionId);
			}
			checked
			{
				_size += objectState.StandardSerializedSize;
			}
		}

		public void FromDeserialize(DataElementDeprecatedElement dataElementElement, bool excludedStateOk, Action<Atom> sensitiveData = null)
		{
			bool flag = false;
			SerializationElement[] preAllocSerializationElements = new SerializationElement[3]
			{
				new ObjectGroupObjectElement(),
				new ObjectGroupObjectOdbElement(),
				new ObjectGroupObjectExcludedElement()
			};
			foreach (SerializationElement child in dataElementElement.Children)
			{
				if (!(child is ObjectGroupObjectsElement objectGroupObjectsElement))
				{
					continue;
				}
				SerializationElement nextChild;
				while ((nextChild = objectGroupObjectsElement.GetNextChild(preAllocSerializationElements)) != null)
				{
					if (nextChild is ObjectGroupObjectElement objectGroupObjectElement)
					{
						AddObject(new ObjectStateInlinedData(objectGroupObjectElement.ObjectId, (PartitionId)checked((int)objectGroupObjectElement.PartitionId), (ObjectChangeFrequency)checked((int)objectGroupObjectElement.ChangeFrequency), objectGroupObjectElement.ObjectReferences, objectGroupObjectElement.CellReferences, objectGroupObjectElement.Data));
						sensitiveData?.Invoke(objectGroupObjectElement.Data);
					}
					if (nextChild is ObjectGroupObjectOdbElement objectGroupObjectOdbElement)
					{
						AddObject(new ObjectStateOdbData(objectGroupObjectOdbElement.ObjectId, (PartitionId)checked((int)objectGroupObjectOdbElement.PartitionId), (ObjectChangeFrequency)checked((int)objectGroupObjectOdbElement.ChangeFrequency), objectGroupObjectOdbElement.ObjectReferences, objectGroupObjectOdbElement.CellReferences, objectGroupObjectOdbElement.ObjectDataBlobId));
					}
					if (nextChild is ObjectGroupObjectExcludedElement objectGroupObjectExcludedElement)
					{
						if (!excludedStateOk)
						{
							throw new ErrorExceptionTag(23660256u, ErrorValue.IncompleteDataElement);
						}
						AddObject(new ObjectStateExcludedData(objectGroupObjectExcludedElement.ObjectId, (PartitionId)checked((int)objectGroupObjectExcludedElement.PartitionId), (ObjectChangeFrequency)checked((int)objectGroupObjectExcludedElement.ChangeFrequency), objectGroupObjectExcludedElement.ObjectReferences, objectGroupObjectExcludedElement.CellReferences, objectGroupObjectExcludedElement.ObjectSize));
					}
				}
				flag = true;
			}
			if (!flag)
			{
				SerializationElement.ThrowExpectedNotFound();
			}
		}

		public void FromDeserialize(ObjectGroupDataElement objectGroupDataElement, bool excludedStateOk, Action<Atom> sensitiveData = null)
		{
			bool flag = false;
			SerializationElement[] preAllocSerializationElements = new SerializationElement[3]
			{
				new ObjectGroupObjectElement(),
				new ObjectGroupObjectOdbElement(),
				new ObjectGroupObjectExcludedElement()
			};
			foreach (SerializationElement child in objectGroupDataElement.Children)
			{
				if (!(child is ObjectGroupObjectsElement objectGroupObjectsElement))
				{
					continue;
				}
				while (true)
				{
					SerializationElement nextChild = objectGroupObjectsElement.GetNextChild(preAllocSerializationElements);
					if (nextChild == null)
					{
						break;
					}
					if (nextChild is ObjectGroupObjectElement objectGroupObjectElement)
					{
						AddObject(new ObjectStateInlinedData(objectGroupObjectElement.ObjectId, (PartitionId)checked((int)objectGroupObjectElement.PartitionId), (ObjectChangeFrequency)checked((int)objectGroupObjectElement.ChangeFrequency), objectGroupObjectElement.ObjectReferences, objectGroupObjectElement.CellReferences, objectGroupObjectElement.Data));
						sensitiveData?.Invoke(objectGroupObjectElement.Data);
					}
					if (nextChild is ObjectGroupObjectOdbElement objectGroupObjectOdbElement)
					{
						AddObject(new ObjectStateOdbData(objectGroupObjectOdbElement.ObjectId, (PartitionId)checked((int)objectGroupObjectOdbElement.PartitionId), (ObjectChangeFrequency)checked((int)objectGroupObjectOdbElement.ChangeFrequency), objectGroupObjectOdbElement.ObjectReferences, objectGroupObjectOdbElement.CellReferences, objectGroupObjectOdbElement.ObjectDataBlobId));
					}
					if (nextChild is ObjectGroupObjectExcludedElement objectGroupObjectExcludedElement)
					{
						if (!excludedStateOk)
						{
							throw new ErrorExceptionTag(23660257u, ErrorValue.IncompleteDataElement);
						}
						AddObject(new ObjectStateExcludedData(objectGroupObjectExcludedElement.ObjectId, (PartitionId)checked((int)objectGroupObjectExcludedElement.PartitionId), (ObjectChangeFrequency)checked((int)objectGroupObjectExcludedElement.ChangeFrequency), objectGroupObjectExcludedElement.ObjectReferences, objectGroupObjectExcludedElement.CellReferences, objectGroupObjectExcludedElement.ObjectSize));
					}
				}
				flag = true;
			}
			if (!flag)
			{
				SerializationElement.ThrowExpectedNotFound();
			}
		}

		public void FromDeserialize(ObjectGroupDataElement objectGroupDataElement, Action<Atom> sensitiveData = null)
		{
			ObjectGroupObjectsElement objectGroupObjectsElement = objectGroupDataElement.FindChild<ObjectGroupObjectsElement>();
			SerializationElement[] preAllocSerializationElements = new SerializationElement[2]
			{
				new ObjectGroupObjectElement(),
				new ObjectGroupObjectOdbElement()
			};
			SerializationElement nextChild;
			while ((nextChild = objectGroupObjectsElement.GetNextChild(preAllocSerializationElements)) != null)
			{
				if (nextChild is ObjectGroupObjectElement objectGroupObjectElement)
				{
					AddObject(new ObjectStateInlinedData(objectGroupObjectElement.ObjectId, (PartitionId)checked((int)objectGroupObjectElement.PartitionId), (ObjectChangeFrequency)checked((int)objectGroupObjectElement.ChangeFrequency), objectGroupObjectElement.ObjectReferences, objectGroupObjectElement.CellReferences, objectGroupObjectElement.Data));
					sensitiveData?.Invoke(objectGroupObjectElement.Data);
				}
				if (nextChild is ObjectGroupObjectOdbElement objectGroupObjectOdbElement)
				{
					AddObject(new ObjectStateOdbData(objectGroupObjectOdbElement.ObjectId, (PartitionId)checked((int)objectGroupObjectOdbElement.PartitionId), (ObjectChangeFrequency)checked((int)objectGroupObjectOdbElement.ChangeFrequency), objectGroupObjectOdbElement.ObjectReferences, objectGroupObjectOdbElement.CellReferences, objectGroupObjectOdbElement.ObjectDataBlobId));
				}
			}
		}

		public void RewriteCompactGuids()
		{
			HashSet<FasterValueTuple<ArrayGuid, uint>> hashSet = new HashSet<FasterValueTuple<ArrayGuid, uint>>();
			checked
			{
				foreach (ObjectStateInlinedData item5 in from x in _objectStates.OfType<ObjectStateInlinedData>()
					where x.PartitionId == PartitionId.Default
					select x)
				{
					if (item5.ObjectRefs.Count == 0 && item5.CellRefs.Count == 0)
					{
						continue;
					}
					OneNoteCompactIds.ParseCompactIds(item5.Data, item5.ObjectRefs, item5.CellRefs, out var compactObjectRefs, out var compactCellRefs, out var compactContextRefs);
					if (compactObjectRefs.Length != item5.ObjectRefs.Count)
					{
						throw new ErrorExceptionTag(23660258u, ErrorValue.OneNoteCompactGuidError, "RewriteCompactGuids: Compact objects refs doesn't match cobalt object refs");
					}
					for (int num = 0; num < compactObjectRefs.Length; num++)
					{
						FasterValueTuple<ArrayGuid, uint> item = new FasterValueTuple<ArrayGuid, uint>(item5.ObjectRefs[num].Value.Guid, compactObjectRefs[num]);
						if (!hashSet.Contains(item))
						{
							hashSet.Add(item);
						}
					}
					if (compactCellRefs.Length != 0)
					{
						for (int num2 = 0; num2 < compactCellRefs.Length; num2++)
						{
							FasterValueTuple<ArrayGuid, uint> item2 = new FasterValueTuple<ArrayGuid, uint>(item5.CellRefs[num2].Value.Guid, compactCellRefs[num2]);
							if (!hashSet.Contains(item2))
							{
								hashSet.Add(item2);
							}
						}
					}
					if (compactContextRefs.Length == 0)
					{
						continue;
					}
					for (int num3 = 0; num3 < compactContextRefs.Length; num3++)
					{
						FasterValueTuple<ArrayGuid, uint> item3 = new FasterValueTuple<ArrayGuid, uint>(item5.CellRefs[compactCellRefs.Length + num3].Context.Guid, compactContextRefs[num3]);
						if (!hashSet.Contains(item3))
						{
							hashSet.Add(item3);
						}
					}
				}
				if (hashSet.Select((FasterValueTuple<ArrayGuid, uint> keyvalue) => keyvalue.Item1).Distinct().Count() == hashSet.Count() && hashSet.Select((FasterValueTuple<ArrayGuid, uint> keyvalue) => keyvalue.Item2).Distinct().Count() == hashSet.Count())
				{
					return;
				}
				Dictionary<ArrayGuid, uint> dictionary = new Dictionary<ArrayGuid, uint>();
				foreach (FasterValueTuple<ArrayGuid, uint> item6 in hashSet)
				{
					ArrayGuid item4 = item6.Item1;
					if (!dictionary.ContainsKey(item4))
					{
						dictionary.Add(item4, (uint)dictionary.Count);
					}
				}
				for (int num4 = 0; num4 < _objectStates.Count; num4++)
				{
					if (_objectStates[num4].PartitionId == PartitionId.Default && _objectStates[num4] is ObjectStateInlinedData && (((IEnumerable<ObjectId>)_objectStates[num4].ObjectRefs).Any() || _objectStates[num4].CellRefs.Count != 0))
					{
						ObjectStateInlinedData objectStateInlinedData = (ObjectStateInlinedData)_objectStates[num4];
						_objectStates[num4] = new ObjectStateInlinedData(objectStateInlinedData.ObjectId, objectStateInlinedData.PartitionId, objectStateInlinedData.ChangeFrequency, objectStateInlinedData.ObjectRefs, objectStateInlinedData.CellRefs, OneNoteCompactIds.UpdateObject(objectStateInlinedData.Data, objectStateInlinedData.ObjectRefs, objectStateInlinedData.CellRefs, dictionary));
					}
				}
			}
		}
	}

	public class BuilderFromFragments : BuilderBase
	{
		private List<ObjectGroupFragment> _fragments;

		private readonly DataElementHashes _hashes;

		public IList<ObjectGroupFragment> Fragments => _fragments.AsReadOnly();

		public BuilderFromFragments(DataElementId id)
			: base(id, SerialNumber.Nil)
		{
			_fragments = new List<ObjectGroupFragment>();
			_hashes = new DataElementHashes();
		}

		public void AddFragment(ObjectGroupFragment fragment)
		{
			if (fragment.FragmentOf != base.Id)
			{
				throw new ErrorExceptionTag(23660259u, ErrorValue.FragmentSizeMismatch);
			}
			if (SerialNumber.IsNil)
			{
				SerialNumber = fragment.SerialNumberOf;
			}
			_hashes.Merge(fragment.HashesOf);
			_fragments.Add(fragment);
		}

		public ObjectGroup FinishBuild(bool nullIfIncomplete, Func<DataElementFragment, bool> funcIsOkayToUseExcludedStateInThisFragment = null)
		{
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			if (_fragments.Count == 0)
			{
				if (nullIfIncomplete)
				{
					return null;
				}
				throw new ErrorExceptionTag(23660288u, ErrorValue.FragmentsIncomplete);
			}
			ObjectGroupFragment objectGroupFragment = _fragments[0];
			Dictionary<ObjectPartitionId, List<KeyValuePair<ObjectStateInObjectGroup, DataElementFragment>>> dictionary = new Dictionary<ObjectPartitionId, List<KeyValuePair<ObjectStateInObjectGroup, DataElementFragment>>>(objectGroupFragment.ObjectStates.Count);
			Enumerator<ObjectStateInObjectGroup> enumerator = objectGroupFragment.ObjectStates.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					ObjectStateInObjectGroup current = enumerator.Current;
					if (dictionary.ContainsKey(current.ObjectPartitionId))
					{
						throw new ErrorExceptionTag(23660289u, ErrorValue.FragmentInvalid);
					}
					dictionary.GetAddIfNot(current.ObjectPartitionId).Add(new KeyValuePair<ObjectStateInObjectGroup, DataElementFragment>(current, objectGroupFragment));
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
			}
			foreach (ObjectGroupFragment fragment in _fragments)
			{
				Enumerator<ObjectStateInObjectGroup> enumerator3 = fragment.ObjectStates.GetEnumerator();
				try
				{
					while (enumerator3.MoveNext())
					{
						ObjectStateInObjectGroup current3 = enumerator3.Current;
						if (!dictionary.TryGetValue(current3.ObjectPartitionId, out var value))
						{
							throw new ErrorExceptionTag(23660290u, ErrorValue.FragmentSizeMismatch);
						}
						if (!value[0].Key.IsDescribingSameObject(current3))
						{
							throw new ErrorExceptionTag(23660291u, ErrorValue.FragmentSizeMismatch);
						}
						value.Add(new KeyValuePair<ObjectStateInObjectGroup, DataElementFragment>(current3, fragment));
					}
				}
				finally
				{
					((IDisposable)enumerator3/*cast due to .constrained prefix*/).Dispose();
				}
			}
			Builder builder = new Builder(base.Id, SerialNumber, modifyCompactIds: false, highConfidenceIntegrity: false, dictionary.Count);
			foreach (KeyValuePair<ObjectPartitionId, List<KeyValuePair<ObjectStateInObjectGroup, DataElementFragment>>> item in dictionary)
			{
				_ = item.Key;
				List<KeyValuePair<ObjectStateInObjectGroup, DataElementFragment>> value2 = item.Value;
				ObjectStateInObjectGroup objectStateInObjectGroup = null;
				ObjectStateExcludedData objectStateExcludedData = null;
				DataElementFragment arg = null;
				List<DataFragment> list = new List<DataFragment>();
				foreach (KeyValuePair<ObjectStateInObjectGroup, DataElementFragment> item2 in value2)
				{
					ObjectStateInObjectGroup key = item2.Key;
					DataElementFragment value3 = item2.Value;
					if (key.IsCompleteState)
					{
						objectStateInObjectGroup = key;
						break;
					}
					if (objectStateExcludedData == null)
					{
						objectStateExcludedData = key as ObjectStateExcludedData;
						arg = value3;
					}
					if (key is ObjectStatePartialData objectStatePartialData)
					{
						list.Add(objectStatePartialData.Data);
					}
				}
				if (objectStateInObjectGroup != null)
				{
					builder.AddObject(objectStateInObjectGroup);
					continue;
				}
				Atom atom = DataFragment.Combine(list, delegate
				{
					throw new ErrorExceptionTag(23660292u, ErrorValue.FragmentSizeMismatch);
				}, delegate
				{
					throw new ErrorExceptionTag(23660293u, ErrorValue.FragmentInvalid);
				});
				if (atom != null)
				{
					builder.AddObject(new ObjectStateInlinedData(value2[0].Key.ObjectId, value2[0].Key.PartitionId, value2[0].Key.ChangeFrequency, value2[0].Key.ObjectRefs, value2[0].Key.CellRefs, atom));
					continue;
				}
				if (objectStateExcludedData != null && funcIsOkayToUseExcludedStateInThisFragment != null && funcIsOkayToUseExcludedStateInThisFragment(arg))
				{
					builder.AddObject(objectStateExcludedData);
					continue;
				}
				if (nullIfIncomplete)
				{
					return null;
				}
				throw new ErrorExceptionTag(23660294u, ErrorValue.FragmentsIncomplete);
			}
			_fragments = null;
			SetFinished();
			ObjectGroup objectGroup = builder.FinishBuild();
			objectGroup.Hashes.Merge(_hashes);
			return objectGroup;
		}
	}

	private const ulong SizeOverheadOfThis = 20uL;

	private ImmutableList<DataElementId> _dataElementRefs;

	private ImmutableList<IndexNodeId> _keyRefs;

	private readonly ImmutableList<ObjectStateInObjectGroup> _objectStates;

	public ImmutableList<ObjectStateInObjectGroup> ObjectStates => _objectStates;

	public ulong TotalPayloadSize => ((IEnumerable)ObjectStates).OfType<ObjectStateInlinedData>().Aggregate(0uL, (ulong current, ObjectStateInlinedData asInlined) => checked(current + (ulong)asInlined.Data.Length));

	public ulong TotalStateSize => ((IEnumerable<ObjectStateInObjectGroup>)ObjectStates).Aggregate(0uL, (ulong current, ObjectStateInObjectGroup x) => checked(current + x.StateSize));

	public ulong ExcludedSize => ((IEnumerable)ObjectStates).OfType<ObjectStateExcludedData>().Aggregate(0uL, (ulong acc, ObjectStateExcludedData x) => checked(acc + x.StateSize));

	public override bool IsIncomplete => ((IEnumerable<ObjectStateInObjectGroup>)ObjectStates).Any((ObjectStateInObjectGroup objectState) => !objectState.IsCompleteState);

	public override ImmutableList<DataElementId> DataElementReferences
	{
		get
		{
			if (_dataElementRefs == null)
			{
				_dataElementRefs = ImmutableList.CreateRange<DataElementId>(from x in ((IEnumerable)ObjectStates).OfType<ObjectStateOdbData>()
					select x.OdbId);
			}
			return _dataElementRefs;
		}
	}

	public override ImmutableList<IndexNodeId> IndexNodeReferences
	{
		get
		{
			if (_keyRefs == null)
			{
				_keyRefs = ImmutableList.CreateRange<IndexNodeId>(from x in ((IEnumerable<ObjectStateInObjectGroup>)ObjectStates).SelectMany((ObjectStateInObjectGroup x) => (IEnumerable<CellId>)x.CellRefs)
					select new IndexNodeId(x));
			}
			return _keyRefs;
		}
	}

	public override ulong TotalObjectDataSize => ((IEnumerable<ObjectStateInObjectGroup>)ObjectStates).Aggregate(0uL, (ulong current, ObjectStateInObjectGroup objectState) => checked(current + objectState.DataInThisState));

	public ImmutableList<ObjectStateInObjectGroup> GetSortedObjectStates(Func<ObjectStateInObjectGroup, bool> predicate = null)
	{
		IOrderedEnumerable<ObjectStateInObjectGroup> orderedEnumerable = ((predicate != null) ? (from s in ((IEnumerable<ObjectStateInObjectGroup>)ObjectStates).Where(predicate)
			orderby s.ObjectPartitionId
			select s) : ((IEnumerable<ObjectStateInObjectGroup>)ObjectStates).OrderBy((ObjectStateInObjectGroup s) => s.ObjectPartitionId));
		return ImmutableList.CreateRange<ObjectStateInObjectGroup>((IEnumerable<ObjectStateInObjectGroup>)orderedEnumerable);
	}

	public ObjectStateInObjectGroup GetObjectState(ObjectPartitionId objectPartitionId)
	{
		ObjectStateInObjectGroup objectStateInObjectGroup = ((IEnumerable<ObjectStateInObjectGroup>)ObjectStates).FirstOrDefault((ObjectStateInObjectGroup state) => state.ObjectPartitionId == objectPartitionId);
		if (objectStateInObjectGroup == null)
		{
			throw new ErrorExceptionTag(23660253u, ErrorValue.InvalidObject);
		}
		return objectStateInObjectGroup;
	}

	protected override void OnSerialize(SerializationWriter writer)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		ObjectGroupDataElement element = new ObjectGroupDataElement();
		writer.WriteStart(element);
		ObjectGroupObjectsElement element2 = new ObjectGroupObjectsElement();
		writer.WriteStart(element2);
		Enumerator<ObjectStateInObjectGroup> enumerator = ObjectStates.GetEnumerator();
		checked
		{
			try
			{
				while (enumerator.MoveNext())
				{
					ObjectStateInObjectGroup current = enumerator.Current;
					if (current is ObjectStateInlinedData)
					{
						ObjectGroupObjectElement objectGroupObjectElement = new ObjectGroupObjectElement();
						objectGroupObjectElement.ObjectId = current.ObjectId;
						objectGroupObjectElement.PartitionId = (uint)current.PartitionId;
						objectGroupObjectElement.ChangeFrequency = (uint)current.ChangeFrequency;
						objectGroupObjectElement.ObjectReferences = current.ObjectRefs;
						objectGroupObjectElement.CellReferences = current.CellRefs;
						objectGroupObjectElement.Data = ((ObjectStateInlinedData)current).Data;
						ObjectGroupObjectElement element3 = objectGroupObjectElement;
						writer.Write(element3);
					}
					else if (current is ObjectStateOdbData)
					{
						ObjectGroupObjectOdbElement objectGroupObjectOdbElement = new ObjectGroupObjectOdbElement();
						objectGroupObjectOdbElement.ObjectId = current.ObjectId;
						objectGroupObjectOdbElement.PartitionId = (uint)current.PartitionId;
						objectGroupObjectOdbElement.ChangeFrequency = (uint)current.ChangeFrequency;
						objectGroupObjectOdbElement.ObjectReferences = current.ObjectRefs;
						objectGroupObjectOdbElement.CellReferences = current.CellRefs;
						objectGroupObjectOdbElement.ObjectDataBlobId = ((ObjectStateOdbData)current).OdbId;
						ObjectGroupObjectOdbElement element4 = objectGroupObjectOdbElement;
						writer.Write(element4);
					}
					else
					{
						ObjectGroupObjectExcludedElement objectGroupObjectExcludedElement = new ObjectGroupObjectExcludedElement();
						objectGroupObjectExcludedElement.ObjectId = current.ObjectId;
						objectGroupObjectExcludedElement.PartitionId = (uint)current.PartitionId;
						objectGroupObjectExcludedElement.ChangeFrequency = (uint)current.ChangeFrequency;
						objectGroupObjectExcludedElement.ObjectReferences = current.ObjectRefs;
						objectGroupObjectExcludedElement.CellReferences = current.CellRefs;
						objectGroupObjectExcludedElement.ObjectSize = current.StateSize;
						ObjectGroupObjectExcludedElement element5 = objectGroupObjectExcludedElement;
						writer.Write(element5);
					}
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
			}
			writer.WriteEnd(element2);
			writer.WriteEnd(element);
		}
	}

	protected override DataElement OnClone(SerialNumber serialNumber)
	{
		return new ObjectGroup(base.Id, serialNumber, base.OriginalRevisionSerialNumber, base.SerializedSize, sizeIncludesBaseOverhead: true, _objectStates);
	}

	protected override DataElement OnExcludeHashedData()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		Builder builder = new Builder(base.Id, base.SerialNumber);
		Enumerator<ObjectStateInObjectGroup> enumerator = ObjectStates.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				ObjectStateInObjectGroup current = enumerator.Current;
				if (current is ObjectStateInlinedData)
				{
					builder.AddObject(new ObjectStateExcludedData(current.ObjectId, current.PartitionId, current.ChangeFrequency, current.ObjectRefs, current.CellRefs, current.StateSize));
					Log.WriteTag(23660254u, ComponentId.CellStorage, Log.Level.VerboseEx, "BranchCache: Returning only Hash for {0}: datasize:{1}", current.ObjectId, current.StateSize);
				}
				else
				{
					builder.AddObject(current);
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
		}
		builder.Hashes.Merge(base.Hashes);
		return builder.FinishBuild();
	}

	protected override void OnDiagnosticDump(DiagnosticDumpTable table)
	{
		table.AddRow("Object States", ObjectStates);
		table.AddRow("Total Object Data Size", TotalObjectDataSize.ToString(CultureInfo.InvariantCulture));
		table.AddRow("Total Payload Size", TotalPayloadSize.ToString(CultureInfo.InvariantCulture));
	}

	public override Atom GetHashableData()
	{
		Atom[] array = (from objectstate in ((IEnumerable)GetSortedObjectStates((ObjectStateInObjectGroup objectState) => objectState is ObjectStateInlinedData)).OfType<ObjectStateInlinedData>()
			select objectstate.Data).ToArray();
		if (array.Length == 0)
		{
			return Atom.Empty;
		}
		if (array.Length == 1)
		{
			return array[0];
		}
		return Atom.CreateFromAtoms(array);
	}

	public override uint ComputeCrc32Checksum(uint seed = 0u)
	{
		return ((IEnumerable<ObjectStateInObjectGroup>)GetSortedObjectStates()).Aggregate(base.ComputeCrc32Checksum(seed), (uint current, ObjectStateInObjectGroup objectState) => objectState.ComputeChecksum(current));
	}

	public override ulong ComputeCrc64Checksum(ulong seed = 0uL)
	{
		return ((IEnumerable<ObjectStateInObjectGroup>)GetSortedObjectStates()).Aggregate(base.ComputeCrc64Checksum(seed), (ulong current, ObjectStateInObjectGroup objectState) => objectState.ComputeChecksum64(current));
	}

	public override DataElementNode CreateNode(int refCount)
	{
		return new ObjectGroupNode(this, refCount);
	}

	public override TopologyCreator.NodeFromDataElementCreator GetNodeCreator()
	{
		return new ObjectGroupNodeFromDataElementCreator(this);
	}

	private ObjectGroup(DataElementId id, SerialNumber serialNumber, SerialNumber originalRevisionSerialNumber, ulong size, bool sizeIncludesBaseOverhead, ImmutableList<ObjectStateInObjectGroup> objectStates)
		: base(new DataElementGraphNodeId(id), DataElementType.ObjectGroup, serialNumber, originalRevisionSerialNumber, size, sizeIncludesBaseOverhead)
	{
		_objectStates = objectStates;
	}
}
