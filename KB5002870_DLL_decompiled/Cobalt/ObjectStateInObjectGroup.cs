using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

namespace Cobalt;

[Serializable]
public abstract class ObjectStateInObjectGroup : ObjectState, IDiagnosticDumpable
{
	private const ulong SizeOverheadOfThis = 14uL;

	private readonly ObjectId _objectId;

	private readonly PartitionId _partitionId;

	private readonly ObjectChangeFrequency _changeFrequency;

	private readonly ImmutableList<ObjectId> _objectRefs;

	private readonly ImmutableList<CellId> _cellRefs;

	public ObjectPartitionId ObjectPartitionId => new ObjectPartitionId(_objectId, _partitionId);

	public ObjectId ObjectId => _objectId;

	public PartitionId PartitionId => _partitionId;

	public ObjectChangeFrequency ChangeFrequency => _changeFrequency;

	public ImmutableList<ObjectId> ObjectRefs => _objectRefs;

	public ImmutableList<CellId> CellRefs => _cellRefs;

	public bool IsLeaf
	{
		get
		{
			if (_objectRefs.Count == 0)
			{
				return _cellRefs.Count == 0;
			}
			return false;
		}
	}

	public override ulong StandardSerializedSize => checked(14 + ObjectId.StandardSerializedSize + 1 + UInt64BinarySerializer.GetBinarySerializedSize(DataInThisState) + DataInThisState + 2 * ((_objectRefs.Count < 127) ? 1 : UInt64BinarySerializer.GetBinarySerializedSize((ulong)_objectRefs.Count)) + ((IEnumerable<ObjectId>)_objectRefs).Aggregate(0uL, (ulong acc, ObjectId objectId) => acc + ObjectId.StandardSerializedSize) + 2 * ((_cellRefs.Count < 127) ? 1 : UInt64BinarySerializer.GetBinarySerializedSize((ulong)_cellRefs.Count)) + ((IEnumerable<CellId>)_cellRefs).Aggregate(0uL, (ulong acc, CellId cellId) => acc + CellId.StandardSerializedSize));

	public virtual FormattedString DiagnosticDumpName => "ObjectState";

	protected ObjectStateInObjectGroup(ObjectId objectId, PartitionId partitionId, ObjectChangeFrequency changeFrequency, ImmutableList<ObjectId> objectRefs, ImmutableList<CellId> cellRefs)
	{
		_objectId = objectId;
		_partitionId = partitionId;
		_changeFrequency = changeFrequency;
		_objectRefs = objectRefs ?? ImmutableList<ObjectId>.Empty;
		_cellRefs = cellRefs ?? ImmutableList<CellId>.Empty;
	}

	public virtual ObjectStateInObjectGroup ModifyReferences(ISet<ObjectId> objectRefsToExclude, ISet<CellId> cellRefsToExclude)
	{
		throw new NotSupportedException();
	}

	public override bool IsDescribingSameObject(ObjectState objectState)
	{
		if (!(objectState is ObjectStateInObjectGroup objectStateInObjectGroup))
		{
			return false;
		}
		if (ObjectPartitionId != objectStateInObjectGroup.ObjectPartitionId)
		{
			return false;
		}
		if (!((IEnumerable<ObjectId>)ObjectRefs).SequenceEqual((IEnumerable<ObjectId>)objectStateInObjectGroup.ObjectRefs))
		{
			return false;
		}
		if (!((IEnumerable<CellId>)CellRefs).SequenceEqual((IEnumerable<CellId>)objectStateInObjectGroup.CellRefs))
		{
			return false;
		}
		return true;
	}

	public override uint ComputeChecksum(uint seed)
	{
		uint seedCrc = Crc32.ComputeChecksum(ObjectId.ToByteArray(), seed);
		seedCrc = Crc32.ComputeChecksum(BitConverter.GetBytes(checked((byte)PartitionId)), seedCrc);
		seedCrc = ((IEnumerable<CellId>)CellRefs).Aggregate(seedCrc, (uint current, CellId id) => Crc32.ComputeChecksum(id.ToByteArray(), current));
		return ((IEnumerable<ObjectId>)ObjectRefs).Aggregate(seedCrc, (uint current, ObjectId id) => Crc32.ComputeChecksum(id.ToByteArray(), current));
	}

	public override ulong ComputeChecksum64(ulong seed)
	{
		ulong seedCrc = Crc64.ComputeChecksum(ObjectId.ToByteArray(), seed);
		seedCrc = Crc64.ComputeChecksum(BitConverter.GetBytes(checked((byte)PartitionId)), seedCrc);
		seedCrc = ((IEnumerable<CellId>)CellRefs).Aggregate(seedCrc, (ulong current, CellId id) => Crc64.ComputeChecksum(id.ToByteArray(), current));
		return ((IEnumerable<ObjectId>)ObjectRefs).Aggregate(seedCrc, (ulong current, ObjectId id) => Crc64.ComputeChecksum(id.ToByteArray(), current));
	}

	public abstract object ToDiagnosticDump();
}
