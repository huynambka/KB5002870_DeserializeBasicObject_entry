using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Cobalt.CellStorage;
using Cobalt.Serialization;
using Cobalt.SerializationElements.DataElementElements;

namespace Cobalt;

[DataElement("Revision Manifest")]
[Serializable]
public sealed class RevisionManifest : DataElement
{
	public class Builder : BuilderBase
	{
		private Data _data;

		private List<DataElementId> _objectGroupIds;

		public List<DataElementId> ObjectGroupIds => _objectGroupIds;

		public Builder(DataElementId id, SerialNumber serialNumber)
			: base(id, serialNumber)
		{
			_data.Init();
			_objectGroupIds = new List<DataElementId>();
		}

		public Builder(DataElementGraphNodeId id, SerialNumber serialNumber)
			: base(id, serialNumber)
		{
			_data.Init();
			_objectGroupIds = new List<DataElementId>();
		}

		public Builder()
			: this(DataElementId.New(), SerialNumber.New())
		{
		}

		public RevisionManifest FinishBuild()
		{
			if (_data.RevisionId.IsNil)
			{
				throw new InvalidOperationException("RevisionId must be set");
			}
			_data.ListObjectGroupIds = ImmutableList.CreateRange<DataElementId>((IEnumerable<DataElementId>)_objectGroupIds);
			ulong size = checked(10 + RevisionId.StandardSerializedSize + RevisionId.StandardSerializedSize + (ulong)_data.Roots.Count * (RootId.StandardSerializedSize + ObjectId.StandardSerializedSize + 4) + (ulong)_data.ListObjectGroupIds.Count * (DataElementId.StandardSerializedSize + 4));
			RevisionManifest result = new RevisionManifest(base.Id, SerialNumber, OriginalRevisionSerialNumber, size, sizeIncludesBaseOverhead: false, _data);
			_data.Clear();
			_objectGroupIds = null;
			SetFinished();
			return result;
		}

		public void SetRevisionId(RevisionId revisionId)
		{
			_data.RevisionId = revisionId;
		}

		public void SetBaseRevisionId(RevisionId baseRevisionId)
		{
			_data.BaseRevisionId = baseRevisionId;
		}

		public void SetRoot(RootId rootId, ObjectId objectId)
		{
			_data.Roots[rootId] = objectId;
		}

		public void FromDeserialize(DataElementDeprecatedElement dataElementElement)
		{
			SerializationElement[] preAllocSerializationElements = new SerializationElement[3]
			{
				new RevisionManifestIdsElement(),
				new RevisionManifestRootObjectsElement(),
				new RevisionManifestObjectGroupsElement()
			};
			SerializationElement nextChild;
			while ((nextChild = dataElementElement.GetNextChild(preAllocSerializationElements)) != null)
			{
				if (nextChild is RevisionManifestIdsElement revisionManifestIdsElement)
				{
					SetRevisionId(revisionManifestIdsElement.RevisionId);
					SetBaseRevisionId(revisionManifestIdsElement.BaseRevisionId);
				}
				if (nextChild is RevisionManifestRootObjectsElement revisionManifestRootObjectsElement)
				{
					foreach (RevisionManifestRootObjectElement item in revisionManifestRootObjectsElement.GetChildrenOfType<RevisionManifestRootObjectElement>())
					{
						SetRoot(item.RootId, item.ObjectId);
					}
				}
				if (!(nextChild is RevisionManifestObjectGroupsElement revisionManifestObjectGroupsElement))
				{
					continue;
				}
				bool flag = false;
				foreach (RevisionManifestObjectGroupElement item2 in revisionManifestObjectGroupsElement.GetChildrenOfType<RevisionManifestObjectGroupElement>())
				{
					ObjectGroupIds.Add(item2.ObjectGroupId);
					flag = true;
				}
				if (!flag && revisionManifestObjectGroupsElement.ObjectGroupIds != null)
				{
					ObjectGroupIds.AddRange((IEnumerable<DataElementId>)revisionManifestObjectGroupsElement.ObjectGroupIds);
				}
			}
		}

