using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Cobalt.Base;
using Cobalt.Base.Collections;
using Cobalt.CellStorage;
using Cobalt.Serialization;
using Cobalt.SerializationElements.DataElementElements;

namespace Cobalt;

[DataElement("Storage Manifest")]
[Serializable]
public sealed class StorageManifest : DataElement
{
	public class Builder : BuilderBase
	{
		private Data _data;

		public ArrayGuid SchemaId
		{
			get
			{
				return _data.GuidSchemaId;
			}
			set
			{
				_data.GuidSchemaId = value;
			}
		}

		public Dictionary<RootId, CellId> RootCells => _data.RootCells;

		public Builder(DataElementId id, SerialNumber serialNumber)
			: base(id, serialNumber)
		{
			_data.Init();
		}

		public Builder(DataElementGraphNodeId id, SerialNumber serialNumber)
			: base(id, serialNumber)
		{
			_data.Init();
		}

		public Builder()
			: this(DataElementId.New(), SerialNumber.New())
		{
		}

		public StorageManifest FinishBuild()
		{
			ulong size = checked(10 + _data.GuidSchemaId.StandardSerializedSize() + (ulong)_data.RootCells.Count * (RootId.StandardSerializedSize + CellId.StandardSerializedSize + 10));
			StorageManifest result = new StorageManifest(base.Id, SerialNumber, size, sizeIncludesBaseOverhead: false, _data);
			_data.Clear();
			SetFinished();
			return result;
		}

		public void FromDeserialize(DataElementDeprecatedElement dataElementElement)
		{
			foreach (SerializationElement child in dataElementElement.Children)
			{
				if (child is StorageManifestSchemaElement storageManifestSchemaElement)
				{
					SchemaId = storageManifestSchemaElement.SchemaId;
				}
				if (!(child is StorageManifestRootCellsElement storageManifestRootCellsElement))
				{
					continue;
				}
				foreach (StorageManifestRootCellElement item in storageManifestRootCellsElement.GetChildrenOfType<StorageManifestRootCellElement>())
				{
					RootCells.Add(item.RootId, item.CellId);
				}
			}
		}

		public void FromDeserialize(StorageManifestDataElement storageManifestDataElement)
		{
			foreach (SerializationElement child in storageManifestDataElement.Children)
			{
				if (child is StorageManifestSchemaElement storageManifestSchemaElement)
				{
					SchemaId = storageManifestSchemaElement.SchemaId;
				}
				if (!(child is StorageManifestRootCellsElement storageManifestRootCellsElement))
				{
					continue;
				}
				foreach (StorageManifestRootCellElement item in storageManifestRootCellsElement.GetChildrenOfType<StorageManifestRootCellElement>())
				{
					RootCells.Add(item.RootId, item.CellId);
				}
			}
		}
	}

	[Serializable]
	private struct Data
	{
		public ArrayGuid GuidSchemaId;

		public Dictionary<RootId, CellId> RootCells;

		public void Init()
		{
			GuidSchemaId = ArrayGuid.Empty;
			RootCells = new Dictionary<RootId, CellId>();
		}

		public void Clear()
		{
			GuidSchemaId = ArrayGuid.Empty;
			RootCells = null;
		}
	}

	private const ulong SizeOverheadOfThis = 10uL;

	private const ulong SizeOverheadPerRoot = 10uL;

	public static readonly IDictionary<RootId, CellId> EmptyRootCells = new Dictionary<RootId, CellId>(0).AsReadOnly();

	private Data _data;

	public ArrayGuid SchemaId => _data.GuidSchemaId;

	public IDictionary<RootId, CellId> RootCells => _data.RootCells.AsReadOnly();

	public override ImmutableList<IndexNodeId> IndexNodeReferences => ImmutableList.CreateRange<IndexNodeId>((IEnumerable<IndexNodeId>)_data.RootCells.Values.SelectCollection((CellId cellId) => new IndexNodeId(cellId)));

	protected override void OnSerialize(SerializationWriter writer)
	{
		StorageManifestDataElement element = new StorageManifestDataElement();
		writer.WriteStart(element);
		StorageManifestSchemaElement storageManifestSchemaElement = new StorageManifestSchemaElement();
		storageManifestSchemaElement.SchemaId = SchemaId;
		StorageManifestSchemaElement element2 = storageManifestSchemaElement;
		writer.Write(element2);
		StorageManifestRootCellsElement element3 = new StorageManifestRootCellsElement();
		writer.WriteStart(element3);
		foreach (KeyValuePair<RootId, CellId> rootCell in _data.RootCells)
		{
			StorageManifestRootCellElement storageManifestRootCellElement = new StorageManifestRootCellElement();
			storageManifestRootCellElement.RootId = rootCell.Key;
			storageManifestRootCellElement.CellId = rootCell.Value;
			StorageManifestRootCellElement element4 = storageManifestRootCellElement;
			writer.Write(element4);
		}
		writer.WriteEnd(element3);
		writer.WriteEnd(element);
	}

	protected override DataElement OnClone(SerialNumber serialNumber)
	{
		return new StorageManifest(base.Id, serialNumber, base.SerializedSize, sizeIncludesBaseOverhead: true, _data);
	}

	protected override void OnDiagnosticDump(DiagnosticDumpTable table)
	{
		table.AddRow("SchemaId", SchemaId);
		table.AddRow("Root Cells", new DiagnosticDumpTable(new TableColumns("RootId", "CellId"), RootCells.Select((KeyValuePair<RootId, CellId> kv) => new TableRow(kv.Key, kv.Value))));
	}

	public override uint ComputeCrc32Checksum(uint seed = 0u)
	{
		uint seedCrc = base.ComputeCrc32Checksum(seed);
		seedCrc = Crc32.ComputeChecksum(SchemaId.ByteArray, seedCrc);
		foreach (KeyValuePair<RootId, CellId> rootCell in RootCells)
		{
			seedCrc = Crc32.ComputeChecksum(rootCell.Key.ToByteArray(), seedCrc);
			seedCrc = Crc32.ComputeChecksum(rootCell.Value.ToByteArray(), seedCrc);
		}
		return seedCrc;
	}

	public override ulong ComputeCrc64Checksum(ulong seed = 0uL)
	{
		ulong seedCrc = base.ComputeCrc64Checksum(seed);
		seedCrc = Crc64.ComputeChecksum(SchemaId.ByteArray, seedCrc);
		foreach (KeyValuePair<RootId, CellId> rootCell in RootCells)
		{
			seedCrc = Crc64.ComputeChecksum(rootCell.Key.ToByteArray(), seedCrc);
			seedCrc = Crc64.ComputeChecksum(rootCell.Value.ToByteArray(), seedCrc);
		}
		return seedCrc;
	}

	public override DataElementNode CreateNode(int refCount)
	{
		return new StorageManifestNode(this, refCount);
	}

	public override TopologyCreator.NodeFromDataElementCreator GetNodeCreator()
	{
		return new StorageManifestNodeFromDataElementCreator(this);
	}

	private StorageManifest(DataElementId id, SerialNumber serialNumber, ulong size, bool sizeIncludesBaseOverhead, Data data)
		: base(new DataElementGraphNodeId(id), DataElementType.StorageManifest, serialNumber, SerialNumber.Nil, size, sizeIncludesBaseOverhead)
	{
		_data = data;
	}
}
