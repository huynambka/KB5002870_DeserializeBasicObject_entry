using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using Cobalt.Base.IO;
using Cobalt.Serialization;
using Cobalt.SerializationElements.DataElementElements;

namespace Cobalt;

[DataElement("Object Group Fragment")]
[Serializable]
public sealed class ObjectGroupFragment : DataElementFragment
{
	public class Builder : BuilderBase
	{
		private List<ObjectStateInObjectGroup> _objectStates;

		private ulong _currentDataSize;

		private HashSet<ObjectPartitionId> _objectsAdded;

		private DataElementHashes _hashesOf;

		private ulong _size;

		public DataElementId FragmentOf { get; set; }

		public SerialNumber SerialNumberOf { get; set; }

		public DataElementHashes HashesOf => _hashesOf ?? (_hashesOf = new DataElementHashes());

		public Builder(DataElementId id, SerialNumber serialNumber, bool highConfidenceIntegrity = false)
			: base(id, serialNumber)
		{
			_objectStates = new List<ObjectStateInObjectGroup>();
			if (!highConfidenceIntegrity)
			{
				_objectsAdded = new HashSet<ObjectPartitionId>();
			}
			_size = 20uL;
		}

		public Builder()
			: this(DataElementId.New(), SerialNumber.New())
		{
		}

		public Builder(ObjectGroup objectGroupOf)
			: this(DataElementId.New(), SerialNumber.New())
		{
			FragmentOf = objectGroupOf.Id;
			SerialNumberOf = objectGroupOf.SerialNumber;
			if (objectGroupOf.Hashes != null)
			{
				HashesOf.Merge(objectGroupOf.Hashes);
			}
		}

		public ObjectGroupFragment FinishBuild()
		{
			ObjectGroupFragment result = new ObjectGroupFragment(base.Id, SerialNumber, _size, sizeIncludesBaseOverhead: false, FragmentOf, SerialNumberOf, _hashesOf, ImmutableList.CreateRange<ObjectStateInObjectGroup>((IEnumerable<ObjectStateInObjectGroup>)_objectStates));
			_objectStates = null;
			_objectsAdded = null;
			SetFinished();
			return result;
		}

		public void AddObject(ObjectStateInObjectGroup objectState)
		{
			if (_objectsAdded != null && _objectsAdded.Contains(objectState.ObjectPartitionId))
			{
				throw new ErrorExceptionTag(23659925u, ErrorValue.ObjectGroupDuplicateObjects);
			}
			_objectStates.Add(objectState);
			if (_objectsAdded != null)
			{
				_objectsAdded.Add(objectState.ObjectPartitionId);
			}
			checked
			{
				_size += objectState.StandardSerializedSize;
				_currentDataSize += objectState.DataInThisState;
			}
		}

		public bool ContainsObjectState(ObjectId objectId, PartitionId partitionId)
		{
			return _objectsAdded.Contains(new ObjectPartitionId(objectId, partitionId));
		}

		public ulong GetCurrentDataSize()
		{
			return _currentDataSize;
		}