		public void FromDeserialize(RevisionManifestDataElement revisionManifestDataElement)
		{
			SerializationElement[] preAllocSerializationElements = new SerializationElement[3]
			{
				new RevisionManifestIdsElement(),
				new RevisionManifestRootObjectsElement(),
				new RevisionManifestObjectGroupsElement()
			};
			SerializationElement nextChild;
			while ((nextChild = revisionManifestDataElement.GetNextChild(preAllocSerializationElements)) != null)
			{
				if (nextChild is RevisionManifestIdsElement revisionManifestIdsElement)
				{
					SetRevisionId(revisionManifestIdsElement.RevisionId);
					SetBaseRevisionId(revisionManifestIdsElement.BaseRevisionId);
				}
				if (nextChild is RevisionManifestRootObjectsElement revisionManifestRootObjectsElement)
				{
					foreach (RevisionManifestRootObjectElement item in revisionManifestRootObjectsElement.GetChildrenOfType<RevisionManifestRootObjectElement>())
					{
						SetRoot(item.RootId, item.ObjectId);
					}
				}
				if (!(nextChild is RevisionManifestObjectGroupsElement revisionManifestObjectGroupsElement))
				{
					continue;
				}
				bool flag = false;
				foreach (RevisionManifestObjectGroupElement item2 in revisionManifestObjectGroupsElement.GetChildrenOfType<RevisionManifestObjectGroupElement>())
				{
					ObjectGroupIds.Add(item2.ObjectGroupId);
					flag = true;
				}
				if (!flag && revisionManifestObjectGroupsElement.ObjectGroupIds != null)
				{
					ObjectGroupIds.AddRange((IEnumerable<DataElementId>)revisionManifestObjectGroupsElement.ObjectGroupIds);
				}
			}
		}
	}

	[Serializable]
	private struct Data
	{
		public RevisionId RevisionId;

		public RevisionId BaseRevisionId;

		public Dictionary<RootId, ObjectId> Roots;

		public ImmutableList<DataElementId> ListObjectGroupIds;

		public void Init()
		{
			RevisionId = RevisionId.Nil;
			BaseRevisionId = RevisionId.Nil;
			Roots = new Dictionary<RootId, ObjectId>();
		}

		public void Clear()
		{
			RevisionId = RevisionId.Nil;
			BaseRevisionId = RevisionId.Nil;
			Roots = null;
			ListObjectGroupIds = null;
		}
	}

	private const ulong SizeOverheadOfThis = 10uL;

	private const ulong SizeOverheadPerRoot = 4uL;

	private const ulong SizeOverheadPerObjectGroupId = 4uL;

	private Data _data;

	public RevisionId RevisionId => _data.RevisionId;

	public RevisionId BaseRevisionId => _data.BaseRevisionId;

	public IEnumerable<RootAndObjectId> RootObjectIds => _data.Roots.Select((KeyValuePair<RootId, ObjectId> pair) => new RootAndObjectId(pair.Key, pair.Value));

	public ImmutableList<DataElementId> ObjectGroupIds => _data.ListObjectGroupIds;

	public override ImmutableList<DataElementId> DataElementReferences => ImmutableList.CreateRange<DataElementId>((IEnumerable<DataElementId>)_data.ListObjectGroupIds);

	public override ImmutableList<IndexNodeId> IndexNodeReferences
	{
		get
		{
			if (_data.BaseRevisionId == RevisionId.Nil)
			{
				return base.IndexNodeReferences;
			}
			return ImmutableList.Create<IndexNodeId>(new IndexNodeId(_data.BaseRevisionId));
		}
	}

