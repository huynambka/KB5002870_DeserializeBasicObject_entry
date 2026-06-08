using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Cobalt.Base.IO;

namespace Cobalt;

[Serializable]
public class ObjectStateInlinedData : ObjectStateInObjectGroup
{
	public Atom Data { get; private set; }

	public override bool IsCompleteState => true;

	public override ulong DataInThisState => checked((ulong)Data.Length);

	public override bool KnowsSize => true;

	public override ulong StateSize => checked((ulong)Data.Length);

	public ObjectStateInlinedData(ObjectId objectId, PartitionId partitionId, ObjectChangeFrequency changeFrequency, ImmutableList<ObjectId> objectRefs, ImmutableList<CellId> cellRefs, Atom data)
		: base(objectId, partitionId, changeFrequency, objectRefs, cellRefs)
	{
		Data = data;
	}

	public override uint ComputeChecksum(uint seed)
	{
		uint seedCrc = base.ComputeChecksum(seed);
		seedCrc = Crc32.ComputeChecksum(BitConverter.GetBytes(checked((ulong)Data.Length)), seedCrc);
		seedCrc = Crc32.ComputeChecksum(new StreamFromBytes(Data), 1024L, seedCrc);
		return Crc32.ComputeChecksum((byte)0, seedCrc);
	}

	public override ulong ComputeChecksum64(ulong seed)
	{
		ulong seedCrc = base.ComputeChecksum64(seed);
		seedCrc = Crc64.ComputeChecksum(BitConverter.GetBytes(checked((ulong)Data.Length)), seedCrc);
		seedCrc = Crc64.ComputeChecksum(new StreamFromBytes(Data), 1024L, seedCrc);
		return Crc64.ComputeChecksum((byte)0, seedCrc);
	}

	public override object ToDiagnosticDump()
	{
		return new DiagnosticDumpTable(new TableRow("ObjectId", base.ObjectId), new TableRow("ParitionId", base.PartitionId), new TableRow("Change Frequency", base.ChangeFrequency), new TableRow("Leaf", base.IsLeaf), new TableRow("ObjectState type", GetType().Name), new TableRow("Data", new BytesDump(Data, readAll: true)));
	}

	public override ObjectStateInObjectGroup ModifyReferences(ISet<ObjectId> objectRefsToExclude, ISet<CellId> cellRefsToExclude)
	{
		return new ObjectStateInlinedData(base.ObjectId, base.PartitionId, base.ChangeFrequency, (objectRefsToExclude != null) ? ImmutableList.CreateRange<ObjectId>(((IEnumerable<ObjectId>)base.ObjectRefs).Select((ObjectId x) => (!objectRefsToExclude.Contains(x)) ? x : ObjectId.Nil)) : base.ObjectRefs, (cellRefsToExclude != null) ? ImmutableList.CreateRange<CellId>(((IEnumerable<CellId>)base.CellRefs).Select((CellId x) => (!cellRefsToExclude.Contains(x)) ? x : CellId.Nil)) : base.CellRefs, Data);
	}
}
