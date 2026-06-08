using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

namespace Cobalt;

[Serializable]
public class ObjectStateOdbData : ObjectStateInObjectGroup
{
	public DataElementId OdbId { get; private set; }

	public override bool IsCompleteState => true;

	public override ulong DataInThisState => 0uL;

	public override bool KnowsSize => false;

	public override ulong StateSize
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	public ObjectStateOdbData(ObjectId objectId, PartitionId partitionId, ObjectChangeFrequency changeFrequency, ImmutableList<ObjectId> objectRefs, ImmutableList<CellId> cellRefs, DataElementId odbId)
		: base(objectId, partitionId, changeFrequency, objectRefs, cellRefs)
	{
		OdbId = odbId;
	}

	public override uint ComputeChecksum(uint seed)
	{
		uint seedCrc = base.ComputeChecksum(seed);
		return Crc32.ComputeChecksum(OdbId.Value.ToLegacyByteArray(), seedCrc);
	}

	public override ulong ComputeChecksum64(ulong seed)
	{
		ulong seedCrc = base.ComputeChecksum64(seed);
		return Crc64.ComputeChecksum(OdbId.Value.ToLegacyByteArray(), seedCrc);
	}

	public override object ToDiagnosticDump()
	{
		return new DiagnosticDumpTable(new TableRow("ObjectId", base.ObjectId), new TableRow("ParitionId", base.PartitionId), new TableRow("Change Frequency", base.ChangeFrequency), new TableRow("Leaf", base.IsLeaf), new TableRow("ObjectState type", GetType().Name));
	}

	public override ObjectStateInObjectGroup ModifyReferences(ISet<ObjectId> objectRefsToExclude, ISet<CellId> cellRefsToExclude)
	{
		return new ObjectStateOdbData(base.ObjectId, base.PartitionId, base.ChangeFrequency, (objectRefsToExclude != null) ? ImmutableList.CreateRange<ObjectId>(((IEnumerable<ObjectId>)base.ObjectRefs).Select((ObjectId x) => (!objectRefsToExclude.Contains(x)) ? x : ObjectId.Nil)) : base.ObjectRefs, (cellRefsToExclude != null) ? ImmutableList.CreateRange<CellId>(((IEnumerable<CellId>)base.CellRefs).Select((CellId x) => (!cellRefsToExclude.Contains(x)) ? x : CellId.Nil)) : base.CellRefs, OdbId);
	}
}
