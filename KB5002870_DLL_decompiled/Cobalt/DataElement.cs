using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Cobalt.Base;
using Cobalt.Base.Graphing;
using Cobalt.Base.IO;
using Cobalt.BinarySerialization;
using Cobalt.PerformanceTracing;
using Cobalt.Reflection;
using Cobalt.Serialization;
using Cobalt.SerializationElements.DataElementElements;
using Cobalt.SerializationElements.DataElementGraphOnStoreElements.DataElementSerialization;
using Cobalt.SerializationElements.GuidTable;

namespace Cobalt;

[Serializable]
public abstract class DataElement : IDiagnosticDumpable
{
	public class DefaultNodeCreator : TopologyCreator.NodeFromDataElementCreator
	{
		private readonly DataElement _dataElement;

		private readonly DataElementNode _node;

		public override DataElementGraphNode Node => _node;

		public DefaultNodeCreator(DataElement dataElement)
			: base(dataElement)
		{
			_dataElement = dataElement;
			_node = dataElement.CreateNode(0);
		}

		protected override void OnFinish(PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.NodeGetter nodeGetter)
		{
			_node.FinishConstructFromDataElement(_dataElement, nodeGetter);
		}
	}

	public class BuilderBase
	{
		protected SerialNumber SerialNumber;

		protected SerialNumber OriginalRevisionSerialNumber;

		private DataElementGraphNodeId _id;

		private bool _isFinished;

		public bool IsFinished => _isFinished;

		public DataElementGraphNodeId DataElementGraphNodeId => _id;

		public DataElementId Id => _id.AsDataElementId;

		protected BuilderBase(DataElementGraphNodeId id, SerialNumber serialNumber)
		{
			_id = id;
			SerialNumber = serialNumber;
			_isFinished = false;
			OriginalRevisionSerialNumber = SerialNumber.Nil;
		}

		protected BuilderBase(DataElementId id, SerialNumber serialNumber)
			: this(new DataElementGraphNodeId(id), serialNumber)
		{
		}

		public void SetOriginalRevisionSerialNumber(SerialNumber serialNumber)
		{
			OriginalRevisionSerialNumber = serialNumber;
		}

		protected void SetFinished()
		{
			_id = DataElementGraphNodeId.Nil;
			SerialNumber = SerialNumber.Nil;
			OriginalRevisionSerialNumber = SerialNumber.Nil;
			_isFinished = true;
		}
	}

	internal const uint DataElementBlobSignature = 776876730u;

	private const ulong SizeOverheadOfThis = 30uL;

	private static readonly IdNamespace DataElementBlobIdNamespace = new IdNamespace
	{
		{
			typeof(DataElementBlobElement),
			1
		},
		{
			typeof(DataElementDeprecatedElement),
			2
		},
		{
			typeof(DataElementSerializationElement),
			3
		}
	};

	protected readonly DataElementGraphNodeId _id;

	private readonly DataElementType _type;

	private readonly SerialNumber _serialNumber;

	private readonly SerialNumber _originalRevisionSerialNumber;

	private readonly DataElementHashes _hashes;

	private ulong _size;

	private bool _haveAddedBaseOverhead;

	public DataElementGraphNodeId DataElementGraphNodeId => _id;

	public DataElementId Id => _id.AsDataElementId;

	public DataElementType Type => _type;

	public virtual bool IsEphemeral => false;

	public virtual bool IsIncomplete => false;

	public SerialNumber SerialNumber => _serialNumber;

	public SerialNumber OriginalRevisionSerialNumber => _originalRevisionSerialNumber;

	public virtual DataElementId IdOrFragmentOfId
	{
		get
		{
			if (!(this is DataElementFragment dataElementFragment))
			{
				return Id;
			}
			return dataElementFragment.FragmentOf;
		}
	}

	public IEnumerable<DataElementGraphNodeId> References => ((IEnumerable<DataElementId>)DataElementReferences).Select((DataElementId x) => new DataElementGraphNodeId(x)).Concat(((IEnumerable<IndexNodeId>)IndexNodeReferences).Select((IndexNodeId x) => new DataElementGraphNodeId(x)));

	public virtual ImmutableList<DataElementId> DataElementReferences => ImmutableList<DataElementId>.Empty;

