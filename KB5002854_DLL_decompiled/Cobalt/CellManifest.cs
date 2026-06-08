using System;
using System.Collections.Immutable;
using Cobalt.CellStorage;
using Cobalt.Serialization;
using Cobalt.SerializationElements.DataElementElements;

namespace Cobalt;

[DataElement("Cell Manifest")]
[Serializable]
public sealed class CellManifest : DataElement
{
	public class Builder : BuilderBase
	{
		private RevisionId _currentRevisionId;

		public RevisionId CurrrentRevisionId
		{
			get
			{
				return _currentRevisionId;
			}
			set
			{
				_currentRevisionId = value;
			}
		}

		public Builder(DataElementId id, SerialNumber serialNumber)
			: base(id, serialNumber)
		{
			_currentRevisionId = RevisionId.Nil;
		}

		public Builder(DataElementGraphNodeId id, SerialNumber serialNumber)
			: base(id, serialNumber)
		{
			_currentRevisionId = RevisionId.Nil;
		}

		public Builder()
			: this(DataElementId.New(), SerialNumber.New())
		{
		}

		public CellManifest FinishBuild()
		{
			CellManifest result = new CellManifest(base.Id, SerialNumber, checked(10 + RevisionId.StandardSerializedSize), sizeIncludesBaseOverhead: false, _currentRevisionId);
			SetFinished();
			return result;
		}

		public void FromDeserialize(DataElementDeprecatedElement dataElementElement)
		{
			CurrentRevisionElement currentRevisionElement = dataElementElement.FindChild<CurrentRevisionElement>();
			CurrrentRevisionId = currentRevisionElement.RevisionId;
		}

		public void FromDeserialize(CellManifestDataElement cellManifestDataElement)
		{
			CurrentRevisionElement currentRevisionElement = cellManifestDataElement.FindChild<CurrentRevisionElement>();
			CurrrentRevisionId = currentRevisionElement.RevisionId;
		}
	}

	private const ulong SizeOverheadOfThis = 10uL;

	private readonly RevisionId _currentRevisionId;

	public RevisionId CurrentRevisionId => _currentRevisionId;

	public override ImmutableList<IndexNodeId> IndexNodeReferences
	{
		get
		{
			if (_currentRevisionId == RevisionId.Nil)
			{
				return base.IndexNodeReferences;
			}
			return ImmutableList.Create<IndexNodeId>(new IndexNodeId(_currentRevisionId));
		}
	}

	protected override void OnSerialize(SerializationWriter writer)
	{
		CellManifestDataElement element = new CellManifestDataElement();
		writer.WriteStart(element);
		CurrentRevisionElement currentRevisionElement = new CurrentRevisionElement();
		currentRevisionElement.RevisionId = CurrentRevisionId;
		CurrentRevisionElement element2 = currentRevisionElement;
		writer.Write(element2);
		writer.WriteEnd(element);
	}

	protected override DataElement OnClone(SerialNumber serialNumber)
	{
		return new CellManifest(base.Id, serialNumber, base.SerializedSize, sizeIncludesBaseOverhead: true, _currentRevisionId);
	}

	protected override void OnDiagnosticDump(DiagnosticDumpTable table)
	{
		table.AddRow("Current Revision", CurrentRevisionId);
	}

	public override uint ComputeCrc32Checksum(uint seed = 0u)
	{
		return Crc32.ComputeChecksum(CurrentRevisionId.ToByteArray(), base.ComputeCrc32Checksum(seed));
	}

	public override ulong ComputeCrc64Checksum(ulong seed = 0uL)
	{
		return Crc64.ComputeChecksum(CurrentRevisionId.ToByteArray(), base.ComputeCrc64Checksum(seed));
	}

	public override DataElementNode CreateNode(int refCount)
	{
		return new CellManifestNode(this, refCount);
	}

	public override TopologyCreator.NodeFromDataElementCreator GetNodeCreator()
	{
		return new CellManifestNodeFromDataElementCreator(this);
	}

	private CellManifest(DataElementId id, SerialNumber serialNumber, ulong size, bool sizeIncludesBaseOverhead, RevisionId currentRevisionId)
		: base(new DataElementGraphNodeId(id), DataElementType.CellManifest, serialNumber, SerialNumber.Nil, size, sizeIncludesBaseOverhead)
	{
		_currentRevisionId = currentRevisionId;
	}
}
