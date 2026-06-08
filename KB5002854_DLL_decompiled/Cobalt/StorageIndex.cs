using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base;
using Cobalt.Base.Collections;
using Cobalt.Serialization;
using Cobalt.SerializationElements.DataElementElements;

namespace Cobalt;

[DataElement("Storage Index")]
[Serializable]
public sealed class StorageIndex : DataElement
{
	public class Builder : BuilderBase
	{
		private Dictionary<DataElementGraphNodeId, IndexNodeRecord.RecordBuilder> _builders;

		private ulong _size;

		public int AddedEntryCount => _builders.Count;

		public Builder(DataElementGraphNodeId id, SerialNumber serialNumber)
			: base(id, serialNumber)
		{
			_builders = new Dictionary<DataElementGraphNodeId, IndexNodeRecord.RecordBuilder>();
			_size = 10uL;
		}

		public Builder(DataElementId id, SerialNumber serialNumber)
			: this(new DataElementGraphNodeId(id), serialNumber)
		{
		}

		public Builder()
			: this(DataElementId.New(), SerialNumber.New())
		{
		}

		public StorageIndex FinishBuild()
		{
			StorageIndex result = new StorageIndex(base.DataElementGraphNodeId, SerialNumber, _size, sizeIncludesBaseOverhead: false, _builders.ToDictionary((KeyValuePair<DataElementGraphNodeId, IndexNodeRecord.RecordBuilder> x) => x.Key, (KeyValuePair<DataElementGraphNodeId, IndexNodeRecord.RecordBuilder> x) => x.Value.ToRecord()));
			_builders = null;
			SetFinished();
			return result;
		}

		public void AddEntry(IndexEntryBase entry, bool okToReplaceExisting = false)
		{
			if (entry.NodeId.IsNil)
			{
				throw new ArgumentException();
			}
			if (!_builders.TryGetValue(entry.NodeId, out var value))
			{
				value = new IndexNodeRecord.RecordBuilder(entry.NodeId);
				_builders.Add(entry.NodeId, value);
			}
			IndexEntry indexEntry = entry as IndexEntry;
			IndexTypeEntry indexTypeEntry = entry as IndexTypeEntry;
			checked
			{
				if (indexEntry != null)
				{
					value.AddEdge(indexEntry.Edge, okToReplaceExisting);
					value.SetType(indexEntry.IndexNodeType);
					_size += indexEntry.StandardSerializedSize + 10;
					return;
				}
				if (indexTypeEntry != null)
				{
					value.SetType(indexTypeEntry.IndexNodeType);
					return;
				}
				throw new MissingCodeException();
			}
		}

		public void AddEntries(IEnumerable<IndexEntryBase> entries)
		{
			foreach (IndexEntryBase entry in entries)
			{
				AddEntry(entry);
			}
		}

		public bool ContainsEdge(DataElementGraphNodeId sourceNodeId, BinaryId edgeId)
		{
			if (!_builders.TryGetValue(sourceNodeId, out var value))
			{
				return false;
			}
			return value.HasEdge(edgeId);
		}

		public void FromDeserialize(DataElementDeprecatedElement dataElementElement)
		{
			IndexEntriesElement indexEntriesElement = dataElementElement.FindChild<IndexEntriesElement>();
			SerializationElement[] preAllocSerializationElements = new SerializationElement[5]
			{
				new RootIndexEntryElement(),
				new CellIdIndexEntryElement(),
				new RevisionIdIndexEntryElement(),
				new GenericIndexEntryDefaultChildIdElement(),
				new GenericIndexEntryElement()
			};
			SerializationElement nextChild;
			while ((nextChild = indexEntriesElement.GetNextChild(preAllocSerializationElements)) != null)
			{
				if (nextChild is RootIndexEntryElement rootIndexEntryElement)
				{
					AddEntry(IndexEntry.ForRoot(new DataElementGraphNodeId(rootIndexEntryElement.DataElementId), rootIndexEntryElement.SerialNumber));
				}
				if (nextChild is CellIdIndexEntryElement cellIdIndexEntryElement)
				{
					AddEntry(IndexEntry.ForCell(cellIdIndexEntryElement.CellId, cellIdIndexEntryElement.DataElementId, cellIdIndexEntryElement.SerialNumber));
				}
				if (nextChild is RevisionIdIndexEntryElement revisionIdIndexEntryElement)
				{
					AddEntry(IndexEntry.ForRevision(revisionIdIndexEntryElement.RevisionId, revisionIdIndexEntryElement.DataElementId, revisionIdIndexEntryElement.SerialNumber));
				}
				if (nextChild is GenericIndexEntryDefaultChildIdElement genericIndexEntryDefaultChildIdElement)
				{
					AddEntry(new IndexEntry(genericIndexEntryDefaultChildIdElement.SourceNodeId, BinaryId.Nil, genericIndexEntryDefaultChildIdElement.TargetNodeId, genericIndexEntryDefaultChildIdElement.Type, genericIndexEntryDefaultChildIdElement.SerialNumber));
				}
				if (nextChild is GenericIndexEntryElement genericIndexEntryElement)
				{
					AddEntry(new IndexEntry(genericIndexEntryElement.SourceNodeId, genericIndexEntryElement.EdgeId, genericIndexEntryElement.TargetNodeId, genericIndexEntryElement.Type, genericIndexEntryElement.SerialNumber));
				}
			}
		}