	public virtual ImmutableList<IndexNodeId> IndexNodeReferences => ImmutableList<IndexNodeId>.Empty;

	public virtual ulong TotalObjectDataSize => 0uL;

	public ulong SerializedSize
	{
		get
		{
			checked
			{
				if (!_haveAddedBaseOverhead)
				{
					_size += 30 + DataElementId.StandardSerializedSize + SerialNumber.StandardSerializedSize;
					if (!(this is ObjectGroup))
					{
						_size += ((IEnumerable<IndexNodeId>)IndexNodeReferences).Aggregate(0uL, (ulong acc, IndexNodeId key) => acc + key.StandardSerializedSize);
					}
					_haveAddedBaseOverhead = true;
				}
				return _size;
			}
		}
	}

	public DataElementHashes Hashes => _hashes;

	public FormattedString DiagnosticDumpName => new FormattedString("{0}, Id={1}", GetAttribute.GetSingleCustomAttribute<DataElementAttribute>(GetType()).Name, Id);

	public virtual Atom GetHashableData()
	{
		return null;
	}

	public virtual uint ComputeCrc32Checksum(uint seed = 0u)
	{
		uint num = Crc32.ComputeChecksum(_id.Value.ToLegacyByteArray(), seed);
		return Crc32.ComputeChecksum(checked((int)BinaryDataElementType.ToBinaryId(_type)), ~num);
	}

	public virtual ulong ComputeCrc64Checksum(ulong seed = 0uL)
	{
		ulong seedCrc = Crc64.ComputeChecksum(_id.Value.ToLegacyByteArray(), seed);
		return Crc64.ComputeChecksum(checked((int)BinaryDataElementType.ToBinaryId(_type)), seedCrc);
	}

	public DataElement Clone(SerialNumber serialNumber, bool includeHashes = true)
	{
		DataElement dataElement = OnClone(serialNumber);
		if (includeHashes)
		{
			dataElement.Hashes.Merge(Hashes);
		}
		return dataElement;
	}

	public virtual DataElementNode CreateNode(int refCount)
	{
		throw new NotImplementedException();
	}

	public virtual TopologyCreator.NodeFromDataElementCreator GetNodeCreator()
	{
		return new DefaultNodeCreator(this);
	}

	public void Serialize(SerializationWriter writer, bool enableLocalIdCompression, int elementId = 0)
	{
		GuidTable guidTable = null;
		if (enableLocalIdCompression)
		{
			GuidTable.Builder builder = new GuidTable.Builder();
			builder.BuildHistogramAndAddGuids(new ArrayGuid[2]
			{
				Id.Value.AsExtendedGuid.Guid,
				SerialNumber.Guid
			}, ((IEnumerable<DataElementId>)DataElementReferences).Select((DataElementId x) => x.Value.AsExtendedGuid.Guid), KeyReferencesGuids());
			guidTable = builder.FinishBuild();
		}
		using (new PushLocalGuidTable(guidTable))
		{
			DataElementSerializationElement element = new DataElementSerializationElement();
			writer.WriteStart(element, elementId);
			guidTable?.Serialize(writer, 0);
			writer.Write(new DataElementInfoElement
			{
				Id = DataElementGraphNodeId,
				Type = BinaryDataElementType.ToBinaryId(Type),
				SerialNumber = SerialNumber
			});
			DataElementHash hash = _hashes.GetHash(HashingScheme.WindowsBranchCache);
			if (!hash.IsNil)
			{
				DataElementHashElement element2 = new DataElementHashElement();
				element2.SetHash(hash);
				writer.Write(element2);
			}
			if (!OriginalRevisionSerialNumber.IsNil)
			{
				writer.Write(new OriginalRevisionSerialNumberElement
				{
					SerialNumber = OriginalRevisionSerialNumber
				});
			}
			OnSerialize(writer);
			writer.WriteEnd(element);
		}
	}

