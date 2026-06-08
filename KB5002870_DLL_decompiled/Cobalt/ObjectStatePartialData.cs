using System;
using System.Collections.Immutable;
using Cobalt.Base.IO;

namespace Cobalt;

[Serializable]
public class ObjectStatePartialData : ObjectStateInObjectGroup
{
	public DataFragment Data { get; private set; }

	public override bool IsCompleteState => false;

	public override ulong DataInThisState => checked((ulong)Data.FragmentData.Length);

	public override bool KnowsSize => true;

	public override ulong StateSize => Data.TotalSize;

	public ObjectStatePartialData(ObjectId objectId, PartitionId partitionId, ObjectChangeFrequency changeFrequency, ImmutableList<ObjectId> objectRefs, ImmutableList<CellId> cellRefs, DataFragment data)
		: base(objectId, partitionId, changeFrequency, objectRefs, cellRefs)
	{
		Data = data;
	}

	public override uint ComputeChecksum(uint seed)
	{
		uint seedCrc = base.ComputeChecksum(seed);
		seedCrc = Crc32.ComputeChecksum(BitConverter.GetBytes(Data.TotalSize), seedCrc);
		seedCrc = Crc32.ComputeChecksum(BitConverter.GetBytes(Data.FragmentRange.First), seedCrc);
		seedCrc = Crc32.ComputeChecksum(BitConverter.GetBytes(Data.FragmentRange.Length), seedCrc);
		seedCrc = Crc32.ComputeChecksum(new StreamFromBytes(Data.FragmentData), 1024L, seedCrc);
		return Crc32.ComputeChecksum((byte)0, seedCrc);
	}

	public override ulong ComputeChecksum64(ulong seed)
	{
		ulong seedCrc = base.ComputeChecksum64(seed);
		seedCrc = Crc64.ComputeChecksum(BitConverter.GetBytes(Data.TotalSize), seedCrc);
		seedCrc = Crc64.ComputeChecksum(BitConverter.GetBytes(Data.FragmentRange.First), seedCrc);
		seedCrc = Crc64.ComputeChecksum(BitConverter.GetBytes(Data.FragmentRange.Length), seedCrc);
		seedCrc = Crc64.ComputeChecksum(new StreamFromBytes(Data.FragmentData), 1024L, seedCrc);
		return Crc64.ComputeChecksum((byte)0, seedCrc);
	}

	public override object ToDiagnosticDump()
	{
		return new DiagnosticDumpTable(new TableRow("ObjectId", base.ObjectId), new TableRow("ParitionId", base.PartitionId), new TableRow("Change Frequency", base.ChangeFrequency), new TableRow("Leaf", base.IsLeaf), new TableRow("ObjectState type", GetType().Name), new TableRow("Data", new BytesDump(Data.FragmentData, readAll: true)));
	}
}
