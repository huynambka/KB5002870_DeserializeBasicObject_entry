using System;
using System.Collections.Immutable;
using System.Linq;
using Cobalt.Base.IO;
using Cobalt.Serialization;
using Cobalt.SerializationElements.DataElementElements;

namespace Cobalt.StreamStorage;

[DataElement("CompositeStreamBlobNodeDataElement")]
public class CompositeStreamBlobNodeDataElement : DataElement
{
	public class Builder : BuilderBase
	{
		public ulong Length { get; set; }

		public byte[] XorHash { get; set; }

		public Builder<IndexNodeId> IndexNodeRefs { get; private set; }

		public Builder<DataElementId> DataElementRefs { get; private set; }

		public Builder(DataElementId id, SerialNumber serialNumber)
			: base(id, serialNumber)
		{
			IndexNodeRefs = ImmutableList<IndexNodeId>.Empty.ToBuilder();
			DataElementRefs = ImmutableList<DataElementId>.Empty.ToBuilder();
		}

		public CompositeStreamBlobNodeDataElement FinishBuild()
		{
			return new CompositeStreamBlobNodeDataElement(base.DataElementGraphNodeId, SerialNumber, IndexNodeRefs.ToImmutable(), DataElementRefs.ToImmutable(), Length, XorHash);
		}
	}

	private readonly ImmutableList<IndexNodeId> _indexNodeRefs;

	private readonly ImmutableList<DataElementId> _dataElementRefs;

	public ulong Length { get; private set; }

	public byte[] XorHash { get; private set; }

	public override ImmutableList<DataElementId> DataElementReferences => _dataElementRefs;

	public override ImmutableList<IndexNodeId> IndexNodeReferences => _indexNodeRefs;

	public CompositeStreamBlobNodeDataElement(DataElementGraphNodeId id, SerialNumber serialNumber, ImmutableList<IndexNodeId> indexNodeRefs, ImmutableList<DataElementId> dataElementRefs, ulong length, byte[] xorHash)
		: base(id, DataElementType.CompositeStreamBlob, serialNumber, SerialNumber.Nil, 0uL)
	{
		_indexNodeRefs = indexNodeRefs;
		_dataElementRefs = dataElementRefs;
		Length = length;
		XorHash = xorHash;
	}

	public CompositeStreamBlobNodeDataElement(ImmutableList<IndexNodeId> indexNodeRefs, ImmutableList<DataElementId> dataElementRefs, ulong length, byte[] xorHash)
		: base(DataElementGraphNodeId.New(), DataElementType.CompositeStreamBlob, SerialNumber.New(), SerialNumber.Nil, 0uL)
	{
		_indexNodeRefs = indexNodeRefs;
		_dataElementRefs = dataElementRefs;
		Length = length;
		XorHash = xorHash;
	}

	public CompositeStreamBlobNodeDataElement(ulong length, byte[] xorHash, params CompositeStreamBlobNodeDataElement[] dataElementChildren)
		: base(DataElementGraphNodeId.New(), DataElementType.CompositeStreamBlob, SerialNumber.New(), SerialNumber.Nil, 0uL)
	{
		_indexNodeRefs = ImmutableList<IndexNodeId>.Empty;
		_dataElementRefs = ImmutableList.CreateRange<DataElementId>(dataElementChildren.Select((CompositeStreamBlobNodeDataElement x) => x.Id));
		Length = length;
		XorHash = xorHash;
	}

	public static CompositeStreamBlobNodeDataElement Deserialize(DataElementGraphNodeId id, SerialNumber serialNumber, CompositeStreamBlobDataElementElement streamNodeDataElementElement, Action<Atom> sensitiveData = null)
	{
		return new CompositeStreamBlobNodeDataElement(id, serialNumber, streamNodeDataElementElement.ChildKeys, streamNodeDataElementElement.ChildDataElements, streamNodeDataElementElement.Length, streamNodeDataElementElement.XorHash);
	}

	public override DataElementNode CreateNode(int refCount)
	{
		return new CompositeStreamBlobNode(this, refCount);
	}

	public override TopologyCreator.NodeFromDataElementCreator GetNodeCreator()
	{
		return new CompositeStreamBlobNodeNodeFromDataElementCreator(this);
	}

	protected override void OnDiagnosticDump(DiagnosticDumpTable table)
	{
		table.AddRow("Length", Length);
		table.AddRow("XorHash", XorHash);
	}

	protected override void OnSerialize(SerializationWriter writer)
	{
		writer.Write(new CompositeStreamBlobDataElementElement
		{
			Length = Length,
			XorHash = XorHash,
			ChildKeys = _indexNodeRefs,
			ChildDataElements = _dataElementRefs
		});
	}

	protected override DataElement OnClone(SerialNumber serialNumber)
	{
		return new CompositeStreamBlobNodeDataElement(base.DataElementGraphNodeId, serialNumber, _indexNodeRefs, _dataElementRefs, Length, XorHash);
	}
}