		public void FromDeserialize(DataElementDeprecatedElement dataElementElement, Action<Atom> sensitiveData = null)
		{
			ObjectGroupFragment2ndElement objectGroupFragment2ndElement = dataElementElement.FindChild<ObjectGroupFragment2ndElement>();
			FragmentOf = objectGroupFragment2ndElement.FragmentOf;
			SerialNumberOf = objectGroupFragment2ndElement.SerialNumberOf;
			SerializationElement[] preAllocSerializationElements = new SerializationElement[5]
			{
				new ObjectGroupFragmentObjectElement(),
				new ObjectGroupFragmentObjectOdbElement(),
				new ObjectGroupFragmentObjectDescElement(),
				new ObjectGroupFragmentObjectExclDescElement(),
				new ObjectGroupFragmentObjectFragmentElement()
			};
			foreach (SerializationElement child in objectGroupFragment2ndElement.Children)
			{
				if (child is ObjectGroupFragmentObjectsElement objectGroupFragmentObjectsElement)
				{
					SerializationElement nextChild;
					while ((nextChild = objectGroupFragmentObjectsElement.GetNextChild(preAllocSerializationElements)) != null)
					{
						if (nextChild is ObjectGroupFragmentObjectElement objectGroupFragmentObjectElement)
						{
							AddObject(new ObjectStateInlinedData(objectGroupFragmentObjectElement.ObjectId, (PartitionId)checked((int)objectGroupFragmentObjectElement.PartitionId), (ObjectChangeFrequency)checked((int)objectGroupFragmentObjectElement.ChangeFrequency), objectGroupFragmentObjectElement.ObjectReferences, objectGroupFragmentObjectElement.CellReferences, objectGroupFragmentObjectElement.Data));
							sensitiveData?.Invoke(objectGroupFragmentObjectElement.Data);
						}
						if (nextChild is ObjectGroupFragmentObjectOdbElement objectGroupFragmentObjectOdbElement)
						{
							AddObject(new ObjectStateOdbData(objectGroupFragmentObjectOdbElement.ObjectId, (PartitionId)checked((int)objectGroupFragmentObjectOdbElement.PartitionId), (ObjectChangeFrequency)checked((int)objectGroupFragmentObjectOdbElement.ChangeFrequency), objectGroupFragmentObjectOdbElement.ObjectReferences, objectGroupFragmentObjectOdbElement.CellReferences, objectGroupFragmentObjectOdbElement.ObjectDataBlobId));
						}
						if (nextChild is ObjectGroupFragmentObjectDescElement objectGroupFragmentObjectDescElement)
						{
							AddObject(new ObjectStateNoData(objectGroupFragmentObjectDescElement.ObjectId, (PartitionId)checked((int)objectGroupFragmentObjectDescElement.PartitionId), (ObjectChangeFrequency)checked((int)objectGroupFragmentObjectDescElement.ChangeFrequency), objectGroupFragmentObjectDescElement.ObjectReferences, objectGroupFragmentObjectDescElement.CellReferences, objectGroupFragmentObjectDescElement.DataSize));
						}
						if (nextChild is ObjectGroupFragmentObjectExclDescElement objectGroupFragmentObjectExclDescElement)
						{
							AddObject(new ObjectStateExcludedData(objectGroupFragmentObjectExclDescElement.ObjectId, (PartitionId)checked((int)objectGroupFragmentObjectExclDescElement.PartitionId), (ObjectChangeFrequency)checked((int)objectGroupFragmentObjectExclDescElement.ChangeFrequency), objectGroupFragmentObjectExclDescElement.ObjectReferences, objectGroupFragmentObjectExclDescElement.CellReferences, objectGroupFragmentObjectExclDescElement.DataSize));
						}
						if (nextChild is ObjectGroupFragmentObjectFragmentElement objectGroupFragmentObjectFragmentElement)
						{
							AddObject(new ObjectStatePartialData(objectGroupFragmentObjectFragmentElement.ObjectId, (PartitionId)checked((int)objectGroupFragmentObjectFragmentElement.PartitionId), (ObjectChangeFrequency)checked((int)objectGroupFragmentObjectFragmentElement.ChangeFrequency), objectGroupFragmentObjectFragmentElement.ObjectReferences, objectGroupFragmentObjectFragmentElement.CellReferences, new DataFragment(objectGroupFragmentObjectFragmentElement.DataSize, objectGroupFragmentObjectFragmentElement.FragmentRange, objectGroupFragmentObjectFragmentElement.FragmentData)));
							sensitiveData?.Invoke(objectGroupFragmentObjectFragmentElement.FragmentData);
						}
					}
				}
				if (child is DataElementHashElement element)
				{
					HashesOf.Add(element.GetHash());
				}
			}
		}