		public void FromDeserialize(StorageIndexDataElement storageIndexDataElement)
		{
			IndexEntriesElement indexEntriesElement = storageIndexDataElement.FindChild<IndexEntriesElement>();
			SerializationElement[] preAllocSerializationElements = new SerializationElement[5]
			{
				new RootIndexEntryElement(),
				new CellIdIndexEntryElement(),
				new RevisionIdIndexEntryElement(),
				new GenericIndexEntryDefaultChildIdElement(),
				new GenericIndexEntryElement()
			};
			SerializationElement nextChild;
			while ((nextChild = indexEntriesElement.GetNextChild(preAllocSerializationElements)) != null)
			{
				if (nextChild is RootIndexEntryElement rootIndexEntryElement)
				{
					AddEntry(IndexEntry.ForRoot(new DataElementGraphNodeId(rootIndexEntryElement.DataElementId), rootIndexEntryElement.SerialNumber));
				}
				if (nextChild is CellIdIndexEntryElement cellIdIndexEntryElement)
				{
					AddEntry(IndexEntry.ForCell(cellIdIndexEntryElement.CellId, cellIdIndexEntryElement.DataElementId, cellIdIndexEntryElement.SerialNumber));
				}
				if (nextChild is RevisionIdIndexEntryElement revisionIdIndexEntryElement)
				{
					AddEntry(IndexEntry.ForRevision(revisionIdIndexEntryElement.RevisionId, revisionIdIndexEntryElement.DataElementId, revisionIdIndexEntryElement.SerialNumber));
				}
				if (nextChild is GenericIndexEntryDefaultChildIdElement genericIndexEntryDefaultChildIdElement)
				{
					AddEntry(new IndexEntry(genericIndexEntryDefaultChildIdElement.SourceNodeId, BinaryId.Nil, genericIndexEntryDefaultChildIdElement.TargetNodeId, genericIndexEntryDefaultChildIdElement.Type, genericIndexEntryDefaultChildIdElement.SerialNumber));
				}
				if (nextChild is GenericIndexEntryElement genericIndexEntryElement)
				{
					AddEntry(new IndexEntry(genericIndexEntryElement.SourceNodeId, genericIndexEntryElement.EdgeId, genericIndexEntryElement.TargetNodeId, genericIndexEntryElement.Type, genericIndexEntryElement.SerialNumber));
				}
			}
		}
	}

	private const ulong SizeOverheadOfThis = 10uL;

	private const ulong SizeOverheadPerEntry = 10uL;

	public static readonly StorageIndex Empty = new StorageIndex(DataElementGraphNodeId.New(), SerialNumber.New(), 0uL, sizeIncludesBaseOverhead: false, new Dictionary<DataElementGraphNodeId, IndexNodeRecord>(0));

	private readonly Dictionary<DataElementGraphNodeId, IndexNodeRecord> _records;

	public IndexNodeEdge? RootEdge
	{
		get
		{
			if (!_records.TryGetValue(new DataElementGraphNodeId(IndexNodeId.Root), out var value))
			{
				return null;
			}
			return value.GetSingleEdge(BinaryId.Nil);
		}
	}

	public int Count => _records.Count;

	public IEnumerable<IndexEntry> IndexEntries
	{
		get
		{
			foreach (KeyValuePair<DataElementGraphNodeId, IndexNodeRecord> kv in _records)
			{
				KeyValuePair<DataElementGraphNodeId, IndexNodeRecord> keyValuePair = kv;
				foreach (IndexNodeEdge edge in keyValuePair.Value.GetEdges().Values)
				{
					KeyValuePair<DataElementGraphNodeId, IndexNodeRecord> keyValuePair2 = kv;
					yield return new IndexEntry(edge, keyValuePair2.Value.Type);
				}
			}
		}
	}

	public IEnumerable<IndexNodeRecord> Records => _records.Values;

	public IEnumerable<IndexNodeEdge> Edges => _records.SelectMany((KeyValuePair<DataElementGraphNodeId, IndexNodeRecord> x) => x.Value.GetEdges().Values);

	public override bool IsEphemeral => true;