	public Atom SerializeDataElement(bool enableLocalIdCompression)
	{
		AtomBuilder atomBuilder = new AtomBuilder();
		BinarySerializationWriter binarySerializationWriter = new BinarySerializationWriter(atomBuilder, 776876730u);
		using (new PushIdNamespace(DataElementBlobIdNamespace))
		{
			DataElementBlobElement dataElementBlobElement = new DataElementBlobElement();
			dataElementBlobElement.ReservedMustBeTrue = true;
			dataElementBlobElement.ReservedMustBeZero = 0uL;
			DataElementBlobElement element = dataElementBlobElement;
			binarySerializationWriter.WriteStart(element);
			if (!(this is DataElementFragment) && IsIncomplete)
			{
				Log.WriteTag(23660238u, ComponentId.DataElementGraph, Log.Level.Critical, "InternalImplementationFailure SerializeDataElement encountered non-fragmented marked as incomplete");
				throw new ErrorExceptionTag(23660239u, ErrorValue.InternalImplementationFailure24, "InternalImplementationFailure SerializeDataElement encountered non-fragmented marked as incomplete");
			}
			Serialize(binarySerializationWriter, enableLocalIdCompression);
			binarySerializationWriter.WriteEnd(element);
			binarySerializationWriter.Flush();
			return atomBuilder.FinishBuild();
		}
	}

	public static DataElement DataElementFromBlob(Atom blobData, bool nullIfNotDataElement, Action<Atom> sensitiveData = null)
	{
		using (new PushIdNamespace(DataElementBlobIdNamespace))
		{
			DataElementBlobElement dataElementBlobElement = DataElementBlobElement.Read(776876730u, blobData, nullIfNotDataElement);
			if (dataElementBlobElement == null)
			{
				if (nullIfNotDataElement)
				{
					return null;
				}
				throw new ErrorExceptionTag(23660240u, ErrorValue.DataElementGraphCorruptBlobShouldBeDataElement);
			}
			DataElementSerializationElement dataElementSerializationElement = new DataElementSerializationElement();
			while (true)
			{
				SerializationElement nextChild = dataElementBlobElement.GetNextChild(dataElementSerializationElement);
				if (nextChild == null)
				{
					break;
				}
				if (nextChild is DataElementDeprecatedElement)
				{
					return DeserializeDataElement((DataElementDeprecatedElement)nextChild, excludedStateOk: false);
				}
				if (nextChild is DataElementSerializationElement)
				{
					return DeserializeDataElement((DataElementSerializationElement)nextChild, excludedStateOk: false, null, highConfidenceIntegrity: true, sensitiveData);
				}
			}
			throw new ErrorExceptionTag(23660241u, ErrorValue.InvalidSerialization);
		}
	}