		public void FromDeserialize(ObjectGroupFragmentElement objectGroupFragmentElement, Action<Atom> sensitiveData = null)
		{
			ObjectGroupFragment2ndElement objectGroupFragment2ndElement = objectGroupFragmentElement.FindChild<ObjectGroupFragment2ndElement>();
			FragmentOf = objectGroupFragment2ndElement.FragmentOf;
			SerialNumberOf = objectGroupFragment2ndElement.SerialNumberOf;
			SerializationElement[] preAllocSerializationElements = new SerializationElement[5]
			{
				new ObjectGroupFragmentObjectElement(),
				new ObjectGroupFragmentObjectOdbElement(),
				new ObjectGroupFragmentObjectDescElement(),
				new ObjectGroupFragmentObjectExclDescElement(),
				new ObjectGroupFragmentObjectFragmentElement()
			};
			foreach (SerializationElement child in objectGroupFragment2ndElement.Children)
			{
				if (child is ObjectGroupFragmentObjectsElement objectGroupFragmentObjectsElement)
				{
					SerializationElement nextChild;
					while ((nextChild = objectGroupFragmentObjectsElement.GetNextChild(preAllocSerializationElements)) != null)
					{
						if (nextChild is ObjectGroupFragmentObjectElement objectGroupFragmentObjectElement)
						{
							AddObject(new ObjectStateInlinedData(objectGroupFragmentObjectElement.ObjectId, (PartitionId)checked((int)objectGroupFragmentObjectElement.PartitionId), (ObjectChangeFrequency)checked((int)objectGroupFragmentObjectElement.ChangeFrequency), objectGroupFragmentObjectElement.ObjectReferences, objectGroupFragmentObjectElement.CellReferences, objectGroupFragmentObjectElement.Data));
							sensitiveData?.Invoke(objectGroupFragmentObjectElement.Data);
						}
						if (nextChild is ObjectGroupFragmentObjectOdbElement objectGroupFragmentObjectOdbElement)
						{
							AddObject(new ObjectStateOdbData(objectGroupFragmentObjectOdbElement.ObjectId, (PartitionId)checked((int)objectGroupFragmentObjectOdbElement.PartitionId), (ObjectChangeFrequency)checked((int)objectGroupFragmentObjectOdbElement.ChangeFrequency), objectGroupFragmentObjectOdbElement.ObjectReferences, objectGroupFragmentObjectOdbElement.CellReferences, objectGroupFragmentObjectOdbElement.ObjectDataBlobId));
						}
						if (nextChild is ObjectGroupFragmentObjectDescElement objectGroupFragmentObjectDescElement)
						{
							AddObject(new ObjectStateNoData(objectGroupFragmentObjectDescElement.ObjectId, (PartitionId)checked((int)objectGroupFragmentObjectDescElement.PartitionId), (ObjectChangeFrequency)checked((int)objectGroupFragmentObjectDescElement.ChangeFrequency), objectGroupFragmentObjectDescElement.ObjectReferences, objectGroupFragmentObjectDescElement.CellReferences, objectGroupFragmentObjectDescElement.DataSize));
						}
						if (nextChild is ObjectGroupFragmentObjectExclDescElement objectGroupFragmentObjectExclDescElement)
						{
							AddObject(new ObjectStateExcludedData(objectGroupFragmentObjectExclDescElement.ObjectId, (PartitionId)checked((int)objectGroupFragmentObjectExclDescElement.PartitionId), (ObjectChangeFrequency)checked((int)objectGroupFragmentObjectExclDescElement.ChangeFrequency), objectGroupFragmentObjectExclDescElement.ObjectReferences, objectGroupFragmentObjectExclDescElement.CellReferences, objectGroupFragmentObjectExclDescElement.DataSize));
						}
						if (nextChild is ObjectGroupFragmentObjectFragmentElement objectGroupFragmentObjectFragmentElement)
						{
							AddObject(new ObjectStatePartialData(objectGroupFragmentObjectFragmentElement.ObjectId, (PartitionId)checked((int)objectGroupFragmentObjectFragmentElement.PartitionId), (ObjectChangeFrequency)checked((int)objectGroupFragmentObjectFragmentElement.ChangeFrequency), objectGroupFragmentObjectFragmentElement.ObjectReferences, objectGroupFragmentObjectFragmentElement.CellReferences, new DataFragment(objectGroupFragmentObjectFragmentElement.DataSize, objectGroupFragmentObjectFragmentElement.FragmentRange, objectGroupFragmentObjectFragmentElement.FragmentData)));
							sensitiveData?.Invoke(objectGroupFragmentObjectFragmentElement.FragmentData);
						}
					}
				}
				if (child is DataElementHashElement element)
				{
					HashesOf.Add(element.GetHash());
				}
			}
		}
	}

	public class FragmentsForStatesBuilder : BuilderBase
	{
		private readonly ObjectGroup _fragmentOf;

		private readonly ulong _fragmentSize;

		private readonly HashSet<ObjectPartitionId> _leafMissingObjects;

		private bool _haveGoneOverQuota;

