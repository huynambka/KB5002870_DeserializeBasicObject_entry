using System;
using Cobalt.Serialization;

namespace Cobalt;

public class MissingDataElement : DataElement
{
	public MissingDataElement(DataElementGraphNodeId nodeId)
		: base(nodeId, DataElementType.Unknown, SerialNumber.Nil, SerialNumber.Nil, 0uL)
	{
	}

	public MissingDataElement(DataElementId dataElementId)
		: this(new DataElementGraphNodeId(dataElementId))
	{
	}

	protected override void OnSerialize(SerializationWriter writer)
	{
		throw new NotImplementedException();
	}

	protected override DataElement OnClone(SerialNumber serialNumber)
	{
		return new MissingDataElement(base.Id);
	}

	public override uint ComputeCrc32Checksum(uint seed = 0u)
	{
		return 0u;
	}

	public override ulong ComputeCrc64Checksum(ulong seed = 0uL)
	{
		return 0uL;
	}

	public override TopologyCreator.NodeFromDataElementCreator GetNodeCreator()
	{
		throw new NotSupportedException();
	}

	protected override void OnDiagnosticDump(DiagnosticDumpTable table)
	{
	}
}