	public bool MapKey<TDataElement>(IndexNodeId indexNodeId, DataElementCollection dataElementCollection, out TDataElement dataElement) where TDataElement : DataElement
	{
		return MapKey<TDataElement>(indexNodeId, dataElementCollection, throwIfKeyNotFound: false, throwIfDataElementNotFound: true, out dataElement);
	}

	public bool MapKey<TDataElement>(IndexNodeId indexNodeId, DataElementCollection dataElementCollection, bool throwIfKeyNotFound, bool throwIfDataElementNotFound, out TDataElement dataElement) where TDataElement : DataElement
	{
		if (dataElementCollection == null)
		{
			throw new ArgumentNullException("dataElementCollection");
		}
		if (!TryGetEdge(new DataElementGraphNodeId(indexNodeId), BinaryId.Nil, out var edge))
		{
			if (throwIfKeyNotFound)
			{
				indexNodeId.ThrowNotFoundError();
			}
			dataElement = null;
			return false;
		}
		dataElement = dataElementCollection.GetDataElement<TDataElement>(edge.TargetNodeId, !throwIfDataElementNotFound);
		return true;
	}

	public bool TryGetEdge(DataElementGraphNodeId sourceNodeId, BinaryId edgeId, out IndexNodeEdge edge)
	{
		if (!_records.TryGetValue(sourceNodeId, out var value))
		{
			edge = default(IndexNodeEdge);
			return false;
		}
		return value.TryGetEdge(edgeId, out edge);
	}

	public IndexNodeEdge GetEdge(DataElementGraphNodeId sourceNodeId, BinaryId edgeId)
	{
		if (!TryGetEdge(sourceNodeId, edgeId, out var edge))
		{
			throw new ErrorExceptionTag(25294814u, ErrorValue.IndexNodeEdgeNotFound);
		}
		return edge;
	}

	public IndexNodeEdges GetEdges(DataElementGraphNodeId sourceNodeId)
	{
		if (!_records.TryGetValue(sourceNodeId, out var value))
		{
			return IndexNodeEdges.GetEmpty(sourceNodeId);
		}
		return value.GetEdges();
	}

	public ISortedDictionary<BinaryId, DataElementGraphNodeId> GetEdgesAsDictionary(DataElementGraphNodeId sourceNodeId)
	{
		if (!_records.TryGetValue(sourceNodeId, out var value))
		{
			return EmptyReadOnlySortedDictionary<BinaryId, DataElementGraphNodeId>.Singleton;
		}
		return value.GetEdgesAsDictionary();
	}

	public IEnumerable<IndexNodeEdge> GetEdgesEnumeration(DataElementGraphNodeId sourceNodeId)
	{
		return GetEdges(sourceNodeId).Values;
	}

	public bool ContainsEntriesFor(DataElementGraphNodeId nodeId)
	{
		return _records.ContainsKey(nodeId);
	}

	public IndexNodeType GetIndexNodeType(DataElementGraphNodeId nodeId)
	{
		if (!_records.TryGetValue(nodeId, out var value))
		{
			return IndexNodeType.Nil;
		}
		return value.Type;
	}

	public bool RepresentsSameState(StorageIndex other)
	{
		if (other == null)
		{
			return false;
		}
		List<IndexEntry> list = IndexEntries.ToList();
		List<IndexEntry> list2 = other.IndexEntries.ToList();
		list.Sort((IndexEntry x, IndexEntry y) => x.IndexNodeId.CompareTo(y.IndexNodeId));
		list2.Sort((IndexEntry x, IndexEntry y) => x.IndexNodeId.CompareTo(y.IndexNodeId));
		return list.Select((IndexEntry x) => new Tuple<IndexNodeId, DataElementId>(x.IndexNodeId, x.Edge.TargetNodeId.AsDataElementId)).SequenceEqual(list2.Select((IndexEntry x) => new Tuple<IndexNodeId, DataElementId>(x.IndexNodeId, x.Edge.TargetNodeId.AsDataElementId)));
	}

	public static StorageIndex MergeStorageIndexes(StorageIndex index1, StorageIndex index2, bool index1Wins)
	{
		if (index1 == null)
		{
			return index2;
		}
		if (index2 == null)
		{
			return index1;
		}
		Builder builder = new Builder();
		foreach (IndexEntry indexEntry in index1.IndexEntries)
		{
			builder.AddEntry(indexEntry);
		}
		foreach (IndexEntry indexEntry2 in index2.IndexEntries)
		{
			if (!index1.TryGetEdge(indexEntry2.Edge.SourceNodeId, indexEntry2.Edge.EdgeId, out var _) || !index1Wins)
			{
				builder.AddEntry(indexEntry2, okToReplaceExisting: true);
			}
		}
		return builder.FinishBuild();
	}