		private Builder _currentFragmentBuilder;

		private List<Tuple<ObjectGroupFragment, FragmentReason>> _builtFragments;

		private Builder CurrentFragmentBuilder
		{
			get
			{
				EnsureCurrentFragmentBuilder();
				return _currentFragmentBuilder;
			}
		}

		public FragmentsForStatesBuilder(DataElementId id, SerialNumber serialNumber, ObjectGroup fragmentOf, ulong fragmentSize)
			: base(id, serialNumber)
		{
			_fragmentOf = fragmentOf;
			_fragmentSize = fragmentSize;
			_leafMissingObjects = new HashSet<ObjectPartitionId>();
			_builtFragments = new List<Tuple<ObjectGroupFragment, FragmentReason>>();
		}

		public FragmentsForStatesBuilder(ObjectGroup dataElementOf, ulong fragmentSize)
			: this(DataElementId.New(), SerialNumber.New(), dataElementOf, fragmentSize)
		{
		}

		public ICollection<Tuple<ObjectGroupFragment, FragmentReason>> FinishBuild(bool ensureAtLeastOne)
		{
			if (ensureAtLeastOne && _builtFragments.Count == 0)
			{
				EnsureCurrentFragmentBuilder();
			}
			FinishCurrentFragmentBuilder();
			List<Tuple<ObjectGroupFragment, FragmentReason>> builtFragments = _builtFragments;
			_builtFragments = null;
			SetFinished();
			return builtFragments;
		}

		public void ExcludeObject(ObjectPartitionId objectPartitionId)
		{
			if (_builtFragments.Count > 0 || _currentFragmentBuilder != null)
			{
				throw new InvalidOperationException("Must be called prior to adding objects");
			}
			_leafMissingObjects.Add(objectPartitionId);
		}

		public void AddObjectState(ObjectStateInObjectGroup objectState)
		{
			if (_leafMissingObjects.Contains(objectState.ObjectPartitionId))
			{
				throw new ArgumentException("Object cannot have been added as leaf object missing");
			}
			if (objectState is ObjectStateOdbData)
			{
				CurrentFragmentBuilder.AddObject(objectState);
				return;
			}
			if (!(objectState is ObjectStateInlinedData objectStateInlinedData))
			{
				throw new ArgumentException("ObjectState must be ObjectStateOdbData or ObjectStateInlinedData", "objectState");
			}
			if (objectStateInlinedData.Data.Length == 0)
			{
				CurrentFragmentBuilder.AddObject(objectState);
				return;
			}
			checked
			{
				ulong num = (ulong)objectStateInlinedData.Data.Length;
				ulong num2 = 0uL;
				while (num2 < num)
				{
					ulong currentDataSize = CurrentFragmentBuilder.GetCurrentDataSize();
					ulong num3 = ((_fragmentSize > currentDataSize) ? (_fragmentSize - currentDataSize) : 0);
					if (num3 == 0)
					{
						_haveGoneOverQuota = true;
						FinishCurrentFragmentBuilder();
						num3 = _fragmentSize;
					}
					Range range = Range.CreateFromFirstAndSize(num2, Math.Min(num - num2, num3));
					if (range.First == 0 && range.Length == num)
					{
						CurrentFragmentBuilder.AddObject(objectState);
					}
					else
					{
						CurrentFragmentBuilder.AddObject(new ObjectStatePartialData(objectState.ObjectId, objectState.PartitionId, objectState.ChangeFrequency, objectState.ObjectRefs, objectState.CellRefs, new DataFragment(num, range, objectStateInlinedData.Data.MakeAtom(range))));
					}
					num2 = range.Max;
				}
			}
		}

		private void EnsureCurrentFragmentBuilder()
		{
			if (_currentFragmentBuilder == null)
			{
				_currentFragmentBuilder = new Builder(_fragmentOf);
			}
		}

