using System;
using System.Collections.Immutable;

namespace Cobalt;

[Serializable]
public class ObjectStateExcludedData : ObjectStateInObjectGroup
{
	public ulong DataSize { get; private set; }

	public sealed override bool IsCompleteState => false;

	public override ulong DataInThisState => 0uL;

	public override bool KnowsSize => true;

	public override ulong StateSize => DataSize;

	public ObjectStateExcludedData(ObjectId objectId, PartitionId partitionId, ObjectChangeFrequency changeFrequency, ImmutableList<ObjectId> objectRefs, ImmutableList<CellId> cellRefs, ulong dataSize)
		: base(objectId, partitionId, changeFrequency, objectRefs, cellRefs)
	{
		DataSize = dataSize;
	}

	public override uint ComputeChecksum(uint seed)
	{
		uint seedCrc = base.ComputeChecksum(seed);
		return Crc32.ComputeChecksum(BitConverter.GetBytes(DataSize), seedCrc);
	}

	public override ulong ComputeChecksum64(ulong seed)
	{
		ulong seedCrc = base.ComputeChecksum64(seed);
		return Crc64.ComputeChecksum(BitConverter.GetBytes(DataSize), seedCrc);
	}

	public override object ToDiagnosticDump()
	{
		return new DiagnosticDumpTable(new TableRow("ObjectId", base.ObjectId), new TableRow("ParitionId", base.PartitionId), new TableRow("Change Frequency", base.ChangeFrequency), new TableRow("Leaf", base.IsLeaf), new TableRow("ObjectState type", GetType().Name), new TableRow("DataSize", new ByteSize(DataSize)));
	}
}
