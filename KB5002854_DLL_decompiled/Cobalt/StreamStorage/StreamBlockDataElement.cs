using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using Cobalt.Base.IO;
using Cobalt.Serialization;
using Cobalt.SerializationElements.DataElementElements;

namespace Cobalt.StreamStorage;

[DataElement("StreamBlockDataElement")]
public class StreamBlockDataElement : DataElement
{
	public class Builder : BuilderBase
	{
		public byte[] XorHash { get; set; }

		public Atom Data { get; set; }

		public List<IndexNodeId> IndexNodeRefs { get; private set; }

		public List<DataElementId> DataElementRefs { get; private set; }

		public Builder(DataElementId id, SerialNumber serialNumber)
			: base(id, serialNumber)
		{
			IndexNodeRefs = new List<IndexNodeId>();
			DataElementRefs = new List<DataElementId>();
		}

		public StreamBlockDataElement FinishBuild()
		{
			return new StreamBlockDataElement(base.DataElementGraphNodeId, SerialNumber, XorHash, Data);
		}
	}

	public byte[] XorHash { get; set; }

	public Atom Data { get; set; }

	public override ImmutableList<DataElementId> DataElementReferences => ImmutableList<DataElementId>.Empty;

	public override ImmutableList<IndexNodeId> IndexNodeReferences => ImmutableList<IndexNodeId>.Empty;

	public StreamBlockDataElement(DataElementGraphNodeId id, SerialNumber serialNumber, byte[] xorHash, Atom data)
		: base(id, DataElementType.StreamBlob, serialNumber, SerialNumber.Nil, 0uL)
	{
		XorHash = xorHash;
		Data = data;
	}

	public StreamBlockDataElement(byte[] xorHash, Atom data)
		: base(DataElementGraphNodeId.New(), DataElementType.StreamBlob, SerialNumber.New(), SerialNumber.Nil, 0uL)
	{
		XorHash = xorHash;
		Data = data;
	}

	public static StreamBlockDataElement Deserialize(DataElementGraphNodeId id, SerialNumber serialNumber, StreamBlobDataElementElement streamBlockDataElementElement, Action<Atom> sensitiveData = null)
	{
		return new StreamBlockDataElement(id, serialNumber, streamBlockDataElementElement.XorHash, streamBlockDataElementElement.Data);
	}

	public override DataElementNode CreateNode(int refCount)
	{
		return new DataStreamBlobNodeUsingAtom(this, refCount);
	}

	public override TopologyCreator.NodeFromDataElementCreator GetNodeCreator()
	{
		return new StreamBlockNodeFromDataElementCreator(this);
	}

	protected override void OnDiagnosticDump(DiagnosticDumpTable table)
	{
		table.AddRow("XorHash", XorHash);
		table.AddRow("Data", Data);
	}

	protected override void OnSerialize(SerializationWriter writer)
	{
		writer.Write(new StreamBlobDataElementElement
		{
			XorHash = XorHash,
			Data = Data
		});
	}

	protected override DataElement OnClone(SerialNumber serialNumber)
	{
		return new StreamBlockDataElement(base.DataElementGraphNodeId, serialNumber, XorHash, Data);
	}
}