		private void FinishCurrentFragmentBuilder()
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			if (_currentFragmentBuilder == null)
			{
				return;
			}
			Enumerator<ObjectStateInObjectGroup> enumerator = _fragmentOf.ObjectStates.GetEnumerator();
			checked
			{
				try
				{
					while (enumerator.MoveNext())
					{
						ObjectStateInObjectGroup current = enumerator.Current;
						if (_currentFragmentBuilder.ContainsObjectState(current.ObjectId, current.PartitionId))
						{
							continue;
						}
						if (current is ObjectStateOdbData)
						{
							_currentFragmentBuilder.AddObject(current);
							continue;
						}
						ObjectStateInlinedData objectStateInlinedData = (ObjectStateInlinedData)current;
						if (_leafMissingObjects.Contains(objectStateInlinedData.ObjectPartitionId))
						{
							_currentFragmentBuilder.AddObject(new ObjectStateExcludedData(objectStateInlinedData.ObjectId, objectStateInlinedData.PartitionId, objectStateInlinedData.ChangeFrequency, objectStateInlinedData.ObjectRefs, objectStateInlinedData.CellRefs, (ulong)objectStateInlinedData.Data.Length));
						}
						else
						{
							_currentFragmentBuilder.AddObject(new ObjectStateNoData(objectStateInlinedData.ObjectId, objectStateInlinedData.PartitionId, objectStateInlinedData.ChangeFrequency, objectStateInlinedData.ObjectRefs, objectStateInlinedData.CellRefs, (ulong)objectStateInlinedData.Data.Length));
						}
					}
				}
				finally
				{
					((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
				}
				_builtFragments.Add(new Tuple<ObjectGroupFragment, FragmentReason>(_currentFragmentBuilder.FinishBuild(), _haveGoneOverQuota ? FragmentReason.OverQuota : FragmentReason.Nil));
				_currentFragmentBuilder = null;
			}
		}
	}

	private const ulong SizeOverheadOfThis = 20uL;

	private readonly ImmutableList<ObjectStateInObjectGroup> _objectStates;

	public ImmutableList<ObjectStateInObjectGroup> ObjectStates => _objectStates;

	public override ulong TotalObjectDataSize => ((IEnumerable<ObjectStateInObjectGroup>)_objectStates).Aggregate(0uL, (ulong current, ObjectStateInObjectGroup objectState) => checked(current + objectState.DataInThisState));

	public override ulong SerializedSizeOf => ((IEnumerable<ObjectStateInObjectGroup>)_objectStates).Where((ObjectStateInObjectGroup state) => state.KnowsSize).Aggregate(0uL, (ulong acc, ObjectStateInObjectGroup state) => checked(acc + state.StateSize));

	public ImmutableList<ObjectStateInObjectGroup> GetSortedObjectStates(Func<ObjectStateInObjectGroup, bool> predicate = null)
	{
		ImmutableList<ObjectStateInObjectGroup> val = ((predicate != null) ? ImmutableList.CreateRange<ObjectStateInObjectGroup>(((IEnumerable<ObjectStateInObjectGroup>)ObjectStates).Where(predicate)) : ImmutableList.CreateRange<ObjectStateInObjectGroup>((IEnumerable<ObjectStateInObjectGroup>)ObjectStates));
		return val.Sort((Comparison<ObjectStateInObjectGroup>)((ObjectStateInObjectGroup state1, ObjectStateInObjectGroup state2) => state1.ObjectPartitionId.CompareTo(state2.ObjectPartitionId)));
	}

	public override uint ComputeCrc32Checksum(uint seed = 0u)
	{
		return ((IEnumerable<ObjectStateInObjectGroup>)GetSortedObjectStates()).Aggregate(base.ComputeCrc32Checksum(seed), (uint current, ObjectStateInObjectGroup objectState) => objectState.ComputeChecksum(current));
	}

	public override ulong ComputeCrc64Checksum(ulong seed = 0uL)
	{
		return ((IEnumerable<ObjectStateInObjectGroup>)GetSortedObjectStates()).Aggregate(base.ComputeCrc64Checksum(seed), (ulong current, ObjectStateInObjectGroup objectState) => objectState.ComputeChecksum64(current));
	}

	public override TopologyCreator.NodeFromDataElementCreator GetNodeCreator()
	{
		throw new NotSupportedException();
	}

	protected override DataElement OnClone(SerialNumber serialNumber)
	{
		return new ObjectGroupFragment(base.Id, serialNumber, base.SerializedSize, sizeIncludesBaseOverhead: true, FragmentOf, base.SerialNumberOf, new DataElementHashes(), _objectStates);
	}