	protected override void OnSerialize(SerializationWriter writer)
	{
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		RevisionManifestDataElement element = new RevisionManifestDataElement();
		writer.WriteStart(element);
		RevisionManifestIdsElement revisionManifestIdsElement = new RevisionManifestIdsElement();
		revisionManifestIdsElement.RevisionId = RevisionId;
		revisionManifestIdsElement.BaseRevisionId = BaseRevisionId;
		RevisionManifestIdsElement element2 = revisionManifestIdsElement;
		writer.Write(element2);
		RevisionManifestRootObjectsElement element3 = new RevisionManifestRootObjectsElement();
		writer.WriteStart(element3);
		foreach (RootAndObjectId rootObjectId in RootObjectIds)
		{
			RevisionManifestRootObjectElement revisionManifestRootObjectElement = new RevisionManifestRootObjectElement();
			revisionManifestRootObjectElement.RootId = rootObjectId.RootId;
			revisionManifestRootObjectElement.ObjectId = rootObjectId.ObjectId;
			RevisionManifestRootObjectElement element4 = revisionManifestRootObjectElement;
			writer.Write(element4);
		}
		writer.WriteEnd(element3);
		RevisionManifestObjectGroupsElement element5 = new RevisionManifestObjectGroupsElement();
		writer.WriteStart(element5);
		Enumerator<DataElementId> enumerator2 = ObjectGroupIds.GetEnumerator();
		try
		{
			while (enumerator2.MoveNext())
			{
				DataElementId current2 = enumerator2.Current;
				RevisionManifestObjectGroupElement revisionManifestObjectGroupElement = new RevisionManifestObjectGroupElement();
				revisionManifestObjectGroupElement.ObjectGroupId = current2;
				RevisionManifestObjectGroupElement element6 = revisionManifestObjectGroupElement;
				writer.Write(element6);
			}
		}
		finally
		{
			((IDisposable)enumerator2/*cast due to .constrained prefix*/).Dispose();
		}
		writer.WriteEnd(element5);
		writer.WriteEnd(element);
	}

	protected override DataElement OnClone(SerialNumber serialNumber)
	{
		return new RevisionManifest(base.Id, serialNumber, base.OriginalRevisionSerialNumber, base.SerializedSize, sizeIncludesBaseOverhead: true, _data);
	}

	protected override void OnDiagnosticDump(DiagnosticDumpTable table)
	{
		table.AddRow("RevisionId", RevisionId);
		table.AddRow("Base RevisionId", BaseRevisionId);
		table.AddRow("Root ObjectIds", RootObjectIds);
		table.AddRow("ObjectGroupIds", ObjectGroupIds);
	}

	public override uint ComputeCrc32Checksum(uint seed = 0u)
	{
		uint seedCrc = base.ComputeCrc32Checksum(seed);
		seedCrc = Crc32.ComputeChecksum(RevisionId.ToByteArray(), seedCrc);
		seedCrc = Crc32.ComputeChecksum(BaseRevisionId.ToByteArray(), seedCrc);
		foreach (RootAndObjectId rootObjectId in RootObjectIds)
		{
			seedCrc = Crc32.ComputeChecksum(rootObjectId.RootId.ToByteArray(), seedCrc);
			seedCrc = Crc32.ComputeChecksum(rootObjectId.ObjectId.ToByteArray(), seedCrc);
		}
		return ((IEnumerable<DataElementId>)ObjectGroupIds).Aggregate(seedCrc, (uint seedCrc2, DataElementId id) => Crc32.ComputeChecksum(id.Value.ToLegacyByteArray(), seedCrc2));
	}

	public override ulong ComputeCrc64Checksum(ulong seed = 0uL)
	{
		ulong seedCrc = base.ComputeCrc64Checksum(seed);
		seedCrc = Crc64.ComputeChecksum(RevisionId.ToByteArray(), seedCrc);
		seedCrc = Crc64.ComputeChecksum(BaseRevisionId.ToByteArray(), seedCrc);
		foreach (RootAndObjectId rootObjectId in RootObjectIds)
		{
			seedCrc = Crc64.ComputeChecksum(rootObjectId.RootId.ToByteArray(), seedCrc);
			seedCrc = Crc64.ComputeChecksum(rootObjectId.ObjectId.ToByteArray(), seedCrc);
		}
		return ((IEnumerable<DataElementId>)ObjectGroupIds).Aggregate(seedCrc, (ulong seedCrc2, DataElementId id) => Crc64.ComputeChecksum(id.Value.ToLegacyByteArray(), seedCrc2));
	}

	public override DataElementNode CreateNode(int refCount)
	{
		return new RevisionManifestNode(this, refCount);
	}

	public override TopologyCreator.NodeFromDataElementCreator GetNodeCreator()
	{
		return new RevisionManifestNodeFromDataElementCreator(this);
	}

	private RevisionManifest(DataElementId id, SerialNumber serialNumber, SerialNumber originalRevisionSerialNumber, ulong size, bool sizeIncludesBaseOverhead, Data data)
		: base(new DataElementGraphNodeId(id), DataElementType.RevisionManifest, serialNumber, originalRevisionSerialNumber, size, sizeIncludesBaseOverhead)
	{
		_data = data;
	}
}