	public static DataElement DeserializeDataElement(DataElementSerializationElement dataElementSerializationElement, bool excludedStateOk, SerialNumber? serialNumberToUse = null, bool highConfidenceIntegrity = false, Action<Atom> sensitiveData = null)
	{
		using (ComponentTracer.Create(ComponentId.DataElementDeserialization, "DeserializeDataElement", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\DataElementStorage\\DataElements.cs", 552))
		{
			DataElementInfoElement dataElementInfoElement = null;
			DataElementHashes dataElementHashes = new DataElementHashes();
			bool flag = false;
			SerialNumber originalRevisionSerialNumber = SerialNumber.Nil;
			using (PushLocalGuidTable pushLocalGuidTable = new PushLocalGuidTable())
			{
				while (true)
				{
					SerializationElement nextChild = dataElementSerializationElement.GetNextChild();
					if (nextChild == null)
					{
						break;
					}
					if (nextChild is GuidTableElement guidTableElement)
					{
						if (flag)
						{
							throw new ErrorExceptionTag(23660242u, ErrorValue.InvalidSerialization);
						}
						pushLocalGuidTable.GuidTable = GuidTable.FromSerialization(guidTableElement);
						flag = true;
					}
					if (nextChild is DataElementInfoElement dataElementInfoElement2)
					{
						if (dataElementInfoElement != null)
						{
							throw new ErrorExceptionTag(23660243u, ErrorValue.InvalidSerialization);
						}
						dataElementInfoElement = dataElementInfoElement2;
					}
					if (nextChild is DataElementHashElement element)
					{
						dataElementHashes.Add(element.GetHash());
					}
					if (nextChild is OriginalRevisionSerialNumberElement originalRevisionSerialNumberElement)
					{
						originalRevisionSerialNumber = originalRevisionSerialNumberElement.SerialNumber;
					}
					if (nextChild is DelayLoadedSerializationElement delayLoadedSerializationElement)
					{
						if (dataElementInfoElement == null)
						{
							throw new ErrorExceptionTag(23660244u, ErrorValue.InvalidSerialization);
						}
						DataElement dataElement;
						switch (BinaryDataElementType.ToDataElementId(dataElementInfoElement.Type))
						{
						case DataElementType.StorageIndex:
						{
							StorageIndex.Builder builder3 = new StorageIndex.Builder(dataElementInfoElement.Id.AsDataElementId, serialNumberToUse ?? dataElementInfoElement.SerialNumber);
							builder3.FromDeserialize(delayLoadedSerializationElement.Cast<StorageIndexDataElement>());
							dataElement = builder3.FinishBuild();
							break;
						}
						case DataElementType.StorageManifest:
						{
							StorageManifest.Builder builder6 = new StorageManifest.Builder(dataElementInfoElement.Id.AsDataElementId, serialNumberToUse ?? dataElementInfoElement.SerialNumber);
							builder6.FromDeserialize(delayLoadedSerializationElement.Cast<StorageManifestDataElement>());
							dataElement = builder6.FinishBuild();
							break;
						}
						case DataElementType.CellManifest:
						{
							CellManifest.Builder builder4 = new CellManifest.Builder(dataElementInfoElement.Id.AsDataElementId, serialNumberToUse ?? dataElementInfoElement.SerialNumber);
							builder4.FromDeserialize(delayLoadedSerializationElement.Cast<CellManifestDataElement>());
							dataElement = builder4.FinishBuild();
							break;
						}
						case DataElementType.RevisionManifest:
						{
							RevisionManifest.Builder builder2 = new RevisionManifest.Builder(dataElementInfoElement.Id.AsDataElementId, serialNumberToUse ?? dataElementInfoElement.SerialNumber);
							builder2.FromDeserialize(delayLoadedSerializationElement.Cast<RevisionManifestDataElement>());
							builder2.SetOriginalRevisionSerialNumber(originalRevisionSerialNumber);
							dataElement = builder2.FinishBuild();
							break;
						}
						case DataElementType.ObjectGroup:
						{
							ObjectGroup.Builder builder5 = new ObjectGroup.Builder(dataElementInfoElement.Id.AsDataElementId, serialNumberToUse ?? dataElementInfoElement.SerialNumber, modifyCompactIds: false, highConfidenceIntegrity);
							builder5.FromDeserialize(delayLoadedSerializationElement.Cast<ObjectGroupDataElement>(), excludedStateOk, sensitiveData);
							builder5.SetOriginalRevisionSerialNumber(originalRevisionSerialNumber);
							dataElement = builder5.FinishBuild();
							break;
						}
						case DataElementType.ObjectGroupFragment:
						{
							ObjectGroupFragment.Builder builder = new ObjectGroupFragment.Builder(dataElementInfoElement.Id.AsDataElementId, serialNumberToUse ?? dataElementInfoElement.SerialNumber, highConfidenceIntegrity);
							builder.FromDeserialize(delayLoadedSerializationElement.Cast<ObjectGroupFragmentElement>(), sensitiveData);
							dataElement = builder.FinishBuild();
							break;
						}
						case DataElementType.DataElementFragment:
							dataElement = new BinaryDataElementFragment(dataElementInfoElement.Id.AsDataElementId, serialNumberToUse ?? dataElementInfoElement.SerialNumber, delayLoadedSerializationElement.Cast<BinaryDataElementFragmentElement>());
							break;
						case DataElementType.ObjectDataBlob:
							dataElement = new ObjectDataBlob(dataElementInfoElement.Id.AsDataElementId, serialNumberToUse ?? dataElementInfoElement.SerialNumber, delayLoadedSerializationElement.Cast<ObjectDataBlobDataElement>(), excludedStateOk, sensitiveData);
							break;
						case DataElementType.ObjectDataBlobFragment:
							dataElement = ObjectDataBlobFragment.Deserialize(dataElementInfoElement.Id.AsDataElementId, serialNumberToUse ?? dataElementInfoElement.SerialNumber, delayLoadedSerializationElement.Cast<ObjectDataBlobFragmentElement>(), sensitiveData);
							break;
						case DataElementType.Test:
							dataElement = TestDataElement.Deserialize(dataElementInfoElement.Id, serialNumberToUse ?? dataElementInfoElement.SerialNumber, delayLoadedSerializationElement.Cast<TestDataElementElement>(), sensitiveData);
							break;
						default:
							throw new ErrorExceptionTag(23660245u, ErrorValue.InvalidSerialization);
						}
						dataElement.Hashes.Merge(dataElementHashes);
						return dataElement;
					}
				}
			}
			throw new ErrorExceptionTag(23660246u, ErrorValue.InvalidSerialization);
		}
	}

	public static DataElement DeserializeDataElement(DataElementDeprecatedElement dataElementElement, bool excludedStateOk, SerialNumber? serialNumberToUse = null)
	{
		switch (BinaryDataElementType.ToDataElementId(dataElementElement.ElementType))
		{
		case DataElementType.StorageIndex:
		{
			StorageIndex.Builder builder = new StorageIndex.Builder(dataElementElement.Id, serialNumberToUse ?? dataElementElement.SerialNumber);
			builder.FromDeserialize(dataElementElement);
			return builder.FinishBuild();
		}
		case DataElementType.StorageManifest:
		{
			StorageManifest.Builder builder4 = new StorageManifest.Builder(dataElementElement.Id, serialNumberToUse ?? dataElementElement.SerialNumber);
			builder4.FromDeserialize(dataElementElement);
			return builder4.FinishBuild();
		}
		case DataElementType.CellManifest:
		{
			CellManifest.Builder builder2 = new CellManifest.Builder(dataElementElement.Id, serialNumberToUse ?? dataElementElement.SerialNumber);
			builder2.FromDeserialize(dataElementElement);
			return builder2.FinishBuild();
		}
		case DataElementType.RevisionManifest:
		{
			RevisionManifest.Builder builder5 = new RevisionManifest.Builder(dataElementElement.Id, serialNumberToUse ?? dataElementElement.SerialNumber);
			builder5.FromDeserialize(dataElementElement);
			return builder5.FinishBuild();
		}
		case DataElementType.ObjectGroup:
		{
			ObjectGroup.Builder builder3 = new ObjectGroup.Builder(dataElementElement.Id, serialNumberToUse ?? dataElementElement.SerialNumber);
			builder3.FromDeserialize(dataElementElement, excludedStateOk);
			return builder3.FinishBuild();
		}
		case DataElementType.ObjectGroupFragment:
		{
			ObjectGroupFragment.Builder builder6 = new ObjectGroupFragment.Builder(dataElementElement.Id, serialNumberToUse ?? dataElementElement.SerialNumber);
			builder6.FromDeserialize(dataElementElement);
			return builder6.FinishBuild();
		}
		case DataElementType.DataElementFragment:
			return new BinaryDataElementFragment(dataElementElement.Id, serialNumberToUse ?? dataElementElement.SerialNumber, dataElementElement);
		case DataElementType.ObjectDataBlob:
			return new ObjectDataBlob(dataElementElement.Id, serialNumberToUse ?? dataElementElement.SerialNumber, dataElementElement, excludedStateOk);
		case DataElementType.ObjectDataBlobFragment:
			return ObjectDataBlobFragment.Deserialize(dataElementElement.Id, serialNumberToUse ?? dataElementElement.SerialNumber, dataElementElement);
		default:
			throw new ErrorExceptionTag(23660247u, ErrorValue.InvalidSerialization);
		}
	}

	public static bool AreDataElementsEquivalent(DataElement dataElement1, DataElement dataElement2)
	{
		if (dataElement1 == dataElement2 || (dataElement1 != null && dataElement2 != null && dataElement1.Id == dataElement2.Id))
		{
			return true;
		}
		StorageManifest storageManifest = dataElement1 as StorageManifest;
		StorageManifest storageManifest2 = dataElement2 as StorageManifest;
		if (storageManifest != null && storageManifest2 != null)
		{
			if (storageManifest.SchemaId != storageManifest2.SchemaId)
			{
				return false;
			}
			if (!Utils.ContainsSameElements(storageManifest.RootCells, storageManifest2.RootCells))
			{
				return false;
			}
			return true;
		}
		StorageManifest storageManifest3 = null;
		if (storageManifest != null && dataElement2 == null)
		{
			storageManifest3 = storageManifest;
		}
		if (dataElement1 == null && storageManifest2 != null)
		{
			storageManifest3 = storageManifest2;
		}
		if (storageManifest3 != null && storageManifest3.RootCells.Count == 0)
		{
			return true;
		}
		CellManifest cellManifest = dataElement1 as CellManifest;
		CellManifest cellManifest2 = dataElement2 as CellManifest;
		if (cellManifest != null || cellManifest2 != null)
		{
			RevisionId revisionId = cellManifest?.CurrentRevisionId ?? RevisionId.Nil;
			RevisionId revisionId2 = cellManifest2?.CurrentRevisionId ?? RevisionId.Nil;
			if (revisionId == revisionId2)
			{
				return true;
			}
		}
		StorageIndex storageIndex = dataElement1 as StorageIndex;
		StorageIndex storageIndex2 = dataElement2 as StorageIndex;
		if (storageIndex != null && storageIndex2 != null)
		{
			List<IndexEntry> list = storageIndex.IndexEntries.ToList();
			List<IndexEntry> list2 = storageIndex2.IndexEntries.ToList();
			list.Sort();
			list2.Sort();
			return list.SequenceEqual(list2);
		}
		return false;
	}

	public static bool DebugCheckDataElementsEqual(DataElement dataElement1, DataElement dataElement2)
	{
		if (dataElement1.Id != dataElement2.Id)
		{
			return false;
		}
		if (dataElement1.Type != dataElement2.Type)
		{
			return false;
		}
		if (dataElement1.IsEphemeral != dataElement2.IsEphemeral)
		{
			return false;
		}
		if (!((IEnumerable<DataElementId>)dataElement1.DataElementReferences).SequenceEqual((IEnumerable<DataElementId>)dataElement2.DataElementReferences))
		{
			return false;
		}
		if (!((IEnumerable<IndexNodeId>)dataElement1.IndexNodeReferences).SequenceEqual((IEnumerable<IndexNodeId>)dataElement2.IndexNodeReferences))
		{
			return false;
		}
		return true;
	}

	public DataElement StripHashes()
	{
		if (Hashes.Count == 0)
		{
			return this;
		}
		return Clone(SerialNumber, includeHashes: false);
	}

	public DataElement ExcludeHashedData(HashingScheme hashingScheme)
	{
		if (!Hashes.HasHash(hashingScheme))
		{
			return this;
		}
		return OnExcludeHashedData();
	}

	public static DataElement RecombineHashedData(DataElement dataElement, Atom hashedData)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (!dataElement.IsIncomplete)
		{
			return dataElement;
		}
		checked
		{
			if (dataElement is ObjectGroup objectGroup)
			{
				ObjectGroup.Builder builder = new ObjectGroup.Builder(objectGroup.Id, objectGroup.SerialNumber);
				ImmutableList<ObjectStateInObjectGroup> sortedObjectStates = objectGroup.GetSortedObjectStates();
				ulong num = 0uL;
				Enumerator<ObjectStateInObjectGroup> enumerator = sortedObjectStates.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						ObjectStateInObjectGroup current = enumerator.Current;
						if (current is ObjectStateOdbData)
						{
							builder.AddObject(current);
							continue;
						}
						Range subset = Range.CreateFromFirstAndSize(num, current.StateSize);
						if (!subset.IsNil && subset.Max > (ulong)hashedData.Length)
						{
							throw new ErrorExceptionTag(23660248u, ErrorValue.HashedDataIncorrect);
						}
						builder.AddObject(new ObjectStateInlinedData(current.ObjectId, current.PartitionId, current.ChangeFrequency, current.ObjectRefs, current.CellRefs, subset.IsNil ? Atom.Empty : hashedData.MakeAtom(subset)));
						num = subset.Max;
					}
				}
				finally
				{
					((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
				}
				if (num != (ulong)hashedData.Length)
				{
					throw new ErrorExceptionTag(23660249u, ErrorValue.HashedDataIncorrect);
				}
				builder.Hashes.Merge(dataElement.Hashes);
				return builder.FinishBuild();
			}
			if (dataElement is ObjectDataBlob objectDataBlob)
			{
				if (objectDataBlob.State.StateSize != (ulong)hashedData.Length)
				{
					throw new ErrorExceptionTag(23660250u, ErrorValue.HashedDataIncorrect);
				}
				ObjectDataBlob objectDataBlob2 = new ObjectDataBlob(objectDataBlob.Id, objectDataBlob.SerialNumber, hashedData);
				objectDataBlob2.Hashes.Merge(dataElement.Hashes);
				return objectDataBlob2;
			}
			throw new NotSupportedException();
		}
	}

	public string ToDiagnosticString()
	{
		return $"DataElement(Id={Id}, Type={Type})";
	}

	public object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		diagnosticDumpTable.AddRow("DataElementId", Id);
		diagnosticDumpTable.AddRow("SerialNumber", SerialNumber);
		diagnosticDumpTable.AddRow("Crc32", ComputeCrc32Checksum());
		if (!OriginalRevisionSerialNumber.IsNil)
		{
			diagnosticDumpTable.AddRow("Original Revision SerialNumber", OriginalRevisionSerialNumber);
		}
		if (DataElementReferences.Count > 0)
		{
			diagnosticDumpTable.AddRow("Data Element References", DataElementReferences);
		}
		if (IndexNodeReferences.Count > 0)
		{
			diagnosticDumpTable.AddRow("Key References", IndexNodeReferences);
		}
		diagnosticDumpTable.AddRow("Serialized Size", SerializedSize);
		if (Hashes.Count > 0)
		{
			diagnosticDumpTable.AddRow("Hashes", Hashes);
		}
		OnDiagnosticDump(diagnosticDumpTable);
		return diagnosticDumpTable;
	}