	protected override void OnSerialize(SerializationWriter writer)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		ObjectGroupFragmentElement element = new ObjectGroupFragmentElement();
		writer.WriteStart(element);
		ObjectGroupFragment2ndElement objectGroupFragment2ndElement = new ObjectGroupFragment2ndElement();
		objectGroupFragment2ndElement.FragmentOf = FragmentOf;
		objectGroupFragment2ndElement.SerialNumberOf = base.SerialNumberOf;
		ObjectGroupFragment2ndElement element2 = objectGroupFragment2ndElement;
		writer.WriteStart(element2);
		ObjectGroupFragmentObjectsElement element3 = new ObjectGroupFragmentObjectsElement();
		writer.WriteStart(element3);
		Enumerator<ObjectStateInObjectGroup> enumerator = _objectStates.GetEnumerator();
		checked
		{
			try
			{
				while (enumerator.MoveNext())
				{
					ObjectStateInObjectGroup current = enumerator.Current;
					if (current is ObjectStateInlinedData)
					{
						ObjectStateInlinedData objectStateInlinedData = (ObjectStateInlinedData)current;
						ObjectGroupFragmentObjectElement objectGroupFragmentObjectElement = new ObjectGroupFragmentObjectElement();
						objectGroupFragmentObjectElement.ObjectId = objectStateInlinedData.ObjectId;
						objectGroupFragmentObjectElement.PartitionId = (uint)objectStateInlinedData.PartitionId;
						objectGroupFragmentObjectElement.ChangeFrequency = (ulong)objectStateInlinedData.ChangeFrequency;
						objectGroupFragmentObjectElement.ObjectReferences = objectStateInlinedData.ObjectRefs;
						objectGroupFragmentObjectElement.CellReferences = objectStateInlinedData.CellRefs;
						objectGroupFragmentObjectElement.Data = objectStateInlinedData.Data;
						ObjectGroupFragmentObjectElement element4 = objectGroupFragmentObjectElement;
						writer.Write(element4);
						continue;
					}
					if (current is ObjectStateOdbData)
					{
						ObjectStateOdbData objectStateOdbData = (ObjectStateOdbData)current;
						ObjectGroupFragmentObjectOdbElement objectGroupFragmentObjectOdbElement = new ObjectGroupFragmentObjectOdbElement();
						objectGroupFragmentObjectOdbElement.ObjectId = objectStateOdbData.ObjectId;
						objectGroupFragmentObjectOdbElement.PartitionId = (uint)objectStateOdbData.PartitionId;
						objectGroupFragmentObjectOdbElement.ChangeFrequency = (ulong)objectStateOdbData.ChangeFrequency;
						objectGroupFragmentObjectOdbElement.ObjectReferences = objectStateOdbData.ObjectRefs;
						objectGroupFragmentObjectOdbElement.CellReferences = objectStateOdbData.CellRefs;
						objectGroupFragmentObjectOdbElement.ObjectDataBlobId = objectStateOdbData.OdbId;
						ObjectGroupFragmentObjectOdbElement element5 = objectGroupFragmentObjectOdbElement;
						writer.Write(element5);
						continue;
					}
					if (current is ObjectStateExcludedData)
					{
						ObjectStateExcludedData objectStateExcludedData = (ObjectStateExcludedData)current;
						ObjectGroupFragmentObjectExclDescElement objectGroupFragmentObjectExclDescElement = new ObjectGroupFragmentObjectExclDescElement();
						objectGroupFragmentObjectExclDescElement.ObjectId = objectStateExcludedData.ObjectId;
						objectGroupFragmentObjectExclDescElement.PartitionId = (uint)objectStateExcludedData.PartitionId;
						objectGroupFragmentObjectExclDescElement.ChangeFrequency = (ulong)objectStateExcludedData.ChangeFrequency;
						objectGroupFragmentObjectExclDescElement.ObjectReferences = objectStateExcludedData.ObjectRefs;
						objectGroupFragmentObjectExclDescElement.CellReferences = objectStateExcludedData.CellRefs;
						objectGroupFragmentObjectExclDescElement.DataSize = objectStateExcludedData.DataSize;
						ObjectGroupFragmentObjectExclDescElement element6 = objectGroupFragmentObjectExclDescElement;
						writer.Write(element6);
						continue;
					}
					if (current is ObjectStateNoData)
					{
						ObjectStateNoData objectStateNoData = (ObjectStateNoData)current;
						ObjectGroupFragmentObjectDescElement objectGroupFragmentObjectDescElement = new ObjectGroupFragmentObjectDescElement();
						objectGroupFragmentObjectDescElement.ObjectId = objectStateNoData.ObjectId;
						objectGroupFragmentObjectDescElement.PartitionId = (uint)objectStateNoData.PartitionId;
						objectGroupFragmentObjectDescElement.ChangeFrequency = (ulong)objectStateNoData.ChangeFrequency;
						objectGroupFragmentObjectDescElement.ObjectReferences = objectStateNoData.ObjectRefs;
						objectGroupFragmentObjectDescElement.CellReferences = objectStateNoData.CellRefs;
						objectGroupFragmentObjectDescElement.DataSize = objectStateNoData.DataSize;
						ObjectGroupFragmentObjectDescElement element7 = objectGroupFragmentObjectDescElement;
						writer.Write(element7);
						continue;
					}
					if (current is ObjectStatePartialData)
					{
						ObjectStatePartialData objectStatePartialData = (ObjectStatePartialData)current;
						ObjectGroupFragmentObjectFragmentElement objectGroupFragmentObjectFragmentElement = new ObjectGroupFragmentObjectFragmentElement();
						objectGroupFragmentObjectFragmentElement.ObjectId = objectStatePartialData.ObjectId;
						objectGroupFragmentObjectFragmentElement.PartitionId = (uint)objectStatePartialData.PartitionId;
						objectGroupFragmentObjectFragmentElement.ChangeFrequency = (ulong)objectStatePartialData.ChangeFrequency;
						objectGroupFragmentObjectFragmentElement.ObjectReferences = objectStatePartialData.ObjectRefs;
						objectGroupFragmentObjectFragmentElement.CellReferences = objectStatePartialData.CellRefs;
						objectGroupFragmentObjectFragmentElement.DataSize = objectStatePartialData.Data.TotalSize;
						objectGroupFragmentObjectFragmentElement.FragmentRange = objectStatePartialData.Data.FragmentRange;
						objectGroupFragmentObjectFragmentElement.FragmentData = objectStatePartialData.Data.FragmentData;
						ObjectGroupFragmentObjectFragmentElement element8 = objectGroupFragmentObjectFragmentElement;
						writer.Write(element8);
						continue;
					}
					throw new CatastrophicBugException("Missing case");
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
			}
			writer.WriteEnd(element3);
			if (base.HashesOf != null)
			{
				DataElementHash hash = base.HashesOf.GetHash(HashingScheme.WindowsBranchCache);
				if (!hash.IsNil)
				{
					DataElementHashElement element9 = new DataElementHashElement();
					element9.SetHash(hash);
					writer.Write(element9);
				}
			}
			writer.WriteEnd(element2);
			writer.WriteEnd(element);
		}
	}

