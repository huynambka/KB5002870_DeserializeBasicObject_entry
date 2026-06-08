using Cobalt.Base.IO;

namespace Cobalt;

public abstract class ObjectLoadState
{
	public abstract Atom GetDataForPartition(PartitionId partitionId);

	public abstract bool TryGetDataForPartition(PartitionId partitionId, out Atom data);

	public abstract int GetCountOfObjectReferencesForPartition(PartitionId partitionId);

	public abstract int GetCountOfCellReferencesForPartition(PartitionId partitionId);

	public abstract bool TryGetOdbIdForPartition(PartitionId partitionId, out DataElementId OdbId);
}