	protected abstract void OnDiagnosticDump(DiagnosticDumpTable table);

	public override int GetHashCode()
	{
		return Hashing.CombineHashes(_id.GetHashCode(), _serialNumber.GetHashCode());
	}

	public override bool Equals(object right)
	{
		if (right == null)
		{
			return false;
		}
		if (object.ReferenceEquals(this, right))
		{
			return true;
		}
		if (GetType() != right.GetType())
		{
			return false;
		}
		DataElement dataElement = (DataElement)right;
		if (_id != dataElement._id || _type != dataElement._type || _serialNumber != dataElement._serialNumber)
		{
			return false;
		}
		return true;
	}

	protected DataElement(DataElementGraphNodeId id, DataElementType type, SerialNumber serialNumber, SerialNumber originalRevisionSerialNumber, ulong size = 0uL, bool sizeIncludesBaseOverhead = false)
	{
		_id = id;
		_type = type;
		_serialNumber = serialNumber;
		_originalRevisionSerialNumber = originalRevisionSerialNumber;
		_hashes = new DataElementHashes();
		SetSize(size, sizeIncludesBaseOverhead);
	}

	protected DataElement(DataElementType type, DataElementGraphNodeId id, SerialNumber serialNumber, ulong size = 0uL, bool sizeIncludesBaseOverhead = false)
	{
		_id = id;
		_type = type;
		_serialNumber = serialNumber;
		_originalRevisionSerialNumber = SerialNumber.Nil;
		_hashes = new DataElementHashes();
		SetSize(size, sizeIncludesBaseOverhead);
	}

	protected void SetSize(ulong size, bool sizeIncludesBaseOverhead)
	{
		_size = size;
		_haveAddedBaseOverhead = sizeIncludesBaseOverhead;
	}

	protected abstract void OnSerialize(SerializationWriter writer);

	protected abstract DataElement OnClone(SerialNumber serialNumber);

	protected virtual DataElement OnExcludeHashedData()
	{
		return this;
	}

	private IEnumerable<ArrayGuid> KeyReferencesGuids()
	{
		Enumerator<IndexNodeId> enumerator = IndexNodeReferences.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				IndexNodeId key = enumerator.Current;
				IndexNodeId indexNodeId = key;
				if (indexNodeId.IndexNodeType == IndexNodeType.RevisionId)
				{
					IndexNodeId indexNodeId2 = key;
					yield return indexNodeId2.AsRevisionId().Value.Guid;
					continue;
				}
				IndexNodeId indexNodeId3 = key;
				if (indexNodeId3.IndexNodeType == IndexNodeType.CellId)
				{
					IndexNodeId indexNodeId4 = key;
					yield return indexNodeId4.AsCellId().Value.Guid;
					IndexNodeId indexNodeId5 = key;
					yield return indexNodeId5.AsCellId().Context.Guid;
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
		}
	}
}