	protected override void OnSerialize(SerializationWriter writer)
	{
		StorageIndexDataElement element = new StorageIndexDataElement();
		writer.WriteStart(element);
		IndexEntriesElement element2 = new IndexEntriesElement();
		writer.WriteStart(element2);
		foreach (KeyValuePair<DataElementGraphNodeId, IndexNodeRecord> record in _records)
		{
			DataElementGraphNodeId key = record.Key;
			IndexNodeRecord value = record.Value;
			if (value.Type == IndexNodeType.Root)
			{
				IndexNodeEdge singleEdge = value.GetSingleEdge(BinaryId.Nil);
				RootIndexEntryElement rootIndexEntryElement = new RootIndexEntryElement();
				rootIndexEntryElement.DataElementId = singleEdge.TargetNodeId.AsDataElementId;
				rootIndexEntryElement.SerialNumber = singleEdge.SerialNumber;
				RootIndexEntryElement element3 = rootIndexEntryElement;
				writer.Write(element3);
				continue;
			}
			if (value.Type == IndexNodeType.CellId)
			{
				IndexNodeEdge singleEdge2 = value.GetSingleEdge(BinaryId.Nil);
				CellIdIndexEntryElement cellIdIndexEntryElement = new CellIdIndexEntryElement();
				cellIdIndexEntryElement.CellId = singleEdge2.SourceNodeId.AsIndexNodeId.AsCellId();
				cellIdIndexEntryElement.DataElementId = singleEdge2.TargetNodeId.AsDataElementId;
				cellIdIndexEntryElement.SerialNumber = singleEdge2.SerialNumber;
				CellIdIndexEntryElement element4 = cellIdIndexEntryElement;
				writer.Write(element4);
				continue;
			}
			if (value.Type == IndexNodeType.RevisionId)
			{
				IndexNodeEdge singleEdge3 = value.GetSingleEdge(BinaryId.Nil);
				RevisionIdIndexEntryElement revisionIdIndexEntryElement = new RevisionIdIndexEntryElement();
				revisionIdIndexEntryElement.RevisionId = singleEdge3.SourceNodeId.AsIndexNodeId.AsRevisionId();
				revisionIdIndexEntryElement.DataElementId = singleEdge3.TargetNodeId.AsDataElementId;
				revisionIdIndexEntryElement.SerialNumber = singleEdge3.SerialNumber;
				RevisionIdIndexEntryElement element5 = revisionIdIndexEntryElement;
				writer.Write(element5);
				continue;
			}
			if (value.Type == IndexNodeType.Generic)
			{
				foreach (IndexNodeEdge value2 in value.GetEdges().Values)
				{
					GenericIndexEntryElement genericIndexEntryElement = new GenericIndexEntryElement();
					genericIndexEntryElement.SourceNodeId = key;
					genericIndexEntryElement.TargetNodeId = value2.TargetNodeId;
					genericIndexEntryElement.EdgeId = value2.EdgeId;
					genericIndexEntryElement.SerialNumber = value2.SerialNumber;
					genericIndexEntryElement.Type = value.Type;
					GenericIndexEntryElement element6 = genericIndexEntryElement;
					writer.Write(element6);
				}
				continue;
			}
			throw new NotSupportedException("Key type is not supported for serialization");
		}
		writer.WriteEnd(element2);
		writer.WriteEnd(element);
	}

	protected override DataElement OnClone(SerialNumber serialNumber)
	{
		return new StorageIndex(base.DataElementGraphNodeId, serialNumber, base.SerializedSize, sizeIncludesBaseOverhead: true, _records);
	}

	protected override void OnDiagnosticDump(DiagnosticDumpTable table)
	{
		table.AddRow("Records", Records);
	}

	public override uint ComputeCrc32Checksum(uint seed = 0u)
	{
		uint num = base.ComputeCrc32Checksum(seed);
		foreach (KeyValuePair<DataElementGraphNodeId, IndexNodeRecord> record in _records)
		{
			num = record.Value.ComputeCrc32Checksum(num);
		}
		return num;
	}

	public override ulong ComputeCrc64Checksum(ulong seed = 0uL)
	{
		ulong num = base.ComputeCrc64Checksum(seed);
		foreach (KeyValuePair<DataElementGraphNodeId, IndexNodeRecord> record in _records)
		{
			num = record.Value.ComputeCrc64Checksum(num);
		}
		return num;
	}

	public override TopologyCreator.NodeFromDataElementCreator GetNodeCreator()
	{
		throw new NotSupportedException();
	}

	private StorageIndex(DataElementGraphNodeId id, SerialNumber serialNumber, ulong size, bool sizeIncludesBaseOverhead, Dictionary<DataElementGraphNodeId, IndexNodeRecord> records)
		: base(id, DataElementType.StorageIndex, serialNumber, SerialNumber.Nil, size, sizeIncludesBaseOverhead)
	{
		_records = records;
	}
}