	protected override void OnDiagnosticDump(DiagnosticDumpTable table)
	{
		base.OnDiagnosticDump(table);
		table.AddRow("Object States", ObjectStates);
		table.AddRow("Total Object Data Size", TotalObjectDataSize.ToString(CultureInfo.InvariantCulture));
	}

	public override DataElementFragment CloneFragment(SerialNumber serialNumber, SerialNumber serialNumberOf)
	{
		return new ObjectGroupFragment(base.Id, serialNumber, base.SerializedSize, sizeIncludesBaseOverhead: true, FragmentOf, serialNumberOf, base.HashesOf, _objectStates);
	}

	private ObjectGroupFragment(DataElementId id, SerialNumber serialNumber, ulong size, bool sizeIncludesBaseOverhead, DataElementId fragmentOf, SerialNumber serialNumberOf, DataElementHashes hashesOf, ImmutableList<ObjectStateInObjectGroup> objectStates)
		: base(new DataElementGraphNodeId(id), DataElementType.ObjectGroupFragment, serialNumber, SerialNumber.Nil, size, sizeIncludesBaseOverhead, DataElementType.ObjectGroup, fragmentOf, serialNumberOf, hashesOf)
	{
		if (fragmentOf.IsNil)
		{
			throw new ErrorExceptionTag(23659926u, ErrorValue.FragmentInvalid);
		}
		_objectStates = objectStates;
	}
}
